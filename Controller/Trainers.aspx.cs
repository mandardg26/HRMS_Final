using HRMS.Interface;
using HRMS.Models;
using HRMS.TrainingServices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Trainers : System.Web.UI.Page
    {

        ITrainerService service = new TrainerService();

        private const string PhotoFolder = "~/assets/img/profiles/";
        private const string DefaultPhoto = "~/assets/img/profiles/avatar-01.jpg";
        private const int MaxPhotoBytes = 2 * 1024 * 1024;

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
            rptTrainers.DataSource = service.fetchAll();
            rptTrainers.DataBind();
        }

       
        protected string PhotoUrl(object path)
        {
            string p = Convert.ToString(path);

            if (string.IsNullOrWhiteSpace(p))
            {
                return ResolveUrl(DefaultPhoto);
            }

            p = p.Trim();

            if (p.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return p;
            }

            if (p.StartsWith("~/"))
            {
                return ResolveUrl(p);
            }

            return ResolveUrl("~/" + p.TrimStart('/'));
        }

      
        protected void rptTrainers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTrainer")
            {
                TrainerModel t = service.fetchAll().Find(x => x.TrainerId == id);

                if (t != null)
                {
                    hdnId.Value = t.TrainerId.ToString();

                    txtFirstName.Text = t.FirstName;
                    txtLastName.Text = t.LastName;
                    txtRole.Text = t.Role;
                    txtEmail.Text = t.Email;
                    txtPhone.Text = t.Phone;
                    txtDescription.Text = t.Description;

                    if (ddlStatus.Items.FindByValue(t.Status) != null)
                    {
                        ddlStatus.SelectedValue = t.Status;
                    }

                    litModalTitle.Text = "Edit Trainer";
                    hdnShowModal.Value = "1";
                }
            }
            else if (e.CommandName == "DeleteTrainer")
            {
                if (!service.Delete(id))
                {
                    lblMessage.Text = "This trainer is used by a training, so it cannot be deleted.";
                }
                else
                {
                    lblMessage.Text = "Trainer deleted successfully.";
                }
            }

            BindList();
        }

      
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hdnId.Value);

            string error = ValidateTrainer();

            string photoPath = null;

            if (error == null && fuPhoto.HasFile)
            {
                error = SavePhoto(out photoPath);
            }

            if (error != null)
            {
                ShowModalAgain(error, id);
                return;
            }

          
            if (id > 0 && !fuPhoto.HasFile)
            {
                TrainerModel oldTrainer = service.fetchAll().Find(x => x.TrainerId == id);

                if (oldTrainer != null)
                {
                    photoPath = oldTrainer.ProfilePicture;
                }
            }

            TrainerModel t = new TrainerModel();

            t.TrainerId = id;
            t.FirstName = txtFirstName.Text.Trim();
            t.LastName = txtLastName.Text.Trim();
            t.Role = txtRole.Text.Trim();
            t.Email = txtEmail.Text.Trim();
            t.Phone = txtPhone.Text.Trim();
            t.Description = txtDescription.Text.Trim();
            t.Status = ddlStatus.SelectedValue;
            t.ProfilePicture = photoPath;

            bool result;

            if (id == 0)
            {
                result = service.Save(t);
            }
            else
            {
                result = service.Update(t);
            }

            if (!result)
            {
                ShowModalAgain("A trainer with this email already exists.", id);
                return;
            }

            Response.Redirect("~/Controller/Trainers.aspx");
        }

      
        private string ValidateTrainer()
        {
            if (txtFirstName.Text.Trim() == "")
            {
                return "Please enter the first name.";
            }

            if (!Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Please enter a valid email.";
            }

            if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^\d{7,15}$"))
            {
                return "Please enter a phone number with 7 to 15 digits.";
            }

            return null;
        }

        
        private string SavePhoto(out string relativePath)
        {
            relativePath = null;

            string ext = Path.GetExtension(fuPhoto.FileName).ToLowerInvariant();

            if (ext != ".jpg" && ext != ".jpeg" &&
                ext != ".png" && ext != ".gif")
            {
                return "Only JPG, PNG or GIF photos are allowed.";
            }

            if (fuPhoto.PostedFile.ContentLength > MaxPhotoBytes)
            {
                return "The photo must be 2 MB or smaller.";
            }

            string folder = Server.MapPath(PhotoFolder);

            Directory.CreateDirectory(folder);

            string fileName = "trainer_" + Guid.NewGuid().ToString("N") + ext;

            fuPhoto.SaveAs(Path.Combine(folder, fileName));

            relativePath = "assets/img/profiles/" + fileName;

            return null;
        }

       
        private void ShowModalAgain(string message, int id)
        {
            lblModalMessage.Text = message;

            hdnShowModal.Value = "1";

            litModalTitle.Text = id > 0
                ? "Edit Trainer"
                : "Add Trainer";

            BindList();
        }
    }
}