using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    
    public partial class AdminDocumentList : System.Web.UI.Page
    {
        IAdminDocument ads;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ads = new AdminDocumentService();
                BindDocuments();
            }
        }

        public void BindDocuments()
        {
            rptDocuments.DataSource = ads.GetAdminDocuments();
            rptDocuments.DataBind();
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int AdminDocId = Convert.ToInt32(btn.CommandArgument);

            ads = new AdminDocumentService();

            AdminDocument d = ads.GetAdminDocumentById(AdminDocId);

            if (d != null)
            {
                string fileName = Path.GetFileName(d.DocFile);

                string path = Server.MapPath(
                    "~/App_Data/AdminDocuments/" + fileName);

                if (File.Exists(path))
                {
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition",
                        "attachment; filename=\"" + fileName + "\"");

                    Response.TransmitFile(path);
                    Response.End();
                }
            }
        }


        protected void btnView_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int AdminDocId = Convert.ToInt32(btn.CommandArgument);

            ads = new AdminDocumentService();

            AdminDocument d = ads.GetAdminDocumentById(AdminDocId);

            if (d != null)
            {
                string fileName = Path.GetFileName(d.DocFile);

                string path = Server.MapPath(
                    "~/App_Data/AdminDocuments/" + fileName);

                if (File.Exists(path))
                {
                    Response.Clear();
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition",
                        "inline; filename=\"" + fileName + "\"");

                    Response.TransmitFile(path);
                    Response.End();
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int AdminDocId = Convert.ToInt32(btn.CommandArgument);

            ads = new AdminDocumentService();

            ads.DeleteAdminDocument(AdminDocId);

            ads = new AdminDocumentService();

            BindDocuments();
        }
    }
}