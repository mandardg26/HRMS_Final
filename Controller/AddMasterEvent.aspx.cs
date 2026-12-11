using System;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using HRMS.EventServices;

namespace HRMS.Controller
{
    public partial class AddMasterEvent : System.Web.UI.Page
    {
        private readonly EventTypeService service = new EventTypeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
                BindTypes();
        }

        private void BindTypes()
        {
            rptTypes.DataSource = service.GetAll();
            rptTypes.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string color = txtColor.Text.Trim();

            if (name.Length == 0 || !Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$"))
            {
                lblMessage.Text = "Please enter a name and choose a color.";
                return;
            }

            if (!service.Add(name, color))
            {
                lblMessage.Text = "This event type already exists.";
                return;
            }

            Response.Redirect("~/Controller/AddMasterEvent.aspx");
        }

        protected void rptTypes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteType") return;

            if (!service.Delete(Convert.ToInt32(e.CommandArgument)))
                lblMessage.Text = "This type is used by one or more events, so it cannot be deleted.";

            BindTypes();
        }
    }
}