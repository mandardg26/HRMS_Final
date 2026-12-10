using HRMS.Models;
using System;

namespace HRMS.Controller
{
    public partial class UserProfile : System.Web.UI.Page
    {
        Service se = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetUserDetails();
            }
        }

        public void GetUserDetails()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var emp = se.GetEmployeeById(UserId);

            lblAdminName.Text = emp.FirstName + " " + emp.LastName;
            lblDesignation.Text = emp.DesignationName;
            lblAdminId.Text = emp.UserId.ToString();
            lblDepartment.Text = emp.DepartmentName;
            lblJoiningDate.Text = emp.DateOfJoining.ToString("dd-MM-yyyy");

            lblPhone.Text = emp.PhoneNumber;
            lblEmail.Text = emp.Email;
            lblGender.Text = emp.Gender;
            lblDOB.Text = emp.DateOfBirth.ToString("dd-MM-yyyy");
            lblAddress.Text = emp.Address;
            lblAboutEmployee.Text = emp.AboutEmployee;
        }

        protected void btnSaveBankDetails_Click(object sender, EventArgs e)
        {
            // We will add the bank-saving logic here.
        }

        protected void btnSaveFamilyDetails_Click(object sender, EventArgs e)
        {
            // Family details saving logic
        }

        protected void btnSaveEducationDetails_Click(object sender, EventArgs e)
        {
            // Education details saving logic
        }
    }
}