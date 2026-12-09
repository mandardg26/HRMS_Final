using HRMS.Controller;
using Termination = HRMS.Models.Termination;
using System;
using HRMS.Interface;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace HRMS
{
    public class TerminationService : ITermination
    {
        SqlConnection conn;
        public TerminationService()
        {
            string Constr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(Constr);
            conn.Open();
        }

       
        
            public void AddTremination(Termination t)
        {
            string q = $"exec sp_Termination @Action='INSERT', @UserID={t.UserId}, @TerminationType='{t.Terminationtype.Replace("'", "''")}', @NoticeDate='{t.NoticeDate:yyyyMMdd}', @ResignDate='{t.ResignDate:yyyyMMdd}', @Reason='{(t.Reason ?? "").Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();
        }


      

        public List<Termination> GetTermination()
        {
            List<Termination> list = new List<Termination>();
            string q = $"exec sp_Termination @Action='SELECT'";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int TerminationId = Convert.ToInt32(rdr["TerminationId"]);
                int UserId = Convert.ToInt32(rdr["UserId"]);
                string TerminationType = rdr["TerminationType"].ToString();
                DateTime NoticeDate = Convert.ToDateTime(rdr["NoticeDate"]);
                DateTime ResignDate = Convert.ToDateTime(rdr["ResignDate"]);
                string Reason = rdr["Reason"].ToString();
                string EmployeeName = rdr["EmployeeName"].ToString();
                string DepartmentName = rdr["DepartmentName"].ToString();

                if (DepartmentName == "")
                {
                    DepartmentName = "N/A";
                }
                Termination obj = new Termination()
                {
                    Terminationid = TerminationId,
                    UserId = UserId,
                    Terminationtype = TerminationType,
                    NoticeDate = NoticeDate,
                    ResignDate = ResignDate,
                    Reason = Reason,
                    EmployeeName = EmployeeName,
                    DepartmentName = DepartmentName
                };

                list.Add(obj);

            }
            return list;
        }


        public void UpdateTermination(Termination t)
        {
            string q = $"exec sp_Termination @Action='UPDATE', @TerminationId={t.Terminationid}, @UserId={t.UserId}, @Terminationtype='{t.Terminationtype.Replace("'", "''")}', @NoticeDate='{t.NoticeDate:yyyyMMdd}', @ResignDate='{t.ResignDate:yyyyMMdd}', @Reason='{(t.Reason ?? "").Replace("'", "''")}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.ExecuteNonQuery();
        }

        public void DeleteTermination(int TerminationId)
        {
            string q = $"exec sp_Termination @Action='DELETE', @TerminationId={TerminationId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
        }

        public DataTable GetEmployees()
        {
            string q = $"exec sp_GetEmployees";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(rdr);
            return dt;
        }

        public Termination GetTerminationById(int id)
        {
            Termination t = new Termination();

            string q = $"exec sp_Termination @Action='GETBYID', @TerminationId={id}";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                t.Terminationid = Convert.ToInt32(dr["TerminationId"]);
                t.UserId = Convert.ToInt32(dr["UserID"]);
                t.Terminationtype = dr["TerminationType"].ToString();
                t.NoticeDate = Convert.ToDateTime(dr["NoticeDate"]);
                t.ResignDate = Convert.ToDateTime(dr["ResignDate"]);
                t.Reason = dr["Reason"].ToString();
                t.EmployeeName = dr["EmployeeName"].ToString();
            }

            dr.Close();

            return t;
        }
    }       
}