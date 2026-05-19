namespace QuanLyQuanCaFe
{
    partial class QuanLyNhanVien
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
            this.btnInNhanvien = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lstNhanvien = new System.Windows.Forms.ListView();
            this.MaNV = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HoTen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SoDienThoai = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NgaySinh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.GioiTinh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DiaChi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ChucVu = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LstNgayVaoLam = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LstEmail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LstTendangNhap = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LstMatKhau = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbdiachi = new System.Windows.Forms.Label();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.Lmanv = new System.Windows.Forms.Label();
            this.txmanv = new System.Windows.Forms.TextBox();
            this.GchucNang = new System.Windows.Forms.GroupBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dtNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.CBChucVu = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.labelMatKhau = new System.Windows.Forms.Label();
            this.labelTenDangNhap = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkNu = new System.Windows.Forms.CheckBox();
            this.CheckNam = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Email = new System.Windows.Forms.Label();
            this.SDT = new System.Windows.Forms.Label();
            this.dtNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.NgayVaoLam = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.GchucNang.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Azure;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnInNhanvien);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtTimKiem);
            this.panel1.Controls.Add(this.lstNhanvien);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(692, 536);
            this.panel1.TabIndex = 16;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnInNhanvien
            // 
            this.btnInNhanvien.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInNhanvien.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnInNhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInNhanvien.ForeColor = System.Drawing.Color.Black;
            this.btnInNhanvien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInNhanvien.Location = new System.Drawing.Point(491, 42);
            this.btnInNhanvien.Name = "btnInNhanvien";
            this.btnInNhanvien.Size = new System.Drawing.Size(184, 30);
            this.btnInNhanvien.TabIndex = 15;
            this.btnInNhanvien.Text = "In Danh Sách Nhân Viên";
            this.btnInNhanvien.UseVisualStyleBackColor = false;
            this.btnInNhanvien.Click += new System.EventHandler(this.btnInNhanvien_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Tìm Kiếm ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(71, 48);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(100, 20);
            this.txtTimKiem.TabIndex = 5;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lstNhanvien
            // 
            this.lstNhanvien.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.MaNV,
            this.HoTen,
            this.SoDienThoai,
            this.NgaySinh,
            this.GioiTinh,
            this.DiaChi,
            this.ChucVu,
            this.LstNgayVaoLam,
            this.LstEmail,
            this.LstTendangNhap,
            this.LstMatKhau});
            this.lstNhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstNhanvien.FullRowSelect = true;
            this.lstNhanvien.GridLines = true;
            this.lstNhanvien.HideSelection = false;
            this.lstNhanvien.Location = new System.Drawing.Point(15, 101);
            this.lstNhanvien.Margin = new System.Windows.Forms.Padding(0);
            this.lstNhanvien.Name = "lstNhanvien";
            this.lstNhanvien.Size = new System.Drawing.Size(660, 418);
            this.lstNhanvien.TabIndex = 3;
            this.lstNhanvien.UseCompatibleStateImageBehavior = false;
            this.lstNhanvien.View = System.Windows.Forms.View.Details;
            this.lstNhanvien.SelectedIndexChanged += new System.EventHandler(this.lstNhanvien_SelectedIndexChanged);
            // 
            // MaNV
            // 
            this.MaNV.Text = "Mã NV";
            this.MaNV.Width = 54;
            // 
            // HoTen
            // 
            this.HoTen.Text = "Họ Tên";
            this.HoTen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.HoTen.Width = 140;
            // 
            // SoDienThoai
            // 
            this.SoDienThoai.Text = "Số Điện Thoại";
            this.SoDienThoai.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.SoDienThoai.Width = 110;
            // 
            // NgaySinh
            // 
            this.NgaySinh.Text = "Ngày Sinh";
            this.NgaySinh.Width = 85;
            // 
            // GioiTinh
            // 
            this.GioiTinh.Text = "Giới Tính";
            // 
            // DiaChi
            // 
            this.DiaChi.Text = "Địa Chỉ";
            this.DiaChi.Width = 150;
            // 
            // ChucVu
            // 
            this.ChucVu.Text = "Chức Vụ";
            // 
            // LstNgayVaoLam
            // 
            this.LstNgayVaoLam.Text = "Ngày Vào Làm";
            // 
            // LstEmail
            // 
            this.LstEmail.Text = "Email";
            // 
            // LstTendangNhap
            // 
            this.LstTendangNhap.Text = "Tên Đăng Nhập";
            // 
            // LstMatKhau
            // 
            this.LstMatKhau.Text = "Mật Khẩu";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(-2, -2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(692, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Danh sách nhân viên";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbdiachi);
            this.groupBox1.Controls.Add(this.txtDiachi);
            this.groupBox1.Controls.Add(this.btnReset);
            this.groupBox1.Controls.Add(this.Lmanv);
            this.groupBox1.Controls.Add(this.txmanv);
            this.groupBox1.Controls.Add(this.GchucNang);
            this.groupBox1.Controls.Add(this.dtNgaySinh);
            this.groupBox1.Controls.Add(this.CBChucVu);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.labelMatKhau);
            this.groupBox1.Controls.Add(this.labelTenDangNhap);
            this.groupBox1.Controls.Add(this.txtMatKhau);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.checkNu);
            this.groupBox1.Controls.Add(this.CheckNam);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.Email);
            this.groupBox1.Controls.Add(this.SDT);
            this.groupBox1.Controls.Add(this.dtNgayVaoLam);
            this.groupBox1.Controls.Add(this.txtHoTen);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.NgayVaoLam);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtSDT);
            this.groupBox1.Location = new System.Drawing.Point(729, 25);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(338, 536);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thêm Thông Tin";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // lbdiachi
            // 
            this.lbdiachi.AutoSize = true;
            this.lbdiachi.Location = new System.Drawing.Point(17, 348);
            this.lbdiachi.Name = "lbdiachi";
            this.lbdiachi.Size = new System.Drawing.Size(41, 13);
            this.lbdiachi.TabIndex = 54;
            this.lbdiachi.Text = "Địa Chỉ";
            // 
            // txtDiachi
            // 
            this.txtDiachi.BackColor = System.Drawing.Color.Azure;
            this.txtDiachi.Location = new System.Drawing.Point(122, 348);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.Size = new System.Drawing.Size(130, 20);
            this.txtDiachi.TabIndex = 53;
            this.txtDiachi.TextChanged += new System.EventHandler(this.txtDiachi_TextChanged);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnReset.Location = new System.Drawing.Point(270, 441);
            this.btnReset.Margin = new System.Windows.Forms.Padding(2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 24);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Lmanv
            // 
            this.Lmanv.AutoSize = true;
            this.Lmanv.Location = new System.Drawing.Point(17, 37);
            this.Lmanv.Name = "Lmanv";
            this.Lmanv.Size = new System.Drawing.Size(40, 13);
            this.Lmanv.TabIndex = 52;
            this.Lmanv.Text = "Mã NV";
            // 
            // txmanv
            // 
            this.txmanv.BackColor = System.Drawing.Color.Azure;
            this.txmanv.Location = new System.Drawing.Point(122, 30);
            this.txmanv.Name = "txmanv";
            this.txmanv.Size = new System.Drawing.Size(130, 20);
            this.txmanv.TabIndex = 51;
            this.txmanv.TextChanged += new System.EventHandler(this.txmanv_TextChanged);
            // 
            // GchucNang
            // 
            this.GchucNang.Controls.Add(this.btnThoat);
            this.GchucNang.Controls.Add(this.btnXoa);
            this.GchucNang.Controls.Add(this.btnSua);
            this.GchucNang.Controls.Add(this.btnThem);
            this.GchucNang.Location = new System.Drawing.Point(6, 486);
            this.GchucNang.Name = "GchucNang";
            this.GchucNang.Size = new System.Drawing.Size(316, 35);
            this.GchucNang.TabIndex = 50;
            this.GchucNang.TabStop = false;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThoat.Location = new System.Drawing.Point(246, 8);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(2);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(65, 24);
            this.btnThoat.TabIndex = 8;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnXoa.Location = new System.Drawing.Point(164, 8);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(62, 24);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnSua.Location = new System.Drawing.Point(87, 8);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(62, 24);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThem.Location = new System.Drawing.Point(5, 8);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(62, 24);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dtNgaySinh
            // 
            this.dtNgaySinh.Location = new System.Drawing.Point(122, 111);
            this.dtNgaySinh.Name = "dtNgaySinh";
            this.dtNgaySinh.Size = new System.Drawing.Size(200, 20);
            this.dtNgaySinh.TabIndex = 49;
            this.dtNgaySinh.ValueChanged += new System.EventHandler(this.dtNgaySinh_ValueChanged);
            // 
            // CBChucVu
            // 
            this.CBChucVu.FormattingEnabled = true;
            this.CBChucVu.Items.AddRange(new object[] {
            "Nhân Viên ",
            "Quản Lý"});
            this.CBChucVu.Location = new System.Drawing.Point(122, 459);
            this.CBChucVu.Name = "CBChucVu";
            this.CBChucVu.Size = new System.Drawing.Size(130, 21);
            this.CBChucVu.TabIndex = 48;
            this.CBChucVu.SelectedIndexChanged += new System.EventHandler(this.CBChucVu_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 462);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 47;
            this.label3.Text = "Chức Vụ";
            // 
            // labelMatKhau
            // 
            this.labelMatKhau.AutoSize = true;
            this.labelMatKhau.Location = new System.Drawing.Point(12, 430);
            this.labelMatKhau.Name = "labelMatKhau";
            this.labelMatKhau.Size = new System.Drawing.Size(53, 13);
            this.labelMatKhau.TabIndex = 46;
            this.labelMatKhau.Text = "Mật Khẩu";
            // 
            // labelTenDangNhap
            // 
            this.labelTenDangNhap.AutoSize = true;
            this.labelTenDangNhap.Location = new System.Drawing.Point(12, 392);
            this.labelTenDangNhap.Name = "labelTenDangNhap";
            this.labelTenDangNhap.Size = new System.Drawing.Size(84, 13);
            this.labelTenDangNhap.TabIndex = 45;
            this.labelTenDangNhap.Text = "Tên Đăng Nhập";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BackColor = System.Drawing.Color.Azure;
            this.txtMatKhau.Location = new System.Drawing.Point(122, 423);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(130, 20);
            this.txtMatKhau.TabIndex = 44;
            this.txtMatKhau.TextChanged += new System.EventHandler(this.txtMatKhau_TextChanged);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Azure;
            this.textBox1.Location = new System.Drawing.Point(122, 385);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(130, 20);
            this.textBox1.TabIndex = 43;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // checkNu
            // 
            this.checkNu.AutoSize = true;
            this.checkNu.Location = new System.Drawing.Point(201, 161);
            this.checkNu.Name = "checkNu";
            this.checkNu.Size = new System.Drawing.Size(40, 17);
            this.checkNu.TabIndex = 42;
            this.checkNu.Text = "Nữ";
            this.checkNu.UseVisualStyleBackColor = true;
            this.checkNu.CheckedChanged += new System.EventHandler(this.checkNu_CheckedChanged);
            // 
            // CheckNam
            // 
            this.CheckNam.AutoSize = true;
            this.CheckNam.Location = new System.Drawing.Point(122, 160);
            this.CheckNam.Name = "CheckNam";
            this.CheckNam.Size = new System.Drawing.Size(48, 17);
            this.CheckNam.TabIndex = 41;
            this.CheckNam.Text = "Nam";
            this.CheckNam.UseVisualStyleBackColor = true;
            this.CheckNam.CheckedChanged += new System.EventHandler(this.CheckNam_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 40;
            this.label4.Text = "Giới Tính";
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Location = new System.Drawing.Point(17, 304);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(32, 13);
            this.Email.TabIndex = 39;
            this.Email.Text = "Email";
            // 
            // SDT
            // 
            this.SDT.AutoSize = true;
            this.SDT.Location = new System.Drawing.Point(17, 265);
            this.SDT.Name = "SDT";
            this.SDT.Size = new System.Drawing.Size(75, 13);
            this.SDT.TabIndex = 38;
            this.SDT.Text = "Số Điện Thoại";
            // 
            // dtNgayVaoLam
            // 
            this.dtNgayVaoLam.Location = new System.Drawing.Point(122, 206);
            this.dtNgayVaoLam.Name = "dtNgayVaoLam";
            this.dtNgayVaoLam.Size = new System.Drawing.Size(200, 20);
            this.dtNgayVaoLam.TabIndex = 37;
            this.dtNgayVaoLam.ValueChanged += new System.EventHandler(this.dtNgayVaoLam_ValueChanged);
            // 
            // txtHoTen
            // 
            this.txtHoTen.BackColor = System.Drawing.Color.Azure;
            this.txtHoTen.Location = new System.Drawing.Point(122, 68);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(130, 20);
            this.txtHoTen.TabIndex = 34;
            this.txtHoTen.TextChanged += new System.EventHandler(this.txtHoTen_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.Azure;
            this.txtEmail.Location = new System.Drawing.Point(122, 301);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(130, 20);
            this.txtEmail.TabIndex = 33;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // NgayVaoLam
            // 
            this.NgayVaoLam.AutoSize = true;
            this.NgayVaoLam.Location = new System.Drawing.Point(17, 212);
            this.NgayVaoLam.Name = "NgayVaoLam";
            this.NgayVaoLam.Size = new System.Drawing.Size(77, 13);
            this.NgayVaoLam.TabIndex = 32;
            this.NgayVaoLam.Text = "Ngày Vào Làm";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 31;
            this.label5.Text = "Ngày Sinh";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 30;
            this.label6.Text = "Họ Tên";
            // 
            // txtSDT
            // 
            this.txtSDT.BackColor = System.Drawing.Color.Azure;
            this.txtSDT.Location = new System.Drawing.Point(122, 258);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(130, 20);
            this.txtSDT.TabIndex = 29;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // QuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1072, 589);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Name = "QuanLyNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NhanVien";
            this.Load += new System.EventHandler(this.GrThemThongTin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GchucNang.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListView lstNhanvien;
        private System.Windows.Forms.ColumnHeader MaNV;
        private System.Windows.Forms.ColumnHeader HoTen;
        private System.Windows.Forms.ColumnHeader SoDienThoai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnInNhanvien;
        private System.Windows.Forms.ColumnHeader NgaySinh;
        private System.Windows.Forms.ColumnHeader GioiTinh;
        private System.Windows.Forms.ColumnHeader DiaChi;
        private System.Windows.Forms.ColumnHeader ChucVu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtNgaySinh;
        private System.Windows.Forms.ComboBox CBChucVu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelMatKhau;
        private System.Windows.Forms.Label labelTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox checkNu;
        private System.Windows.Forms.CheckBox CheckNam;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label SDT;
        private System.Windows.Forms.DateTimePicker dtNgayVaoLam;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label NgayVaoLam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSDT;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox GchucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ColumnHeader LstNgayVaoLam;
        private System.Windows.Forms.ColumnHeader LstEmail;
        private System.Windows.Forms.ColumnHeader LstTendangNhap;
        private System.Windows.Forms.ColumnHeader LstMatKhau;
        private System.Windows.Forms.TextBox txmanv;
        private System.Windows.Forms.Label Lmanv;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lbdiachi;
        private System.Windows.Forms.TextBox txtDiachi;
    }
}