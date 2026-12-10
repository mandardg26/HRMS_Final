using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class EducationDetails
    {
        public int EducationDetailsId { get; set; }
        public string EducationType { get; set; }
        public string UniversityName { get; set; }
        public int UserId { get; set; }
        public DateTime? startdate { get; set; }
        public DateTime? enddate { get; set; }
    }
}