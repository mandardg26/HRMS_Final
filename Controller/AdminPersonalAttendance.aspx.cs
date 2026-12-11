using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminPersonalAttendance : Page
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

        }
        private void BindData()
        {
            lblEmployee.Text = Server.HtmlEncode(employeeName);
            lblDate.Text = DateTime.Now.ToString("hh:mm tt, dd MMM yyyy");
            DataRow summary = sr.MyAttendanceSummary(userId).Rows[0];
            lblToday.Text = Convert.ToString(summary["TodayHours"]) + " h";
            lblWeek.Text = Convert.ToString(summary["WeekHours"]) + " h";
            lblMonth.Text = Convert.ToString(summary["MonthHours"]) + " h";
            lblOver.Text = Convert.ToString(summary["OvertimeHours"]) + " h";
            DataTable today = sr.TodayAttendance(userId);
            btnPunch.Text = "Check In";
            btnPunch.Enabled = true;
            lblPunchStatus.Text = "Not checked in";
            lblIn.Text = lblLunchIn.Text = lblLunchOut.Text = lblOut.Text = "-";
            lblWork.Text = lblBreak.Text = lblProduction.Text = lblLate.Text = "0";
            lblPunchProduction.Text = "0";
            decimal work = 0;
            decimal lunch = 0;
            if (today.Rows.Count > 0)
            {
                DataRow data = today.Rows[0];
                lblIn.Text = ModuleTools.DateText(data["CheckIn"], "hh:mm tt");
                lblLunchIn.Text = ModuleTools.DateText(data["LunchIn"], "hh:mm tt");
                lblLunchOut.Text = ModuleTools.DateText(data["LunchOut"], "hh:mm tt");
                lblOut.Text = ModuleTools.DateText(data["CheckOut"], "hh:mm tt");
                lblWork.Text = Convert.ToString(data["WorkingHours"]);
                lblBreak.Text = Convert.ToString(data["BreakHours"]);
                lblProduction.Text = Convert.ToString(data["ProductionHours"]);
                lblLate.Text = Convert.ToString(data["Late"]);
                work = Convert.ToDecimal(data["ProductionHours"]);
                lunch = Convert.ToDecimal(data["BreakHours"]);
                // While still checked in, display elapsed time rather than a sample number.
                if (data["CheckIn"] != DBNull.Value && data["CheckOut"] == DBNull.Value)
                {
                    DateTime now = DateTime.Now;
                    if (data["LunchIn"] != DBNull.Value)
                    {
                        DateTime end = data["LunchOut"] == DBNull.Value ? now : Convert.ToDateTime(data["LunchOut"]);
                        lunch = Math.Max(0, (decimal)(end - Convert.ToDateTime(data["LunchIn"])).TotalHours);
                    }
                    work = Math.Max(0, (decimal)(now - Convert.ToDateTime(data["CheckIn"])).TotalHours - lunch);
                    lblWork.Text = lblProduction.Text = work.ToString("0.00");
                    lblBreak.Text = lunch.ToString("0.00");
                    lblToday.Text = work.ToString("0.00") + " h";
                }
                if (Convert.ToString(data["Status"]) == "Absent" && DateTime.Now.Hour >= 18)
                {
                    btnPunch.Enabled = false;
                    btnPunch.Text = "Check In Closed";
                    lblPunchStatus.Text = "Absent";
                }
                else if (data["CheckOut"] != DBNull.Value)
                {
                    btnPunch.Text = "Completed";
                    btnPunch.Enabled = false;
                    lblPunchStatus.Text = "Attendance completed";
                }
                else if (data["CheckIn"] != DBNull.Value)
                {
                    lblPunchStatus.Text = "Checked in at " + lblIn.Text;
                    if (data["LunchIn"] == DBNull.Value) btnPunch.Text = "Lunch In";
                    else if (data["LunchOut"] == DBNull.Value) btnPunch.Text = "Lunch Out";
                    else btnPunch.Text = "Check Out";
                }
            }
            lblPunchProduction.Text = work.ToString("0.00");
            decimal total = Math.Max(9, work + lunch);
            barWork.Style["width"] = (100 * work / total).ToString("0.##", CultureInfo.InvariantCulture) + "%";
            barBreak.Style["width"] = (100 * lunch / total).ToString("0.##", CultureInfo.InvariantCulture) + "%";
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
        protected void btnPunch_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(ModuleTools.Message(sr.PunchAttendance(userId)));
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
                txtStart.Text = txtEnd.Text = "";
                ddlStatus.SelectedIndex = 0;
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
                ModuleTools.ExportCsv(Response, GetRecords(), "My_Attendance");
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
            return sr.MyAttendance(userId, ModuleTools.DateValue(txtStart), ModuleTools.DateValue(txtEnd), ddlStatus.SelectedValue);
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
                ModuleTools.PrintTable(Response, GetRecords(), "My Attendance");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
