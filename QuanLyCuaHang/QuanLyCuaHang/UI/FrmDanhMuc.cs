using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHang.Logic;

namespace QuanLyCuaHang.UI
{
    public partial class FrmDanhMuc : Form
    {
        private readonly DanhMucBLL _bll = new DanhMucBLL();

        public FrmDanhMuc()
        {
            InitializeComponent();
            // Đăng ký sự kiện
            this.Load += FrmDanhMuc_Load;
            dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
        }

        private void FrmDanhMuc_Load(object sender, EventArgs e)
        {
            CauHinhdgv();
            LoadData();
        }

        private void LoadData()
        {
            dgvDanhMuc.DataSource = _bll.GetAll();
            XoaTrang();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDanhMuc.Rows[e.RowIndex];
            txtMaDM.Text = row.Cells["MaDM"].Value.ToString();
            txtTenDM.Text = row.Cells["TenDM"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDM.Text)) return;
            if (_bll.Add(txtTenDM.Text.Trim()))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDM.Text)) return;
            int ma = int.Parse(txtMaDM.Text);
            if (_bll.Update(ma, txtTenDM.Text.Trim()))
            {
                MessageBox.Show("Sửa thành công!");
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDM.Text)) return;
            if (MessageBox.Show("Xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            if (_bll.Delete(int.Parse(txtMaDM.Text)))
            {
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Lỗi: Danh mục đang có sản phẩm!");
            }
        }

        private void XoaTrang()
        {
            txtMaDM.Clear();
            txtTenDM.Clear();
            txtTenDM.Focus();
        }

        private void CauHinhdgv()
        {
            dgvDanhMuc.ReadOnly = true;
            dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Đặt tên cột tiếng Việt
            dgvDanhMuc.DataBindingComplete += (s, e) => {
                if (dgvDanhMuc.Columns["MaDM"] != null) dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã";
                if (dgvDanhMuc.Columns["TenDM"] != null) dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên Danh Mục";
            };
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}