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
            string role = r["User_role"].ToString();

            var user = new UserModel()
            {

                Email = Email,
                user_role=role,

            };
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["User_role"].Equals("Admin"))
            {

                return user;
            }
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["User_role"].Equals("User"))
            {
                return user;
            }
            if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["User_role"].Equals("Manager"))
            {
                return user;
            }

        }
        return null;
    }
}