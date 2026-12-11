using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Configuration;
using System.Data;

namespace HRMS.Service
{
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
    string q = $"exec SP_UserLoginProc '{u.Email}', '{u.PasswordHash}'";

    SqlCommand cmd = new SqlCommand(q, conn);
    SqlDataReader r = cmd.ExecuteReader();

    if (r.Read())
    {
        UserModel user = new UserModel();

        user.Email = r["Email"].ToString();
        user.RoleName = r["RoleName"].ToString();

        int employeeIdIndex;

        try
        {
            employeeIdIndex = r.GetOrdinal("EmployeeId");

            if (!r.IsDBNull(employeeIdIndex))
                user.EmployeeId = Convert.ToInt32(r["EmployeeId"]);
        }
        catch (IndexOutOfRangeException)
        {
            user.EmployeeId = 0;
        }

        r.Close();
        return user;
    }

    r.Close();
    return null;
}

        public string AddDepartment(Department d)
        {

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
    }
}