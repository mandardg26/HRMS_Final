using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace HRMS.EventServices
{
    public class EventService : IEventService
    {
        SqlConnection conn;

        public EventService()
        {
            string con = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(con);
        }



        public bool AddEvent(string title, DateTime eventDate, int eventTypeId)
        {
            string q = $"exec sp_saveEvent '{title}', '{eventDate:yyyy-MM-dd}', '{eventTypeId}', 'Active'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public List<EventItem> FetchEvents()
        {
            List<EventItem> list = new List<EventItem>();

            conn.Open();

            string q = "exec sp_FetchEvent";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                EventItem e = new EventItem();

                e.Title = dr["Title"].ToString();
                e.Date = dr["EventDate"].ToString();
                e.Type = dr["EventTypeName"].ToString();
                e.Color = dr["Color"].ToString();

                list.Add(e);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public List<EventTypeItem> FetchEventTypes()
        {
            List<EventTypeItem> list = new List<EventTypeItem>();

            conn.Open();

            string q = "exec sp_fetchEventtype";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                EventTypeItem e = new EventTypeItem();

                e.Id = Convert.ToInt32(dr["Id"]);
                e.Name = dr["Name"].ToString();

                list.Add(e);
            }

            dr.Close();
            conn.Close();

            return list;
        }
    }

}