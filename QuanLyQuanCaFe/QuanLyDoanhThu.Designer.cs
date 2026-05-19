namespace QuanLyQuanCaFe
{
    partial class QuanLyDoanhThu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.GBoLoc = new System.Windows.Forms.GroupBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnInBaoCaoDoanhThu = new System.Windows.Forms.Button();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dtDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtTuNgay = new System.Windows.Forms.DateTimePicker();
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.dsHoaDon1 = new QuanLyQuanCaFe.dsHoaDon();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.GBieuDoDoanhThu = new System.Windows.Forms.GroupBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtGiaTriTb = new System.Windows.Forms.TextBox();
            this.txtTongDoanhThu = new System.Windows.Forms.TextBox();
            this.txtTongSoHoaDon = new System.Windows.Forms.TextBox();
            this.labelTongDoanhThu = new System.Windows.Forms.Label();
            this.labelGiaTriTb = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.GrChiTietDoanhThu = new System.Windows.Forms.GroupBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.GBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsHoaDon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.GBieuDoDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.GrChiTietDoanhThu.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(150, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quản Lý Doanh Thu";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // GBoLoc
            // 
            this.GBoLoc.BackColor = System.Drawing.Color.Azure;
            this.GBoLoc.Controls.Add(this.btnThoat);
            this.GBoLoc.Controls.Add(this.btnThongKe);
            this.GBoLoc.Controls.Add(this.btnInBaoCaoDoanhThu);
            this.GBoLoc.Controls.Add(this.labelDenNgay);
            this.GBoLoc.Controls.Add(this.btnLamMoi);
            this.GBoLoc.Controls.Add(this.dtDenNgay);
            this.GBoLoc.Controls.Add(this.dtTuNgay);
            this.GBoLoc.Controls.Add(this.labelTuNgay);
            this.GBoLoc.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.GBoLoc.Location = new System.Drawing.Point(27, 60);
            this.GBoLoc.Name = "GBoLoc";
            this.GBoLoc.Size = new System.Drawing.Size(218, 265);
            this.GBoLoc.TabIndex = 1;
            this.GBoLoc.TabStop = false;
            this.GBoLoc.Text = "Bộ Lọc";
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThongKe.Location = new System.Drawing.Point(128, 157);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(75, 33);
            this.btnThongKe.TabIndex = 6;
            this.btnThongKe.Text = "Thống Kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnInBaoCaoDoanhThu
            // 
            this.btnInBaoCaoDoanhThu.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnInBaoCaoDoanhThu.Location = new System.Drawing.Point(20, 212);
            this.btnInBaoCaoDoanhThu.Name = "btnInBaoCaoDoanhThu";
            this.btnInBaoCaoDoanhThu.Size = new System.Drawing.Size(75, 33);
            this.btnInBaoCaoDoanhThu.TabIndex = 5;
            this.btnInBaoCaoDoanhThu.Text = "In báo cáo\r\n";
            this.btnInBaoCaoDoanhThu.UseVisualStyleBackColor = false;
            this.btnInBaoCaoDoanhThu.Click += new System.EventHandler(this.btnInBaoCaoDoanhThu_Click);
            // 
            // labelDenNgay
            // 
            this.labelDenNgay.AutoSize = true;
            this.labelDenNgay.Location = new System.Drawing.Point(6, 114);
            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Size = new System.Drawing.Size(65, 13);
            this.labelDenNgay.TabIndex = 2;
            this.labelDenNgay.Text = "Đến Ngày :";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnLamMoi.Location = new System.Drawing.Point(20, 157);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(75, 33);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // dtDenNgay
            // 
            this.dtDenNgay.Location = new System.Drawing.Point(77, 105);
            this.dtDenNgay.Name = "dtDenNgay";
            this.dtDenNgay.Size = new System.Drawing.Size(123, 22);
            this.dtDenNgay.TabIndex = 3;
            this.dtDenNgay.ValueChanged += new System.EventHandler(this.dtDenNgay_ValueChanged);
            // 
            // dtTuNgay
            // 
            this.dtTuNgay.Location = new System.Drawing.Point(80, 44);
            this.dtTuNgay.Name = "dtTuNgay";
            this.dtTuNgay.Size = new System.Drawing.Size(123, 22);
            this.dtTuNgay.TabIndex = 1;
            this.dtTuNgay.ValueChanged += new System.EventHandler(this.dtTuNgay_ValueChanged);
            // 
            // labelTuNgay
            // 
            this.labelTuNgay.AutoSize = true;
            this.labelTuNgay.Location = new System.Drawing.Point(6, 44);
            this.labelTuNgay.Name = "labelTuNgay";
            this.labelTuNgay.Size = new System.Drawing.Size(57, 13);
            this.labelTuNgay.TabIndex = 0;
            this.labelTuNgay.Text = "Từ Ngày :";
            // 
            // dsHoaDon1
            // 
            this.dsHoaDon1.DataSetName = "dsHoaDon";
            this.dsHoaDon1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(6, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(520, 243);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // GBieuDoDoanhThu
            // 
            this.GBieuDoDoanhThu.Controls.Add(this.chart1);
            this.GBieuDoDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.GBieuDoDoanhThu.Location = new System.Drawing.Point(277, 60);
            this.GBieuDoDoanhThu.Name = "GBieuDoDoanhThu";
            this.GBieuDoDoanhThu.Size = new System.Drawing.Size(541, 231);
            this.GBieuDoDoanhThu.TabIndex = 3;
            this.GBieuDoDoanhThu.TabStop = false;
            this.GBieuDoDoanhThu.Text = "Biểu Đồ Doanh Thu Theo ngày";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(6, 19);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(527, 206);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chartDoanhThu";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Azure;
            this.groupBox3.Controls.Add(this.txtGiaTriTb);
            this.groupBox3.Controls.Add(this.txtTongDoanhThu);
            this.groupBox3.Controls.Add(this.txtTongSoHoaDon);
            this.groupBox3.Controls.Add(this.labelTongDoanhThu);
            this.groupBox3.Controls.Add(this.labelGiaTriTb);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox3.Location = new System.Drawing.Point(30, 348);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(215, 217);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tổng Doanh Thu";
            // 
            // txtGiaTriTb
            // 
            this.txtGiaTriTb.Location = new System.Drawing.Point(63, 169);
            this.txtGiaTriTb.Multiline = true;
            this.txtGiaTriTb.Name = "txtGiaTriTb";
            this.txtGiaTriTb.Size = new System.Drawing.Size(134, 34);
            this.txtGiaTriTb.TabIndex = 8;
            this.txtGiaTriTb.TextChanged += new System.EventHandler(this.txtGiaTriTb_TextChanged);
            // 
            // txtTongDoanhThu
            // 
            this.txtTongDoanhThu.Location = new System.Drawing.Point(64, 49);
            this.txtTongDoanhThu.Multiline = true;
            this.txtTongDoanhThu.Name = "txtTongDoanhThu";
            this.txtTongDoanhThu.Size = new System.Drawing.Size(133, 35);
            this.txtTongDoanhThu.TabIndex = 7;
            this.txtTongDoanhThu.TextChanged += new System.EventHandler(this.txtTongDoanhThu_TextChanged);
            // 
            // txtTongSoHoaDon
            // 
            this.txtTongSoHoaDon.Location = new System.Drawing.Point(64, 113);
            this.txtTongSoHoaDon.Multiline = true;
            this.txtTongSoHoaDon.Name = "txtTongSoHoaDon";
            this.txtTongSoHoaDon.Size = new System.Drawing.Size(133, 34);
            this.txtTongSoHoaDon.TabIndex = 6;
            this.txtTongSoHoaDon.TextChanged += new System.EventHandler(this.txtTongSoHoaDon_TextChanged);
            // 
            // labelTongDoanhThu
            // 
            this.labelTongDoanhThu.AutoSize = true;
            this.labelTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.labelTongDoanhThu.Location = new System.Drawing.Point(14, 33);
            this.labelTongDoanhThu.Name = "labelTongDoanhThu";
            this.labelTongDoanhThu.Size = new System.Drawing.Size(98, 13);
            this.labelTongDoanhThu.TabIndex = 5;
            this.labelTongDoanhThu.Text = "Tổng Doanh Thu ";
            // 
            // labelGiaTriTb
            // 
            this.labelGiaTriTb.AutoSize = true;
            this.labelGiaTriTb.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.labelGiaTriTb.Location = new System.Drawing.Point(14, 153);
            this.labelGiaTriTb.Name = "labelGiaTriTb";
            this.labelGiaTriTb.Size = new System.Drawing.Size(149, 13);
            this.labelGiaTriTb.TabIndex = 4;
            this.labelGiaTriTb.Text = "Giá trị trung bình /hóa đơn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(15, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tổng Số Hóa Đơn";
            // 
            // GrChiTietDoanhThu
            // 
            this.GrChiTietDoanhThu.Controls.Add(this.dataGridView1);
            this.GrChiTietDoanhThu.Location = new System.Drawing.Point(276, 297);
            this.GrChiTietDoanhThu.Name = "GrChiTietDoanhThu";
            this.GrChiTietDoanhThu.Size = new System.Drawing.Size(534, 268);
            this.GrChiTietDoanhThu.TabIndex = 5;
            this.GrChiTietDoanhThu.TabStop = false;
            this.GrChiTietDoanhThu.Text = "Chi Tiết Doanh Thu";
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThoat.Location = new System.Drawing.Point(128, 212);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 33);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // QuanLyDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 577);
            this.Controls.Add(this.GrChiTietDoanhThu);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.GBieuDoDoanhThu);
            this.Controls.Add(this.GBoLoc);
            this.Controls.Add(this.label1);
            this.Name = "QuanLyDoanhThu";
            this.Text = "QuanLyDoanhThu";
            this.Load += new System.EventHandler(this.QuanLyDoanhThu_Load);
            this.GBoLoc.ResumeLayout(false);
            this.GBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsHoaDon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.GBieuDoDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.GrChiTietDoanhThu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GBoLoc;
        private System.Windows.Forms.Label labelTuNgay;
        private dsHoaDon dsHoaDon1;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnInBaoCaoDoanhThu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DateTimePicker dtDenNgay;
        private System.Windows.Forms.Label labelDenNgay;
        private System.Windows.Forms.DateTimePicker dtTuNgay;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox GBieuDoDoanhThu;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Label labelGiaTriTb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelTongDoanhThu;
        private System.Windows.Forms.TextBox txtGiaTriTb;
        private System.Windows.Forms.TextBox txtTongDoanhThu;
        private System.Windows.Forms.TextBox txtTongSoHoaDon;
        private System.Windows.Forms.GroupBox GrChiTietDoanhThu;
        private System.Windows.Forms.Button btnThoat;
    }
}