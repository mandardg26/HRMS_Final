using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TicketResolution
    {

        public int ResolutionId { get; set; }
        public int TicketId { get; set; }
        public int ResolvedBy { get; set; }
        public string Solution { get; set; } = string.Empty;
        public string ResolutionNotes { get; set; }
        public DateTime ResolvedDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ResolvedBy))]
        public Employee ResolvedByEmployee { get; set; }
    }
}