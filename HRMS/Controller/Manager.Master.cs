using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class Manager : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Manager"] != null)
            {
                Label1.Text = Session["Manager"].ToString();
            }
            else
            {
                Response.Write("<html><head><script>alert('You need To Login Again!!');window.location='" + ResolveUrl("~/Controller/Auth.aspx") + "';</script></head><body></body></html>");
                Response.End();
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