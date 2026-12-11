using System.Data;
using System;
using System.Collections.Generic;



    interface IHrmsInterface
    {

    UserModel UsLogin(UserModel u);
     string AddDepartment(Department d);

    string ShowDepartment(Department d);

    DataTable GetUser(string email, string role);
    DataTable GetDepartments();
    DataTable GetDesignations(int? departmentId);
    DataTable GetProjects();
    DataTable GetEmployees();
    DataTable AdminAttendance(string search, string status, int? departmentId, DateTime? startDate, DateTime? endDate);
    DataTable AttendanceDashboard();
    DataTable GetAttendance(int attendanceId);
    DataTable EditAttendance(int attendanceId, DateTime? date, DateTime? checkIn, DateTime? lunchIn, DateTime? lunchOut, DateTime? checkOut, string status);
    DataTable MyAttendance(int userId, DateTime? startDate, DateTime? endDate, string status);
    DataTable MyAttendanceSummary(int userId);
    DataTable TodayAttendance(int userId);
    DataTable PunchAttendance(int userId);
    DataTable GetTimesheets(int actorId, string mode, string search, string status, int? projectId, string period);
    DataTable AddTimesheet(int userId, int projectId, DateTime? workDate, int workHours);
    DataTable SubmitTimesheets(int userId, string ids);
    DataTable ReviewTimesheets(int actorId, string mode, string ids, string status);
    DataTable GetLeaveTypes();
    DataTable SaveLeaveType(int leaveTypeId, string leaveType, string status);
    DataTable DeleteLeaveType(int leaveTypeId);
    DataTable AllocateLeave(int departmentId, int leaveTypeId, int count);
    DataTable DepartmentLeaves(int? departmentId, int? actorId, string search);
    DataTable UpdateDepartmentLeave(int id, int? actorId, int count, string status);
    DataTable DeleteDepartmentLeave(int id, int? actorId);
    DataTable MyLeaveBalances(int userId);
    DataTable MyLeaveTypes(int userId);
    DataTable ApplyLeave(int userId, int leaveTypeId, DateTime? startDate, DateTime? endDate, string reason);
    DataTable LeaveRequests(int actorId, string mode, int? leaveTypeId, string status, string search, DateTime? startDate, DateTime? endDate);
    DataTable ReviewLeave(int managerId, int leaveRequestId, string status);
    DataTable GetEarningTypes();
    DataTable SaveEarningType(int id, string name);
    DataTable DeleteEarningType(int id);
    DataTable GetEarningRules(int? departmentId, int? designationId);
    DataTable SaveEarningRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email);
    DataTable DeleteEarningRule(int id);
    DataTable GetDeductionTypes();
    DataTable SaveDeductionType(int id, string name);
    DataTable DeleteDeductionType(int id);
    DataTable GetDeductionRules(int? departmentId, int? designationId);
    DataTable SaveDeductionRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email);
    DataTable DeleteDeductionRule(int id);
    DataTable SalaryPreview(int userId, decimal totalSalary);
    DataTable SaveSalary(int userId, decimal totalSalary);
    DataTable SalaryList(string search, int? designationId, DateTime? startDate, DateTime? endDate);
    DataTable SalaryDetails(int salaryId);
    DataTable DeleteSalary(int salaryId);
    DataTable SalaryEmployees();
    DataTable GeneratePayslip(int userId, int month, int year);
    DataTable PayslipList(int? userId, int? month, int? year, int? departmentId, int? designationId, string search);
    DataTable PayslipSummary(int payslipId, int? userId);
    DataTable PayslipItems(int payslipId, int? userId, string itemType);
    DataTable DeletePayslip(int payslipId);
}
