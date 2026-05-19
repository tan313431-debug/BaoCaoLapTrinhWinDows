using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaFe
{
    public partial class FormReport : Form
    {
        public FormReport(string reportPath, DataTable data, string datasetName, string title = "Báo cáo")
        {
            InitializeComponent();
            this.Text = title;
            reportViewer1.LocalReport.ReportPath = reportPath;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource(datasetName, data));
            reportViewer1.RefreshReport();
        }
        public bool AutoPrint { get; set; } = false;
        private void FormReport_Load(object sender, EventArgs e)
        {
            reportViewer1.RefreshReport();

            if (AutoPrint)
            {
                
                reportViewer1.LocalReport.SubreportProcessing += (s, ex) => { };
                System.Threading.Thread.Sleep(500);
                reportViewer1.PrintDialog();
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
        }
       
    }
}