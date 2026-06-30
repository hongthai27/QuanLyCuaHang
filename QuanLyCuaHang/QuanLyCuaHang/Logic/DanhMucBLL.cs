using System.Data;
using System.Windows.Forms;
using QuanLyCuaHang.DB;

namespace QuanLyCuaHang.Logic
{
    public class DanhMucBLL
    {
        private readonly DatabaseConnection _db = new DatabaseConnection();

        public DataTable GetAll()
        {
            string query = "SELECT MaDM, TenDM FROM DanhMuc ORDER BY MaDM ASC";
            return _db.ExecuteQuery(query);
        }

        public bool Add(string tenDM)
        {
            if (string.IsNullOrWhiteSpace(tenDM))
            {
                MessageBox.Show("Tên danh mục không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (IsDuplicateName(tenDM))
            {
                MessageBox.Show($"Danh mục \"{tenDM}\" đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string query = $"INSERT INTO DanhMuc (TenDM) VALUES (N'{tenDM.Trim().Replace("'", "''")}')";
            return _db.ExecuteNonQuery(query);
        }

        public bool Update(int maDM, string tenDM)
        {
            if (string.IsNullOrWhiteSpace(tenDM))
            {
                MessageBox.Show("Tên danh mục không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string query = $"UPDATE DanhMuc SET TenDM = N'{tenDM.Trim().Replace("'", "''")}' WHERE MaDM = {maDM}";
            return _db.ExecuteNonQuery(query);
        }

        public bool Delete(int maDM)
        {
            string checkQuery = $"SELECT COUNT(*) FROM SanPham WHERE MaDM = {maDM}";
            DataTable checkResult = _db.ExecuteQuery(checkQuery);

            if (checkResult.Rows.Count > 0 && (int)checkResult.Rows[0][0] > 0)
            {
                return false; // BLL trả về false, UI tự lo việc báo lỗi
            }

            string deleteQuery = $"DELETE FROM DanhMuc WHERE MaDM = {maDM}";
            return _db.ExecuteNonQuery(deleteQuery);
        }

        public DataTable GetAllForComboBox()
        {
            string query = "SELECT MaDM, TenDM FROM DanhMuc ORDER BY TenDM ASC";
            return _db.ExecuteQuery(query);
        }

        private bool IsDuplicateName(string tenDM)
        {
            string query = $"SELECT COUNT(*) FROM DanhMuc WHERE LOWER(TenDM) = LOWER(N'{tenDM.Trim().Replace("'", "''")}')";
            DataTable dt = _db.ExecuteQuery(query);
            return dt.Rows.Count > 0 && (int)dt.Rows[0][0] > 0;
        }
    }
}