using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Xml.Linq;

namespace HRMS.TicketServices
{
    public class TicketService : ITicketService
    {

        string conStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
        public int AddAttachment(int ticketId, string fileName, string filePath, int employeeId)
        {
            string query = $@"
                EXEC sp_AddTicketAttachment
                {ticketId},
                '{fileName.Replace("'", "''")}',
                '{filePath.Replace("'", "''")}',
                {employeeId}";

            return ExecuteQuery(query);
        }

        public int AddComment(int ticketId, string comment, int employeeId)
        {
            string query = $@"
                EXEC sp_AddTicketComment
                {ticketId},
                {employeeId},
                '{comment.Replace("'", "''")}'";

            return ExecuteQuery(query);
        }

        public int Assign(int ticketId, int assignedTo, int managerId, string comment)
        {
            string c = string.IsNullOrWhiteSpace(comment)
                ? "NULL" : $"'{comment.Replace("'", "''")}'";

            string query = $@"
                EXEC sp_AssignTicket
                {ticketId},
                {managerId},
                {assignedTo},
                {c}";

            return ExecuteQuery(query);
        }


        public int StartWork(int ticketId, int employeeId)
        {
            string query = $"EXEC sp_StartWork {ticketId}, {employeeId}";

            return ExecuteQuery(query);
        }



        public int Create(string title, string category, string subject, string description, string priority, string visibility, int userId)
        {
            int employeeId = GetEmployeeId(userId);

            if (employeeId <= 0)
                throw new Exception("Employee mapping not found.");

            string query = $@"
                EXEC sp_RaiseTicket
                '{title.Replace("'", "''")}',
                '{category.Replace("'", "''")}',
                '{subject.Replace("'", "''")}',
                '{description.Replace("'", "''")}',
                '{priority.Replace("'", "''")}',
                '{visibility.Replace("'", "''")}',
                {employeeId}";

            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            finally
            {
                con.Close();
            }
        }

        public int Delete(int ticketId)
        {
            string query = $"EXEC sp_DeleteTicket {ticketId}";

            return ExecuteQuery(query);
        }



        public DataTable FetchAll(string priority, string status, string sort, int? employeeId = null)
        {
            string p = string.IsNullOrEmpty(priority) ? "All" : priority;
            string s = string.IsNullOrEmpty(status) ? "All" : status;
            string so = string.IsNullOrEmpty(sort) ? "Newest" : sort;

            string query = $@"
        EXEC dbo.sp_GetTicketList
            '{p.Replace("'", "''")}',
            '{s.Replace("'", "''")}',
            '{so.Replace("'", "''")}',
            {employeeId?.ToString() ?? "NULL"}";

            return GetData(query);
        }



        public DataTable FetchById(int ticketId)
        {
            string query = $"EXEC sp_FetchTicketById {ticketId}";

            return GetData(query);
        }

        public DataTable FetchMyRaisedTickets(int employeeId, string priority, string status, string sort)
        {
            string p = string.IsNullOrEmpty(priority) ? "NULL" : $"'{priority.Replace("'", "''")}'";
            string s = string.IsNullOrEmpty(status) ? "NULL" : $"'{status.Replace("'", "''")}'";
            string so = string.IsNullOrEmpty(sort) ? "'Newest'" : $"'{sort.Replace("'", "''")}'";

            string query = $"EXEC sp_GetMyRaisedTickets {employeeId}, {p}, {s}, {so}";

            return GetData(query);
        }

        public DataTable FetchMyRaisedTicketSummary(int employeeId)
        {
            string query = $"EXEC sp_GetMyRaisedTicketSummary {employeeId}";

            return GetData(query);
        }

        public DataTable FetchSummary(int? employeeId = null)
        {

            string query = $"EXEC sp_GetTicketSummary {employeeId?.ToString() ?? "NULL"}";

            return GetData(query);
        }


        public List<Employee> FetchUsers()
        {
            List<Employee> users = new List<Employee>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                string query = @"
            SELECT DISTINCT
                e.EmployeeId,
                m.UserId,
                e.EmployeeName,
                e.Email
            FROM dbo.UserEmployeeMap m
            INNER JOIN dbo.Employees e
                ON e.EmployeeId = m.EmployeeId
            INNER JOIN dbo.[User] u
                ON u.UserId = m.UserId
            ORDER BY e.EmployeeName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Employee emp = new Employee();

                            emp.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                            emp.UserId = Convert.ToInt32(dr["UserId"]);
                            emp.EmployeeName = dr["EmployeeName"].ToString();
                            emp.Email = dr["Email"].ToString();

                            users.Add(emp);
                        }
                    }
                }
            }

            return users;
        }


        public int GetEmployeeId(int userId)
        {
            string query = $"SELECT EmployeeId FROM dbo.UserEmployeeMap WHERE UserId = {userId}";

            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt32(result);
            }
            finally
            {
                con.Close();
            }
        }

        public int Reopen(int ticketId, int employeeId, string remarks)
        {
            string query = $@"
                EXEC sp_ReopenTicket
                {ticketId},
                {employeeId},
                '{remarks.Replace("'", "''")}'";

            return ExecuteQuery(query);
        }

        public int Resolve(int ticketId, int employeeId, string solution, string notes)
        {
            string n = string.IsNullOrWhiteSpace(notes)
                ? "NULL" : $"'{notes.Replace("'", "''")}'";

            string query = $@"
                EXEC sp_ResolveTicket
                {ticketId},
                {employeeId},
                '{solution.Replace("'", "''")}',
                {n}";

            return ExecuteQuery(query);
        }


        public int Close(int ticketId, int employeeId, string remarks)
        {
            string query = $@"
                EXEC sp_CloseTicket
                {ticketId},
                {employeeId},
                '{remarks.Replace("'", "''")}'";

            return ExecuteQuery(query);
        }


        public int Update(int ticketId, string title, string category, string subject, string description, string priority, string visibility)
        {
            string query = $@"
                EXEC sp_UpdateTicket
                {ticketId},
                '{title.Replace("'", "''")}',
                '{category.Replace("'", "''")}',
                '{subject.Replace("'", "''")}',
                '{description.Replace("'", "''")}',
                '{priority.Replace("'", "''")}',
                '{visibility.Replace("'", "''")}'";

            return ExecuteQuery(query);
        }

        private DataTable GetData(string query)
        {
            DataTable dt = new DataTable();

            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            try
            {
                da.Fill(dt);
            }
            finally
            {
                con.Close();
                da.Dispose();
                cmd.Dispose();
                con.Dispose();
            }

            return dt;
        }


        private int ExecuteQuery(string query)
        {
            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();

                return cmd.ExecuteNonQuery();
            }
            finally
            {
                con.Close();
                cmd.Dispose();
                con.Dispose();
            }
        }
    }
}