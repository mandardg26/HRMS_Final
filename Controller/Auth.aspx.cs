
using System;
using System.Web;
using System.Web.UI;

namespace HRMS
{
    public partial class Login : System.Web.UI.Page
    {
        global::HRMS.Service.Service sr;

        protected void Page_Load(object sender, EventArgs e)
        {
            sr = new global::HRMS.Service.Service();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string em = txtEmail.Text;
            string pass = txtPassword.Text;

            var log = new UserModel()
            {
                Email = em,
                PasswordHash = pass,
            };

            var usdata = sr.UsLogin(log);

            if (usdata != null)
            {
                if (usdata.RoleName.Equals("Admin"))
                {
                    Session["Admin"] = usdata.Email;
                    Response.Redirect("~/Controller/Admin.aspx");
                }
                else if (usdata.RoleName.Equals("Employee",
                 StringComparison.OrdinalIgnoreCase))
                {
                    Session["Usession"] = usdata.Email;

                    // Store the logged-in employee's actual database ID
                    Session["EmployeeId"] = usdata.EmployeeId;

                    Response.Redirect("~/Controller/UserMaster.aspx");
                }
                else if (usdata.RoleName.Equals("Manager"))
                {
                    Session["Manager"] = usdata.Email;
                    Response.Redirect("~/Controller/Manager.aspx");
                }
            }
        }
    }
}
