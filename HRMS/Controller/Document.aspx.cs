
using HRMS.Interface;
using HRMS.Models;
using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Document : System.Web.UI.Page
    {
        IFileUpload fileUploadService;
        IEmployeeDocName eds;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            Page.Form.Enctype = "multipart/form-data";

            fileUploadService = new FileUploadService();

            txtEmail.Text = Session["Usession"].ToString();

            if (!IsPostBack)
            {
                BindDocNames();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlDocName.SelectedValue)
    || !fileDocument.HasFile)
            {
                lblMsg.Text = "Please enter all details";
                return;
            }

            int userId = fileUploadService.GetUserId(Session["Usession"].ToString());

            if (userId == 0)
            {
                lblMsg.Text = "User not found";
                return;
            }

            SaveDocument(ddlDocName.SelectedValue,
      fileDocument.PostedFile, userId);

            // Save additional document rows
            string[] docNames = Request.Form.GetValues("docName");

            int index = 0;

            for (int i = 0; i < Request.Files.Count; i++)
            {
                if (Request.Files.GetKey(i) == "docFile")
                {
                    HttpPostedFile file = Request.Files[i];

                    if (docNames != null &&
                        index < docNames.Length &&
                        file.ContentLength > 0 &&
                        !string.IsNullOrWhiteSpace(docNames[index]))
                    {
                        SaveDocument(docNames[index], file, userId);
                    }

                    index++;
                }
            }

            lblMsg.Text = "File uploaded successfully";
            lblMsg.ForeColor = System.Drawing.Color.Green;

            ddlDocName.ClearSelection();
        }

        private void SaveDocument(string docName,
            HttpPostedFile file, int userId)
        {
            string extension = Path.GetExtension(file.FileName);

            if (!extension.Equals(".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Only PDF files are allowed");
            }

            string filename = Guid.NewGuid().ToString() + extension;

            string folder = Server.MapPath("~/App_Data/Uploads/");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string filepath = "~/App_Data/Uploads/" + filename;

            file.SaveAs(Server.MapPath(filepath));

            HRMS.Models.FileUpload f =
                new HRMS.Models.FileUpload();

            f.FileName = docName;
            f.FilePath = filepath;
            f.UserId = userId;

            fileUploadService.UploadFile(f);
        }

        public void BindDocNames()
        {
            eds = new EmployeeDocNameService();

            ddlDocName.DataSource = eds.GetEmployeeDocNames();
            ddlDocName.DataTextField = "DocName";
            ddlDocName.DataValueField = "DocName";
            ddlDocName.DataBind();
        }
    }
}