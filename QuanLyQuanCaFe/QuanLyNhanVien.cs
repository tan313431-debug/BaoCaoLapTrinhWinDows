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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;

namespace QuanLyQuanCaFe
{
    public partial class QuanLyNhanVien : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog= QuanLyQuanCaPhe;User ID=sa;Password=123456";
        public QuanLyNhanVien()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            lstNhanvien.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
               
                string sql = @"SELECT nv.*, tk.Username, tk.Password 
                       FROM NhanVien nv 
                       LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    ListViewItem item = new ListViewItem(r["MaNV"].ToString()); // Cột 0
                    item.SubItems.Add(r["TenNV"].ToString());                   // Cột 1
                    item.SubItems.Add(r["DienThoai"].ToString());               // Cột 2
                    item.SubItems.Add(Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy")); // Cột 3
                    item.SubItems.Add(r["GioiTinh"].ToString());                // Cột 4
                    item.SubItems.Add(r["DiaChi"].ToString());                  // Cột 5
                    item.SubItems.Add(r["ChucVu"].ToString());                  // Cột 6
                    item.SubItems.Add(r["NgayVaoLam"] != DBNull.Value ? Convert.ToDateTime(r["NgayVaoLam"]).ToString("dd/MM/yyyy") : ""); // Cột 7
                    item.SubItems.Add(r["Email"].ToString());                   // Cột 8
                    item.SubItems.Add(r["Username"].ToString());                // Cột 9
                    item.SubItems.Add(r["Password"].ToString());                // Cột 10

                    lstNhanvien.Items.Add(item);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e) //TimKiem

        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e) //GrThemThongTin

        {

        }

        private void GrThemThongTin_Load(object sender, EventArgs e) // QuanLyNhanVien
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtNgaySinh_ValueChanged(object sender, EventArgs e)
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

        private void textBox1_TextChanged(object sender, EventArgs e) //txtTenDangNhap

        {

        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void CBChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string gioiTinh = CheckNam.Checked ? "Nam" : "Nữ";
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string chucVu = CBChucVu.SelectedItem?.ToString() ?? "Nhân viên";

            
            string username = textBox1.Text.Trim(); // Ô Tên đăng nhập
            string password = txtMatKhau.Text.Trim(); // Ô Mật khẩu

       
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
                    // Sửa SQL: Phải có cột Email và NgayVaoLam
                    string sqlNV = @"INSERT INTO NhanVien (TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, ChucVu, Email, NgayVaoLam) 
                             VALUES (@ten, @gt, @ns, @sdt, @dc, @cv, @email, @nvl);
                             SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdNV = new SqlCommand(sqlNV, conn, trans);
                    cmdNV.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                    cmdNV.Parameters.AddWithValue("@gt", CheckNam.Checked ? "Nam" : "Nữ");
                    cmdNV.Parameters.AddWithValue("@ns", dtNgaySinh.Value);
                    cmdNV.Parameters.AddWithValue("@sdt", txtSDT.Text.Trim());
                    cmdNV.Parameters.AddWithValue("@dc", txtDiachi.Text.Trim());
                    cmdNV.Parameters.AddWithValue("@cv", CBChucVu.Text);
                    // Gán đúng giá trị cho Email và Ngày vào làm
                    cmdNV.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmdNV.Parameters.AddWithValue("@nvl", dtNgayVaoLam.Value);

                    int newMaNV = Convert.ToInt32(cmdNV.ExecuteScalar());

                    // Lưu tài khoản (Sở thích của nhân viên)
                    string sqlTK = "INSERT INTO TaiKhoan (Username, Password, MaNV, Role) VALUES (@u, @p, @ma, @r)";
                    SqlCommand cmdTK = new SqlCommand(sqlTK, conn, trans);
                    cmdTK.Parameters.AddWithValue("@u", textBox1.Text.Trim()); // Username
                    cmdTK.Parameters.AddWithValue("@p", txtMatKhau.Text.Trim()); // Password
                    cmdTK.Parameters.AddWithValue("@ma", newMaNV);
                    cmdTK.Parameters.AddWithValue("@r", CBChucVu.Text == "Quản lý" ? "Admin" : "Staff");
                    cmdTK.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
                }
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close(); 
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này và tài khoản liên quan?", "Xác nhận", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string maNV = lstNhanvien.SelectedItems[0].Text;
                    string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        SqlTransaction trans = conn.BeginTransaction();
                        try
                        {
                            // 1. Xóa tài khoản trước
                            SqlCommand cmdTK = new SqlCommand("DELETE FROM TaiKhoan WHERE MaNV = @ma", conn, trans);
                            cmdTK.Parameters.AddWithValue("@ma", maNV);
                            cmdTK.ExecuteNonQuery();

                            // 2. Xóa nhân viên sau
                            SqlCommand cmdNV = new SqlCommand("DELETE FROM NhanVien WHERE MaNV = @ma", conn, trans);
                            cmdNV.Parameters.AddWithValue("@ma", maNV);
                            cmdNV.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Xóa thành công!", "Tấn CaFe");
                            LoadData(); // Load lại ListView
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txmanv.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            CBChucVu.SelectedIndex = -1;
            CheckNam.Checked = true;
            txtHoTen.Focus();
        }


        private void txmanv_TextChanged(object sender, EventArgs e) // txtmanv
        {

        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                string maNV = lstNhanvien.SelectedItems[0].Text;
                string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        string sql = @"UPDATE NhanVien SET TenNV=@ten, GioiTinh=@gt, NgaySinh=@ns, 
                               DienThoai=@sdt, DiaChi=@dc, ChucVu=@cv WHERE MaNV=@ma";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                        cmd.Parameters.AddWithValue("@gt", CheckNam.Checked ? "Nam" : "Nữ");
                        cmd.Parameters.AddWithValue("@ns", dtNgaySinh.Value);
                        cmd.Parameters.AddWithValue("@sdt", txtSDT.Text.Trim());
                        cmd.Parameters.AddWithValue("@dc", txtDiachi.Text.Trim());
                        cmd.Parameters.AddWithValue("@cv", CBChucVu.Text);
                        cmd.Parameters.AddWithValue("@ma", maNV);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cập nhật nhân viên thành công!");
                        LoadData(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa trong danh sách!");
            }
        }
        private void lstNhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                ListViewItem item = lstNhanvien.SelectedItems[0];
                txmanv.Text = item.Text;
                txtHoTen.Text = item.SubItems[1].Text;
                txtSDT.Text = item.SubItems[2].Text;

                if (DateTime.TryParse(item.SubItems[3].Text, out DateTime ngaysinh))
                    dtNgaySinh.Value = ngaysinh;

                CheckNam.Checked = (item.SubItems[4].Text == "Nam");
                checkNu.Checked = !CheckNam.Checked;
                txtEmail.Text = item.SubItems[5].Text;
                CBChucVu.Text = item.SubItems[6].Text;
            }
        }

        private void lstNhanvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {

                ListViewItem item = lstNhanvien.SelectedItems[0];


                txmanv.Text = item.Text;
                txtHoTen.Text = item.SubItems[1].Text;
                txtSDT.Text = item.SubItems[2].Text;


                if (DateTime.TryParse(item.SubItems[3].Text, out DateTime ngaysinh))
                    dtNgaySinh.Value = ngaysinh;


                string gt = item.SubItems[4].Text;
                CheckNam.Checked = (gt == "Nam");
                checkNu.Checked = (gt == "Nữ");

                txtEmail.Text = item.SubItems[5].Text;
                CBChucVu.Text = item.SubItems[6].Text;


            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM NhanVien WHERE TenNV LIKE @key OR DienThoai LIKE @key";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@key", "%" + txtTimKiem.Text + "%");
                    SqlDataReader reader = cmd.ExecuteReader();
                    lstNhanvien.Items.Clear();
                    while (reader.Read())
                    {
                        ListViewItem item = new ListViewItem(reader["MaNV"].ToString());
                        item.SubItems.Add(reader["TenNV"].ToString());
                        item.SubItems.Add(reader["DienThoai"].ToString());
                        item.SubItems.Add(reader["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(reader["NgaySinh"]).ToString("dd/MM/yyyy") : "");
                        item.SubItems.Add(reader["GioiTinh"].ToString());
                        item.SubItems.Add(reader["DiaChi"].ToString());
                        item.SubItems.Add(reader["ChucVu"].ToString());
                        lstNhanvien.Items.Add(item);
                    }
                }
            }
            catch { }
        }
        private void btnInNhanvien_Click(object sender, EventArgs e)
        {
            string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                
                string rdlcPath = System.IO.Path.Combine(Application.StartupPath, "DanhSachNhanVien.rdlc");

                
                FormReport f = new FormReport(rdlcPath, dt, "dsNhanVien", "DANH SÁCH NHÂN VIÊN");
                f.ShowDialog();
            }
        }
        private void txtDiachi_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
