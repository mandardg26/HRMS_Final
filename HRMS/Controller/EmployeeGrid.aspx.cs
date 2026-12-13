using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using ClosedXML.Excel;
using iTextSharp.text.pdf;

namespace HRMS.Controller
{


    public partial class EmployeeGrid : System.Web.UI.Page
    {

        Service se = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {       
                GetGridDesignations();
                getEmployeeGrid();
                GetEmployeeCount();

                GetRole();
                Getdesign();
                GetManager();
                GetDepartment();

                ApplyRoleVisibility(); 
            }
        }

        public void getEmployeeGrid()
        {
            var emp = se.ShowEmployees();
            var stats = se.GetEmployeeProjectStats();

            foreach (var e in emp)
            {
                foreach (var st in stats)
                {
                    if (e.UserId == st.UserId)
                    {
                        e.TotalProjects = st.TotalProjects;
                        e.DoneTasks = st.DoneTasks;
                        e.ProgressTasks = st.ProgressTasks;
                        e.TotalTasks = st.TotalTasks;
                        e.Productivity = st.Productivity;
                    }
                }
            }

            rptEmployeeGrid.DataSource = emp;
            rptEmployeeGrid.DataBind();
        }

        public void GetEmployeeCount()
        {
            var emp = se.GetEmployeesCount();

            lblTotalEmployees.Text = emp.TotalEmployees.ToString();
            lblActiveEmployees.Text = emp.ActiveEmployees.ToString();
            lblInactiveEmployees.Text = emp.InactiveEmployees.ToString();
            lblNewJoiners.Text = emp.NewJoiners.ToString();
        }


     



        public void GetGridDesignations()
        {
            var designations = se.ShowDesignationsEmp();

            ddlGridDesignation.DataSource = designations;
            ddlGridDesignation.DataTextField = "Name";
            ddlGridDesignation.DataValueField = "DesignationId";
            ddlGridDesignation.DataBind();

            ddlGridDesignation.Items.Insert(
                0, new ListItem("All Designations", ""));
        }
        protected void ddlGridDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {

            FilterEmployeeGrid();
        }
        protected void ddlGridSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeGrid();
        }

        public void FilterEmployeeGrid()
        {
            int? designationId = null;

            if (!string.IsNullOrEmpty(ddlGridDesignation.SelectedValue))
            {
                designationId = int.Parse(ddlGridDesignation.SelectedValue);
            }

            var emp = se.FilterEmployeeList(null, null, designationId, "All", "DESC");

            var stats = se.GetEmployeeProjectStats();

            foreach (var e in emp)
            {
                foreach (var st in stats)
                {
                    if (e.UserId == st.UserId)
                    {
                        e.TotalProjects = st.TotalProjects;
                        e.DoneTasks = st.DoneTasks;
                        e.ProgressTasks = st.ProgressTasks;
                        e.TotalTasks = st.TotalTasks;
                        e.Productivity = st.Productivity;
                    }
                }
            }

            rptEmployeeGrid.DataSource = emp;
            rptEmployeeGrid.DataBind();
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            string fname = txtFirstName.Text;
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
                Email = email,
                PasswordHash = password,
                PhoneNumber = phone,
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

            string msg = se.AddEmployee(emp);

            Session.Remove("EmployeeProfileImage");

            Response.Write("<script>alert('" + msg + "');</script>");

            getEmployeeGrid();
            GetEmployeeCount();
        }

        private List<Employees> GetEmployeeGridDataForExport()
        {
            int? designationId = null;

            if (!string.IsNullOrEmpty(ddlGridDesignation.SelectedValue))
            {
                designationId = int.Parse(ddlGridDesignation.SelectedValue);
            }

            var emp = se.FilterEmployeeList(
                null, null, designationId, "All", ddlGridSortBy.SelectedValue);

            var stats = se.GetEmployeeProjectStats();

            foreach (var e in emp)
            {
                foreach (var st in stats)
                {
                    if (e.UserId == st.UserId)
                    {
                        e.TotalProjects = st.TotalProjects;
                        e.DoneTasks = st.DoneTasks;
                        e.ProgressTasks = st.ProgressTasks;
                        e.TotalTasks = st.TotalTasks;
                        e.Productivity = st.Productivity;
                    }
                }
            }

            return emp;
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var employees = GetEmployeeGridDataForExport();

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Employee Grid");

                string[] headers =
                {
            "Employee ID", "Employee Name", "Email",
            "Phone", "Designation", "Department",
            "Joining Date", "Status", "Total Projects",
            "Done Tasks", "Progress Tasks", "Total Tasks",
            "Productivity"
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
                    ws.Cell(row, 3).Value = emp.Email;
                    ws.Cell(row, 4).Value = emp.PhoneNumber;
                    ws.Cell(row, 5).Value = emp.DesignationName;
                    ws.Cell(row, 6).Value = emp.DepartmentName;
                    ws.Cell(row, 7).Value = emp.DateOfJoining.ToString("dd-MM-yyyy");
                    ws.Cell(row, 8).Value = emp.Status;
                    ws.Cell(row, 9).Value = emp.TotalProjects;
                    ws.Cell(row, 10).Value = emp.DoneTasks;
                    ws.Cell(row, 11).Value = emp.ProgressTasks;
                    ws.Cell(row, 12).Value = emp.TotalTasks;
                    ws.Cell(row, 13).Value = emp.Productivity;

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
                        "attachment;filename=EmployeeGrid.xlsx");

                    Response.BinaryWrite(ms.ToArray());
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }

        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var employees = GetEmployeeGridDataForExport();

            using (MemoryStream ms = new MemoryStream())
            {
                iTextSharp.text.Document doc =
                    new iTextSharp.text.Document(
                        iTextSharp.text.PageSize.A3.Rotate(), 15, 15, 20, 20);

                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                doc.Add(new iTextSharp.text.Paragraph(
                    "Employee Grid",
                    iTextSharp.text.FontFactory.GetFont(
                        iTextSharp.text.FontFactory.HELVETICA_BOLD, 16)));

                doc.Add(new iTextSharp.text.Paragraph(" "));

                PdfPTable table = new PdfPTable(14);
                table.WidthPercentage = 100;

                string[] headers =
                {
            "Photo", "Employee ID", "Employee Name", "Email",
            "Phone", "Designation", "Department", "Joining Date",
            "Status", "Total Projects", "Done Tasks",
            "Progress Tasks", "Total Tasks", "Productivity"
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
                    string imagePath = Server.MapPath("~/" + (emp.ProfilePicture ?? ""));

                    if (!string.IsNullOrEmpty(emp.ProfilePicture)
                        && File.Exists(imagePath))
                    {
                        iTextSharp.text.Image photo =
                            iTextSharp.text.Image.GetInstance(imagePath);

                        photo.ScaleToFit(35f, 35f);

                        PdfPCell photoCell = new PdfPCell(photo);
                        photoCell.FixedHeight = 40f;
                        table.AddCell(photoCell);
                    }
                    else
                    {
                        table.AddCell("No Image");
                    }

                    table.AddCell(emp.UserId.ToString());
                    table.AddCell(emp.EmployeeName ?? "");
                    table.AddCell(emp.Email ?? "");
                    table.AddCell(emp.PhoneNumber ?? "");
                    table.AddCell(emp.DesignationName ?? "");
                    table.AddCell(emp.DepartmentName ?? "");
                    table.AddCell(emp.DateOfJoining.ToString("dd-MM-yyyy"));
                    table.AddCell(emp.Status ?? "");
                    table.AddCell(emp.TotalProjects.ToString());
                    table.AddCell(emp.DoneTasks.ToString());
                    table.AddCell(emp.ProgressTasks.ToString());
                    table.AddCell(emp.TotalTasks.ToString());
                    table.AddCell(emp.Productivity.ToString());
                }

                doc.Add(table);
                doc.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";

                Response.AddHeader("content-disposition",
                    "attachment;filename=EmployeeGrid.pdf");

                Response.BinaryWrite(ms.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }


        public void GetDepartment()
        {
            var v = se.DropDept();

            ddlDepartment.DataSource = v;
            ddlDepartment.DataTextField = "Dname";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
        }

        public void GetRole()
        {
            var v1 = se.ShowRoleEmp();

            ddlRole.DataSource = v1;
            ddlRole.DataTextField = "RoleName";
            ddlRole.DataValueField = "RoleId";
            ddlRole.DataBind();
        }

        public void Getdesign()
        {
            var v2 = se.ShowDesignationsEmp();

            ddlDesignation.DataSource = v2;
            ddlDesignation.DataTextField = "Name";
            ddlDesignation.DataValueField = "DesignationId";
            ddlDesignation.DataBind();
        }

        public void GetManager()
        {
            var v3 = se.ShowManagers();

            ddlManager.DataSource = v3;
            ddlManager.DataTextField = "EmployeeName";
            ddlManager.DataValueField = "UserId";
            ddlManager.DataBind();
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

   

protected void SaveProfileImage()
        {
            if (fuProfileImage.HasFile)
            {
                string fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(fuProfileImage.FileName);

                string path = Server.MapPath("~/Content/uploads/");

                fuProfileImage.SaveAs(path + fileName);

                Session["EmployeeProfileImage"] =
                    "Content/uploads/" + fileName;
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
    }

}
