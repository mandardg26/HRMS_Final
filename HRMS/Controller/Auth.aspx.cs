
using System;
using System.Web;
using System.Web.UI;
using Google.Apis.Auth;

using System.Configuration;
using System.Threading.Tasks;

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



                else if (usdata.RoleName.Equals("Manager"))
                {
                    Session["Manager"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;
                    Response.Redirect("~/Controller/Manager.aspx");
                }
            }
            else
            {
                lblError.Text = "Invalid email or password.";
                lblError.Visible = true;
            }
        }

        protected async void btnGoogleLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string token = hfGoogleToken.Value;

                if (string.IsNullOrEmpty(token))
                {
                    return;
                }

                string clientId = ConfigurationManager
                    .AppSettings["GoogleClientId"];

                if (string.IsNullOrEmpty(clientId))
                {
                    throw new Exception("Google Client ID is missing in Web.config.");
                }

                GoogleJsonWebSignature.Payload payload =
                    await GoogleJsonWebSignature.ValidateAsync(
                        token,
                        new GoogleJsonWebSignature.ValidationSettings
                        {
                            Audience = new[] { clientId }
                        });
                if (payload == null ||
                    payload.EmailVerified != true ||
                    string.IsNullOrEmpty(payload.Email))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "GoogleError",
                        "alert('Google email verification failed.');",
                        true);

                    return;
                }

                UserModel usdata = sr.GoogleLogin(payload.Email);

                if (usdata == null)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "GoogleError",
                        "alert('Your account is not registered or active in HRMS.');",
                        true);

                    return;
                }

                if (usdata.RoleName.Equals("Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    Session["Admin"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;

                    Response.Redirect("~/Controller/Admin.aspx", false);
                }
                else if (usdata.RoleName.Equals("Employee",
                    StringComparison.OrdinalIgnoreCase))
                {
                    Session["Usession"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;

                    Response.Redirect("~/Controller/UserMaster.aspx", false);
                }
                else if (usdata.RoleName.Equals("Manager",
                    StringComparison.OrdinalIgnoreCase))
                {
                    Session["Manager"] = usdata.Email;
                    Session["UserId"] = usdata.UserId;

                    Response.Redirect("~/Controller/Manager.aspx", false);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "RoleError",
                        "alert('Invalid user role.');",
                        true);
                }
            }
            catch (Exception)
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "GoogleError",
                    "alert('Google authentication failed. Please try again.');",
                    true);
            }
        }
    }
}
