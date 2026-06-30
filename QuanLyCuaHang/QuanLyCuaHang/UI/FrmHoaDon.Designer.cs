namespace QuanLyCuaHang.UI
{
    partial class FrmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.splitter = new System.Windows.Forms.SplitContainer();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.pnlThemGio = new System.Windows.Forms.Panel();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.pnlTraiHeader = new System.Windows.Forms.Panel();
            this.lblTraiTieuDe = new System.Windows.Forms.Label();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.pnlThanhToan = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.pnlPhaiHeader = new System.Windows.Forms.Panel();
            this.lblNgayBan = new System.Windows.Forms.Label();
            this.lblNguoiThucHien = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitter)).BeginInit();
            this.splitter.Panel1.SuspendLayout();
            this.splitter.Panel2.SuspendLayout();
            this.splitter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.pnlThemGio.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlTraiHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlThanhToan.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlPhaiHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(10, 10);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 50);
            this.pnlHeader.TabIndex = 0;

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 10);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(354, 37);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "LẬP HÓA ĐƠN BÁN HÀNG";

            // splitter
            this.splitter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitter.Location = new System.Drawing.Point(10, 60);
            this.splitter.Name = "splitter";

            // splitter.Panel1
            this.splitter.Panel1.BackColor = System.Drawing.Color.White;
            this.splitter.Panel1.Controls.Add(this.dgvSanPham);
            this.splitter.Panel1.Controls.Add(this.pnlThemGio);
            this.splitter.Panel1.Controls.Add(this.pnlTimKiem);
            this.splitter.Panel1.Controls.Add(this.pnlTraiHeader);
            this.splitter.Panel1.Padding = new System.Windows.Forms.Padding(5);

            // splitter.Panel2
            this.splitter.Panel2.BackColor = System.Drawing.Color.White;
            this.splitter.Panel2.Controls.Add(this.dgvGioHang);
            this.splitter.Panel2.Controls.Add(this.pnlThanhToan);
            this.splitter.Panel2.Controls.Add(this.pnlPhaiHeader);
            this.splitter.Panel2.Padding = new System.Windows.Forms.Padding(5);
            this.splitter.Size = new System.Drawing.Size(1080, 580);
            this.splitter.SplitterDistance = 450;
            this.splitter.SplitterWidth = 10;
            this.splitter.TabIndex = 1;

            // dgvSanPham
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(5, 95);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.Size = new System.Drawing.Size(440, 420);
            this.dgvSanPham.TabIndex = 2;

            // pnlThemGio
            this.pnlThemGio.Controls.Add(this.btnThemVaoGio);
            this.pnlThemGio.Controls.Add(this.txtSoLuong);
            this.pnlThemGio.Controls.Add(this.lblSoLuong);
            this.pnlThemGio.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlThemGio.Location = new System.Drawing.Point(5, 515);
            this.pnlThemGio.Name = "pnlThemGio";
            this.pnlThemGio.Size = new System.Drawing.Size(440, 60);
            this.pnlThemGio.TabIndex = 3;

            // btnThemVaoGio
            this.btnThemVaoGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnThemVaoGio.FlatAppearance.BorderSize = 0;
            this.btnThemVaoGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoGio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemVaoGio.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoGio.Location = new System.Drawing.Point(160, 14);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.Size = new System.Drawing.Size(180, 32);
            this.btnThemVaoGio.TabIndex = 2;
            this.btnThemVaoGio.Text = ">> Thêm Vào Giỏ >>";
            this.btnThemVaoGio.UseVisualStyleBackColor = false;

            // txtSoLuong
            this.txtSoLuong.Location = new System.Drawing.Point(70, 17);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(80, 29);
            this.txtSoLuong.TabIndex = 1;
            this.txtSoLuong.Text = "1";
            this.txtSoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // lblSoLuong
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(0, 20);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(76, 21);
            this.lblSoLuong.TabIndex = 0;
            this.lblSoLuong.Text = "Số lượng:";

            // pnlTimKiem
            this.pnlTimKiem.Controls.Add(this.btnTim);
            this.pnlTimKiem.Controls.Add(this.txtTimSP);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(5, 45);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.pnlTimKiem.Size = new System.Drawing.Size(440, 50);
            this.pnlTimKiem.TabIndex = 1;

            // btnTim
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(360, 10);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 29);
            this.btnTim.TabIndex = 1;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;

            // txtTimSP
            this.txtTimSP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimSP.Location = new System.Drawing.Point(0, 12);
            this.txtTimSP.Name = "txtTimSP";
            this.txtTimSP.Size = new System.Drawing.Size(350, 29);
            this.txtTimSP.TabIndex = 0;

            // pnlTraiHeader
            this.pnlTraiHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlTraiHeader.Controls.Add(this.lblTraiTieuDe);
            this.pnlTraiHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTraiHeader.Location = new System.Drawing.Point(5, 5);
            this.pnlTraiHeader.Name = "pnlTraiHeader";
            this.pnlTraiHeader.Size = new System.Drawing.Size(440, 40);
            this.pnlTraiHeader.TabIndex = 0;

            // lblTraiTieuDe
            this.lblTraiTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTraiTieuDe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTraiTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTraiTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTraiTieuDe.Name = "lblTraiTieuDe";
            this.lblTraiTieuDe.Size = new System.Drawing.Size(440, 40);
            this.lblTraiTieuDe.TabIndex = 0;
            this.lblTraiTieuDe.Text = " 1. CHỌN SẢN PHẨM TỪ KHO";
            this.lblTraiTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dgvGioHang
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.Location = new System.Drawing.Point(5, 45);
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.RowHeadersWidth = 51;
            this.dgvGioHang.Size = new System.Drawing.Size(610, 420);
            this.dgvGioHang.TabIndex = 1;

            // pnlThanhToan
            this.pnlThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlThanhToan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThanhToan.Controls.Add(this.pnlButtons);
            this.pnlThanhToan.Controls.Add(this.lblTongTien);
            this.pnlThanhToan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlThanhToan.Location = new System.Drawing.Point(5, 465);
            this.pnlThanhToan.Name = "pnlThanhToan";
            this.pnlThanhToan.Size = new System.Drawing.Size(610, 110);
            this.pnlThanhToan.TabIndex = 2;

            // pnlButtons
            this.pnlButtons.Controls.Add(this.btnThanhToan);
            this.pnlButtons.Controls.Add(this.btnHuyDon);
            this.pnlButtons.Controls.Add(this.btnXoaDong);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(0, 68);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(608, 40);
            this.pnlButtons.TabIndex = 1;

            // btnThanhToan
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnThanhToan.Enabled = false;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(408, 0);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(190, 40);
            this.btnThanhToan.TabIndex = 2;
            this.btnThanhToan.Text = "THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = false;

            // btnHuyDon
            this.btnHuyDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnHuyDon.Enabled = false;
            this.btnHuyDon.FlatAppearance.BorderSize = 0;
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.ForeColor = System.Drawing.Color.White;
            this.btnHuyDon.Location = new System.Drawing.Point(120, 5);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(100, 30);
            this.btnHuyDon.TabIndex = 1;
            this.btnHuyDon.Text = "Hủy Đơn";
            this.btnHuyDon.UseVisualStyleBackColor = false;

            // btnXoaDong
            this.btnXoaDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnXoaDong.Enabled = false;
            this.btnXoaDong.FlatAppearance.BorderSize = 0;
            this.btnXoaDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaDong.ForeColor = System.Drawing.Color.White;
            this.btnXoaDong.Location = new System.Drawing.Point(10, 5);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(100, 30);
            this.btnXoaDong.TabIndex = 0;
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.UseVisualStyleBackColor = false;

            // lblTongTien
            this.lblTongTien.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTongTien.Location = new System.Drawing.Point(0, 0);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(608, 60);
            this.lblTongTien.TabIndex = 0;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlPhaiHeader
            this.pnlPhaiHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlPhaiHeader.Controls.Add(this.lblNgayBan);
            this.pnlPhaiHeader.Controls.Add(this.lblNguoiThucHien);
            this.pnlPhaiHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPhaiHeader.Location = new System.Drawing.Point(5, 5);
            this.pnlPhaiHeader.Name = "pnlPhaiHeader";
            this.pnlPhaiHeader.Size = new System.Drawing.Size(610, 40);
            this.pnlPhaiHeader.TabIndex = 0;

            // lblNgayBan
            this.lblNgayBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNgayBan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNgayBan.ForeColor = System.Drawing.Color.DimGray;
            this.lblNgayBan.Location = new System.Drawing.Point(400, 10);
            this.lblNgayBan.Name = "lblNgayBan";
            this.lblNgayBan.Size = new System.Drawing.Size(200, 19);
            this.lblNgayBan.TabIndex = 1;
            this.lblNgayBan.Text = "dd/MM/yyyy HH:mm:ss";
            this.lblNgayBan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblNguoiThucHien
            this.lblNguoiThucHien.AutoSize = true;
            this.lblNguoiThucHien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNguoiThucHien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblNguoiThucHien.Location = new System.Drawing.Point(10, 10);
            this.lblNguoiThucHien.Name = "lblNguoiThucHien";
            this.lblNguoiThucHien.Size = new System.Drawing.Size(154, 23);
            this.lblNguoiThucHien.TabIndex = 0;
            this.lblNguoiThucHien.Text = "Nhân viên: Admin";

            // FrmHoaDon
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmHoaDon";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Lập Hóa Đơn";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.splitter.Panel1.ResumeLayout(false);
            this.splitter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitter)).EndInit();
            this.splitter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.pnlThemGio.ResumeLayout(false);
            this.pnlThemGio.PerformLayout();
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.pnlTraiHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlThanhToan.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlPhaiHeader.ResumeLayout(false);
            this.pnlPhaiHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.SplitContainer splitter;
        private System.Windows.Forms.Panel pnlTraiHeader;
        private System.Windows.Forms.Label lblTraiTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Panel pnlThemGio;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.Panel pnlPhaiHeader;
        private System.Windows.Forms.Label lblNguoiThucHien;
        private System.Windows.Forms.Label lblNgayBan;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Panel pnlThanhToan;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.Button btnThanhToan;
    }
}