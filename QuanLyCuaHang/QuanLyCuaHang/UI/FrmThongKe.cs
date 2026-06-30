using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHang.Logic;

namespace QuanLyCuaHang.UI
{
    public partial class FrmThongKe : Form
    {
        private readonly ThongKeBLL _bll = new ThongKeBLL();

        // Lưu DataTable hiện tại để vẽ lại biểu đồ khi Form resize
        private DataTable _dtHienTai = null;

        // Màu sắc cho từng cột biểu đồ (12 tháng – xoay vòng nếu hết)
        private readonly Color[] _mauBieuDo = {
            Color.FromArgb(52, 152, 219),  // Xanh dương
            Color.FromArgb(46, 204, 113),  // Xanh lá
            Color.FromArgb(155, 89, 182),  // Tím
            Color.FromArgb(241, 196, 15),  // Vàng
            Color.FromArgb(230, 126, 34),  // Cam
            Color.FromArgb(231, 76, 60),   // Đỏ
            Color.FromArgb(26, 188, 156),  // Ngọc lam
            Color.FromArgb(52, 73, 94),    // Xám than
            Color.FromArgb(211, 84, 0),    // Cam đậm
            Color.FromArgb(192, 57, 43),   // Đỏ đậm
            Color.FromArgb(142, 68, 173),  // Tím đậm
            Color.FromArgb(39, 174, 96)    // Xanh lá đậm
        };

        public FrmThongKe()
        {
            InitializeComponent();

            this.Load += FrmThongKe_Load;
            btnXem.Click += BtnXem_Click;

            // Đăng ký sự kiện Paint để tự động vẽ lại biểu đồ mỗi khi Panel bị thay đổi kích thước
            pnlBieuDo.Paint += PnlBieuDo_Paint;
            pnlBieuDo.Resize += (s, e) => pnlBieuDo.Invalidate();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            CauHinhDataGridView();
            LoadComboboxNam();
            HienThiTongQuan();

            // Tự động click nút Xem cho năm hiện tại
            if (cboNam.Items.Count > 0)
            {
                cboNam.SelectedIndex = 0;
                BtnXem_Click(null, null);
            }
        }

        private void LoadComboboxNam()
        {
            List<int> lstNam = _bll.GetNamCoData();
            cboNam.DataSource = lstNam;
        }

        // Gọi BLL để lấy 3 con số tổng quát gắn lên Label
        private void HienThiTongQuan()
        {
            var tq = _bll.GetThongKeTongQuan();
            lblTongDoanhThuAll.Text = $"{tq.TongDoanhThu:N0} đ";
            lblTongSP.Text = tq.TongSP.ToString("N0");
            lblTongHoaDon.Text = tq.TongHoaDon.ToString("N0");
        }

        // Người dùng ấn nút Xem Thống Kê
        private void BtnXem_Click(object sender, EventArgs e)
        {
            if (cboNam.SelectedValue == null) return;

            int namChon = (int)cboNam.SelectedValue;

            // Lấy dữ liệu 12 tháng từ BLL
            _dtHienTai = _bll.GetDoanhThuTheoThang(namChon);

            // Đổ lên DataGridView
            dgvThongKe.DataSource = _dtHienTai;
            DatTieuDeCot();

            // Tính tổng năm hiển thị lên Label
            decimal tongNam = 0;
            foreach (DataRow row in _dtHienTai.Rows)
            {
                tongNam += Convert.ToDecimal(row["TongDoanhThu"]);
            }
            lblTongNam.Text = $"TỔNG DOANH THU NĂM {namChon}: {tongNam:N0} VNĐ";

            // Kích hoạt vẽ lại biểu đồ (gọi sự kiện Paint của Panel)
            pnlBieuDo.Invalidate();
        }

        // THUẬT TOÁN VẼ BIỂU ĐỒ CỘT THỦ CÔNG LÊN PANEL
        // Kích hoạt tự động khi gọi pnlBieuDo.Invalidate()
        private void PnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White); // Xóa nền cũ

            if (_dtHienTai == null || _dtHienTai.Rows.Count == 0)
            {
                InThongBaoTrong(g, "Chưa có dữ liệu thống kê để vẽ biểu đồ.");
                return;
            }

            // 1. Tìm giá trị lớn nhất để làm tỷ lệ chia cột (tránh cột vượt quá chiều cao Panel)
            decimal maxDoanhThu = 0;
            foreach (DataRow row in _dtHienTai.Rows)
            {
                decimal dt = Convert.ToDecimal(row["TongDoanhThu"]);
                if (dt > maxDoanhThu) maxDoanhThu = dt;
            }

            if (maxDoanhThu == 0)
            {
                InThongBaoTrong(g, "Doanh thu năm nay bằng 0.");
                return;
            }

            // 2. Tính toán các thông số kích thước hình học
            int padding = 40; // Lề xung quanh biểu đồ
            int workWidth = pnlBieuDo.Width - (padding * 2);
            int workHeight = pnlBieuDo.Height - (padding * 2);

            int soCot = _dtHienTai.Rows.Count; // Mặc định là 12
            int cotRong = (workWidth / soCot) - 10; // Chiều rộng mỗi cột (trừ đi khoảng cách 10px)

            Font fontChu = new Font("Segoe UI", 9, FontStyle.Regular);
            Font fontSo = new Font("Segoe UI", 8, FontStyle.Bold);

            // 3. Vẽ đường trục cơ sở (Trục X)
            g.DrawLine(Pens.Gray, padding, pnlBieuDo.Height - padding, pnlBieuDo.Width - padding, pnlBieuDo.Height - padding);

            // 4. Vòng lặp vẽ từng cột
            for (int i = 0; i < soCot; i++)
            {
                DataRow row = _dtHienTai.Rows[i];
                decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                string thang = row["Thang"].ToString();

                // Tính chiều cao cột theo tỷ lệ % so với Max Doanh Thu
                int cotCao = (int)((doanhThu / maxDoanhThu) * workHeight);
                if (cotCao < 1 && doanhThu > 0) cotCao = 1; // Đảm bảo số > 0 thì cột không bị biến mất

                // Tọa độ vẽ cột (X, Y)
                int x = padding + (i * (cotRong + 10));
                int y = pnlBieuDo.Height - padding - cotCao;

                // Chọn màu xoay vòng
                Brush brushCot = new SolidBrush(_mauBieuDo[i % _mauBieuDo.Length]);

                // Vẽ CỘT HÌNH CHỮ NHẬT
                g.FillRectangle(brushCot, x, y, cotRong, cotCao);

                // In NHÃN THÁNG dưới đáy cột
                SizeF textThangSize = g.MeasureString($"T{thang}", fontChu);
                g.DrawString($"T{thang}", fontChu, Brushes.Black,
                    x + (cotRong - textThangSize.Width) / 2,
                    pnlBieuDo.Height - padding + 5);

                // In SỐ TIỀN trên đỉnh cột (nếu có doanh thu)
                if (doanhThu > 0)
                {
                    string txtTien = FormatTienNgan(doanhThu);
                    SizeF textTienSize = g.MeasureString(txtTien, fontSo);

                    // Nếu chữ dài hơn bề ngang cột, đẩy nó lên cao thêm 1 tí tránh bị đè
                    float yTien = y - textTienSize.Height - 2;

                    g.DrawString(txtTien, fontSo, Brushes.DimGray,
                        x + (cotRong - textTienSize.Width) / 2,
                        yTien);
                }
            }
        }

        // In chữ mờ ở giữa Panel nếu không có số liệu
        private void InThongBaoTrong(Graphics g, string tb)
        {
            Font font = new Font("Segoe UI", 11, FontStyle.Italic);
            SizeF sz = g.MeasureString(tb, font);
            g.DrawString(tb, font, Brushes.LightGray,
                (pnlBieuDo.Width - sz.Width) / 2,
                (pnlBieuDo.Height - sz.Height) / 2);
        }

        // Rút gọn số tiền lớn cho nhãn biểu đồ để không chiếm quá nhiều chỗ.
        // Ví dụ: 1500000 → "1.5M" | 500000 → "500K" | 999 → "999"
        private string FormatTienNgan(decimal tien)
        {
            if (tien >= 1_000_000_000)
                return $"{tien / 1_000_000_000:0.#}B";
            if (tien >= 1_000_000)
                return $"{tien / 1_000_000:0.#}M";
            if (tien >= 1_000)
                return $"{tien / 1_000:0.#}K";
            return tien.ToString("0");
        }

        private void CauHinhDataGridView()
        {
            dgvThongKe.ReadOnly = true;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.MultiSelect = false;
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.RowTemplate.Height = 30;
            dgvThongKe.BorderStyle = BorderStyle.None;

            dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThongKe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvThongKe.EnableHeadersVisualStyles = false;
        }

        private void DatTieuDeCot()
        {
            if (dgvThongKe.Columns["Thang"] != null)
            {
                dgvThongKe.Columns["Thang"].HeaderText = "Tháng";
                dgvThongKe.Columns["Thang"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvThongKe.Columns["SoHoaDon"] != null)
            {
                dgvThongKe.Columns["SoHoaDon"].HeaderText = "Tổng Hóa Đơn";
                dgvThongKe.Columns["SoHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvThongKe.Columns["TongDoanhThu"] != null)
            {
                dgvThongKe.Columns["TongDoanhThu"].HeaderText = "Doanh Thu (VNĐ)";
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
}