using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    public class Ticket
    {


        public int TicketId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TicketNo { get; set; }

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; }

        [MaxLength(100)]
        public string IssueType { get; set; }

        public string Description { get; set; }

        [MaxLength(20)]
        public string Priority { get; set; }

        [MaxLength(30)]
        public string Status { get; set; }

        public int RaisedBy { get; set; }

        public int? AssignedTo { get; set; }

        public int? AssignedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? AssignedDate { get; set; }

        public DateTime? StartedDate { get; set; }

        public DateTime? ResolvedDate { get; set; }

        public DateTime? ClosedDate { get; set; }

        [ForeignKey("RaisedBy")]
        public Employee RaisedByEmployee { get; set; }

        [ForeignKey("AssignedTo")]
        public Employee AssignedToEmployee { get; set; }

        [ForeignKey("AssignedBy")]
        public Employee AssignedByEmployee { get; set; }

        public List<TicketComment> Comments { get; set; }

        public List<TicketResolution> Resolutions { get; set; }

        public List<TicketAttachment> Attachments { get; set; }

        public List<TicketHistory> Histories { get; set; }

        public Ticket()
        {
            TicketNo = "";
            Subject = "";
            IssueType = "";
            Description = "";
            Priority = "Medium";
            Status = "Raised";

            CreatedDate = DateTime.Now;

            Comments = new List<TicketComment>();
            Resolutions = new List<TicketResolution>();
            Attachments = new List<TicketAttachment>();
            Histories = new List<TicketHistory>();


        }
    }
}

