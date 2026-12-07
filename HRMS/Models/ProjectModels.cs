using System;
using System.Collections.Generic;

namespace HRMS.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Priority { get; set; }
        public double? ProjectValue { get; set; }
        public string PriceType { get; set; }
        public string FilePath { get; set; }
        public string LogoPath { get; set; }
        public string Status { get; set; }
        public string ManagerName { get; set; }
        public int TeamCount { get; set; }
        public int TotalRecords { get; set; }
        public List<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }

    public class ProjectTask
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string FilePath { get; set; }
        public DateTime? Deadline { get; set; }
        public decimal Percentage { get; set; }
        public List<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }

    public class TaskBoardItem
    {
        public int? TaskBoardId { get; set; }
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string FilePath { get; set; }
        public DateTime? Deadline { get; set; }
        public decimal Percentage { get; set; }
        public DateTime? DueDate { get; set; }
        public List<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }

    public class ProjectMember
    {
        public int ProjectId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
    }

    public class ProjectSummary
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string LogoPath { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime? Deadline { get; set; }
        public double? ProjectValue { get; set; }
        public string PriceType { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PercentCompleted { get; set; }
        public int TotalHours { get; set; }
    }

    public class TaskBoardCounts
    {
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InprogressTasks { get; set; }
        public int OnholdTasks { get; set; }
        public int CompletedTasks { get; set; }
    }

    public class UserLookup
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
    }

    public class ProjectLookup
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
    }

    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string WarningMessage { get; set; }

        public static ServiceResult Ok(string message = null, string warningMessage = null)
        {
            return new ServiceResult { Success = true, Message = message, WarningMessage = warningMessage };
        }

        public static ServiceResult Fail(string message)
        {
            return new ServiceResult { Success = false, Message = message };
        }
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T Data { get; set; }

        public static ServiceResult<T> Ok(T data, string message = null, string warningMessage = null)
        {
            return new ServiceResult<T> { Success = true, Data = data, Message = message, WarningMessage = warningMessage };
        }

        public new static ServiceResult<T> Fail(string message)
        {
            return new ServiceResult<T> { Success = false, Message = message };
        }
    }
}
