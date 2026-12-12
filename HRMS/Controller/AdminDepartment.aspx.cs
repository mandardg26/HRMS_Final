using System;
using System.Linq;
using System.Web.UI.WebControls;
using System.IO;
using System.Web;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfDocument = iTextSharp.text.Document;


namespace HRMS.Controller
{
    public partial class AdminDepartment : System.Web.UI.Page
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
            string status=DropDownList1.SelectedValue;
           
            var em = new Department()
            {
                DName=name,
                Status=status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddDepartment(em);


             Response.Write("<script>alert('" + msg+"');</script>");
            getDept();

        }


        public void getDept() {

            var vd = se.ShowDepartments();
            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            var em = new Department() {
                DepartmentId = int.Parse(ViewState["DepartmentId"].ToString()),
            DName = TextBox2.Text,
                Status = DropDownList2.SelectedValue,
            };
            string msg=se.EditDept(em);
            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            var em = new Department()
            {
                DepartmentId = int.Parse(btn.CommandArgument)
            };
            string msg=se.DelDept(em);
            getDept();


        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["DepartmentId"] = id;

            var vd = se.ShowDepartments();

            for (int i = 0; i < vd.Count; i++)
            {
                if (vd[i].DepartmentId == id)
                {
                    TextBox2.Text = vd[i].DName;
                    DropDownList2.SelectedValue = vd[i].Status;
                    break;
                }
            }
            ClientScript.RegisterStartupScript(
         this.GetType(),
         "popup",
         "window.addEventListener('load', function() { bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_department')).show(); });",
         true);




        }

        public void FilterDept()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterDepartments(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }


        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDept();
        }


        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDept();
        }


        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var departments = se.ShowDepartments();

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Departments");

                worksheet.Cell(1, 1).Value = "Department ID";
                worksheet.Cell(1, 2).Value = "Department Name";
                worksheet.Cell(1, 3).Value = "No. Of Employees";
                worksheet.Cell(1, 4).Value = "Status";
                worksheet.Cell(1, 5).Value = "Created By";
                worksheet.Cell(1, 6).Value = "Modified By";

                var header = worksheet.Range("A1:F1");
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                int row = 2;

                foreach (var d in departments)
                {
                    worksheet.Cell(row, 1).Value = d.DepartmentId;
                    worksheet.Cell(row, 2).Value = d.DName;
                    worksheet.Cell(row, 3).Value = d.NoOfEmployee;
                    worksheet.Cell(row, 4).Value = d.Status;
                    worksheet.Cell(row, 5).Value = d.CreatedBy;
                    worksheet.Cell(row, 6).Value = d.ModifiedBy;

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
                        "attachment;filename=DepartmentList.xlsx");

                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }



        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var departments = se.ShowDepartments();

            using (MemoryStream ms = new MemoryStream())
            {
                PdfDocument doc = new PdfDocument(PageSize.A4, 20, 20, 30, 30); 
                PdfWriter.GetInstance(doc, ms);

                doc.Open();

                Paragraph heading = new Paragraph(
                    "Department List",
                    FontFactory.GetFont(
                        FontFactory.HELVETICA_BOLD, 18));

                heading.Alignment = Element.ALIGN_CENTER;
                heading.SpacingAfter = 20;

                doc.Add(heading);

                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;

                string[] headers =
                {
            "ID", "Name", "Employees",
            "Status", "Created By", "Modified By"
        };

                foreach (string h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(
                        h,
                        FontFactory.GetFont(
                            FontFactory.HELVETICA_BOLD, 9,
                            BaseColor.WHITE)));

                    cell.BackgroundColor = new BaseColor(50, 80, 120);
                    cell.Padding = 6;

                    table.AddCell(cell);
                }

                foreach (var d in departments)
                {
                    table.AddCell(Convert.ToString(d.DepartmentId));
                    table.AddCell(Convert.ToString(d.DName));
                    table.AddCell(Convert.ToString(d.NoOfEmployee));
                    table.AddCell(Convert.ToString(d.Status));
                    table.AddCell(Convert.ToString(d.CreatedBy));
                    table.AddCell(Convert.ToString(d.ModifiedBy));
                }

                doc.Add(table);
                doc.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=DepartmentList.pdf");

                Response.BinaryWrite(ms.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }


    }
}