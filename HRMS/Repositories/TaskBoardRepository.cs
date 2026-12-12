using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Repositories
{
    public class TaskBoardRepository : ITaskBoardRepository
    {
        public List<TaskBoardItem> GetTaskBoardByProject(int projectId, string priority, string status)
        {
            var list = new List<TaskBoardItem>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTaskBoardByProject"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@Priority", string.IsNullOrWhiteSpace(priority) ? null : priority.Trim());
                DbHelper.AddParam(cmd, "@Status", string.IsNullOrWhiteSpace(status) ? null : status.Trim());

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new TaskBoardItem
                        {
                            TaskId = DbHelper.GetInt(r, "TaskId"),
                            ProjectId = DbHelper.GetInt(r, "ProjectId"),
                            Title = DbHelper.GetString(r, "Title"),
                            Description = DbHelper.GetString(r, "Description"),
                            Status = DbHelper.GetString(r, "Status"),
                            Priority = DbHelper.GetString(r, "Priority"),
                            FilePath = DbHelper.GetString(r, "FilePath"),
                            Deadline = DbHelper.GetNullableDateTime(r, "Deadline"),
                            TaskBoardId = DbHelper.GetNullableInt(r, "TaskBoardId"),
                            Percentage = DbHelper.GetDecimal(r, "Percentage"),
                            DueDate = DbHelper.GetNullableDateTime(r, "DueDate")
                        });
                    }
                }
            }
            return list;
        }

        public TaskBoardCounts GetTaskBoardCounts(int projectId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTaskBoardCounts"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new TaskBoardCounts
                        {
                            TotalTasks = DbHelper.GetInt(r, "TotalTasks"),
                            PendingTasks = DbHelper.GetInt(r, "PendingTasks"),
                            InprogressTasks = DbHelper.GetInt(r, "InprogressTasks"),
                            OnholdTasks = DbHelper.GetInt(r, "OnholdTasks"),
                            CompletedTasks = DbHelper.GetInt(r, "CompletedTasks")
                        };
                    }
                }
            }
            return new TaskBoardCounts();
        }

        public int InsertTaskBoard(int projectId, int taskId, decimal percentage, DateTime? dueDate)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_insertTaskBoard"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                DbHelper.AddDecimalParam(cmd, "@Percentage", percentage, 5, 2);
                DbHelper.AddParam(cmd, "@DueDate", dueDate);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }
    }
}
