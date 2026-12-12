using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Termination : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindTermination();
                BindEmployees();
            }

        }

        private void BindTermination()
        {
            ITermination sr = new TerminationService();

            List<HRMS.Models.Termination> list = sr.GetTermination();

            rptTermination.DataSource = list;
            rptTermination.DataBind();
        }

        private void BindEmployees()
        {
            ITermination sr = new TerminationService();

            ddlEmployee.DataSource = sr.GetEmployees();

            ddlEmployee.DataTextField = "EmployeeName";

            ddlEmployee.DataValueField = "UserId";

            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0, new ListItem("Select", ""));
        }

        protected void btnAddTermination_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (ddlEmployee.SelectedValue == "" ||
                ddlTerminationType.SelectedValue == "" ||
                txtAddNoticeDate.Text == "" ||
                txtAddResignDate.Text == "")
            {
                Response.Write("<script>alert('Please enter all details');</script>");
                return;
            }

            int UserId = Convert.ToInt32(ddlEmployee.SelectedValue);
            string TerminationType = ddlTerminationType.SelectedValue;
            string Reason = txtAddReason.Text;

            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };

            DateTime NoticeDate;
            DateTime ResignDate;

            if (!DateTime.TryParseExact(txtAddNoticeDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out NoticeDate) ||
                !DateTime.TryParseExact(txtAddResignDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out ResignDate))
            {
                Response.Write("<script>alert('Please enter valid dates');</script>");
                return;
            }
            HRMS.Models.Termination obj = new HRMS.Models.Termination()
            {
                UserId = UserId,
                Terminationtype = TerminationType,
                NoticeDate = NoticeDate,
                ResignDate = ResignDate,
                Reason = Reason
            };

            ITermination sr = new TerminationService();

            sr.AddTremination(obj);

            BindTermination();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
           
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            int TerminationId = Convert.ToInt32(btn.CommandArgument);

            ITermination sr = new TerminationService();

            HRMS.Models.Termination t = sr.GetTerminationById(TerminationId);

            if (t.Terminationid == 0)
            {
                return;
            }

            hfTerminationId.Value = t.Terminationid.ToString();

            txtEditEmployee.Text = t.EmployeeName;

            ddlEditTerminationType.SelectedValue = t.Terminationtype;

            txtEditNoticeDate.Text = t.NoticeDate.ToString("dd/MM/yyyy");

            txtEditResignDate.Text = t.ResignDate.ToString("dd/MM/yyyy");

            txtEditReason.Text = t.Reason;
            ClientScript.RegisterStartupScript(this.GetType(),
                "EditModal",
                "window.addEventListener('load', function() { $('#edit_termination').modal('show'); });",
                true);
        }


        protected void btnEditTermination_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            int id = Convert.ToInt32(hfTerminationId.Value);

            ITermination sr = new TerminationService();

            HRMS.Models.Termination t = sr.GetTerminationById(id);

            if (t.Terminationid == 0)
            {
                return;
            }

            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };

            DateTime NoticeDate;
            DateTime ResignDate;

            if (ddlEditTerminationType.SelectedValue == "" ||
                !DateTime.TryParseExact(txtEditNoticeDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out NoticeDate) ||
                !DateTime.TryParseExact(txtEditResignDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out ResignDate))
            {
                Response.Write("<script>alert('Please enter valid details');</script>");
                return;
            }

            if (ResignDate < NoticeDate)
            {
                Response.Write("<script>alert('Please check resignation date');</script>");
                return;
            }

            t.Terminationtype = ddlEditTerminationType.SelectedValue;
            t.NoticeDate = NoticeDate;
            t.ResignDate = ResignDate;
            t.Reason = txtEditReason.Text;

            sr.UpdateTermination(t);

            BindTermination();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            LinkButton btn = (LinkButton)sender;

            hfDeleteTerminationId.Value = btn.CommandArgument;

            ScriptManager.RegisterStartupScript(this, GetType(),
                "DeleteModal",
                "setTimeout(function() { $('#delete_modal').modal('show'); }, 500);",
                true);
        }

        protected void btnDeleteTermination_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            int TerminationId;

            if (!int.TryParse(hfDeleteTerminationId.Value, out TerminationId))
            {
                return;
            }

            ITermination sr = new TerminationService();

            sr.DeleteTermination(TerminationId);

            BindTermination();
        }
    }
}

