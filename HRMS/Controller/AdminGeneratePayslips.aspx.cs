using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminGeneratePayslips : Page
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
                    BindEmployees();

                    txtYear.Text = DateTime.Now.Year.ToString();
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void BindEmployees()
        {
            DataTable dt = sr.SalaryEmployees();

            ddlEmployee.DataSource = dt;
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserId";

            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(
                0,
                new ListItem("-- Select Employee --", "")
            );

            ddlEmployee.Items.Insert(
                1,
                new ListItem("All Employees With Salary", "ALL")
            );

            ddlEmployee.SelectedIndex = 0;
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                if (ddlEmployee.SelectedValue == "")
                {
                    ShowError("Please select an employee.");
                    return;
                }

                if (ddlMonth.SelectedValue == "")
                {
                    ShowError("Please select a month.");
                    return;
                }

                int month = Convert.ToInt32(ddlMonth.SelectedValue);

                int year;

                if (!int.TryParse(txtYear.Text, out year)
                    || year < 2000 || year > 2100)
                {
                    ShowError("Please enter a valid year.");
                    return;
                }

                if (ddlEmployee.SelectedValue == "ALL")
                {
                    GenerateAllPayslips(month, year);
                }
                else
                {
                    int userId = Convert.ToInt32(
                        ddlEmployee.SelectedValue
                    );

                    GenerateSinglePayslip(userId, month, year);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void GenerateSinglePayslip(
            int userId, int month, int year)
        {
            DataTable result = sr.GeneratePayslip(
                userId,
                month,
                year
            );

            string message = ModuleTools.Message(result);

            DataTable payslips = sr.PayslipList(
                userId,
                month,
                year,
                null,
                null,
                ""
            );

            foreach (DataRow row in payslips.Rows)
            {
                if (Convert.ToString(row["Status"]) == "Generated")
                {
                    int payslipId = Convert.ToInt32(
                        row["PayslipId"]
                    );

                    Response.Redirect(
                        "AdminPayslipView.aspx?id=" + payslipId,
                        false
                    );

                    Context.ApplicationInstance.CompleteRequest();

                    return;
                }
            }

            ShowError(message + " Payslip preview is not available.");
        }

        private void GenerateAllPayslips(int month, int year)
        {
            DataTable employees = sr.SalaryEmployees();

            if (employees.Rows.Count == 0)
            {
                ShowError("No employees with assigned salaries found.");
                return;
            }

            string message = "";
            bool hasError = false;

            foreach (DataRow row in employees.Rows)
            {
                int userId = Convert.ToInt32(row["UserId"]);

                string name = Convert.ToString(
                    row["EmployeeName"]
                );

                try
                {
                    DataTable result = sr.GeneratePayslip(
                        userId,
                        month,
                        year
                    );

                    message += name + ": " +
                        ModuleTools.Message(result) + " ";
                }
                catch (Exception ex)
                {
                    hasError = true;

                    message += name + ": " +
                        ex.Message + " ";
                }
            }

            if (hasError)
            {
                ShowError(message);
            }
            else
            {
                ShowMessage(message);
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = "alert alert-success d-block";

            lblMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}