using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHang.DB;

namespace QuanLyCuaHang.Logic
{
    public class ThongKeBLL
    {
        // Một instance DatabaseConnection dùng chung cho toàn class
        private readonly DatabaseConnection _db = new DatabaseConnection();

        // Truy vấn doanh thu 12 tháng của năm được chọn.
        // Dùng GROUP BY MONTH(NgayLap) để gom theo tháng.
        // Các tháng không có dữ liệu sẽ KHÔNG xuất hiện trong kết quả
        // → BLL bổ sung đủ 12 tháng (điền 0 cho tháng thiếu).
        public DataTable GetDoanhThuTheoThang(int nam)
        {
            string sql = $@"
                SELECT 
                    MONTH(NgayLap) AS Thang,
                    COUNT(MaHD) AS SoHoaDon,
                    SUM(TongTien) AS TongDoanhThu
                FROM HoaDon
                WHERE YEAR(NgayLap) = {nam}
                GROUP BY MONTH(NgayLap)
                ORDER BY MONTH(NgayLap) ASC";

            DataTable dtRaw = _db.ExecuteQuery(sql);

            DataTable dtDay = TaoBang12Thang(nam);

            BoSungDuLieu(dtDay, dtRaw);

            return dtDay;
        }

        // Tạo khung DataTable chuẩn với 12 dòng (tháng 1 -> 12).
        // Mục đích: Tránh việc biểu đồ bị đứt quãng nếu có tháng không bán được hàng.
        private DataTable TaoBang12Thang(int nam)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Thang", typeof(int));
            dt.Columns.Add("SoHoaDon", typeof(int));
            dt.Columns.Add("TongDoanhThu", typeof(decimal));

            // Thêm 12 dòng, tất cả giá trị bắt đầu là 0
            for (int thang = 1; thang <= 12; thang++)
            {
                DataRow row = dt.NewRow();
                row["Thang"] = thang;
                row["SoHoaDon"] = 0;
                row["TongDoanhThu"] = 0m;   // m = decimal literal
                dt.Rows.Add(row);
            }

            return dt;
        }

        // Điền dữ liệu thực từ DB vào bảng 12 tháng.
        // Tháng nào DB có dữ liệu → ghi đè; tháng không có → giữ nguyên 0.
        private void BoSungDuLieu(DataTable dtDay, DataTable dtRaw)
        {
            // Duyệt từng dòng kết quả từ DB
            foreach (DataRow rawRow in dtRaw.Rows)
            {
                int thang = Convert.ToInt32(rawRow["Thang"]);

                // Tìm dòng tương ứng trong bảng 12 tháng (index = thang - 1)
                // Bảng dtDay có dòng 0 = Tháng 1, dòng 11 = Tháng 12
                if (thang >= 1 && thang <= 12)
                {
                    DataRow targetRow = dtDay.Rows[thang - 1];
                    targetRow["SoHoaDon"] = rawRow["SoHoaDon"];
                    targetRow["TongDoanhThu"] = rawRow["TongDoanhThu"];
                }
            }
        }

        // Lấy danh sách các năm đã từng có giao dịch để đổ vào ComboBox.
        // Dùng DISTINCT để lọc các năm trùng lặp.
        public List<int> GetNamCoData()
        {
            string sql = "SELECT DISTINCT YEAR(NgayLap) AS Nam FROM HoaDon ORDER BY Nam DESC";
            DataTable dt = _db.ExecuteQuery(sql);

            List<int> lstNam = new List<int>();

            // Nếu DB chưa có hóa đơn nào, mặc định trả về năm hiện tại
            if (dt.Rows.Count == 0)
            {
                lstNam.Add(DateTime.Now.Year);
                return lstNam;
            }

            foreach (DataRow row in dt.Rows)
            {
                lstNam.Add(Convert.ToInt32(row["Nam"]));
            }

            return lstNam;
        }

        // Cung cấp số liệu tổng quan (Tổng doanh thu, Tổng SP, Tổng Hóa đơn)
        // để hiển thị lên các Panel tóm tắt ở phía trên biểu đồ
        public (decimal TongDoanhThu, int TongSP, int TongHoaDon) GetThongKeTongQuan()
        {
            string sql = @"
                SELECT 
                    ISNULL((SELECT SUM(TongTien) FROM HoaDon), 0) AS TongDoanhThu,
                    (SELECT COUNT(MaSP) FROM SanPham) AS TongSP,
                    (SELECT COUNT(MaHD) FROM HoaDon) AS TongHoaDon";

            DataTable dt = _db.ExecuteQuery(sql);

            if (dt.Rows.Count > 0)
            {
                decimal doanhThu = Convert.ToDecimal(dt.Rows[0]["TongDoanhThu"]);
                int sp = Convert.ToInt32(dt.Rows[0]["TongSP"]);
                int hd = Convert.ToInt32(dt.Rows[0]["TongHoaDon"]);

                return (doanhThu, sp, hd);
            }

            return (0, 0, 0);
        }
    }
}