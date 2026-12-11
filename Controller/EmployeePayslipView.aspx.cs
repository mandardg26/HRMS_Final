using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeePayslipView : Page
    {
        private IHrmsInterface sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Employee";
            string sessionKey = ModuleTools.SessionKey(role);
            if (Session[sessionKey] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();
            email = Convert.ToString(Session[sessionKey]);
            sr = new Service();
            DataTable user = sr.GetUser(email, role);
            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
            employeeName = Convert.ToString(user.Rows[0]["EmployeeName"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    Initialize();
                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void Initialize()
        {

        }
        private void BindData()
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id)) throw new Exception("Select a payslip.");
            DataTable data = sr.PayslipSummary(id, userId);
            if (data.Rows.Count == 0)
                throw new Exception("Payslip not available. Legacy MVC files are not included in this Web Forms project.");
            DataRow item = data.Rows[0];
            lblMonth.Text = Server.HtmlEncode(Convert.ToString(item["Month"]));
            lblYear.Text = Server.HtmlEncode(Convert.ToString(item["Year"]));
            lblOrg.Text = Server.HtmlEncode(Convert.ToString(item["OrganizationName"]));
            lblAddress.Text = Server.HtmlEncode(Convert.ToString(item["OrganizationAddress"]));
            lblOrgEmail.Text = Server.HtmlEncode(Convert.ToString(item["OrganizationEmail"]));
            lblOrgPhone.Text = Server.HtmlEncode(Convert.ToString(item["OrganizationPhone"]));
            lblName.Text = Server.HtmlEncode(Convert.ToString(item["EmployeeName"]));
            lblDesignation.Text = Server.HtmlEncode(Convert.ToString(item["DesignationName"]));
            lblEmail.Text = Server.HtmlEncode(Convert.ToString(item["Email"]));
            lblStandard.Text = Server.HtmlEncode(Convert.ToString(item["StandardHours"]));
            lblWorked.Text = Server.HtmlEncode(Convert.ToString(item["WorkedHours"]));
            lblRate.Text = Server.HtmlEncode(Convert.ToString(item["HourlyRate"]));
            lblEarn.Text = Server.HtmlEncode(Convert.ToString(item["TotalEarnings"]));
            lblDeduct.Text = Server.HtmlEncode(Convert.ToString(item["TotalDeductions"]));
            lblNet.Text = Server.HtmlEncode(Convert.ToString(item["NetSalary"]));
            gvEarnings.DataSource = sr.PayslipItems(id, userId, "Earning");
            gvEarnings.DataBind();
            gvDeductions.DataSource = sr.PayslipItems(id, userId, "Deduction");
            gvDeductions.DataBind();
            pnlPayslip.Visible = true;
        }
        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }
        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }

    }
}
