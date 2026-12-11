using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ManagerPersonalTimesheet : Page
    {
        private IHrmsInterface sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Manager";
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
            ModuleTools.FillList(ddlProject, sr.GetProjects(), "ProjectId", "ProjectName", "All projects");
            ModuleTools.FillList(ddlAddProject, sr.GetProjects(), "ProjectId", "ProjectName", "Select project");
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
        }
        private void BindData()
        {
            ModuleTools.BindGrid(gvTimesheets, GetRecords(), ViewState);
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
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(ModuleTools.Message(sr.AddTimesheet(userId, ModuleTools.RequiredId(ddlAddProject), ModuleTools.DateValue(txtDate), ModuleTools.WholeNumber(txtHours))));
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(ModuleTools.Message(sr.SubmitTimesheets(userId, ModuleTools.SelectedIds(gvTimesheets))));
                BindData();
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
                gvTimesheets.PageIndex = 0;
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
                ddlStatus.SelectedIndex = ddlProject.SelectedIndex = ddlPeriod.SelectedIndex = 0;
                gvTimesheets.PageIndex = 0;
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
                ModuleTools.ExportCsv(Response, GetRecords(), "Timesheets");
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
            return sr.GetTimesheets(userId, "Mine", txtSearch.Text.Trim(), ddlStatus.SelectedValue, ModuleTools.SelectedId(ddlProject), ddlPeriod.SelectedValue);
        }


        protected void ddlSizegvTimesheets_Changed(object sender, EventArgs e)
        {
            try
            {
                gvTimesheets.PageSize = Convert.ToInt32(ddlSizegvTimesheets.SelectedValue);
                gvTimesheets.PageIndex = 0;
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
                ModuleTools.PrintTable(Response, GetRecords(), "Timesheets");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
