
using System;
using System.Web;
using System.Web.UI;

namespace HRMS
{
    public partial class Login : System.Web.UI.Page
    {
        Service sr;

        protected void Page_Load(object sender, EventArgs e)
        {
            sr = new Service();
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
                if (usdata.RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Session["Admin"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;

                    Response.Redirect("~/Controller/Admin.aspx");
                }
                else if (usdata.RoleName.Equals("Employee", StringComparison.OrdinalIgnoreCase))
                {
                    Session["Usession"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;

                    Response.Redirect("~/Controller/UserMaster.aspx");
                }
                else if (usdata.RoleName.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                {
                    Session["Manager"] = usdata.Email;
                    Response.Redirect("~/Controller/Manager.aspx");
                }
            }
            else
            {
                lblError.Text = "Invalid email or password.";
                lblError.Visible = true;
            }
        }
    }
}
