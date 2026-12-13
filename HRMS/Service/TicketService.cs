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

        SqlConnection conn;

        public TicketService()
        {
            string con = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(con);
        }

        public DataTable FetchSummary(int? employeeId = null)
        {
            DataTable dt = new DataTable();

            string q = "exec sp_GetTicketSummary '" + employeeId + "'";

            SqlDataAdapter da = new SqlDataAdapter(q, conn);
            da.Fill(dt);

            return dt;
        }



        public DataTable FetchAll(string priority, string status, string sort, int? employeeId = null)
        {
            DataTable dt = new DataTable();

            string empId = employeeId.HasValue
                ? employeeId.Value.ToString()
                : "NULL";

            string q = "exec sp_GetTicketList '" + priority + "', '" +
                       status + "', '" + sort + "', " + empId;

            SqlDataAdapter da = new SqlDataAdapter(q, conn);
            da.Fill(dt);

            return dt;
        }



        public DataTable FetchById(int ticketId)
        {
            DataTable dt = new DataTable();

            string q = $"exec sp_FetchTicketById '{ticketId}'";

            SqlDataAdapter da = new SqlDataAdapter(q, conn);
            da.Fill(dt);

            return dt;
        }
        public int AddAttachment(int ticketId, string fileName, string filePath, int employeeId)
        {
            string q = $"exec sp_AddTicketAttachment '{ticketId}', '{fileName}', '{filePath}', '{employeeId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int AddComment(int ticketId, string comment, int employeeId)
        {
            string q = $"exec sp_AddTicketComment '{ticketId}', '{employeeId}', '{comment}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int Assign(int ticketId, int assignedTo, int managerId, string comment)
        {
            string q = $"exec sp_AssignTicket '{ticketId}', '{managerId}', '{assignedTo}', '{comment}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int Close(int ticketId, int employeeId, string remarks)
        {
            string q = $"exec sp_CloseTicket '{ticketId}', '{employeeId}', '{remarks}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int Create(string title, string category, string subject, string description, string priority, string visibility, int employeeId)
        {
            string q = $"exec sp_RaiseTicket '{title}', '{category}', '{subject}', '{description}', '{priority}', '{visibility}', '{employeeId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int ticketId = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return ticketId;

        }

        public int Reopen(int ticketId, int employeeId, string remarks)
        {
            string q = $"exec sp_ReopenTicket '{ticketId}', '{employeeId}', '{remarks}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int Resolve(int ticketId, int employeeId, string solution, string notes)
        {
            string q = $"exec sp_ResolveTicket '{ticketId}', '{employeeId}', '{solution}', '{notes}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int StartWork(int ticketId, int employeeId)
        {
            string q = $"exec sp_StartWork '{ticketId}', '{employeeId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public List<Employee> FetchUsers()
        {
            List<Employee> list = new List<Employee>();

            conn.Open();

            SqlCommand cmd = new SqlCommand("exec sp_FetchTicketUsers", conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee u = new Employee();

                u.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                u.EmployeeName = dr["EmployeeName"].ToString();

                list.Add(u);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public int Update(int ticketId, string title, string category, string subject, string description, string priority, string visibility)
        {
            string q = $"exec sp_UpdateTicket '{ticketId}', '{title}', " +
              $"'{category}', '{subject}', '{description}', " +
              $"'{priority}', '{visibility}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int Delete(int ticketId)
        {
            string q = $"exec sp_DeleteTicket '{ticketId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }
    }
}