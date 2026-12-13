using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Models;
using HRMS.ReportLogic;
using HRMS.Services;

namespace HRMS
{
    public partial class WebForm2 : Page
    {
        private readonly Service se = new Service();

        // Mode sent to sp_HRMS_LeaveRequests to list this employee's own requests.
        // Change it if your procedure expects another word.
        private const string MyLeaveMode = "Employee";
        private const decimal DailyTarget = 9m; // hours

        // Values used by the dashboard markup and charts.
        protected int TodayPct = 0;
        protected string LeaveDonutJson = "[0,0,0]";

        private int userId;
        private Employees emp;
        private string myName = "";
        private readonly List<string> issues = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Usession"] == null ||
                !int.TryParse(Convert.ToString(Session["UserId"]), out userId))
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            emp = se.GetEmployeeById(userId);
            if (emp == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            // Loaded on every request: TodayPct and LeaveDonutJson are plain fields
            // and would be empty again after the Apply Leave postback.
            LoadProfile();
            LoadDashboard();

            if (!IsPostBack)
            {
                Section("Leave types", BindLeaveTypes);
            }

            ShowIssues();
        }

        // ------------------------------------------------------------ profile
        private void LoadProfile()
        {
            myName = ((emp.FirstName ?? "") + " " + (emp.LastName ?? "")).Trim();
            lblName.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(myName) ? "Employee" : myName);
            lblDesignation.Text = Server.HtmlEncode(emp.DesignationName ?? "Not assigned");
            lblDepartment.Text = Server.HtmlEncode(emp.DepartmentName ?? "Not assigned");
            lblPhone.Text = Server.HtmlEncode(emp.PhoneNumber ?? "Not available");
            lblEmail.Text = Server.HtmlEncode(emp.Email ?? Convert.ToString(Session["Usession"]));
            lblManager.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(emp.ReportingManager) ? "Not assigned" : emp.ReportingManager);
            lblJoined.Text = emp.DateOfJoining == DateTime.MinValue ? "Not available" : emp.DateOfJoining.ToString("dd MMM yyyy");

            if (!string.IsNullOrWhiteSpace(emp.ProfilePicture))
                imgProfile.Src = ResolveUrl("~/" + emp.ProfilePicture.Trim().Replace("\\", "/").TrimStart('/'));
            else
                imgProfile.Src = ResolveUrl("~/Controller/assets/img/users/user-01.jpg");

            lblNow.Text = DateTime.Now.ToString("dd MMM yyyy");
            pnlBanner.Visible = false;

            // Birthday greeting for the logged-in employee
            if (emp.DateOfBirth != DateTime.MinValue &&
                emp.DateOfBirth.Month == DateTime.Today.Month && emp.DateOfBirth.Day == DateTime.Today.Day)
            {
                pnlBanner.Visible = true;
                lblBanner.Text = "Happy Birthday, " + Server.HtmlEncode(string.IsNullOrWhiteSpace(myName) ? "" : myName) + "! Have a great day.";
            }
        }

        // ---------------------------------------------------------- dashboard
        private void LoadDashboard()
        {
            List<Employees> team = new List<Employees>();
            Section("Team", delegate { team = LoadTeam(); });
            Section("Team birthdays", delegate { LoadBirthdays(team); });
            Section("Attendance", LoadAttendance);
            Section("Projects and tasks", LoadProjectsAndTasks);
            Section("Performance", LoadPerformance);
            Section("Leave details", LoadLeaves);
        }

        // Reporting manager + colleagues who report to the same manager
        // (same department when no manager is assigned)
        private List<Employees> LoadTeam()
        {
            List<Employees> all = se.ShowEmployees();
            Employees me = all.FirstOrDefault(x => x.UserId == userId);

            string managerName = me != null ? (me.ReportingManagerName ?? "").Trim() : "";
            if (managerName != "")
                lblManager.Text = Server.HtmlEncode(managerName); // ReportingManager on the profile may be an id

            IEnumerable<Employees> pool = all.Where(x => x.UserId != userId &&
                !string.Equals(x.Status, "Inactive", StringComparison.OrdinalIgnoreCase));

            List<Employees> team;
            if (managerName != "")
            {
                team = pool.Where(x =>
                        string.Equals((x.EmployeeName ?? "").Trim(), managerName, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals((x.ReportingManagerName ?? "").Trim(), managerName, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => string.Equals((x.EmployeeName ?? "").Trim(), managerName, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                    .ToList();
            }
            else
            {
                team = pool.Where(x => emp.DepartmentId.HasValue && x.DepartmentId == emp.DepartmentId).ToList();
            }

            team = team.Take(6).ToList();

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

        // Birthdays today among the people shown in "Team". SP_ShowEmploye may not return DateOfBirth,
        // so sp_HRMS_GetEmployees is used when it does.
        private void LoadBirthdays(List<Employees> team)
        {
            DateTime today = DateTime.Today;
            var list = new List<object>();

            Dictionary<int, DateTime> dobs = new Dictionary<int, DateTime>();
            foreach (Employees m in team)
                if (m.DateOfBirth != DateTime.MinValue) dobs[(int)m.UserId] = m.DateOfBirth;

            if (dobs.Count == 0 && team.Count > 0)
            {
                DataTable t = se.GetEmployees();
                string idCol = FirstCol(t, "UserId", "EmployeeId", "Id");
                string dobCol = FirstCol(t, "DateOfBirth", "DOB", "BirthDate", "Birthday");
                if (idCol != null && dobCol != null)
                {
                    foreach (DataRow r in t.Rows)
                    {
                        DateTime? d = AsDate(r[dobCol]);
                        if (d.HasValue) dobs[(int)Num(r, idCol)] = d.Value;
                    }
                }
            }

            foreach (Employees m in team)
            {
                DateTime d;
                if (dobs.TryGetValue((int)m.UserId, out d) && d.Month == today.Month && d.Day == today.Day)
                {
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

        // Columns come from the same procedures the AttendanceEmployee page uses.
        private void LoadAttendance()
        {
            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            // Hours summary (today / week / month / overtime)
            decimal todayH = 0, weekH = 0, monthH = 0, monthOT = 0;
            DataTable summary = se.MyAttendanceSummary(userId);
            if (summary.Rows.Count > 0)
            {
                DataRow s = summary.Rows[0];
                todayH = Dec(s, "TodayHours");
                weekH = Dec(s, "WeekHours");
                monthH = Dec(s, "MonthHours");
                monthOT = Dec(s, "OvertimeHours");
            }

            // Today's punches
            decimal working = 0, production = 0, brk = 0, overtime = 0;
            string punchIn = "--";
            DataTable td = se.TodayAttendance(userId);
            if (td.Rows.Count > 0)
            {
                DataRow r = td.Rows[0];
                DateTime? checkIn = When(r, "CheckIn");
                DateTime? checkOut = When(r, "CheckOut");
                DateTime? lunchIn = When(r, "LunchIn");
                DateTime? lunchOut = When(r, "LunchOut");

                working = Dec(r, "WorkingHours");
                production = Dec(r, "ProductionHours");
                brk = Dec(r, "BreakHours");
                overtime = Dec(r, "OvertimeHours");

                if (checkIn.HasValue)
                    punchIn = checkIn.Value.ToString("hh:mm tt");

                // Still checked in: count the running time, like the Attendance page does.
                if (checkIn.HasValue && !checkOut.HasValue)
                {
                    if (lunchIn.HasValue)
                    {
                        DateTime lunchEnd = lunchOut.HasValue ? lunchOut.Value : now;
                        brk = Math.Max(0, (decimal)(lunchEnd - lunchIn.Value).TotalHours);
                    }
                    decimal elapsed = Math.Max(0, (decimal)(now - checkIn.Value).TotalHours);
                    production = Math.Max(0, elapsed - brk);
                    working = production;
                    todayH = production;
                    overtime = Math.Max(0, (decimal)(now - today.AddHours(18)).TotalHours);
                }
            }

            lblPunchIn.Text = punchIn;
            lblTotalHours.Text = FormatHours(working);
            lblProduction.Text = production.ToString("0.0");
            lblWork.Text = FormatHours(working);
            lblProductive.Text = FormatHours(production);
            lblBreak.Text = FormatHours(brk);
            lblOT.Text = FormatHours(overtime);

            lblToday.Text = todayH.ToString("0.##");
            lblWeek.Text = weekH.ToString("0.##");
            lblMonth.Text = monthH.ToString("0.##");
            lblOvertime.Text = monthOT.ToString("0.##");
            TodayPct = (int)Math.Min(100, Math.Round(todayH / DailyTarget * 100));

            // This month's attendance days: Present (on time / late), Half Day, Absent, On Leave
            int onTime = 0, late = 0, absent = 0, worked = 0;
            DataTable att = se.MyAttendance(userId, monthStart, today, null);
            foreach (DataRow r in att.Rows)
            {
                string status = Str(r, "Status").Trim();
                if (string.Equals(status, "Absent", StringComparison.OrdinalIgnoreCase))
                {
                    absent++;
                }
                else if (string.Equals(status, "Present", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(status, "Half Day", StringComparison.OrdinalIgnoreCase))
                {
                    worked++;
                    if (Dec(r, "Late") > 0) late++; else onTime++;
                }
            }

            lblOnTime.Text = onTime.ToString();
            lblLate.Text = late.ToString();
            lblAbsent.Text = absent.ToString();
            lblAbsent2.Text = absent.ToString();
            lblWorked.Text = worked.ToString();
            LeaveDonutJson = "[" + onTime + "," + late + "," + absent + "]"; // chart order: On time, Late, Absent
        }

        // Projects I belong to (or manage) + the tasks inside them
        private void LoadProjectsAndTasks()
        {
            ProjectService ps = new ProjectService();
            int totalRecords;
            List<Project> all = ps.GetAllProjects("", "", "Active", "EndDate", "ASC", 1, 1000, out totalRecords);
            Dictionary<int, List<ProjectMember>> members = ps.GetAllProjectMembersGrouped();

            List<Project> mine = all.Where(p =>
                (members.ContainsKey(p.ProjectId) && members[p.ProjectId].Any(m => IntProp(m, "UserId", "EmployeeId", "MemberId") == userId)) ||
                string.Equals((p.ManagerName ?? "").Trim(), myName.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            // Task counts per project name, and the open tasks of my projects
            var tasks = new List<KeyValuePair<string, string[]>>(); // projectName -> [name, due, status]
            IReportInterface svc = new ReportService();
            try
            {
                foreach (var t in svc.GetTaskList("", ""))
                    tasks.Add(new KeyValuePair<string, string[]>(
                        Convert.ToString(t.ProjectName) ?? "",
                        new[] { Convert.ToString(t.TaskName), Convert.ToString((object)t.DueDate), Convert.ToString(t.Status) }));
            }
            finally
            {
                svc.CloseConnection();
            }

            Func<string, string, bool> same = delegate (string a, string b)
            {
                return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
            };

            // Projects card
            var projectRows = mine.Take(4).Select(p =>
            {
                var pt = tasks.Where(t => same(t.Key, p.ProjectName)).ToList();
                int total = pt.Count;
                int done = pt.Count(t => same(t.Value[2], "Completed"));
                return new
                {
                    ProjectName = Server.HtmlEncode(p.ProjectName ?? ""),
                    Leader = Server.HtmlEncode(p.ManagerName ?? ""),
                    Deadline = p.EndDate.HasValue ? p.EndDate.Value.ToString("dd MMM yyyy") : "-",
                    CompletedTasks = done,
                    TotalTasks = total,
                    Percent = total > 0 ? done * 100 / total : 0
                };
            }).ToList();

            rptMyProjects.DataSource = projectRows;
            rptMyProjects.DataBind();
            lblNoProjects.Visible = projectRows.Count == 0;

            // Tasks card: open tasks of my projects, nearest due date first
            HashSet<string> myProjects = new HashSet<string>(mine.Select(p => (p.ProjectName ?? "").Trim().ToLowerInvariant()));
            var taskRows = tasks
                .Where(t => myProjects.Contains((t.Key ?? "").Trim().ToLowerInvariant()) && !same(t.Value[2], "Completed"))
                .Select(t =>
                {
                    DateTime due;
                    bool hasDue = DateTime.TryParse(t.Value[1], out due);
                    return new { Row = t, Due = hasDue ? due : DateTime.MaxValue, HasDue = hasDue };
                })
                .OrderBy(x => x.Due)
                .Take(5)
                .Select(x => new
                {
                    Title = Server.HtmlEncode(x.Row.Value[0] ?? ""),
                    Deadline = x.HasDue ? x.Due.ToString("dd MMM yyyy") : "-",
                    Status = Server.HtmlEncode(x.Row.Value[2] ?? ""),
                    BadgeClass = TaskBadge(x.Row.Value[2])
                }).ToList();

            rptMyTasks.DataSource = taskRows;
            rptMyTasks.DataBind();
            lblNoTasks.Visible = taskRows.Count == 0;
        }

        private void LoadPerformance()
        {
            Employees mine = se.GetEmployeeProjectStats().FirstOrDefault(x => x.UserId == userId);
            lblPerformance.Text = mine != null ? mine.Productivity.ToString() : "0";
        }

        // Leave balance + my pending requests
        private void LoadLeaves()
        {
            DataTable b = se.MyLeaveBalances(userId);
            string takenCol = FirstCol(b, "Taken", "Used", "UsedLeaves", "TakenLeaves");
            double total = 0, taken = 0, remaining = 0;

            foreach (DataRow r in b.Rows)
            {
                total += Num(r, "TotalLeaves", "Total", "Allocated", "LeaveCount", "Count", "Days");
                if (takenCol != null) taken += Num(r, takenCol);
                remaining += Num(r, "Balance", "Remaining", "RemainingLeaves");
            }
            if (takenCol == null && total > 0) taken = Math.Max(0, total - remaining);

            lblTotalLeaves.Text = total.ToString("0.##");
            lblTaken.Text = taken.ToString("0.##");

            int pending = 0;
            try
            {
                pending = se.LeaveRequests(userId, MyLeaveMode, null, "Pending", null, null, null).Rows.Count;
            }
            catch (Exception ex)
            {
                issues.Add("My leave requests (" + ex.Message + ")");
            }
            lblRequest.Text = pending.ToString();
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

        // Runs one dashboard section; a failure in one no longer blanks the page.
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

        private static string TaskBadge(string status)
        {
            switch ((status ?? "").Trim().ToLowerInvariant())
            {
                case "completed": return "badge-success";
                case "inprogress": return "badge-warning";
                case "onhold": return "badge-info";
                default: return "badge-danger"; // Pending / anything else
            }
        }

        private static string FormatHours(decimal hours)
        {
            int minutes = Convert.ToInt32(Math.Round(Math.Max(0, hours) * 60));
            return (minutes / 60) + "h:" + (minutes % 60) + "m";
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
            double d;
            return double.TryParse(Convert.ToString(v), NumberStyles.Any, CultureInfo.InvariantCulture, out d) ? d : 0;
        }

        private static decimal Dec(DataRow r, string column)
        {
            return (decimal)Num(r, column);
        }

        private static DateTime? When(DataRow r, string column)
        {
            return AsDate(Val(r, column));
        }

        private static DateTime? AsDate(object v)
        {
            if (v == null || v == DBNull.Value) return null;
            if (v is DateTime) return (DateTime)v;
            DateTime dt;
            return DateTime.TryParse(Convert.ToString(v), out dt) ? dt : (DateTime?)null;
        }

        // Reads an int property by name (ProjectMember's property names are not visible here)
        private static int IntProp(object o, params string[] names)
        {
            if (o == null) return 0;
            foreach (string n in names)
            {
                var p = o.GetType().GetProperty(n);
                if (p == null) continue;
                object v = p.GetValue(o, null);
                if (v != null)
                {
                    try { return Convert.ToInt32(v); } catch { }
                }
            }
            return 0;
        }
    }
}