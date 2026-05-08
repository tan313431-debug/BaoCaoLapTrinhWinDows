using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaFe
{
    public partial class ManHinhChinh: Form
    {
        private string currentUser;
        private string currentRole;
        public ManHinhChinh(string user , string role)
        {
            InitializeComponent();
            this.currentUser = user;
            this.currentRole = role;
        
        }

        private void ManHinhChinh_Load(object sender, EventArgs e)
        {
            this.Text = "Xin chào: " + currentUser + " - Quyền: " + currentRole;
        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyHoaDon f = new QuanLyHoaDon();

            
            f.Show();
        }

        private void quảnLýDoanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýChấmCôngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLySanPham f = new QuanLySanPham();

            f.Show();
        }

        private void lậpHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LapHoaDon f = new LapHoaDon();
            f.Show();
        }

        private void quảnLýToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
