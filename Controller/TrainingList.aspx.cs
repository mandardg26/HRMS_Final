using HRMS.Interface;
using HRMS.TrainingServices;
using System;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TrainingList : System.Web.UI.Page
    {
        ITrainingService service = new TrainingService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindTraining();
            }
        }

       
        private void BindTraining()
        {
            rptTraining.DataSource = service.FetchAll();
            rptTraining.DataBind();
        }

        
        protected void rptTraining_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            LinkButton btn = (LinkButton)e.CommandSource;

            int id = int.Parse(btn.CommandArgument);

            bool msg = service.Delete(id);

            if (msg == true)
            {
                lblMessage.Text = "Training deleted successfully.";
            }
            else
            {
                lblMessage.Text = "Training could not be deleted.";
            }

            BindTraining();
        }
        }
    }
