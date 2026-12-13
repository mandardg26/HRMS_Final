using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminPayslipReport : Page
    {
        private IHrmsInterface sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Admin";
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
            ModuleTools.FillMonths(ddlMonth, true);
            ModuleTools.FillYears(ddlYear, true);
            ModuleTools.FillList(ddlDepartment, sr.GetDepartments(), "DepartmentId", "Name", "All departments");
            ModuleTools.FillList(ddlDesignation, sr.GetDesignations(null), "DesignationId", "Name", "All designations");
        }
        private void BindData()
        {
            ModuleTools.BindGrid(gvPayslips, GetRecords(), ViewState);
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
        protected void ddlDepartment_Changed(object sender, EventArgs e)
        {
            try
            {
                ModuleTools.FillList(ddlDesignation, sr.GetDesignations(ModuleTools.SelectedId(ddlDepartment)), "DesignationId", "Name", "All designations");
                gvPayslips.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvPayslips_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                if (e.CommandName == "ViewRecord")
                    Response.Redirect("AdminPayslipView.aspx?id=" + id);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                gvPayslips.PageIndex = 0;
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
                ddlMonth.SelectedIndex = ddlYear.SelectedIndex = 0;
                txtSearch.Text = "";
                ddlDepartment.SelectedIndex = 0;
                ModuleTools.FillList(ddlDesignation, sr.GetDesignations(null), "DesignationId", "Name", "All designations");
                gvPayslips.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                ModuleTools.ExportCsv(Response, GetRecords(), "Payslip_Report");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView grid = (GridView)sender;
                grid.PageIndex = e.NewPageIndex;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                ModuleTools.SortGrid((GridView)sender, e, ViewState);
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
        private DataTable GetRecords()
        {
            return sr.PayslipList(null, ModuleTools.SelectedId(ddlMonth), ModuleTools.SelectedId(ddlYear), ModuleTools.SelectedId(ddlDepartment), ModuleTools.SelectedId(ddlDesignation), txtSearch.Text.Trim());
        }


        protected void ddlSizegvPayslips_Changed(object sender, EventArgs e)
        {
            try
            {
                gvPayslips.PageSize = Convert.ToInt32(ddlSizegvPayslips.SelectedValue);
                gvPayslips.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                ModuleTools.PrintTable(Response, GetRecords(), "Payslip Report");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
