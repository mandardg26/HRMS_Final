using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminTransactionHistory : Page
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
                    ShowError(ex.Message);
                }
            }
        }

        private void Initialize()
        {
            ModuleTools.FillMonths(ddlMonth, true);

            ddlMonth.Items[0].Text = "Select Month";

            ModuleTools.FillYears(ddlYear, true);

            ddlYear.Items[0].Text = "Select Year";

            ModuleTools.FillList(
                ddlDepartment,
                sr.GetDepartments(),
                "DepartmentId",
                "Name",
                "Select Department"
            );

            BindDesignations();
        }

        private void BindDesignations()
        {
            ModuleTools.FillList(
                ddlDesignation,
                sr.GetDesignations(
                    ModuleTools.SelectedId(ddlDepartment)
                ),
                "DesignationId",
                "Name",
                "Select Designation"
            );
        }

        private DataTable GetRecords()
        {
            return sr.PayslipList(
                null,
                ModuleTools.SelectedId(ddlMonth),
                ModuleTools.SelectedId(ddlYear),
                ModuleTools.SelectedId(ddlDepartment),
                ModuleTools.SelectedId(ddlDesignation),
                txtSearch.Text.Trim()
            );
        }

        private void BindData()
        {
            DataTable dt = GetRecords();

            ModuleTools.BindGrid(
                gvPayslips,
                dt,
                ViewState
            );

            int totalRecords = dt.Rows.Count;

            int firstRecord = 0;

            int lastRecord = 0;

            if (totalRecords > 0)
            {
                firstRecord =
                    gvPayslips.PageIndex *
                    gvPayslips.PageSize + 1;

                lastRecord = Math.Min(
                    firstRecord + gvPayslips.PageSize - 1,
                    totalRecords
                );
            }

            lblEntries.Text =
                "Showing " + firstRecord +
                " to " + lastRecord +
                " of " + totalRecords + " entries";

            lblPageNumber.Text =
                (gvPayslips.PageIndex + 1).ToString();

            btnPrevious.Enabled =
                gvPayslips.PageIndex > 0;

            btnNext.Enabled =
                gvPayslips.PageIndex < gvPayslips.PageCount - 1;
        }

        protected void btnSearch_Click(
            object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                gvPayslips.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        protected void ddlDepartment_Changed(
            object sender, EventArgs e)
        {
            try
            {
                BindDesignations();

                gvPayslips.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnReset_Click(
            object sender, EventArgs e)
        {
            try
            {
                ddlMonth.SelectedIndex = 0;

                ddlYear.SelectedIndex = 0;

                ddlDepartment.SelectedIndex = 0;

                txtSearch.Text = "";

                BindDesignations();

                ViewState["gvPayslipsSort"] = null;

                gvPayslips.PageIndex = 0;

                lblMessage.Visible = false;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void ddlSizegvPayslips_Changed(
            object sender, EventArgs e)
        {
            try
            {
                gvPayslips.PageSize = Convert.ToInt32(
                    ddlSizegvPayslips.SelectedValue
                );

                gvPayslips.PageIndex = 0;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnPrevious_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (gvPayslips.PageIndex > 0)
                {
                    gvPayslips.PageIndex--;
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnNext_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (gvPayslips.PageIndex <
                    gvPayslips.PageCount - 1)
                {
                    gvPayslips.PageIndex++;
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void Grid_Sorting(
            object sender,
            GridViewSortEventArgs e)
        {
            try
            {
                ModuleTools.SortGrid(
                    gvPayslips,
                    e,
                    ViewState
                );

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void gvPayslips_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName != "DeleteRecord")
                {
                    return;
                }

                int payslipId = Convert.ToInt32(
                    e.CommandArgument
                );

                DataTable dt = sr.DeletePayslip(payslipId);

                ShowMessage(ModuleTools.Message(dt));

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private DataTable GetExportRecords()
        {
            DataTable dt = GetRecords();

            return dt.DefaultView.ToTable(
                false,
                "UserId",
                "EmployeeName",
                "Email",
                "PhoneNumber",
                "DepartmentName",
                "DesignationName",
                "GeneratedOn",
                "Month",
                "Year",
                "NetSalary",
                "Status"
            );
        }

        protected void btnExport_Click(
            object sender, EventArgs e)
        {
            try
            {
                ModuleTools.ExportCsv(
                    Response,
                    GetExportRecords(),
                    "Payslip_Transaction_History"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnPrint_Click(
            object sender, EventArgs e)
        {
            try
            {
                ModuleTools.PrintTable(
                    Response,
                    GetExportRecords(),
                    "Payslip Transaction History"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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