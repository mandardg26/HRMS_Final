using System;
using System.Collections.Generic;
using HRMS.Interface;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Models;
using System.Linq;
using System.Web;
using System.Data;

namespace HRMS
{
    public class PromotionService : IPromotion
    {
        SqlConnection conn;
        public PromotionService()
        {
            string ConStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(ConStr);
            conn.Open();
        }

        public List<Promotion> GetPromotion()
        {
            List<Promotion> list = new List<Promotion>();
            string q = $"exec sp_Promotion  @Action='SELECT'";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
               
                int PromotionId = Convert.ToInt32(rdr["PromotionId"]);
                int UserID = Convert.ToInt32(rdr["UserID"]);
                string EmployeeName = rdr["EmployeeName"].ToString();
                string DesignationFrom = rdr["DesignationFrom"].ToString();
                string DesignationTo = rdr["DesignationTo"].ToString();
                DateTime Date = Convert.ToDateTime(rdr["Date"]);

                Promotion p = new Promotion()
                {
                    PromotionId = PromotionId,
                    UserID = UserID,
                    EmployeeName = EmployeeName,
                    DesignationFrom = DesignationFrom,
                    DesignationTo = DesignationTo,
                    Date = Date

                };
                list.Add(p);


            }
            return list;
        }


        public DataTable GetEmployees()
        {
            string q = @"SELECT UserID, FirstName + ' ' + LastName As EmployeeName From dbo.[User] Where RoleId = 10 ";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();

            dt.Load(rdr);
            return dt;
        }


        public void AddPromotion(Promotion p)
        {
            string q = $"exec sp_Promotion @Action='INSERT', @UserID={p.UserID}, @DesignationFrom=N'{p.DesignationFrom.Replace("'", "''")}', @DesignationTo=N'{p.DesignationTo.Replace("'", "''")}', @Date='{p.Date:yyyyMMdd}'";
            SqlCommand cmd = new SqlCommand(q,conn);
            cmd.ExecuteNonQuery();

        }


        public Promotion GetPromotionById(int id)
        {
            Promotion p = new Promotion();

            string q = $"exec sp_Promotion @Action='GETBYID', @PromotionId={id}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int PromotionId = Convert.ToInt32(rdr["PromotionId"]);
                int UserID = Convert.ToInt32(rdr["UserID"]);
                string DesignationFrom = rdr["DesignationFrom"].ToString();
                string EmployeeName = rdr["EmployeeName"].ToString();
                string DesignationTo = rdr["DesignationTo"].ToString();
                DateTime Date = Convert.ToDateTime(rdr["Date"]);

                 p = new Promotion()
                {
                    PromotionId = PromotionId,
                    UserID = UserID,
                    EmployeeName = EmployeeName,
                    DesignationFrom = DesignationFrom,
                    DesignationTo = DesignationTo,
                    Date = Date
                };

                
                
             }
            return p;

        }

        public void UpdatePromotion(Promotion p)
        {
            string q = $"exec sp_Promotion @Action='UPDATE', @PromotionId={p.PromotionId}, @UserID={p.UserID}, @DesignationFrom=N'{p.DesignationFrom.Replace("'", "''")}', @DesignationTo=N'{p.DesignationTo.Replace("'", "''")}', @Date='{p.Date:yyyyMMdd}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
          
        }

        public void DeletePromotion(int PromotionId)
        {
            string q = $"exec sp_Promotion @Action='DELETE', @PromotionId={PromotionId}";

            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.ExecuteNonQuery();
        }
    }
}