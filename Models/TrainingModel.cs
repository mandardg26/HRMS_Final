using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TrainingModel
    {
      
        public int TrainingId { get; set; }
        public int TrainerId { get; set; }
        public int TrainingTypeId { get; set; }
        public int UserId { get; set; }
        public string TrainingCost { get; set; }
      
        public string Description { get; set; }
        public string Status { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }

       
        public string CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedAt { get; set; }
        public string ModifiedBy { get; set; }

       
        public string TrainerName { get; set; }
        public string TrainingTypeName { get; set; }
        public string EmployeeName { get; set; }
    }
}