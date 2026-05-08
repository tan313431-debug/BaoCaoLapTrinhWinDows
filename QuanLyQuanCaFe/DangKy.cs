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

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Bắt đầu một Transaction để đảm bảo nếu lưu TK thất bại thì không lưu NV
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        //  Lưu thông tin Nhân Viên
                        string gioiTinh = CheckNam.Checked ? "Nam" : "Nữ";
                        string queryNV = @"INSERT INTO NhanVien (TenNV, GioiTinh, NgaySinh, DienThoai, ChucVu) 
                                   VALUES (@ten, @gt, @ns, @sdt, @cv);
                                   SELECT SCOPE_IDENTITY();"; // Lấy mã nhân viên vừa tạo

                        SqlCommand cmdNV = new SqlCommand(queryNV, conn, transaction);
                        cmdNV.Parameters.AddWithValue("@ten", txtHoTen.Text);
                        cmdNV.Parameters.AddWithValue("@gt", gioiTinh);
                        cmdNV.Parameters.AddWithValue("@ns", dtNgayVaoLam.Value); // Hoặc bạn dùng biến ngày sinh riêng
                        cmdNV.Parameters.AddWithValue("@sdt", txtSDT.Text);
                        cmdNV.Parameters.AddWithValue("@cv", CBChucVu.Text);

                        // Thực thi và lấy MaNV vừa tạo
                        int maNV = Convert.ToInt32(cmdNV.ExecuteScalar());

                        // Bước 2: Lưu thông tin Tài Khoản
                        string queryTK = @"INSERT INTO TaiKhoan (Username, Password, MaNV, Role) 
                                   VALUES (@user, @pass, @manv, @role)";

                        SqlCommand cmdTK = new SqlCommand(queryTK, conn, transaction);
                        cmdTK.Parameters.AddWithValue("@user", textBox1.Text);
                        cmdTK.Parameters.AddWithValue("@pass", textBox2.Text);
                        cmdTK.Parameters.AddWithValue("@manv", maNV); // Gắn với mã nhân viên vừa tạo
                        cmdTK.Parameters.AddWithValue("@role", CBChucVu.Text); // Role ví dụ: Admin hoặc Staff

                        cmdTK.ExecuteNonQuery();

                        // Nếu mọi thứ ok thì xác nhận lưu
                        transaction.Commit();
                        MessageBox.Show("Đăng ký thành công!", "Thông báo");
                        this.Close(); // Đóng form đăng ký
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Nếu lỗi thì hủy bỏ toàn bộ thay đổi
                        MessageBox.Show("Đăng ký thất bại: " + ex.Message);
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);

            }
        }
        }
}
    

