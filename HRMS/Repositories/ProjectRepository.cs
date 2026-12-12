using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        public List<Project> GetAllProjects(string search, string priority, string status, string sortBy, string sortOrder, int pageNumber, int pageSize, out int totalRecords)
        {
            var list = new List<Project>();
            totalRecords = 0;

            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getAllProjects"))
            {
                DbHelper.AddParam(cmd, "@Search", string.IsNullOrWhiteSpace(search) ? null : search.Trim());
                DbHelper.AddParam(cmd, "@Priority", string.IsNullOrWhiteSpace(priority) ? null : priority.Trim());
                DbHelper.AddParam(cmd, "@Status", string.IsNullOrWhiteSpace(status) ? null : status.Trim());
                DbHelper.AddParam(cmd, "@SortBy", string.IsNullOrWhiteSpace(sortBy) ? "ProjectId" : sortBy.Trim());
                DbHelper.AddParam(cmd, "@SortOrder", string.IsNullOrWhiteSpace(sortOrder) ? "ASC" : sortOrder.Trim());
                DbHelper.AddParam(cmd, "@PageNumber", pageNumber < 1 ? 1 : pageNumber);
                DbHelper.AddParam(cmd, "@PageSize", pageSize < 1 ? int.MaxValue : pageSize);

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var project = MapProject(r);
                        project.TeamCount = DbHelper.GetInt(r, "TeamCount");
                        project.TotalRecords = DbHelper.GetInt(r, "TotalRecords");
                        totalRecords = project.TotalRecords;
                        list.Add(project);
                    }
                }
            }

            return list;
        }

        public Project GetProjectById(int projectId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getProjectById"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return MapProject(r);
                    }
                }
            }
            return null;
        }

        public int InsertProject(Project project, string memberIds)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_insertProject"))
            {
                AddProjectParams(cmd, project, memberIds);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        public void UpdateProject(Project project, string memberIds)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_updateProject"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", project.ProjectId);
                AddProjectParams(cmd, project, memberIds);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProject(int projectId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_deleteProject"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProjectStatus(int projectId, string status)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_updateProjectStatus"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@Status", status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProjectMember> GetProjectMembers(int projectId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getProjectMembers"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return DbHelper.ReadMemberList(r, hasProjectId: false, hasTaskId: false);
                }
            }
        }

        public List<ProjectMember> GetAllProjectMembers()
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getAllProjectMembers"))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return DbHelper.ReadMemberList(r, hasProjectId: true, hasTaskId: false);
                }
            }
        }

        public void AddProjectMember(int projectId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_addProjectMember"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveProjectMember(int projectId, int userId)
        {
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_removeProjectMember"))
            {
                DbHelper.AddParam(cmd, "@ProjectId", projectId);
                DbHelper.AddParam(cmd, "@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProjectLookup> GetProjectDropdown(string search, string status)
        {
            var list = new List<ProjectLookup>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getProjectDropdown"))
            {
                DbHelper.AddParam(cmd, "@Search", string.IsNullOrWhiteSpace(search) ? null : search.Trim());
                DbHelper.AddParam(cmd, "@Status", string.IsNullOrWhiteSpace(status) ? null : status.Trim());
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ProjectLookup
                        {
                            ProjectId = DbHelper.GetInt(r, "ProjectId"),
                            ProjectName = DbHelper.GetString(r, "ProjectName")
                        });
                    }
                }
            }
            return list;
        }

        public List<UserLookup> GetUserDropdown()
        {
            var list = new List<UserLookup>();
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = DbHelper.CreateStoredProcCommand(conn, "sp_getUserDropdown"))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new UserLookup
                        {
                            UserId = DbHelper.GetInt(r, "UserId"),
                            FirstName = DbHelper.GetString(r, "FirstName"),
                            LastName = DbHelper.GetString(r, "LastName"),
                            FullName = DbHelper.GetString(r, "FullName"),
                            ProfilePicture = DbHelper.GetString(r, "ProfilePicture")
                        });
                    }
                }
            }
            return list;
        }

        private static void AddProjectParams(SqlCommand cmd, Project project, string memberIds)
        {
            DbHelper.AddParam(cmd, "@ProjectName", project.ProjectName);
            DbHelper.AddParam(cmd, "@ClientName", project.ClientName);
            DbHelper.AddParam(cmd, "@Description", project.Description);
            DbHelper.AddParam(cmd, "@StartDate", project.StartDate);
            DbHelper.AddParam(cmd, "@EndDate", project.EndDate);
            DbHelper.AddParam(cmd, "@Priority", project.Priority);
            DbHelper.AddDecimalParam(cmd, "@ProjectValue", project.ProjectValue.HasValue ? (decimal?)Convert.ToDecimal(project.ProjectValue.Value) : null);
            DbHelper.AddParam(cmd, "@PriceType", project.PriceType);
            DbHelper.AddParam(cmd, "@FilePath", project.FilePath);
            DbHelper.AddParam(cmd, "@LogoPath", project.LogoPath);
            DbHelper.AddParam(cmd, "@Status", project.Status);
            DbHelper.AddParam(cmd, "@ManagerName", project.ManagerName);
            DbHelper.AddParam(cmd, "@MemberIds", memberIds);
        }

        private static Project MapProject(SqlDataReader r)
        {
            return new Project
            {
                ProjectId = DbHelper.GetInt(r, "ProjectId"),
                ProjectName = DbHelper.GetString(r, "ProjectName"),
                ClientName = DbHelper.GetString(r, "ClientName"),
                Description = DbHelper.GetString(r, "Description"),
                StartDate = DbHelper.GetNullableDateTime(r, "StartDate"),
                EndDate = DbHelper.GetNullableDateTime(r, "EndDate"),
                Priority = DbHelper.GetString(r, "Priority"),
                ProjectValue = DbHelper.GetNullableDouble(r, "ProjectValue"),
                PriceType = DbHelper.GetString(r, "PriceType"),
                FilePath = DbHelper.GetString(r, "FilePath"),
                LogoPath = DbHelper.GetString(r, "LogoPath"),
                Status = DbHelper.GetString(r, "Status"),
                ManagerName = DbHelper.GetString(r, "ManagerName")
            };
        }
    }
}
