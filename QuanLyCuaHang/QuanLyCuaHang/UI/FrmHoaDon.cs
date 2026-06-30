using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyCuaHang.Data;
using QuanLyCuaHang.Logic;

namespace QuanLyCuaHang.UI
{
    public partial class FrmHoaDon : Form
    {
        private readonly HoaDonBLL _bllHoaDon = new HoaDonBLL();

        // Danh sách lưu trữ các mặt hàng người dùng đã chọn (Giỏ hàng)
        // Đây là dữ liệu tạm trên RAM, chỉ lưu xuống DB khi bấm Thanh Toán.
        private readonly List<ChiTietHoaDonDTO> _gioHang = new List<ChiTietHoaDonDTO>();

        // Timer dùng để cập nhật đồng hồ hiển thị trên hóa đơn (góc phải trên)
        private readonly Timer _timerGio = new Timer { Interval = 1000 };

        public FrmHoaDon()
        {
            InitializeComponent();

            this.Load += FrmHoaDon_Load;

            // Đăng ký sự kiện Click nút
            btnTim.Click += BtnTim_Click;
            btnThemVaoGio.Click += BtnThemVaoGio_Click;
            btnXoaDong.Click += BtnXoaDong_Click;
            btnHuyDon.Click += BtnHuyDon_Click;
            btnThanhToan.Click += BtnThanhToan_Click;

            // Tối ưu nhập liệu bằng bàn phím (nhấn Enter thay vì bấm nút)
            txtTimSP.KeyDown += TxtTimSP_KeyDown;
            txtSoLuong.KeyPress += TxtSoLuong_KeyPress;
            txtSoLuong.KeyDown += TxtSoLuong_KeyDown;

            // Sự kiện DataGridView
            dgvSanPham.CellClick += DgvSanPham_CellClick;
            dgvGioHang.CellClick += DgvGioHang_CellClick;

            _timerGio.Tick += TimerGio_Tick;
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            CauHinhGiaoDien();
            LoadDanhSachSanPham();
            ThietLapThongTinPhienBan();

            _timerGio.Start();
        }

        // Lấy danh sách sản phẩm hiển thị sang lưới bên trái
        // Truyền tuKhoa để lọc nhanh theo Tên hoặc Mã SP
        private void LoadDanhSachSanPham(string tuKhoa = "")
        {
            DataTable dt = _bllHoaDon.GetSanPhamForBanHang(tuKhoa);
            dgvSanPham.DataSource = dt;
            DatTieuDeCotKho();
        }

        // TÌM KIẾM SẢN PHẨM BÊN TRÁI
        private void BtnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachSanPham(txtTimSP.Text.Trim());
        }

        // Nhấn Enter ở ô tìm kiếm sẽ tự động gọi thao tác Tìm
        private void TxtTimSP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnTim_Click(sender, EventArgs.Empty);
            }
        }

        // THÊM SẢN PHẨM VÀO GIỎ HÀNG
        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Khi click chọn SP bên trái, tự động focus ô số lượng để thu ngân gõ số ngay
            if (e.RowIndex >= 0)
            {
                txtSoLuong.Text = "1";
                txtSoLuong.Focus();
                txtSoLuong.SelectAll();
            }
        }

        // Chỉ cho phép gõ số nguyên vào ô Số lượng
        private void TxtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // Nhấn Enter ở ô Số lượng sẽ đẩy hàng qua giỏ bên phải
        private void TxtSoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnThemVaoGio_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn 1 sản phẩm từ danh sách bên trái!", "Nhắc Nhở", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuongMua) || soLuongMua <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ!", "Lỗi Nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            // Lấy thông tin dòng sản phẩm được chọn trên DataGridView
            DataGridViewRow row = dgvSanPham.CurrentRow;
            int maSP = Convert.ToInt32(row.Cells["MaSP"].Value);
            string tenSP = row.Cells["TenSP"].Value.ToString();
            decimal donGia = Convert.ToDecimal(row.Cells["GiaBan"].Value);
            int tonKho = Convert.ToInt32(row.Cells["SoLuongTon"].Value);

            // Kiểm tra số lượng tồn kho so với tổng số đã có trong giỏ
            var spTrongGio = _gioHang.FirstOrDefault(x => x.MaSP == maSP);
            int tongDangMua = soLuongMua + (spTrongGio?.SoLuong ?? 0);

            if (tongDangMua > tonKho)
            {
                MessageBox.Show($"Kho chỉ còn {tonKho} sản phẩm, không đủ để bán thêm!", "Hết Hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu mặt hàng đã có trong giỏ thì cộng dồn số lượng, chưa có thì thêm mới
            if (spTrongGio != null)
            {
                spTrongGio.SoLuong += soLuongMua;
            }
            else
            {
                _gioHang.Add(new ChiTietHoaDonDTO(maSP, tenSP, soLuongMua, donGia));
            }

            // Hiển thị lại giỏ hàng và tính tổng tiền
            CapNhatGioHangUI();
        }

        // THAO TÁC TRÊN GIỎ HÀNG (BÊN PHẢI)
        private void DgvGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nút xóa chỉ bật lên khi người dùng thực sự chọn 1 dòng trong giỏ hàng
            btnXoaDong.Enabled = dgvGioHang.CurrentRow != null;
        }

        // Xóa một mặt hàng khỏi giỏ
        private void BtnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null) return;

            int maSP = Convert.ToInt32(dgvGioHang.CurrentRow.Cells["MaSP"].Value);
            var item = _gioHang.FirstOrDefault(x => x.MaSP == maSP);

            if (item != null)
            {
                _gioHang.Remove(item);
                CapNhatGioHangUI();
            }
        }

        // Xóa toàn bộ giỏ hàng, hủy bỏ giao dịch đang dở dang
        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0) return;

            var xacNhan = MessageBox.Show("Bạn có chắc chắn muốn hủy giỏ hàng hiện tại?", "Xác Nhận Hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.Yes)
            {
                LamMoiPhienBanHang();
            }
        }

        // THANH TOÁN VÀ LƯU HÓA ĐƠN
        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống! Vui lòng chọn sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tongTien = _gioHang.Sum(x => x.ThanhTien);

            // DÙNG SESSION để lấy thông tin người dùng đang đăng nhập
            if (!Session.DaDangNhap)
            {
                MessageBox.Show("Lỗi: Không xác định được nhân viên thao tác.", "Lỗi Phân Quyền", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show($"Xác nhận thanh toán hóa đơn với tổng tiền: {tongTien:N0} VNĐ?", "Thanh Toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            HoaDonDTO hd = new HoaDonDTO
            {
                TongTien = tongTien,
                MaND = Session.TaiKhoanHienTai.MaTK // Đổi lại thành lấy ID từ Session
            };

            // Gọi BLL để thực hiện lưu Transaction (Hóa đơn + Chi tiết + Trừ Kho)
            var (ThanhCong, MaHD) = _bllHoaDon.LuuHoaDon(hd, _gioHang);

            if (ThanhCong)
            {
                MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {MaHD}", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Dọn dẹp màn hình chuẩn bị cho khách tiếp theo
                LamMoiPhienBanHang();
            }
        }

        // CÁC HÀM XỬ LÝ GIAO DIỆN

        // Vẽ lại danh sách giỏ hàng và cập nhật tổng tiền
        private void CapNhatGioHangUI()
        {
            // Reset Data source để DataGridView chủ động render lại thay đổi
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang;

            DatTieuDeCotGioHang();

            // Tính và in tổng tiền
            decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"{tongTien:N0} đ";

            // Khóa nút xóa nếu không chọn dòng
            btnXoaDong.Enabled = false;

            // Chỉ bật nút Thanh Toán khi có hàng trong giỏ
            bool coHang = _gioHang.Count > 0;
            btnThanhToan.Enabled = coHang;
            btnHuyDon.Enabled = coHang;

            // Reset sẵn ô số lượng về 1 và đưa con trỏ về ô tìm kiếm
            txtSoLuong.Text = "1";
            txtTimSP.Focus();
        }

        // Gọi sau khi thanh toán xong hoặc nhấn nút Hủy đơn
        private void LamMoiPhienBanHang()
        {
            _gioHang.Clear();
            CapNhatGioHangUI();

            txtTimSP.Clear();
            // Lấy lại danh sách SP để cập nhật cột tồn kho mới nhất
            LoadDanhSachSanPham();
        }

        // In tên thu ngân phụ trách ca này
        private void ThietLapThongTinPhienBan()
        {
            // DÙNG SESSION để in tên nhân viên
            lblNguoiThucHien.Text = Session.HoTen != "" ? Session.HoTen : "Không xác định";
            TimerGio_Tick(null, null);
        }

        private void TimerGio_Tick(object sender, EventArgs e)
        {
            lblNgayBan.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void CauHinhGiaoDien()
        {
            dgvSanPham.ReadOnly = true;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvSanPham.RowTemplate.Height = 30;

            ApDungHeaderStyle(dgvSanPham, Color.FromArgb(41, 128, 185));

            dgvGioHang.ReadOnly = true;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.MultiSelect = false;
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.RowHeadersVisible = false;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvGioHang.RowTemplate.Height = 30;

            ApDungHeaderStyle(dgvGioHang, Color.FromArgb(39, 174, 96));
        }

        // Áp dụng style header đồng nhất cho DataGridView.
        private void ApDungHeaderStyle(DataGridView dgv, Color mauNenHeader)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = mauNenHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 34;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void DatTieuDeCotKho()
        {
            if (dgvSanPham.Columns["MaSP"] != null)
            {
                dgvSanPham.Columns["MaSP"].HeaderText = "Mã";
                dgvSanPham.Columns["MaSP"].Width = 50;
            }
            if (dgvSanPham.Columns["TenSP"] != null)
            {
                dgvSanPham.Columns["TenSP"].HeaderText = "Tên SP";
                dgvSanPham.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvSanPham.Columns["GiaBan"] != null)
            {
                dgvSanPham.Columns["GiaBan"].HeaderText = "Giá Bán";
                dgvSanPham.Columns["GiaBan"].Width = 100;
                dgvSanPham.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgvSanPham.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvSanPham.Columns["SoLuongTon"] != null)
            {
                dgvSanPham.Columns["SoLuongTon"].HeaderText = "Tồn";
                dgvSanPham.Columns["SoLuongTon"].Width = 50;
                dgvSanPham.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void DatTieuDeCotGioHang()
        {
            // Ẩn các ID tham chiếu nội bộ đi cho gọn màn hình
            if (dgvGioHang.Columns["MaCTHD"] != null) dgvGioHang.Columns["MaCTHD"].Visible = false;
            if (dgvGioHang.Columns["MaHD"] != null) dgvGioHang.Columns["MaHD"].Visible = false;

            if (dgvGioHang.Columns["MaSP"] != null)
            {
                dgvGioHang.Columns["MaSP"].HeaderText = "Mã";
                dgvGioHang.Columns["MaSP"].Width = 50;
            }
            if (dgvGioHang.Columns["TenSP"] != null)
            {
                dgvGioHang.Columns["TenSP"].HeaderText = "Tên SP";
                dgvGioHang.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvGioHang.Columns["SoLuong"] != null)
            {
                dgvGioHang.Columns["SoLuong"].HeaderText = "SL";
                dgvGioHang.Columns["SoLuong"].Width = 40;
                dgvGioHang.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvGioHang.Columns["DonGia"] != null)
            {
                dgvGioHang.Columns["DonGia"].HeaderText = "Đơn Giá";
                dgvGioHang.Columns["DonGia"].Width = 90;
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvGioHang.Columns["ThanhTien"] != null)
            {
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                dgvGioHang.Columns["ThanhTien"].Width = 100;
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // Giải phóng timer khi đóng form.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timerGio.Stop();
            _timerGio.Dispose();
            base.OnFormClosed(e);
        }
    }
}