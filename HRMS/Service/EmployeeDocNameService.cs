using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS
{
    public class EmployeeDocNameService : IEmployeeDocName
    {
        SqlConnection conn;

        public EmployeeDocNameService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public void AddEmployeeDocName(EmployeeDocName d)
        {
            string q = $"exec sp_EmployeeDocNames @Action='INSERT', @DocName=N'{d.DocName.Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public List<EmployeeDocName> GetEmployeeDocNames()
        {
            List<EmployeeDocName> list = new List<EmployeeDocName>();

            string q = "exec sp_EmployeeDocNames @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                EmployeeDocName d = new EmployeeDocName()
                {
                    Id = Id,
                    DocName = DocName
                };

                list.Add(d);
            }

            rdr.Close();
            conn.Close();

            return list;
        }

        public EmployeeDocName GetEmployeeDocNameById(int Id)
        {
            EmployeeDocName d = new EmployeeDocName();

            string q = $"exec sp_EmployeeDocNames @Action='GETBYID', @Id={Id}";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                d = new EmployeeDocName()
                {
                    Id = id,
                    DocName = DocName
                };
            }

            rdr.Close();
            conn.Close();

            return d;
        }

        public void UpdateEmployeeDocName(EmployeeDocName d)
        {
            string q = $"exec sp_EmployeeDocNames @Action='UPDATE', @Id={d.Id}, @DocName=N'{d.DocName.Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }


        public void DeleteEmployeeDocName(int Id)
        {
            string q = $"exec sp_EmployeeDocNames @Action='DELETE', @Id={Id}";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}