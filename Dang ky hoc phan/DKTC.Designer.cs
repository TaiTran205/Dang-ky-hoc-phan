namespace Dang_ky_hoc_phan
{
    partial class frmDKTC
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLSDK = new System.Windows.Forms.Button();
            this.btnTCHP = new System.Windows.Forms.Button();
            this.lblFuction = new System.Windows.Forms.Label();
            this.btnDKTC = new System.Windows.Forms.Button();
            this.lblStudentID = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.picIconUser = new System.Windows.Forms.PictureBox();
            this.pnlMaincontent = new System.Windows.Forms.Panel();
            this.pnlDangky = new System.Windows.Forms.Panel();
            this.lblDKTC = new System.Windows.Forms.Label();
            this.cboCTDT = new System.Windows.Forms.ComboBox();
            this.lblCTDT = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconUser)).BeginInit();
            this.pnlMaincontent.SuspendLayout();
            this.pnlDangky.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.AutoSize = true;
            this.pnlHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(894, 91);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(431, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(209, 38);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "PAC University";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.SteelBlue;
            this.picLogo.Image = global::Dang_ky_hoc_phan.Properties.Resources.Logo_NEU;
            this.picLogo.Location = new System.Drawing.Point(24, 0);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(120, 88);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlSidebar.Controls.Add(this.btnLSDK);
            this.pnlSidebar.Controls.Add(this.btnTCHP);
            this.pnlSidebar.Controls.Add(this.lblFuction);
            this.pnlSidebar.Controls.Add(this.btnDKTC);
            this.pnlSidebar.Controls.Add(this.lblStudentID);
            this.pnlSidebar.Controls.Add(this.lblStudentName);
            this.pnlSidebar.Controls.Add(this.picIconUser);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 91);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(170, 418);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnLSDK
            // 
            this.btnLSDK.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnLSDK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLSDK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLSDK.ForeColor = System.Drawing.Color.White;
            this.btnLSDK.Location = new System.Drawing.Point(12, 222);
            this.btnLSDK.Name = "btnLSDK";
            this.btnLSDK.Size = new System.Drawing.Size(155, 34);
            this.btnLSDK.TabIndex = 6;
            this.btnLSDK.Text = "Lịch sử đăng ký";
            this.btnLSDK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLSDK.UseVisualStyleBackColor = false;
            // 
            // btnTCHP
            // 
            this.btnTCHP.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnTCHP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTCHP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTCHP.ForeColor = System.Drawing.Color.White;
            this.btnTCHP.Location = new System.Drawing.Point(12, 182);
            this.btnTCHP.Name = "btnTCHP";
            this.btnTCHP.Size = new System.Drawing.Size(155, 34);
            this.btnTCHP.TabIndex = 5;
            this.btnTCHP.Text = "Tra cứu học phần";
            this.btnTCHP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTCHP.UseVisualStyleBackColor = false;
            this.btnTCHP.Click += new System.EventHandler(this.btnTraCuuHocPhan_Click);
            // 
            // lblFuction
            // 
            this.lblFuction.AutoSize = true;
            this.lblFuction.BackColor = System.Drawing.Color.SteelBlue;
            this.lblFuction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFuction.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblFuction.Location = new System.Drawing.Point(19, 102);
            this.lblFuction.Name = "lblFuction";
            this.lblFuction.Size = new System.Drawing.Size(133, 28);
            this.lblFuction.TabIndex = 4;
            this.lblFuction.Text = "CHỨC NĂNG";
            // 
            // btnDKTC
            // 
            this.btnDKTC.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnDKTC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDKTC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDKTC.ForeColor = System.Drawing.Color.White;
            this.btnDKTC.Location = new System.Drawing.Point(12, 142);
            this.btnDKTC.Name = "btnDKTC";
            this.btnDKTC.Size = new System.Drawing.Size(155, 34);
            this.btnDKTC.TabIndex = 3;
            this.btnDKTC.Text = "Đăng ký tín chỉ";
            this.btnDKTC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDKTC.UseVisualStyleBackColor = false;
            this.btnDKTC.Click += new System.EventHandler(this.frmDKTC_Load);
            // 
            // lblStudentID
            // 
            this.lblStudentID.AutoSize = true;
            this.lblStudentID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentID.ForeColor = System.Drawing.Color.White;
            this.lblStudentID.Location = new System.Drawing.Point(39, 69);
            this.lblStudentID.Name = "lblStudentID";
            this.lblStudentID.Size = new System.Drawing.Size(81, 20);
            this.lblStudentID.TabIndex = 2;
            this.lblStudentID.Text = "11235654";
            this.lblStudentID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.ForeColor = System.Drawing.Color.White;
            this.lblStudentName.Location = new System.Drawing.Point(39, 49);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(94, 20);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Trần Văn Tài";
            this.lblStudentName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picIconUser
            // 
            this.picIconUser.BackgroundImage = global::Dang_ky_hoc_phan.Properties.Resources.d752ef94be084aa73a9a1d1116b02420;
            this.picIconUser.Image = global::Dang_ky_hoc_phan.Properties.Resources.b126e56c40c6cbffb30bd5e4204a1a0e;
            this.picIconUser.Location = new System.Drawing.Point(64, 3);
            this.picIconUser.Name = "picIconUser";
            this.picIconUser.Size = new System.Drawing.Size(41, 43);
            this.picIconUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIconUser.TabIndex = 0;
            this.picIconUser.TabStop = false;
            // 
            // pnlMaincontent
            // 
            this.pnlMaincontent.Controls.Add(this.pnlDangky);
            this.pnlMaincontent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMaincontent.Location = new System.Drawing.Point(170, 91);
            this.pnlMaincontent.Name = "pnlMaincontent";
            this.pnlMaincontent.Size = new System.Drawing.Size(724, 418);
            this.pnlMaincontent.TabIndex = 2;
            // 
            // pnlDangky
            // 
            this.pnlDangky.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDangky.Controls.Add(this.lblDKTC);
            this.pnlDangky.Controls.Add(this.cboCTDT);
            this.pnlDangky.Controls.Add(this.lblCTDT);
            this.pnlDangky.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDangky.Location = new System.Drawing.Point(0, 0);
            this.pnlDangky.Name = "pnlDangky";
            this.pnlDangky.Size = new System.Drawing.Size(724, 418);
            this.pnlDangky.TabIndex = 0;
            // 
            // lblDKTC
            // 
            this.lblDKTC.AutoSize = true;
            this.lblDKTC.BackColor = System.Drawing.Color.SteelBlue;
            this.lblDKTC.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDKTC.ForeColor = System.Drawing.Color.White;
            this.lblDKTC.Location = new System.Drawing.Point(5, 8);
            this.lblDKTC.Name = "lblDKTC";
            this.lblDKTC.Size = new System.Drawing.Size(165, 25);
            this.lblDKTC.TabIndex = 1;
            this.lblDKTC.Text = "ĐĂNG KÝ TÍN CHỈ";
            // 
            // cboCTDT
            // 
            this.cboCTDT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCTDT.FormattingEnabled = true;
            this.cboCTDT.Items.AddRange(new object[] {
            "Hệ thống thông tin quản lý 65"});
            this.cboCTDT.Location = new System.Drawing.Point(5, 57);
            this.cboCTDT.Name = "cboCTDT";
            this.cboCTDT.Size = new System.Drawing.Size(231, 24);
            this.cboCTDT.TabIndex = 1;
            // 
            // lblCTDT
            // 
            this.lblCTDT.AutoSize = true;
            this.lblCTDT.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCTDT.Location = new System.Drawing.Point(3, 37);
            this.lblCTDT.Name = "lblCTDT";
            this.lblCTDT.Size = new System.Drawing.Size(134, 17);
            this.lblCTDT.TabIndex = 0;
            this.lblCTDT.Text = "Chương trình đào tạo";
            // 
            // frmDKTC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 509);
            this.Controls.Add(this.pnlMaincontent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmDKTC";
            this.Text = "Đăng ký tín chỉ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDKTC_Load_1);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconUser)).EndInit();
            this.pnlMaincontent.ResumeLayout(false);
            this.pnlDangky.ResumeLayout(false);
            this.pnlDangky.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.PictureBox picIconUser;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblFuction;
        private System.Windows.Forms.Button btnDKTC;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.Button btnLSDK;
        private System.Windows.Forms.Button btnTCHP;
        private System.Windows.Forms.Panel pnlMaincontent;
        private System.Windows.Forms.Panel pnlDangky;
        private System.Windows.Forms.Label lblCTDT;
        private System.Windows.Forms.ComboBox cboCTDT;
        private System.Windows.Forms.Label lblDKTC;
    }
}