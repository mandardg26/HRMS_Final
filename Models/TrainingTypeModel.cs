using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TrainingTypeModel
    {
        public int TrainingTypeId { get; set; }
        public string TrainingTypeName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}