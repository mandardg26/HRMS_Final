using HRMS.Interface;
using HRMS.Models;
using System.Linq;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeeDocumentNameList : System.Web.UI.Page
    {
        IEmployeeDocName eds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindDocNames();
            }
        }

        public void BindDocNames()
        {
            eds = new EmployeeDocNameService();

            rptDocNames.DataSource = eds.GetEmployeeDocNames();

            rptDocNames.DataBind();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int Id = Convert.ToInt32(btn.CommandArgument);

            eds = new EmployeeDocNameService();

            EmployeeDocName d = eds.GetEmployeeDocNameById(Id);

            if (d.Id == 0)
            {
                BindDocNames();
                return;
            }

            hfDocId.Value = d.Id.ToString();

            txtEditDocName.Text = d.DocName;

            lblEditMessage.Text = "";

            ScriptManager.RegisterStartupScript(this, GetType(),
                "EditModal",
                "setTimeout(function() { $('#edit_document').modal('show'); }, 500);",
                true);
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            int Id = Convert.ToInt32(hfDocId.Value);

            string DocName = txtEditDocName.Text.Trim();

            if (string.IsNullOrWhiteSpace(DocName))
            {
                lblEditMessage.Text = "Please enter document name";

                ScriptManager.RegisterStartupScript(this, GetType(),
                    "EditModal",
                    "setTimeout(function() { $('#edit_document').modal('show'); }, 500);",
                    true);

                return;
            }

            eds = new EmployeeDocNameService();

            var list = eds.GetEmployeeDocNames();

            if (list.Any(x => x.Id != Id &&
                x.DocName.Trim().Equals(DocName, StringComparison.OrdinalIgnoreCase)))
            {
                lblEditMessage.Text = "Document name already exists";

                ScriptManager.RegisterStartupScript(this, GetType(),
                    "EditModal",
                    "setTimeout(function() { $('#edit_document').modal('show'); }, 500);",
                    true);

                return;
            }

            EmployeeDocName d = new EmployeeDocName()
            {
                Id = Id,
                DocName = DocName
            };

            eds = new EmployeeDocNameService();

            eds.UpdateEmployeeDocName(d);

            BindDocNames();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int Id = Convert.ToInt32(btn.CommandArgument);

            eds = new EmployeeDocNameService();

            eds.DeleteEmployeeDocName(Id);

            BindDocNames();
        }
    }
}