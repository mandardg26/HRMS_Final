using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public static class TicketStatus
    {
        public const string Raised = "Raised";
        public const string Assigned = "Assigned";
        public const string InProgress = "In Progress";
        public const string SolutionProvided = "Solution Provided";
        public const string Reopened = "Reopened";
        public const string Closed = "Closed";
    }

    
    public static class TicketPriority
    {
        public const string Low = "Low";
        public const string Medium = "Medium";
        public const string High = "High";
    }
}