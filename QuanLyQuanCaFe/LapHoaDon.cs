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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace QuanLyQuanCaFe
{
    public partial class LapHoaDon : Form
    {
        decimal tongTien = 0;

        public LapHoaDon()
        {
            InitializeComponent();
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e) { }

        private void Gchonmon_Enter(object sender, EventArgs e) { }

        private void txtTongTien_TextChanged(object sender, EventArgs e) { }

        // ================= THANH TOÁN =================
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thanh toán thành công!\nTổng tiền: " + tongTien.ToString("N0") + " đ");

            dataGridViewHoaDon.Rows.Clear();
            tongTien = 0;
            txtTongTien.Text = "0 đ";
        }

        // ================= CLICK CHUNG =================
        private void ClickMon(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            string tenMon = btn.Text;

            decimal gia = LayGiaTuDB(tenMon);

      

            ThemMon(tenMon, gia);
        }
        decimal LayGiaTuDB(string tenMon)
        {
            string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT Gia FROM SanPham WHERE TenSP = @ten";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tenMon);

                object result = cmd.ExecuteScalar();

                if (result != null)
                    return Convert.ToDecimal(result);
                else
                    return 0;
            }
        }

        // ================= CÁC NÚT DESIGNER =================
        private void btnTraGung_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraGungMatOng_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraDao_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraVai_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraOiHong_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraTacXiMuoi_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraHoaNhai_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnTraAtiso_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnSinhToSaPoChe_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnSinhToBo_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnSinhToXoai_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void button4_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnSTing_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnYogurtHatDat_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnYogurtDau_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnYogurtXoai_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnYogurtChanhDay_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnYogurtNepCam_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnBanhTeramisu_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnBanhBongLanKemTuoi_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnBanhCookie_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnBanhCupcake_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnBanhMousse_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnBanhGau_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnNuocEpDuaHau_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnNuocEpOi_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnNuocEpXoai_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnNuocEpCaRot_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnNuocEpCam_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnNuocEpTao_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void btnDenDa_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnCaPheSua_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnCaPheSuaItSua_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnCaPheChon_Click(object sender, EventArgs e) { ClickMon(sender, e); }
        private void btnDenDaKhongDuong_Click(object sender, EventArgs e) { ClickMon(sender, e); }

        private void dataGridViewHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void Ghoadon_Enter(object sender, EventArgs e) { }

      
        private void ManHinhChinh_Load(object sender, EventArgs e)
        {
           

            dataGridViewHoaDon.Columns.Add("TenMon", "Tên Món");
            dataGridViewHoaDon.Columns.Add("SoLuong", "SL");
            dataGridViewHoaDon.Columns.Add("DonGia", "Đơn Giá");
            dataGridViewHoaDon.Columns.Add("ThanhTien", "Thành Tiền");

            txtTongTien.Text = "0 đ";
            LoadGia(this    );

        }
        private void LoadGia(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl.Tag != null)
                {
                    string tenMon = lbl.Tag.ToString();

                    decimal gia = LayGiaTuDB(tenMon);

                    lbl.Text = gia.ToString("N0") + " đ";
                }

                if (c.HasChildren)
                {
                    LoadGia(c);
                }
            }
        }


        void ThemMon(string tenMon, decimal gia)
        {
            bool daTonTai = false;

            foreach (DataGridViewRow row in dataGridViewHoaDon.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == tenMon)
                {
                    int sl = Convert.ToInt32(row.Cells[1].Value) + 1;
                    row.Cells[1].Value = sl;
                    row.Cells[3].Value = sl * gia;
                    daTonTai = true;
                    break;
                }
            }

            if (!daTonTai)
            {
                dataGridViewHoaDon.Rows.Add(tenMon, 1, gia, gia);
            }

            CapNhatTongTien();
        }

        
        void CapNhatTongTien()
        {
            tongTien = 0;

            foreach (DataGridViewRow row in dataGridViewHoaDon.Rows)
            {
                if (row.Cells[3].Value != null)
                    tongTien += Convert.ToDecimal(row.Cells[3].Value);
            }

            txtTongTien.Text = tongTien.ToString("N0") + " đ";
        }


        void LoadMonTheoLoai(int maLoai)
        {
            string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT TenSP, Gia FROM SanPham WHERE MaLoai = @maLoai";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maLoai", maLoai);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                }
            }
        }



        private void panelChonMon_Paint(object sender, PaintEventArgs e) { }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Có thể mở form thêm món ở đây!");
        }

        private void btnQuanLySanPham_Click(object sender, EventArgs e)
        {
            QuanLySanPham f = new QuanLySanPham();
            f.Show();
        }

        private void btnQuanLyBan_Click(object sender, EventArgs e)
        {

        }

        private void btnQuanLyHoaDon_Click(object sender, EventArgs e)
        {
            QuanLyHoaDon f = new QuanLyHoaDon();
            f.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}