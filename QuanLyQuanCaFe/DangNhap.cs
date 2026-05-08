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
            string username = txtDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Sử dụng truy vấn lấy toàn bộ thông tin tài khoản
                    string query = "SELECT * FROM TaiKhoan WHERE Username = @user AND Password = @pass";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Lấy vai trò (Admin hoặc Staff) để sử dụng sau này
                        string role = dt.Rows[0]["Role"].ToString();

                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Chuyển sang màn hình chính và truyền quyền hạn
                        ManHinhChinh f = new ManHinhChinh(username, role);
                        f.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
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
