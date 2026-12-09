using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS
{
    public class AdminDocumentService : IAdminDocument
    {
        SqlConnection conn;

        public AdminDocumentService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public void AddAdminDocument(AdminDocument d)
        {
            string q = $"exec InsertAdminDocument @Email=N'{d.Email.Replace("'", "''")}', @DocName=N'{d.DocName.Replace("'", "''")}', @DocFile=N'{d.DocFile.Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public DataTable GetEmployees()
        {
            string q = "SELECT Email FROM dbo.[User] WHERE RoleId = 10";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(rdr);

            return dt;
        }

        public List<AdminDocument> GetAdminDocuments()
        {
            List<AdminDocument> list = new List<AdminDocument>();

            string q = "exec sp_AdminDocument @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int AdminDocId = Convert.ToInt32(rdr["AdminDocId"]);
                string Email = rdr["Email"].ToString();
                string DocName = rdr["DocName"].ToString();
                string DocFile = rdr["DocFile"].ToString();
                int? UserId = null;

                if (rdr["UserId"] != DBNull.Value)
                {
                    UserId = Convert.ToInt32(rdr["UserId"]);
                }

                AdminDocument d = new AdminDocument()
                {
                    AdminDocId = AdminDocId,
                    Email = Email,
                    DocName = DocName,
                    DocFile = DocFile,
                    UserId = UserId
                };

                list.Add(d);
            }

            return list;
        }


        public AdminDocument GetAdminDocumentById(int AdminDocId)
        {
            AdminDocument d = null;

            string q = $"exec sp_AdminDocument @Action='GETBYID', @AdminDocId={AdminDocId}";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["AdminDocId"]);
                string Email = rdr["Email"].ToString();
                string DocName = rdr["DocName"].ToString();
                string DocFile = rdr["DocFile"].ToString();
                
                d = new AdminDocument()
                {
                    AdminDocId = Id,
                    Email = Email,
                    DocName = DocName,
                    DocFile = DocFile,
                   
                };
            }

            
            return d;
        }

        public void DeleteAdminDocument(int AdminDocId)
        {
            string q = $"exec sp_AdminDocument @Action='DELETE', @AdminDocId={AdminDocId}";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}