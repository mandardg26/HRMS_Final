using System.Collections.Generic;

namespace HRMS.ReportLogic
{
    public interface IReportInterface
    {
        void CloseConnection();

        // Employee
        EmployeeSummary GetEmployeeSummary();
        List<EmployeeRow> GetEmployeeList(string status);
        List<EmployeeChart> GetEmployeeChart();

        // Attendance
        AttendanceSummary GetAttendanceSummary(int days);
        List<AttendanceRow> GetAttendanceList(string status, int days);
        List<AttendanceChart> GetAttendanceChart();

        // Leave
        LeaveSummary GetLeaveSummary(int days);
        List<LeaveRow> GetLeaveList(string status, int days);
        List<LeaveChart> GetLeaveChart();

        // Payslip
        PayslipSummary GetPayslipSummary();
        List<PayslipRow> GetPayslipList(string month);
        List<PayslipChart> GetPayslipChart();

        // Project
        ProjectSummary GetProjectSummary();
        List<ProjectRow> GetProjectList(string status, string priority);
        List<ChartPoint> GetProjectChart();

        // Task
        TaskSummary GetTaskSummary();
        List<TaskRow> GetTaskList(string status, string priority);
        List<ChartPoint> GetTaskChart();

        // Daily
        DailySummary GetDailySummary(int days);
        List<DailyRow> GetDailyList(string status, int days);
        List<ChartPoint> GetDailyChart(int days);
    }
}
