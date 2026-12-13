using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ManagerLeaveApproval : Page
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

            string email = Convert.ToString(Session["Manager"]);

            DataTable user = sr.GetUser(email, "Manager");

            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadLeaveTypes();

                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void LoadLeaveTypes()
        {
            ModuleTools.FillList(
                ddlType,
                sr.GetLeaveTypes(),
                "LeaveTypeId",
                "LeaveType",
                "All Leave Types"
            );
        }

        private DataTable GetRecords()
        {
            int? leaveTypeId = ModuleTools.SelectedId(ddlType);

            DataTable dt = sr.LeaveRequests(
                userId,
                "Manager",
                leaveTypeId,
                "",
                "",
                null,
                null
            );

            DateTime today = DateTime.Today;

            DateTime? startDate = null;

            DateTime? endDate = null;

            switch (ddlFilter.SelectedValue)
            {
                case "Last7Days":

                    startDate = today.AddDays(-6);
                    endDate = today;

                    break;

                case "LastMonth":

                    DateTime firstDay = new DateTime(
                        today.Year,
                        today.Month,
                        1
                    );

                    startDate = firstDay.AddMonths(-1);

                    endDate = firstDay.AddDays(-1);

                    break;

                case "Today":

                    startDate = today;

                    endDate = today;

                    break;

                case "ThisYear":

                    startDate = new DateTime(today.Year, 1, 1);

                    endDate = new DateTime(today.Year, 12, 31);

                    break;

                case "Yesterday":

                    startDate = today.AddDays(-1);

                    endDate = today.AddDays(-1);

                    break;
            }

            DataTable result = dt.Clone();

            string search = txtSearch.Text.Trim();

            foreach (DataRow row in dt.Rows)
            {
                DateTime leaveDate =
                    Convert.ToDateTime(row["StartDate"]).Date;

                if (startDate.HasValue &&
                    leaveDate < startDate.Value)
                {
                    continue;
                }

                if (endDate.HasValue &&
                    leaveDate > endDate.Value)
                {
                    continue;
                }

                bool found = search == "";

                if (!found)
                {
                    foreach (object value in row.ItemArray)
                    {
                        string text = Convert.ToString(value);

                        if (text.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0)
                        {
                            found = true;

                            break;
                        }
                    }
                }

                if (found)
                {
                    result.ImportRow(row);
                }
            }

            string sort = Convert.ToString(
                ViewState["gvRequestsSort"]
            );

            if (sort == "")
            {
                if (ddlSort.SelectedValue == "ASC")
                {
                    sort = "StartDate ASC, LeaveRequestId ASC";
                }
                else if (ddlSort.SelectedValue == "DESC")
                {
                    sort = "StartDate DESC, LeaveRequestId DESC";
                }
                else
                {
                    sort = "LeaveRequestId DESC";
                }
            }

            result.DefaultView.Sort = sort;

            return result.DefaultView.ToTable();
        }

        private void BindData()
        {
            DataTable dt = GetRecords();

            int total = dt.Rows.Count;

            int pageSize = Convert.ToInt32(
                ddlSizegvRequests.SelectedValue
            );

            gvRequests.PageSize = pageSize;

            int lastPage = Math.Max(
                0,
                (total - 1) / pageSize
            );

            if (gvRequests.PageIndex > lastPage)
            {
                gvRequests.PageIndex = lastPage;
            }

            gvRequests.DataSource = dt;

            gvRequests.DataBind();

            int first = total == 0
                ? 0
                : gvRequests.PageIndex * pageSize + 1;

            int last = Math.Min(
                (gvRequests.PageIndex + 1) * pageSize,
                total
            );

            lblEntries.Text =
                "Showing " + first +
                " to " + last +
                " of " + total + " entries";

            lblPage.Text =
                (gvRequests.PageIndex + 1).ToString();

            btnPrevious.Enabled =
                gvRequests.PageIndex > 0;

            btnNext.Enabled =
                gvRequests.PageIndex < lastPage;
        }

        protected void Filter_Changed(
            object sender,
            EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                gvRequests.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Search_Changed(
            object sender,
            EventArgs e)
        {
            Filter_Changed(sender, e);
        }

        protected void Sort_Changed(
            object sender,
            EventArgs e)
        {
            ViewState["gvRequestsSort"] = null;

            Filter_Changed(sender, e);
        }

        protected void PageSize_Changed(
            object sender,
            EventArgs e)
        {
            Filter_Changed(sender, e);
        }

        protected void Grid_Sorting(
            object sender,
            GridViewSortEventArgs e)
        {
            try
            {
                ModuleTools.SortGrid(
                    gvRequests,
                    e,
                    ViewState
                );

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrevious_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (gvRequests.PageIndex > 0)
                {
                    gvRequests.PageIndex--;
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnNext_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (gvRequests.PageIndex <
                    gvRequests.PageCount - 1)
                {
                    gvRequests.PageIndex++;
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvRequests_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveRecord" &&
                e.CommandName != "RejectRecord")
            {
                return;
            }

            try
            {
                int leaveRequestId =
                    Convert.ToInt32(e.CommandArgument);

                string status;

                if (e.CommandName == "ApproveRecord")
                {
                    status = "Approved";
                }
                else
                {
                    status = "Rejected";
                }

                DataTable result = sr.ReviewLeave(
                    userId,
                    leaveRequestId,
                    status
                );

                ShowMessage(ModuleTools.Message(result));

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
            ModuleTools.ExportCsv(
                Response,
                GetRecords(),
                "Leave_Requests"
            );
        }

        protected void btnPrint_Click(
            object sender,
            EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetRecords(),
                "Leave Requests"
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
