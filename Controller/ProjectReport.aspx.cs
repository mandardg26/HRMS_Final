using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class ProjectReport : System.Web.UI.Page
    {
        protected int pct0, pct1, pct2, pct3;   // progress / donut percentages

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
            string status = ddlStatus.SelectedValue;
            string priority = ddlPriority.SelectedValue;
            IReportInterface svc = new ReportService();

            // 1) cards
            ProjectSummary s = svc.GetProjectSummary();
            litC0.Text = s.TotalProjects.ToString();
            litC1.Text = s.CompletedProjects.ToString();
            litC2.Text = s.OverdueProjects.ToString();
            litC3.Text = s.OnholdProjects.ToString();

            if (s.TotalProjects > 0)
            {
                pct0 = s.TotalProjects * 100 / s.TotalProjects;
                pct1 = s.CompletedProjects * 100 / s.TotalProjects;
                pct2 = s.OverdueProjects * 100 / s.TotalProjects;
                pct3 = s.OnholdProjects * 100 / s.TotalProjects;
            }

            // 2) table
            rptList.DataSource = svc.GetProjectList(status, priority);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetProjectChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            string status = ddlStatus.SelectedValue;
            string priority = ddlPriority.SelectedValue;
            IReportInterface svc = new ReportService();
            List<ProjectRow> list = svc.GetProjectList(status, priority);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("ProjectId,ProjectName,Leader,Deadline,Priority,Status");
            foreach (ProjectRow x in list)
            {
                sb.AppendLine("" + x.ProjectId + "," + Csv(x.ProjectName) + "," + Csv(x.Leader) + "," + Csv(x.Deadline) + "," + Csv(x.Priority) + "," + Csv(x.Status));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=ProjectReport.csv");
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
