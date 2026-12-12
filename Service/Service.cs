using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;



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
        string q = $"exec SP_UserLoginProc '{u.Email}','{u.PasswordHash}' ";
        SqlCommand cmd = new SqlCommand(q,conn);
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
}