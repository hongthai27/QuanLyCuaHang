namespace QuanLyCuaHang.UI
{
    partial class FrmThongKe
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
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblTitle3 = new System.Windows.Forms.Label();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.lblTitle1 = new System.Windows.Forms.Label();
            this.lblTongHoaDon = new System.Windows.Forms.Label();
            this.lblTongSP = new System.Windows.Forms.Label();
            this.lblTongDoanhThuAll = new System.Windows.Forms.Label();
            this.btnXem = new System.Windows.Forms.Button();
            this.cboNam = new System.Windows.Forms.ComboBox();
            this.lblNam = new System.Windows.Forms.Label();
            this.lblTongNam = new System.Windows.Forms.Label();
            this.dgvThongKe = new System.Windows.Forms.DataGridView();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.splitter = new System.Windows.Forms.SplitContainer();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitter)).BeginInit();
            this.splitter.Panel1.SuspendLayout();
            this.splitter.Panel2.SuspendLayout();
            this.splitter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToolbar.Controls.Add(this.lblTitle3);
            this.pnlToolbar.Controls.Add(this.lblTitle2);
            this.pnlToolbar.Controls.Add(this.lblTitle1);
            this.pnlToolbar.Controls.Add(this.lblTongHoaDon);
            this.pnlToolbar.Controls.Add(this.lblTongSP);
            this.pnlToolbar.Controls.Add(this.lblTongDoanhThuAll);
            this.pnlToolbar.Controls.Add(this.btnXem);
            this.pnlToolbar.Controls.Add(this.cboNam);
            this.pnlToolbar.Controls.Add(this.lblNam);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(984, 80);
            this.pnlToolbar.TabIndex = 0;
            // 
            // lblTitle3
            // 
            this.lblTitle3.AutoSize = true;
            this.lblTitle3.ForeColor = System.Drawing.Color.Gray;
            this.lblTitle3.Location = new System.Drawing.Point(750, 15);
            this.lblTitle3.Name = "lblTitle3";
            this.lblTitle3.Size = new System.Drawing.Size(110, 21);
            this.lblTitle3.TabIndex = 7;
            this.lblTitle3.Text = "Tổng hóa đơn:";
            // 
            // lblTitle2
            // 
            this.lblTitle2.AutoSize = true;
            this.lblTitle2.ForeColor = System.Drawing.Color.Gray;
            this.lblTitle2.Location = new System.Drawing.Point(601, 14);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(118, 21);
            this.lblTitle2.TabIndex = 5;
            this.lblTitle2.Text = "Tổng mặt hàng:";
            // 
            // lblTitle1
            // 
            this.lblTitle1.AutoSize = true;
            this.lblTitle1.ForeColor = System.Drawing.Color.Gray;
            this.lblTitle1.Location = new System.Drawing.Point(409, 14);
            this.lblTitle1.Name = "lblTitle1";
            this.lblTitle1.Size = new System.Drawing.Size(132, 21);
            this.lblTitle1.TabIndex = 3;
            this.lblTitle1.Text = "Tổng DT toàn cục:";
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.AutoSize = true;
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.lblTongHoaDon.Location = new System.Drawing.Point(750, 35);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(24, 28);
            this.lblTongHoaDon.TabIndex = 8;
            this.lblTongHoaDon.Text = "0";
            // 
            // lblTongSP
            // 
            this.lblTongSP.AutoSize = true;
            this.lblTongSP.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongSP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTongSP.Location = new System.Drawing.Point(600, 35);
            this.lblTongSP.Name = "lblTongSP";
            this.lblTongSP.Size = new System.Drawing.Size(24, 28);
            this.lblTongSP.TabIndex = 6;
            this.lblTongSP.Text = "0";
            // 
            // lblTongDoanhThuAll
            // 
            this.lblTongDoanhThuAll.AutoSize = true;
            this.lblTongDoanhThuAll.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThuAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblTongDoanhThuAll.Location = new System.Drawing.Point(417, 35);
            this.lblTongDoanhThuAll.Name = "lblTongDoanhThuAll";
            this.lblTongDoanhThuAll.Size = new System.Drawing.Size(43, 28);
            this.lblTongDoanhThuAll.TabIndex = 4;
            this.lblTongDoanhThuAll.Text = "0 đ";
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnXem.FlatAppearance.BorderSize = 0;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(247, 24);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(142, 30);
            this.btnXem.TabIndex = 2;
            this.btnXem.Text = "XEM THỐNG KÊ";
            this.btnXem.UseVisualStyleBackColor = false;
            // 
            // cboNam
            // 
            this.cboNam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboNam.FormattingEnabled = true;
            this.cboNam.Location = new System.Drawing.Point(115, 23);
            this.cboNam.Name = "cboNam";
            this.cboNam.Size = new System.Drawing.Size(120, 31);
            this.cboNam.TabIndex = 1;
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNam.Location = new System.Drawing.Point(20, 28);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(95, 21);
            this.lblNam.TabIndex = 0;
            this.lblNam.Text = "Chọn Năm:";
            // 
            // lblTongNam
            // 
            this.lblTongNam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.lblTongNam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTongNam.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTongNam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTongNam.Location = new System.Drawing.Point(0, 521);
            this.lblTongNam.Name = "lblTongNam";
            this.lblTongNam.Size = new System.Drawing.Size(984, 40);
            this.lblTongNam.TabIndex = 1;
            this.lblTongNam.Text = "TỔNG DOANH THU NĂM: 0 VNĐ";
            this.lblTongNam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvThongKe
            // 
            this.dgvThongKe.BackgroundColor = System.Drawing.Color.White;
            this.dgvThongKe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThongKe.Location = new System.Drawing.Point(10, 10);
            this.dgvThongKe.Name = "dgvThongKe";
            this.dgvThongKe.RowHeadersWidth = 51;
            this.dgvThongKe.Size = new System.Drawing.Size(380, 421);
            this.dgvThongKe.TabIndex = 0;
            // 
            // pnlBieuDo
            // 
            this.pnlBieuDo.BackColor = System.Drawing.Color.White;
            this.pnlBieuDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDo.Location = new System.Drawing.Point(10, 10);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Size = new System.Drawing.Size(560, 421);
            this.pnlBieuDo.TabIndex = 0;
            // 
            // splitter
            // 
            this.splitter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitter.Location = new System.Drawing.Point(0, 80);
            this.splitter.Name = "splitter";
            // 
            // splitter.Panel1
            // 
            this.splitter.Panel1.Controls.Add(this.dgvThongKe);
            this.splitter.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splitter.Panel2
            // 
            this.splitter.Panel2.Controls.Add(this.pnlBieuDo);
            this.splitter.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitter.Size = new System.Drawing.Size(984, 441);
            this.splitter.SplitterDistance = 400;
            this.splitter.TabIndex = 2;
            // 
            // FrmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.lblTongNam);
            this.Controls.Add(this.pnlToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thống Kê Doanh Thu";
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.splitter.Panel1.ResumeLayout(false);
            this.splitter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitter)).EndInit();
            this.splitter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // Khai báo biến
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.ComboBox cboNam;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DataGridView dgvThongKe;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.Label lblTongNam;
        private System.Windows.Forms.SplitContainer splitter;
        private System.Windows.Forms.Label lblTongDoanhThuAll;
        private System.Windows.Forms.Label lblTongSP;
        private System.Windows.Forms.Label lblTongHoaDon;
        private System.Windows.Forms.Label lblTitle1;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.Label lblTitle3;
    }
}