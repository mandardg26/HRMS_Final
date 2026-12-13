using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Repositories;

namespace HRMS.Services
{
    public class TaskBoardService : ITaskBoardService
    {
        private readonly ITaskBoardRepository _boardRepo;
        private readonly ITaskRepository _taskRepo;

        public TaskBoardService() : this(new TaskBoardRepository(), new TaskRepository())
        {
        }

        public TaskBoardService(ITaskBoardRepository boardRepo, ITaskRepository taskRepo)
        {
            _boardRepo = boardRepo ?? throw new ArgumentNullException(nameof(boardRepo));
            _taskRepo = taskRepo ?? throw new ArgumentNullException(nameof(taskRepo));
        }

        public List<TaskBoardItem> GetTaskBoardByProject(int projectId, string priority, string status)
        {
            if (projectId <= 0)
            {
                return new List<TaskBoardItem>();
            }
            return _boardRepo.GetTaskBoardByProject(projectId, priority, status);
        }

        public TaskBoardCounts GetTaskBoardCounts(int projectId)
        {
            if (projectId <= 0)
            {
                return new TaskBoardCounts();
            }
            return _boardRepo.GetTaskBoardCounts(projectId);
        }

        public ServiceResult MoveTaskStatus(int taskId, string status)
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
                return ServiceResult.Ok($"Task moved to {status}.");
            }
            catch (SqlException ex)
            {
                return ServiceResult.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to update task board status."));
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
                return ServiceResult.Fail("Percentage must be between 0 and 100.");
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

        public ServiceResult<int> UpsertTaskBoard(int projectId, int taskId, decimal percentage, DateTime? dueDate)
        {
            if (projectId <= 0 || taskId <= 0)
            {
                return ServiceResult<int>.Fail("Valid project and task are required.");
            }
            if (percentage < 0m || percentage > 100m)
            {
                return ServiceResult<int>.Fail("Percentage must be between 0 and 100.");
            }

            try
            {
                int boardId = _boardRepo.InsertTaskBoard(projectId, taskId, percentage, dueDate);
                return ServiceResult<int>.Ok(boardId, "Task board entry saved.");
            }
            catch (SqlException ex)
            {
                return ServiceResult<int>.Fail(ProjectModuleHelper.FormatSqlError(ex, "Unable to save task board entry."));
            }
        }
    }
}
