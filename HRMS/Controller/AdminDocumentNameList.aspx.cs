using HRMS.Interface;
using HRMS.Models;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminDocumentNameList : System.Web.UI.Page
    {
        IAdminDocName ads;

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
            ads = new AdminDocNameService();

            rptDocNames.DataSource = ads.GetAdminDocNames();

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

            ads = new AdminDocNameService();

            AdminDocName d = ads.GetAdminDocNameById(Id);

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

            ads = new AdminDocNameService();

            ads.DeleteAdminDocName(Id);

            BindDocNames();
        }
    }
}