using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace HRMS
{
    public class CompanyLetterService : ICompanyLetter
    {
        SqlConnection conn;
        public CompanyLetterService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public List<CompanyLetter> GetCompanyLetters(string email)
        {
            List<CompanyLetter> list = new List<CompanyLetter>();

            string q = "exec GetCompanyLetters @Email";

            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int AdminDocId = Convert.ToInt32(rdr["AdminDocId"]);
                string DocName = rdr["DocName"].ToString();
                string DocFile = rdr["DocFile"].ToString();

                CompanyLetter obj = new CompanyLetter()
                {
                    AdminDocId = AdminDocId,
                    DocName = DocName,
                    DocFile = DocFile
                };

                list.Add(obj);
            }

            rdr.Close();
            conn.Close();

            return list;
        }
    }
 }
