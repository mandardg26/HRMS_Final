using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Models;

namespace HRMS
{
    public partial class WebForm3 : Page
    {
        private readonly Service se = new Service();

        // Mode value passed to sp_HRMS_LeaveRequests to get the requests of the manager's team.
        // Change this if your stored procedure expects a different word (e.g. "Manager").
        private const string TeamLeaveMode = "Team";
        private const double DailyTarget = 9; // hours

        // Used by the markup (attendance ring + leave donut)
        protected int TodayPct = 0;
        protected string LeaveDonutJson = "[0,0,0]";

        private int userId;
        private string myName = "";
        private readonly List<string> issues = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Manager"] == null ||
                !int.TryParse(Convert.ToString(Session["UserId"]), out userId))
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            // Loaded on every request (not only first load) because TodayPct and
            // LeaveDonutJson are plain fields and would be empty after a postback.
            Employees emp = se.GetEmployeeById(userId);
            if (emp == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LoadProfile(emp);
            LoadDashboard();

            if (!IsPostBack)
            {
                Section("Leave types", BindLeaveTypes);
            }

            ShowIssues();
        }

        // ------------------------------------------------------------ profile
        private void LoadProfile(Employees emp)
        {
            myName = ((emp.FirstName ?? "") + " " + (emp.LastName ?? "")).Trim();
            lblName.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(myName) ? "Manager" : myName);
            lblDesignation.Text = Server.HtmlEncode(emp.DesignationName ?? "Not assigned");
            lblDepartment.Text = Server.HtmlEncode(emp.DepartmentName ?? "Not assigned");
            lblPhone.Text = Server.HtmlEncode(emp.PhoneNumber ?? "Not available");
            lblEmail.Text = Server.HtmlEncode(emp.Email ?? Convert.ToString(Session["Manager"]));
            lblManager.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(emp.ReportingManager) ? "Not assigned" : emp.ReportingManager);
            lblJoined.Text = emp.DateOfJoining == DateTime.MinValue ? "Not available" : emp.DateOfJoining.ToString("dd MMM yyyy");

            if (!string.IsNullOrWhiteSpace(emp.ProfilePicture))
                imgProfile.Src = ResolveUrl("~/" + emp.ProfilePicture.Trim().Replace("\\", "/").TrimStart('/'));
            else
                imgProfile.Src = ResolveUrl("~/Controller/assets/img/users/user-01.jpg");
        }

        // ---------------------------------------------------------- dashboard
        private void LoadDashboard()
        {
            lblNow.Text = DateTime.Now.ToString("dd MMM yyyy");
            pnlBanner.Visible = false;

            List<Employees> team = new List<Employees>();
            Section("Team", delegate { team = LoadTeam(); });
            Section("Team birthdays", delegate { LoadBirthdays(team); });
            Section("Projects", LoadProjects);
            Section("Tasks and performance", delegate { LoadTaskStats(team); });
            Section("Attendance", LoadAttendance);
            Section("Leave details", LoadLeaves);
        }

        // Employees whose reporting manager is the logged-in manager
        private List<Employees> LoadTeam()
        {
            List<Employees> all = se.ShowEmployees();
            Employees me = all.FirstOrDefault(x => x.UserId == userId);
            string name = (me != null && !string.IsNullOrWhiteSpace(me.EmployeeName)) ? me.EmployeeName : myName;

            List<Employees> team = all.Where(x =>
                    x.UserId != userId &&
                    !string.Equals(x.Status, "Inactive", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((x.ReportingManagerName ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            rptTeam.DataSource = team.Select(x => new
            {
                ProfilePicture = x.ProfilePicture ?? "",
                Name = Server.HtmlEncode(x.EmployeeName ?? ""),
                Designation = Server.HtmlEncode(x.DesignationName ?? ""),
                Phone = Server.HtmlEncode(x.PhoneNumber ?? ""),
                Email = Server.HtmlEncode(x.Email ?? "")
            }).ToList();
            rptTeam.DataBind();

            return team;
        }

        // Birthdays today among the team. SP_ShowEmploye does not return the date of birth,
        // so it is read from sp_HRMS_GetEmployees when that procedure exposes it.
        private void LoadBirthdays(List<Employees> team)
        {
            var list = new List<object>();
            DataTable t = se.GetEmployees();
            string idCol = FirstCol(t, "UserId", "EmployeeId", "Id");
            string dobCol = FirstCol(t, "DateOfBirth", "DOB", "BirthDate", "Birthday");

            if (idCol != null && dobCol != null)
            {
                HashSet<int> ids = new HashSet<int>(team.Select(x => (int)x.UserId));
                DateTime today = DateTime.Today;

                foreach (DataRow r in t.Rows)
                {
                    DateTime? dob = AsDate(r[dobCol]);
                    int id = (int)Num(r, idCol);
                    if (!dob.HasValue || !ids.Contains(id)) continue;
                    if (dob.Value.Month != today.Month || dob.Value.Day != today.Day) continue;

                    Employees m = team.First(x => (int)x.UserId == id);
                    list.Add(new
                    {
                        ProfilePicture = m.ProfilePicture ?? "",
                        Name = Server.HtmlEncode(m.EmployeeName ?? ""),
                        Designation = Server.HtmlEncode(m.DesignationName ?? "")
                    });
                }
            }

            rptTeamBirthday.DataSource = list;
            rptTeamBirthday.DataBind();
            lblNoBirthday.Visible = list.Count == 0;
        }

        // Projects led by this manager (if the procedure exposes a leader), otherwise all projects
        private void LoadProjects()
        {
            DataTable p = se.GetProjects();
            string leaderCol = FirstCol(p, "Leader", "ProjectLeader", "LeaderName", "ProjectManager");
            string leaderIdCol = FirstCol(p, "LeaderId", "ProjectLeaderId", "ManagerId", "ProjectManagerId");

            IEnumerable<DataRow> rows = p.AsEnumerable();
            if (leaderCol != null || leaderIdCol != null)
            {
                rows = rows.Where(r =>
                    (leaderIdCol != null && (int)Num(r, leaderIdCol) == userId) ||
                    (leaderCol != null && string.Equals(Str(r, leaderCol).Trim(), myName.Trim(), StringComparison.OrdinalIgnoreCase)));
            }

            var list = rows.Take(4).Select(r =>
            {
                int total = (int)Num(r, "TotalTasks", "Tasks");
                int done = (int)Num(r, "CompletedTasks", "DoneTasks");
                int pct = (int)Num(r, "Percent", "Progress");
                if (pct == 0 && total > 0) pct = done * 100 / total;
                DateTime? dl = AsDate(Val(r, "Deadline", "EndDate", "DueDate"));

                return new
                {
                    ProjectName = Server.HtmlEncode(Str(r, "ProjectName", "Name", "Title")),
                    Leader = Server.HtmlEncode(Str(r, "Leader", "ProjectLeader", "LeaderName", "ProjectManager")),
                    Deadline = dl.HasValue ? dl.Value.ToString("dd MMM yyyy") : "",
                    CompletedTasks = done,
                    TotalTasks = total,
                    Percent = Math.Min(100, pct)
                };
            }).ToList();

            rptMyProjects.DataSource = list;
            rptMyProjects.DataBind();
            lblNoProjects.Text = "No projects assigned to you yet";
            lblNoProjects.Visible = list.Count == 0;
        }

        // Team task totals and average team productivity (falls back to the manager's own numbers)
        private void LoadTaskStats(List<Employees> team)
        {
            List<Employees> stats = se.GetEmployeeProjectStats();
            HashSet<int> ids = new HashSet<int>(team.Select(x => (int)x.UserId));
            List<Employees> scope = stats.Where(x => ids.Contains((int)x.UserId)).ToList();
            if (scope.Count == 0)
                scope = stats.Where(x => x.UserId == userId).ToList();

            int total = scope.Sum(x => x.TotalTasks);
            int done = scope.Sum(x => x.DoneTasks);
            int progress = scope.Sum(x => x.ProgressTasks);

            lblPerformance.Text = scope.Count > 0 ? ((int)Math.Round(scope.Average(x => (double)x.Productivity))).ToString() : "0";

            // No per-task list exists in Service yet, so the Tasks card shows the totals instead.
            lblNoTasks.Text = total > 0
                ? done + " of " + total + " team tasks completed, " + progress + " in progress"
                : "No tasks assigned yet";
            lblNoTasks.Visible = true;
            rptMyTasks.DataSource = new List<object>();
            rptMyTasks.DataBind();
        }

        // The manager's own attendance (this month + today)
        private void LoadAttendance()
        {
            DateTime today = DateTime.Today;
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);
            DateTime weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); // Monday

            DataTable att = se.MyAttendance(userId, monthStart, today, null);
            string statusCol = FirstCol(att, "Status", "AttendanceStatus");
            string dateCol = FirstCol(att, "AttendanceDate", "Date", "WorkDate");

            int onTime = 0, late = 0, absent = 0;
            double hToday = 0, hWeek = 0, hMonth = 0, overtime = 0;

            foreach (DataRow r in att.Rows)
            {
                if (statusCol != null)
                {
                    string st = Str(r, statusCol).ToLowerInvariant();
                    if (st.Contains("late")) late++;
                    else if (st.Contains("absent")) absent++;
                    else if (st.Contains("present") || st.Contains("on time") || st.Contains("ontime")) onTime++;
                }

                DateTime? d = dateCol != null ? AsDate(r[dateCol]) : null;
                double h = WorkedHours(r);
                hMonth += h;
                overtime += Math.Max(0, h - DailyTarget);
                if (d.HasValue)
                {
                    if (d.Value.Date >= weekStart) hWeek += h;
                    if (d.Value.Date == today) hToday += h;
                }
            }

            lblOnTime.Text = onTime.ToString();
            lblLate.Text = late.ToString();
            lblAbsent.Text = absent.ToString();
            lblAbsent2.Text = absent.ToString();
            lblWorked.Text = (onTime + late).ToString();
            LeaveDonutJson = "[" + onTime + "," + late + "," + absent + "]";

            lblToday.Text = hToday.ToString("0.0");
            lblWeek.Text = hWeek.ToString("0.0");
            lblMonth.Text = hMonth.ToString("0.0");
            lblOvertime.Text = overtime.ToString("0.0");

            // Today's punches
            double total = 0, brk = 0;
            string punchIn = "--";
            DataTable td = se.TodayAttendance(userId);
            if (td.Rows.Count > 0)
            {
                DataRow r = td.Rows[0];
                DateTime? inT = AsDate(Val(r, "CheckIn", "CheckInTime", "PunchIn", "InTime"));
                DateTime? outT = AsDate(Val(r, "CheckOut", "CheckOutTime", "PunchOut", "OutTime"));
                DateTime? lunchIn = AsDate(Val(r, "LunchIn", "BreakStart"));
                DateTime? lunchOut = AsDate(Val(r, "LunchOut", "BreakEnd"));

                if (inT.HasValue)
                {
                    punchIn = inT.Value.ToString("hh:mm tt");
                    DateTime end = outT ?? DateTime.Now;
                    total = Math.Max(0, (end - inT.Value).TotalHours);
                    if (lunchIn.HasValue && lunchOut.HasValue && lunchOut > lunchIn)
                        brk = (lunchOut.Value - lunchIn.Value).TotalHours;
                }
                else
                {
                    total = WorkedHours(r);
                }
            }
            if (total <= 0) total = hToday;

            double productive = Math.Max(0, total - brk);
            lblPunchIn.Text = punchIn;
            lblTotalHours.Text = total.ToString("0.0");
            lblProduction.Text = productive.ToString("0.0");
            lblWork.Text = total.ToString("0.0");
            lblProductive.Text = productive.ToString("0.0");
            lblBreak.Text = brk.ToString("0.0");
            lblOT.Text = Math.Max(0, total - DailyTarget).ToString("0.0");
            TodayPct = (int)Math.Min(100, Math.Round(total / DailyTarget * 100));
        }

        // The manager's own leave balance + pending requests waiting for this manager
        private void LoadLeaves()
        {
            DataTable b = se.MyLeaveBalances(userId);
            double total = 0, taken = 0, remaining = 0;
            bool hasTaken = false;

            foreach (DataRow r in b.Rows)
            {
                total += Num(r, "TotalLeaves", "Total", "Allocated", "LeaveCount", "Count", "Days");
                if (FirstCol(b, "Taken", "Used", "UsedLeaves", "TakenLeaves") != null)
                {
                    hasTaken = true;
                    taken += Num(r, "Taken", "Used", "UsedLeaves", "TakenLeaves");
                }
                remaining += Num(r, "Balance", "Remaining", "RemainingLeaves");
            }
            if (!hasTaken && total > 0) taken = Math.Max(0, total - remaining);

            lblTotalLeaves.Text = total.ToString("0.##");
            lblTaken.Text = taken.ToString("0.##");

            int pending = 0;
            try
            {
                pending = se.LeaveRequests(userId, TeamLeaveMode, null, "Pending", null, null, null).Rows.Count;
            }
            catch (Exception ex)
            {
                issues.Add("Team leave requests (" + ex.Message + ")");
            }

            lblRequest.Text = pending.ToString();
            if (pending > 0)
            {
                pnlBanner.Visible = true;
                lblBanner.Text = "You have " + pending + " leave request" + (pending == 1 ? "" : "s") + " from your team waiting for approval.";
            }
        }

        // ------------------------------------------------------- apply leave
        private void BindLeaveTypes()
        {
            DataTable t = se.MyLeaveTypes(userId);
            string valueCol = FirstCol(t, "LeaveTypeId", "Id") ?? (t.Columns.Count > 0 ? t.Columns[0].ColumnName : null);
            string textCol = FirstCol(t, "LeaveType", "LeaveTypeName", "Name") ?? (t.Columns.Count > 1 ? t.Columns[1].ColumnName : valueCol);
            if (valueCol == null) return;

            ddlLeaveType.DataSource = t;
            ddlLeaveType.DataValueField = valueCol;
            ddlLeaveType.DataTextField = textCol;
            ddlLeaveType.DataBind();
            ddlLeaveType.Items.Insert(0, new ListItem("-- Select leave type --", ""));
        }

        protected void btnApplyLeave_Click(object sender, EventArgs e)
        {
            int typeId;
            DateTime from, to;

            if (!int.TryParse(ddlLeaveType.SelectedValue, out typeId) ||
                !DateTime.TryParse(txtFrom.Text, out from) ||
                !DateTime.TryParse(txtTo.Text, out to))
            {
                Notify("Please choose a leave type and valid dates.", "warning");
                return;
            }
            if (to < from)
            {
                Notify("The end date cannot be before the start date.", "warning");
                return;
            }

            try
            {
                DataTable result = se.ApplyLeave(userId, typeId, from, to, txtReason.Text.Trim());
                string msg = "Leave request submitted.";
                if (result != null && result.Rows.Count > 0)
                {
                    string col = FirstCol(result, "Message", "Result", "Status");
                    if (col != null && !string.IsNullOrWhiteSpace(Str(result.Rows[0], col)))
                        msg = Str(result.Rows[0], col);
                }
                Notify(Server.HtmlEncode(msg), "success");
                txtReason.Text = "";
                LoadLeaves(); // refresh the numbers
            }
            catch (Exception ex)
            {
                Notify("Could not submit leave: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        // ------------------------------------------------------------ helpers
        private void Notify(string text, string kind)
        {
            lblMessage.Visible = true;
            lblMessage.Text = text;
            lblMessage.CssClass = "alert alert-" + kind + " d-block";
        }

        // Runs one dashboard section; a failure in one section no longer blanks the whole page.
        private void Section(string name, Action work)
        {
            try { work(); }
            catch (Exception ex) { issues.Add(name + " (" + ex.Message + ")"); }
        }

        private void ShowIssues()
        {
            if (issues.Count == 0 || lblMessage.Visible) return;
            Notify("Some sections could not load: " + Server.HtmlEncode(string.Join("; ", issues)), "warning");
        }

        private static string FirstCol(DataTable t, params string[] names)
        {
            if (t == null) return null;
            foreach (string n in names)
                if (t.Columns.Contains(n)) return n;
            return null;
        }

        private static object Val(DataRow r, params string[] names)
        {
            string c = FirstCol(r.Table, names);
            return c == null ? null : r[c];
        }

        private static string Str(DataRow r, params string[] names)
        {
            object v = Val(r, names);
            return v == null || v == DBNull.Value ? "" : Convert.ToString(v);
        }

        private static double Num(DataRow r, params string[] names)
        {
            object v = Val(r, names);
            if (v == null || v == DBNull.Value) return 0;
            if (v is TimeSpan) return ((TimeSpan)v).TotalHours;
            if (v is DateTime) return 0;

            double d;
            if (double.TryParse(Convert.ToString(v), NumberStyles.Any, CultureInfo.InvariantCulture, out d)) return d;
            TimeSpan ts;
            if (TimeSpan.TryParse(Convert.ToString(v), out ts)) return ts.TotalHours;
            return 0;
        }

        private static DateTime? AsDate(object v)
        {
            if (v == null || v == DBNull.Value) return null;
            if (v is DateTime) return (DateTime)v;
            if (v is TimeSpan) return DateTime.Today.Add((TimeSpan)v);

            DateTime dt;
            if (DateTime.TryParse(Convert.ToString(v), out dt)) return dt;
            TimeSpan ts;
            if (TimeSpan.TryParse(Convert.ToString(v), out ts)) return DateTime.Today.Add(ts);
            return null;
        }

        // Hours worked on one attendance row: an hours column if present, else check-out minus check-in
        private static double WorkedHours(DataRow r)
        {
            double h = Num(r, "TotalHours", "WorkHours", "WorkingHours", "Hours");
            if (h > 0) return h;

            DateTime? i = AsDate(Val(r, "CheckIn", "CheckInTime", "PunchIn", "InTime"));
            DateTime? o = AsDate(Val(r, "CheckOut", "CheckOutTime", "PunchOut", "OutTime"));
            if (!i.HasValue || !o.HasValue || o <= i) return 0;

            double worked = (o.Value - i.Value).TotalHours;
            DateTime? li = AsDate(Val(r, "LunchIn", "BreakStart"));
            DateTime? lo = AsDate(Val(r, "LunchOut", "BreakEnd"));
            if (li.HasValue && lo.HasValue && lo > li) worked -= (lo.Value - li.Value).TotalHours;
            return Math.Max(0, worked);
        }
    }
}