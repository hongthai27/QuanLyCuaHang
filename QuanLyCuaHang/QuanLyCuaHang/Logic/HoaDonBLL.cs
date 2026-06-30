using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHang.Data;
using QuanLyCuaHang.DB;

namespace QuanLyCuaHang.Logic
{
    public class HoaDonBLL
    {
        // YÊU CẦU QUAN TRỌNG: Sửa lại chuỗi kết nối này cho khớp với file DatabaseConnection.cs của bạn
        private const string CONNECTION_STRING = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyCuaHang;Integrated Security=True";

        private readonly DatabaseConnection _db = new DatabaseConnection();

        // Lấy danh sách sản phẩm còn tồn kho để đưa lên lưới bên trái
        public DataTable GetSanPhamForBanHang(string tuKhoa = "")
        {
            string query = @"
                SELECT MaSP, TenSP, GiaBan, SoLuong AS SoLuongTon
                FROM SanPham
                WHERE SoLuong > 0 ";

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Replace("'", "''");
                query += $" AND (TenSP LIKE N'%{tuKhoa}%' OR CAST(MaSP AS VARCHAR) = '{tuKhoa}') ";
            }

            query += " ORDER BY TenSP";
            return _db.ExecuteQuery(query);
        }

        // Lưu hóa đơn và chi tiết vào CSDL bằng Transaction
        public (bool IsSuccess, int MaHDMoi) LuuHoaDon(HoaDonDTO hoaDon, List<ChiTietHoaDonDTO> dsChiTiet)
        {
            if (dsChiTiet == null || dsChiTiet.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống! Không thể thanh toán.", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return (false, 0);
            }

            if (hoaDon.MaND <= 0)
            {
                MessageBox.Show("Lỗi định danh nhân viên. Vui lòng đăng nhập lại.", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (false, 0);
            }

            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Bước 1: Insert Hóa Đơn và lấy Mã HD vừa được sinh ra (SCOPE_IDENTITY)
                    string sqlInsertHD = $@"
                        INSERT INTO HoaDon (NgayLap, TongTien, MaND)
                        VALUES (GETDATE(), {hoaDon.TongTien}, {hoaDon.MaND});
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdHD = new SqlCommand(sqlInsertHD, conn, transaction);
                    int maHDMoi = Convert.ToInt32(cmdHD.ExecuteScalar());

                    // Bước 2 & 3: Lặp qua từng mặt hàng để Insert Chi Tiết và Trừ Kho
                    foreach (var ct in dsChiTiet)
                    {
                        string sqlInsertCT = $@"
                            INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia)
                            VALUES ({maHDMoi}, {ct.MaSP}, {ct.SoLuong}, {ct.DonGia})";

                        SqlCommand cmdCT = new SqlCommand(sqlInsertCT, conn, transaction);
                        cmdCT.ExecuteNonQuery();

                        // Trừ tồn kho và đảm bảo kho không bị âm
                        string sqlUpdate = $@"
                            UPDATE SanPham 
                            SET SoLuong = SoLuong - {ct.SoLuong}
                            WHERE MaSP = {ct.MaSP}
                              AND SoLuong >= {ct.SoLuong}";

                        SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, transaction);
                        int dongBiAnh = cmdUpdate.ExecuteNonQuery();

                        // Nếu cập nhật = 0 dòng nghĩa là kho vừa bị hết hàng giữa chừng
                        if (dongBiAnh == 0)
                            throw new Exception($"Sản phẩm mã {ct.MaSP} không đủ tồn kho tại thời điểm thanh toán.");
                    }

                    // Hoàn tất giao dịch
                    transaction.Commit();
                    return (true, maHDMoi);
                }
                catch (Exception ex)
                {
                    // Hủy giao dịch nếu xảy ra lỗi
                    try { transaction.Rollback(); } catch { }

                    MessageBox.Show($"Lỗi khi lưu hóa đơn. Đã hủy toàn bộ giao dịch.\n\nChi tiết: {ex.Message}", "Lỗi Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return (false, 0);
                }
            }
        }
    }
}