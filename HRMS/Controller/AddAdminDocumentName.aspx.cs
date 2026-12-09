using System;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Controller
{
    public partial class AddAdminDocumentName : System.Web.UI.Page
    {
        IAdminDocName ads;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocName.Text))
            {
                lblMessage.Text = "Please enter document name";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            AdminDocName d = new AdminDocName()
            {
                DocName = txtDocName.Text.Trim()
            };

            ads = new AdminDocNameService();

            ads.AddAdminDocName(d);

            lblMessage.Text = "Document Name Added Successfully";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            txtDocName.Text = "";
        }
    }
}