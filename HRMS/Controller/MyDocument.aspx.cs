using HRMS.Interface;
using HRMS.Models;
using FileUpload = HRMS.Models.FileUpload;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class MyDocument : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["view"] != null)
                {
                    int id;

                    if (int.TryParse(Request.QueryString["view"], out id))
                    {
                        ViewDocument(id);
                    }

                    return;
                }

                if (Request.QueryString["download"] != null)
                {
                    int id;

                    if (int.TryParse(Request.QueryString["download"], out id))
                    {
                        DownloadDocument(id);
                    }

                    return;
                }

                BindDocuments();
            }
        }

        public void BindDocuments()
        {
            IFileUpload sr = new FileUploadService();

            string email = Session["Usession"].ToString();

            int UserId = sr.GetUserId(email);

            if (UserId <= 0)
            {
                return;
            }

            List<FileUpload> list = sr.GetFiles(UserId);

            rptMyDocuments.DataSource = list;
            rptMyDocuments.DataBind();
        }

        private void ViewDocument(int id)
        {
            IFileUpload sr = new FileUploadService();

            string email = Session["Usession"].ToString();

            int UserId = sr.GetUserId(email);

            FileUpload obj = sr.GetFileById(id, UserId);

            if (obj != null)
            {
                string folder = Server.MapPath("~/App_Data/Uploads/");
                string path = Path.Combine(folder, Path.GetFileName(obj.FilePath));

                if (File.Exists(path) &&
                    Path.GetExtension(path).ToLower() == ".pdf")
                {
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "inline");
                    Response.AddHeader("X-Content-Type-Options", "nosniff");
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    Response.Write("PDF file not found.");
                }
            }
            else
            {
                Response.Write("Document not found.");
            }


        }
        private void DownloadDocument(int id)
        {
            IFileUpload sr = new FileUploadService();

            string email = Session["Usession"].ToString();

            int UserId = sr.GetUserId(email);

            FileUpload obj = sr.GetFileById(id, UserId);

            if (obj != null)
            {
                string folder = Server.MapPath("~/App_Data/Uploads/");

                string FileName = Path.GetFileName(obj.FilePath);

                string path = Path.Combine(folder, FileName);

                if (File.Exists(path))
                {
                    Response.Clear();

                    Response.ContentType = "application/octet-stream";

                    Response.AddHeader("Content-Disposition",
                        "attachment; filename=\"" + Uri.EscapeDataString(FileName) + "\"");

                    Response.AddHeader("X-Content-Type-Options", "nosniff");

                    Response.TransmitFile(path);

                    Response.End();
                }
                else
                {
                    Response.Write("File not found.");
                }
            }
            else
            {
                Response.Write("Document not found.");
            }
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            IFileUpload sr = new FileUploadService();

            string email = Session["Usession"].ToString();

            int UserId = sr.GetUserId(email);

            IFileUpload fs = new FileUploadService();

            FileUpload obj = fs.GetFileById(id, UserId);

            if (obj != null)
            {
                string folder = Server.MapPath("~/App_Data/Uploads/");

                string FileName = Path.GetFileName(obj.FilePath);

                string path = Path.Combine(folder, FileName);

                IFileUpload ds = new FileUploadService();

                ds.DeleteFile(id, UserId);

                if (obj.FilePath == "~/App_Data/Uploads/" + FileName
                    && File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            BindDocuments();
        }
    }
}