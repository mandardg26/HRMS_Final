using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using HRMS.ReportLogic;

namespace HRMS
{
    public partial class EmployeeReport : System.Web.UI.Page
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
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();

            // 1) cards
            EmployeeSummary s = svc.GetEmployeeSummary();
            litC0.Text = s.TotalEmployee.ToString();
            litC1.Text = s.TotalDepartment.ToString();
            litC2.Text = s.ActiveEmployee.ToString();
            litC3.Text = s.TotalRoles.ToString();

            // 2) table
            rptList.DataSource = svc.GetEmployeeList(status);
            rptList.DataBind();

            // 3) chart (the data is passed to the page as JSON text)
            hfChart.Value = new JavaScriptSerializer().Serialize(svc.GetEmployeeChart());

            svc.CloseConnection();
        }

        // Export button: downloads the table as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            string status = ddlStatus.SelectedValue;
            IReportInterface svc = new ReportService();
            List<EmployeeRow> list = svc.GetEmployeeList(status);
            svc.CloseConnection();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("UserId,FullName,Email,Department,PhoneNumber,DateOfJoining,Status");
            foreach (EmployeeRow x in list)
            {
                sb.AppendLine("" + x.UserId + "," + Csv(x.FullName) + "," + Csv(x.Email) + "," + Csv(x.Department) + "," + Csv(x.PhoneNumber) + "," + Csv(x.DateOfJoining) + "," + Csv(x.Status));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=EmployeeReport.csv");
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
