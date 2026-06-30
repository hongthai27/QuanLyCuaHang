using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHang.Logic;  // Truy cập Session

namespace QuanLyCuaHang.UI
{
    public partial class MainForm : Form
    {
        // Theo dõi Form con đang được nhúng để tránh mở trùng
        // và để dispose đúng cách khi chuyển Form
        private Form _formConHienTai = null;

        private readonly Timer _timerDongHo = new Timer { Interval = 1000 };

        public MainForm()
        {
            InitializeComponent();

            this.Load += MainForm_Load;
            this.FormClosed += MainForm_FormClosed;

            _timerDongHo.Tick += TimerDongHo_Tick;

            // Đăng ký sự kiện điều hướng menu
            mnuDanhMuc.Click += mnuDanhMuc_Click;
            mnuSanPham.Click += mnuSanPham_Click;
            mnuBanHang.Click += mnuBanHang_Click;
            mnuThoat.Click += mnuThoat_Click;
            mnuThongKe.Click += mnuThongKe_Click;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CapNhatThongTinNguoiDung();

            // Cập nhật đồng hồ ngay lập tức trước khi timer chạy (tránh bị trễ 1s đầu)
            TimerDongHo_Tick(null, null);
            _timerDongHo.Start();

            HienThiManHinhChao();
            ApdungPhanQuyen();
        }

        // Kiểm tra quyền Admin từ Session để quyết định ẩn/hiện các chức năng quản lý
        private void ApdungPhanQuyen()
        {
            bool laAdmin = Session.IsAdmin();

            // Chỉ Admin mới được vào Quản lý Danh mục và Sản phẩm
            mnuDanhMuc.Visible = laAdmin;
            mnuSanPham.Visible = laAdmin;

            // Đổi tiêu đề Form Chính theo quyền
            string vaiTro = laAdmin ? "Quản Lý" : "Nhân Viên";
            string hoTen = Session.HoTen;
            this.Text = $"Phần Mềm Quản Lý Cửa Hàng - [{vaiTro}] {hoTen}";
        }

        // Hàm Core: Nhúng Form con vào pnlContent thay vì mở popup mới
        // Dùng Generic Method <T> để tái sử dụng code cho mọi Form
        private void MoFormCon<T>() where T : Form, new()
        {
            // Tránh việc click lại chính menu đang mở làm nháy màn hình
            if (_formConHienTai != null && _formConHienTai is T)
            {
                _formConHienTai.Focus();
                return;
            }

            // Gỡ bỏ và hủy Form cũ khỏi bộ nhớ để tránh leak RAM
            if (_formConHienTai != null)
            {
                _formConHienTai.Hide();
                pnlContent.Controls.Remove(_formConHienTai);
                _formConHienTai.Dispose();
                _formConHienTai = null;
            }

            // Tạo instance mới cho Form được gọi
            T formMoi = new T();

            // Bỏ viền, bỏ top-level để biến Form thành một Control thường
            formMoi.TopLevel = false;
            formMoi.FormBorderStyle = FormBorderStyle.None;
            formMoi.Dock = DockStyle.Fill;

            // Nhúng vào Panel Content
            pnlContent.Controls.Add(formMoi);
            pnlContent.Tag = formMoi;
            formMoi.BringToFront();
            formMoi.Show();

            // Cập nhật biến theo dõi
            _formConHienTai = formMoi;
        }

        // Hiển thị một dòng chữ đẹp đẽ khi mới đăng nhập vào, chưa bấm menu nào
        private void HienThiManHinhChao()
        {
            pnlContent.Controls.Clear();
            pnlContent.BackColor = Color.FromArgb(245, 246, 250); // Xám nhạt

            var lblTen = new Label
            {
                Text = "Hệ Thống Quản Lý Cửa Hàng",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(44, 62, 80), // Xanh đen
                Dock = DockStyle.Fill
            };

            pnlContent.Controls.Add(lblTen);
        }

        // Lấy thông tin họ tên và vai trò từ Session để in xuống thanh trạng thái góc dưới
        private void CapNhatThongTinNguoiDung()
        {
            if (Session.DaDangNhap)
            {
                string vaiTro = Session.IsAdmin() ? " Quản Lý" : " Nhân Viên";
                lblStatusNguoiDung.Text = $"  {vaiTro}: {Session.HoTen}  ";
            }
        }

        private void TimerDongHo_Tick(object sender, EventArgs e)
        {
            lblStatusThoiGian.Text =
                $"   {DateTime.Now:dddd, dd/MM/yyyy}   " +
                $"{DateTime.Now:HH:mm:ss}  ";
        }

        // Các hàm gọi Menu
        private void mnuDanhMuc_Click(object sender, EventArgs e) => MoFormCon<FrmDanhMuc>();
        private void mnuSanPham_Click(object sender, EventArgs e) => MoFormCon<FrmSanPham>();
        private void mnuBanHang_Click(object sender, EventArgs e) => MoFormCon<FrmHoaDon>();

        private void mnuThongKe_Click(object sender, EventArgs e) => MoFormCon<FrmThongKe>();
        private void mnuThoat_Click(object sender, EventArgs e) => DangXuat();

        // Xác nhận đăng xuất → xóa session → quay về FormDangNhap.
        private void DangXuat()
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác Nhận Đăng Xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            _timerDongHo.Stop();
            Session.XoaPhien(); // Xóa session toàn cục

            // Mở lại màn hình đăng nhập
            var frmDangNhap = new FrmDangNhap();
            frmDangNhap.Show();

            this.Close(); // Đóng MainForm hiện tại
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Dừng timer và giải phóng tài nguyên khi ứng dụng thoát
            _timerDongHo.Stop();
            _timerDongHo.Dispose();

            // Dispose Form con đang mở (nếu có)
            _formConHienTai?.Dispose();

            Application.Exit();
        }

       private void MainForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnNavDangXuat_Click(object sender, EventArgs e)
        {

        }
    }
}