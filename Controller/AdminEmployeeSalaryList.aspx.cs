using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminEmployeeSalaryList : Page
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
            ModuleTools.FillList(
                ddlDesignation,
                sr.GetDesignations(null),
                "DesignationId",
                "Name",
                "All Designations"
            );

            ModuleTools.FillMonths(ddlMonth, false);

            ModuleTools.FillYears(ddlYear, false);
        }

        private DataTable GetRecords()
        {
            ModuleTools.CheckDateRange(txtStart, txtEnd);

            DateTime? startDate = ModuleTools.DateValue(txtStart);
            DateTime? endDate = ModuleTools.DateValue(txtEnd);

            DateTime? filterDate = null;

            if (ddlSort.SelectedValue == "LastMonth")
            {
                filterDate = DateTime.Today.AddMonths(-1);
            }
            else if (ddlSort.SelectedValue == "Last7Days")
            {
                filterDate = DateTime.Today.AddDays(-7);
            }

            if (filterDate.HasValue)
            {
                if (!startDate.HasValue ||
                    startDate.Value < filterDate.Value)
                {
                    startDate = filterDate;
                }
            }

            DataTable dt = sr.SalaryList(
                txtSearch.Text.Trim(),
                ModuleTools.SelectedId(ddlDesignation),
                startDate,
                endDate
            );

            if (ddlSort.SelectedValue == "ASC")
            {
                dt.DefaultView.Sort = "EmployeeName ASC";
            }
            else if (ddlSort.SelectedValue == "DESC")
            {
                dt.DefaultView.Sort = "EmployeeName DESC";
            }
            else
            {
                dt.DefaultView.Sort =
                    "DateOfJoining DESC, SalaryId DESC";
            }

            return dt.DefaultView.ToTable();
        }

        private void BindData()
        {
            ModuleTools.BindGrid(
                gvSalaries,
                GetRecords(),
                ViewState
            );
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;
                pnlDetails.Visible = false;

                gvSalaries.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                txtStart.Text = "";
                txtEnd.Text = "";
                txtSearch.Text = "";

                ddlDesignation.SelectedIndex = 0;
                ddlSort.SelectedIndex = 0;

                gvSalaries.PageIndex = 0;

                lblMessage.Visible = false;
                pnlDetails.Visible = false;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvSalaries_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page")
                {
                    return;
                }

                int salaryId;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out salaryId))
                {
                    return;
                }

                if (e.CommandName == "DeleteRecord")
                {
                    DataTable dt = sr.DeleteSalary(salaryId);

                    ShowMessage(ModuleTools.Message(dt));

                    pnlDetails.Visible = false;

                    BindData();
                }
                else if (e.CommandName == "ViewRecord")
                {
                    gvItems.DataSource =
                        sr.SalaryDetails(salaryId);

                    gvItems.DataBind();

                    pnlDetails.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnGenerate_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                List<int> selectedEmployees = new List<int>();

                foreach (GridViewRow row in gvSalaries.Rows)
                {
                    CheckBox chk = (CheckBox)
                        row.FindControl("chkSelect");

                    if (chk != null && chk.Checked)
                    {
                        int userId = Convert.ToInt32(
                            gvSalaries.DataKeys[row.RowIndex]
                            .Values["UserId"]
                        );

                        if (!selectedEmployees.Contains(userId))
                        {
                            selectedEmployees.Add(userId);
                        }
                    }
                }

                if (selectedEmployees.Count == 0)
                {
                    ShowError(new Exception(
                        "Please select at least one employee."
                    ));

                    return;
                }

                int month = ModuleTools.RequiredId(ddlMonth);
                int year = ModuleTools.RequiredId(ddlYear);

                string message = "";

                bool hasError = false;

                int payslipId = 0;

                foreach (int userId in selectedEmployees)
                {
                    try
                    {
                        DataTable dt = sr.GeneratePayslip(
                            userId,
                            month,
                            year
                        );

                        message += "Employee " + userId + ": " +
                            ModuleTools.Message(dt) + " ";

                        if (selectedEmployees.Count == 1)
                        {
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
                                if (Convert.ToString(row["Status"])
                                    == "Generated")
                                {
                                    payslipId = Convert.ToInt32(
                                        row["PayslipId"]
                                    );

                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        hasError = true;

                        message += "Employee " + userId
                            + ": " + ex.Message + " ";
                    }
                }

                if (selectedEmployees.Count == 1 &&
                    payslipId > 0 && !hasError)
                {
                    Response.Redirect(
                        "AdminPayslipView.aspx?id=" + payslipId,
                        false
                    );

                    Context.ApplicationInstance.CompleteRequest();

                    return;
                }

                if (hasError)
                {
                    ShowError(new Exception(message));
                }
                else if (selectedEmployees.Count == 1 &&
                         payslipId == 0)
                {
                    ShowError(new Exception(
                        message +
                        " A Web Forms payslip could not be opened."
                    ));
                }
                else
                {
                    ShowMessage(message);
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            try
            {
                gvSalaries.PageIndex = e.NewPageIndex;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void ddlSizegvSalaries_Changed(
            object sender,
            EventArgs e)
        {
            try
            {
                gvSalaries.PageSize = Convert.ToInt32(
                    ddlSizegvSalaries.SelectedValue
                );

                gvSalaries.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnExport_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                ModuleTools.ExportCsv(
                    Response,
                    GetRecords(),
                    "Employee_Salaries"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrint_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                ModuleTools.PrintTable(
                    Response,
                    GetRecords(),
                    "Employee Salaries"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected string GetProfileUrl(object value)
        {
            string path = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(path))
            {
                return "";
            }

            path = path.Replace("\\", "/");

            if (path.Contains("..") ||
                path.Contains(":") ||
                path.StartsWith("//"))
            {
                return "";
            }

            path = path.TrimStart('~', '/');

            string extension = Path.GetExtension(path).ToLower();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png" &&
                extension != ".webp" &&
                extension != ".gif")
            {
                return "";
            }

            try
            {
                string url = "~/" + path;

                if (File.Exists(Server.MapPath(url)))
                {
                    return url;
                }

                url = "~/Controller/" + path;

                if (File.Exists(Server.MapPath(url)))
                {
                    return url;
                }
            }
            catch
            {
                return "";
            }

            return "";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-success d-block";

            lblMessage.Visible = true;
        }

        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);

            lblMessage.CssClass =
                "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}