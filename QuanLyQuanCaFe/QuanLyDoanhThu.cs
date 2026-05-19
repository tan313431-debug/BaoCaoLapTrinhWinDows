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
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace QuanLyQuanCaFe
{
    public partial class QuanLyDoanhThu: Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        public QuanLyDoanhThu()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtTuNgay_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtDenNgay_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {

            LoadDoanhThu();
            LoadBieuDo();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtTuNgay.Value = DateTime.Today;
            dtDenNgay.Value = DateTime.Today;

            LoadDoanhThu();
            LoadBieuDo();
        }

        private void btnInBaoCaoDoanhThu_Click(object sender, EventArgs e)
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
                cmd.Parameters.AddWithValue("@den", dtDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);


                string rdlcPath = Path.Combine(Application.StartupPath, "BaoCaoDoanhThu.rdlc");

                
                FormReport f = new FormReport(rdlcPath, dt, "BaoCaoDoanhThu", "BÁO CÁO DOANH THU");
                f.ShowDialog();
            }
        }
        

        private void txtTongDoanhThu_TextChanged(object sender, EventArgs e)
        {

        }
        private void TinhTongDoanhThu(DataTable dt)
        {
            decimal tong = 0;

            foreach (DataRow row in dt.Rows)
            {
                tong += Convert.ToDecimal(row["TongTien"]);
            }

            txtTongDoanhThu.Text =
                tong.ToString("N0") + " VNĐ";

            txtTongSoHoaDon.Text =
                dt.Rows.Count.ToString();

            if (dt.Rows.Count > 0)
            {
                txtGiaTriTb.Text =
                    (tong / dt.Rows.Count).ToString("N0");
            }
            else
            {
                txtGiaTriTb.Text = "0";
            }
        }

        private void txtTongSoHoaDon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGiaTriTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void QuanLyDoanhThu_Load(object sender, EventArgs e)
        {
            dtTuNgay.Value = DateTime.Today;
            dtDenNgay.Value = DateTime.Today;

            LoadDoanhThu();
            LoadBieuDo();
        }
        private void LoadBieuDo()
        {
            chart1.Series.Clear();

            Series series = new Series("Doanh Thu");

            series.ChartType = SeriesChartType.Column;

            series.Color = Color.DodgerBlue;

            series.IsValueShownAsLabel = true;

            chart1.Series.Add(series);

            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                string query = @"
        SELECT
            CONVERT(date, hd.NgayLap) AS Ngay,
            SUM(hd.TongTien) AS DoanhThu
        FROM HoaDon hd
        WHERE CONVERT(date, hd.NgayLap)
            BETWEEN @TuNgay AND @DenNgay
        GROUP BY CONVERT(date, hd.NgayLap)
        ORDER BY Ngay";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@TuNgay",
                    dtTuNgay.Value.Date);

                cmd.Parameters.AddWithValue(
                    "@DenNgay",
                    dtDenNgay.Value.Date);

                conn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    string ngay =
                        Convert.ToDateTime(reader["Ngay"])
                        .ToString("dd/MM");

                    decimal doanhThu =
                        Convert.ToDecimal(reader["DoanhThu"]);

                    chart1.Series["Doanh Thu"]
                        .Points.AddXY(ngay, doanhThu);
                }
            }
        }
        private void LoadDoanhThu()
        {
            using (SqlConnection conn =
        new SqlConnection(connStr))
            {
                string query = @"
        SELECT
            hd.MaHD,
            nv.TenNV,
            hd.NgayLap,
            hd.TongTien
        FROM HoaDon hd
        JOIN NhanVien nv
            ON hd.MaNV = nv.MaNV
        WHERE CONVERT(date, hd.NgayLap)
            BETWEEN @TuNgay AND @DenNgay
        ORDER BY hd.NgayLap";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@TuNgay",
                    dtTuNgay.Value.Date);

                da.SelectCommand.Parameters.AddWithValue(
                    "@DenNgay",
                    dtDenNgay.Value.Date);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                TinhTongDoanhThu(dt);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            
            Close();
        }
    }
    }

    

