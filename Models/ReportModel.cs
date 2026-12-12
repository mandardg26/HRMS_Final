namespace HRMS.ReportLogic
{
    // ---------- label + value, used by the pie / donut / bar charts ----------
    public class ChartPoint
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }

    // ---------- Employee report ----------
    public class EmployeeSummary
    {
        public int TotalEmployee { get; set; }
        public int TotalDepartment { get; set; }
        public int ActiveEmployee { get; set; }
        public int TotalRoles { get; set; }
    }

    public class EmployeeRow
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public string PhoneNumber { get; set; }
        public string DateOfJoining { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
    }

    public class EmployeeChart
    {
        public string Month { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
    }

    // ---------- Attendance report ----------
    public class AttendanceSummary
    {
        public int TotalWorkingDays { get; set; }
        public int TotalLeaveTaken { get; set; }
        public int TotalHolidays { get; set; }
        public int TotalHalfdays { get; set; }
    }

    public class AttendanceRow
    {
        public int AttendanceId { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public string Date { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string LunchIn { get; set; }
        public string LunchOut { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
        public string WorkingHours { get; set; }
        public string OvertimeHours { get; set; }
        public string BreakHours { get; set; }
    }

    public class AttendanceChart
    {
        public string Month { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
    }

    // ---------- Leave report ----------
    public class LeaveSummary
    {
        public int TotalLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
        public int PendingRequests { get; set; }
        public int RejectedLeaves { get; set; }
    }

    public class LeaveRow
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public string LeaveType { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int NumberOfDays { get; set; }
        public string Reason { get; set; }
        public string ApprovedBy { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
        public string StatusHistory { get; set; }
    }

    public class LeaveChart
    {
        public string Month { get; set; }
        public string LeaveType { get; set; }
        public int Days { get; set; }
    }

    // ---------- Payslip report ----------
    public class PayslipSummary
    {
        public decimal TotalPayroll { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public decimal Earnings { get; set; }
    }

    public class PayslipRow
    {
        public int PayslipId { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public decimal PaidAmount { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
    }

    public class PayslipChart
    {
        public string Month { get; set; }
        public decimal Total { get; set; }
    }

    // ---------- Project report ----------
    public class ProjectSummary
    {
        public int TotalProjects { get; set; }
        public int CompletedProjects { get; set; }
        public int OverdueProjects { get; set; }
        public int OnholdProjects { get; set; }
    }

    public class ProjectRow
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Leader { get; set; }
        public string Member1 { get; set; }
        public string Member2 { get; set; }
        public string Member3 { get; set; }
        public string Deadline { get; set; }
        public string Priority { get; set; }
        public string PriorityClass { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
    }

    // ---------- Task report ----------
    public class TaskSummary
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OnHoldTasks { get; set; }
        public int OverdueTasks { get; set; }
    }

    public class TaskRow
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public string ProjectName { get; set; }
        public string DueDate { get; set; }
        public string Priority { get; set; }
        public string PriorityClass { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
    }

    // ---------- Daily report ----------
    public class DailySummary
    {
        public int TotalPresent { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalAbsent { get; set; }
        public int PendingTasks { get; set; }
    }

    public class DailyRow
    {
        public int AttendanceId { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public string Date { get; set; }
        public string Department { get; set; }
        public string Status { get; set; }
        public string StatusClass { get; set; }
    }
}
