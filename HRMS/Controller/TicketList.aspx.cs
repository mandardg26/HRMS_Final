
using HRMS.Models;
using HRMS.TicketServices;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TicketList : Page
    {
        TicketService ts = new TicketService();

        protected string ApiBase = "";
        protected string Token = "";
        protected string IsAdmin = "false";
        protected string EmployeeId = "0";

        

        protected void Page_Load(object sender, EventArgs e)
        {
            bool admin = IsAdminUser();

            bool loggedIn = admin || Session["EmployeeId"] != null;

            if (!loggedIn)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            string api = System.Configuration.ConfigurationManager
                .AppSettings["TicketApiUrl"] ?? "";

            ApiBase = HttpUtility.JavaScriptStringEncode(
                api.TrimEnd('/'));

            Token = HttpUtility.JavaScriptStringEncode(
                Convert.ToString(Session["Token"]));

            IsAdmin = admin ? "true" : "false";

            EmployeeId = Session["EmployeeId"] == null
                ? "0"
                : Convert.ToString(Session["EmployeeId"]);

            if (!IsPostBack)
            {
                BindAssignUsers();
                LoadTickets();
                LoadSummary();
            }
        }

       

        private bool IsAdminUser()
        {
            return Session["Admin"] != null ||
                   Session["Manager"] != null;
        }

        private int CurrentEmployeeId()
        {
            if (Session["EmployeeId"] != null)
                return Convert.ToInt32(Session["EmployeeId"]);

            return 0;
        }

        private int? CurrentFilterEmployeeId()
        {
            if (IsAdminUser())
                return null;

            if (Session["EmployeeId"] != null)
                return CurrentEmployeeId();

            return null;
        }

       

        private void BindAssignUsers()
        {
            ddlAssignTo.DataSource = ts.FetchUsers();

            ddlAssignTo.DataTextField = "EmployeeName";
            ddlAssignTo.DataValueField = "EmployeeId";

            ddlAssignTo.DataBind();
        }

        

        private void LoadTickets()
        {
            DataTable dt = ts.FetchAll(
                ddlPriority.SelectedValue,
                ddlStatus.SelectedValue,
                ddlSort.SelectedValue,
                CurrentFilterEmployeeId()
            );

            rptTickets.DataSource = dt;
            rptTickets.DataBind();

            lblEmpty.Visible = dt.Rows.Count == 0;
        }

        

        private void LoadSummary()
        {
            DataTable dt = ts.FetchSummary(
                CurrentFilterEmployeeId()
            );

            if (dt.Rows.Count > 0)
            {
                lblTotal.Text = Convert.ToString(
                    dt.Rows[0]["TotalTickets"]);

                lblInProgress.Text = Convert.ToString(
                    dt.Rows[0]["InProgressTickets"]);

                lblHigh.Text = Convert.ToString(
                    dt.Rows[0]["HighPriorityTickets"]);

                lblLow.Text = Convert.ToString(
                    dt.Rows[0]["LowPriorityTickets"]);
            }
            else
            {
                lblTotal.Text = "0";
                lblInProgress.Text = "0";
                lblHigh.Text = "0";
                lblLow.Text = "0";
            }
        }

        

        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadTickets();
        }

        

        protected string PriorityClass(object priority)
        {
            string value = Convert.ToString(priority).ToLower();

            if (value == "high")
                return "p-high";

            if (value == "low")
                return "p-low";

            return "p-medium";
        }

        

        protected string StatusClass(object status)
        {
            string value = Convert.ToString(status).ToLower();

            if (value == "raised")
                return "s-raised";

            if (value == "assigned")
                return "s-assigned";

            if (value == "in progress")
                return "s-progress";

            if (value == "solution provided")
                return "s-solution";

            if (value == "reopened")
                return "s-reopened";

            if (value == "closed")
                return "s-closed";

            return "s-raised";
        }

       

        protected bool CanChange(object status, object raisedBy)
        {
            if (IsAdminUser())
                return true;

            int raisedEmployee = 0;

            int.TryParse(Convert.ToString(raisedBy),
                out raisedEmployee);

            return Convert.ToString(status) == "Raised" &&
                   raisedEmployee == CurrentEmployeeId();
        }

        

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            ClearAddForm();

            litAddTitle.Text = "Add New Ticket";
            hdnTicketId.Value = "0";

            btnSave.Text = "Submit Ticket";

            lblAddMessage.Text = "";

            pnlAdd.Visible = true;
        }

        

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string subject = txtSubject.Text.Trim();
                string description = txtDescription.Text.Trim();
                string priority = ddlNewPriority.SelectedValue;

                if (subject == "" || description == "")
                {
                    lblAddMessage.Text =
                        "Please enter subject and description.";

                    pnlAdd.Visible = true;
                    return;
                }

                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                if (ticketId == 0)
                {
                    

                    ts.Create(
                        subject,
                        "General",
                        subject,
                        description,
                        priority,
                        "Public",
                        CurrentEmployeeId()
                    );

                    lblMessage.Text = "Ticket created successfully.";
                }
                else
                {
                   

                    DataTable dt = ts.FetchById(ticketId);

                    if (dt.Rows.Count == 0)
                    {
                        lblAddMessage.Text = "Ticket not found.";
                        pnlAdd.Visible = true;
                        return;
                    }

                    string title = Convert.ToString(
                        dt.Rows[0]["TicketTitle"]);

                    string category = Convert.ToString(
                        dt.Rows[0]["EventCategory"]);

                    string visibility = Convert.ToString(
                        dt.Rows[0]["Visibility"]);

                    int result = ts.Update(
                        ticketId,
                        title,
                        category,
                        subject,
                        description,
                        priority,
                        visibility
                    );

                    lblMessage.Text =
                        result == 0
                        ? "Ticket was not updated. Check its status."
                        : "Ticket updated successfully.";
                }

                pnlAdd.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblAddMessage.Text = ex.Message;
                pnlAdd.Visible = true;
            }
        }

      

        private void ClearAddForm()
        {
            txtSubject.Text = "";
            txtDescription.Text = "";

            ddlNewPriority.SelectedValue = "Medium";

            hdnTicketId.Value = "0";
        }

       

        protected void btnCancelAdd_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
            ClearAddForm();
        }

        

        protected void rptTickets_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                int ticketId = Convert.ToInt32(e.CommandArgument);

                ShowTicketDetails(ticketId);
            }
        }

       

        private void ShowTicketDetails(int ticketId)
        {
            DataTable dt = ts.FetchById(ticketId);

            if (dt.Rows.Count == 0)
            {
                lblMessage.Text = "Ticket not found.";
                return;
            }

            DataRow row = dt.Rows[0];

            hdnTicketId.Value = ticketId.ToString();

            lblTicketNo.Text = Convert.ToString(row["TicketNo"]);
            lblSubject.Text = Convert.ToString(row["Subject"]);
            lblDescription.Text = Convert.ToString(row["Description"]);
            lblPriority.Text = Convert.ToString(row["Priority"]);
            lblStatus.Text = Convert.ToString(row["Status"]);

            lblRaisedBy.Text = Convert.ToString(row["RaisedByName"]);
            lblAssignedTo.Text = Convert.ToString(row["AssignedToName"]);
            lblAssignedBy.Text = Convert.ToString(row["AssignedByName"]);

            lblSolution.Text = Convert.ToString(row["Solution"]);

            pnlAssign.Visible = IsAdminUser();

            int assignedTo = row["AssignedTo"] == DBNull.Value
                ? 0
                : Convert.ToInt32(row["AssignedTo"]);

            int raisedBy = row["RaisedBy"] == DBNull.Value
                ? 0
                : Convert.ToInt32(row["RaisedBy"]);

            string status = Convert.ToString(row["Status"]);

            bool isAssignedEmployee =
                assignedTo == CurrentEmployeeId();

            bool isRaisedEmployee =
                raisedBy == CurrentEmployeeId();

            pnlStart.Visible =
                isAssignedEmployee && status == "Assigned";

            pnlResolve.Visible =
                isAssignedEmployee && status == "In Progress";

            pnlConfirm.Visible =
                isRaisedEmployee && status == "Solution Provided";

            pnlComment.Visible = true;

           

            rptComments.DataSource = null;
            rptComments.DataBind();

            lblNoComments.Visible = true;

            pnlDetails.Visible = true;
        }

        

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int ticketId = Convert.ToInt32(btn.CommandArgument);

            DataTable dt = ts.FetchById(ticketId);

            if (dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            hdnTicketId.Value = ticketId.ToString();

            txtSubject.Text = Convert.ToString(row["Subject"]);

            txtDescription.Text =
                Convert.ToString(row["Description"]);

            ddlNewPriority.SelectedValue =
                Convert.ToString(row["Priority"]);

            litAddTitle.Text = "Edit Ticket";

            btnSave.Text = "Update Ticket";

            lblAddMessage.Text = "";

            pnlAdd.Visible = true;
        }

      

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int ticketId = Convert.ToInt32(btn.CommandArgument);

            try
            {
                ts.Delete(ticketId);

                lblMessage.Text = "Ticket deleted successfully.";

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

      

        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                string comment = txtComment.Text.Trim();

                if (comment == "")
                    return;

                ts.AddComment(
                    ticketId,
                    comment,
                    CurrentEmployeeId()
                );

                txtComment.Text = "";

                ShowTicketDetails(ticketId);

                lblMessage.Text = "Comment added successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                int assignedTo = Convert.ToInt32(
                    ddlAssignTo.SelectedValue);

                string comment = txtAssignComment.Text.Trim();

                ts.Assign(
                    ticketId,
                    assignedTo,
                    CurrentEmployeeId(),
                    comment
                );

                LoadTickets();
                LoadSummary();

                ShowTicketDetails(ticketId);

                lblMessage.Text = "Ticket assigned successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

       

        protected void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                ts.StartWork(ticketId, CurrentEmployeeId());

                LoadTickets();
                LoadSummary();

                ShowTicketDetails(ticketId);

                lblMessage.Text = "Work started successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        

        protected void btnResolve_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                string solution = txtSolution.Text.Trim();
                string notes = txtNotes.Text.Trim();

                if (solution == "")
                {
                    lblMessage.Text = "Please enter solution.";
                    return;
                }

                ts.Resolve(
                    ticketId,
                    CurrentEmployeeId(),
                    solution,
                    notes
                );

                LoadTickets();
                LoadSummary();

                ShowTicketDetails(ticketId);

                lblMessage.Text = "Solution submitted successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

       

        protected void btnAccept_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                ts.Close(
                    ticketId,
                    CurrentEmployeeId(),
                    "Solution accepted"
                );

                LoadTickets();
                LoadSummary();

                pnlDetails.Visible = false;

                lblMessage.Text = "Ticket closed successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        

        protected void btnReopen_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(hdnTicketId.Value);

                ts.Reopen(
                    ticketId,
                    CurrentEmployeeId(),
                    "Ticket reopened by employee"
                );

                LoadTickets();
                LoadSummary();

                ShowTicketDetails(ticketId);

                lblMessage.Text = "Ticket reopened successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

       

        protected void btnCloseDetails_Click(object sender, EventArgs e)

        {
            pnlDetails.Visible = false;
        }
    }
}
