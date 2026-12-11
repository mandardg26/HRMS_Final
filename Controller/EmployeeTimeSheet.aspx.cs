using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeeTimeSheet : Page
    {
        IHrmsInterface sr;

        int userId;


        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            sr = new Service();

            string email =
                Convert.ToString(Session["Usession"]);

            DataTable user = sr.GetUser(email, "Employee");

            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            userId = Convert.ToInt32(
                user.Rows[0]["UserId"]
            );
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    ViewState["Period"] = "All";

                    LoadProjects();

                    txtDate.Text =
                        DateTime.Today.ToString("yyyy-MM-dd");

                    BindData();

                    if (Session["EmployeeTimesheetMessage"] != null)
                    {
                        ShowMessage(
                            Convert.ToString(
                                Session["EmployeeTimesheetMessage"]
                            )
                        );

                        Session.Remove("EmployeeTimesheetMessage");
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }


        // Load available projects

        private void LoadProjects()
        {
            ModuleTools.FillList(
                ddlAddProject,
                sr.GetProjects(),
                "ProjectId",
                "ProjectName",
                "Select a Project"
            );
        }


        // Get timesheet records

        private DataTable GetRecords()
        {
            string period =
                Convert.ToString(ViewState["Period"]);

            if (period == "")
            {
                period = "All";
            }

            DataTable dt = sr.GetTimesheets(
                userId,
                "Mine",
                "",
                "",
                null,
                period
            );

            string search = txtSearch.Text.Trim();

            if (search != "")
            {
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    string projectName =
                        Convert.ToString(
                            dt.Rows[i]["ProjectName"]
                        );

                    if (projectName.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) < 0)
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }
            }

            if (ddlSort.SelectedValue == "ASC")
            {
                dt.DefaultView.Sort =
                    "Date ASC, TimesheetId ASC";
            }
            else if (ddlSort.SelectedValue == "DESC")
            {
                dt.DefaultView.Sort =
                    "Date DESC, TimesheetId DESC";
            }

            return dt.DefaultView.ToTable();
        }


        // Bind GridView

        private void BindData()
        {
            try
            {
                DataTable dt = GetRecords();

                ModuleTools.BindGrid(
                    gvTimesheets,
                    dt,
                    ViewState
                );

                int total = dt.Rows.Count;

                int firstRecord = 0;

                int lastRecord = 0;

                if (total > 0)
                {
                    firstRecord =
                        (gvTimesheets.PageIndex *
                         gvTimesheets.PageSize) + 1;

                    lastRecord = Math.Min(
                        firstRecord +
                        gvTimesheets.PageSize - 1,
                        total
                    );
                }

                lblEntries.Text =
                    "Showing " + firstRecord +
                    " to " + lastRecord +
                    " of " + total +
                    " entries";

                lblCurrentPage.Text =
                    (gvTimesheets.PageIndex + 1).ToString();

                btnPrevious.Enabled =
                    gvTimesheets.PageIndex > 0;

                btnNext.Enabled =
                    gvTimesheets.PageIndex <
                    gvTimesheets.PageCount - 1;

                SetActivePeriod();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }


        // All, Weekly and Monthly filters

        private void SetActivePeriod()
        {
            string period =
                Convert.ToString(ViewState["Period"]);

            btnAll.CssClass =
                "btn period-button";

            btnWeekly.CssClass =
                "btn period-button";

            btnMonthly.CssClass =
                "btn period-button";

            if (period == "Weekly")
            {
                btnWeekly.CssClass += " period-active";
            }
            else if (period == "Monthly")
            {
                btnMonthly.CssClass += " period-active";
            }
            else
            {
                btnAll.CssClass += " period-active";
            }
        }


        protected void btnAll_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "All";

            gvTimesheets.PageIndex = 0;

            BindData();
        }


        protected void btnWeekly_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "Weekly";

            gvTimesheets.PageIndex = 0;

            BindData();
        }


        protected void btnMonthly_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "Monthly";

            gvTimesheets.PageIndex = 0;

            BindData();
        }


        // Add new timesheet

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblAddError.Visible = false;

            try
            {
                int projectId =
                    ModuleTools.RequiredId(ddlAddProject);

                DateTime? workDate =
                    ModuleTools.DateValue(txtDate);

                int hours;

                if (!workDate.HasValue)
                {
                    throw new Exception(
                        "Please select the work date."
                    );
                }

                if (workDate.Value.Date > DateTime.Today)
                {
                    throw new Exception(
                        "Work date cannot be in the future."
                    );
                }

                if (!int.TryParse(txtHours.Text, out hours)
                    || hours < 1 || hours > 24)
                {
                    throw new Exception(
                        "Please enter whole worked hours between 1 and 24."
                    );
                }

                DataTable result = sr.AddTimesheet(
                    userId,
                    projectId,
                    workDate,
                    hours
                );

                Session["EmployeeTimesheetMessage"] =
                    ModuleTools.Message(result);
            }
            catch (Exception ex)
            {
                lblAddError.Text =
                    Server.HtmlEncode(ex.Message);

                lblAddError.Visible = true;

                OpenAddModal();

                return;
            }

            Response.Redirect("EmployeeTimeSheet.aspx");
        }


        // Reopen modal if validation fails

        private void OpenAddModal()
        {
            ClientScript.RegisterStartupScript(
                GetType(),
                "OpenAddTimesheet",
                "window.addEventListener('load', function() {" +
                "var modal = new bootstrap.Modal(" +
                "document.getElementById('addTimesheetModal'));" +
                "modal.show();" +
                "});",
                true
            );
        }


        // Check whether a timesheet can be submitted

        protected bool CanSubmit(object value)
        {
            string status =
                Convert.ToString(value);

            return status == "Pending"
                || status == "Draft"
                || status == "Rejected";
        }


        // Send selected timesheets for approval

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedIds = "";

                foreach (GridViewRow row in gvTimesheets.Rows)
                {
                    CheckBox chk = row.FindControl(
                        "chkSelect"
                    ) as CheckBox;

                    if (chk != null
                        && chk.Enabled
                        && chk.Checked)
                    {
                        if (selectedIds != "")
                        {
                            selectedIds += ",";
                        }

                        selectedIds += Convert.ToString(
                            gvTimesheets.DataKeys[
                                row.RowIndex
                            ].Value
                        );
                    }
                }

                if (selectedIds == "")
                {
                    ShowError(
                        "Please select at least one eligible timesheet."
                    );

                    return;
                }

                DataTable result = sr.SubmitTimesheets(
                    userId,
                    selectedIds
                );

                ShowMessage(
                    ModuleTools.Message(result)
                );

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }


        // Search

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvTimesheets.PageIndex = 0;

            BindData();
        }


        // Sorting

        protected void ddlSort_Changed(object sender, EventArgs e)
        {
            gvTimesheets.PageIndex = 0;

            BindData();
        }


        // Entries per page

        protected void ddlSizegvTimesheets_Changed(
            object sender, EventArgs e)
        {
            gvTimesheets.PageSize =
                Convert.ToInt32(
                    ddlSizegvTimesheets.SelectedValue
                );

            gvTimesheets.PageIndex = 0;

            BindData();
        }


        // Previous page

        protected void btnPrevious_Click(
            object sender, EventArgs e)
        {
            if (gvTimesheets.PageIndex > 0)
            {
                gvTimesheets.PageIndex--;

                BindData();
            }
        }


        // Next page

        protected void btnNext_Click(
            object sender, EventArgs e)
        {
            if (gvTimesheets.PageIndex <
                gvTimesheets.PageCount - 1)
            {
                gvTimesheets.PageIndex++;

                BindData();
            }
        }


        // Export visible columns

        private DataTable GetExportRecords()
        {
            return GetRecords().DefaultView.ToTable(
                false,
                "EmployeeName",
                "ProjectName",
                "Date",
                "WorkHours",
                "Status"
            );
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            ModuleTools.ExportCsv(
                Response,
                GetExportRecords(),
                "My_Timesheets"
            );
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetExportRecords(),
                "Employee Timesheets"
            );
        }


        // Success message

        private void ShowMessage(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-success d-block";

            lblMessage.Visible = true;
        }


        // Error message

        private void ShowError(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}