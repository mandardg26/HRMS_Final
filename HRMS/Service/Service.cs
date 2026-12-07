using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;



public class Service : IHrmsInterface
{
    private readonly string _connectionString;

    public Service()
    {
        _connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
    }

    public UserModel UsLogin(UserModel u)
    {
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand("SP_UserLoginProc", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@acc_email", u.Email ?? string.Empty);
            cmd.Parameters.AddWithValue("@acc_pass", u.PasswordHash ?? string.Empty);

            conn.Open();
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string email = r["Email"].ToString();
                    string passwordHash = r["PasswordHash"].ToString();
                    string role = r["RoleName"].ToString();

                    if (string.Equals(email, u.Email, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(passwordHash, u.PasswordHash, StringComparison.Ordinal) &&
                        (role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                         role.Equals("Employee", StringComparison.OrdinalIgnoreCase) ||
                         role.Equals("Manager", StringComparison.OrdinalIgnoreCase)))
                    {
                        return new UserModel()
                        {
                            Email = email,
                            RoleName = role,
                        };
                    }
                }
            }
        }
        return null;
    }
}