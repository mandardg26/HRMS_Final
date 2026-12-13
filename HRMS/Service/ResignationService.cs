using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS
{
    public class ResignationService : IResignation
    {
        SqlConnection conn;

        public ResignationService()
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString);
            conn.Open();
        }

        public List<Resignation> GetResignation()
        {
            List<Resignation> list = new List<Resignation>();

            string query = "EXEC sp_Resignation @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Resignation r = new Resignation();

                r.ResignationId = Convert.ToInt32(dr["ResignationId"]);
                r.UserId = Convert.ToInt32(dr["UserID"]);
                r.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                r.EmployeeName = dr["EmployeeName"].ToString();
                r.DepartmentName = dr["DepartmentName"].ToString();
                r.NoticeDate = Convert.ToDateTime(dr["NoticeDate"]);
                r.ResignDate = Convert.ToDateTime(dr["ResignDate"]);
                r.Reason = dr["Reason"].ToString();

                list.Add(r);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public DataTable GetEmployees()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            string query = @"SELECT UserId,
                    FirstName + ' ' + LastName AS EmployeeName
                    FROM dbo.[User]
                    WHERE RoleId = 10
                    AND DepartmentId IS NOT NULL";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();

            dt.Load(dr);

            dr.Close();
            conn.Close();

            return dt;
        }

        public void AddResignation(Resignation r)
        {
            string query = $"SELECT DepartmentId FROM dbo.[User] WHERE UserId={r.UserId} AND RoleId=10";

            SqlCommand cmd = new SqlCommand(query, conn);

            r.DepartmentId = Convert.ToInt32(cmd.ExecuteScalar());

            string reason = r.Reason.Replace("'", "''");

            query = $"EXEC sp_Resignation @Action='INSERT', @UserID={r.UserId}, @DepartmentId={r.DepartmentId}, @NoticeDate='{r.NoticeDate:yyyyMMdd}', @ResignDate='{r.ResignDate:yyyyMMdd}', @Reason=N'{reason}'";

            cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public Resignation GetResignationById(int id)
        {
            Resignation r = new Resignation();

            string query = $"EXEC sp_Resignation @Action='GETBYID', @ResignationId={id}";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                r.ResignationId = Convert.ToInt32(dr["ResignationId"]);
                r.UserId = Convert.ToInt32(dr["UserID"]);
                r.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                r.EmployeeName = dr["EmployeeName"].ToString();
                r.DepartmentName = dr["DepartmentName"].ToString();
                r.NoticeDate = Convert.ToDateTime(dr["NoticeDate"]);
                r.ResignDate = Convert.ToDateTime(dr["ResignDate"]);
                r.Reason = dr["Reason"].ToString();
            }

            dr.Close();

            conn.Close();

            return r;
        }

        public void UpdateResignation(Resignation r)
        {
            string reason = r.Reason.Replace("'", "''");

            string query = $"EXEC sp_Resignation @Action='UPDATE', @ResignationId={r.ResignationId}, @UserID={r.UserId}, @DepartmentId={r.DepartmentId}, @NoticeDate='{r.NoticeDate:yyyyMMdd}', @ResignDate='{r.ResignDate:yyyyMMdd}', @Reason=N'{reason}'";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public void DeleteResignation(int ResignationId)
        {
            string query = $"EXEC sp_Resignation @Action='DELETE', @ResignationId={ResignationId}";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}