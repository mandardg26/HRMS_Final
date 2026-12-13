using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMS.TrainingServices
{

    public class TrainingTypeService : ITrainingTypeService
    {

        SqlConnection conn;

        public TrainingTypeService()
        {
            string con = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(con);
        }

        public bool Delete(int id)
        {
            string q = $"exec sp_DeleteTrainingType '{id}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            conn.Close();

            return result != null && Convert.ToInt32(result) == 1;
        }

        public List<TrainingTypeModel> FetchAll()
        {
            List<TrainingTypeModel> list = new List<TrainingTypeModel>();

            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "dbo.sp_FetchTrainingType", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TrainingTypeModel t = new TrainingTypeModel();

                t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);

                t.TrainingTypeName = dr["TrainingTypeName"].ToString();

                t.Description = HasColumn(dr, "Description")
                    && dr["Description"] != DBNull.Value
                    ? dr["Description"].ToString()
                    : "";

                t.Status = HasColumn(dr, "Status")
                    && dr["Status"] != DBNull.Value
                    ? dr["Status"].ToString()
                    : "";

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

        public bool Save(string name, string description, string status)
        {
            string q = $"exec sp_SaveTrainingType '{name}', '{description}', '{status}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool Update(int id, string name, string description, string status)
        {
            string q = $"exec sp_UpdateTrainingType '{id}', '{name}', '{description}', '{status}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }
    }


}