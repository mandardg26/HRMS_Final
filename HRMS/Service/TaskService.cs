using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Repositories;

namespace HRMS.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepo;
        private readonly IProjectRepository _projectRepo;

        public TaskService() : this(new TaskRepository(), new ProjectRepository())
        {
        }

        public TaskService(ITaskRepository taskRepo, IProjectRepository projectRepo)
        {
            _taskRepo = taskRepo ?? throw new ArgumentNullException(nameof(taskRepo));
            _projectRepo = projectRepo ?? throw new ArgumentNullException(nameof(projectRepo));
        }

        public List<ProjectTask> GetTasksByProject(int projectId, string priority, string status)
        {
            if (projectId <= 0)
            {
                return new List<ProjectTask>();
            }
            return _taskRepo.GetTasksByProject(projectId, priority, status);
        }

        public ProjectTask GetTaskById(int taskId)
        {
            if (taskId <= 0)
            {
                return null;
            }
            return _taskRepo.GetTaskById(taskId);
        }

        public ServiceResult<int> CreateTask(ProjectTask task, string memberIds, HttpPostedFile attachmentFile, string uploadPhysicalRoot)
        {
            string validationError = ValidateTask(task);
            if (validationError != null)
            {
                return ServiceResult<int>.Fail(validationError);
            }

            string uploadError;
            string savedAttachment = ProjectModuleHelper.SaveUploadedFile(attachmentFile, uploadPhysicalRoot, false, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult<int>.Fail(uploadError);
            }

            NormalizeTask(task, savedAttachment);
            string warning = CheckDeadlineAgainstProject(task);

            try
            {
                int newTaskId = _taskRepo.InsertTask(task, memberIds);
                return ServiceResult<int>.Ok(newTaskId, "Task added successfully.", warning);
            }
            catch (SqlException ex)
            {
                return ServiceResult<int>.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to create task. Please verify your inputs and try again."));
            }
        }

        public ServiceResult UpdateTask(ProjectTask task, string memberIds, HttpPostedFile attachmentFile, string uploadPhysicalRoot)
        {
            // TODO: Restrict task edit by role if team policy changes.
            if (task == null || task.TaskId <= 0)
            {
                return ServiceResult.Fail("Invalid task selected for update.");
            }

            string validationError = ValidateTask(task);
            if (validationError != null)
            {
                return ServiceResult.Fail(validationError);
            }

            string uploadError;
            string savedAttachment = ProjectModuleHelper.SaveUploadedFile(attachmentFile, uploadPhysicalRoot, false, out uploadError);
            if (uploadError != null)
            {
                return ServiceResult.Fail(uploadError);
            }

            NormalizeTask(task, savedAttachment);
            string warning = CheckDeadlineAgainstProject(task);

            try
            {
                _taskRepo.UpdateTask(task, memberIds);
                return ServiceResult.Ok("Task updated successfully.", warning);
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update task."));
            }
        }

        public ServiceResult DeleteTask(int taskId)
        {
            // TODO: Restrict task delete by role if team policy changes.
            if (taskId <= 0)
            {
                return ServiceResult.Fail("Invalid task selected for deletion.");
            }

            try
            {
                _taskRepo.DeleteTask(taskId);
                return ServiceResult.Ok("Task deleted successfully.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to delete task."));
            }
        }

        public ServiceResult UpdateTaskStatus(int taskId, string status)
        {
            if (taskId <= 0)
            {
                return ServiceResult.Fail("Invalid task selected.");
            }
            if (string.IsNullOrWhiteSpace(status) || !ProjectModuleHelper.AllowedTaskStatuses.Contains(status))
            {
                return ServiceResult.Fail("Task status must be Pending, Inprogress, Onhold, or Completed.");
            }

            try
            {
                _taskRepo.UpdateTaskStatus(taskId, status);
                if (string.Equals(status, "Completed", StringComparison.Ordinal))
                {
                    _taskRepo.UpdateTaskProgress(taskId, 100m);
                }
                return ServiceResult.Ok("Task status updated.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update task status."));
            }
        }

        public ServiceResult UpdateTaskProgress(int taskId, decimal percentage)
        {
            if (taskId <= 0)
            {
                return ServiceResult.Fail("Invalid task selected.");
            }
            if (percentage < 0m || percentage > 100m)
            {
                return ServiceResult.Fail("Task percentage must be between 0 and 100.");
            }

            try
            {
                _taskRepo.UpdateTaskProgress(taskId, percentage);
                return ServiceResult.Ok("Task progress updated.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update task progress."));
            }
        }

        public List<ProjectMember> GetTaskMembers(int taskId)
        {
            if (taskId <= 0)
            {
                return new List<ProjectMember>();
            }
            return _taskRepo.GetTaskMembers(taskId);
        }

        public Dictionary<int, List<ProjectMember>> GetTaskMembersByProjectGrouped(int projectId)
        {
            var grouped = new Dictionary<int, List<ProjectMember>>();
            if (projectId <= 0)
            {
                return grouped;
            }

            foreach (var member in _taskRepo.GetTaskMembersByProject(projectId))
            {
                List<ProjectMember> bucket;
                if (!grouped.TryGetValue(member.TaskId, out bucket))
                {
                    bucket = new List<ProjectMember>();
                    grouped[member.TaskId] = bucket;
                }
                bucket.Add(member);
            }
            return grouped;
        }

        public ServiceResult AddTaskMember(int taskId, int userId)
        {
            if (taskId <= 0 || userId <= 0)
            {
                return ServiceResult.Fail("Please select a valid task and member.");
            }

            try
            {
                _taskRepo.AddTaskMember(taskId, userId);
                return ServiceResult.Ok("Assignee added to task.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to add task assignee."));
            }
        }

        public ServiceResult RemoveTaskMember(int taskId, int userId)
        {
            if (taskId <= 0 || userId <= 0)
            {
                return ServiceResult.Fail("Please select a valid task and member.");
            }

            try
            {
                _taskRepo.RemoveTaskMember(taskId, userId);
                return ServiceResult.Ok("Assignee removed from task.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to remove task assignee."));
            }
        }

        public List<ProjectSummary> GetProjectTaskSummary(string priority, DateTime? dueDate, string status)
        {
            return _taskRepo.GetProjectTaskSummary(priority, dueDate, status);
        }

        public List<ProjectTask> GetAllTasksWithProject(string priority, DateTime? dueDate)
        {
            return _taskRepo.GetAllTasksWithProject(priority, dueDate);
        }

        private static string ValidateTask(ProjectTask task)
        {
            if (task == null)
            {
                return "Task details are required.";
            }
            if (task.ProjectId <= 0)
            {
                return "Please select a project for this task.";
            }

            task.Title = task.Title?.Trim();
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                return "Task Title is required.";
            }
            if (task.Title.Length > 200)
            {
                return "Task Title cannot exceed 200 characters.";
            }

            if (!string.IsNullOrWhiteSpace(task.Priority) && !ProjectModuleHelper.AllowedPriorities.Contains(task.Priority))
            {
                return "Priority must be High, Medium, or Low.";
            }

            if (!string.IsNullOrWhiteSpace(task.Status) && !ProjectModuleHelper.AllowedTaskStatuses.Contains(task.Status))
            {
                return "Status must be Pending, Inprogress, Onhold, or Completed.";
            }

            if (task.Percentage < 0m || task.Percentage > 100m)
            {
                return "Percentage must be between 0 and 100.";
            }

            return null;
        }

        private static void NormalizeTask(ProjectTask task, string savedAttachment)
        {
            task.Description = task.Description?.Trim() ?? string.Empty;
            task.Priority = string.IsNullOrWhiteSpace(task.Priority) ? "Medium" : task.Priority.Trim();
            task.Status = string.IsNullOrWhiteSpace(task.Status) ? "Pending" : task.Status.Trim();
            task.Deadline = task.Deadline ?? DateTime.Today;
            if (string.Equals(task.Status, "Completed", StringComparison.Ordinal))
            {
                task.Percentage = 100m;
            }
            if (savedAttachment != null)
            {
                task.FilePath = savedAttachment;
            }
        }

        private string CheckDeadlineAgainstProject(ProjectTask task)
        {
            if (!task.Deadline.HasValue)
            {
                return null;
            }

            var project = _projectRepo.GetProjectById(task.ProjectId);
            if (project != null && project.EndDate.HasValue && task.Deadline.Value.Date > project.EndDate.Value.Date)
            {
                return $"Warning: Task deadline ({task.Deadline.Value:dd MMM yyyy}) is after the project's end date ({project.EndDate.Value:dd MMM yyyy}).";
            }

            return null;
        }
    }
}
