using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class Termination
    {
        public int Terminationid { get; set; }

        public int UserId { get; set; }

        public string Terminationtype { get; set; }

        public DateTime NoticeDate { get; set; }

        public DateTime ResignDate { get; set; }

        public string Reason { get; set; }

        public string EmployeeName { get; set; }

        public string DepartmentName { get; set; }
    }
}