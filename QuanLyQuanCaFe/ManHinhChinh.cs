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
        public static string currentUser;
        public static string currentRole;
        public ManHinhChinh(string user , string role)
        {
            InitializeComponent();
         currentRole = role;
        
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
            if (currentRole == "Quản Lý")
            {
                QuanLyNhanVien f = new QuanLyNhanVien();
                f.Show();
            }
            else
            {
                MessageBox.Show("Chức năng này chỉ dành cho Quản lý!", "Thông báo");
            }
        }

        private void quảnLýHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentRole == "Quản Lý")
            {
                QuanLyHoaDon f = new QuanLyHoaDon();
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Chức năng này chỉ dành cho Admin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void quảnLýDoanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentRole == "Quản Lý")
            {
                QuanLyDoanhThu f = new QuanLyDoanhThu();
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Chức năng này chỉ dành cho Admin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void quảnLýChấmCôngToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

        }
   

        private void quảnLýSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
    
        {
            if (currentRole == "Quản Lý")
            {
                QuanLySanPham f = new QuanLySanPham(); 
                f.Show();
            }
            else { MessageBox.Show("Chức năng này chỉ dành cho Quản lý!"); }

        }

        private void lậpHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string role = currentRole.ToLower().Trim();

            if (role == "quản lý" || role == "nhân viên")
            {
                LapHoaDon f = new LapHoaDon();
                f.ShowDialog();
            }
            else
            {
               
                MessageBox.Show("Quyền hiện tại là: " + currentRole + " - Không đủ quyền!");
            }
        }

        private void quảnLýToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại màn hình đăng nhập không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                DangNhap loginForm = new DangNhap();

              
                loginForm.Show();

               
                this.Close();
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void XemchitietchamcongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentRole == "Quản Lý")
            {
                QuanLyChamCong f = new QuanLyChamCong();

                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Chức năng này chỉ dành cho Admin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void tínhLươngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentRole == "Quản Lý")
            {
                ChamCongVaBangLuong f = new ChamCongVaBangLuong();

                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Chức năng này chỉ dành cho Admin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void toolStripMenuItemChamCOng_Click(object sender, EventArgs e)
        {
            string role = currentRole.ToLower().Trim();

            if (role == "quản lý" || role == "nhân viên")
            {
                BangChamCong f = new BangChamCong();
                f.ShowDialog();
            }
            else
            {
               
                MessageBox.Show("Quyền hiện tại là: " + currentRole + " - Không đủ quyền!");
            }
        }
    }
}
    