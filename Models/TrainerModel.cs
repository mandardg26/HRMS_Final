using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TrainerModel
    {

        public int TrainerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string ProfilePicture { get; set; }

        public string FullName
        {
            get { return ((FirstName ?? "") + " " + (LastName ?? "")).Trim(); }
        }

    }
}