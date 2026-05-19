using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyQuanCaFe
{
    public partial class DangNhap: Form
    {
        string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        public DangNhap()
        {
            InitializeComponent();
            txtMatKhau.PasswordChar = '*';
        }

        private void label3_Click(object sender, EventArgs e) //MatKhau

        {

        }

        private void DangNhaplabel_Click(object sender, EventArgs e)
        {

        }

        private void txtDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

           
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                  
                    string sql = @"SELECT tk.MaNV, nv.ChucVu 
                           FROM TaiKhoan tk 
                           JOIN NhanVien nv ON tk.MaNV = nv.MaNV 
                           WHERE tk.Username = @user AND tk.Password = @pass";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int maNV = Convert.ToInt32(reader["MaNV"]);
                        string chucVu = reader["ChucVu"].ToString();
                        reader.Close();

                     
                        UserSession.MaNV = maNV;
                        UserSession.Username = user;
                        UserSession.Role = chucVu;

                        ManHinhChinh.currentRole = chucVu;
                        ManHinhChinh.currentUser = user;

                        MessageBox.Show("Đăng nhập thành công!");
                        this.Hide();
                        ManHinhChinh f = new ManHinhChinh(user, chucVu);
                        f.Show();
                    }
                    else
                    {
                        reader.Close();
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }



        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            QuenMatKhau f = new QuenMatKhau();
            f.Show();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            DangKy f = new DangKy();
            f.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}
