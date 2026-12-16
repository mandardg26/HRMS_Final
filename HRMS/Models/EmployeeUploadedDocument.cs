using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    namespace HRMS.Models
    {
        public class EmployeeUploadedDocument
        {
            public int id { get; set; }

            public string FileName { get; set; }

            public string FilePath { get; set; }

            public int UserId { get; set; }

            public string EmployeeName { get; set; }

            public string Email { get; set; }
        }
    }
}