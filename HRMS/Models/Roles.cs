using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


    public class Roles
    {

    public int RoleId { get; set; }
   
    public string RoleName { get; set; }

    public string Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }

}
