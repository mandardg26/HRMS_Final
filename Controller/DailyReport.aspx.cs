using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class DailyReport : System.Web.UI.Page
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
            int days = int.Parse(ddlRange.SelectedValue);
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();

            // 1) cards
            DailySummary s = svc.GetDailySummary(days);
            litC0.Text = s.TotalPresent.ToString();
            litC1.Text = s.CompletedTasks.ToString();
            litC2.Text = s.TotalAbsent.ToString();
            litC3.Text = s.PendingTasks.ToString();

            // 2) table
            rptList.DataSource = svc.GetDailyList(status, days);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetDailyChart(days));

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            int days = int.Parse(ddlRange.SelectedValue);
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();
            List<DailyRow> list = svc.GetDailyList(status, days);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("AttendanceId,FullName,Date,Department,Status");
            foreach (DailyRow x in list)
            {
                sb.AppendLine("" + x.AttendanceId + "," + Csv(x.FullName) + "," + Csv(x.Date) + "," + Csv(x.Department) + "," + Csv(x.Status));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=DailyReport.csv");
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
