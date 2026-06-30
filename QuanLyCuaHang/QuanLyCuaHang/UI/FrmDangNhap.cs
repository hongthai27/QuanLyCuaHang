using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHang.Logic;

namespace QuanLyCuaHang.UI
{
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanBLL _bll = new TaiKhoanBLL();

        private int _soLanSai = 0;
        private const int GIOI_HAN_SAI = 3;
        private const int THOI_GIAN_KHOA = 30;
        private int _giayConLai = 0;
        private readonly Timer _timerKhoa = new Timer { Interval = 1000 };

        public FrmDangNhap()
        {
            InitializeComponent();
            btnDangNhap.Click += btnDangNhap_Click;
            btnThoat.Click += btnThoat_Click;
            txtMatKhau.KeyDown += txtMatKhau_KeyDown;

            _timerKhoa.Tick += timerKhoa_Tick;
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;
            lblLoi.Text = "";
            lblDemNguoc.Visible = false;
        }
        // Xử lý Đăng Nhập
        private void btnDangNhap_Click(object sender, EventArgs e) => ThucHienDangNhap();
        private void BtnDangNhap_Click(object sender, EventArgs e) => ThucHienDangNhap();

        private void ThucHienDangNhap()
        {
            lblLoi.Text = "";
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                HienThiLoi("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", txtTenDN);
                return;
            }

            var taiKhoan = _bll.DangNhap(tenDN, matKhau);

            if (taiKhoan != null)
            {
                Session.BatDauPhien(taiKhoan);
                var mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                _soLanSai++;
                if (_soLanSai >= GIOI_HAN_SAI)
                {
                    KhoaDangNhap();
                }
                else
                {
                    int conLai = GIOI_HAN_SAI - _soLanSai;
                    HienThiLoi($"Sai thông tin đăng nhập! (Còn {conLai} lần thử)", txtMatKhau);
                    txtMatKhau.SelectAll();
                }
            }
        }

        // Xử lý nút Thoát
        private void btnThoat_Click(object sender, EventArgs e) => Application.Exit();
        private void BtnThoat_Click(object sender, EventArgs e) => Application.Exit();

        // Xử lý nhấn Enter ở ô mật khẩu
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e) => XuLyAnEnter(e);
        private void TxtMatKhau_KeyDown(object sender, KeyEventArgs e) => XuLyAnEnter(e);

        private void XuLyAnEnter(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (btnDangNhap.Enabled)
                    ThucHienDangNhap();
            }
        }

        // Khóa đăng nhập khi sai quá 3 lần
        private void KhoaDangNhap()
        {
            btnDangNhap.Enabled = false;
            btnDangNhap.BackColor = Color.Gray;
            txtTenDN.Enabled = false;
            txtMatKhau.Enabled = false;

            _giayConLai = THOI_GIAN_KHOA;
            lblDemNguoc.Visible = true;
            lblDemNguoc.Text = $"Thử lại sau: {_giayConLai} giây";
            lblDemNguoc.ForeColor = Color.FromArgb(192, 57, 43);

            HienThiLoi("Bạn đã nhập sai quá nhiều lần. Hệ thống tạm khóa.");
            _timerKhoa.Start();
        }

        // Đếm ngược mở khóa
        private void timerKhoa_Tick(object sender, EventArgs e) => XuLyDemNguoc();
        

        private void XuLyDemNguoc()
        {
            _giayConLai--;
            lblDemNguoc.Text = $"Thử lại sau: {_giayConLai} giây";

            if (_giayConLai <= 0)
            {
                _timerKhoa.Stop();
                _soLanSai = 0;

                btnDangNhap.Enabled = true;
                btnDangNhap.BackColor = Color.FromArgb(52, 152, 219);
                txtTenDN.Enabled = true;
                txtMatKhau.Enabled = true;

                lblLoi.Text = "";
                lblDemNguoc.Visible = false;

                txtTenDN.Focus();
            }
        }

        private void HienThiLoi(string thongBao, Control controlFocus = null)
        {
            lblLoi.Text = thongBao;
            lblLoi.ForeColor = Color.FromArgb(192, 57, 43);
            controlFocus?.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timerKhoa.Stop();
            _timerKhoa.Dispose();
            base.OnFormClosed(e);
        }

        private void pnlNen_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}