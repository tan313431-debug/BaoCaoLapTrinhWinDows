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
    public partial class QuanLyHoaDon: Form
    {
        string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

        public QuanLyHoaDon()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        private void QuanLyHoaDon_Load(object sender, EventArgs e)
        {
            dtTuNgay.Value = DateTime.Now.AddDays(-7);
            dtdenngay.Value = DateTime.Now;

            LoadHoaDon();
        }

        void LoadHoaDon()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT MaHD, NgayLap, TongTien FROM HoaDon";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        // ================= LỌC THEO NGÀY =================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"SELECT MaHD, NgayLap, TongTien 
                                 FROM HoaDon 
                                 WHERE NgayLap BETWEEN @tu AND @den";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tu", dtTuNgay.Value);
                cmd.Parameters.AddWithValue("@den", dtdenngay.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        // ================= XEM CHI TIẾT =================
        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Chọn hóa đơn trước!");
                return;
            }

            int maHD = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MaHD"].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"SELECT TenSP, SoLuong, DonGia 
                                 FROM ChiTietHoaDon 
                                 WHERE MaHD = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", maHD);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // hiển thị tạm bằng MessageBox (có thể làm form riêng sau)
                string result = "Chi tiết:\n";
                foreach (DataRow row in dt.Rows)
                {
                    result += $"{row["TenSP"]} - SL: {row["SoLuong"]} - Giá: {row["DonGia"]}\n";
                }

                MessageBox.Show(result);
            }
        }

        // ================= THOÁT =================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= KHÔNG DÙNG =================
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void dtTuNgay_ValueChanged(object sender, EventArgs e) { }

        private void dtdenngay_ValueChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }
    }
}