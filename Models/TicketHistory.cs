using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TicketHistory
    {
        public int HistoryId { get; set; }
        public int TicketId { get; set; }

        [MaxLength(30)]
        public string OldStatus { get; set; }      

        [MaxLength(30)]
        public string NewStatus { get; set; } = string.Empty;

        public int ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; } = DateTime.Now;
        public string Remarks { get; set; }

        [ForeignKey(nameof(ChangedBy))]
        public Employee  ChangedByEmployee { get; set; }
    }
}