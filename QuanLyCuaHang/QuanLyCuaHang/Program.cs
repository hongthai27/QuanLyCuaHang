using System;
using System.Windows.Forms;

namespace QuanLyCuaHang
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Gọi Form khởi động của bạn ở đây (FrmDangNhap hoặc MainForm)
                Application.Run(new UI.FrmDangNhap());
            }
            catch (Exception ex)
            {
                // Bắt gọn lỗi sập và in ra màn hình
                MessageBox.Show("LỖI SẬP CHƯƠNG TRÌNH:\n\n" + ex.Message + "\n\nChi tiết:\n" + ex.StackTrace,
                                "Lỗi Nghiêm Trọng Gây Sập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}