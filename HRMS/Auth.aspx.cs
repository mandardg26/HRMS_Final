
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
                if (usdata.user_role.Equals("Admin"))
                {
                    Session["Usession"] = usdata.Email;
                    Response.Redirect("~/Admin.aspx");
                }
                else if (usdata.user_role.Equals("User"))
                {
                    Session["Usession"] = usdata.Email;
                    Response.Redirect("~/UserMaster.aspx");
                }
                else if (usdata.user_role.Equals("Manager"))
                {
                    Session["Usession"] = usdata.Email;
                    Response.Redirect("~/Manager.aspx");
                }
            }
        }
    }
}
