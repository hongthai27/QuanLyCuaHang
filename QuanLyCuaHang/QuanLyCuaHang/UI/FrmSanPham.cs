using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHang.Data;
using QuanLyCuaHang.Logic;

namespace QuanLyCuaHang.UI
{
    public partial class FrmSanPham : Form
    {
        private readonly SanPhamBLL _bllSanPham = new SanPhamBLL();
        private readonly DanhMucBLL _bllDanhMuc = new DanhMucBLL();

        public FrmSanPham()
        {
            InitializeComponent();

            this.Load += FrmSanPham_Load;

            dgvSanPham.CellClick += dgvSanPham_CellClick;
            dgvSanPham.CellClick += dgvSanPham_CellClick;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.Click += (s, e) => { LoadData(); XoaTrang(); };

            txtGiaBan.KeyPress += TxtGiaBan_KeyPress;
            txtSoLuong.KeyPress += TxtSoLuong_KeyPress;

            btnTimKiem.Click += btnTimKiem_Click;
            btnResetTimKiem.Click += btnResetTimKiem_Click;

            txtTimTen.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnTimKiem_Click(s, EventArgs.Empty);
            };
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            CauHinhDataGridView();
            LoadDanhMuc();
            LoadData();
        }

        // Tải danh mục vào ComboBox nhập liệu và ComboBox tìm kiếm
        private void LoadDanhMuc()
        {
            DataTable dtDanhMuc = _bllDanhMuc.GetAllForComboBox();

            cboDanhMuc.DataSource = dtDanhMuc;
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
            cboDanhMuc.SelectedIndex = -1;

            DataTable dtTimKiem = dtDanhMuc.Copy();

            DataRow dongTatCa = dtTimKiem.NewRow();
            dongTatCa["MaDM"] = 0;
            dongTatCa["TenDM"] = "-- Tất cả --";
            dtTimKiem.Rows.InsertAt(dongTatCa, 0);

            cboTimDanhMuc.DataSource = dtTimKiem;
            cboTimDanhMuc.DisplayMember = "TenDM";
            cboTimDanhMuc.ValueMember = "MaDM";
            cboTimDanhMuc.SelectedIndex = 0;
        }

        // Load dữ liệu lên lưới (DataGridView)
        private void LoadData()
        {
            DataTable dt = _bllSanPham.GetAll();
            dgvSanPham.DataSource = dt;

            DatTieuDeCot();
            TomauTonKhoThap();

            lblKetQua.Text = $"Tổng: {dt.Rows.Count} sản phẩm";
            lblKetQua.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);

            XoaTrang();
        }

        // Bấm vào 1 dòng trên lưới -> đổ dữ liệu ngược lên textbox
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSanPham.Rows.Count == 0) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

            txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
            txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
            txtSoLuong.Text = row.Cells["SoLuongTon"].Value?.ToString();

            if (decimal.TryParse(row.Cells["GiaBan"].Value?.ToString(), out decimal gia))
                txtGiaBan.Text = gia.ToString("N0");

            if (row.Cells["MaDM"].Value != null)
                cboDanhMuc.SelectedValue = (int)row.Cells["MaDM"].Value;
        }

        // Thêm sản phẩm mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            if (sp == null) return; // Validation failed

            bool ketQua = _bllSanPham.Add(sp);
            if (ketQua)
            {
                MessageBox.Show($"Đã thêm sản phẩm \"{sp.TenSP}\" thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        // Cập nhật sản phẩm
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm từ danh sách cần sửa!", "Chưa Chọn Sản Phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SanPhamDTO sp = LayDuLieuTuForm();
            if (sp == null) return;

            sp.MaSP = int.Parse(txtMaSP.Text);

            DialogResult xacNhan = MessageBox.Show($"Xác nhận cập nhật sản phẩm \"{sp.TenSP}\"?", "Xác Nhận Sửa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan != DialogResult.Yes) return;

            bool ketQua = _bllSanPham.Update(sp);
            if (ketQua)
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        // Xóa sản phẩm
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm từ danh sách cần xóa!", "Chưa Chọn Sản Phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maSP = int.Parse(txtMaSP.Text);
            string tenSP = txtTenSP.Text;

            DialogResult xacNhan = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm \"{tenSP}\" không?\nHành động này không thể hoàn tác!", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes) return;

            bool ketQua = _bllSanPham.Delete(maSP);
            if (ketQua)
            {
                MessageBox.Show($"Đã xóa sản phẩm \"{tenSP}\" thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        // Tìm kiếm đa điều kiện
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimTen.Text.Trim();
            int maDM = 0;
            if (cboTimDanhMuc.SelectedValue != null)
            {
                int.TryParse(cboTimDanhMuc.SelectedValue.ToString(), out maDM);
            }

            DataTable ketQua = _bllSanPham.Search(tuKhoa, maDM);

            dgvSanPham.DataSource = ketQua;
            DatTieuDeCot();
            TomauTonKhoThap();

            int soLuong = ketQua.Rows.Count;
            if (soLuong == 0)
            {
                lblKetQua.Text = "Không tìm thấy sản phẩm nào phù hợp.";
                lblKetQua.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43); // Đỏ
            }
            else
            {
                string moTaTieuChi = XayMoTaTieuChi(tuKhoa, maDM);
                lblKetQua.Text = $"Tìm thấy {soLuong} sản phẩm{moTaTieuChi}";
                lblKetQua.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96); // Xanh lá
            }

            XoaTrang();
        }

        private void btnResetTimKiem_Click(object sender, EventArgs e)
        {
            txtTimTen.Clear();
            cboTimDanhMuc.SelectedIndex = 0; // Về "-- Tất cả --"
            LoadData();
            txtTimTen.Focus();
        }

        // Hỗ trợ sinh câu mô tả kết quả tìm kiếm cho Label
        private string XayMoTaTieuChi(string tuKhoa, int maDM)
        {
            var phanMoTa = new System.Collections.Generic.List<string>();

            if (!string.IsNullOrEmpty(tuKhoa))
                phanMoTa.Add($"tên chứa \"{tuKhoa}\"");

            if (maDM > 0 && cboTimDanhMuc.SelectedItem != null)
            {
                string tenDM = cboTimDanhMuc.Text;
                phanMoTa.Add($"danh mục \"{tenDM}\"");
            }

            return phanMoTa.Count > 0 ? $" ({string.Join(", ", phanMoTa)})" : "";
        }

        // Hàm chung: Thu thập dữ liệu từ TextBox và trả về DTO
        private SanPhamDTO LayDuLieuTuForm()
        {
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!", "Thiếu Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return null;
            }

            string giaBanStr = txtGiaBan.Text.Replace(",", "").Trim();
            if (!decimal.TryParse(giaBanStr, out decimal giaBan) || giaBan <= 0)
            {
                MessageBox.Show("Giá bán phải là số và lớn hơn 0!\nVí dụ: 200000 hoặc 200,000", "Sai Định Dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                txtGiaBan.SelectAll();
                return null;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên không âm!\nVí dụ: 0, 10, 50", "Sai Định Dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                txtSoLuong.SelectAll();
                return null;
            }

            if (cboDanhMuc.SelectedValue == null || cboDanhMuc.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục cho sản phẩm!", "Thiếu Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDanhMuc.Focus();
                return null;
            }

            int maDM = (int)cboDanhMuc.SelectedValue;

            return new SanPhamDTO
            {
                TenSP = txtTenSP.Text.Trim(),
                GiaBan = giaBan,
                SoLuongTon = soLuong,
                MaDM = maDM
            };
        }

        private void XoaTrang()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtGiaBan.Clear();
            txtSoLuong.Clear();
            cboDanhMuc.SelectedIndex = -1;
            txtTenSP.Focus();
        }

        // Định dạng cột trên DataGridView
        private void DatTieuDeCot()
        {
            var cols = dgvSanPham.Columns;

            if (cols.Contains("MaSP"))
            { cols["MaSP"].HeaderText = "Mã SP"; cols["MaSP"].Width = 65; }

            if (cols.Contains("TenSP"))
            { cols["TenSP"].HeaderText = "Tên Sản Phẩm"; cols["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }

            if (cols.Contains("GiaBan"))
            {
                cols["GiaBan"].HeaderText = "Giá Bán (VNĐ)";
                cols["GiaBan"].Width = 140;
                cols["GiaBan"].DefaultCellStyle.Format = "N0";
                cols["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (cols.Contains("SoLuongTon"))
            {
                cols["SoLuongTon"].HeaderText = "Tồn Kho";
                cols["SoLuongTon"].Width = 85;
                cols["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (cols.Contains("TenDM"))
            { cols["TenDM"].HeaderText = "Danh Mục"; cols["TenDM"].Width = 130; }

            if (cols.Contains("MaDM"))
                cols["MaDM"].Visible = false;
        }

        // Đổi màu cảnh báo hàng sắp hết
        private void TomauTonKhoThap()
        {
            foreach (DataGridViewRow row in dgvSanPham.Rows)
            {
                if (row.Cells["SoLuongTon"].Value == null) continue;

                int tonKho = Convert.ToInt32(row.Cells["SoLuongTon"].Value);

                if (tonKho == 0) // Hết hàng -> Nền Đỏ
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
                    row.DefaultCellStyle.ForeColor = Color.White;
                    row.DefaultCellStyle.Font = new Font(dgvSanPham.Font, FontStyle.Bold);
                }
                else if (tonKho < 5) // Sắp hết -> Nền Vàng nhạt
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 77, 14);
                }
                else // Bình thường
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
                    row.DefaultCellStyle.Font = dgvSanPham.Font;
                }
            }
        }

        private void CauHinhDataGridView()
        {
            dgvSanPham.ReadOnly = true;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.GridColor = Color.FromArgb(230, 230, 230);

            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.ColumnHeadersHeight = 36;
            dgvSanPham.RowTemplate.Height = 28;
        }

        // txtGiaBan: Chỉ cho phép nhập chữ số (0-9) và dấu phẩy.
        private void TxtGiaBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool hopLe = char.IsDigit(e.KeyChar) || e.KeyChar == ',' || e.KeyChar == (char)Keys.Back;
            if (!hopLe) e.Handled = true;
        }

        // txtSoLuong: Chỉ cho phép nhập số nguyên không âm.
        private void TxtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool hopLe = char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back;
            if (!hopLe) e.Handled = true;
        }

        private void FrmSanPham_Load_1(object sender, EventArgs e)
        {

        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}