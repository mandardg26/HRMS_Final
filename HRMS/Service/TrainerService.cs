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

namespace HRMS.TrainingServices
{


    public class TrainerService : ITrainerService
    {
        SqlConnection conn;

        public TrainerService()
        {
            string con = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(con);
        }


        public bool Delete(int trainerId)
        {
            string q = $"exec sp_DeleteTrainer '{trainerId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public List<TrainerModel> fetchAll()
        {
            List<TrainerModel> list = new List<TrainerModel>();

            conn.Open();

            SqlCommand cmd = new SqlCommand("dbo.sp_FetchTrainer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TrainerModel t = new TrainerModel();

                t.TrainerId = Convert.ToInt32(dr["TrainerId"]);
                t.FirstName = dr["FirstName"].ToString();
                t.LastName = dr["LastName"].ToString();
                t.Role = dr["Role"].ToString();
                t.Email = dr["Email"].ToString();
                t.Phone = dr["Phone"].ToString();
                t.Description = dr["Description"].ToString();
                t.Status = dr["Status"].ToString();
                if (HasColumn(dr, "ProfilePicture"))
                {
                    t.ProfilePicture = dr["ProfilePicture"] == DBNull.Value
                        ? ""
                        : dr["ProfilePicture"].ToString();
                }
                else
                {
                    t.ProfilePicture = "";
                }

                list.Add(t);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        private bool HasColumn(SqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Save(TrainerModel t)
        {
            string q = $"exec sp_SaveTrainer '{t.FirstName}', '{t.LastName}', '{t.Role}', '{t.Email}', '{t.Phone}', '{t.Description}', '{t.Status}', '{t.ProfilePicture}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool Update(TrainerModel t)
        {
            string q = $"exec sp_UpdateTrainer '{t.TrainerId}', '{t.FirstName}', '{t.LastName}', '{t.Role}', '{t.Email}', '{t.Phone}', '{t.Description}', '{t.Status}', '{t.ProfilePicture}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;

        }
    }
}