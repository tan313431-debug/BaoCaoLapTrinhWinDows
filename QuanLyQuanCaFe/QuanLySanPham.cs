using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaFe
{
    public partial class QuanLySanPham: Form
    {
        string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        int maSP = -1;

        public QuanLySanPham()
        {
            InitializeComponent();
        }

        // ================= LOAD FORM =================
        private void QuanLySanPhamcs_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT MaSP, TenSP, Gia FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewSanPham.DataSource = dt;
            }
        }

        // ================= TEXT CHANGE =================
        private void txtTenMon_TextChanged(object sender, EventArgs e) { }

        private void txtDonGia_TextChanged(object sender, EventArgs e) { }

        // ================= CLICK GRID =================
        private void dataGridViewSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewSanPham.Rows[e.RowIndex];

                maSP = Convert.ToInt32(row.Cells["MaSP"].Value);
                txtTenMon.Text = row.Cells["TenSP"].Value.ToString();
                txtDonGia.Text = row.Cells["Gia"].Value.ToString();
            }
        }

        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "INSERT INTO SanPham(TenSP, Gia) VALUES(@ten, @gia)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ten", txtTenMon.Text);
                decimal gia;

                if (!decimal.TryParse(txtDonGia.Text, out gia))
                {
                    MessageBox.Show("Giá phải là số!");
                    return;
                }

                cmd.Parameters.AddWithValue("@gia", gia);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm thành công!");
            LoadData();
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maSP == -1)
            {
                MessageBox.Show("Chọn sản phẩm trước!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "UPDATE SanPham SET TenSP=@ten, Gia=@gia WHERE MaSP=@id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ten", txtTenMon.Text);
                cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtDonGia.Text));
                cmd.Parameters.AddWithValue("@id", maSP);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sửa thành công!");
            LoadData();
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maSP == -1)
            {
                MessageBox.Show("Chọn sản phẩm trước!");
                return;
            }

            if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = "DELETE FROM SanPham WHERE MaSP=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", maSP);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
        }

        // ================= THOÁT =================
        private void a_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ================= KHÔNG DÙNG =================
        private void TenMon_Click(object sender, EventArgs e) { }

        private void DonGia_Click(object sender, EventArgs e) { }

        private void GSanPham_Enter(object sender, EventArgs e) { }

        private void DanhMucSanPham_Click(object sender, EventArgs e) { }

        private void GDanhSachSanPham_Enter(object sender, EventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}