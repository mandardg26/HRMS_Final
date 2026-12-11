using System;
using System.Collections.Generic;
using System.Web;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IProjectRepository
    {
        List<Project> GetAllProjects(string search, string priority, string status, string sortBy, string sortOrder, int pageNumber, int pageSize, out int totalRecords);
        Project GetProjectById(int projectId);
        int InsertProject(Project project, string memberIds);
        void UpdateProject(Project project, string memberIds);
        void DeleteProject(int projectId);
        void UpdateProjectStatus(int projectId, string status);
        List<ProjectMember> GetProjectMembers(int projectId);
        List<ProjectMember> GetAllProjectMembers();
        void AddProjectMember(int projectId, int userId);
        void RemoveProjectMember(int projectId, int userId);
        List<ProjectLookup> GetProjectDropdown(string search, string status);
        List<UserLookup> GetUserDropdown();
    }

    public interface ITaskRepository
    {
        List<ProjectTask> GetTasksByProject(int projectId, string priority, string status);
        ProjectTask GetTaskById(int taskId);
        int InsertTask(ProjectTask task, string memberIds);
        void UpdateTask(ProjectTask task, string memberIds);
        void DeleteTask(int taskId);
        void UpdateTaskStatus(int taskId, string status);
        void UpdateTaskProgress(int taskId, decimal percentage);
        List<ProjectMember> GetTaskMembers(int taskId);
        List<ProjectMember> GetTaskMembersByProject(int projectId);
        void AddTaskMember(int taskId, int userId);
        void RemoveTaskMember(int taskId, int userId);
        List<ProjectSummary> GetProjectTaskSummary(string priority, DateTime? dueDate, string status);
        List<ProjectTask> GetAllTasksWithProject(string priority, DateTime? dueDate);
    }

    public interface ITaskBoardRepository
    {
        List<TaskBoardItem> GetTaskBoardByProject(int projectId, string priority, string status);
        TaskBoardCounts GetTaskBoardCounts(int projectId);
        int InsertTaskBoard(int projectId, int taskId, decimal percentage, DateTime? dueDate);
    }

    public interface IProjectService
    {
        List<Project> GetAllProjects(string search, string priority, string status, string sortBy, string sortOrder, int pageNumber, int pageSize, out int totalRecords);
        Project GetProjectById(int projectId);
        ServiceResult<int> CreateProject(Project project, string memberIds, HttpPostedFile logoFile, HttpPostedFile attachmentFile, string uploadPhysicalRoot);
        ServiceResult UpdateProject(Project project, string memberIds, HttpPostedFile logoFile, HttpPostedFile attachmentFile, string uploadPhysicalRoot);
        ServiceResult DeleteProject(int projectId);
        ServiceResult UpdateProjectStatus(int projectId, string status);
        List<ProjectMember> GetProjectMembers(int projectId);
        Dictionary<int, List<ProjectMember>> GetAllProjectMembersGrouped();
        ServiceResult AddProjectMember(int projectId, int userId);
        ServiceResult RemoveProjectMember(int projectId, int userId);
        List<ProjectLookup> GetProjectDropdown(string search, string status);
        List<UserLookup> GetUserDropdown();
    }

    public interface ITaskService
    {
        List<ProjectTask> GetTasksByProject(int projectId, string priority, string status);
        ProjectTask GetTaskById(int taskId);
        ServiceResult<int> CreateTask(ProjectTask task, string memberIds, HttpPostedFile attachmentFile, string uploadPhysicalRoot);
        ServiceResult UpdateTask(ProjectTask task, string memberIds, HttpPostedFile attachmentFile, string uploadPhysicalRoot);
        ServiceResult DeleteTask(int taskId);
        ServiceResult UpdateTaskStatus(int taskId, string status);
        ServiceResult UpdateTaskProgress(int taskId, decimal percentage);
        List<ProjectMember> GetTaskMembers(int taskId);
        Dictionary<int, List<ProjectMember>> GetTaskMembersByProjectGrouped(int projectId);
        ServiceResult AddTaskMember(int taskId, int userId);
        ServiceResult RemoveTaskMember(int taskId, int userId);
        List<ProjectSummary> GetProjectTaskSummary(string priority, DateTime? dueDate, string status);
        List<ProjectTask> GetAllTasksWithProject(string priority, DateTime? dueDate);
    }

    public interface ITaskBoardService
    {
        List<TaskBoardItem> GetTaskBoardByProject(int projectId, string priority, string status);
        TaskBoardCounts GetTaskBoardCounts(int projectId);
        ServiceResult MoveTaskStatus(int taskId, string status);
        ServiceResult UpdateTaskProgress(int taskId, decimal percentage);
        ServiceResult<int> UpsertTaskBoard(int projectId, int taskId, decimal percentage, DateTime? dueDate);
    }
}
