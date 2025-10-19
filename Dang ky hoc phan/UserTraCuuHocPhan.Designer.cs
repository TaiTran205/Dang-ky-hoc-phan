namespace Dang_ky_hoc_phan
{
    partial class ucTCHP
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTraCuu = new System.Windows.Forms.Panel();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtNoiDungTimKiem = new System.Windows.Forms.TextBox();
            this.cboLoaiTraCuu = new System.Windows.Forms.ComboBox();
            this.lblTCHP = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.grdKetQua = new System.Windows.Forms.DataGridView();
            this.colDenNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTuNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiHan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiangVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThongTin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTenHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlTraCuu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdKetQua)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTraCuu
            // 
            this.pnlTraCuu.Controls.Add(this.btnTimKiem);
            this.pnlTraCuu.Controls.Add(this.txtNoiDungTimKiem);
            this.pnlTraCuu.Controls.Add(this.cboLoaiTraCuu);
            this.pnlTraCuu.Controls.Add(this.lblTCHP);
            this.pnlTraCuu.Controls.Add(this.flowLayoutPanel1);
            this.pnlTraCuu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTraCuu.Location = new System.Drawing.Point(0, 0);
            this.pnlTraCuu.Name = "pnlTraCuu";
            this.pnlTraCuu.Size = new System.Drawing.Size(686, 72);
            this.pnlTraCuu.TabIndex = 0;
            this.pnlTraCuu.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(514, 45);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(82, 24);
            this.btnTimKiem.TabIndex = 5;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // txtNoiDungTimKiem
            // 
            this.txtNoiDungTimKiem.Location = new System.Drawing.Point(198, 45);
            this.txtNoiDungTimKiem.Name = "txtNoiDungTimKiem";
            this.txtNoiDungTimKiem.Size = new System.Drawing.Size(289, 22);
            this.txtNoiDungTimKiem.TabIndex = 4;
            this.txtNoiDungTimKiem.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cboLoaiTraCuu
            // 
            this.cboLoaiTraCuu.FormattingEnabled = true;
            this.cboLoaiTraCuu.Items.AddRange(new object[] {
            "Mã học phần",
            "Tên học phần"});
            this.cboLoaiTraCuu.Location = new System.Drawing.Point(1, 43);
            this.cboLoaiTraCuu.Name = "cboLoaiTraCuu";
            this.cboLoaiTraCuu.Size = new System.Drawing.Size(191, 24);
            this.cboLoaiTraCuu.TabIndex = 3;
            // 
            // lblTCHP
            // 
            this.lblTCHP.AutoSize = true;
            this.lblTCHP.BackColor = System.Drawing.Color.SteelBlue;
            this.lblTCHP.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTCHP.ForeColor = System.Drawing.Color.White;
            this.lblTCHP.Location = new System.Drawing.Point(0, 11);
            this.lblTCHP.Name = "lblTCHP";
            this.lblTCHP.Size = new System.Drawing.Size(192, 25);
            this.lblTCHP.TabIndex = 2;
            this.lblTCHP.Text = "TRA CỨU HỌC PHẦN";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(686, 8);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // grdKetQua
            // 
            this.grdKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdKetQua.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colMaHP,
            this.ColTenHP,
            this.colTenLHP,
            this.colSTC,
            this.colLoai,
            this.colThongTin,
            this.colGiangVien,
            this.colGioiHan,
            this.colTuNgay,
            this.colDenNgay});
            this.grdKetQua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdKetQua.Location = new System.Drawing.Point(0, 0);
            this.grdKetQua.Name = "grdKetQua";
            this.grdKetQua.RowHeadersWidth = 51;
            this.grdKetQua.RowTemplate.Height = 24;
            this.grdKetQua.Size = new System.Drawing.Size(686, 441);
            this.grdKetQua.TabIndex = 6;
            // 
            // colDenNgay
            // 
            this.colDenNgay.HeaderText = "Đến ngày";
            this.colDenNgay.MinimumWidth = 6;
            this.colDenNgay.Name = "colDenNgay";
            this.colDenNgay.Width = 125;
            // 
            // colTuNgay
            // 
            this.colTuNgay.HeaderText = "Từ ngày";
            this.colTuNgay.MinimumWidth = 6;
            this.colTuNgay.Name = "colTuNgay";
            this.colTuNgay.Width = 125;
            // 
            // colGioiHan
            // 
            this.colGioiHan.HeaderText = "Giới hạn";
            this.colGioiHan.MinimumWidth = 6;
            this.colGioiHan.Name = "colGioiHan";
            this.colGioiHan.Width = 125;
            // 
            // colGiangVien
            // 
            this.colGiangVien.HeaderText = "Giảng viên";
            this.colGiangVien.MinimumWidth = 6;
            this.colGiangVien.Name = "colGiangVien";
            this.colGiangVien.Width = 125;
            // 
            // colThongTin
            // 
            this.colThongTin.HeaderText = "Thông tin";
            this.colThongTin.MinimumWidth = 6;
            this.colThongTin.Name = "colThongTin";
            this.colThongTin.Width = 125;
            // 
            // colLoai
            // 
            this.colLoai.HeaderText = "Loại";
            this.colLoai.MinimumWidth = 6;
            this.colLoai.Name = "colLoai";
            this.colLoai.Width = 125;
            // 
            // colSTC
            // 
            this.colSTC.HeaderText = "STC";
            this.colSTC.MinimumWidth = 6;
            this.colSTC.Name = "colSTC";
            this.colSTC.Width = 125;
            // 
            // colTenLHP
            // 
            this.colTenLHP.HeaderText = "Tên LHP";
            this.colTenLHP.MinimumWidth = 6;
            this.colTenLHP.Name = "colTenLHP";
            this.colTenLHP.Width = 125;
            // 
            // ColTenHP
            // 
            this.ColTenHP.HeaderText = "Tên HP";
            this.ColTenHP.MinimumWidth = 6;
            this.ColTenHP.Name = "ColTenHP";
            this.ColTenHP.Width = 125;
            // 
            // colMaHP
            // 
            this.colMaHP.HeaderText = "Mã HP";
            this.colMaHP.MinimumWidth = 6;
            this.colMaHP.Name = "colMaHP";
            this.colMaHP.Width = 125;
            // 
            // colSTT
            // 
            this.colSTT.HeaderText = "STT";
            this.colSTT.MinimumWidth = 6;
            this.colSTT.Name = "colSTT";
            this.colSTT.Width = 125;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grdKetQua);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(686, 441);
            this.panel1.TabIndex = 7;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
            // 
            // ucTCHP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlTraCuu);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ucTCHP";
            this.Size = new System.Drawing.Size(686, 513);
            this.pnlTraCuu.ResumeLayout(false);
            this.pnlTraCuu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdKetQua)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTraCuu;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lblTCHP;
        private System.Windows.Forms.TextBox txtNoiDungTimKiem;
        private System.Windows.Forms.ComboBox cboLoaiTraCuu;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView grdKetQua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTenHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThongTin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiangVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiHan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTuNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDenNgay;
        private System.Windows.Forms.Panel panel1;
    }
}
