using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfDocument = iTextSharp.text.Document;


namespace HRMS.Controller
{
    public partial class RoleAdmin : System.Web.UI.Page
    {
        Service se = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                
                getDept();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;
            string status = DropDownList1.SelectedValue;
            
            var em = new Roles()
            {
               RoleName=name,
                Status = status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddRoles(em);


            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            var em = new Roles()
            {
                RoleId = int.Parse(ViewState["RoleId"].ToString()),
                RoleName = TextBox2.Text,
                Status = DropDownList2.SelectedValue,
            };
            string msg = se.EditRoles(em);
            getDept();
        }

        public void getDept() {
            var dv = se.ShowRoles();
            Repeater1.DataSource = dv;
            Repeater1.DataBind();
        
        
        }

        public void FilterRole()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterRoles(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }

        protected void btnDelete_Click(object sender, EventArgs e) {

            LinkButton btn = (LinkButton)sender;

            var em = new Roles()
            {
                RoleId = int.Parse(btn.CommandArgument)
            };
            string msg = se.DelRoles(em);
            getDept();

        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["RoleId"] = id;

            var vd = se.ShowRoles();

            for (int i = 0; i < vd.Count; i++)
            {
                if (vd[i].RoleId == id)
                {
                    TextBox2.Text = vd[i].RoleName;
                    DropDownList2.SelectedValue = vd[i].Status;
                    break;
                }
            }
            ClientScript.RegisterStartupScript(
    this.GetType(),
    "OpenRoleModal",
    "window.addEventListener('load', function() {" +
    "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_department')).show();" +
    "});",
    true
);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRole();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRole();
        }



        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var roles = se.ShowRoles();

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Roles");

                // Headers
                worksheet.Cell(1, 1).Value = "Role ID";
                worksheet.Cell(1, 2).Value = "Role Name";
                worksheet.Cell(1, 3).Value = "Status";
                worksheet.Cell(1, 4).Value = "Created By";
                worksheet.Cell(1, 5).Value = "Modified By";

                // Header formatting
                var header = worksheet.Range("A1:E1");
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                int row = 2;

                foreach (var r in roles)
                {
                    worksheet.Cell(row, 1).Value = r.RoleId;
                    worksheet.Cell(row, 2).Value = r.RoleName;
                    worksheet.Cell(row, 3).Value = r.Status;
                    worksheet.Cell(row, 4).Value = r.CreatedBy;
                    worksheet.Cell(row, 5).Value = r.ModifiedBy;

                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (MemoryStream ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);

                    Response.Clear();
                    Response.ContentType =
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader(
                        "Content-Disposition",
                        "attachment;filename=RoleList.xlsx");

                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }


        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var roles = se.ShowRoles();

            using (MemoryStream ms = new MemoryStream())
            {
                PdfDocument doc = new PdfDocument(
                    PageSize.A4, 20, 20, 30, 30);

                PdfWriter.GetInstance(doc, ms);

                doc.Open();

                // Heading
                Paragraph heading = new Paragraph(
                    "Role List",
                    FontFactory.GetFont(
                        FontFactory.HELVETICA_BOLD, 18));

                heading.Alignment = Element.ALIGN_CENTER;
                heading.SpacingAfter = 20;

                doc.Add(heading);

                // Create table
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;

                string[] headers =
                {
            "Role ID",
            "Role Name",
            "Status",
            "Created By",
            "Modified By"
        };

                foreach (string h in headers)
                {
                    PdfPCell cell = new PdfPCell(
                        new Phrase(
                            h,
                            FontFactory.GetFont(
                                FontFactory.HELVETICA_BOLD,
                                9,
                                BaseColor.WHITE)));

                    cell.BackgroundColor =
                        new BaseColor(50, 80, 120);

                    cell.Padding = 6;

                    table.AddCell(cell);
                }

                // Add role records
                foreach (var r in roles)
                {
                    table.AddCell(Convert.ToString(r.RoleId));
                    table.AddCell(Convert.ToString(r.RoleName));
                    table.AddCell(Convert.ToString(r.Status));
                    table.AddCell(Convert.ToString(r.CreatedBy));
                    table.AddCell(Convert.ToString(r.ModifiedBy));
                }

                doc.Add(table);
                doc.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=RoleList.pdf");

                Response.BinaryWrite(ms.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }

    }
}