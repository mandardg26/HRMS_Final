using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS.ReportLogic
{
    public class ReportService : IReportInterface
    {
        SqlConnection conn;

        public ReportService()
        {
            string connStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(connStr);
            conn.Open();
        }

        public void CloseConnection()
        {
            conn.Close();
        }

        // ================= Employee report =================
        public EmployeeSummary GetEmployeeSummary()
        {
            var s = new EmployeeSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_EmployeeSummary", conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalEmployee = int.Parse(r["TotalEmployee"].ToString());
                s.TotalDepartment = int.Parse(r["TotalDepartment"].ToString());
                s.ActiveEmployee = int.Parse(r["ActiveEmployee"].ToString());
                s.TotalRoles = int.Parse(r["TotalRoles"].ToString());
            }

            r.Close();
            return s;
        }

        public List<EmployeeRow> GetEmployeeList(string status)
        {
            var list = new List<EmployeeRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_EmployeeList @Status", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new EmployeeRow();
                x.UserId = int.Parse(r["UserId"].ToString());
                x.FullName = r["FullName"].ToString();
                x.ProfilePicture = r["ProfilePicture"].ToString();
                x.Email = r["Email"].ToString();
                x.Department = r["Department"].ToString();
                x.PhoneNumber = r["PhoneNumber"].ToString();
                x.DateOfJoining = r["DateOfJoining"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<EmployeeChart> GetEmployeeChart()
        {
            var list = new List<EmployeeChart>();
            SqlCommand cmd = new SqlCommand("exec Rpt_EmployeeChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new EmployeeChart();
                x.Month = r["Month"].ToString();
                x.Active = int.Parse(r["Active"].ToString());
                x.Inactive = int.Parse(r["Inactive"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Attendance report =================
        public AttendanceSummary GetAttendanceSummary(int days)
        {
            var s = new AttendanceSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_AttendanceSummary @Days", conn);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalWorkingDays = int.Parse(r["TotalWorkingDays"].ToString());
                s.TotalLeaveTaken = int.Parse(r["TotalLeaveTaken"].ToString());
                s.TotalHolidays = int.Parse(r["TotalHolidays"].ToString());
                s.TotalHalfdays = int.Parse(r["TotalHalfdays"].ToString());
            }

            r.Close();
            return s;
        }

        public List<AttendanceRow> GetAttendanceList(string status, int days)
        {
            var list = new List<AttendanceRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_AttendanceList @Status, @Days", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new AttendanceRow();
                x.AttendanceId = int.Parse(r["AttendanceId"].ToString());
                x.FullName = r["FullName"].ToString();
                x.ProfilePicture = r["ProfilePicture"].ToString();
                x.Date = r["Date"].ToString();
                x.CheckIn = r["CheckIn"].ToString();
                x.CheckOut = r["CheckOut"].ToString();
                x.LunchIn = r["LunchIn"].ToString();
                x.LunchOut = r["LunchOut"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                x.WorkingHours = r["WorkingHours"].ToString();
                x.OvertimeHours = r["OvertimeHours"].ToString();
                x.BreakHours = r["BreakHours"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<AttendanceChart> GetAttendanceChart()
        {
            var list = new List<AttendanceChart>();
            SqlCommand cmd = new SqlCommand("exec Rpt_AttendanceChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new AttendanceChart();
                x.Month = r["Month"].ToString();
                x.Present = int.Parse(r["Present"].ToString());
                x.Absent = int.Parse(r["Absent"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Leave report =================
        public LeaveSummary GetLeaveSummary(int days)
        {
            var s = new LeaveSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_LeaveSummary @Days", conn);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalLeaves = int.Parse(r["TotalLeaves"].ToString());
                s.ApprovedLeaves = int.Parse(r["ApprovedLeaves"].ToString());
                s.PendingRequests = int.Parse(r["PendingRequests"].ToString());
                s.RejectedLeaves = int.Parse(r["RejectedLeaves"].ToString());
            }

            r.Close();
            return s;
        }

        public List<LeaveRow> GetLeaveList(string status, int days)
        {
            var list = new List<LeaveRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_LeaveList @Status, @Days", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new LeaveRow();
                x.Id = int.Parse(r["Id"].ToString());
                x.FullName = r["FullName"].ToString();
                x.ProfilePicture = r["ProfilePicture"].ToString();
                x.LeaveType = r["LeaveType"].ToString();
                x.StartDate = r["StartDate"].ToString();
                x.EndDate = r["EndDate"].ToString();
                x.NumberOfDays = int.Parse(r["NumberOfDays"].ToString());
                x.Reason = r["Reason"].ToString();
                x.ApprovedBy = r["ApprovedBy"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                x.StatusHistory = r["StatusHistory"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<LeaveChart> GetLeaveChart()
        {
            var list = new List<LeaveChart>();
            SqlCommand cmd = new SqlCommand("exec Rpt_LeaveChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new LeaveChart();
                x.Month = r["Month"].ToString();
                x.LeaveType = r["LeaveType"].ToString();
                x.Days = int.Parse(r["Days"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Payslip report =================
        public PayslipSummary GetPayslipSummary()
        {
            var s = new PayslipSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_PayslipSummary", conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalPayroll = decimal.Parse(r["TotalPayroll"].ToString());
                s.Deductions = decimal.Parse(r["Deductions"].ToString());
                s.NetPay = decimal.Parse(r["NetPay"].ToString());
                s.Earnings = decimal.Parse(r["Earnings"].ToString());
            }

            r.Close();
            return s;
        }

        public List<PayslipRow> GetPayslipList(string month)
        {
            var list = new List<PayslipRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_PayslipList @Month", conn);
            cmd.Parameters.AddWithValue("@Month", month);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new PayslipRow();
                x.PayslipId = int.Parse(r["PayslipId"].ToString());
                x.FullName = r["FullName"].ToString();
                x.ProfilePicture = r["ProfilePicture"].ToString();
                x.PaidAmount = decimal.Parse(r["PaidAmount"].ToString());
                x.Month = r["Month"].ToString();
                x.Year = int.Parse(r["Year"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<PayslipChart> GetPayslipChart()
        {
            var list = new List<PayslipChart>();
            SqlCommand cmd = new SqlCommand("exec Rpt_PayslipChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new PayslipChart();
                x.Month = r["Month"].ToString();
                x.Total = decimal.Parse(r["Total"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Project report =================
        public ProjectSummary GetProjectSummary()
        {
            var s = new ProjectSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_ProjectSummary", conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalProjects = int.Parse(r["TotalProjects"].ToString());
                s.CompletedProjects = int.Parse(r["CompletedProjects"].ToString());
                s.OverdueProjects = int.Parse(r["OverdueProjects"].ToString());
                s.OnholdProjects = int.Parse(r["OnholdProjects"].ToString());
            }

            r.Close();
            return s;
        }

        public List<ProjectRow> GetProjectList(string status, string priority)
        {
            var list = new List<ProjectRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_ProjectList @Status, @Priority", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Priority", priority);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new ProjectRow();
                x.ProjectId = int.Parse(r["ProjectId"].ToString());
                x.ProjectName = r["ProjectName"].ToString();
                x.Leader = r["Leader"].ToString();
                x.Member1 = r["Member1"].ToString();
                x.Member2 = r["Member2"].ToString();
                x.Member3 = r["Member3"].ToString();
                x.Deadline = r["Deadline"].ToString();
                x.Priority = r["Priority"].ToString();
                x.PriorityClass = r["PriorityClass"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<ChartPoint> GetProjectChart()
        {
            var list = new List<ChartPoint>();
            SqlCommand cmd = new SqlCommand("exec Rpt_ProjectChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new ChartPoint();
                x.Label = r["Label"].ToString();
                x.Value = int.Parse(r["Value"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Task report =================
        public TaskSummary GetTaskSummary()
        {
            var s = new TaskSummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_TaskSummary", conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalTasks = int.Parse(r["TotalTasks"].ToString());
                s.CompletedTasks = int.Parse(r["CompletedTasks"].ToString());
                s.OnHoldTasks = int.Parse(r["OnHoldTasks"].ToString());
                s.OverdueTasks = int.Parse(r["OverdueTasks"].ToString());
            }

            r.Close();
            return s;
        }

        public List<TaskRow> GetTaskList(string status, string priority)
        {
            var list = new List<TaskRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_TaskList @Status, @Priority", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Priority", priority);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new TaskRow();
                x.TaskId = int.Parse(r["TaskId"].ToString());
                x.TaskName = r["TaskName"].ToString();
                x.ProjectName = r["ProjectName"].ToString();
                x.DueDate = r["DueDate"].ToString();
                x.Priority = r["Priority"].ToString();
                x.PriorityClass = r["PriorityClass"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<ChartPoint> GetTaskChart()
        {
            var list = new List<ChartPoint>();
            SqlCommand cmd = new SqlCommand("exec Rpt_TaskChart", conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new ChartPoint();
                x.Label = r["Label"].ToString();
                x.Value = int.Parse(r["Value"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }

        // ================= Daily report =================
        public DailySummary GetDailySummary(int days)
        {
            var s = new DailySummary();
            SqlCommand cmd = new SqlCommand("exec Rpt_DailySummary @Days", conn);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                s.TotalPresent = int.Parse(r["TotalPresent"].ToString());
                s.CompletedTasks = int.Parse(r["CompletedTasks"].ToString());
                s.TotalAbsent = int.Parse(r["TotalAbsent"].ToString());
                s.PendingTasks = int.Parse(r["PendingTasks"].ToString());
            }

            r.Close();
            return s;
        }

        public List<DailyRow> GetDailyList(string status, int days)
        {
            var list = new List<DailyRow>();
            SqlCommand cmd = new SqlCommand("exec Rpt_DailyList @Status, @Days", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new DailyRow();
                x.AttendanceId = int.Parse(r["AttendanceId"].ToString());
                x.FullName = r["FullName"].ToString();
                x.ProfilePicture = r["ProfilePicture"].ToString();
                x.Date = r["Date"].ToString();
                x.Department = r["Department"].ToString();
                x.Status = r["Status"].ToString();
                x.StatusClass = r["StatusClass"].ToString();
                list.Add(x);
            }

            r.Close();
            return list;
        }

        public List<ChartPoint> GetDailyChart(int days)
        {
            var list = new List<ChartPoint>();
            SqlCommand cmd = new SqlCommand("exec Rpt_DailyChart @Days", conn);
            cmd.Parameters.AddWithValue("@Days", days);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                var x = new ChartPoint();
                x.Label = r["Label"].ToString();
                x.Value = int.Parse(r["Value"].ToString());
                list.Add(x);
            }

            r.Close();
            return list;
        }
    }
}
