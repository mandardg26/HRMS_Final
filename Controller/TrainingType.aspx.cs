using HRMS.Interface;
using HRMS.Models;
using HRMS.TrainingServices;
using System;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TrainingType : System.Web.UI.Page
    {
        ITrainingTypeService service = new TrainingTypeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (IsPostBack)
            {
                hdnShowModal.Value = "0";
            }
            else
            {
                BindList();
            }
        }

        
        private void BindList()
        {
            rptTypes.DataSource = service.FetchAll();
            rptTypes.DataBind();
        }

        protected void rptTypes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditType")
            {
                TrainingTypeModel t = service.FetchAll().Find(x => x.TrainingTypeId == id);

                if (t != null)
                {
                    hdnId.Value = t.TrainingTypeId.ToString();
                    txtName.Text = t.TrainingTypeName;
                    txtDescription.Text = t.Description;

                    if (ddlStatus.Items.FindByValue(t.Status) != null)
                    {
                        ddlStatus.SelectedValue = t.Status;
                    }

                    litModalTitle.Text = "Edit Training Type";
                    hdnShowModal.Value = "1";
                }
            }
            else if (e.CommandName == "DeleteType")
            {
                if (!service.Delete(id))
                {
                    lblMessage.Text = "This training type is used by a training, so it cannot be deleted.";
                }
                else
                {
                    lblMessage.Text = "Training type deleted successfully.";
                }
            }

            BindList();
        }

      
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string status = ddlStatus.SelectedValue;

            int id = Convert.ToInt32(hdnId.Value);

            if (name == "")
            {
                lblModalMessage.Text = "Please enter the training type.";
                hdnShowModal.Value = "1";
                return;
            }

            bool result;

            if (id == 0)
            {
                result = service.Save(name, description, status);
            }
            else
            {
                result = service.Update(id, name, description, status);
            }

            if (!result)
            {
                lblModalMessage.Text = "A training type with this name already exists.";
                hdnShowModal.Value = "1";

                litModalTitle.Text = id > 0
                    ? "Edit Training Type"
                    : "Add Training Type";

                return;
            }

            Response.Redirect("~/Controller/TrainingType.aspx");
        }
    }
}
