using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

namespace HRMS.Controller
{
    public partial class AttendanceEmployee : Page
    {
        IHrmsInterface sr;

        int userId;

        string employeeName;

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

            employeeName =
                Convert.ToString(user.Rows[0]["EmployeeName"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDashboard();

                if (!IsPostBack)
                {
                    BindAttendance();

                    if (Session["AttendanceMessage"] != null)
                    {
                        ShowMessage(
                            Convert.ToString(
                                Session["AttendanceMessage"]
                            )
                        );

                        Session.Remove("AttendanceMessage");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }


        // Load employee information and attendance summary

        private void LoadDashboard()
        {
            DateTime now = DateTime.Now;

            string greeting;

            if (now.Hour < 12)
            {
                greeting = "Good Morning";
            }
            else if (now.Hour < 17)
            {
                greeting = "Good Afternoon";
            }
            else
            {
                greeting = "Good Evening";
            }

            lblEmployee.Text =
                Server.HtmlEncode(greeting + ", " + employeeName);

            lblDate.Text =
                now.ToString("hh:mm tt, dd MMM yyyy");

            DataTable today = sr.TodayAttendance(userId);

            DataTable summary = sr.MyAttendanceSummary(userId);

            decimal todayHours = 0;
            decimal weekHours = 0;
            decimal monthHours = 0;
            decimal monthlyOvertime = 0;

            if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];

                todayHours = NumberValue(row["TodayHours"]);

                weekHours = NumberValue(row["WeekHours"]);

                monthHours = NumberValue(row["MonthHours"]);

                monthlyOvertime = NumberValue(row["OvertimeHours"]);
            }

            decimal workingHours = 0;
            decimal productionHours = 0;
            decimal breakHours = 0;
            decimal overtimeHours = 0;

            btnPunch.Text = "Check-In";

            btnPunch.Enabled = true;

            lblPunchStatus.Text = "Punch In at Not Checked In";

            lblReportDate.Text =
                now.ToString("dd MMM yyyy");

            lblReportStatus.Text = "Not Checked In";

            lblIn.Text = "-";
            lblOut.Text = "-";
            lblLunchIn.Text = "-";
            lblLunchOut.Text = "-";
            lblLate.Text = "0 min";

            litTimeline.Text = "";

            if (today.Rows.Count > 0)
            {
                DataRow row = today.Rows[0];

                DateTime? checkIn = DateValue(row["CheckIn"]);

                DateTime? checkOut = DateValue(row["CheckOut"]);

                DateTime? lunchIn = DateValue(row["LunchIn"]);

                DateTime? lunchOut = DateValue(row["LunchOut"]);

                workingHours = NumberValue(row["WorkingHours"]);

                productionHours =
                    NumberValue(row["ProductionHours"]);

                breakHours = NumberValue(row["BreakHours"]);

                overtimeHours =
                    NumberValue(row["OvertimeHours"]);

                lblIn.Text = TimeText(checkIn);

                lblOut.Text = TimeText(checkOut);

                lblLunchIn.Text = TimeText(lunchIn);

                lblLunchOut.Text = TimeText(lunchOut);

                lblLate.Text =
                    NumberText(row["Late"], "0") + " min";

                lblReportStatus.Text =
                    Server.HtmlEncode(
                        Convert.ToString(row["Status"])
                    );

                // Calculate elapsed hours while the employee
                // is still checked in.

                if (checkIn.HasValue && !checkOut.HasValue)
                {
                    DateTime end = now;

                    if (lunchIn.HasValue)
                    {
                        DateTime lunchEnd =
                            lunchOut.HasValue
                            ? lunchOut.Value
                            : now;

                        breakHours = Math.Max(
                            0,
                            (decimal)(lunchEnd - lunchIn.Value)
                            .TotalHours
                        );
                    }

                    decimal elapsedHours = Math.Max(
                        0,
                        (decimal)(end - checkIn.Value).TotalHours
                    );

                    productionHours = Math.Max(
                        0,
                        elapsedHours - breakHours
                    );

                    workingHours = productionHours;

                    // Include today's ongoing hours in the totals.

                    decimal savedHours =
                        NumberValue(row["WorkingHours"]);

                    weekHours = Math.Max(
                        0,
                        weekHours - savedHours + workingHours
                    );

                    monthHours = Math.Max(
                        0,
                        monthHours - savedHours + workingHours
                    );

                    todayHours = productionHours;

                    decimal savedOvertime =
                        NumberValue(row["OvertimeHours"]);

                    overtimeHours = Math.Max(
                        0,
                        (decimal)(now - now.Date.AddHours(18))
                        .TotalHours
                    );

                    monthlyOvertime = Math.Max(
                        0,
                        monthlyOvertime - savedOvertime + overtimeHours
                    );
                }

                if (checkOut.HasValue)
                {
                    btnPunch.Text = "Attendance Marked";

                    btnPunch.Enabled = false;

                    lblPunchStatus.Text =
                        "Punch In at " + TimeText(checkIn);
                }
                else if (checkIn.HasValue)
                {
                    lblPunchStatus.Text =
                        "Punch In at " + TimeText(checkIn);

                    if (!lunchIn.HasValue)
                    {
                        btnPunch.Text = "Lunch-In";
                    }
                    else if (!lunchOut.HasValue)
                    {
                        btnPunch.Text = "Lunch-Out";
                    }
                    else
                    {
                        btnPunch.Text = "Check-Out";
                    }
                }

                if (checkIn.HasValue)
                {
                    DrawTimeline(
                        checkIn.Value,
                        lunchIn,
                        lunchOut,
                        checkOut.HasValue ? checkOut.Value : now
                    );
                }
            }

            // Check-in closes after 6 PM, according to
            // the existing stored procedure.

            if (btnPunch.Text == "Check-In" && now.Hour >= 18)
            {
                btnPunch.Enabled = false;

                btnPunch.Text = "Check-In Closed";
            }

            lblToday.Text = todayHours.ToString("0.##");

            lblWeek.Text = weekHours.ToString("0.##");

            lblMonth.Text = monthHours.ToString("0.##");

            lblOver.Text = monthlyOvertime.ToString("0.##");

            lblWork.Text = FormatHours(workingHours);

            lblProduction.Text = FormatHours(productionHours);

            lblBreak.Text = FormatHours(breakHours);

            lblTodayOvertime.Text = FormatHours(overtimeHours);

            lblPunchProduction.Text =
                FormatHours(productionHours);

            // Fill attendance report modal.

            lblReportWork.Text = lblWork.Text;

            lblReportProduction.Text = lblProduction.Text;

            lblReportBreak.Text = lblBreak.Text;

            lblReportOvertime.Text = lblTodayOvertime.Text;

            litReportTimeline.Text = litTimeline.Text;
        }


        // Check-In / Lunch-In / Lunch-Out / Check-Out

        protected void btnPunch_Click(object sender, EventArgs e)
        {
            if (!btnPunch.Enabled)
            {
                return;
            }

            try
            {
                DataTable result = sr.PunchAttendance(userId);

                Session["AttendanceMessage"] =
                    ModuleTools.Message(result);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return;
            }

            // Redirect prevents repeating the punch
            // when the employee refreshes the browser.

            Response.Redirect("AttendanceEmployee.aspx");
        }


        // Get employee attendance records

        private DataTable GetRecords()
        {
            ModuleTools.CheckDateRange(txtStart, txtEnd);

            DataTable dt = sr.MyAttendance(
                userId,
                ModuleTools.DateValue(txtStart),
                ModuleTools.DateValue(txtEnd),
                ddlStatus.SelectedValue
            );

            string search = txtSearch.Text.Trim();

            if (search != "")
            {
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow row = dt.Rows[i];

                    string text =
                        Convert.ToDateTime(row["Date"])
                            .ToString("yyyy/MM/dd") + " " +

                        TimeText(DateValue(row["CheckIn"])) + " " +

                        Convert.ToString(row["Status"]) + " " +

                        TimeText(DateValue(row["CheckOut"])) + " " +

                        NumberText(row["BreakHours"], "0.00") + " " +

                        Convert.ToString(row["Late"]) + " " +

                        NumberText(row["OvertimeHours"], "0.00") + " " +

                        NumberText(row["ProductionHours"], "0.00");

                    if (text.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) < 0)
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }
            }

            if (ddlSort.SelectedValue == "asc")
            {
                dt.DefaultView.Sort =
                    "Date ASC, AttendanceId ASC";
            }
            else
            {
                dt.DefaultView.Sort =
                    "Date DESC, AttendanceId DESC";
            }

            return dt.DefaultView.ToTable();
        }


        // Bind attendance table and pagination

        private void BindAttendance()
        {
            try
            {
                DataTable dt = GetRecords();

                ModuleTools.BindGrid(
                    gvAttendance,
                    dt,
                    ViewState
                );

                int total = dt.Rows.Count;

                int firstRecord = 0;

                int lastRecord = 0;

                if (total > 0)
                {
                    firstRecord =
                        (gvAttendance.PageIndex *
                         gvAttendance.PageSize) + 1;

                    lastRecord = Math.Min(
                        firstRecord +
                        gvAttendance.PageSize - 1,
                        total
                    );
                }

                lblEntries.Text =
                    "Showing " + firstRecord +
                    " to " + lastRecord +
                    " of " + total +
                    " entries";

                lblCurrentPage.Text =
                    (gvAttendance.PageIndex + 1).ToString();

                btnPrevious.Enabled =
                    gvAttendance.PageIndex > 0;

                btnNext.Enabled =
                    gvAttendance.PageIndex <
                    gvAttendance.PageCount - 1;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }


        // Search and filters

        protected void Filter_Changed(object sender, EventArgs e)
        {
            gvAttendance.PageIndex = 0;

            BindAttendance();
        }

        protected void ddlSort_Changed(object sender, EventArgs e)
        {
            if (ddlSort.SelectedValue == "lastMonth")
            {
                DateTime firstDayThisMonth =
                    new DateTime(
                        DateTime.Today.Year,
                        DateTime.Today.Month,
                        1
                    );

                txtStart.Text =
                    firstDayThisMonth.AddMonths(-1)
                    .ToString("yyyy-MM-dd");

                txtEnd.Text =
                    firstDayThisMonth.AddDays(-1)
                    .ToString("yyyy-MM-dd");
            }
            else if (ddlSort.SelectedValue == "last7Days")
            {
                txtStart.Text =
                    DateTime.Today.AddDays(-6)
                    .ToString("yyyy-MM-dd");

                txtEnd.Text =
                    DateTime.Today.ToString("yyyy-MM-dd");
            }

            gvAttendance.PageIndex = 0;

            BindAttendance();
        }


        // Pagination

        protected void ddlSizegvAttendance_Changed(
            object sender, EventArgs e)
        {
            gvAttendance.PageSize =
                Convert.ToInt32(
                    ddlSizegvAttendance.SelectedValue
                );

            gvAttendance.PageIndex = 0;

            BindAttendance();
        }

        protected void btnPrevious_Click(
            object sender, EventArgs e)
        {
            if (gvAttendance.PageIndex > 0)
            {
                gvAttendance.PageIndex--;

                BindAttendance();
            }
        }

        protected void btnNext_Click(
            object sender, EventArgs e)
        {
            if (gvAttendance.PageIndex <
                gvAttendance.PageCount - 1)
            {
                gvAttendance.PageIndex++;

                BindAttendance();
            }
        }


        // Export Attendance

        private DataTable GetExportRecords()
        {
            return GetRecords().DefaultView.ToTable(
                false,
                "Date",
                "CheckIn",
                "Status",
                "CheckOut",
                "BreakHours",
                "Late",
                "OvertimeHours",
                "ProductionHours"
            );
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            ModuleTools.ExportCsv(
                Response,
                GetExportRecords(),
                "My_Attendance"
            );
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ModuleTools.PrintTable(
                Response,
                GetExportRecords(),
                "Employee Attendance Report"
            );
        }


        // Convert database values safely

        private decimal NumberValue(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToDecimal(value);
        }

        protected string NumberText(
            object value, string format)
        {
            return NumberValue(value).ToString(format);
        }

        private DateTime? DateValue(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return null;
            }

            return Convert.ToDateTime(value);
        }

        private string TimeText(DateTime? date)
        {
            if (!date.HasValue)
            {
                return "-";
            }

            return date.Value.ToString("hh:mm tt");
        }

        private string FormatHours(decimal hours)
        {
            int totalMinutes = Convert.ToInt32(
                Math.Round(Math.Max(0, hours) * 60)
            );

            int h = totalMinutes / 60;

            int m = totalMinutes % 60;

            return h + "h:" + m + "m";
        }

        protected string ProductionClass(object value)
        {
            if (NumberValue(value) < 4)
            {
                return "badge bg-danger";
            }

            return "badge bg-success";
        }


        // Draw the timeline using actual attendance times

        private void DrawTimeline(
            DateTime checkIn,
            DateTime? lunchIn,
            DateTime? lunchOut,
            DateTime end)
        {
            StringBuilder timeline = new StringBuilder();

            if (lunchIn.HasValue)
            {
                AddWorkSegment(
                    timeline,
                    checkIn,
                    lunchIn.Value
                );

                DateTime lunchEnd =
                    lunchOut.HasValue
                    ? lunchOut.Value
                    : end;

                AddSegment(
                    timeline,
                    lunchIn.Value,
                    lunchEnd,
                    "shift-break"
                );

                if (lunchOut.HasValue)
                {
                    AddWorkSegment(
                        timeline,
                        lunchOut.Value,
                        end
                    );
                }
            }
            else
            {
                AddWorkSegment(
                    timeline,
                    checkIn,
                    end
                );
            }

            litTimeline.Text = timeline.ToString();
        }

        private void AddWorkSegment(
            StringBuilder timeline,
            DateTime start,
            DateTime end)
        {
            DateTime overtimeStart =
                DateTime.Today.AddHours(18);

            if (end <= overtimeStart)
            {
                AddSegment(
                    timeline,
                    start,
                    end,
                    "shift-work"
                );
            }
            else if (start >= overtimeStart)
            {
                AddSegment(
                    timeline,
                    start,
                    end,
                    "shift-overtime"
                );
            }
            else
            {
                AddSegment(
                    timeline,
                    start,
                    overtimeStart,
                    "shift-work"
                );

                AddSegment(
                    timeline,
                    overtimeStart,
                    end,
                    "shift-overtime"
                );
            }
        }

        private void AddSegment(
            StringBuilder timeline,
            DateTime start,
            DateTime end,
            string cssClass)
        {
            DateTime day = DateTime.Today;

            if (start < day)
            {
                start = day;
            }

            if (end > day.AddDays(1))
            {
                end = day.AddDays(1);
            }

            if (end <= start)
            {
                return;
            }

            double left =
                (start - day).TotalMinutes / 1440 * 100;

            double width =
                (end - start).TotalMinutes / 1440 * 100;

            timeline.Append(
                "<span class='shift-segment " +
                cssClass +
                "' style='left:" +
                left.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture
                ) +
                "%;width:" +
                width.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture
                ) +
                "%;'></span>"
            );
        }


        // Display messages

        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-success d-block";

            lblMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}