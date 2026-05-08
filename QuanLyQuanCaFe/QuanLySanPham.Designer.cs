namespace QuanLyQuanCaFe
{
    partial class QuanLySanPham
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.a = new System.Windows.Forms.Button();
            this.DanhMucSanPham = new System.Windows.Forms.Label();
            this.GDanhSachSanPham = new System.Windows.Forms.GroupBox();
            this.dataGridViewSanPham = new System.Windows.Forms.DataGridView();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.DonGia = new System.Windows.Forms.Label();
            this.GSanPham = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.TenMon = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.GDanhSachSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSanPham)).BeginInit();
            this.GSanPham.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // a
            // 
            this.a.BackColor = System.Drawing.Color.NavajoWhite;
            this.a.Location = new System.Drawing.Point(477, 378);
            this.a.Margin = new System.Windows.Forms.Padding(2);
            this.a.Name = "a";
            this.a.Size = new System.Drawing.Size(65, 35);
            this.a.TabIndex = 3;
            this.a.Text = "Thoát";
            this.a.UseVisualStyleBackColor = false;
            this.a.Click += new System.EventHandler(this.a_Click);
            // 
            // DanhMucSanPham
            // 
            this.DanhMucSanPham.AutoSize = true;
            this.DanhMucSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DanhMucSanPham.Location = new System.Drawing.Point(20, 15);
            this.DanhMucSanPham.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.DanhMucSanPham.Name = "DanhMucSanPham";
            this.DanhMucSanPham.Size = new System.Drawing.Size(225, 25);
            this.DanhMucSanPham.TabIndex = 2;
            this.DanhMucSanPham.Text = "Danh Sách Sản Phẩm";
            this.DanhMucSanPham.Click += new System.EventHandler(this.DanhMucSanPham_Click);
            // 
            // GDanhSachSanPham
            // 
            this.GDanhSachSanPham.BackColor = System.Drawing.Color.Azure;
            this.GDanhSachSanPham.Controls.Add(this.dataGridViewSanPham);
            this.GDanhSachSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GDanhSachSanPham.Location = new System.Drawing.Point(223, 64);
            this.GDanhSachSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.GDanhSachSanPham.Name = "GDanhSachSanPham";
            this.GDanhSachSanPham.Padding = new System.Windows.Forms.Padding(2);
            this.GDanhSachSanPham.Size = new System.Drawing.Size(323, 323);
            this.GDanhSachSanPham.TabIndex = 1;
            this.GDanhSachSanPham.TabStop = false;
            this.GDanhSachSanPham.Text = "Mục Sản Phẩm";
            this.GDanhSachSanPham.Enter += new System.EventHandler(this.GDanhSachSanPham_Enter);
            // 
            // dataGridViewSanPham
            // 
            this.dataGridViewSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSanPham.Location = new System.Drawing.Point(4, 17);
            this.dataGridViewSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridViewSanPham.Name = "dataGridViewSanPham";
            this.dataGridViewSanPham.RowHeadersWidth = 51;
            this.dataGridViewSanPham.RowTemplate.Height = 24;
            this.dataGridViewSanPham.Size = new System.Drawing.Size(315, 293);
            this.dataGridViewSanPham.TabIndex = 0;
            this.dataGridViewSanPham.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSanPham_CellContentClick);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnSua.Location = new System.Drawing.Point(93, 162);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(62, 24);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThem.Location = new System.Drawing.Point(93, 120);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(62, 24);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(80, 72);
            this.txtDonGia.Margin = new System.Windows.Forms.Padding(2);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(76, 20);
            this.txtDonGia.TabIndex = 3;
            this.txtDonGia.TextChanged += new System.EventHandler(this.txtDonGia_TextChanged);
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(80, 27);
            this.txtTenMon.Margin = new System.Windows.Forms.Padding(2);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(76, 20);
            this.txtTenMon.TabIndex = 2;
            this.txtTenMon.TextChanged += new System.EventHandler(this.txtTenMon_TextChanged);
            // 
            // DonGia
            // 
            this.DonGia.AutoSize = true;
            this.DonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DonGia.Location = new System.Drawing.Point(16, 72);
            this.DonGia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.DonGia.Name = "DonGia";
            this.DonGia.Size = new System.Drawing.Size(61, 17);
            this.DonGia.TabIndex = 1;
            this.DonGia.Text = "Đơn giá:";
            this.DonGia.Click += new System.EventHandler(this.DonGia_Click);
            // 
            // GSanPham
            // 
            this.GSanPham.BackColor = System.Drawing.Color.Azure;
            this.GSanPham.Controls.Add(this.btnXoa);
            this.GSanPham.Controls.Add(this.btnSua);
            this.GSanPham.Controls.Add(this.btnThem);
            this.GSanPham.Controls.Add(this.txtDonGia);
            this.GSanPham.Controls.Add(this.txtTenMon);
            this.GSanPham.Controls.Add(this.DonGia);
            this.GSanPham.Controls.Add(this.TenMon);
            this.GSanPham.Location = new System.Drawing.Point(33, 64);
            this.GSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.GSanPham.Name = "GSanPham";
            this.GSanPham.Padding = new System.Windows.Forms.Padding(2);
            this.GSanPham.Size = new System.Drawing.Size(171, 323);
            this.GSanPham.TabIndex = 0;
            this.GSanPham.TabStop = false;
            this.GSanPham.Enter += new System.EventHandler(this.GSanPham_Enter);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnXoa.Location = new System.Drawing.Point(93, 206);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(62, 24);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // TenMon
            // 
            this.TenMon.AutoSize = true;
            this.TenMon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TenMon.Location = new System.Drawing.Point(16, 27);
            this.TenMon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TenMon.Name = "TenMon";
            this.TenMon.Size = new System.Drawing.Size(68, 17);
            this.TenMon.TabIndex = 0;
            this.TenMon.Text = "Tên món:";
            this.TenMon.Click += new System.EventHandler(this.TenMon_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.LightYellow;
            this.groupBox1.Controls.Add(this.a);
            this.groupBox1.Controls.Add(this.DanhMucSanPham);
            this.groupBox1.Controls.Add(this.GDanhSachSanPham);
            this.groupBox1.Controls.Add(this.GSanPham);
            this.groupBox1.Location = new System.Drawing.Point(-11, 3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(554, 444);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // QuanLySanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(541, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "QuanLySanPham";
            this.Text = "QuanLySanPhamcs";
            this.GDanhSachSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSanPham)).EndInit();
            this.GSanPham.ResumeLayout(false);
            this.GSanPham.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button a;
        private System.Windows.Forms.Label DanhMucSanPham;
        private System.Windows.Forms.GroupBox GDanhSachSanPham;
        private System.Windows.Forms.DataGridView dataGridViewSanPham;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Label DonGia;
        private System.Windows.Forms.GroupBox GSanPham;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label TenMon;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}