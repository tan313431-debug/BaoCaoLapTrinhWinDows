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
using System.IO;

namespace QuanLyQuanCaFe
{
    public partial class QuanLySanPham: Form
    {
        string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";
        int maSP = -1;
        string duongDanHinhAnh = "";
        private LapHoaDon _lapHoaDon = null;
        public QuanLySanPham(LapHoaDon lapHoaDon = null)
        {
            InitializeComponent();
            _lapHoaDon = lapHoaDon;
        }

    
        void LoadLoaiMon()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiMon ORDER BY MaLoai", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbChonMon.DisplayMember = "TenLoai";
                cbChonMon.ValueMember = "MaLoai";
                cbChonMon.DataSource = dt;
                cbChonMon.SelectedIndex = -1;
            }
        }
        void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT sp.MaSP, sp.TenSP, lm.TenLoai, sp.Gia, 
                                        ISNULL(sp.HinhAnh,'') AS HinhAnh
                                 FROM SanPham sp
                                 LEFT JOIN LoaiMon lm ON sp.MaLoai = lm.MaLoai
                                 WHERE sp.IsActive = 1
                                 ORDER BY sp.MaLoai, sp.MaSP";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewSanPham.DataSource = dt;
            }
        }

       
        private void txtTenMon_TextChanged(object sender, EventArgs e) { }

        private void txtDonGia_TextChanged(object sender, EventArgs e) { }

        
        private void dataGridViewSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewSanPham.Rows[e.RowIndex];

            maSP = Convert.ToInt32(row.Cells["MaSP"].Value);
            txtTenMon.Text = row.Cells["TenSP"].Value.ToString();
            txtDonGia.Text = row.Cells["Gia"].Value.ToString();

            string tenLoai = row.Cells["TenLoai"].Value?.ToString() ?? "";
            foreach (DataRowView drv in cbChonMon.Items)
            {
                if (drv["TenLoai"].ToString() == tenLoai)
                { cbChonMon.SelectedItem = drv; break; }
            }

            string hinh = row.Cells["HinhAnh"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(hinh) && File.Exists(hinh))
            {
                try
                {
                    using (FileStream fs = new FileStream(hinh, FileMode.Open, FileAccess.Read))
                        HinhAnhMon.Image = Image.FromStream(fs);
                    duongDanHinhAnh = hinh;
                }
                catch { HinhAnhMon.Image = null; duongDanHinhAnh = ""; }
            }
            else
            {
                HinhAnhMon.Image = null;
                duongDanHinhAnh = "";
            }
        }

        bool KiemTraInput(out decimal gia, out int maLoai)
        {
            gia = 0; maLoai = 0;

            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            { MessageBox.Show("Vui lòng nhập Tên món!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (cbChonMon.SelectedIndex < 0)
            { MessageBox.Show("Vui lòng chọn Loại món!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (!decimal.TryParse(txtDonGia.Text, out gia) || gia <= 0)
            { MessageBox.Show("Giá tiền phải là số lớn hơn 0!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (string.IsNullOrEmpty(duongDanHinhAnh))
            { MessageBox.Show("Vui lòng chọn Hình ảnh!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            maLoai = Convert.ToInt32(((DataRowView)cbChonMon.SelectedItem)["MaLoai"]);
            return true;
        }

      
        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal gia; int maLoai;
            if (!KiemTraInput(out gia, out maLoai)) return;

            // Lưu vào database
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO SanPham(TenSP, Gia, MaLoai, HinhAnh) VALUES(@ten, @gia, @loai, @hinh)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", txtTenMon.Text.Trim());
                cmd.Parameters.AddWithValue("@gia", gia);
                cmd.Parameters.AddWithValue("@loai", maLoai);
                cmd.Parameters.AddWithValue("@hinh", duongDanHinhAnh);
                cmd.ExecuteNonQuery();
            }

            string tenLoai = ((DataRowView)cbChonMon.SelectedItem)["TenLoai"].ToString();
            MessageBox.Show(
                $" Thêm sản phẩm thành công!\n\n" +
                $"Tên: {txtTenMon.Text.Trim()}\n" +
                $"Loại: {tenLoai}\n" +
                $"Giá: {gia:N0} đ\n\n" +
                $"Sản phẩm đã được cập nhật vào tab '{tenLoai}' bên Lập Hóa Đơn.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ResetForm();
            LoadData();
            _lapHoaDon?.ReloadSanPham();


            foreach (Form f in Application.OpenForms)
            {
                if (f is LapHoaDon lapHD)
                {
                    MessageBox.Show("Tìm thấy LapHoaDon, đang reload...");
                    lapHD.ReloadSanPham();
                    break;
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maSP == -1) { MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!"); return; }

            decimal gia; int maLoai;
            if (!KiemTraInput(out gia, out maLoai)) return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE SanPham SET TenSP=@ten, Gia=@gia, MaLoai=@loai, HinhAnh=@hinh WHERE MaSP=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", txtTenMon.Text.Trim());
                cmd.Parameters.AddWithValue("@gia", gia);
                cmd.Parameters.AddWithValue("@loai", maLoai);
                cmd.Parameters.AddWithValue("@hinh", duongDanHinhAnh);
                cmd.Parameters.AddWithValue("@id", maSP);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sửa thành công!");
            ResetForm();
            LoadData();
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maSP == -1) { MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!"); return; }
            if (maSP == -1) { MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!"); return; }

            if (MessageBox.Show("Xóa" +
                " sản phẩm này khỏi menu?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE SanPham SET IsActive = 0 WHERE MaSP = @id", conn);
                    cmd.Parameters.AddWithValue("@id", maSP);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Đã ẩn sản phẩm thành công!");
                ResetForm();
                LoadData();
                _lapHoaDon?.ReloadSanPham();
            }
        }
        
        void ResetForm()
        {
            txtTenMon.Clear();
            txtDonGia.Clear();
            cbChonMon.SelectedIndex = -1;
            HinhAnhMon.Image = null;
            duongDanHinhAnh = "";
            maSP = -1;
        }

       
        private void a_Click(object sender, EventArgs e) //Thoat
        {
            DialogResult result = MessageBox.Show("Bạn có muốn quay lại  không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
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

        private void QuanLySanPham_Load(object sender, EventArgs e)
        {
            
            HinhAnhMon.SizeMode = PictureBoxSizeMode.Zoom;
            HinhAnhMon.BorderStyle = BorderStyle.FixedSingle;
            LoadLoaiMon();
            LoadData();

        }

        private void cbChonMon_SelectedIndexChanged(object sender, EventArgs e) //Loại Món

        {

        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn hình ảnh sản phẩm";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                duongDanHinhAnh = ofd.FileName;
                try { HinhAnhMon.Image = Image.FromFile(duongDanHinhAnh); }
                catch { MessageBox.Show("Không thể mở file ảnh!"); duongDanHinhAnh = ""; }
            }
        }

        private void HinhAnhMon_Click(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemTheoTen(txtTimKiem.Text.Trim());
        }
        void TimKiemTheoTen(string tuKhoa)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT sp.MaSP, sp.TenSP, lm.TenLoai, sp.Gia
                         FROM SanPham sp
                         LEFT JOIN LoaiMon lm ON sp.MaLoai = lm.MaLoai
                         WHERE sp.TenSP LIKE @tuKhoa
                         ORDER BY sp.MaLoai, sp.MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewSanPham.DataSource = dt;

                if (dataGridViewSanPham.Columns["MaSP"] != null)
                    dataGridViewSanPham.Columns["MaSP"].Visible = false;
            }
        }

        private void TimKiem_Click(object sender, EventArgs e)
        {

        }
    }
}