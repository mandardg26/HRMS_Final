using HRMS.Controller;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Models.HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS
{
    public class EmployeeUploadedDocumentService : IEmployeeUploadedDocument
    {
        SqlConnection conn;

        public EmployeeUploadedDocumentService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public List<EmployeeUploadedDocument> GetEmployeeUploadedDocuments()
        {
            List<EmployeeUploadedDocument> list = new List<EmployeeUploadedDocument>();

            string q = "exec sp_GetEmployeeUploadedDocuments";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                EmployeeUploadedDocument d = new EmployeeUploadedDocument()
                {
                    id = Convert.ToInt32(rdr["id"]),
                    FileName = rdr["FileName"].ToString(),
                    FilePath = rdr["FilePath"].ToString(),
                    UserId = Convert.ToInt32(rdr["UserId"]),
                    EmployeeName = rdr["EmployeeName"].ToString(),
                    Email = rdr["Email"].ToString()
                };

                list.Add(d);
            }

            rdr.Close();
            conn.Close();

            return list;
        }
    }
}