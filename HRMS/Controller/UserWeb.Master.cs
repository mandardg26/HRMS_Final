using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usession"] != null && Session["UserId"] != null)
            {
                if (!IsPostBack)
                {
                    GetEmployeeDetails();
                }
            }
            else
            {
                Response.Write("<html><head><script>alert('You need To Login Again!!');window.location='" + ResolveUrl("~/Controller/Auth.aspx") + "';</script></head><body></body></html>");
                Response.End();
            }
        }

        private void GetEmployeeDetails()
        {
            Service sr = new Service();
            int userId = Convert.ToInt32(Session["UserId"]);
            var employee = sr.GetEmployeeById(userId);

            if (employee != null)
            {
                string employeeName = (employee.FirstName + " " + employee.LastName).Trim();

                lblEmployeeName.Text = employeeName;
                lblEmployeeEmail.Text = employee.Email;

                string imagePath = ResolveUrl("~/assets/img/profiles/avatar-12.jpg");

                if (!string.IsNullOrWhiteSpace(employee.ProfilePicture))
                {
                    string profilePicture = employee.ProfilePicture.Trim();

                    if (profilePicture.StartsWith("~/"))
                    {
                        imagePath = ResolveUrl(profilePicture);
                    }
                    else
                    {
                        imagePath = ResolveUrl("~/" + profilePicture.TrimStart('/'));
                    }
                }

                // Set profile images after imagePath is ready
                imgEmployeeDesktop.ImageUrl = imagePath;
                imgEmployeeMobile.ImageUrl = imagePath;

                Label1.Text = employeeName;
                lblEmployeeMobileEmail.Text = employee.Email;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Controller/Auth.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Controller/Auth.aspx");
        }
    }
}
