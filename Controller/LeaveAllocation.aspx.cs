using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class LeaveAllocation : Page
    {
        private IHrmsInterface sr;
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

            sr = new Service();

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
                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private DataTable GetRecords()
        {
            DataTable dt = sr.DepartmentLeaves(null, userId, "");

            string search = txtSearch.Text.Trim().ToLower();

            if (search == "")
            {
                return dt;
            }

            DataTable result = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                string department = Convert.ToString(
                    row["DepartmentName"]).ToLower();

                string leaveType = Convert.ToString(
                    row["LeaveType"]).ToLower();

                string count = Convert.ToString(
                    row["LeavesCount"]);

                string status = Convert.ToString(
                    row["Status"]).ToLower();

                if (department.Contains(search) ||
                    leaveType.Contains(search) ||
                    count.Contains(search) ||
                    status.Contains(search))
                {
                    result.ImportRow(row);
                }
            }

            return result;
        }

        private void BindData()
        {
            DataTable dt = GetRecords();

            ModuleTools.BindGrid(gvLeaves, dt, ViewState);

            int total = dt.Rows.Count;

            int start = 0;
            int end = 0;

            if (total > 0)
            {
                start = (gvLeaves.PageIndex * gvLeaves.PageSize) + 1;

                end = Math.Min(
                    start + gvLeaves.PageSize - 1, total);
            }

            lblEntries.Text = "Showing " + start +
                " to " + end +
                " of " + total + " entries";

            lblPage.Text = (gvLeaves.PageIndex + 1).ToString();

            btnPrevious.Enabled = gvLeaves.PageIndex > 0;

            btnNext.Enabled =
                gvLeaves.PageIndex < gvLeaves.PageCount - 1;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                gvLeaves.PageIndex = 0;

                lblMessage.Visible = false;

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
                txtSearch.Text = "";

                gvLeaves.PageIndex = 0;

                lblMessage.Visible = false;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void ddlSizegvLeaves_Changed(
            object sender, EventArgs e)
        {
            try
            {
                gvLeaves.PageSize =
                    Convert.ToInt32(ddlSizegvLeaves.SelectedValue);

                gvLeaves.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvLeaves.PageIndex > 0)
                {
                    gvLeaves.PageIndex--;

                    BindData();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvLeaves.PageIndex < gvLeaves.PageCount - 1)
                {
                    gvLeaves.PageIndex++;

                    BindData();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_Sorting(
            object sender, GridViewSortEventArgs e)
        {
            try
            {
                ModuleTools.SortGrid(gvLeaves, e, ViewState);

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvLeaves_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName != "EditRecord" &&
                    e.CommandName != "DeleteRecord")
                {
                    return;
                }

                int id = Convert.ToInt32(e.CommandArgument);

                lblMessage.Visible = false;

                if (e.CommandName == "EditRecord")
                {
                    DataTable dt = sr.DepartmentLeaves(
                        null, userId, "");

                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToInt32(
                            row["DepartmentLeavesId"]) == id)
                        {
                            hfId.Value = id.ToString();

                            txtCount.Text =
                                Convert.ToString(row["LeavesCount"]);

                            ModuleTools.SelectValue(
                                ddlStatus, row["Status"]);

                            pnlEdit.Visible = true;

                            return;
                        }
                    }

                    ShowError(new Exception(
                        "Leave allocation not found."));
                }

                else if (e.CommandName == "DeleteRecord")
                {
                    DataTable result =
                        sr.DeleteDepartmentLeave(id, userId);

                    pnlEdit.Visible = false;

                    hfId.Value = "";

                    BindData();

                    ShowMessage(ModuleTools.Message(result));
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(hfId.Value);

                int count = ModuleTools.WholeNumber(txtCount);

                if (count < 0)
                {
                    throw new Exception(
                        "Leave count cannot be negative.");
                }

                string status = ddlStatus.SelectedValue;

                DataTable result = sr.UpdateDepartmentLeave(
                    id, userId, count, status);

                pnlEdit.Visible = false;

                hfId.Value = "";

                BindData();

                ShowMessage(ModuleTools.Message(result));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlEdit.Visible = false;

            hfId.Value = "";

            lblMessage.Visible = false;
        }

        private DataTable GetExportRecords()
        {
            DataTable dt = GetRecords();

            string sort = Convert.ToString(
                ViewState["gvLeavesSort"]);

            if (sort != "")
            {
                dt.DefaultView.Sort = sort;
            }

            DataTable result = dt.DefaultView.ToTable(
                false,
                "DepartmentName",
                "LeaveType",
                "LeavesCount",
                "Status");

            result.Columns["DepartmentName"].ColumnName =
                "Department Name";

            result.Columns["LeaveType"].ColumnName =
                "Leave Type";

            result.Columns["LeavesCount"].ColumnName =
                "No. of Leaves";

            return result;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            ModuleTools.ExportCsv(
                Response,
                GetExportRecords(),
                "Department_Leave_Details");
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetExportRecords(),
                "Department Leave Details");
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
