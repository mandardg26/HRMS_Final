using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace HRMS.Controller
{
    public partial class EmployeeListAdmin : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getEmp();
                GetRole();
                Getdesign();
                GetManager();
                GetDepartment();
                GetEmployeeCount();
                ApplyRoleVisibility();
            }
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            Page.Validate("AddEmployee");

            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(
                    this, this.GetType(), "OpenAddEmployeeModal",
                    "bootstrap.Modal.getOrCreateInstance(document.getElementById('add_employee')).show();",
                    true);
                return;
            }

            string fname = txtFirstName.Text.Trim();
            string lname = txtLastName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string phone = txtPhoneNumber.Text;
            int role = int.Parse(ddlRole.SelectedValue);
            int dept = int.Parse(ddlDepartment.SelectedValue);
            int desig = int.Parse(ddlDesignation.SelectedValue);
            string manager = ddlManager.SelectedValue;
            DateTime joining = DateTime.Parse(txtDateOfJoining.Text);
            DateTime dob = DateTime.Parse(txtDateOfBirth.Text);
            string gender = ddlGender.SelectedValue;
            string address = txtAddress.Text;
            string about = txtAbout.Text;
            string status = ddlStatus.SelectedValue;

            string imagePath = "Content/uploads/user1.jpg";

            if (fuProfileImage.HasFile)
            {
                SaveProfileImage();
            }

            if (Session["EmployeeProfileImage"] != null)
            {
                imagePath = Session["EmployeeProfileImage"].ToString();
            }

            var emp = new Employees()
            {
                FirstName = fname,
                LastName = lname,
                Email = email.Trim(),
                PasswordHash = password,
                PhoneNumber = phone.Trim(),
                RoleId = role,
                DepartmentId = dept,
                DesignationtId = desig,
                ReportingManager = manager,
                DateOfJoining = joining,
                DateOfBirth = dob,
                Gender = gender,
                Address = address,
                AboutEmployee = about,
                Status = status,
                ProfilePicture = imagePath,
                CreatedBy = Session["Admin"].ToString()
            };

            string msg = s.AddEmployee(emp);
            Session.Remove("EmployeeProfileImage");

            Response.Write("<script>alert('" + msg + "');</script>");
            getEmp();
            GetEmployeeCount();
        }



        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["EditUserId"] = id;

            Employees emp = s.GetEmployeeById(id);

            if (emp == null)
            {
                Response.Write("<script>alert('Employee not found');</script>");
                return;
            }

            txtEditFirstName.Text = emp.FirstName;
            txtEditLastName.Text = emp.LastName;
            txtEditEmail.Text = emp.Email;

            txtEditPhoneNumber.Text = emp.PhoneNumber;
            txtEditAddress.Text = emp.Address;
            txtEditAbout.Text = emp.AboutEmployee;

            txtEditDateOfJoining.Text = emp.DateOfJoining.ToString("yyyy-MM-dd");
            txtEditDateOfBirth.Text = emp.DateOfBirth.ToString("yyyy-MM-dd");

            txtEditPassword.Text = "";

            ViewState["EditProfileImage"] = emp.ProfilePicture;

            ddlEditRole.SelectedValue = emp.RoleId.ToString();

            ddlEditDepartment.SelectedValue =
                emp.DepartmentId.HasValue ? emp.DepartmentId.Value.ToString() : "0";

            ddlEditDesignation.SelectedValue =
                emp.DesignationtId.HasValue ? emp.DesignationtId.Value.ToString() : "0";

            ddlEditManager.SelectedValue =
                string.IsNullOrEmpty(emp.ReportingManager) ? "0" : emp.ReportingManager;

            ddlEditGender.SelectedValue = emp.Gender;
            ddlEditStatus.SelectedValue = emp.Status;

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenEditEmployeeModal",
                "window.addEventListener('load', function() {" +
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_employee')).show();" +
                "});",
                true
            );
        }

        protected void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            Page.Validate("EditEmployee");

            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(
                    this, this.GetType(), "OpenEditEmployeeModal",
                    "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_employee')).show();",
                    true);
                return;
            }

            int id = Convert.ToInt32(ViewState["EditUserId"]);

            string imagePath = ViewState["EditProfileImage"].ToString();

            var emp = new Employees()
            {
                UserId = id,
                FirstName = txtEditFirstName.Text.Trim(),
                LastName = txtEditLastName.Text,
                Email = txtEditEmail.Text.Trim(),
                PhoneNumber = txtEditPhoneNumber.Text.Trim(),
                RoleId = int.Parse(ddlEditRole.SelectedValue),
                DepartmentId = int.Parse(ddlEditDepartment.SelectedValue),
                DesignationtId = int.Parse(ddlEditDesignation.SelectedValue),
                ReportingManager = ddlEditManager.SelectedValue,
                DateOfJoining = DateTime.Parse(txtEditDateOfJoining.Text),
                DateOfBirth = DateTime.Parse(txtEditDateOfBirth.Text),
                Gender = ddlEditGender.SelectedValue,
                Address = txtEditAddress.Text,
                AboutEmployee = txtEditAbout.Text,
                Status = ddlEditStatus.SelectedValue,
                ProfilePicture = imagePath,
                ModifiedBy = Session["Admin"].ToString()
            };

            string msg = s.EditEmployee(emp);

            Response.Write("<script>alert('" + msg + "');</script>");

            getEmp();
            GetEmployeeCount();
        }


        public void getEmp()
        {

            var v = s.ShowEmployees();
            rptEmployees.DataSource = v;
            rptEmployees.DataBind();

        }

        public void GetDepartment()
        {
            var v = s.DropDept();

            ddlDepartment.DataSource = v;
            ddlDepartment.DataTextField = "Dname";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();

            ddlEditDepartment.DataSource = v;
            ddlEditDepartment.DataTextField = "Dname";
            ddlEditDepartment.DataValueField = "DepartmentId";
            ddlEditDepartment.DataBind();
        }


        public void GetRole()
        {
            var v1 = s.ShowRoleEmp();

            ddlRole.DataSource = v1;
            ddlRole.DataTextField = "RoleName";
            ddlRole.DataValueField = "RoleId";
            ddlRole.DataBind();

            ddlEditRole.DataSource = v1;
            ddlEditRole.DataTextField = "RoleName";
            ddlEditRole.DataValueField = "RoleId";
            ddlEditRole.DataBind();
        }

        public void Getdesign()
        {
            var v2 = s.ShowDesignationsEmp();
            ddlDesignation.DataSource = v2;
            ddlDesignation.DataTextField = "Name";
            ddlDesignation.DataValueField = "DesignationId";


            ddlFilterDesignation.DataSource = v2;
            ddlFilterDesignation.DataTextField = "Name";
            ddlFilterDesignation.DataValueField = "DesignationId";
            ddlFilterDesignation.DataBind();

            ddlFilterDesignation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All Designations", ""));
            ddlDesignation.DataBind();

            ddlEditDesignation.DataSource = v2;
            ddlEditDesignation.DataTextField = "Name";
            ddlEditDesignation.DataValueField = "DesignationId";
            ddlEditDesignation.DataBind();
        }

        public void GetManager()
        {
            var v3 = s.ShowManagers();

            ddlManager.DataSource = v3;
            ddlManager.DataTextField = "EmployeeName";
            ddlManager.DataValueField = "UserId";
            ddlManager.DataBind();

            ddlEditManager.DataSource = v3;
            ddlEditManager.DataTextField = "EmployeeName";
            ddlEditManager.DataValueField = "UserId";
            ddlEditManager.DataBind();
        }

        public void GetEmployeeCount()
        {
            var emp = s.GetEmployeesCount();

            lblTotalEmployees.Text = emp.TotalEmployees.ToString();
            lblActiveEmployees.Text = emp.ActiveEmployees.ToString();
            lblInactiveEmployees.Text = emp.InactiveEmployees.ToString();
            lblNewJoiners.Text = emp.NewJoiners.ToString();
        }

        protected void SaveProfileImage()
        {
            if (fuProfileImage.HasFile)
            {
                string fileName = Guid.NewGuid().ToString()
                    + System.IO.Path.GetExtension(fuProfileImage.FileName);

                string path = Server.MapPath("~/Content/uploads/");

                fuProfileImage.SaveAs(path + fileName);

                Session["EmployeeProfileImage"] = "Content/uploads/" + fileName;
            }
        }


        public void ApplyRoleVisibility()
        {
            if (ddlRole.SelectedValue == "3")
            {
                divDepartment.Visible = false;
                divDesignation.Visible = false;
                divManager.Visible = false;
            }
            else if (ddlRole.SelectedValue == "8")
            {
                divDepartment.Visible = true;
                divDesignation.Visible = true;
                divManager.Visible = false;
            }
            else if (ddlRole.SelectedValue == "10")
            {
                divDepartment.Visible = true;
                divDesignation.Visible = true;
                divManager.Visible = true;
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {

            SaveProfileImage();
            ApplyRoleVisibility();

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OpenModal",
                "window.onload = function() { " +
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('add_employee')).show(); };",
                true
            );
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Delete event called');</script>");

            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            var emp = new Employees()
            {
                UserId = id
            };

            string msg = s.DelEmployee(emp);

            Response.Write("<script>alert('" + msg + "');</script>");

            getEmp();
            GetEmployeeCount();
        }


        public void FilterEmployeeList()
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            int? designationId = null;

            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                startDate = DateTime.Parse(txtStartDate.Text);
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                endDate = DateTime.Parse(txtEndDate.Text);
            }

            if (!string.IsNullOrEmpty(ddlFilterDesignation.SelectedValue))
            {
                designationId = int.Parse(ddlFilterDesignation.SelectedValue);
            }

            string status = ddlFilterStatus.SelectedValue;
            string sort = ddlSortBy.SelectedValue;

            var v = s.FilterEmployeeList(startDate, endDate, designationId, status, sort);

            rptEmployees.DataSource = v;
            rptEmployees.DataBind();

        }

        protected void txtStartDate_TextChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlFilterDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        protected void ddlSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeList();
        }

        private List<Employees> GetEmployeeDataForExport()
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            int? designationId = null;

            if (!string.IsNullOrEmpty(txtStartDate.Text))
                startDate = DateTime.Parse(txtStartDate.Text);

            if (!string.IsNullOrEmpty(txtEndDate.Text))
                endDate = DateTime.Parse(txtEndDate.Text);

            if (!string.IsNullOrEmpty(ddlFilterDesignation.SelectedValue))
                designationId = int.Parse(ddlFilterDesignation.SelectedValue);

            string status = ddlFilterStatus.SelectedValue;
            string sort = ddlSortBy.SelectedValue;

            return s.FilterEmployeeList(
                startDate, endDate, designationId, status, sort);
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var employees = GetEmployeeDataForExport();

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Employee List");

                string[] headers =
                {
            "Employee ID", "Employee Name", "Department",
            "Email", "Phone Number", "Designation",
            "Date of Joining", "Status", "Reporting Manager",
            "Created By", "Modified By"
        };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int row = 2;

                foreach (var emp in employees)
                {
                    ws.Cell(row, 1).Value = emp.UserId;
                    ws.Cell(row, 2).Value = emp.EmployeeName;
                    ws.Cell(row, 3).Value = emp.DepartmentName;
                    ws.Cell(row, 4).Value = emp.Email;
                    ws.Cell(row, 5).Value = emp.PhoneNumber;
                    ws.Cell(row, 6).Value = emp.DesignationName;
                    ws.Cell(row, 7).Value = emp.DateOfJoining.ToString("dd-MM-yyyy");
                    ws.Cell(row, 8).Value = emp.Status;
                    ws.Cell(row, 9).Value = emp.ReportingManagerName;
                    ws.Cell(row, 10).Value = emp.CreatedBy;
                    ws.Cell(row, 11).Value = emp.ModifiedBy;

                    row++;
                }

                ws.Columns().AdjustToContents();

                using (MemoryStream ms = new MemoryStream())
                {
                    wb.SaveAs(ms);

                    Response.Clear();
                    Response.ContentType =
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader("content-disposition",
                        "attachment;filename=EmployeeList.xlsx");

                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }



        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var employees = GetEmployeeDataForExport();

            using (MemoryStream ms = new MemoryStream())
            {
                iTextSharp.text.Document doc =
                    new iTextSharp.text.Document(
                        iTextSharp.text.PageSize.A3.Rotate(), 15, 15, 20, 20);

                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                doc.Add(new iTextSharp.text.Paragraph(
                    "Employee List",
                    iTextSharp.text.FontFactory.GetFont(
                        iTextSharp.text.FontFactory.HELVETICA_BOLD, 16)));

                doc.Add(new iTextSharp.text.Paragraph(" "));

                PdfPTable table = new PdfPTable(12);
                table.WidthPercentage = 100;

                string[] headers =
                {
            "Photo", "Employee ID", "Employee Name", "Department",
            "Email", "Phone", "Designation", "Joining Date",
            "Status", "Reporting Manager", "Created By", "Modified By"
        };

                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new iTextSharp.text.Phrase(
                        header,
                        iTextSharp.text.FontFactory.GetFont(
                            iTextSharp.text.FontFactory.HELVETICA_BOLD, 7)));

                    cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    table.AddCell(cell);
                }

                foreach (var emp in employees)
                {
                    string imagePath = Server.MapPath(
                        "~/" + (emp.ProfilePicture ?? ""));

                    if (!string.IsNullOrEmpty(emp.ProfilePicture)
                        && File.Exists(imagePath))
                    {
                        iTextSharp.text.Image photo =
                            iTextSharp.text.Image.GetInstance(imagePath);

                        photo.ScaleToFit(35f, 35f);

                        PdfPCell photoCell = new PdfPCell(photo);
                        photoCell.FixedHeight = 40f;
                        photoCell.HorizontalAlignment =
                            iTextSharp.text.Element.ALIGN_CENTER;

                        table.AddCell(photoCell);
                    }
                    else
                    {
                        table.AddCell("No Image");
                    }

                    table.AddCell(emp.UserId.ToString());
                    table.AddCell(emp.EmployeeName ?? "");
                    table.AddCell(emp.DepartmentName ?? "");
                    table.AddCell(emp.Email ?? "");
                    table.AddCell(emp.PhoneNumber ?? "");
                    table.AddCell(emp.DesignationName ?? "");
                    table.AddCell(emp.DateOfJoining.ToString("dd-MM-yyyy"));
                    table.AddCell(emp.Status ?? "");
                    table.AddCell(emp.ReportingManagerName ?? "");
                    table.AddCell(emp.CreatedBy ?? "");
                    table.AddCell(emp.ModifiedBy ?? "");
                }

                doc.Add(table);
                doc.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";

                Response.AddHeader("content-disposition",
                    "attachment;filename=EmployeeList.pdf");

                Response.BinaryWrite(ms.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
    }
}