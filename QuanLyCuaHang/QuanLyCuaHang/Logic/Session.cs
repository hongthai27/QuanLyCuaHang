using QuanLyCuaHang.Data;

namespace QuanLyCuaHang.Logic
{
    // Class tĩnh (static) — chỉ tồn tại duy nhất một instance trong suốt vòng đời ứng dụng.
    // Hoạt động như một "biến toàn cục có kiểu" cho thông tin đăng nhập.
    public static class Session
    {
        // Tài khoản đang đăng nhập.
        // null  = chưa đăng nhập (hoặc đã đăng xuất).
        // Được gán trong FrmDangNhap sau khi BLL xác thực thành công.
        public static TaiKhoanDTO TaiKhoanHienTai { get; private set; }

        // Kiểm tra quyền Admin từ bất kỳ đâu.
        // Dùng toán tử ?. để tránh NullReferenceException khi TaiKhoanHienTai chưa được gán.
        public static bool IsAdmin()
        {
            return TaiKhoanHienTai?.IsAdmin ?? false;
        }

        // Lưu tài khoản vào phiên làm việc.
        public static void BatDauPhien(TaiKhoanDTO taiKhoan)
        {
            TaiKhoanHienTai = taiKhoan;
        }

        // Xóa phiên đăng nhập (gọi khi đăng xuất).
        public static void XoaPhien()
        {
            TaiKhoanHienTai = null;
        }

        // Thuộc tính tiện dụng – truy cập nhanh không cần null-check
        public static string HoTen => TaiKhoanHienTai?.HoTen ?? "";

        public static string VaiTro => TaiKhoanHienTai?.VaiTro ?? "";

        public static bool DaDangNhap => TaiKhoanHienTai != null;
    }
}