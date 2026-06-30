using System.Data;
using QuanLyCuaHang.Data;
using QuanLyCuaHang.DB;

namespace QuanLyCuaHang.Logic
{
    // Cung cấp phương thức đăng nhập và kiểm tra phân quyền.
    public class TaiKhoanBLL
    {
        private readonly DatabaseConnection _db = new DatabaseConnection();

        // So khớp TenDangNhap và MatKhau trong bảng TaiKhoan.
        // Trả về TaiKhoanDTO nếu thành công, null nếu thất bại.
        public TaiKhoanDTO DangNhap(string tenDN, string matKhau)
        {
            // Thoát ký tự đặc biệt để tránh lỗi nháy đơn (') gây lỗi cú pháp SQL
            string tenSafe = tenDN.Trim().Replace("'", "''");
            string mkSafe = matKhau.Replace("'", "''");

            string query = $@"
                SELECT MaND, TenDangNhap, HoTen, VaiTro
                FROM NguoiDung
                WHERE TenDangNhap = N'{tenSafe}'
                  AND MatKhau     = N'{mkSafe}'";

            DataTable dt = _db.ExecuteQuery(query);

            // Không tìm thấy dòng nào → sai thông tin đăng nhập
            if (dt == null || dt.Rows.Count == 0)
                return null;

            // Map dòng duy nhất tìm được sang DTO (Lưu ý: không lấy MatKhau lên UI)
            DataRow row = dt.Rows[0];
            return new TaiKhoanDTO(
                maTK: (int)row["MaND"],
                tenDangNhap: row["TenDangNhap"].ToString(),
                hoTen: row["HoTen"].ToString(),
                vaiTro: row["VaiTro"].ToString()
            );
        }

        // Kiểm tra tài khoản đã cho có phải Admin không.
        public bool IsAdmin(TaiKhoanDTO tk)
        {
            return tk?.IsAdmin ?? false;
        }
    }
}