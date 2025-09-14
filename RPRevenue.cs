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
using HotelManagamentSystem.DAO;

namespace HotelManagamentSystem
{
    public partial class RPRevenue : Form
    {
        string type;

        DateTime? Begin = null;
        DateTime? End = null;
        public RPRevenue()
        {
            InitializeComponent();
        }
        public DateTime? Begin1 { get => Begin; set => Begin = value; }
        public DateTime? End1 { get => End; set => End = value; }
        public string Type { get => type; set => type = value; }

        public RPRevenue(string type, DateTime? begin, DateTime? end)
        {
            InitializeComponent();
            this.Type = type;
            this.Begin1 = begin;
            this.End1 = end;
        }
        void ShowReport(DataTable dt, string DataSet)
        {
            reportViewer1.LocalReport.ReportEmbeddedResource = "HotelManagamentSystem.ReportRevenue.rdlc";

            ReportDataSource rds = new ReportDataSource(DataSet, dt);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
        void ShowReport1(DataTable dt, string DataSet)
        {
            reportViewer1.LocalReport.ReportEmbeddedResource = "HotelManagamentSystem.ReportRevenue1.rdlc";

            ReportDataSource rds = new ReportDataSource(DataSet, dt);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }

        DataTable dt;

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra kiểu báo cáo
                if (!string.IsNullOrEmpty(type))
                {
                    if (type == "Day")
                    {
                        dt = CheckOutDAO.Instance.ShowRevenueByDay();
                        ShowReport(dt,"DataSet1");
                    }
                    else if (type == "Month")
                    {
                        dt = CheckOutDAO.Instance.ShowRevenueByMonth();
                        ShowReport1(dt, "DataSet1");
                    }
                }
                else
                {
                    // Kiểm tra tham số ngày
                    if (Begin != null && End != null)
                    {
                        dt = CheckOutDAO.Instance.ShowRevenueByDate1(Begin, End);
                        ShowReport(dt, "DataSet1");
                    }
                    else if (Begin != null)
                    {
                        dt = CheckOutDAO.Instance.ShowRevenueByDate(Begin);
                        ShowReport(dt, "DataSet1");
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn ngày bắt đầu hoặc khoảng thời gian.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
