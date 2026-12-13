using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using HRMS.Models;

namespace HRMS
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        Service se = new Service();

        // Mode sent to sp_HRMS_LeaveRequests for the admin view of all requests.
        // Change it if your procedure expects a different word (e.g. "Admin").
        private const string AdminLeaveMode = "All";

        protected string DeptLabelsJson = "[]";
        protected string DeptValuesJson = "[]";
        protected string AttendanceJson = "[0,0,0]";   // chart order: Late, Present, Absent
        protected string TaskJson = "[0,0,0,0]";       // chart order: In Progress, On Hold, Completed, Pending

        protected int AdminPct = 0;
        protected int ManagerPct = 0;
        protected int EmployeePct = 0;

        private List<Employees> employees = new List<Employees>();
        private readonly List<string> issues = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            int total = 0;

            // ---- Employee counts, role split, newest employees
            Section("Employees", delegate
            {
                total = se.GetEmployeesCount().TotalEmployees;
                lblTotalEmployees.Text = total.ToString();

                employees = se.ShowEmployees();

                int admins = employees.Count(x => string.Equals(x.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));
                int managers = employees.Count(x => string.Equals(x.RoleName, "Manager", StringComparison.OrdinalIgnoreCase));
                int employeeCount = employees.Count(x => string.Equals(x.RoleName, "Employee", StringComparison.OrdinalIgnoreCase));

                AdminPct = Percent(admins, total);
                ManagerPct = Percent(managers, total);
                EmployeePct = Percent(employeeCount, total);

                lblAdminCount.Text = admins.ToString();
                lblManagerCount.Text = managers.ToString();
                lblEmployeeCount.Text = employeeCount.ToString();
                lblAdminPct.Text = AdminPct + "%";
                lblManagerPct.Text = ManagerPct + "%";
                lblEmployeePct.Text = EmployeePct + "%";

                // "Employees" card: the 6 most recent joiners
                rptEmployees.DataSource = employees
                    .OrderByDescending(x => x.DateOfJoining)
                    .Take(6)
                    .Select(x => new
                    {
                        ProfilePicture = x.ProfilePicture ?? "",
                        Name = Server.HtmlEncode(x.EmployeeName ?? ""),
                        Designation = Server.HtmlEncode(x.DesignationName ?? ""),
                        Department = Server.HtmlEncode(x.DepartmentName ?? "")
                    }).ToList();
                rptEmployees.DataBind();
            });

            // ---- Department chart
            Section("Departments", delegate
            {
                List<Department> departments = se.ShowDepartments();
                JavaScriptSerializer js = new JavaScriptSerializer();
                DeptLabelsJson = js.Serialize(departments.Select(x => x.DName ?? "").ToList());
                DeptValuesJson = js.Serialize(departments.Select(x => x.NoOfEmployee ?? 0).ToList());
                lblDeptNote.Text = total + " employees across " + departments.Count + " departments";
            });

            // ---- Projects widget + projects table
            Section("Projects", LoadProjects);

            // ---- Tasks widget, task chart, top performer
            Section("Tasks", LoadTasks);

            // ---- Attendance widget + chart
            Section("Attendance", LoadAttendance);

            // ---- Birthdays today / tomorrow
            Section("Birthdays", LoadBirthdays);

            // ---- Pending leaves and payslips
            Section("Pending leaves", LoadPendingLeaves);
            Section("Payslips", delegate
            {
                DataTable p = se.PayslipList(null, DateTime.Today.Month, DateTime.Today.Year, null, null, null);
                lblPayslips.Text = p.Rows.Count.ToString();
            });

            ShowIssues();
        }

        // ------------------------------------------------------------ projects
        private void LoadProjects()
        {
            DataTable projects = se.GetProjects();
            lblProjectsWidget.Text = projects.Rows.Count.ToString();

            string idCol = FirstCol(projects, "ProjectId", "Id");
            IEnumerable<DataRow> rows = projects.AsEnumerable();
            if (idCol != null)
                rows = rows.OrderByDescending(r => Num(r, idCol));

            var list = rows.Take(5).Select(r =>
            {
                int total = (int)Num(r, "TotalTasks", "Tasks");
                int done = (int)Num(r, "CompletedTasks", "DoneTasks");
                int pct = (int)Num(r, "Percent", "Progress");
                if (pct == 0 && total > 0) pct = done * 100 / total;

                DateTime? end = AsDate(Val(r, "EndDate", "Deadline", "DueDate"));
                int id = idCol != null ? (int)Num(r, idCol) : 0;
                string code = Str(r, "Code", "ProjectCode");
                if (code == "" && id > 0) code = "PRO-" + id.ToString("D4");

                return new
                {
                    Code = Server.HtmlEncode(code),
                    ProjectName = Server.HtmlEncode(Str(r, "ProjectName", "Name", "Title")),
                    Leader = Server.HtmlEncode(Str(r, "ManagerName", "Leader", "ProjectLeader", "LeaderName", "ProjectManager")),
                    CompletedTasks = done,
                    TotalTasks = total,
                    Percent = Math.Min(100, pct),
                    Deadline = end.HasValue ? end.Value.ToString("dd MMM yyyy") : "-",
                    Priority = Str(r, "Priority")
                };
            }).ToList();

            rptProjects.DataSource = list;
            rptProjects.DataBind();
        }

        // --------------------------------------------------------------- tasks
        private void LoadTasks()
        {
            List<Employees> stats = se.GetEmployeeProjectStats();

            int totalTasks = stats.Sum(x => x.TotalTasks);
            int done = stats.Sum(x => x.DoneTasks);
            int progress = stats.Sum(x => x.ProgressTasks);
            int pending = Math.Max(0, totalTasks - done - progress);

            lblTasksWidget.Text = totalTasks.ToString();
            lblTaskCenter.Text = totalTasks.ToString();

            // chart labels: In Progress, On Hold, Completed, Pending (no "on hold" status exists yet)
            TaskJson = "[" + progress + ",0," + done + "," + pending + "]";

            lblOngoingPct.Text = Percent(progress, totalTasks) + "%";
            lblOnHoldPct.Text = "0%";
            lblPendingPct.Text = Percent(pending, totalTasks) + "%";
            lblCompletedPct.Text = Percent(done, totalTasks) + "%";

            // Top performer: Productivity only exists in the project stats, so join it to the employees by UserId
            var top = (from s in stats
                       where s.Productivity > 0
                       orderby s.Productivity descending
                       select s).FirstOrDefault();

            Employees who = top == null ? null : employees.FirstOrDefault(x => x.UserId == top.UserId);
            if (top != null && who != null)
            {
                pnlTopPerformer.Visible = true;
                lblTopName.Text = Server.HtmlEncode(who.EmployeeName ?? "");
                lblTopDesignation.Text = Server.HtmlEncode(who.DesignationName ?? "");
                lblTopPct.Text = top.Productivity.ToString();
            }
            else
            {
                pnlTopPerformer.Visible = false;
            }
        }

        // ---------------------------------------------------------- attendance
        // Same columns the AdminAttendance page reads from sp_HRMS_AttendanceDashboard.
        private void LoadAttendance()
        {
            DataTable t = se.AttendanceDashboard();
            if (t.Rows.Count == 0)
            {
                lblAttendanceWidget.Text = "0%";
                lblAttTotal.Text = "0";
                lblPresentPct.Text = lblLatePct.Text = lblAbsentPct.Text = "0%";
                lblAbsentCount.Text = "0";
                return;
            }

            DataRow r = t.Rows[0];
            int present = (int)Num(r, "PresentDays");
            int late = (int)Num(r, "Late");
            int half = (int)Num(r, "HalfDays");
            int absent = (int)Num(r, "AbsentDays");
            int records = (int)Num(r, "TotalRecords");
            if (records <= 0) records = present + late + half + absent;

            lblAttTotal.Text = records.ToString();
            lblPresentPct.Text = Percent(present, records) + "%";
            lblLatePct.Text = Percent(late, records) + "%";
            lblAbsentPct.Text = Percent(absent, records) + "%";
            lblAbsentCount.Text = absent.ToString();
            lblAttendanceWidget.Text = Percent(present + late, records) + "%";

            AttendanceJson = "[" + late + "," + present + "," + absent + "]"; // chart order: Late, Present, Absent
        }

        // ------------------------------------------------------------ birthdays
        private void LoadBirthdays()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            // (employee, date of birth) pairs
            var people = new List<KeyValuePair<Employees, DateTime>>();

            foreach (Employees x in employees)
                if (x.DateOfBirth != DateTime.MinValue)
                    people.Add(new KeyValuePair<Employees, DateTime>(x, x.DateOfBirth));

            // SP_ShowEmploye may not return DateOfBirth; fall back to sp_HRMS_GetEmployees if it does.
            if (people.Count == 0)
            {
                DataTable t = se.GetEmployees();
                string idCol = FirstCol(t, "UserId", "EmployeeId", "Id");
                string dobCol = FirstCol(t, "DateOfBirth", "DOB", "BirthDate", "Birthday");
                if (idCol != null && dobCol != null)
                {
                    foreach (DataRow r in t.Rows)
                    {
                        DateTime? dob = AsDate(r[dobCol]);
                        int id = (int)Num(r, idCol);
                        Employees m = employees.FirstOrDefault(x => x.UserId == id);
                        if (dob.HasValue && m != null)
                            people.Add(new KeyValuePair<Employees, DateTime>(m, dob.Value));
                    }
                }
            }

            Func<DateTime, List<object>> birthdaysOn = delegate (DateTime day)
            {
                return people
                    .Where(p => p.Value.Month == day.Month && p.Value.Day == day.Day &&
                                !string.Equals(p.Key.Status, "Inactive", StringComparison.OrdinalIgnoreCase))
                    .Select(p => (object)new
                    {
                        ProfilePicture = p.Key.ProfilePicture ?? "",
                        Name = Server.HtmlEncode(p.Key.EmployeeName ?? ""),
                        Designation = Server.HtmlEncode(p.Key.DesignationName ?? "")
                    }).ToList();
            };

            List<object> todayList = birthdaysOn(today);
            List<object> tomorrowList = birthdaysOn(tomorrow);

            rptBirthToday.DataSource = todayList;
            rptBirthToday.DataBind();
            lblNoToday.Visible = todayList.Count == 0;

            rptBirthTomorrow.DataSource = tomorrowList;
            rptBirthTomorrow.DataBind();
            lblNoTomorrow.Visible = tomorrowList.Count == 0;
        }

        // -------------------------------------------------------- pending leaves
        private void LoadPendingLeaves()
        {
            string email = Convert.ToString(Session["Admin"]);
            DataTable user = se.GetUser(email, "Admin");
            if (user.Rows.Count == 0)
            {
                lblPendingLeaves.Text = "0";
                return;
            }

            int adminId = Convert.ToInt32(user.Rows[0]["UserId"]);
            DataTable req = se.LeaveRequests(adminId, AdminLeaveMode, null, "Pending", null, null, null);
            lblPendingLeaves.Text = req.Rows.Count.ToString();
        }

        // -------------------------------------------------------------- helpers
        private int Percent(int part, int total)
        {
            if (total <= 0)
                return 0;

            return part * 100 / total;
        }

        // Runs one dashboard block; a failure in one block no longer blanks the rest of the page.
        private void Section(string name, Action work)
        {
            try { work(); }
            catch (Exception ex) { issues.Add(name + " (" + ex.Message + ")"); }
        }

        private void ShowIssues()
        {
            if (issues.Count == 0) return;
            lblDashboardMsg.Visible = true;
            lblDashboardMsg.CssClass = "alert alert-warning d-block";
            lblDashboardMsg.Text = "Some dashboard sections could not load: " + Server.HtmlEncode(string.Join("; ", issues));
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

        private static DateTime? AsDate(object v)
        {
            if (v == null || v == DBNull.Value) return null;
            if (v is DateTime) return (DateTime)v;
            DateTime dt;
            return DateTime.TryParse(Convert.ToString(v), out dt) ? dt : (DateTime?)null;
        }
    }
}
