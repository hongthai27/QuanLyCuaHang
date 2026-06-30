using System.Data;
using System.Windows.Forms;
using QuanLyCuaHang.Data;
using QuanLyCuaHang.DB;

namespace QuanLyCuaHang.Logic
{
    public class SanPhamBLL
    {
        private readonly DatabaseConnection _db = new DatabaseConnection();

        public DataTable GetAll()
        {
            string query = @"
                SELECT 
                    sp.MaSP, sp.TenSP, sp.GiaBan, sp.SoLuong AS SoLuongTon, 
                    sp.MaDM, dm.TenDM
                FROM SanPham sp
                INNER JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                ORDER BY sp.MaSP DESC";
            return _db.ExecuteQuery(query);
        }

        public DataTable Search(string tuKhoaTen, int maDM)
        {
            string query = @"
                SELECT 
                    sp.MaSP, sp.TenSP, sp.GiaBan, sp.SoLuong AS SoLuongTon, 
                    sp.MaDM, dm.TenDM
                FROM SanPham sp
                INNER JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(tuKhoaTen))
            {
                tuKhoaTen = tuKhoaTen.Replace("'", "''");
                query += $" AND sp.TenSP LIKE N'%{tuKhoaTen}%' ";
            }

            if (maDM > 0)
            {
                query += $" AND sp.MaDM = {maDM} ";
            }

            query += " ORDER BY sp.MaSP DESC";

            return _db.ExecuteQuery(query);
        }

        public bool Add(SanPhamDTO sp)
        {
            if (!ValidateDTO(sp)) return false;

            string tenSP = sp.TenSP.Replace("'", "''");
            string query = $@"
                INSERT INTO SanPham (TenSP, GiaBan, SoLuong, MaDM)
                VALUES (N'{tenSP}', {sp.GiaBan}, {sp.SoLuongTon}, {sp.MaDM})";

            return _db.ExecuteNonQuery(query);
        }

        public bool Update(SanPhamDTO sp)
        {
            if (!ValidateDTO(sp)) return false;

            string tenSP = sp.TenSP.Replace("'", "''");
            string query = $@"
                UPDATE SanPham 
                SET TenSP   = N'{tenSP}', 
                    GiaBan  = {sp.GiaBan}, 
                    SoLuong = {sp.SoLuongTon}, 
                    MaDM    = {sp.MaDM}
                WHERE MaSP  = {sp.MaSP}";

            return _db.ExecuteNonQuery(query);
        }

        public bool Delete(int maSP)
        {
            string query = $"DELETE FROM SanPham WHERE MaSP = {maSP}";
            return _db.ExecuteNonQuery(query);
        }

        private bool ValidateDTO(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (sp.GiaBan <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (sp.SoLuongTon < 0)
            {
                MessageBox.Show("Số lượng tồn kho không được âm!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (sp.MaDM <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục sản phẩm!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}