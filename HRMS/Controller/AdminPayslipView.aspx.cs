using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminPayslipView : Page
    {
        private IHrmsInterface sr;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            string sessionKey = ModuleTools.SessionKey("Admin");

            if (Session[sessionKey] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            sr = new Service();

            string email = Convert.ToString(Session[sessionKey]);

            DataTable user = sr.GetUser(email, "Admin");

            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindPayslip();
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void BindPayslip()
        {
            int payslipId;

            if (!int.TryParse(
                Request.QueryString["id"], out payslipId)
                || payslipId <= 0)
            {
                ShowError("Please select a valid payslip.");
                return;
            }

            DataTable dt = sr.PayslipSummary(
                payslipId,
                null
            );

            if (dt.Rows.Count == 0)
            {
                ShowError("Payslip not available.");
                return;
            }

            DataRow row = dt.Rows[0];

            lblMonth.Text = Server.HtmlEncode(
                Convert.ToString(row["Month"])
            );

            lblYear.Text = Server.HtmlEncode(
                Convert.ToString(row["Year"])
            );

            lblHoursMonth.Text = lblMonth.Text;

            // Organization Details

            lblOrg.Text = Server.HtmlEncode(
                Convert.ToString(row["OrganizationName"])
            );

            lblAddress.Text = Server.HtmlEncode(
                Convert.ToString(row["OrganizationAddress"])
            );

            lblOrgEmail.Text = Server.HtmlEncode(
                Convert.ToString(row["OrganizationEmail"])
            );

            lblOrgPhone.Text = Server.HtmlEncode(
                Convert.ToString(row["OrganizationPhone"])
            );

            // Employee Details

            lblName.Text = Server.HtmlEncode(
                Convert.ToString(row["EmployeeName"])
            );

            lblDesignation.Text = Server.HtmlEncode(
                Convert.ToString(row["DesignationName"])
            );

            lblEmail.Text = Server.HtmlEncode(
                Convert.ToString(row["Email"])
            );

            lblEmployeePhone.Text = Server.HtmlEncode(
                Convert.ToString(row["EmployeePhone"])
            );

            // Working Hours

            lblStandard.Text = Convert.ToDecimal(
                row["StandardHours"]
            ).ToString("0.##");

            lblWorked.Text = Convert.ToDecimal(
                row["WorkedHours"]
            ).ToString("0.##");

            lblRate.Text = FormatAmount(
                row["HourlyRate"]
            );

            // Net Salary

            lblNet.Text = FormatAmount(
                row["NetSalary"]
            );

            lblNetDisplay.Text = lblNet.Text;

            // Bind Earnings

            DataTable earnings = sr.PayslipItems(
                payslipId,
                null,
                "Earning"
            );

            earnings.Rows.Add(
                "Total Earnings",
                row["TotalEarnings"]
            );

            gvEarnings.DataSource = earnings;

            gvEarnings.DataBind();

            gvEarnings.Rows[
                gvEarnings.Rows.Count - 1
            ].CssClass = "payslip-total-row";

            // Bind Deductions

            DataTable deductions = sr.PayslipItems(
                payslipId,
                null,
                "Deduction"
            );

            deductions.Rows.Add(
                "Total Deductions",
                row["TotalDeductions"]
            );

            gvDeductions.DataSource = deductions;

            gvDeductions.DataBind();

            gvDeductions.Rows[
                gvDeductions.Rows.Count - 1
            ].CssClass = "payslip-total-row";

            pnlPayslip.Visible = true;
        }

        private string FormatAmount(object amount)
        {
            return Convert.ToDecimal(amount).ToString(
                "N2",
                CultureInfo.InvariantCulture
            );
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = "alert alert-danger d-block";

            lblMessage.Visible = true;

            pnlPayslip.Visible = false;
        }
    }
}