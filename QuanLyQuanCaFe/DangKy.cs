using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyQuanCaFe
{
    public partial class DangKy: Form
    {
        public DangKy()
        {
            InitializeComponent();
        }

        private void labelDangKy_Click(object sender, EventArgs e)
        {

        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNgaySinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void CheckNam_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkNu_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dtNgayVaoLam_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e) //Ten Dang Nhap
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e) //Mat Khau

        {

        }

        private void CBChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string gioiTinh = CheckNam.Checked ? "Nam" : "Nữ";
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string chucVu = CBChucVu.SelectedItem?.ToString() ?? "Nhân viên";

            // Tài khoản đăng nhập
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // Kiểm tra trống các trường bắt buộc
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Họ tên, Tên đăng nhập và Mật khẩu không được để trống!", "Thông báo");
                return;
            }

            string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                   
                    string sqlNV = @"INSERT INTO NhanVien (TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, ChucVu, NgayVaoLam, Email) 
                             VALUES (@ten, @gt, @ns, @sdt, @dc, @cv, @nvl, @email);
                             SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdNV = new SqlCommand(sqlNV, conn, trans);
                    cmdNV.Parameters.AddWithValue("@ten", hoTen);
                    cmdNV.Parameters.AddWithValue("@gt", gioiTinh);
                    cmdNV.Parameters.AddWithValue("@ns", dtNgaySinh.Value);
                    cmdNV.Parameters.AddWithValue("@sdt", sdt);
                    cmdNV.Parameters.AddWithValue("@dc", diaChi);
                    cmdNV.Parameters.AddWithValue("@cv", chucVu);

                   
                    cmdNV.Parameters.AddWithValue("@nvl", dtNgayVaoLam.Value);
                    cmdNV.Parameters.AddWithValue("@email", email);

                    int newMaNV = Convert.ToInt32(cmdNV.ExecuteScalar());

                   
                    string sqlTK = "INSERT INTO TaiKhoan (Username, Password, MaNV, Role) VALUES (@user, @pass, @manv, @role)";
                    SqlCommand cmdTK = new SqlCommand(sqlTK, conn, trans);
                    cmdTK.Parameters.AddWithValue("@user", username);
                    cmdTK.Parameters.AddWithValue("@pass", password);
                    cmdTK.Parameters.AddWithValue("@manv", newMaNV);
                    cmdTK.Parameters.AddWithValue("@role", chucVu == "Quản lý" ? "Admin" : "Staff");

                    cmdTK.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Đăng ký tài khoản và thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtDiachi_TextChanged(object sender, EventArgs e)
        {

        }

        private void DangKy_Load(object sender, EventArgs e)
        {

        }
    }
}
    

