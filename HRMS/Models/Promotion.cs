using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class Promotion
    {
        public string Action { get; set; }

        public int PromotionId { get; set; }

        public int UserID { get; set; }

        public string DesignationFrom { get; set; }

        public string DesignationTo { get; set; }

        public DateTime Date { get; set; }

        public string EmployeeName { get; set; }
    } 
}