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
    public partial class FetchOrg : System.Web.UI.Page
    {
        Service se=new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            ShowOrganizations();
        }

        protected void btnAddOrganization_Click(object sender, EventArgs e)
        {
            string logoPath = "";

            if (fuOrganizationLogo.HasFile)
            {
                string folderPath = Server.MapPath("~/Uploads/Organizations/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(fuOrganizationLogo.FileName);

                fuOrganizationLogo.SaveAs(Path.Combine(folderPath, fileName));

                logoPath = "~/Uploads/Organizations/" + fileName;
            }

            Organization org = new Organization()
            {
                OrganizationName = txtOrganizationName.Text,
                OrganizationDescription = txtOrganizationDescription.Text,
                OrganizationAddress = txtOrganizationAddress.Text,
                OrganizationPhone = txtOrganizationPhone.Text,
                OrganizationEmail = txtOrganizationEmail.Text,
                OrganizationLogo = logoPath
            };

            string msg = se.AddOrganization(org);

            ShowOrganizations();

            txtOrganizationName.Text = "";
            txtOrganizationDescription.Text = "";
            txtOrganizationAddress.Text = "";
            txtOrganizationPhone.Text = "";
            txtOrganizationEmail.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }

        void ShowOrganizations()
        {
            Repeater1.DataSource = se.ShowOrganizations();
            Repeater1.DataBind();
        }




    }
}