using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeeListAdmin : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getEmp();
                GetRole();
                Getdesign();
                GetManager();
                GetDepartment();
                GetEmployeeCount();

                ApplyRoleVisibility();
            }
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            string fname = txtFirstName.Text;
            string lname = txtLastName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string phone = txtPhoneNumber.Text;
            int role = int.Parse(ddlRole.SelectedValue);
            int dept = int.Parse(ddlDepartment.SelectedValue);
            int desig = int.Parse(ddlDesignation.SelectedValue);
            string manager = ddlManager.SelectedValue;
            DateTime joining = DateTime.Parse(txtDateOfJoining.Text);
            DateTime dob = DateTime.Parse(txtDateOfBirth.Text);
            string gender = ddlGender.SelectedValue;
            string address = txtAddress.Text;
            string about = txtAbout.Text;
            string status = ddlStatus.SelectedValue;

            string imagePath = "Content/uploads/user1.jpg";

            if (fuProfileImage.HasFile)
            {
                SaveProfileImage();
            }

            if (Session["EmployeeProfileImage"] != null)
            {
                imagePath = Session["EmployeeProfileImage"].ToString();
            }

            var emp = new Employees()
            {
                FirstName = fname,
                LastName = lname,
                Email = email,
                PasswordHash = password,
                PhoneNumber = phone,
                RoleId = role,
                DepartmentId = dept,
                DesignationtId = desig,
                ReportingManager = manager,
                DateOfJoining = joining,
                DateOfBirth = dob,
                Gender = gender,
                Address = address,
                AboutEmployee = about,
                Status = status,
                ProfilePicture = imagePath,
                CreatedBy = Session["Admin"].ToString()
            };

            string msg = s.AddEmployee(emp);
            Session.Remove("EmployeeProfileImage");

            Response.Write("<script>alert('" + msg + "');</script>");
            getEmp();
            GetEmployeeCount();
        }



        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["EditUserId"] = id;

            Employees emp = s.GetEmployeeById(id);

            if (emp == null)
            {
                Response.Write("<script>alert('Employee not found');</script>");
                return;
            }

            txtEditFirstName.Text = emp.FirstName;
            txtEditLastName.Text = emp.LastName;
            txtEditEmail.Text = emp.Email;

            txtEditPhoneNumber.Text = emp.PhoneNumber;
            txtEditAddress.Text = emp.Address;
            txtEditAbout.Text = emp.AboutEmployee;

            txtEditDateOfJoining.Text = emp.DateOfJoining.ToString("yyyy-MM-dd");
            txtEditDateOfBirth.Text = emp.DateOfBirth.ToString("yyyy-MM-dd");

            txtEditPassword.Text = "";

            ViewState["EditProfileImage"] = emp.ProfilePicture;

            ddlEditRole.SelectedValue = emp.RoleId.ToString();

            ddlEditDepartment.SelectedValue =
                emp.DepartmentId.HasValue ? emp.DepartmentId.Value.ToString() : "0";

            ddlEditDesignation.SelectedValue =
                emp.DesignationtId.HasValue ? emp.DesignationtId.Value.ToString() : "0";

            ddlEditManager.SelectedValue =
                string.IsNullOrEmpty(emp.ReportingManager) ? "0" : emp.ReportingManager;

            ddlEditGender.SelectedValue = emp.Gender;
            ddlEditStatus.SelectedValue = emp.Status;

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenEditEmployeeModal",
                "window.addEventListener('load', function() {" +
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_employee')).show();" +
                "});",
                true
            );
        }

        protected void btnUpdateEmployee_Click(object sender, EventArgs e)
        {

        }


        public void getEmp()
        {

            var v = s.ShowEmployees();
            rptEmployees.DataSource = v;
            rptEmployees.DataBind();

        }

        public void GetDepartment()
        {
            var v = s.DropDept();

            ddlDepartment.DataSource = v;
            ddlDepartment.DataTextField = "Dname";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();

            ddlEditDepartment.DataSource = v;
            ddlEditDepartment.DataTextField = "Dname";
            ddlEditDepartment.DataValueField = "DepartmentId";
            ddlEditDepartment.DataBind();
        }


        public void GetRole()
        {
            var v1 = s.ShowRoleEmp();

            ddlRole.DataSource = v1;
            ddlRole.DataTextField = "RoleName";
            ddlRole.DataValueField = "RoleId";
            ddlRole.DataBind();

            ddlEditRole.DataSource = v1;
            ddlEditRole.DataTextField = "RoleName";
            ddlEditRole.DataValueField = "RoleId";
            ddlEditRole.DataBind();
        }

        public void Getdesign()
        {
            var v2 = s.ShowDesignationsEmp();
            ddlDesignation.DataSource = v2;
            ddlDesignation.DataTextField = "Name";
            ddlDesignation.DataValueField = "DesignationId";
           

            ddlFilterDesignation.DataSource = v2;
            ddlFilterDesignation.DataTextField = "Name";
            ddlFilterDesignation.DataValueField = "DesignationId";
            ddlFilterDesignation.DataBind();

            ddlFilterDesignation.Items.Insert(0, new ListItem("All Designations", ""));
            ddlDesignation.DataBind();

            ddlEditDesignation.DataSource = v2;
            ddlEditDesignation.DataTextField = "Name";
            ddlEditDesignation.DataValueField = "DesignationId";
            ddlEditDesignation.DataBind();
        }

        public void GetManager()
        {
            var v3 = s.ShowManagers();

            ddlManager.DataSource = v3;
            ddlManager.DataTextField = "EmployeeName";
            ddlManager.DataValueField = "UserId";
            ddlManager.DataBind();

            ddlEditManager.DataSource = v3;
            ddlEditManager.DataTextField = "EmployeeName";
            ddlEditManager.DataValueField = "UserId";
            ddlEditManager.DataBind();
        }

        public void GetEmployeeCount()
        {
            var emp = s.GetEmployeesCount();

            lblTotalEmployees.Text = emp.TotalEmployees.ToString();
            lblActiveEmployees.Text = emp.ActiveEmployees.ToString();
            lblInactiveEmployees.Text = emp.InactiveEmployees.ToString();
            lblNewJoiners.Text = emp.NewJoiners.ToString();
        }

        protected void SaveProfileImage()
        {
            if (fuProfileImage.HasFile)
            {
                string fileName = Guid.NewGuid().ToString()
                    + System.IO.Path.GetExtension(fuProfileImage.FileName);

                string path = Server.MapPath("~/Content/uploads/");

                fuProfileImage.SaveAs(path + fileName);

                Session["EmployeeProfileImage"] = "Content/uploads/" + fileName;
            }
        }


        public void ApplyRoleVisibility()
        {
            if (ddlRole.SelectedValue == "3")
            {
                divDepartment.Visible = false;
                divDesignation.Visible = false;
                divManager.Visible = false;
            }
            else if (ddlRole.SelectedValue == "8")
            {
                divDepartment.Visible = true;
                divDesignation.Visible = true;
                divManager.Visible = false;
            }
            else if (ddlRole.SelectedValue == "10")
            {
                divDepartment.Visible = true;
                divDesignation.Visible = true;
                divManager.Visible = true;
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {

            SaveProfileImage();
            ApplyRoleVisibility();

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenModal",
                "window.onload = function() { " +
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('add_employee')).show(); };",
                true
            );
        }
        
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Delete event called');</script>");

            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            var emp = new Employees()
            {
                UserId = id
            };

            string msg = s.DelEmployee(emp);

            Response.Write("<script>alert('" + msg + "');</script>");

            getEmp();
            GetEmployeeCount();
        }


        public void FilterEmployeeList()
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            int? designationId = null;

            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                startDate = DateTime.Parse(txtStartDate.Text);
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                endDate = DateTime.Parse(txtEndDate.Text);
            }

            if (!string.IsNullOrEmpty(ddlFilterDesignation.SelectedValue))
            {
                designationId = int.Parse(ddlFilterDesignation.SelectedValue);
            }

            string status = ddlFilterStatus.SelectedValue;
            string sort = ddlSortBy.SelectedValue;

            var v = s.FilterEmployeeList(startDate, endDate, designationId, status, sort);

            rptEmployees.DataSource = v;
            rptEmployees.DataBind();

        }

        protected void txtStartDate_TextChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlFilterDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }


    }
}