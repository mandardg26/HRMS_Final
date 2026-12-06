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
        ICompanyLetter sr = new CompanyLetterService();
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
            string email = Session["usession"].ToString();
            List<CompanyLetter> list = sr.GetCompanyLetters(email);
            rptCompanyLetters.DataSource = list;
            rptCompanyLetters.DataBind();
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            string email = Session["Usession"].ToString();

            List<CompanyLetter> list = sr.GetCompanyLetters(email);

            CompanyLetter obj = list.FirstOrDefault(x => x.AdminDocId == id);

            if (obj != null)
            {
                string fileName = Path.GetFileName(obj.DocFile);

                string folderPath = Server.MapPath("~/App_Data/CompanyLetters/");

                string filePath = Path.Combine(folderPath, fileName);

                if (File.Exists(filePath))
                {
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";

                    Response.AddHeader("Content-Disposition",
                        "attachment; filename=\"" + fileName + "\"");

                    Response.TransmitFile(filePath);
                    Response.End();
                }
                else
                {
                    Response.Write("<script>alert('File not found');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Access denied');</script>");
            }
        }
    }
}