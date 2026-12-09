using System;
using HRMS.Interface;
using HRMS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AddEmployeeDocumentName : System.Web.UI.Page
    {
        IEmployeeDocName eds;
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

            EmployeeDocName d = new EmployeeDocName()
            {
                DocName = txtDocName.Text.Trim()
            };

            eds = new EmployeeDocNameService();

            eds.AddEmployeeDocName(d);

            lblMessage.Text = "Document Name Added Successfully";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            txtDocName.Text = "";
        }
    }
}