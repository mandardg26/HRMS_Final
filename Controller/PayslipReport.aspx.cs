using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class PayslipReport : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        // every filter dropdown calls this
        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string month = ddlMonth.SelectedValue;
            IReportInterface svc = new ReportService();

            // 1) cards
            PayslipSummary s = svc.GetPayslipSummary();
            litC0.Text = "$" + s.TotalPayroll.ToString("0.00");
            litC1.Text = "$" + s.Deductions.ToString("0.00");
            litC2.Text = "$" + s.NetPay.ToString("0.00");
            litC3.Text = "$" + s.Earnings.ToString("0.00");

            // 2) table
            rptList.DataSource = svc.GetPayslipList(month);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetPayslipChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            string month = ddlMonth.SelectedValue;
            IReportInterface svc = new ReportService();
            List<PayslipRow> list = svc.GetPayslipList(month);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("PayslipId,FullName,PaidAmount,Month,Year");
            foreach (PayslipRow x in list)
            {
                sb.AppendLine("" + x.PayslipId + "," + Csv(x.FullName) + "," + x.PaidAmount + "," + Csv(x.Month) + "," + x.Year);
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=PayslipReport.csv");
            Response.Write(sb.ToString());
            Response.End();
        }

        // puts quotes around text so a comma inside a value does not break the CSV
        private string Csv(string s)
        {
            return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
