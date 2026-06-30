using System;

namespace QuanLyCuaHang.Data
{
    // CLASS 1: HoaDonDTO – Phần đầu hóa đơn (Header)
    public class HoaDonDTO
    {
        // Mã hóa đơn – PK, SQL Server tự tăng
        public int MaHD { get; set; }

        // Ngày giờ lập hóa đơn
        public DateTime NgayBan { get; set; }

        // Tổng tiền toàn bộ hóa đơn
        public decimal TongTien { get; set; }

        // Tên người thực hiện giao dịch
        public string NguoiThucHien { get; set; }

        // Khóa ngoại liên kết với người dùng/nhân viên
        public int MaND { get; set; }

        public HoaDonDTO()
        {
            NgayBan = DateTime.Now;
        }
    }

    // CLASS 2: ChiTietHoaDonDTO – Chi tiết mặt hàng (Line Item)
    public class ChiTietHoaDonDTO
    {
        // Mã chi tiết – PK, tự tăng
        public int MaCTHD { get; set; }

        // Mã hóa đơn cha – FK tham chiếu HoaDon.MaHD
        public int MaHD { get; set; }

        // Mã sản phẩm – FK tham chiếu SanPham.MaSP
        public int MaSP { get; set; }

        // Tên sản phẩm – field phụ dùng để hiển thị giỏ hàng.
        public string TenSP { get; set; }

        // Số lượng mua trong lần giao dịch này
        public int SoLuong { get; set; }

        // Đơn giá tại thời điểm bán
        public decimal DonGia { get; set; }

        // Thành tiền = SoLuong × DonGia (Tự động tính, không lưu DB)
        public decimal ThanhTien => SoLuong * DonGia;

        public ChiTietHoaDonDTO() { }

        // Constructor tiện dụng dùng khi thêm SP vào giỏ hàng
        public ChiTietHoaDonDTO(int maSP, string tenSP, int soLuong, decimal donGia)
        {
            MaSP = maSP;
            TenSP = tenSP;
            SoLuong = soLuong;
            DonGia = donGia;
        }
    }
}