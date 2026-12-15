using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] != null && Session["UserId"] != null)
            {
                if (!IsPostBack)
                {
                    GetAdminDetails();
                }
            }
            else
            {
                Response.Redirect("~/Controller/Auth.aspx");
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

        public void GetAdminDetails()
        {
            Service sr = new Service();

            int userId = Convert.ToInt32(Session["UserId"]);

            var admin = sr.GetEmployeeById(userId);

            if (admin != null)
            {
                string name = admin.FirstName + " " + admin.LastName;

                string image = "~/assets/img/profiles/avatar-12.jpg";

                if (!string.IsNullOrEmpty(admin.ProfilePicture))
                {
                    image = admin.ProfilePicture.StartsWith("~/")
                        ? ResolveUrl(admin.ProfilePicture)
                        : ResolveUrl("~/" + admin.ProfilePicture.TrimStart('/'));
                }

                lblAdminName.Text = name;
                lblAdminEmail.Text = admin.Email;

                imgAdminProfile.ImageUrl = image;
                imgAdminProfileLarge.ImageUrl = image;

                lblMobileAdminName.Text = name;
                lblMobileAdminEmail.Text = admin.Email;
                imgMobileAdminProfile.ImageUrl = image;
            }
        }
    }
}