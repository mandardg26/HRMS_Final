using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS
{
    public class AdminDocNameService : IAdminDocName
    {
        SqlConnection conn;

        public AdminDocNameService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public void AddAdminDocName(AdminDocName d)
        {
            string q = $"exec sp_AdminDocNames @Action='INSERT', @DocName=N'{d.DocName.Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public List<AdminDocName> GetAdminDocNames()
        {
            List<AdminDocName> list = new List<AdminDocName>();

            string q = "exec sp_AdminDocNames @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                AdminDocName d = new AdminDocName()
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


        public AdminDocName GetAdminDocNameById(int Id)
        {
            AdminDocName d = new AdminDocName();

            string q = $"exec sp_AdminDocNames @Action='GETBYID', @Id={Id}";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                d = new AdminDocName()
                {
                    Id = id,
                    DocName = DocName
                };
            }

            rdr.Close();
            conn.Close();

            return d;
        }


        public void UpdateAdminDocName(AdminDocName d)
        {
            string q = $"exec sp_AdminDocNames @Action='UPDATE', @Id={d.Id}, @DocName=N'{d.DocName.Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }


        public void DeleteAdminDocName(int Id)
        {
            string q = $"exec sp_AdminDocNames @Action='DELETE', @Id={Id}";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}