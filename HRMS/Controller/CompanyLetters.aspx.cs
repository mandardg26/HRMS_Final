using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class CompanyLetters : System.Web.UI.Page
    {
        ICompanyLetter sr;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindCompanyLetter();
            }
        }

        public void BindCompanyLetter()
        {
            sr = new CompanyLetterService();

            string email = Session["Usession"].ToString();

            List<CompanyLetter> list = sr.GetCompanyLetters(email);

            rptCompanyLetters.DataSource = list;

            rptCompanyLetters.DataBind();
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
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            string email = Session["Usession"].ToString();

            sr = new CompanyLetterService();

            List<CompanyLetter> list = sr.GetCompanyLetters(email);

            CompanyLetter obj =
                list.FirstOrDefault(x => x.AdminDocId == id);

            if (obj != null)
            {
                string fileName = Path.GetFileName(obj.DocFile);

                string folderPath =
                    Server.MapPath("~/App_Data/AdminDocuments/");

                string filePath =
                    Path.Combine(folderPath, fileName);

                if (File.Exists(filePath))
                {
                    Response.Clear();

                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition",
                        type + "; filename=\"" + fileName + "\"");

                    Response.TransmitFile(filePath);

                    Response.End();
                }
                else
                {
                    Response.Write(
                        "<script>alert('File not found');</script>");
                }
            }
            else
            {
                Response.Write(
                    "<script>alert('Access denied');</script>");
            }
        }
    }
}