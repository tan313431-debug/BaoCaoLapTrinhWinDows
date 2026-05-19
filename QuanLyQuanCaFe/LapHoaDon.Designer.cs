namespace QuanLyQuanCaFe
{
    partial class LapHoaDon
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
            this.Gchonmon = new System.Windows.Forms.GroupBox();
            this.TabMenu = new System.Windows.Forms.TabControl();
            this.tabpageCaPhe = new System.Windows.Forms.TabPage();
            this.tabpageTra = new System.Windows.Forms.TabPage();
            this.tabPageBestSeller = new System.Windows.Forms.TabPage();
            this.tabPageYogurt = new System.Windows.Forms.TabPage();
            this.tabPageBanh = new System.Windows.Forms.TabPage();
            this.tabPageNuocEp = new System.Windows.Forms.TabPage();
            this.Ghoadon = new System.Windows.Forms.GroupBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.TongTien = new System.Windows.Forms.Label();
            this.dataGridViewHoaDon = new System.Windows.Forms.DataGridView();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.panelChonMon = new System.Windows.Forms.Panel();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.Gchonmon.SuspendLayout();
            this.TabMenu.SuspendLayout();
            this.Ghoadon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHoaDon)).BeginInit();
            this.panelChonMon.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gchonmon
            // 
            this.Gchonmon.BackColor = System.Drawing.Color.Azure;
            this.Gchonmon.Controls.Add(this.TabMenu);
            this.Gchonmon.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Gchonmon.Location = new System.Drawing.Point(13, 3);
            this.Gchonmon.Name = "Gchonmon";
            this.Gchonmon.Size = new System.Drawing.Size(667, 441);
            this.Gchonmon.TabIndex = 6;
            this.Gchonmon.TabStop = false;
            this.Gchonmon.Text = "Chọn Món";
            this.Gchonmon.Enter += new System.EventHandler(this.Gchonmon_Enter);
            // 
            // TabMenu
            // 
            this.TabMenu.Controls.Add(this.tabpageCaPhe);
            this.TabMenu.Controls.Add(this.tabpageTra);
            this.TabMenu.Controls.Add(this.tabPageBestSeller);
            this.TabMenu.Controls.Add(this.tabPageYogurt);
            this.TabMenu.Controls.Add(this.tabPageBanh);
            this.TabMenu.Controls.Add(this.tabPageNuocEp);
            this.TabMenu.Location = new System.Drawing.Point(6, 19);
            this.TabMenu.Name = "TabMenu";
            this.TabMenu.SelectedIndex = 0;
            this.TabMenu.Size = new System.Drawing.Size(652, 398);
            this.TabMenu.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.TabMenu.TabIndex = 1;
            // 
            // tabpageCaPhe
            // 
            this.tabpageCaPhe.BackColor = System.Drawing.Color.Wheat;
            this.tabpageCaPhe.Location = new System.Drawing.Point(4, 22);
            this.tabpageCaPhe.Name = "tabpageCaPhe";
            this.tabpageCaPhe.Padding = new System.Windows.Forms.Padding(3);
            this.tabpageCaPhe.Size = new System.Drawing.Size(644, 372);
            this.tabpageCaPhe.TabIndex = 0;
            this.tabpageCaPhe.Text = "Cà Phê";
            this.tabpageCaPhe.Click += new System.EventHandler(this.tabpageCaPhe_Click);
            // 
            // tabpageTra
            // 
            this.tabpageTra.BackColor = System.Drawing.Color.Linen;
            this.tabpageTra.Location = new System.Drawing.Point(4, 22);
            this.tabpageTra.Name = "tabpageTra";
            this.tabpageTra.Padding = new System.Windows.Forms.Padding(3);
            this.tabpageTra.Size = new System.Drawing.Size(644, 372);
            this.tabpageTra.TabIndex = 1;
            this.tabpageTra.Text = "Trà";
            // 
            // tabPageBestSeller
            // 
            this.tabPageBestSeller.Location = new System.Drawing.Point(4, 22);
            this.tabPageBestSeller.Name = "tabPageBestSeller";
            this.tabPageBestSeller.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBestSeller.Size = new System.Drawing.Size(644, 372);
            this.tabPageBestSeller.TabIndex = 2;
            this.tabPageBestSeller.Text = " BestSeller";
            this.tabPageBestSeller.UseVisualStyleBackColor = true;
            // 
            // tabPageYogurt
            // 
            this.tabPageYogurt.Location = new System.Drawing.Point(4, 22);
            this.tabPageYogurt.Name = "tabPageYogurt";
            this.tabPageYogurt.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageYogurt.Size = new System.Drawing.Size(644, 372);
            this.tabPageYogurt.TabIndex = 3;
            this.tabPageYogurt.Text = "Yogurt";
            this.tabPageYogurt.UseVisualStyleBackColor = true;
            // 
            // tabPageBanh
            // 
            this.tabPageBanh.Location = new System.Drawing.Point(4, 22);
            this.tabPageBanh.Name = "tabPageBanh";
            this.tabPageBanh.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBanh.Size = new System.Drawing.Size(644, 372);
            this.tabPageBanh.TabIndex = 4;
            this.tabPageBanh.Text = "Bánh Ngọt";
            this.tabPageBanh.UseVisualStyleBackColor = true;
            // 
            // tabPageNuocEp
            // 
            this.tabPageNuocEp.Location = new System.Drawing.Point(4, 22);
            this.tabPageNuocEp.Name = "tabPageNuocEp";
            this.tabPageNuocEp.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageNuocEp.Size = new System.Drawing.Size(644, 372);
            this.tabPageNuocEp.TabIndex = 5;
            this.tabPageNuocEp.Text = "Nước Ép";
            this.tabPageNuocEp.UseVisualStyleBackColor = true;
            // 
            // Ghoadon
            // 
            this.Ghoadon.BackColor = System.Drawing.Color.Azure;
            this.Ghoadon.Controls.Add(this.txtTongTien);
            this.Ghoadon.Controls.Add(this.TongTien);
            this.Ghoadon.Controls.Add(this.dataGridViewHoaDon);
            this.Ghoadon.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Ghoadon.Location = new System.Drawing.Point(758, 15);
            this.Ghoadon.Name = "Ghoadon";
            this.Ghoadon.Size = new System.Drawing.Size(481, 427);
            this.Ghoadon.TabIndex = 7;
            this.Ghoadon.TabStop = false;
            this.Ghoadon.Text = "Hóa Đơn";
            this.Ghoadon.Enter += new System.EventHandler(this.Ghoadon_Enter);
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(321, 374);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(100, 22);
            this.txtTongTien.TabIndex = 2;
            this.txtTongTien.TextChanged += new System.EventHandler(this.txtTongTien_TextChanged);
            // 
            // TongTien
            // 
            this.TongTien.AutoSize = true;
            this.TongTien.Location = new System.Drawing.Point(227, 377);
            this.TongTien.Name = "TongTien";
            this.TongTien.Size = new System.Drawing.Size(65, 13);
            this.TongTien.TabIndex = 1;
            this.TongTien.Text = "Tổng Tiền :";
            // 
            // dataGridViewHoaDon
            // 
            this.dataGridViewHoaDon.BackgroundColor = System.Drawing.Color.Linen;
            this.dataGridViewHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewHoaDon.Location = new System.Drawing.Point(20, 19);
            this.dataGridViewHoaDon.Name = "dataGridViewHoaDon";
            this.dataGridViewHoaDon.Size = new System.Drawing.Size(442, 334);
            this.dataGridViewHoaDon.TabIndex = 0;
            this.dataGridViewHoaDon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewHoaDon_CellContentClick);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThanhToan.Location = new System.Drawing.Point(1079, 425);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(141, 34);
            this.btnThanhToan.TabIndex = 8;
            this.btnThanhToan.Text = "Thanh Toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // panelChonMon
            // 
            this.panelChonMon.BackColor = System.Drawing.Color.Ivory;
            this.panelChonMon.Controls.Add(this.Gchonmon);
            this.panelChonMon.Location = new System.Drawing.Point(12, 12);
            this.panelChonMon.Name = "panelChonMon";
            this.panelChonMon.Size = new System.Drawing.Size(695, 447);
            this.panelChonMon.TabIndex = 9;
            this.panelChonMon.Paint += new System.Windows.Forms.PaintEventHandler(this.panelChonMon_Paint);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnThoat.Location = new System.Drawing.Point(778, 428);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 31);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnInHoaDon.Location = new System.Drawing.Point(881, 427);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(75, 31);
            this.btnInHoaDon.TabIndex = 11;
            this.btnInHoaDon.Text = "In Hóa Đơn";
            this.btnInHoaDon.UseVisualStyleBackColor = false;
            this.btnInHoaDon.Click += new System.EventHandler(this.btnInHoaDon_Click);
            // 
            // LapHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.ClientSize = new System.Drawing.Size(1251, 471);
            this.Controls.Add(this.btnInHoaDon);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnThanhToan);
            this.Controls.Add(this.Ghoadon);
            this.Controls.Add(this.panelChonMon);
            this.Name = "LapHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ManHinhChinh_Load);
            this.Gchonmon.ResumeLayout(false);
            this.TabMenu.ResumeLayout(false);
            this.Ghoadon.ResumeLayout(false);
            this.Ghoadon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHoaDon)).EndInit();
            this.panelChonMon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox Gchonmon;
        private System.Windows.Forms.GroupBox Ghoadon;
        private System.Windows.Forms.TabControl TabMenu;
        private System.Windows.Forms.TabPage tabpageCaPhe;
        private System.Windows.Forms.TabPage tabpageTra;
        private System.Windows.Forms.DataGridView dataGridViewHoaDon;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Label TongTien;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Panel panelChonMon;
        private System.Windows.Forms.TabPage tabPageBestSeller;
        private System.Windows.Forms.TabPage tabPageYogurt;
        private System.Windows.Forms.TabPage tabPageBanh;
        private System.Windows.Forms.TabPage tabPageNuocEp;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnInHoaDon;
    }
}

