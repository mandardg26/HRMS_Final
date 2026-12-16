using HRMS.Interface;
using HRMS.Models;
using HRMS.Models.HRMS.Models;
using System;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class EmployeeUploadedDocuments : System.Web.UI.Page
    {
        IEmployeeUploadedDocument eds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindDocuments();
            }
        }

        public void BindDocuments()
        {
            eds = new EmployeeUploadedDocumentService();

            rptDocuments.DataSource = eds.GetEmployeeUploadedDocuments();

            rptDocuments.DataBind();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            OpenDocument(sender, "inline");
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            OpenDocument(sender, "attachment");
        }

        public void OpenDocument(object sender, string type)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            eds = new EmployeeUploadedDocumentService();

            var list = eds.GetEmployeeUploadedDocuments();

            EmployeeUploadedDocument d =
                list.FirstOrDefault(x => x.id == id);

            if (d != null)
            {
                string fileName = Path.GetFileName(d.FilePath);

                string path = Server.MapPath(
                    "~/App_Data/Uploads/" + fileName);

                if (!fileName.EndsWith(".pdf",
                    StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Only PDF files are supported";
                    return;
                }

                if (File.Exists(path))
                {
                    Response.Clear();

                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition",
                        type + "; filename=\"" + fileName + "\"");

                    Response.TransmitFile(path);

                    Response.End();
                }
                else
                {
                    lblMessage.Text = "File not found";
                }
            }
        }
    }
}