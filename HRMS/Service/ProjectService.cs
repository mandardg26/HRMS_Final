using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Repositories;

namespace HRMS.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepo;

        public ProjectService() : this(new ProjectRepository())
        {
        }

        public ProjectService(IProjectRepository projectRepo)
        {
            _projectRepo = projectRepo ?? throw new ArgumentNullException(nameof(projectRepo));
        }

        public List<Project> GetAllProjects(string search, string priority, string status, string sortBy, string sortOrder, int pageNumber, int pageSize, out int totalRecords)
        {
            return _projectRepo.GetAllProjects(search, priority, status, sortBy, sortOrder, pageNumber, pageSize, out totalRecords);
        }

        public Project GetProjectById(int projectId)
        {
            if (projectId <= 0)
            {
                return null;
            }
            return _projectRepo.GetProjectById(projectId);
        }

        public ServiceResult<int> CreateProject(Project project, string memberIds, HttpPostedFile logoFile, HttpPostedFile attachmentFile, string uploadPhysicalRoot)
        {
            string validationError = ValidateProject(project);
            if (validationError != null)
            {
                return ServiceResult<int>.Fail(validationError);
            }

            string uploadError;
            string savedLogo = ProjectModuleHelper.SaveUploadedFile(logoFile, uploadPhysicalRoot, true, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult<int>.Fail(uploadError);
            }

            string savedAttachment = ProjectModuleHelper.SaveUploadedFile(attachmentFile, uploadPhysicalRoot, false, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult<int>.Fail(uploadError);
            }

            NormalizeForPersistence(project, isCreate: true, savedLogo: savedLogo, savedAttachment: savedAttachment);

            try
            {
                int newId = _projectRepo.InsertProject(project, memberIds);
                return ServiceResult<int>.Ok(newId, "Project added successfully.");
            }
            catch (SqlException ex)
            {
                return ServiceResult<int>.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to create project. Please verify your inputs and try again."));
            }
        }

        public ServiceResult UpdateProject(Project project, string memberIds, HttpPostedFile logoFile, HttpPostedFile attachmentFile, string uploadPhysicalRoot)
        {
            // TODO: Restrict project edit by role if team policy changes.
            if (project == null || project.ProjectId <= 0)
            {
                return ServiceResult.Fail("Invalid project selected for update.");
            }

            string validationError = ValidateProject(project);
            if (validationError != null)
            {
                return ServiceResult.Fail(validationError);
            }

            string uploadError;
            string savedLogo = ProjectModuleHelper.SaveUploadedFile(logoFile, uploadPhysicalRoot, true, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult.Fail(uploadError);
            }

            string savedAttachment = ProjectModuleHelper.SaveUploadedFile(attachmentFile, uploadPhysicalRoot, false, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult.Fail(uploadError);
            }

            NormalizeForPersistence(project, isCreate: false, savedLogo: savedLogo, savedAttachment: savedAttachment);

            try
            {
                _projectRepo.UpdateProject(project, memberIds);
                return ServiceResult.Ok("Project updated successfully.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update project. Please verify your inputs and try again."));
            }
        }

        public ServiceResult DeleteProject(int projectId)
        {
            // TODO: Restrict project delete by role if team policy changes.
            if (projectId <= 0)
            {
                return ServiceResult.Fail("Invalid project selected for deletion.");
            }

            try
            {
                _projectRepo.DeleteProject(projectId);
                return ServiceResult.Ok("Project deleted successfully.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to delete project."));
            }
        }

        public ServiceResult UpdateProjectStatus(int projectId, string status)
        {
            if (projectId <= 0)
            {
                return ServiceResult.Fail("Invalid project selected.");
            }
            if (string.IsNullOrWhiteSpace(status) || !ProjectModuleHelper.AllowedProjectStatuses.Contains(status))
            {
                return ServiceResult.Fail("Project status must be Active or Inactive.");
            }

            try
            {
                _projectRepo.UpdateProjectStatus(projectId, status);
                return ServiceResult.Ok("Project status updated.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update project status."));
            }
        }

        public List<ProjectMember> GetProjectMembers(int projectId)
        {
            if (projectId <= 0)
            {
                return new List<ProjectMember>();
            }
            return _projectRepo.GetProjectMembers(projectId);
        }

        public Dictionary<int, List<ProjectMember>> GetAllProjectMembersGrouped()
        {
            var grouped = new Dictionary<int, List<ProjectMember>>();
            foreach (var member in _projectRepo.GetAllProjectMembers())
            {
                List<ProjectMember> bucket;
                if (!grouped.TryGetValue(member.ProjectId, out bucket))
                {
                    bucket = new List<ProjectMember>();
                    grouped[member.ProjectId] = bucket;
                }
                bucket.Add(member);
            }
            return grouped;
        }

        public ServiceResult AddProjectMember(int projectId, int userId)
        {
            if (projectId <= 0 || userId <= 0)
            {
                return ServiceResult.Fail("Please select a valid project and team member.");
            }

            try
            {
                _projectRepo.AddProjectMember(projectId, userId);
                return ServiceResult.Ok("Team member added to project.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to add team member."));
            }
        }

        public ServiceResult RemoveProjectMember(int projectId, int userId)
        {
            if (projectId <= 0 || userId <= 0)
            {
                return ServiceResult.Fail("Please select a valid project and team member.");
            }

            try
            {
                _projectRepo.RemoveProjectMember(projectId, userId);
                return ServiceResult.Ok("Team member removed from project.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to remove team member."));
            }
        }

        public List<ProjectLookup> GetProjectDropdown(string search, string status)
        {
            return _projectRepo.GetProjectDropdown(search, status);
        }

        public List<UserLookup> GetUserDropdown()
        {
            return _projectRepo.GetUserDropdown();
        }

        private static string ValidateProject(Project project)
        {
            if (project == null)
            {
                return "Project details are required.";
            }

            project.ProjectName = project.ProjectName?.Trim();
            if (string.IsNullOrWhiteSpace(project.ProjectName))
            {
                return "Project Name is required.";
            }
            if (project.ProjectName.Length > 200)
            {
                return "Project Name cannot exceed 200 characters.";
            }

            if (project.StartDate.HasValue && project.EndDate.HasValue && project.EndDate.Value.Date < project.StartDate.Value.Date)
            {
                return "End Date cannot be earlier than Start Date.";
            }

            if (project.ProjectValue.HasValue && project.ProjectValue.Value < 0)
            {
                return "Project Value cannot be negative.";
            }

            if (!string.IsNullOrWhiteSpace(project.Priority) && !ProjectModuleHelper.AllowedPriorities.Contains(project.Priority))
            {
                return "Priority must be High, Medium, or Low.";
            }

            if (!string.IsNullOrWhiteSpace(project.Status) && !ProjectModuleHelper.AllowedProjectStatuses.Contains(project.Status))
            {
                return "Status must be Active or Inactive.";
            }

            return null;
        }

        private static void NormalizeForPersistence(Project project, bool isCreate, string savedLogo, string savedAttachment)
        {
            project.ClientName = project.ClientName?.Trim() ?? string.Empty;
            project.Description = project.Description?.Trim() ?? string.Empty;
            project.ManagerName = project.ManagerName?.Trim() ?? string.Empty;
            project.PriceType = string.IsNullOrWhiteSpace(project.PriceType) ? "$" : project.PriceType.Trim();
            project.Priority = string.IsNullOrWhiteSpace(project.Priority) ? "Medium" : project.Priority.Trim();
            project.Status = string.IsNullOrWhiteSpace(project.Status) ? "Active" : project.Status.Trim();
            project.StartDate = project.StartDate ?? DateTime.Today;
            project.EndDate = project.EndDate ?? project.StartDate.Value;
            project.ProjectValue = project.ProjectValue ?? 0d;

            if (isCreate)
            {
                project.LogoPath = savedLogo ?? string.Empty;
                project.FilePath = savedAttachment ?? string.Empty;
            }
            else
            {
                // Passing null preserves existing file/logo paths in sp_updateProject.
                project.LogoPath = savedLogo;
                project.FilePath = savedAttachment;
            }
        }
    }
}
