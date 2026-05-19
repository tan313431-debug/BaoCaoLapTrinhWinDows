namespace QuanLyQuanCaFe
{
    partial class QuanLyChamCong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lstNhanvien = new System.Windows.Forms.ListView();
            this.MaNV = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HoTen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.grpttnv = new System.Windows.Forms.GroupBox();
            this.txthoten = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtmanv = new System.Windows.Forms.TextBox();
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.dtNgayLam = new System.Windows.Forms.DateTimePicker();
            this.dataBangLuong = new System.Windows.Forms.DataGridView();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.grpbox = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.GrThongTinChamCong = new System.Windows.Forms.GroupBox();
            this.ThongTinChamCongchitiet = new System.Windows.Forms.Label();
            this.dataMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.data = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoaiNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGioOT0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.grpttnv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataBangLuong)).BeginInit();
            this.grpbox.SuspendLayout();
            this.GrThongTinChamCong.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lstNhanvien);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 91);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(207, 452);
            this.panel1.TabIndex = 48;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lstNhanvien
            // 
            this.lstNhanvien.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.MaNV,
            this.HoTen});
            this.lstNhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstNhanvien.FullRowSelect = true;
            this.lstNhanvien.GridLines = true;
            this.lstNhanvien.HideSelection = false;
            this.lstNhanvien.Location = new System.Drawing.Point(1, 45);
            this.lstNhanvien.Margin = new System.Windows.Forms.Padding(0);
            this.lstNhanvien.Name = "lstNhanvien";
            this.lstNhanvien.Size = new System.Drawing.Size(200, 403);
            this.lstNhanvien.TabIndex = 3;
            this.lstNhanvien.UseCompatibleStateImageBehavior = false;
            this.lstNhanvien.View = System.Windows.Forms.View.Details;
            this.lstNhanvien.SelectedIndexChanged += new System.EventHandler(this.lstNhanvien_SelectedIndexChanged);
            // 
            // MaNV
            // 
            this.MaNV.Text = "Mã NV";
            this.MaNV.Width = 49;
            // 
            // HoTen
            // 
            this.HoTen.Text = "Họ Tên";
            this.HoTen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.HoTen.Width = 150;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(-2, -2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Danh sách nhân viên";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpttnv
            // 
            this.grpttnv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grpttnv.Controls.Add(this.btnLamMoi);
            this.grpttnv.Controls.Add(this.btnTimkiem);
            this.grpttnv.Controls.Add(this.dateTimePicker1);
            this.grpttnv.Controls.Add(this.txthoten);
            this.grpttnv.Controls.Add(this.labelDenNgay);
            this.grpttnv.Controls.Add(this.label7);
            this.grpttnv.Controls.Add(this.label8);
            this.grpttnv.Controls.Add(this.dtNgayLam);
            this.grpttnv.Controls.Add(this.labelTuNgay);
            this.grpttnv.Controls.Add(this.txtmanv);
            this.grpttnv.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grpttnv.Location = new System.Drawing.Point(246, 91);
            this.grpttnv.Name = "grpttnv";
            this.grpttnv.Size = new System.Drawing.Size(542, 115);
            this.grpttnv.TabIndex = 54;
            this.grpttnv.TabStop = false;
            this.grpttnv.Text = "Thông Tin Nhân Viên";
            this.grpttnv.Enter += new System.EventHandler(this.grpttnv_Enter);
            // 
            // txthoten
            // 
            this.txthoten.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txthoten.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txthoten.Location = new System.Drawing.Point(283, 21);
            this.txthoten.MaxLength = 50;
            this.txthoten.Name = "txthoten";
            this.txthoten.Size = new System.Drawing.Size(154, 22);
            this.txthoten.TabIndex = 7;
            this.txthoten.TextChanged += new System.EventHandler(this.txthoten_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(199, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Họ Tên :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 13);
            this.label8.TabIndex = 5;
            this.label8.Text = "Mã NV :";
            // 
            // txtmanv
            // 
            this.txtmanv.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtmanv.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtmanv.Location = new System.Drawing.Point(105, 21);
            this.txtmanv.MaxLength = 5;
            this.txtmanv.Name = "txtmanv";
            this.txtmanv.Size = new System.Drawing.Size(45, 22);
            this.txtmanv.TabIndex = 4;
            this.txtmanv.TextChanged += new System.EventHandler(this.txtmanv_TextChanged);
            // 
            // labelTuNgay
            // 
            this.labelTuNgay.AutoSize = true;
            this.labelTuNgay.Location = new System.Drawing.Point(9, 70);
            this.labelTuNgay.Name = "labelTuNgay";
            this.labelTuNgay.Size = new System.Drawing.Size(57, 13);
            this.labelTuNgay.TabIndex = 25;
            this.labelTuNgay.Text = "Từ Ngày :";
            // 
            // dtNgayLam
            // 
            this.dtNgayLam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgayLam.Location = new System.Drawing.Point(72, 65);
            this.dtNgayLam.Name = "dtNgayLam";
            this.dtNgayLam.Size = new System.Drawing.Size(123, 22);
            this.dtNgayLam.TabIndex = 24;
            this.dtNgayLam.ValueChanged += new System.EventHandler(this.dtNgayLam_ValueChanged);
            // 
            // dataBangLuong
            // 
            this.dataBangLuong.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataBangLuong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataBangLuong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataMaNV,
            this.data,
            this.NgayLam,
            this.LoaiNgay,
            this.GioBatDau,
            this.GioKetThuc,
            this.dataGioOT0});
            this.dataBangLuong.Location = new System.Drawing.Point(5, 18);
            this.dataBangLuong.Name = "dataBangLuong";
            this.dataBangLuong.Size = new System.Drawing.Size(530, 240);
            this.dataBangLuong.TabIndex = 55;
            this.dataBangLuong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataBangLuong_CellContentClick);
            // 
            // labelDenNgay
            // 
            this.labelDenNgay.AutoSize = true;
            this.labelDenNgay.Location = new System.Drawing.Point(219, 70);
            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Size = new System.Drawing.Size(65, 13);
            this.labelDenNgay.TabIndex = 33;
            this.labelDenNgay.Text = "Đến Ngày :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(290, 65);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(123, 22);
            this.dateTimePicker1.TabIndex = 34;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // grpbox
            // 
            this.grpbox.Controls.Add(this.btnThoat);
            this.grpbox.Controls.Add(this.btnXoa);
            this.grpbox.Location = new System.Drawing.Point(364, 499);
            this.grpbox.Name = "grpbox";
            this.grpbox.Size = new System.Drawing.Size(247, 44);
            this.grpbox.TabIndex = 56;
            this.grpbox.TabStop = false;
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnXoa.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoa.Location = new System.Drawing.Point(3, 8);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 30);
            this.btnXoa.TabIndex = 52;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnThoat.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThoat.Location = new System.Drawing.Point(141, 8);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 30);
            this.btnThoat.TabIndex = 51;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btninthongtin_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimkiem.Location = new System.Drawing.Point(465, 19);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(68, 30);
            this.btnTimkiem.TabIndex = 53;
            this.btnTimkiem.Text = "Tìm Kiếm";
            this.btnTimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTimkiem.UseVisualStyleBackColor = false;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLamMoi.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLamMoi.Location = new System.Drawing.Point(465, 61);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(71, 30);
            this.btnLamMoi.TabIndex = 53;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // GrThongTinChamCong
            // 
            this.GrThongTinChamCong.Controls.Add(this.dataBangLuong);
            this.GrThongTinChamCong.Location = new System.Drawing.Point(246, 221);
            this.GrThongTinChamCong.Name = "GrThongTinChamCong";
            this.GrThongTinChamCong.Size = new System.Drawing.Size(543, 264);
            this.GrThongTinChamCong.TabIndex = 57;
            this.GrThongTinChamCong.TabStop = false;
            this.GrThongTinChamCong.Text = "Thông Tin Chấm Công";
            // 
            // ThongTinChamCongchitiet
            // 
            this.ThongTinChamCongchitiet.AutoSize = true;
            this.ThongTinChamCongchitiet.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.ThongTinChamCongchitiet.Location = new System.Drawing.Point(253, 9);
            this.ThongTinChamCongchitiet.Name = "ThongTinChamCongchitiet";
            this.ThongTinChamCongchitiet.Size = new System.Drawing.Size(368, 32);
            this.ThongTinChamCongchitiet.TabIndex = 58;
            this.ThongTinChamCongchitiet.Text = "Thông Tin Chấm Công Chi Tiết ";
            // 
            // dataMaNV
            // 
            this.dataMaNV.HeaderText = "Mã NV";
            this.dataMaNV.Name = "dataMaNV";
            // 
            // data
            // 
            this.data.HeaderText = "Họ Tên";
            this.data.Name = "data";
            // 
            // NgayLam
            // 
            this.NgayLam.HeaderText = "Ngày Làm";
            this.NgayLam.Name = "NgayLam";
            // 
            // LoaiNgay
            // 
            this.LoaiNgay.HeaderText = "Loại Ngày";
            this.LoaiNgay.Name = "LoaiNgay";
            // 
            // GioBatDau
            // 
            this.GioBatDau.HeaderText = "Giờ Bắt Đầu";
            this.GioBatDau.Name = "GioBatDau";
            // 
            // GioKetThuc
            // 
            this.GioKetThuc.HeaderText = "Giờ Kết Thúc";
            this.GioKetThuc.Name = "GioKetThuc";
            // 
            // dataGioOT0
            // 
            this.dataGioOT0.HeaderText = "Giờ OT";
            this.dataGioOT0.Name = "dataGioOT0";
            // 
            // QuanLyChamCong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 627);
            this.Controls.Add(this.ThongTinChamCongchitiet);
            this.Controls.Add(this.GrThongTinChamCong);
            this.Controls.Add(this.grpbox);
            this.Controls.Add(this.grpttnv);
            this.Controls.Add(this.panel1);
            this.Name = "QuanLyChamCong";
            this.Text = "QuanLyChamCong";
            this.Load += new System.EventHandler(this.QuanLyChamCong_Load);
            this.panel1.ResumeLayout(false);
            this.grpttnv.ResumeLayout(false);
            this.grpttnv.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataBangLuong)).EndInit();
            this.grpbox.ResumeLayout(false);
            this.GrThongTinChamCong.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListView lstNhanvien;
        private System.Windows.Forms.ColumnHeader MaNV;
        private System.Windows.Forms.ColumnHeader HoTen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpttnv;
        private System.Windows.Forms.TextBox txthoten;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtmanv;
        private System.Windows.Forms.Label labelTuNgay;
        private System.Windows.Forms.DateTimePicker dtNgayLam;
        private System.Windows.Forms.DataGridView dataBangLuong;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label labelDenNgay;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.GroupBox grpbox;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.GroupBox GrThongTinChamCong;
        private System.Windows.Forms.Label ThongTinChamCongchitiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn data;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoaiNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGioOT0;
    }
}