using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Models;

namespace HRMS.Repositories
{
    public static class DbHelper
    {
        public static SqlConnection CreateConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["dbconn"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                throw new InvalidOperationException("Connection string 'dbconn' was not found in Web.config.");
            }
            return new SqlConnection(connStr);
        }

        public static SqlCommand CreateStoredProcCommand(SqlConnection conn, string procName)
        {
            return new SqlCommand(procName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
        }

        public static void AddParam(SqlCommand cmd, string name, object value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public static void AddDateParam(SqlCommand cmd, string name, DateTime? value)
        {
            var param = new SqlParameter(name, SqlDbType.Date)
            {
                Value = value.HasValue ? (object)value.Value.Date : DBNull.Value
            };
            cmd.Parameters.Add(param);
        }

        public static void AddDecimalParam(SqlCommand cmd, string name, decimal? value, byte precision = 18, byte scale = 2)
        {
            var param = new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = precision,
                Scale = scale,
                Value = value.HasValue ? (object)value.Value : DBNull.Value
            };
            cmd.Parameters.Add(param);
        }

        public static int GetInt(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? 0 : Convert.ToInt32(r.GetValue(ord));
        }

        public static int? GetNullableInt(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? (int?)null : Convert.ToInt32(r.GetValue(ord));
        }

        public static string GetString(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? null : Convert.ToString(r.GetValue(ord));
        }

        public static DateTime? GetNullableDateTime(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? (DateTime?)null : Convert.ToDateTime(r.GetValue(ord));
        }

        public static double? GetNullableDouble(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? (double?)null : Convert.ToDouble(r.GetValue(ord));
        }

        public static decimal GetDecimal(IDataRecord r, string col)
        {
            int ord = r.GetOrdinal(col);
            return r.IsDBNull(ord) ? 0m : Convert.ToDecimal(r.GetValue(ord));
        }

        public static List<ProjectMember> ReadMemberList(SqlDataReader r, bool hasProjectId, bool hasTaskId)
        {
            var list = new List<ProjectMember>();
            while (r.Read())
            {
                list.Add(new ProjectMember
                {
                    ProjectId = hasProjectId ? GetInt(r, "ProjectId") : 0,
                    TaskId = hasTaskId ? GetInt(r, "TaskId") : 0,
                    UserId = GetInt(r, "UserId"),
                    FirstName = GetString(r, "FirstName"),
                    LastName = GetString(r, "LastName"),
                    FullName = GetString(r, "FullName"),
                    ProfilePicture = GetString(r, "ProfilePicture")
                });
            }
            return list;
        }
    }
}
