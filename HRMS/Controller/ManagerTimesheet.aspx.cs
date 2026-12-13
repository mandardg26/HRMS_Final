using System;
using System.Data;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ManagerTimesheet : Page
    {
        private IHrmsInterface sr = new Service();

        private int userId;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["Manager"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            string email = Convert.ToString(
                Session["Manager"]
            );

            DataTable user = sr.GetUser(
                email,
                "Manager"
            );

            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            userId = Convert.ToInt32(
                user.Rows[0]["UserId"]
            );
        }

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadProjects();

                    BindTimesheets();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void LoadProjects()
        {
            ModuleTools.FillList(
                ddlProject,
                sr.GetProjects(),
                "ProjectId",
                "ProjectName",
                "Projects"
            );
        }

        private DataTable GetRecords()
        {
            return sr.GetTimesheets(
                userId,
                "Manager",
                txtSearch.Text.Trim(),
                ddlStatus.SelectedValue,
                ModuleTools.SelectedId(ddlProject),
                "All"
            );
        }

        private void BindTimesheets()
        {
            DataTable dt = GetRecords();

            gvTimesheets.PageSize = Convert.ToInt32(
                ddlSizegvTimesheets.SelectedValue
            );

            int lastPage = Math.Max(
                0,
                (dt.Rows.Count - 1) /
                gvTimesheets.PageSize
            );

            if (gvTimesheets.PageIndex > lastPage)
            {
                gvTimesheets.PageIndex = lastPage;
            }

            gvTimesheets.DataSource = dt;

            gvTimesheets.DataBind();
        }

        protected void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                gvTimesheets.PageIndex = 0;

                BindTimesheets();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Filter_Changed(
            object sender,
            EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        protected void ddlSizegvTimesheets_Changed(
            object sender,
            EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        protected void Grid_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            try
            {
                gvTimesheets.PageIndex = e.NewPageIndex;

                BindTimesheets();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private string GetSelectedTimesheetIds()
        {
            string[] selectedIds =
                Request.Form.GetValues("selectedTimesheet");

            if (selectedIds == null ||
                selectedIds.Length == 0)
            {
                throw new Exception(
                    "Please select at least one timesheet."
                );
            }

            List<string> ids = new List<string>();

            foreach (string value in selectedIds)
            {
                int id;

                if (int.TryParse(value, out id) && id > 0)
                {
                    if (!ids.Contains(id.ToString()))
                    {
                        ids.Add(id.ToString());
                    }
                }
            }

            if (ids.Count == 0)
            {
                throw new Exception(
                    "No valid timesheet was selected."
                );
            }

            return string.Join(",", ids);
        }

        protected void btnApprove_Click(
            object sender,
            EventArgs e)
        {
            ReviewSelectedTimesheets("Approved");
        }

        protected void btnReject_Click(
            object sender,
            EventArgs e)
        {
            ReviewSelectedTimesheets("Rejected");
        }

        private void ReviewSelectedTimesheets(string status)
        {
            try
            {
                string ids = GetSelectedTimesheetIds();

                DataTable result = sr.ReviewTimesheets(
                    userId,
                    "Manager",
                    ids,
                    status
                );

                string message = ModuleTools.Message(result);

                if (message.StartsWith("0 timesheet"))
                {
                    lblMessage.Text =
                        "No timesheets were updated. Select Pending Approval records.";

                    lblMessage.CssClass =
                        "alert alert-warning d-block";

                    lblMessage.Visible = true;
                }
                else
                {
                    ShowMessage(message);
                }

                BindTimesheets();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected string GetStatusClass(object value)
        {
            string status = Convert.ToString(value);

            if (status == "Approved")
            {
                return "timesheet-status status-approved";
            }

            if (status == "Rejected")
            {
                return "timesheet-status status-rejected";
            }

            return "timesheet-status status-pending";
        }

        protected void btnExport_Click(
            object sender,
            EventArgs e)
        {
            ModuleTools.ExportCsv(
                Response,
                GetRecords(),
                "Manager_Timesheets"
            );
        }

        protected void btnPrint_Click(
            object sender,
            EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetRecords(),
                "Manager Timesheet Report"
            );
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
            lblMessage.Text =
                Server.HtmlEncode(ex.Message);

            lblMessage.CssClass =
                "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}
