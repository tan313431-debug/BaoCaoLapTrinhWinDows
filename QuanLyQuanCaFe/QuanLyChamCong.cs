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
    public partial class QuanLyChamCong: Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

        public QuanLyChamCong()
        {
            InitializeComponent();
        }

        private void lstNhanvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                ListViewItem item =
                    lstNhanvien.SelectedItems[0];

                txtmanv.Text = item.Text;

                txthoten.Text =
                    item.SubItems[1].Text;

                LoadChamCong();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtmanv_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthoten_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtNgayLam_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            LoadChamCong();
            MessageBox.Show("Đã làm mới dữ liệu!");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtmanv.Clear();

            txthoten.Clear();

            LoadChamCong();

            
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataBangLuong.CurrentRow == null)
                return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        "DELETE FROM ChamCong WHERE MaNV=@ma AND Ngay=@ngay";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@ma",
                        dataBangLuong.CurrentRow.Cells[0].Value);

                    cmd.Parameters.AddWithValue(
                        "@ngay",
                        Convert.ToDateTime(
                            dataBangLuong.CurrentRow.Cells[2].Value));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đã xóa!");

                    LoadChamCong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btninthongtin_Click(object sender, EventArgs e) //Thoat
        {
            Close();
        }

        private void dataBangLuong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void QuanLyChamCong_Load(object sender, EventArgs e)
        {
            LoadNhanVien();

            dtNgayLam.Value =
                DateTime.Now.AddDays(-30);

            dateTimePicker1.Value =
                DateTime.Now;

            LoadChamCong();
        }
        void LoadNhanVien()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                string sql =
                    "SELECT MaNV, TenNV FROM NhanVien";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                lstNhanvien.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item =
                        new ListViewItem(
                            row["MaNV"].ToString());

                    item.SubItems.Add(
                        row["TenNV"].ToString());

                    lstNhanvien.Items.Add(item);
                }
            }
        }

        void LoadChamCong()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    SELECT
                        c.MaNV,
                        n.TenNV,
                        c.Ngay,
                        c.Thu,
                        c.GioVao,
                        c.GioRa,
                        c.TongGio,
                        c.GioOT0,
                        c.GioOT1,
                        c.GioOT2
                    FROM ChamCong c
                    INNER JOIN NhanVien n
                    ON c.MaNV = n.MaNV
                    WHERE c.Ngay
                    BETWEEN @tu AND @den";

                    if (!string.IsNullOrWhiteSpace(txtmanv.Text))
                    {
                        sql += " AND c.MaNV = @ma";
                    }

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@tu",
                        dtNgayLam.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@den",
                      dateTimePicker1.Value.Date);

                    if (!string.IsNullOrWhiteSpace(txtmanv.Text))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ma",
                            txtmanv.Text);
                    }

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dataBangLuong.Rows.Clear();

                    foreach (DataRow dr in dt.Rows)
                    {
                        dataBangLuong.Rows.Add(
                            dr["MaNV"],
                            dr["TenNV"],
                            Convert.ToDateTime(dr["Ngay"])
                            .ToString("dd/MM/yyyy"),
                            dr["Thu"],
                            dr["GioVao"],
                            dr["GioRa"],
                            dr["TongGio"],
                            dr["GioOT0"],
                            dr["GioOT1"],
                            dr["GioOT2"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grpttnv_Enter(object sender, EventArgs e)
        {

        }
    }
}
