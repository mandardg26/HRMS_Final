using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;


    public class Designation
    {
    public int DesignationId { get; set; }

  
    public int DepartmentId { get; set; }
    public Department Department { get; set; }
    
    public string Name { get; set; }
    public int? NoOfEmployee { get; set; }
   
    public string Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string DepartmentName { get; set; }











}
