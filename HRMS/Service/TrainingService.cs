using DocumentFormat.OpenXml.EMMA;
using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace HRMS.TrainingServices
{


    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class TrainingService : ITrainingService
    {
        SqlConnection conn;

        public TrainingService()
        {
            string con = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(con);
        }


        public bool Delete(int trainingId)
        {
            string q = $"exec sp_deleteTraining '{trainingId}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            object result = cmd.ExecuteScalar();

            conn.Close();

            return result != null && Convert.ToInt32(result) == 1;
        }

        public List<TrainingModel> FetchAll()
        {
            List<TrainingModel> list = new List<TrainingModel>();

            conn.Open();

            try
            {
                string q = "exec sp_FetchTraining";

                SqlCommand cmd = new SqlCommand(q, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    TrainingModel t = new TrainingModel();

                    t.TrainingId = Convert.ToInt32(dr["TrainingId"]);
                    t.TrainerId = Convert.ToInt32(dr["TrainerId"]);
                    t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                    t.UserId = Convert.ToInt32(dr["UserId"]);

                    t.TrainerName = dr["TrainerName"].ToString();
                    t.TrainingTypeName = dr["TrainingTypeName"].ToString();


                    if (HasColumn(dr, "EmployeeName"))
                    {
                        t.EmployeeName = dr["EmployeeName"].ToString();
                    }
                    else
                    {
                        t.EmployeeName = "";
                    }

                    t.TrainingCost = Convert.ToDecimal(dr["TrainingCost"]);
                    t.Description = dr["Description"].ToString();
                    t.Status = dr["Status"].ToString();

                    t.StartDate = Convert.ToDateTime(dr["StartDate"])
                        .ToString("yyyy-MM-dd");

                    t.EndDate = Convert.ToDateTime(dr["EndDate"])
                        .ToString("yyyy-MM-dd");

                    t.CreatedAt = HasColumn(dr, "CreatedAt")
                        ? dr["CreatedAt"].ToString() : "";

                    t.CreatedBy = HasColumn(dr, "CreatedBy")
                        ? dr["CreatedBy"].ToString() : "";

                    t.ModifiedAt = HasColumn(dr, "ModifiedAt")
                        ? dr["ModifiedAt"].ToString() : "";

                    t.ModifiedBy = HasColumn(dr, "ModifiedBy")
                        ? dr["ModifiedBy"].ToString() : "";

                    list.Add(t);
                }

                dr.Close();
            }
            finally
            {
                conn.Close();
            }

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

        public TrainingModel FetchById(int trainingId)
        {
            conn.Open();

            string q = $"exec sp_getTrainingById '{trainingId}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            TrainingModel t = null;

            if (dr.Read())
            {
                t = new TrainingModel();

                t.TrainingId = Convert.ToInt32(dr["TrainingId"]);
                t.TrainerId = Convert.ToInt32(dr["TrainerId"]);
                t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                t.UserId = Convert.ToInt32(dr["UserId"]);

                t.TrainingCost = Convert.ToDecimal(dr["TrainingCost"]);
                t.Description = dr["Description"].ToString();
                t.Status = dr["Status"].ToString();

                t.StartDate = Convert.ToDateTime(dr["StartDate"]).ToString("yyyy-MM-dd");
                t.EndDate = Convert.ToDateTime(dr["EndDate"]).ToString("yyyy-MM-dd");
            }

            dr.Close();
            conn.Close();

            return t;
        }

        public List<LookupItem> FetchTrainers()
        {
            List<LookupItem> list = new List<LookupItem>();

            conn.Open();

            string q = "exec sp_fetchTrainerList";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                LookupItem item = new LookupItem();

                item.Id = Convert.ToInt32(dr["TrainerId"]);
                item.Name = dr["TrainerName"].ToString();

                list.Add(item);
            }

            dr.Close();
            conn.Close();

            return list;

        }

        public List<LookupItem> FetchTrainingTypes()
        {
            List<LookupItem> list = new List<LookupItem>();

            conn.Open();

            string q = "exec sp_fetchTrainingTypeList";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                LookupItem item = new LookupItem();

                item.Id = Convert.ToInt32(dr["TrainingTypeId"]);
                item.Name = dr["TrainingTypeName"].ToString();

                list.Add(item);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public bool Save(TrainingModel t, string createdBy)
        {
            string q = $"exec sp_saveTraining {t.TrainerId}, {t.TrainingTypeId}, {t.UserId}, {t.TrainingCost.ToString(CultureInfo.InvariantCulture)}, '{t.Description}', '{t.Status}', '{t.StartDate}', '{t.EndDate}', '{createdBy}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool Update(TrainingModel t, string modifiedBy)
        {
            string q = $"exec sp_updateTraining {t.TrainingId}, {t.TrainerId}, {t.TrainingTypeId}, {t.UserId}, {t.TrainingCost.ToString(CultureInfo.InvariantCulture)}, '{t.Description}', '{t.Status}', '{t.StartDate}', '{t.EndDate}', '{modifiedBy}'";

            conn.Open();

            SqlCommand cmd = new SqlCommand(q, conn);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public List<LookupItem> FetchEmployees()
        {
            List<LookupItem> list = new List<LookupItem>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "sp_fetchEmployeeList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            LookupItem item = new LookupItem();

                            item.Id = Convert.ToInt32(dr["UserId"]);
                            item.Name = dr["EmployeeName"].ToString();

                            list.Add(item);
                        }
                    }
                }
            }

            return list;
        }
    }
}