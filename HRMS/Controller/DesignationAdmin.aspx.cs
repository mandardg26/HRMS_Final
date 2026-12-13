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
    public partial class DesignationAdmin : System.Web.UI.Page
    {
        Service se=new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getDept();
                GetDepartment();
                GetEditDepartment();
            }

        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Write("Admin Session is NULL");
                return;
            }
            string name = TextBox1.Text;
            int did = int.Parse(DropDownList1.SelectedValue);
            string status = DropDownList2.SelectedValue;

            var em = new Designation()
            {
                Name = name,
                DepartmentId=did,
                Status = status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddDesgns(em);


            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();

        }

        public void GetDepartment() {

            var dv = se.DropDept();
            DropDownList1.DataSource = dv;
            DropDownList1.DataTextField = "Dname";
            DropDownList1.DataValueField = "DepartmentId";
            DropDownList1.DataBind();

        
        }
        public void getDept()
        {
            var dv = se.Showdesignation();
            Repeater1.DataSource = dv;
            Repeater1.DataBind();


        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            var em = new Designation()
            {
                DesignationId = int.Parse(ViewState["DesignationId"].ToString()),
                Name = TextBox2.Text,
                DepartmentId = int.Parse(DropDownList4.SelectedValue),
                Status = DropDownList3.SelectedValue
            };

            string msg = se.EditDesgns(em);

            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;

            var em = new Designation()
            {
                DesignationId = int.Parse(btn.CommandArgument)
            };
            string msg = se.DelDesgns(em);
            getDept();

        }

        


        public void FilterDesignation()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterDesignations(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDesignation();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDesignation();
        }


        public void GetEditDepartment()
        {
            var dv = se.DropDept();
            DropDownList4.DataSource = dv;
            DropDownList4.DataTextField = "Dname";
            DropDownList4.DataValueField = "DepartmentId";
            DropDownList4.DataBind();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int id = int.Parse(btn.CommandArgument);

            ViewState["DesignationId"] = id;

            var vd = se.Showdesignation();

            for (int i = 0; i < vd.Count; i++)
            {
                if (vd[i].DesignationId == id)
                {
                    TextBox2.Text = vd[i].Name;
                    DropDownList4.SelectedValue = vd[i].DepartmentId.ToString();
                    DropDownList3.SelectedValue = vd[i].Status;
                    break;
                }
            }

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenDesignationModal",
                "window.addEventListener('load', function() {" +
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_designation')).show();" +
                "});",
                true
            );
        }



        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var designations = se.Showdesignation();

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Designations");

                // Headers
                worksheet.Cell(1, 1).Value = "Designation ID";
                worksheet.Cell(1, 2).Value = "Designation Name";
                worksheet.Cell(1, 3).Value = "Department";
                worksheet.Cell(1, 4).Value = "No. Of Employees";
                worksheet.Cell(1, 5).Value = "Status";

                // Header formatting
                var header = worksheet.Range("A1:E1");
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                int row = 2;

                foreach (var d in designations)
                {
                    worksheet.Cell(row, 1).Value = d.DesignationId;
                    worksheet.Cell(row, 2).Value = d.Name;
                    worksheet.Cell(row, 3).Value = d.DepartmentName;
                    worksheet.Cell(row, 4).Value = d.NoOfEmployee;
                    worksheet.Cell(row, 5).Value = d.Status;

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
                        "attachment;filename=DesignationList.xlsx");

                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }




        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var designations = se.Showdesignation();

            using (MemoryStream ms = new MemoryStream())
            {
                PdfDocument doc = new PdfDocument(
                    PageSize.A4, 20, 20, 30, 30);

                PdfWriter.GetInstance(doc, ms);

                doc.Open();

                // Heading
                Paragraph heading = new Paragraph(
                    "Designation List",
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
            "ID",
            "Designation",
            "Department",
            "Employees",
            "Status"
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

                // Add designation records
                foreach (var d in designations)
                {
                    table.AddCell(Convert.ToString(d.DesignationId));
                    table.AddCell(Convert.ToString(d.Name));
                    table.AddCell(Convert.ToString(d.DepartmentName));
                    table.AddCell(Convert.ToString(d.NoOfEmployee));
                    table.AddCell(Convert.ToString(d.Status));
                }

                doc.Add(table);
                doc.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=DesignationList.pdf");

                Response.BinaryWrite(ms.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }






    }
}