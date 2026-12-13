using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class AttendanceReport : System.Web.UI.Page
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
            AttendanceSummary s = svc.GetAttendanceSummary(days);
            litC0.Text = s.TotalWorkingDays.ToString();
            litC1.Text = s.TotalLeaveTaken.ToString();
            litC2.Text = s.TotalHolidays.ToString();
            litC3.Text = s.TotalHalfdays.ToString();

            // 2) table
            rptList.DataSource = svc.GetAttendanceList(status, days);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetAttendanceChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            int days = int.Parse(ddlRange.SelectedValue);
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();
            List<AttendanceRow> list = svc.GetAttendanceList(status, days);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("AttendanceId,FullName,Date,CheckIn,CheckOut,LunchIn,LunchOut,Status,WorkingHours,OvertimeHours,BreakHours");
            foreach (AttendanceRow x in list)
            {
                sb.AppendLine("" + x.AttendanceId + "," + Csv(x.FullName) + "," + Csv(x.Date) + "," + Csv(x.CheckIn) + "," + Csv(x.CheckOut) + "," + Csv(x.LunchIn) + "," + Csv(x.LunchOut) + "," + Csv(x.Status) + "," + Csv(x.WorkingHours) + "," + Csv(x.OvertimeHours) + "," + Csv(x.BreakHours));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=AttendanceReport.csv");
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
