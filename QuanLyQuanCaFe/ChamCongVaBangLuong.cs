using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaFe
{
    public partial class ChamCongVaBangLuong: Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        public ChamCongVaBangLuong()
        {
            InitializeComponent();
        }

        private void txtmanv_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthoten_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtluongcb_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiachi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSdt_TextChanged(object sender, EventArgs e)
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

        private void txthslOT1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthslOT2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhuCapChamCong_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtluongOT0_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtluongOT1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtluongOT2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhuCapBangLuong_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtthuclanh_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            try
            {
              
                double lcb = LaySo(txtluongcb.Text);
                if (lcb == 0) lcb = 27000;

               
                double gio0 = LaySo(txtGioOT0.Text);
                double gio1 = LaySo(txtGioOT1.Text);
                double gio2 = LaySo(txtGioOT2.Text);

               
                double hsl1 = LaySo(txthslOT1.Text);
                double hsl2 = LaySo(txthslOT2.Text);

               
                double phuCap = LaySo(txtPhuCapChamCong.Text);

               
                double tienOT0 = gio0 * lcb;
                double tienOT1 = gio1 * lcb * hsl1;
                double tienOT2 = gio2 * lcb * hsl2;

                double tongLanh = tienOT0 + tienOT1 + tienOT2 + phuCap;

                txtluongOT0.Text = tienOT0.ToString("N0");
                txtluongOT1.Text = tienOT1.ToString("N0");
                txtluongOT2.Text = tienOT2.ToString("N0");

                txtPhuCapBangLuong.Text = phuCap.ToString("N0");
                txtthuclanh.Text = tongLanh.ToString("N0");

               
                if (tongLanh > 20000000)
                {
                    MessageBox.Show("Cảnh báo: Lương nhân viên này đang trên 20 triệu. Kiểm tra lại số giờ nhé!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }
        private double LaySo(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

          
            text = text.Replace(",", ".");
            text = text.Replace("٫", ".");
            text = text.Replace("٬", ".");

            double number;

            if (double.TryParse(
                text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out number))
            {
                return number;
            }

            return 0;
        }
        void LoadTongOT()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
        SELECT
            SUM(GioOT0) AS OT0,
            SUM(GioOT1) AS OT1,
            SUM(GioOT2) AS OT2
        FROM ChamCong
        WHERE MaNV = @ma";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@ma",
                    txtmanv.Text);

                SqlDataReader rd =
                    cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtGioOT0.Text =
                        rd["OT0"].ToString();

                    txtGioOT1.Text =
                        rd["OT1"].ToString();

                    txtGioOT2.Text =
                        rd["OT2"].ToString();
                }
            }
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmanv.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên trước khi lưu!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        
                        string sqlUpdate = "UPDATE NhanVien SET DienThoai=@sdt, DiaChi=@dc WHERE MaNV=@ma";
                        using (SqlCommand cmd1 = new SqlCommand(sqlUpdate, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@sdt", txtSdt.Text);
                            cmd1.Parameters.AddWithValue("@dc", txtDiachi.Text);
                            cmd1.Parameters.AddWithValue("@ma", txtmanv.Text);
                            cmd1.ExecuteNonQuery();
                        }

                        
                        double lcb = LaySo(txtluongcb.Text);
                        double gio0 = LaySo(txtGioOT0.Text);
                        double gio1 = LaySo(txtGioOT1.Text);
                        double gio2 = LaySo(txtGioOT2.Text);
                        double hsl1 = LaySo(txthslOT1.Text);
                        double hsl2 = LaySo(txthslOT2.Text);
                        double phuCap = LaySo(txtPhuCapChamCong.Text);


                        double thucLanhChuan = (gio0 * lcb) + (gio1 * lcb * hsl1) + (gio2 * lcb * hsl2) + phuCap;

                     
                        string sqlInsert = @"INSERT INTO BangLuong (MaNV, Thang, Nam, LuongCoBan, GioOT0, GioOT1, GioOT2, PhuCap, ThucLanh) 
                                    VALUES (@ma, @thang, @nam, @lcb, @ot0, @ot1, @ot2, @pc, @tl)";

                        using (SqlCommand cmd2 = new SqlCommand(sqlInsert, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@ma", txtmanv.Text);
                            cmd2.Parameters.AddWithValue("@thang", DateTime.Now.Month);
                            cmd2.Parameters.AddWithValue("@nam", DateTime.Now.Year);
                            cmd2.Parameters.AddWithValue("@lcb", LaySo(txtluongcb.Text));
                            cmd2.Parameters.AddWithValue("@ot0", LaySo(txtGioOT0.Text));
                            cmd2.Parameters.AddWithValue("@ot1", LaySo(txtGioOT1.Text));
                            cmd2.Parameters.AddWithValue("@ot2", LaySo(txtGioOT2.Text));
                            cmd2.Parameters.AddWithValue("@pc", phuCap);    
                            cmd2.Parameters.AddWithValue("@tl", thucLanhChuan);

                            cmd2.ExecuteNonQuery();
                        }

                      
                        trans.Commit();
                        MessageBox.Show("Đã tính toán và lưu lương thành công !");

                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        if (trans.Connection != null) trans.Rollback();
                        MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e) 
        {
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtmanv.Clear();
            txthoten.Clear();
            txtDiachi.Clear();
            txtSdt.Clear();

           
            txtGioOT0.Text = "0";
            txtGioOT1.Text = "0";
            txtGioOT2.Text = "0";
            txtPhuCapChamCong.Text = "0";

           
            txtluongOT0.Clear();
            txtluongOT1.Clear();
            txtluongOT2.Clear();
            txtPhuCapBangLuong.Clear();
            txtthuclanh.Clear();

           
            txtluongcb.Text = "27000";
            txthslOT1.Text = "2.5";
            txthslOT2.Text = "4.0";

           
            txtmanv.Focus();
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

                txtmanv.Text =
                    item.Text;

                txthoten.Text =
                    item.SubItems[1].Text;

                if (item.SubItems.Count > 2)
                    txtSdt.Text =
                        item.SubItems[2].Text;

                if (item.SubItems.Count > 3)
                    txtDiachi.Text =
                        item.SubItems[3].Text;

                txtluongcb.Text = "27000";

                LoadTongOT();
            }
        }
        

        private void grpttnv_Enter(object sender, EventArgs e)
        {

        }
        private void NhapSoThapPhan(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            
            if (char.IsDigit(e.KeyChar))
                return;

            if (char.IsControl(e.KeyChar))
                return;

           
            string dau = ".,٫٬";

            if (dau.Contains(e.KeyChar))
            {
                
                if (txt.Text.Contains(".") || txt.Text.Contains(","))
                    e.Handled = true; 
                return;
            }

            e.Handled = true; 
        }

        private void ChamCongVaBangLuong_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadData();
            txtGioOT0.KeyPress += NhapSoThapPhan;
            txtGioOT1.KeyPress += NhapSoThapPhan;
            txtGioOT2.KeyPress += NhapSoThapPhan;

            txtluongcb.Text = "27000";
            txthslOT1.Text = "2.5";
            txthslOT2.Text = "4.0";
        }
        void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT MaNV, TenNV, DienThoai, DiaChi FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lstNhanvien.Items.Clear(); 
                foreach (DataRow row in dt.Rows)
                {
                
                    ListViewItem item = new ListViewItem(row["MaNV"].ToString());
                  
                    item.SubItems.Add(row["TenNV"].ToString());
                    item.SubItems.Add(row["DienThoai"].ToString());
                    item.SubItems.Add(row["DiaChi"].ToString());

                    lstNhanvien.Items.Add(item);
                }
            }
        }
        private void dgvDSNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (lstNhanvien.SelectedItems.Count > 0)
            {
                ListViewItem item = lstNhanvien.SelectedItems[0];
                txtmanv.Text = item.Text; 
                txthoten.Text = item.SubItems[1].Text;
                txtSdt.Text = item.SubItems[2].Text;
                txtDiachi.Text = item.SubItems[3].Text;
            }
        }

        private void btnInBangLuong_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"SELECT b.*, n.TenNV 
                           FROM BangLuong b 
                           INNER JOIN NhanVien n ON b.MaNV = n.MaNV 
                           WHERE b.Thang = @thang AND b.Nam = @nam";

                   
                    if (dataBangLuong.CurrentRow != null && dataBangLuong.CurrentRow.Cells["dataMaNV"].Value != null)
                    {
                      
                        string maNVChon = dataBangLuong.CurrentRow.Cells["dataMaNV"].Value.ToString();
                        sql += " AND b.MaNV = @ma";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@thang", DateTime.Now.Month);
                    da.SelectCommand.Parameters.AddWithValue("@nam", DateTime.Now.Year);

                   
                    if (sql.Contains("@ma"))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@ma", dataBangLuong.CurrentRow.Cells["dataMaNV"].Value);
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                   
                    FormReport f = new FormReport("BangLuong.rdlc", dt, "BangLuong", "Báo cáo lương");
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message);
            }
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                  
                    string sql = @"SELECT b.MaBL, b.MaNV, n.TenNV, b.GioOT0, b.GioOT1, b.GioOT2, 
                                  b.LuongCoBan, b.PhuCap, b.ThucLanh, b.NgayTinh
                           FROM BangLuong b
                           INNER JOIN NhanVien n ON b.MaNV = n.MaNV";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataBangLuong.Rows.Clear();

                    foreach (DataRow dr in dt.Rows)
                    {
                        
                        decimal luongCB = dr["LuongCoBan"] != DBNull.Value ? Convert.ToDecimal(dr["LuongCoBan"]) : 0;
                        decimal phuCap = dr["PhuCap"] != DBNull.Value ? Convert.ToDecimal(dr["PhuCap"]) : 0;
                        decimal thucLanh = dr["ThucLanh"] != DBNull.Value ? Convert.ToDecimal(dr["ThucLanh"]) : 0;

                        dataBangLuong.Rows.Add(
                            dr["MaNV"],
                            dr["TenNV"],
                            dr["GioOT0"],
                            dr["GioOT1"],
                            dr["GioOT2"],
                            luongCB.ToString("N0"),   
                            phuCap.ToString("N0"),   
                            thucLanh.ToString("N0"),  
                            Convert.ToDateTime(dr["NgayTinh"]).ToString("dd/MM/yyyy")
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void ClearThongTinChamCong()
        {
            
            txtGioOT0.Text = "0"; 
            txtGioOT1.Text = "0";
            txtGioOT2.Text = "0";

           
            txtluongOT0.Text = "";
            txtluongOT1.Text = "";
            txtluongOT2.Text = "";
            txtPhuCapChamCong.Text = "";
            txtthuclanh.Text = "";
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dataBangLuong.CurrentRow == null || dataBangLuong.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show("Có chắc muốn xóa bản ghi lương này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    string maNV = dataBangLuong.CurrentRow.Cells[0].Value.ToString();

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        string sql = "DELETE FROM BangLuong WHERE MaNV = @ma AND Thang = @thang AND Nam = @nam";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", maNV);
                            cmd.Parameters.AddWithValue("@thang", DateTime.Now.Month);
                            cmd.Parameters.AddWithValue("@nam", DateTime.Now.Year);

                            cmd.ExecuteNonQuery();
                        }
                    }

                  
                    dataBangLuong.Rows.Remove(dataBangLuong.CurrentRow);

                  
                    ClearThongTinChamCong();

                    MessageBox.Show("Đã xóa xong!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }
    }
    
}
