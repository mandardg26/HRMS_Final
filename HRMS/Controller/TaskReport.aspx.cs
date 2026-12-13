using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class TaskReport : System.Web.UI.Page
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
            TaskSummary s = svc.GetTaskSummary();
            litC0.Text = s.TotalTasks.ToString();
            litC1.Text = s.CompletedTasks.ToString();
            litC2.Text = s.OnHoldTasks.ToString();
            litC3.Text = s.OverdueTasks.ToString();

            if (s.TotalTasks > 0)
            {
                pct0 = s.TotalTasks * 100 / s.TotalTasks;
                pct1 = s.CompletedTasks * 100 / s.TotalTasks;
                pct2 = s.OnHoldTasks * 100 / s.TotalTasks;
                pct3 = s.OverdueTasks * 100 / s.TotalTasks;
            }

            // 2) table
            rptList.DataSource = svc.GetTaskList(status, priority);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetTaskChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            string status = ddlStatus.SelectedValue;
            string priority = ddlPriority.SelectedValue;
            IReportInterface svc = new ReportService();
            List<TaskRow> list = svc.GetTaskList(status, priority);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TaskId,TaskName,ProjectName,DueDate,Priority,Status");
            foreach (TaskRow x in list)
            {
                sb.AppendLine("" + x.TaskId + "," + Csv(x.TaskName) + "," + Csv(x.ProjectName) + "," + Csv(x.DueDate) + "," + Csv(x.Priority) + "," + Csv(x.Status));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=TaskReport.csv");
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
