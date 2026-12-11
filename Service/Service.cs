using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Configuration;
using System.Data;


public class Service : IHrmsInterface
{
    SqlConnection conn;

    public Service()
    {
        string sql = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
        conn = new SqlConnection(sql);
        conn.Open();
    }
    public UserModel UsLogin(UserModel u)
    {
        string q = "exec SP_UserLoginProc @email, @password";
        SqlCommand cmd = new SqlCommand(q,conn);
        cmd.Parameters.AddWithValue("@email", u.Email);
        cmd.Parameters.AddWithValue("@password", u.PasswordHash);
        SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            string Email = r["Email"].ToString();
            string role = r["RoleName"].ToString();

            var user = new UserModel()
            {

                Email = Email,
                RoleName=role,

            };
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Admin"))
            {

                return user;
            }
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Employee"))
            {
                return user;
            }
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Manager"))
            {
                return user;
            }

        }
        return null;
    }

    public string AddDepartment(Department d) {

         string q = "exec AddDepartments @name, @status, @createdBy";

    SqlCommand cmd = new SqlCommand(q, conn);

    cmd.Parameters.AddWithValue("@name", d.DName);
    cmd.Parameters.AddWithValue("@status", d.Status);
    cmd.Parameters.AddWithValue("@createdBy", d.CreatedBy);

    string msg = cmd.ExecuteScalar().ToString();

    return msg;
    
    }

    public string ShowDepartment(Department d)
    {
        throw new System.NotImplementedException();
    }

    // The same dbconn connection is used for all module operations.
    private DataTable Query(string procedure, params SqlParameter[] parameters)
    {
        DataTable table = new DataTable();
        try
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
            using (SqlCommand cmd = new SqlCommand(procedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(table);
            }
            return table;
        }
        finally
        {
            conn.Close();
        }
    }

    public DataTable GetUser(string email, string role)
    {
        return Query("sp_HRMS_GetUser" ,
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value },
            new SqlParameter("@Role", SqlDbType.NVarChar, 30) { Value = (object)role ?? DBNull.Value });
    }

    public DataTable GetDepartments()
    {
        return Query("sp_HRMS_GetDepartments");
    }

    public DataTable GetDesignations(int? departmentId)
    {
        return Query("sp_HRMS_GetDesignations" ,
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value });
    }

    public DataTable GetProjects()
    {
        return Query("sp_HRMS_GetProjects");
    }

    public DataTable GetEmployees()
    {
        return Query("sp_HRMS_GetEmployees");
    }

    public DataTable AdminAttendance(string search, string status, int? departmentId, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_AdminAttendance" ,
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable AttendanceDashboard()
    {
        return Query("sp_HRMS_AttendanceDashboard");
    }

    public DataTable GetAttendance(int attendanceId)
    {
        return Query("sp_HRMS_GetAttendance" ,
            new SqlParameter("@AttendanceId", SqlDbType.Int) { Value = (object)attendanceId ?? DBNull.Value });
    }

    public DataTable EditAttendance(int attendanceId, DateTime? date, DateTime? checkIn, DateTime? lunchIn, DateTime? lunchOut, DateTime? checkOut, string status)
    {
        return Query("sp_HRMS_EditAttendance" ,
            new SqlParameter("@AttendanceId", SqlDbType.Int) { Value = (object)attendanceId ?? DBNull.Value },
            new SqlParameter("@Date", SqlDbType.Date) { Value = (object)date ?? DBNull.Value },
            new SqlParameter("@CheckIn", SqlDbType.DateTime2) { Value = (object)checkIn ?? DBNull.Value },
            new SqlParameter("@LunchIn", SqlDbType.DateTime2) { Value = (object)lunchIn ?? DBNull.Value },
            new SqlParameter("@LunchOut", SqlDbType.DateTime2) { Value = (object)lunchOut ?? DBNull.Value },
            new SqlParameter("@CheckOut", SqlDbType.DateTime2) { Value = (object)checkOut ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable MyAttendance(int userId, DateTime? startDate, DateTime? endDate, string status)
    {
        return Query("sp_HRMS_MyAttendance" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable MyAttendanceSummary(int userId)
    {
        return Query("sp_HRMS_MyAttendanceSummary" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable TodayAttendance(int userId)
    {
        return Query("sp_HRMS_TodayAttendance" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable PunchAttendance(int userId)
    {
        return Query("sp_HRMS_PunchAttendance" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable GetTimesheets(int actorId, string mode, string search, string status, int? projectId, string period)
    {
        return Query("sp_HRMS_GetTimesheets" ,
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@ProjectId", SqlDbType.Int) { Value = (object)projectId ?? DBNull.Value },
            new SqlParameter("@Period", SqlDbType.NVarChar, 20) { Value = (object)period ?? DBNull.Value });
    }

    public DataTable AddTimesheet(int userId, int projectId, DateTime? workDate, int workHours)
    {
        return Query("sp_HRMS_AddTimesheet" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@ProjectId", SqlDbType.Int) { Value = (object)projectId ?? DBNull.Value },
            new SqlParameter("@WorkDate", SqlDbType.Date) { Value = (object)workDate ?? DBNull.Value },
            new SqlParameter("@WorkHours", SqlDbType.Int) { Value = (object)workHours ?? DBNull.Value });
    }

    public DataTable SubmitTimesheets(int userId, string ids)
    {
        return Query("sp_HRMS_SubmitTimesheets" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Ids", SqlDbType.NVarChar, -1) { Value = (object)ids ?? DBNull.Value });
    }

    public DataTable ReviewTimesheets(int actorId, string mode, string ids, string status)
    {
        return Query("sp_HRMS_ReviewTimesheets" ,
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@Ids", SqlDbType.NVarChar, -1) { Value = (object)ids ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable GetLeaveTypes()
    {
        return Query("sp_HRMS_GetLeaveTypes");
    }

    public DataTable SaveLeaveType(int leaveTypeId, string leaveType, string status)
    {
        return Query("sp_HRMS_SaveLeaveType" ,
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@LeaveType", SqlDbType.NVarChar, 100) { Value = (object)leaveType ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable DeleteLeaveType(int leaveTypeId)
    {
        return Query("sp_HRMS_DeleteLeaveType" ,
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value });
    }

    public DataTable AllocateLeave(int departmentId, int leaveTypeId, int count)
    {
        return Query("sp_HRMS_AllocateLeave" ,
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@Count", SqlDbType.Int) { Value = (object)count ?? DBNull.Value });
    }

    public DataTable DepartmentLeaves(int? departmentId, int? actorId, string search)
    {
        return Query("sp_HRMS_DepartmentLeaves" ,
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value });
    }

    public DataTable UpdateDepartmentLeave(int id, int? actorId, int count, string status)
    {
        return Query("sp_HRMS_UpdateDepartmentLeave" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Count", SqlDbType.Int) { Value = (object)count ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable DeleteDepartmentLeave(int id, int? actorId)
    {
        return Query("sp_HRMS_DeleteDepartmentLeave" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value });
    }

    public DataTable MyLeaveBalances(int userId)
    {
        return Query("sp_HRMS_MyLeaveBalances" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable MyLeaveTypes(int userId)
    {
        return Query("sp_HRMS_MyLeaveTypes" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable ApplyLeave(int userId, int leaveTypeId, DateTime? startDate, DateTime? endDate, string reason)
    {
        return Query("sp_HRMS_ApplyLeave" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value },
            new SqlParameter("@Reason", SqlDbType.NVarChar, -1) { Value = (object)reason ?? DBNull.Value });
    }

    public DataTable LeaveRequests(int actorId, string mode, int? leaveTypeId, string status, string search, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_LeaveRequests" ,
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable ReviewLeave(int managerId, int leaveRequestId, string status)
    {
        return Query("sp_HRMS_ReviewLeave" ,
            new SqlParameter("@ManagerId", SqlDbType.Int) { Value = (object)managerId ?? DBNull.Value },
            new SqlParameter("@LeaveRequestId", SqlDbType.Int) { Value = (object)leaveRequestId ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable GetEarningTypes()
    {
        return Query("sp_HRMS_GetEarningTypes");
    }

    public DataTable SaveEarningType(int id, string name)
    {
        return Query("sp_HRMS_SaveEarningType" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = (object)name ?? DBNull.Value });
    }

    public DataTable DeleteEarningType(int id)
    {
        return Query("sp_HRMS_DeleteEarningType" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetEarningRules(int? departmentId, int? designationId)
    {
        return Query("sp_HRMS_GetEarningRules" ,
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value });
    }

    public DataTable SaveEarningRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email)
    {
        return Query("sp_HRMS_SaveEarningRule" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@TypeId", SqlDbType.Int) { Value = (object)typeId ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Percentage", SqlDbType.Decimal) { Value = (object)percentage ?? DBNull.Value, Precision = 18, Scale = 2 },
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value });
    }

    public DataTable DeleteEarningRule(int id)
    {
        return Query("sp_HRMS_DeleteEarningRule" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetDeductionTypes()
    {
        return Query("sp_HRMS_GetDeductionTypes");
    }

    public DataTable SaveDeductionType(int id, string name)
    {
        return Query("sp_HRMS_SaveDeductionType" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = (object)name ?? DBNull.Value });
    }

    public DataTable DeleteDeductionType(int id)
    {
        return Query("sp_HRMS_DeleteDeductionType" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetDeductionRules(int? departmentId, int? designationId)
    {
        return Query("sp_HRMS_GetDeductionRules" ,
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value });
    }

    public DataTable SaveDeductionRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email)
    {
        return Query("sp_HRMS_SaveDeductionRule" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@TypeId", SqlDbType.Int) { Value = (object)typeId ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Percentage", SqlDbType.Decimal) { Value = (object)percentage ?? DBNull.Value, Precision = 18, Scale = 2 },
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value });
    }

    public DataTable DeleteDeductionRule(int id)
    {
        return Query("sp_HRMS_DeleteDeductionRule" ,
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable SalaryPreview(int userId, decimal totalSalary)
    {
        return Query("sp_HRMS_SalaryPreview" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@TotalSalary", SqlDbType.Decimal) { Value = (object)totalSalary ?? DBNull.Value, Precision = 18, Scale = 2 });
    }

    public DataTable SaveSalary(int userId, decimal totalSalary)
    {
        return Query("sp_HRMS_SaveSalary" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@TotalSalary", SqlDbType.Decimal) { Value = (object)totalSalary ?? DBNull.Value, Precision = 18, Scale = 2 });
    }

    public DataTable SalaryList(string search, int? designationId, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_SalaryList" ,
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable SalaryDetails(int salaryId)
    {
        return Query("sp_HRMS_SalaryDetails" ,
            new SqlParameter("@SalaryId", SqlDbType.Int) { Value = (object)salaryId ?? DBNull.Value });
    }

    public DataTable DeleteSalary(int salaryId)
    {
        return Query("sp_HRMS_DeleteSalary" ,
            new SqlParameter("@SalaryId", SqlDbType.Int) { Value = (object)salaryId ?? DBNull.Value });
    }

    public DataTable SalaryEmployees()
    {
        return Query("sp_HRMS_SalaryEmployees");
    }

    public DataTable GeneratePayslip(int userId, int month, int year)
    {
        return Query("sp_HRMS_GeneratePayslip" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Month", SqlDbType.Int) { Value = (object)month ?? DBNull.Value },
            new SqlParameter("@Year", SqlDbType.Int) { Value = (object)year ?? DBNull.Value });
    }

    public DataTable PayslipList(int? userId, int? month, int? year, int? departmentId, int? designationId, string search)
    {
        return Query("sp_HRMS_PayslipList" ,
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Month", SqlDbType.Int) { Value = (object)month ?? DBNull.Value },
            new SqlParameter("@Year", SqlDbType.Int) { Value = (object)year ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value });
    }

    public DataTable PayslipSummary(int payslipId, int? userId)
    {
        return Query("sp_HRMS_PayslipSummary" ,
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable PayslipItems(int payslipId, int? userId, string itemType)
    {
        return Query("sp_HRMS_PayslipItems" ,
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@ItemType", SqlDbType.NVarChar, 20) { Value = (object)itemType ?? DBNull.Value });
    }

    public DataTable DeletePayslip(int payslipId)
    {
        return Query("sp_HRMS_DeletePayslip" ,
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value });
    }
}
