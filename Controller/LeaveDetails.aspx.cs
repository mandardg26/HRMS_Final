using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class LeaveDetails : Page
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

            string email = Convert.ToString(Session["Usession"]);

            DataTable user = sr.GetUser(email, "Employee");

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
                BindData();
            }
        }

        private DataTable GetRecords()
        {
            return sr.DepartmentLeaves(
                null,
                userId,
                txtSearch.Text.Trim()
            );
        }

        private void BindData()
        {
            try
            {
                DataTable dt = GetRecords();

                ModuleTools.BindGrid(gvLeaves, dt, ViewState);

                int totalRecords = dt.Rows.Count;

                int firstRecord = 0;
                int lastRecord = 0;

                if (totalRecords > 0)
                {
                    firstRecord =
                        (gvLeaves.PageIndex * gvLeaves.PageSize) + 1;

                    lastRecord = Math.Min(
                        firstRecord + gvLeaves.PageSize - 1,
                        totalRecords
                    );
                }

                lblEntries.Text =
                    "Showing " + firstRecord +
                    " to " + lastRecord +
                    " of " + totalRecords +
                    " entries";

                lblCurrentPage.Text =
                    (gvLeaves.PageIndex + 1).ToString();

                btnPrevious.Enabled =
                    gvLeaves.PageIndex > 0;

                btnNext.Enabled =
                    gvLeaves.PageIndex < gvLeaves.PageCount - 1;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvLeaves.PageIndex = 0;

            BindData();
        }

        protected void ddlSizegvLeaves_Changed(
            object sender, EventArgs e)
        {
            gvLeaves.PageSize =
                Convert.ToInt32(ddlSizegvLeaves.SelectedValue);

            gvLeaves.PageIndex = 0;

            BindData();
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            if (gvLeaves.PageIndex > 0)
            {
                gvLeaves.PageIndex--;

                BindData();
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (gvLeaves.PageIndex < gvLeaves.PageCount - 1)
            {
                gvLeaves.PageIndex++;

                BindData();
            }
        }

        protected void Grid_Sorting(
            object sender, GridViewSortEventArgs e)
        {
            ModuleTools.SortGrid(gvLeaves, e, ViewState);

            BindData();
        }

        private DataTable GetExportRecords()
        {
            DataTable dt = GetRecords();

            return dt.DefaultView.ToTable(
                false,
                "DepartmentName",
                "LeaveType",
                "LeavesCount",
                "Status"
            );
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            ModuleTools.ExportCsv(
                Response,
                GetExportRecords(),
                "Department_Leave_Details"
            );
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetExportRecords(),
                "Department Leave Details"
            );
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}