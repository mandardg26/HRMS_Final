using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        public List<ProjectTask> GetTasksByProject(int projectId, string priority, string status)
        {
            var list = new List<ProjectTask>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTasksByProject"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@Priority", string.IsNullOrWhiteSpace(priority) ? null : priority.Trim());
                DbHelper.AddParam(cmd, "@Status", string.IsNullOrWhiteSpace(status) ? null : status.Trim());

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(MapTask(r, includeProjectName: false));
                    }
                }
            }
            return list;
        }

        public ProjectTask GetTaskById(int taskId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTaskById"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return MapTask(r, includeProjectName: true);
                    }
                }
            }
            return null;
        }

        public int InsertTask(ProjectTask task, string memberIds)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_insertTask"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", task.ProjectId);
                DbHelper.AddParam(cmd, "@Title", task.Title);
                DbHelper.AddParam(cmd, "@Description", task.Description);
                DbHelper.AddParam(cmd, "@Status", task.Status);
                DbHelper.AddParam(cmd, "@Priority", task.Priority);
                DbHelper.AddParam(cmd, "@FilePath", task.FilePath);
                DbHelper.AddParam(cmd, "@Deadline", task.Deadline);
                DbHelper.AddDecimalParam(cmd, "@Percentage", task.Percentage, 5, 2);
                DbHelper.AddParam(cmd, "@MemberIds", memberIds);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        public void UpdateTask(ProjectTask task, string memberIds)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_updateTask"))
            {
                DbHelper.AddParam(cmd, "@TaskId", task.TaskId);
                DbHelper.AddParam(cmd, "@ProjectId", task.ProjectId);
                DbHelper.AddParam(cmd, "@Title", task.Title);
                DbHelper.AddParam(cmd, "@Description", task.Description);
                DbHelper.AddParam(cmd, "@Status", task.Status);
                DbHelper.AddParam(cmd, "@Priority", task.Priority);
                DbHelper.AddParam(cmd, "@FilePath", task.FilePath);
                DbHelper.AddParam(cmd, "@Deadline", task.Deadline);
                DbHelper.AddDecimalParam(cmd, "@Percentage", task.Percentage, 5, 2);
                DbHelper.AddParam(cmd, "@MemberIds", memberIds);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTask(int taskId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_deleteTask"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTaskStatus(int taskId, string status)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_updateTaskStatus"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                DbHelper.AddParam(cmd, "@Status", status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTaskProgress(int taskId, decimal percentage)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_updateTaskProgress"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                DbHelper.AddDecimalParam(cmd, "@Percentage", percentage, 5, 2);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProjectMember> GetTaskMembers(int taskId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTaskMembers"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return DbHelper.ReadMemberList(r, hasProjectId: false, hasTaskId: false);
                }
            }
        }

        public List<ProjectMember> GetTaskMembersByProject(int projectId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getTaskMembersByProject"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return DbHelper.ReadMemberList(r, hasProjectId: false, hasTaskId: true);
                }
            }
        }

        public void AddTaskMember(int taskId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_addTaskMember"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                DbHelper.AddParam(cmd, "@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveTaskMember(int taskId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_removeTaskMember"))
            {
                DbHelper.AddParam(cmd, "@TaskId", taskId);
                DbHelper.AddParam(cmd, "@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProjectSummary> GetProjectTaskSummary(string priority, DateTime? dueDate, string status)
        {
            var list = new List<ProjectSummary>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getProjectTaskSummary"))
            {
                DbHelper.AddParam(cmd, "@Priority", string.IsNullOrWhiteSpace(priority) ? null : priority.Trim());
                DbHelper.AddDateParam(cmd, "@DueDate", dueDate);
                DbHelper.AddParam(cmd, "@Status", string.IsNullOrWhiteSpace(status) ? null : status.Trim());

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ProjectSummary
                        {
                            ProjectId = DbHelper.GetInt(r, "ProjectId"),
                            ProjectName = DbHelper.GetString(r, "ProjectName"),
                            LogoPath = DbHelper.GetString(r, "LogoPath"),
                            Priority = DbHelper.GetString(r, "Priority"),
                            Status = DbHelper.GetString(r, "Status"),
                            Deadline = DbHelper.GetNullableDateTime(r, "Deadline"),
                            ProjectValue = DbHelper.GetNullableDouble(r, "ProjectValue"),
                            PriceType = DbHelper.GetString(r, "PriceType"),
                            TotalTasks = DbHelper.GetInt(r, "TotalTasks"),
                            CompletedTasks = DbHelper.GetInt(r, "CompletedTasks"),
                            PercentCompleted = DbHelper.GetInt(r, "PercentCompleted"),
                            TotalHours = DbHelper.GetInt(r, "TotalHours")
                        });
                    }
                }
            }
            return list;
        }

        public List<ProjectTask> GetAllTasksWithProject(string priority, DateTime? dueDate)
        {
            var list = new List<ProjectTask>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getAllTasksWithProject"))
            {
                DbHelper.AddParam(cmd, "@Priority", string.IsNullOrWhiteSpace(priority) ? null : priority.Trim());
                DbHelper.AddDateParam(cmd, "@DueDate", dueDate);

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ProjectTask
                        {
                            TaskId = DbHelper.GetInt(r, "TaskId"),
                            ProjectId = DbHelper.GetInt(r, "ProjectId"),
                            ProjectName = DbHelper.GetString(r, "ProjectName"),
                            Title = DbHelper.GetString(r, "Title"),
                            Status = DbHelper.GetString(r, "Status"),
                            Priority = DbHelper.GetString(r, "Priority"),
                            Deadline = DbHelper.GetNullableDateTime(r, "Deadline"),
                            Percentage = DbHelper.GetDecimal(r, "Percentage")
                        });
                    }
                }
            }
            return list;
        }

        private static ProjectTask MapTask(SqlDataReader r, bool includeProjectName)
        {
            return new ProjectTask
            {
                TaskId = DbHelper.GetInt(r, "TaskId"),
                ProjectId = DbHelper.GetInt(r, "ProjectId"),
                ProjectName = includeProjectName ? DbHelper.GetString(r, "ProjectName") : null,
                Title = DbHelper.GetString(r, "Title"),
                Description = DbHelper.GetString(r, "Description"),
                Status = DbHelper.GetString(r, "Status"),
                Priority = DbHelper.GetString(r, "Priority"),
                FilePath = DbHelper.GetString(r, "FilePath"),
                Deadline = DbHelper.GetNullableDateTime(r, "Deadline"),
                Percentage = DbHelper.GetDecimal(r, "Percentage")
            };
        }
    }
}
