namespace Dang_ky_hoc_phan
{
    partial class ucDangKyTinChi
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
            this.pnlDangky = new System.Windows.Forms.Panel();
            this.lblDKTC = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblCTDT = new System.Windows.Forms.Label();
            this.pnlDangky.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDangky
            // 
            this.pnlDangky.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDangky.Controls.Add(this.lblDKTC);
            this.pnlDangky.Controls.Add(this.comboBox1);
            this.pnlDangky.Controls.Add(this.lblCTDT);
            this.pnlDangky.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDangky.Location = new System.Drawing.Point(0, 0);
            this.pnlDangky.Name = "pnlDangky";
            this.pnlDangky.Size = new System.Drawing.Size(716, 486);
            this.pnlDangky.TabIndex = 1;
            // 
            // lblDKTC
            // 
            this.lblDKTC.AutoSize = true;
            this.lblDKTC.BackColor = System.Drawing.Color.SteelBlue;
            this.lblDKTC.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDKTC.ForeColor = System.Drawing.Color.White;
            this.lblDKTC.Location = new System.Drawing.Point(3, 2);
            this.lblDKTC.Name = "lblDKTC";
            this.lblDKTC.Size = new System.Drawing.Size(165, 25);
            this.lblDKTC.TabIndex = 1;
            this.lblDKTC.Text = "ĐĂNG KÝ TÍN CHỈ";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Hệ thống thông tin quản lý 65"});
            this.comboBox1.Location = new System.Drawing.Point(2, 64);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(231, 24);
            this.comboBox1.TabIndex = 1;
            // 
            // lblCTDT
            // 
            this.lblCTDT.AutoSize = true;
            this.lblCTDT.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCTDT.Location = new System.Drawing.Point(2, 44);
            this.lblCTDT.Name = "lblCTDT";
            this.lblCTDT.Size = new System.Drawing.Size(134, 17);
            this.lblCTDT.TabIndex = 0;
            this.lblCTDT.Text = "Chương trình đào tạo";
            // 
            // ucDangKyTinChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlDangky);
            this.Name = "ucDangKyTinChi";
            this.Size = new System.Drawing.Size(716, 486);
            this.pnlDangky.ResumeLayout(false);
            this.pnlDangky.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDangky;
        private System.Windows.Forms.Label lblDKTC;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblCTDT;
    }
}
