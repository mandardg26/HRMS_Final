using System;
using HRMS.Interface;
using System.Web.UI.WebControls;
using System.IO;
using HRMS.Models;
using System.Web;

namespace HRMS.Controller
{
    public partial class AdminFileUpload : System.Web.UI.Page
    {
        IAdminDocument ads;
        IAdminDocName dns;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
            Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                ads = new AdminDocumentService();
                BindEmployees();
                BindDocNames();
            }
        }
        public void BindEmployees()
        {
            ddlEmployee.DataSource = ads.GetEmployees();
            ddlEmployee.DataTextField = "Email";
            ddlEmployee.DataValueField = "Email";
            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0,
                new ListItem("Select Employee", "0"));
        }

        public void BindDocNames()
        {
            dns = new AdminDocNameService();

            rptDocNames.DataSource = dns.GetAdminDocNames();
            rptDocNames.DataBind();
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string[] docNames = Request.Form.GetValues("docName");

            if (ddlEmployee.SelectedValue == "0" ||
                docNames == null ||
                Request.Files.Count != docNames.Length)
            {
                lblMessage.Text = "Please select employee and documents.";
                return;
            }

            for (int i = 0; i < docNames.Length; i++)
            {
                HttpPostedFile file = Request.Files[i];

                if (file.ContentLength == 0 ||
                    Path.GetExtension(file.FileName).ToLower() != ".pdf")
                {
                    lblMessage.Text = "Please select PDF files in all rows.";
                    return;
                }
            }

            string path = Server.MapPath("~/App_Data/AdminDocuments/");
            Directory.CreateDirectory(path);

            for (int i = 0; i < docNames.Length; i++)
            {
                HttpPostedFile file = Request.Files[i];

                string fileName = Guid.NewGuid().ToString() + ".pdf";

                file.SaveAs(Path.Combine(path, fileName));

                AdminDocument d = new AdminDocument();

                d.Email = ddlEmployee.SelectedValue;
                d.DocName = docNames[i];
                d.DocFile = fileName;

                ads = new AdminDocumentService();
                ads.AddAdminDocument(d);
            }

            lblMessage.Text = "Documents uploaded successfully.";
        }
    }
}