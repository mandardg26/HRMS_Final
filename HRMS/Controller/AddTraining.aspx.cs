using HRMS.Models;
using HRMS.TrainingServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AddTraining : System.Web.UI.Page
    {

        TrainingService ts = new TrainingService();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Admin"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }


            if (!IsPostBack)
            {
                BindTrainers();
                BindTrainingTypes();
                BindEmployees();
            }
        }

             private void BindTrainers()
        {
            ddlTrainer.DataSource = ts.FetchTrainers();

            ddlTrainer.DataTextField = "Name";
            ddlTrainer.DataValueField = "Id";

            ddlTrainer.DataBind();

            ddlTrainer.Items.Insert(
                0,
                new ListItem("-- Select Trainer --", "0")
            );
        }

        

        private void BindTrainingTypes()
        {
            ddlTrainingType.DataSource = ts.FetchTrainingTypes();

            ddlTrainingType.DataTextField = "Name";
            ddlTrainingType.DataValueField = "Id";

            ddlTrainingType.DataBind();

            ddlTrainingType.Items.Insert(
                0,
                new ListItem("-- Select Training Type --", "0")
            );
        }

       

        private void BindEmployees()
        {
            ddlEmployee.DataSource = ts.FetchEmployees();

            ddlEmployee.DataTextField = "Name";
            ddlEmployee.DataValueField = "Id";

            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(
                0,
                new ListItem("-- Select Employee --", "0")
            );
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

             
                int trainerId;

                if (!int.TryParse(
                    ddlTrainer.SelectedValue,
                    out trainerId) || trainerId <= 0)
                {
                    lblMessage.Text = "Please Select Trainer.";
                    return;
                }

             
                int trainingTypeId;

                if (!int.TryParse(
                    ddlTrainingType.SelectedValue,
                    out trainingTypeId) || trainingTypeId <= 0)
                {
                    lblMessage.Text = "Please Select Training Type.";
                    return;
                }

                
                int userId;

                if (!int.TryParse(
                    ddlEmployee.SelectedValue,
                    out userId) || userId <= 0)
                {
                    lblMessage.Text = "Please Select Employee.";
                    return;
                }

              
                decimal cost;

                if (!decimal.TryParse(
                    txtTrainingCost.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out cost) || cost < 0)
                {
                    lblMessage.Text =
                        "Please Enter Valid Training Cost.";
                    return;
                }

             
                if (string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    lblMessage.Text =
                        "Please Enter Description.";
                    return;
                }

                // Validate Status
                if (ddlStatus.SelectedValue != "Active" &&
                    ddlStatus.SelectedValue != "Inactive")
                {
                    lblMessage.Text = "Please Select Status.";
                    return;
                }

             
                DateTime startDate;

                if (!DateTime.TryParseExact(
                    txtStartDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
                {
                    lblMessage.Text =
                        "Please Select Valid Start Date.";
                    return;
                }

                DateTime endDate;

                if (!DateTime.TryParseExact(
                    txtEndDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out endDate))
                {
                    lblMessage.Text =
                        "Please Select Valid End Date.";
                    return;
                }

               
                if (endDate < startDate)
                {
                    lblMessage.Text =
                        "End Date Cannot Be Before Start Date.";
                    return;
                }

               

                TrainingModel tm = new TrainingModel();

                tm.TrainerId = trainerId;

                tm.TrainingTypeId = trainingTypeId;

                tm.UserId = userId;

                tm.TrainingCost =
                    cost.ToString(CultureInfo.InvariantCulture);

                tm.Description =
                    txtDescription.Text.Trim();

                tm.Status =
                    ddlStatus.SelectedValue;

                tm.StartDate =
                    startDate.ToString("yyyy-MM-dd");

                tm.EndDate =
                    endDate.ToString("yyyy-MM-dd");

               
                string createdBy = Session["Admin"].ToString();

               

                bool result = ts.Save(tm, createdBy);

                if (result)
                {
                    lblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    lblMessage.Text =
                        "Training Added Successfully!";

                    ClearFields();
                }
                else
                {
                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblMessage.Text =
                        "Training Not Added!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblMessage.Text =
                    "Error: " + Server.HtmlEncode(ex.Message);
            }
        }

        

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();

            lblMessage.Text = "";
        }

        

        private void ClearFields()
        {
            ddlTrainer.SelectedIndex = 0;
            ddlTrainingType.SelectedIndex = 0;
            ddlEmployee.SelectedIndex = 0;

            txtTrainingCost.Text = "";
            txtDescription.Text = "";

            ddlStatus.SelectedIndex = 0;
            txtStartDate.Text = "";
            txtEndDate.Text = "";
        }


    }


    }
