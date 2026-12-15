
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class Manager : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Manager"] != null && Session["UserId"] != null)
            {
                if (!IsPostBack)
                {
                    GetManagerDetails();
                }
            }
            else
            {
                Response.Redirect("~/Controller/Auth.aspx");
            }
        }

        public void GetManagerDetails()
        {
            Service sr = new Service();

            int userId = Convert.ToInt32(Session["UserId"]);

            var manager = sr.GetEmployeeById(userId);

            if (manager != null)
            {
                string name = manager.FirstName + " " + manager.LastName;

                string image = ResolveUrl("~/assets/img/profiles/avatar-12.jpg");

                if (!string.IsNullOrEmpty(manager.ProfilePicture))
                {
                    image = manager.ProfilePicture.StartsWith("~/")
                        ? ResolveUrl(manager.ProfilePicture)
                        : ResolveUrl("~/" + manager.ProfilePicture.TrimStart('/'));
                }

                imgManagerProfile.ImageUrl = image;
                imgManagerProfileLarge.ImageUrl = image;

                lblManagerName.Text = name;
                lblManagerEmail.Text = manager.Email;

                Label1.Text = name;
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Controller/Auth.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Controller/Auth.aspx");
        }
    }
}
