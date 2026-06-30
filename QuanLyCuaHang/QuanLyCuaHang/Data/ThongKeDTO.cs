namespace QuanLyCuaHang.Data
{
    public class ThongKeDTO
    {
        // Tháng trong năm (1 → 12)
        public int Thang { get; set; }

        // Năm tương ứng (ví dụ: 2024, 2025)
        public int Nam { get; set; }

        // Tổng doanh thu của tháng này (đơn vị: VNĐ)
        public decimal TongDoanhThu { get; set; }

        // Số lượng hóa đơn được lập trong tháng
        public int SoHoaDon { get; set; }

        // Computed property – tính tự động, KHÔNG lưu DB.
        // Trung bình giá trị mỗi hóa đơn trong tháng.
        public decimal DoanhThuTrungBinh =>
            SoHoaDon > 0 ? TongDoanhThu / SoHoaDon : 0;

        // Constructor mặc định – dùng khi khởi tạo rỗng.
        public ThongKeDTO() { }

        // Constructor đầy đủ – dùng khi map từng dòng DataTable.
        public ThongKeDTO(int thang, int nam, decimal tongDoanhThu, int soHoaDon)
        {
            Thang = thang;
            Nam = nam;
            TongDoanhThu = tongDoanhThu;
            SoHoaDon = soHoaDon;
        }
    }
}