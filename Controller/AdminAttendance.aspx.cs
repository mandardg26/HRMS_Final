using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminAttendance : Page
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
            ModuleTools.FillList(ddlDept, sr.GetDepartments(), "DepartmentId", "Name", "All departments");
        }
        private void BindData()
        {
            DataRow data = sr.AttendanceDashboard().Rows[0];
            lblPresent.Text = Convert.ToString(data["PresentDays"]);
            lblLate.Text = Convert.ToString(data["Late"]);
            lblHalf.Text = Convert.ToString(data["HalfDays"]);
            lblAbsent.Text = Convert.ToString(data["AbsentDays"]);
            lblTotal.Text = Convert.ToString(data["TotalRecords"]);
            ModuleTools.BindGrid(gvAttendance, GetRecords(), ViewState);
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
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                gvAttendance.PageIndex = 0;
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
                txtSearch.Text = txtStart.Text = txtEnd.Text = "";
                ddlStatus.SelectedIndex = ddlDept.SelectedIndex = 0;
                gvAttendance.PageIndex = 0;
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
                ModuleTools.ExportCsv(Response, GetRecords(), "Attendance");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                if (e.CommandName == "EditRecord") Response.Redirect("AdminEditAttendance.aspx?id=" + id);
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
            ModuleTools.CheckDateRange(txtStart, txtEnd);
            return sr.AdminAttendance(txtSearch.Text.Trim(), ddlStatus.SelectedValue, ModuleTools.SelectedId(ddlDept), ModuleTools.DateValue(txtStart), ModuleTools.DateValue(txtEnd));
        }


        protected void ddlSizegvAttendance_Changed(object sender, EventArgs e)
        {
            try
            {
                gvAttendance.PageSize = Convert.ToInt32(ddlSizegvAttendance.SelectedValue);
                gvAttendance.PageIndex = 0;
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
                ModuleTools.PrintTable(Response, GetRecords(), "Attendance");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
