using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;



    public class Employees
    {
    public int UserId { get; set; }

   
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    public string PasswordHash { get; set; }

    [Required(ErrorMessage = "Phone Number is required.")]
    [Phone(ErrorMessage = "Invalid Phone Number.")]
    public string PhoneNumber { get; set; }

    [ForeignKey("Role")]
    [Required(ErrorMessage = "Role is required.")]
    public int RoleId { get; set; }
    
    

    public int? DepartmentId { get; set; }
    public Department Department { get; set; }

    [ForeignKey("Designation")]

    public int? DesignationtId { get; set; }
    public Designation Designation { get; set; }

    [Required(ErrorMessage = "Date of Joining is required.")]
    [DataType(DataType.Date)]
    public DateTime DateOfJoining { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; }

    [Required(ErrorMessage = "Date of Birth is required.")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is required.")]
    public string Gender { get; set; }

    public string Address { get; set; }
    public string AboutEmployee { get; set; }
    public string ProfilePicture { get; set; }

    public string ReportingManager { get; set; }


    public string ReportingManagerName { get; set; }
    public DateTime? CreatedAt { get; set; }/* = DateTime.UtcNow;*/
    public string CreatedBy { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }

    public string EmployeeName { get; set; }
    public string DepartmentName { get; set; }
    public string DesignationName { get; set; }
    public string RoleName { get; set; }

    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int InactiveEmployees { get; set; }

    public int NewJoiners { get; set; }

    public int TotalProjects { get; set; }

    public int DoneTasks { get; set; }

    public int ProgressTasks { get; set; }

    public int TotalTasks { get; set; }

    public int Productivity { get; set; }

    public int EducationDetailsId { get; set; }
    public string EducationType { get; set; }
    public string UniversityName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }




}
