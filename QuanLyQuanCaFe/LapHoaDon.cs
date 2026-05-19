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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace QuanLyQuanCaFe
{
    public partial class LapHoaDon : Form
    {
        decimal tongTien = 0;
        private int lastMaHD = 0;
        string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        private Dictionary<int, TabPage> loaiTabMap = new Dictionary<int, TabPage>();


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

            
            if (dataGridViewHoaDon.Rows.Count == 0) { MessageBox.Show("Chưa có món nào!"); return; }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmdHD = new SqlCommand(
                    "INSERT INTO HoaDon(TongTien,MaNV) OUTPUT INSERTED.MaHD VALUES(@tt,@nv)", conn);
                cmdHD.Parameters.AddWithValue("@tt", tongTien);
                cmdHD.Parameters.AddWithValue("@nv", UserSession.MaNV);
                lastMaHD = (int)cmdHD.ExecuteScalar();

                foreach (DataGridViewRow row in dataGridViewHoaDon.Rows)
                {
                    if (row.Cells[0].Value == null) continue;
                    string tenMon = row.Cells[0].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells[1].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells[2].Value);
                    decimal thanhTien = Convert.ToDecimal(row.Cells[3].Value);

                    SqlCommand cmdSP = new SqlCommand("SELECT MaSP FROM SanPham WHERE TenSP=@ten", conn);
                    cmdSP.Parameters.AddWithValue("@ten", tenMon);
                    int maSP = (int)cmdSP.ExecuteScalar();

                    SqlCommand cmdCT = new SqlCommand(
                        "INSERT INTO ChiTietHoaDon(MaHD,MaSP,SoLuong,DonGia,ThanhTien) VALUES(@hd,@sp,@sl,@dg,@tt)", conn);
                    cmdCT.Parameters.AddWithValue("@hd", lastMaHD);
                    cmdCT.Parameters.AddWithValue("@sp", maSP);
                    cmdCT.Parameters.AddWithValue("@sl", soLuong);
                    cmdCT.Parameters.AddWithValue("@dg", donGia);
                    cmdCT.Parameters.AddWithValue("@tt", thanhTien);
                    cmdCT.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Thanh toán thành công!\nTổng tiền: " + tongTien.ToString("N0") + " đ");
            dataGridViewHoaDon.Rows.Clear();
            tongTien = 0;
            txtTongTien.Text = "0 đ";
        }


    
        private void ClickMon(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            string tenMon = btn.Text;

            decimal gia = LayGiaTuDB(tenMon);

      

            ThemMon(tenMon, gia);
        }
       

      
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

      
        private void ManHinhChinh_Load(object sender, EventArgs e) //Form Load
        {

            dataGridViewHoaDon.Columns.Add("TenMon", "Tên Món");
            dataGridViewHoaDon.Columns.Add("SoLuong", "SL");
            dataGridViewHoaDon.Columns.Add("DonGia", "Đơn Giá");
            dataGridViewHoaDon.Columns.Add("ThanhTien", "Thành Tiền");
            txtTongTien.Text = "0 đ";

            LoadGia(this);
            MapLoaiVaoTab();
            LoadTatCaSanPhamVaoTab();

        }
        void MapLoaiVaoTab()
        {
            loaiTabMap.Clear();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataReader reader = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiMon ORDER BY MaLoai", conn).ExecuteReader();
                while (reader.Read())
                {
                    int maLoai = Convert.ToInt32(reader["MaLoai"]);
                    string tenLoai = reader["TenLoai"].ToString().ToLower().Trim();

                  
                    TabPage tabPhuHop = TimTabTheoTen(tenLoai);

                    if (tabPhuHop != null)
                        loaiTabMap[maLoai] = tabPhuHop;
                    else
                    {
                       
                        TabPage tabMoi = TaoTabMoi(reader["TenLoai"].ToString());
                        loaiTabMap[maLoai] = tabMoi;
                    }
                }
            }
        }
       
        TabPage TimTabTheoTen(string tenLoaiLower)
        {
            if (tenLoaiLower.Contains("cà phê") || tenLoaiLower.Contains("ca phe") || tenLoaiLower.Contains("coffee"))
                return tabpageCaPhe;
            if (tenLoaiLower.Contains("trà") || tenLoaiLower.Contains("tra"))
                return tabpageTra;
            if (tenLoaiLower.Contains("sinh tố") || tenLoaiLower.Contains("sinh to") || tenLoaiLower.Contains("best"))
                return tabPageBestSeller;
            if (tenLoaiLower.Contains("yogurt") || tenLoaiLower.Contains("yo-ga") || tenLoaiLower.Contains("sữa chua"))
                return tabPageYogurt;
            if (tenLoaiLower.Contains("bánh") || tenLoaiLower.Contains("banh"))
                return tabPageBanh;
            if (tenLoaiLower.Contains("nước ép") || tenLoaiLower.Contains("nuoc ep") || tenLoaiLower.Contains("juice"))
                return tabPageNuocEp;
            return null;
        }
        TabPage TaoTabMoi(string tenLoai)
        {
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.AutoScroll = true;
            flow.Padding = new Padding(8);
            flow.BackColor = Color.Linen;

            TabPage tab = new TabPage(tenLoai);
            tab.BackColor = Color.Linen;
            tab.Controls.Add(flow);
            TabMenu.TabPages.Add(tab);
            return tab;
        }
        void LoadTatCaSanPhamVaoTab()
        {
          
            foreach (var kv in loaiTabMap)
            {
                TabPage tab = kv.Value;
              
                FlowLayoutPanel flow = TimFlowPanel(tab);
                if (flow != null)
                    flow.Controls.Clear();
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"SELECT sp.MaSP, sp.TenSP, sp.Gia, sp.MaLoai, 
                    ISNULL(sp.HinhAnh,'') AS HinhAnh 
                 FROM SanPham sp 
                 WHERE sp.IsActive = 1   
                 ORDER BY sp.MaLoai, sp.MaSP";

                    SqlDataReader reader = new SqlCommand(query, conn).ExecuteReader();

                    while (reader.Read())
                    {
                        int maSP = Convert.ToInt32(reader["MaSP"]);
                        string tenSP = reader["TenSP"].ToString();
                        decimal gia = Convert.ToDecimal(reader["Gia"]);
                        int maLoai = Convert.ToInt32(reader["MaLoai"]);
                        string hinhAnh = reader["HinhAnh"].ToString();

                        if (!loaiTabMap.ContainsKey(maLoai)) continue;

                        TabPage tab = loaiTabMap[maLoai];
                        FlowLayoutPanel flow = TimFlowPanel(tab);
                        if (flow == null) continue; 

                        TaoPanelMon(flow, tenSP, gia, hinhAnh);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadTatCaSanPham lỗi: " + ex.Message);
            }
        }

       

        void TaoPanelMon(FlowLayoutPanel flow, string tenSP, decimal gia, string hinhAnh)
        {

            Panel panelMon = new Panel();
            panelMon.Size = new Size(140, 170);
            panelMon.Margin = new Padding(6);
            panelMon.BackColor = Color.White;
            panelMon.BorderStyle = BorderStyle.FixedSingle;
            panelMon.Cursor = Cursors.Hand;


            PictureBox pb = new PictureBox();
            pb.Size = new Size(130, 90);
            pb.Location = new Point(5, 5);
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.WhiteSmoke;
            if (!string.IsNullOrEmpty(hinhAnh) && File.Exists(hinhAnh))
                try { pb.Image = Image.FromFile(hinhAnh); } catch { }


            Button btn = new Button();
            btn.Size = new Size(130, 36);
            btn.Location = new Point(5, 98);
            btn.Text = tenSP;
            btn.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            btn.BackColor = Color.SandyBrown;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Tag = new object[] { tenSP, gia };


            Label lblGia = new Label();
            lblGia.Text = gia.ToString("N0") + " đ";
            lblGia.Location = new Point(5, 137);
            lblGia.Size = new Size(130, 22);
            lblGia.TextAlign = ContentAlignment.MiddleCenter;
            lblGia.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblGia.ForeColor = Color.DarkRed;


            EventHandler themMonHandler = (s, ev) =>
            {
                object[] tag = btn.Tag as object[];
                ThemMon(tag[0].ToString(), Convert.ToDecimal(tag[1]));
            };
            pb.Click += themMonHandler;
            btn.Click += themMonHandler;

            panelMon.Controls.Add(pb);
            panelMon.Controls.Add(btn);
            panelMon.Controls.Add(lblGia);
            flow.Controls.Add(panelMon);


            if (!string.IsNullOrEmpty(hinhAnh) && File.Exists(hinhAnh))
            {
                try
                {
                    
                    using (FileStream fs = new FileStream(hinhAnh, FileMode.Open, FileAccess.Read))
                    {
                        pb.Image = Image.FromStream(fs);
                    }
                }
                catch
                {
                    pb.BackColor = Color.LightGray;
                }
            }
            else
            {
                
                pb.Image = null;
                pb.BackColor = Color.DarkGray;
            }
        }
        private void LoadGia(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl.Tag != null)
                {
                    decimal gia = LayGiaTuDB(lbl.Tag.ToString());
                    lbl.Text = gia.ToString("N0") + " đ";
                }
                if (c.HasChildren) LoadGia(c);
            }
        }
        decimal LayGiaTuDB(string tenMon)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Gia FROM SanPham WHERE TenSP=@ten", conn);
                cmd.Parameters.AddWithValue("@ten", tenMon);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }


        void ThemMon(string tenMon, decimal gia)
        {
            foreach (DataGridViewRow row in dataGridViewHoaDon.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == tenMon)
                {
                    int sl = Convert.ToInt32(row.Cells[1].Value) + 1;
                    row.Cells[1].Value = sl;
                    row.Cells[3].Value = sl * gia;
                    CapNhatTongTien();
                    return;
                }
            }
            dataGridViewHoaDon.Rows.Add(tenMon, 1, gia, gia);
            CapNhatTongTien();
        }

        void CapNhatTongTien()
        {
            tongTien = 0;
            foreach (DataGridViewRow row in dataGridViewHoaDon.Rows)
                if (row.Cells[3].Value != null)
                    tongTien += Convert.ToDecimal(row.Cells[3].Value);
            txtTongTien.Text = tongTien.ToString("N0") + " đ";
        }


        private void panelChonMon_Paint(object sender, PaintEventArgs e) { }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Có thể mở form thêm món ở đây!");
        }

        private void btnQuanLySanPham_Click(object sender, EventArgs e)
        {
            QuanLySanPham f = new QuanLySanPham(this);
            f.ShowDialog();
        }
        FlowLayoutPanel TimFlowPanel(TabPage tab)
        {
            
            foreach (Control c in tab.Controls)
                if (c is FlowLayoutPanel) return (FlowLayoutPanel)c;

           
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.AutoScroll = true;
            flow.Padding = new Padding(8);
            flow.BackColor = Color.Linen;

           
            foreach (Control c in tab.Controls)
                c.Visible = false;

            tab.Controls.Add(flow);
            return flow;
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

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (lastMaHD == 0) { MessageBox.Show("Chưa có hóa đơn!"); return; }

            DataTable dt = DBHelper.GetHoaDon(lastMaHD);

            
            string path = Path.Combine(Application.StartupPath, "HoaDon.rdlc");
            string dsName = "dsHoaDon";

            FormReport frm = new FormReport(path, dt, dsName, "Hóa Đơn");
            frm.ShowDialog();
        }
        public void ReloadSanPham()
        {
            MapLoaiVaoTab();
            LoadTatCaSanPhamVaoTab();
        }

        private void tabpageCaPhe_Click(object sender, EventArgs e)
        {

        }
    }
    }
