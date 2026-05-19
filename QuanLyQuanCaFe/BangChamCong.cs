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
    public partial class BangChamCong: Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

        public BangChamCong()
        {
            InitializeComponent();
        }

        private void BangChamCong_Load(object sender, EventArgs e)
        {

            LoadNhanVien();

            comboBox1.Items.Add("Ngày thường");
            comboBox1.Items.Add("Ngày lễ");
            comboBox1.Items.Add("Ngày tết");

            comboBox1.SelectedIndex = 0;

            LoadData();
        }
        void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT * FROM NhanVien";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                lstNhanvien.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item =
                        new ListViewItem(row["MaNV"].ToString());

                    item.SubItems.Add(row["TenNV"].ToString());

                    lstNhanvien.Items.Add(item);
                }
            }
        }

        void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                SELECT c.MaNV,
                       n.TenNV,
                       c.GioOT0,
                       c.GioOT1,
                       c.GioOT2
                FROM ChamCong c
                INNER JOIN NhanVien n
                ON c.MaNV = n.MaNV";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataBangLuong.Rows.Clear();

                foreach (DataRow dr in dt.Rows)
                {
                    dataBangLuong.Rows.Add(
                        dr["MaNV"],
                        dr["TenNV"],
                        dr["GioOT0"],
                        dr["GioOT1"],
                        dr["GioOT2"]
                    );
                }
            }
        }

        private void dtNgayLam_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtGioBatDau_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtGioKetThuc_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtGioOT0_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGioOT1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGioOT2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            TimeSpan vao =
               dtGioBatDau.Value.TimeOfDay;

            TimeSpan ra =
                dtGioKetThuc.Value.TimeOfDay;

            double tong =
                (ra - vao).TotalHours;

            if (tong <= 0)
            {
                MessageBox.Show("Giờ không hợp lệ");
                return;
            }

            txtTongGioLam.Text =
                tong.ToString("0.0");

            double ot0 = 0;
            double ot1 = 0;
            double ot2 = 0;

            if (comboBox1.Text == "Ngày thường")
            {
                ot0 = tong;
            }
            else if (comboBox1.Text == "Ngày lễ")
            {
                ot1 = tong;
            }
            else if (comboBox1.Text == "Ngày tết")
            {
                ot2 = tong;
            }

            txtGioOT0.Text =
                ot0.ToString("0.0");

            txtGioOT1.Text =
                ot1.ToString("0.0");

            txtGioOT2.Text =
                ot2.ToString("0.0");
        
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    INSERT INTO ChamCong
                    (
                        MaNV,
                        Ngay,
                        Thu,
                        GioVao,
                        GioRa,
                        TongGio,
                        GioOT0,
                        GioOT1,
                        GioOT2
                    )
                    VALUES
                    (
                        @ma,
                        @ngay,
                        @thu,
                        @vao,
                        @ra,
                        @tong,
                        @ot0,
                        @ot1,
                        @ot2
                    )";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@ma",
                        txtmanv.Text);

                    cmd.Parameters.AddWithValue(
                        "@ngay",
                        dtNgayLam.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@thu",
                        comboBox1.Text);

                    cmd.Parameters.AddWithValue(
                        "@vao",
                        dtGioBatDau.Value.TimeOfDay);

                    cmd.Parameters.AddWithValue(
                        "@ra",
                        dtGioKetThuc.Value.TimeOfDay);

                    cmd.Parameters.AddWithValue(
                        "@tong",
                        Convert.ToDouble(txtTongGioLam.Text));

                    cmd.Parameters.AddWithValue(
                        "@ot0",
                        Convert.ToDouble(txtGioOT0.Text));

                    cmd.Parameters.AddWithValue(
                        "@ot1",
                        Convert.ToDouble(txtGioOT1.Text));

                    cmd.Parameters.AddWithValue(
                        "@ot2",
                        Convert.ToDouble(txtGioOT2.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đã lưu chấm công!");

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtmanv.Clear();
            txthoten.Clear();

            txtTongGioLam.Clear();

            txtGioOT0.Clear();
            txtGioOT1.Clear();
            txtGioOT2.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataBangLuong.CurrentRow == null || dataBangLuong.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Vui lòng chọn dòng chấm công cần xóa!");
                return;
            }

           
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa lịch sử chấm công này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    string maNV = dataBangLuong.CurrentRow.Cells[0].Value.ToString();

                   
                    DateTime ngayLam = dtNgayLam.Value.Date;

                   
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        
                        string sql = "DELETE FROM ChamCong WHERE MaNV = @ma AND NgayLam = @ngay";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", maNV);
                            cmd.Parameters.AddWithValue("@ngay", ngayLam);

                            cmd.ExecuteNonQuery();
                        }
                    }

                   
                    dataBangLuong.Rows.Remove(dataBangLuong.CurrentRow);

                   
                    ResetThongTinChamCongHangNgay();

                    MessageBox.Show("Đã xóa lịch sử chấm công thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa chấm công: " + ex.Message);
                }
            }
        }

        private void ResetThongTinChamCongHangNgay()
        {
           
            txtTongGioLam.Text = "0";
            txtGioOT0.Text = "0.0";
            txtGioOT1.Text = "0.0";
            txtGioOT2.Text = "0.0";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataBangLuong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lstNhanvien_SelectedIndexChanged(object sender, EventArgs e)
        {
        
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                ListViewItem item =
                    lstNhanvien.SelectedItems[0];

                txtmanv.Text = item.Text;

                txthoten.Text = item.SubItems[1].Text;
            }
        }
        

        private void grpbangChamCong_Enter(object sender, EventArgs e)
        {

        }

        private void txtTongGioLam_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
