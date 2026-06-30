namespace QuanLyCuaHang.Data
{
    // Đại diện cho một tài khoản đăng nhập trong bảng TaiKhoan.
    // Được tạo ra sau khi BLL xác thực thành công và lưu vào Session.
    public class TaiKhoanDTO
    {
        // Mã tài khoản – PK, SQL Server tự tăng
        public int MaTK { get; set; }

        // Tên đăng nhập – UNIQUE trong DB, ví dụ: "admin", "nhanvien"
        public string TenDangNhap { get; set; }

        // Họ tên hiển thị – dùng để hiện lên StatusStrip và hóa đơn
        public string HoTen { get; set; }

        // Vai trò phân quyền – chỉ nhận 2 giá trị:
        // "Admin" → Toàn quyền: danh mục, sản phẩm, hóa đơn, thống kê
        // "User"  → Hạn chế: chỉ được lập hóa đơn (bán hàng)
        public string VaiTro { get; set; }

        // Computed property – tiện dụng, không lưu DB.
        // Dùng ở khắp nơi: Session.IsAdmin(), MainForm, FrmHoaDon...
        public bool IsAdmin => VaiTro == "Admin";

        // Constructor mặc định
        public TaiKhoanDTO() { }

        // Constructor đầy đủ – dùng khi BLL map từ DataRow
        public TaiKhoanDTO(int maTK, string tenDangNhap, string hoTen, string vaiTro)
        {
            MaTK = maTK;
            TenDangNhap = tenDangNhap;
            HoTen = hoTen;
            VaiTro = vaiTro;
        }

        // Hiển thị thân thiện khi debug hoặc log
        public override string ToString() => $"{HoTen} ({VaiTro})";
    }
}