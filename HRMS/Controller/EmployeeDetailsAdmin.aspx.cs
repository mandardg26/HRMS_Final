using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeeDetailsAdmin : System.Web.UI.Page
    {
        Service se=new Service();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                GetEducation();
                GetAdminDetails();
                GetBankDetails();
                GetFamilyDetails();
                GetExperience();

            }
        }


        public void GetEducation()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var vd = se.GetEmployeeEducationDetail(UserId);

            rptEducation.DataSource = vd;
            rptEducation.DataBind();




        }


        public void GetAdminDetails()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var vd = se.GetEmployeeById(UserId);

            if (vd != null)
            {
                lblAdminName.Text = vd.FirstName + " " + vd.LastName;
                lblDesignation.Text = vd.DesignationName;
                lblAdminId.Text = vd.UserId.ToString();
                lblDepartment.Text = vd.DepartmentName;
                lblJoiningDate.Text = vd.DateOfJoining.ToString("dd-MM-yyyy");

                lblPhone.Text = vd.PhoneNumber;
                lblEmail.Text = vd.Email;
                lblGender.Text = vd.Gender;
                lblDOB.Text = vd.DateOfBirth.ToString("dd-MM-yyyy");
                lblAddress.Text = vd.Address;
                lblAboutEmployee.Text = vd.AboutEmployee;
            }
        }

        public void GetBankDetails()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var vd = se.GetEmployeeBankDetails(UserId);

            if (vd.Count > 0)
            {
                lblBankName.Text = vd[0].BankName;
                lblAccountNumber.Text = vd[0].AccountNumber;
                lblIFSCCode.Text = vd[0].IFSCCode;
                lblBranchName.Text = vd[0].BranchName;
            }
        }


        public void GetFamilyDetails()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var vd = se.GetEmployeeFamilyDetails(UserId);

            rptFamily.DataSource = vd;
            rptFamily.DataBind();
        }

        public void GetExperience()
        {
            int UserId = int.Parse(Session["UserId"].ToString());

            var vd = se.GetEmployeeExperience(UserId);

            rptExperience.DataSource = vd;
            rptExperience.DataBind();
        }

        protected void btnSaveBankDetails_Click(object sender, EventArgs e)
        {
            var bank = new BankDetails()
            {
                BankName = txtBankName.Text,
                AccountNumber = txtAccountNumber.Text,
                IFSCCode = txtIFSCCode.Text,
                BranchName = txtBranchName.Text,
                UserId = int.Parse(Session["UserId"].ToString())
            };

            string msg = se.AddEmployeeBankDetails(bank);

            Response.Write("<script>alert('" + msg + "');</script>");

            GetBankDetails();

            txtBankName.Text = "";
            txtAccountNumber.Text = "";
            txtIFSCCode.Text = "";
            txtBranchName.Text = "";
        }


        protected void btnSaveFamilyDetails_Click(object sender, EventArgs e)
        {
            var family = new FamilyDetails()
            {
                Name = txtFamilyName.Text,
                Relation = txtRelation.Text,
                DateOfBirth = DateTime.Parse(txtFamilyDOB.Text),
                phone = txtFamilyPhone.Text,
                UserId = int.Parse(Session["UserId"].ToString())
            };

            string msg = se.AddEmployeeFamilyDetails(family);

            Response.Write("<script>alert('" + msg + "');</script>");

            GetFamilyDetails();

            txtFamilyName.Text = "";
            txtRelation.Text = "";
            txtFamilyDOB.Text = "";
            txtFamilyPhone.Text = "";
        }

        protected void btnSaveEducationDetails_Click(object sender, EventArgs e)
        {
            var education = new EducationDetails()
            {
                EducationType = txtEducationType.Text,
                UniversityName = txtUniversityName.Text,
                startdate = DateTime.Parse(txtStartDate.Text),
                enddate = DateTime.Parse(txtEndDate.Text),
                UserId = int.Parse(Session["UserId"].ToString())
            };

            string msg = se.AddEmployeeEducationDetails(education);

            Response.Write("<script>alert('" + msg + "');</script>");

            GetEducation();

            txtEducationType.Text = "";
            txtUniversityName.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }


        protected void btnSaveExperience_Click(object sender, EventArgs e)
        {
            Experience exp = new Experience()
            {
                CompanyName = txtCompanyName.Text,
                DesignationName = txtExperienceDesignation.Text,
                FromDate = DateTime.Parse(txtExperienceFromDate.Text),
                ToDate = DateTime.Parse(txtExperienceToDate.Text),
                UserId = int.Parse(Session["UserId"].ToString())
            };

            string msg = se.AddEmployeeExperience(exp);

            GetExperience();

            txtCompanyName.Text = "";
            txtExperienceDesignation.Text = "";
            txtExperienceFromDate.Text = "";
            txtExperienceToDate.Text = "";

            Response.Write("<script>alert('" + msg + "');</script>");
        }
    }


}