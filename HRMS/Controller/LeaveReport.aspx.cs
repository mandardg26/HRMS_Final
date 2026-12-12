using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class LeaveReport : System.Web.UI.Page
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
            LeaveSummary s = svc.GetLeaveSummary(days);
            litC0.Text = s.TotalLeaves.ToString();
            litC1.Text = s.ApprovedLeaves.ToString();
            litC2.Text = s.PendingRequests.ToString();
            litC3.Text = s.RejectedLeaves.ToString();

            // 2) table
            rptList.DataSource = svc.GetLeaveList(status, days);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetLeaveChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            int days = int.Parse(ddlRange.SelectedValue);
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();
            List<LeaveRow> list = svc.GetLeaveList(status, days);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Id,FullName,LeaveType,StartDate,EndDate,NumberOfDays,Reason,ApprovedBy,Status,StatusHistory");
            foreach (LeaveRow x in list)
            {
                sb.AppendLine("" + x.Id + "," + Csv(x.FullName) + "," + Csv(x.LeaveType) + "," + Csv(x.StartDate) + "," + Csv(x.EndDate) + "," + x.NumberOfDays + "," + Csv(x.Reason) + "," + Csv(x.ApprovedBy) + "," + Csv(x.Status) + "," + Csv(x.StatusHistory));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=LeaveReport.csv");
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
