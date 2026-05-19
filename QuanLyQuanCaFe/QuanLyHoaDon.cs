using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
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
            if (dataGridView1.CurrentRow == null) return;

            
            int maHD = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MaHD"].Value);

          
            string sql = @"SELECT sp.TenSP as [Tên Món], ct.SoLuong as [Số Lượng], 
                          ct.DonGia as [Đơn Giá], ct.ThanhTien as [Thành Tiền]
                   FROM ChiTietHoaDon ct
                   JOIN SanPham sp ON ct.MaSP = sp.MaSP
                   WHERE ct.MaHD = @maHD";

            
            dataGridView1.DataSource = LayDuLieu(sql, new SqlParameter("@maHD", maHD));
        }
        

        // ================= THOÁT =================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

      
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void dtTuNgay_ValueChanged(object sender, EventArgs e) { }

        private void dtdenngay_ValueChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void btnInDanhSachHoaDon_Click(object sender, EventArgs e)
        {
            string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
               
                string sql = @"SELECT hd.MaHD, hd.NgayLap, hd.TongTien, nv.TenNV
                       FROM HoaDon hd
                       JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                       WHERE hd.NgayLap BETWEEN @tu AND @den";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tu", dtTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@den", dtdenngay.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

              
                string rdlcPath = Path.Combine(Application.StartupPath, "DanhSachHoaDon.rdlc");

                
                FormReport f = new FormReport(rdlcPath, dt, "BaoCaoHoaDon", "DANH SÁCH HÓA ĐƠN");
                f.ShowDialog();
            }
        
        }
        public DataTable LayDuLieu(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            return dt;
        }

        private void QuanLyHoaDon_Load_1(object sender, EventArgs e)
        {
            string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        }
    }
    }
