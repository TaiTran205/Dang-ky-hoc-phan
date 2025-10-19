using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dang_ky_hoc_phan
{
    public partial class frmDKTC : Form
    {
        public frmDKTC()
        {
            InitializeComponent();
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
            picLogo.BackColor = Color.SteelBlue; // cùng màu với pnlHeader
        }


        // Hàm load UserControl vào pnlMaincontent
        private void LoadUserControl(UserControl uc)
        {
            pnlMaincontent.Controls.Clear();   // Xóa control cũ
            uc.Dock = DockStyle.Fill;          // Cho full panel
            pnlMaincontent.Controls.Add(uc);   // Add vào panel
        }

        private void frmDKTC_Load(object sender, EventArgs e)
        {
            // Khi mở form mặc định hiển thị ucDangKyTinChi
            LoadUserControl(new ucDangKyTinChi());
        }

        private void btnTraCuuHocPhan_Click(object sender, EventArgs e)
        {
            // Khi bấm nút thì hiển thị ucTraCuuHocPhan
            LoadUserControl(new ucTCHP());
        }

        private void frmDKTC_Load_1(object sender, EventArgs e)
        {

        }
    }
}
