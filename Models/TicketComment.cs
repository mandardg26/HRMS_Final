using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TicketComment
    {

        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public int CommentBy { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(CommentBy))]
        public Employee CommentByEmployee { get; set; }
    }
}