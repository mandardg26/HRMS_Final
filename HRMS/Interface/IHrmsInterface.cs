using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Data;


interface IHrmsInterface
    {

    UserModel UsLogin(UserModel u);
     string AddDepartment(Department d);

    List<Department> ShowDepartments();

    string DelDept(Department d);

    string EditDept(Department d);

    string AddRoles(Roles r);

    string DelRoles(Roles r);

    string EditRoles(Roles R);

    List<Roles> ShowRoles();

    string AddDesgns(Designation d);

    string DelDesgns(Designation d);

    string EditDesgns(Designation d);

    List<Designation> Showdesignation();

    List<Department> DropDept();

    List<Employees> ShowEmployees();

     string AddEmployee(Employees emp);

    string DelEmployee(Employees emp);

    string EditEmployee(Employees emp);

    Employees GetEmployeeById(int id);

    Employees GetEmployeesCount();

    List<Employees>FilterEmployees(int? DepartmentId, int? DesignationtId, string Status, string Search);

    List<Designation> ShowDesignationsEmp();

    List<Roles> ShowRoleEmp();

    List<Employees> ShowManagers();


    List<Employees> GetEmployeeProjectStats();

    List<Employees> GetEmployeeEducationDetail(int UserId);

    List<BankDetails> GetEmployeeBankDetails(int UserId);

    List<FamilyDetails> GetEmployeeFamilyDetails(int UserId);

    List<Experience> GetEmployeeExperience(int UserId);

    string AddEmployeeBankDetails(BankDetails bank);

    string AddEmployeeFamilyDetails(FamilyDetails family);

    string AddEmployeeEducationDetails(EducationDetails education);

    List<Organization> ShowOrganizations();

    string AddOrganization(Organization org);

    string EditOrganization(Organization org);

    string DeleteOrganization(Organization org);


    List<Department> FilterDepartments(string Status, string SortBy);

    List<Roles> FilterRoles(string Status, string SortBy);

    List<Designation> FilterDesignations(string Status, string SortBy);


    List<KnowledgeBaseTopics> ShowKnowledgeBaseTopics();

    List<Subtopics> ShowSubTopics(int KnowledgeBaseTopicId);



    List<Employees> FilterEmployeeList(DateTime? StartDate, DateTime? EndDate, int? DesignationtId, string Status, string SortBy);


    string AddEmployeeExperience(Experience exp);

    UserModel GoogleLogin(string email);

 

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

    DataTable PayslipList(int? userId, int? month, int? year,
        int? departmentId, int? designationId, string search);  

    DataTable PayslipSummary(int payslipId, int? userId);

    DataTable PayslipItems(int payslipId, int? userId, string itemType);

    DataTable DeletePayslip(int payslipId);
}

