using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.EventServices
{
    public class EventTypeRow
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }

    public class EventTypeService
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

        public List<EventTypeRow> GetAll()
        {
            var list = new List<EventTypeRow>();

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_fetchEventtype", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new EventTypeRow
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = Convert.ToString(dr["Name"]),
                            Color = Convert.ToString(dr["Color"])
                        });
                    }
                }
            }
            return list;
        }


        public bool Add(string name, string color)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_insertEventtype", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = name;
                cmd.Parameters.Add("@Color", SqlDbType.NVarChar, 7).Value = color;
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && Convert.ToInt32(result) == 1;
            }
        }

        
        public bool Delete(int id)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_deleteEventtype", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && Convert.ToInt32(result) == 1;
            }
        }
    }
}