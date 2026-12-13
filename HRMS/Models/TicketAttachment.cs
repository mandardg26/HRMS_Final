using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TicketAttachment
    {

        public int AttachmentId { get; set; }
        public int TicketId { get; set; }

        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public int UploadedBy { get; set; }
        public DateTime UploadedDate { get; set; } = DateTime.Now;
    }
}