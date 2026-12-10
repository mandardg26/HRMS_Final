using System;
using HRMS.Interface;
using HRMS.Models;
using System.Linq;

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

            eds = new EmployeeDocNameService();

            var list = eds.GetEmployeeDocNames();

            if (list.Any(x => x.DocName.Trim().Equals(
                txtDocName.Text.Trim(),
                StringComparison.OrdinalIgnoreCase)))
            {
                lblMessage.Text = "Document Name Already Exists";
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