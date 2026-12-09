using System;
using HRMS.Interface;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web.UI;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Controller
{
    public partial class Promotion : System.Web.UI.Page
    {
        IPromotion ps;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ps = new PromotionService();
                BindPromotion();
                BindEmployees();
            }

        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = Convert.ToInt32(btn.CommandArgument);

            ps = new PromotionService();

            HRMS.Models.Promotion p = ps.GetPromotionById(id);

            if (p.PromotionId == 0)
            {
                return;
            }

            hfPromotionId.Value = p.PromotionId.ToString();

            txtEditEmployee.Text = p.EmployeeName;
            txtEditDesignationFrom.Text = p.DesignationFrom;
            txtEditDesignationTo.Text = p.DesignationTo;
            txtEditPromotionDate.Text = p.Date.ToString("dd-MM-yyyy");

            ScriptManager.RegisterStartupScript(this, GetType(),
                "EditModal",
                "setTimeout(function() { $('#edit_promotion').modal('show'); }, 500);",
                true);
        }
        protected void btnUpdatePromotion_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfPromotionId.Value);

            string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "yyyy-MM-dd" };

            DateTime date;

            if (!DateTime.TryParseExact(txtEditPromotionDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date) ||
                string.IsNullOrWhiteSpace(txtEditDesignationFrom.Text) ||
                string.IsNullOrWhiteSpace(txtEditDesignationTo.Text) ||
                txtEditDesignationFrom.Text.Length > 100 ||
                txtEditDesignationTo.Text.Length > 100)
            {
                lblEditMessage.Text = "Please enter valid promotion details.";

                ScriptManager.RegisterStartupScript(this, GetType(),
                    "EditModal",
                    "setTimeout(function() { $('#edit_promotion').modal('show'); }, 500);",
                    true);

                return;
            }

            ps = new PromotionService();

            HRMS.Models.Promotion p = ps.GetPromotionById(id);

            if (p.PromotionId == 0)
            {
                return;
            }

            p.DesignationFrom = txtEditDesignationFrom.Text.Trim();
            p.DesignationTo = txtEditDesignationTo.Text.Trim();
            p.Date = date;

            ps = new PromotionService();

            ps.UpdatePromotion(p);

            Response.Redirect("Promotion.aspx");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            hfDeletePromotionId.Value = btn.CommandArgument;

            ScriptManager.RegisterStartupScript(this, GetType(),
                "DeleteModal",
                "setTimeout(function() { $('#delete_modal').modal('show'); }, 500);",
                true);
        }
        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfDeletePromotionId.Value);

            ps = new PromotionService();

            ps.DeletePromotion(id);

            Response.Redirect("Promotion.aspx");
        }

        protected void btnAddPromotion_Click(object sender, EventArgs e)
        {
            string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "yyyy-MM-dd" };

            DateTime date;

            if (ddlEmployee.SelectedValue == "0" ||
                string.IsNullOrWhiteSpace(txtDesignationFrom.Text) ||
                string.IsNullOrWhiteSpace(txtDesignationTo.Text) ||
                txtDesignationFrom.Text.Length > 100 ||
                txtDesignationTo.Text.Length > 100 ||
                !DateTime.TryParseExact(txtPromotionDate.Text.Trim(),
                formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
            {
                lblAddMessage.Text = "Please enter valid promotion details.";

                ScriptManager.RegisterStartupScript(this, GetType(),
                    "AddModal",
                    "setTimeout(function() { $('#new_promotion').modal('show'); }, 500);",
                    true);

                return;
            }

            HRMS.Models.Promotion p = new HRMS.Models.Promotion();

            p.UserID = Convert.ToInt32(ddlEmployee.SelectedValue);
            p.DesignationFrom = txtDesignationFrom.Text.Trim();
            p.DesignationTo = txtDesignationTo.Text.Trim();
            p.Date = date;

            ps = new PromotionService();

            ps.AddPromotion(p);

            Response.Redirect("Promotion.aspx");
        }

        public void BindPromotion()
        {
            rptPromotion.DataSource = ps.GetPromotion();
            rptPromotion.DataBind();
        }


        public void BindEmployees()
        {
            ddlEmployee.DataSource = ps.GetEmployees();
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserID";
            ddlEmployee.DataBind();
            ddlEmployee.Items.Insert(0, new ListItem("Select Employee", "0"));
        }
    }
}