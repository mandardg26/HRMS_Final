using HRMS.Interface;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Resignation : System.Web.UI.Page
    {
        IResignation rs;  // Add this line

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                rs = new ResignationService();
                BindResignation();
                BindEmployees();
            }
        }

        public void BindResignation()
        {
            rptResignation.DataSource = rs.GetResignation();
            rptResignation.DataBind();
        }


        public void BindEmployees()
        {
            ddlEmployee.DataSource = rs.GetEmployees();

            ddlEmployee.DataTextField = "EmployeeName";

            ddlEmployee.DataValueField = "UserId";

            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("Select Employee", "0"));
        }
        protected void btnAddResignation_Click(object sender, EventArgs e)
        {
            lblAddMessage.Text = "";

            if (ddlEmployee.SelectedValue == "0")
            {
                lblAddMessage.Text = "Please select employee.";
                ScriptManager.RegisterStartupScript(this, GetType(),
    "AddModal",
    "setTimeout(function() { $('#new_resignation').modal('show'); }, 500);",
    true);
                return;
            }

            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };

            DateTime noticeDate;
            DateTime resignDate;

            if (!DateTime.TryParseExact(txtNoticeDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out noticeDate))
            {
                lblAddMessage.Text = "Please enter valid notice date.";
                ScriptManager.RegisterStartupScript(this, GetType(),
    "AddModal",
    "setTimeout(function() { $('#new_resignation').modal('show'); }, 500);",
    true);
                return;
            }

            if (!DateTime.TryParseExact(txtResignDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out resignDate))
            {
                lblAddMessage.Text = "Please enter valid resignation date.";
                ScriptManager.RegisterStartupScript(this, GetType(),
      "AddModal",
      "setTimeout(function() { $('#new_resignation').modal('show'); }, 500);",
      true);
                return;
            }

            if (resignDate < noticeDate)
            {
                lblAddMessage.Text = "Resignation date cannot be before notice date.";
                ScriptManager.RegisterStartupScript(this, GetType(),
    "AddModal",
    "setTimeout(function() { $('#new_resignation').modal('show'); }, 500);",
    true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReason.Text) ||
                txtReason.Text.Trim().Length > 500)
            {
                lblAddMessage.Text = "Please enter a reason up to 500 characters.";
                ScriptManager.RegisterStartupScript(this, GetType(),
     "AddModal",
     "setTimeout(function() { $('#new_resignation').modal('show'); }, 500);",
     true);
                return;
            }

            HRMS.Models.Resignation r = new HRMS.Models.Resignation();

            r.UserId = Convert.ToInt32(ddlEmployee.SelectedValue);
            r.NoticeDate = noticeDate;
            r.ResignDate = resignDate;
            r.Reason = txtReason.Text.Trim();

            rs = new ResignationService();

            rs.AddResignation(r);

            Response.Redirect("Resignation.aspx");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            rs = new ResignationService();

            HRMS.Models.Resignation r = rs.GetResignationById(id);

            hfResignationId.Value = r.ResignationId.ToString();

            txtEditEmployee.Text = r.EmployeeName;

            txtEditNoticeDate.Text = r.NoticeDate.ToString("dd-MM-yyyy");

            txtEditResignDate.Text = r.ResignDate.ToString("dd-MM-yyyy");

            txtEditReason.Text = r.Reason;

            ScriptManager.RegisterStartupScript(this, GetType(),
                "EditModal",
                "setTimeout(function() { $('#edit_resignation').modal('show'); }, 500);",
                true);
        }



        protected void btnUpdateResignation_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfResignationId.Value);

            rs = new ResignationService();

            HRMS.Models.Resignation r = rs.GetResignationById(id);

            r.NoticeDate = DateTime.ParseExact(txtEditNoticeDate.Text.Trim(),
                "dd-MM-yyyy", CultureInfo.InvariantCulture);

            r.ResignDate = DateTime.ParseExact(txtEditResignDate.Text.Trim(),
                "dd-MM-yyyy", CultureInfo.InvariantCulture);

            r.Reason = txtEditReason.Text.Trim();

            rs = new ResignationService();

            rs.UpdateResignation(r);

            Response.Redirect("Resignation.aspx");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            hfDeleteResignationId.Value = btn.CommandArgument;

            ScriptManager.RegisterStartupScript(this, GetType(),
                "DeleteModal",
                "setTimeout(function() { $('#delete_modal').modal('show'); }, 500);",
                true);
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfDeleteResignationId.Value);

            rs = new ResignationService();

            rs.DeleteResignation(id);

            Response.Redirect("Resignation.aspx");
        }
    }
}

