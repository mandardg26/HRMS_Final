using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class Organization
    {
        public int OrganizationId { get; set; }

        public string OrganizationName { get; set; }

        public string OrganizationDescription { get; set; }

        public string OrganizationAddress { get; set; }

        public string OrganizationPhone { get; set; }

        public string OrganizationEmail { get; set; }

        public string OrganizationLogo { get; set; }

    }
}