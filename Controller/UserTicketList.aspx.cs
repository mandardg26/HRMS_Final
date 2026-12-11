using HRMS.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class UserTicketList : System.Web.UI.Page
    {

        TicketService ts = new TicketService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["EmployeeId"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (Session["Admin"] != null || Session["Manager"] != null)
            {
                Response.Redirect("~/Controller/TicketList.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadTickets();
                LoadSummary();
            }
        }

        protected string PriorityClass(object priority)
        {
            string value = Convert.ToString(priority).ToLower();

            if (value == "high")
                return "p-high";

            if (value == "medium")
                return "p-medium";

            if (value == "low")
                return "p-low";

            return "";
        }

        protected string StatusClass(object status)
        {
            string value = Convert.ToString(status).ToLower()
        .Replace(" ", "");

            if (value == "raised") return "s-raised";
            if (value == "assigned") return "s-assigned";
            if (value == "inprogress") return "s-progress";
            if (value == "solutionprovided") return "s-solution";
            if (value == "reopened") return "s-reopened";
            if (value == "closed") return "s-closed";

            return "";
        }


        // Get logged-in employee ID
        private int CurrentEmployeeId()
        {
            return Convert.ToInt32(Session["EmployeeId"]);
        }

        // Priority CSS class
       

        // Status CSS class
      

        // Load tickets belonging to logged-in employee
        private void LoadTickets()
        {
            int employeeId = CurrentEmployeeId();

            DataTable dt = ts.FetchAll(
                ddlPriority.SelectedValue,
                ddlStatus.SelectedValue,
                ddlSort.SelectedValue,
                employeeId
            );

            rptTickets.DataSource = dt;
            rptTickets.DataBind();

            lblEmpty.Visible = dt == null || dt.Rows.Count == 0;
        }

        // Load summary counts for logged-in employee
        private void LoadSummary()
        {
            int employeeId = CurrentEmployeeId();

            DataTable dt = ts.FetchAll(
                "All",
                "All",
                "Newest",
                employeeId
            );

            int total = 0;
            int inProgress = 0;
            int high = 0;
            int low = 0;

            if (dt != null)
            {
                total = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    string status = Convert.ToString(row["Status"]);
                    string priority = Convert.ToString(row["Priority"]);

                    if (status.Equals(
                        "In Progress",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        inProgress++;
                    }

                    if (priority.Equals(
                        "High",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        high++;
                    }

                    if (priority.Equals(
                        "Low",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        low++;
                    }
                }
            }

            lblTotal.Text = total.ToString();
            lblInProgress.Text = inProgress.ToString();
            lblHigh.Text = high.ToString();
            lblLow.Text = low.ToString();
        }

        // Filter tickets
        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadTickets();
        }

        // Get ticket by ID
        private DataRow GetTicket(int ticketId)
        {
            DataTable dt = ts.FetchById(ticketId);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            return dt.Rows[0];
        }

        // Read a column safely
        private string GetColumnValue(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column))
                return "";

            if (row[column] == DBNull.Value)
                return "";

            return Convert.ToString(row[column]);
        }

        // Check whether ticket belongs to this employee
        private bool CanAccessTicket(DataRow row)
        {
            if (row == null)
                return false;

            int employeeId = CurrentEmployeeId();

            int raisedBy = 0;
            int assignedTo = 0;

            string raisedValue = GetColumnValue(row, "RaisedBy");
            string assignedValue = GetColumnValue(row, "AssignedTo");

            int.TryParse(raisedValue, out raisedBy);
            int.TryParse(assignedValue, out assignedTo);

            return raisedBy == employeeId || assignedTo == employeeId;
        }

        // Open Raise Ticket popup
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            txtSubject.Text = "";
            txtDescription.Text = "";
            lblAddMessage.Text = "";

            pnlAdd.Visible = true;
            pnlDetails.Visible = false;
        }

        // Save new ticket
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();
            string description = txtDescription.Text.Trim();
            string priority = ddlNewPriority.SelectedValue;

            if (subject == "" || description == "")
            {
                lblAddMessage.Text = "Please enter subject and description.";
                pnlAdd.Visible = true;
                return;
            }

            int employeeId = CurrentEmployeeId();

            int result = ts.Create(
                subject,
                "General",
                subject,
                description,
                priority,
                "Public",
                employeeId
            );

            if (result > 0)
            {
                lblMessage.Text = "Ticket raised successfully.";

                pnlAdd.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            else
            {
                lblAddMessage.Text = "Unable to raise ticket.";
                pnlAdd.Visible = true;
            }
        }

        // Cancel Raise Ticket popup
        protected void btnCancelAdd_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
            lblAddMessage.Text = "";
        }

        // Open ticket details from repeater
        protected void rptTickets_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                int ticketId = Convert.ToInt32(e.CommandArgument);

                ShowTicketDetails(ticketId);
            }
        }

        // Display ticket details
        private void ShowTicketDetails(int ticketId)
        {
            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
            {
                lblMessage.Text = "Ticket not found or access denied.";
                return;
            }

            hdnTicketId.Value = ticketId.ToString();

            lblTicketNo.Text = GetColumnValue(row, "TicketNo");
            if (lblTicketNo.Text == "")
                lblTicketNo.Text = GetColumnValue(row, "TicketId");

            lblSubject.Text = GetColumnValue(row, "Subject");
            lblDescription.Text = GetColumnValue(row, "Description");
            lblPriority.Text = GetColumnValue(row, "Priority");
            lblStatus.Text = GetColumnValue(row, "Status");

            lblRaisedBy.Text = GetColumnValue(row, "RaisedByName");
            lblAssignedTo.Text = GetColumnValue(row, "AssignedToName");
            lblAssignedBy.Text = GetColumnValue(row, "AssignedByName");
            lblSolution.Text = GetColumnValue(row, "Solution");

            int employeeId = CurrentEmployeeId();

            int assignedTo = 0;
            int raisedBy = 0;

            int.TryParse(
                GetColumnValue(row, "AssignedTo"),
                out assignedTo
            );

            int.TryParse(
                GetColumnValue(row, "RaisedBy"),
                out raisedBy
            );

            string status = GetColumnValue(row, "Status");

            // Employee can start work if assigned to them
            pnlStart.Visible =
                assignedTo == employeeId &&
                status.Equals("Assigned",
                    StringComparison.OrdinalIgnoreCase);

            // Employee can resolve ticket if assigned to them
            pnlResolve.Visible =
                assignedTo == employeeId &&
                status.Equals("In Progress",
                    StringComparison.OrdinalIgnoreCase);

            // Requester can accept or reopen after solution
            pnlConfirm.Visible =
                raisedBy == employeeId &&
                status.Equals("Solution Provided",
                    StringComparison.OrdinalIgnoreCase);

            // Allow comments for accessible tickets
            pnlComment.Visible = true;

            // Comments are not loaded because the current
            // TicketService does not have a FetchComments method.
            rptComments.DataSource = null;
            rptComments.DataBind();

            lblNoComments.Visible = true;

            pnlAdd.Visible = false;
            pnlDetails.Visible = true;
        }

        // Add comment
        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(hdnTicketId.Value, out ticketId))
                return;

            string comment = txtComment.Text.Trim();

            if (comment == "")
            {
                lblMessage.Text = "Please enter a comment.";
                return;
            }

            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
            {
                lblMessage.Text = "Access denied.";
                return;
            }

            int result = ts.AddComment(
                ticketId,
                comment,
                CurrentEmployeeId()
            );

            if (result > 0)
            {
                txtComment.Text = "";
                ShowTicketDetails(ticketId);
                lblMessage.Text = "Comment added successfully.";
            }
            else
            {
                lblMessage.Text = "Unable to add comment.";
            }
        }

        // Start work
        protected void btnStart_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(hdnTicketId.Value, out ticketId))
                return;

            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
                return;

            int assignedTo = 0;

            int.TryParse(
                GetColumnValue(row, "AssignedTo"),
                out assignedTo
            );

            if (assignedTo != CurrentEmployeeId())
            {
                lblMessage.Text = "You are not assigned to this ticket.";
                return;
            }

            int result = ts.StartWork(
                ticketId,
                CurrentEmployeeId()
            );

            if (result > 0)
            {
                lblMessage.Text = "Work started successfully.";
                ShowTicketDetails(ticketId);
                LoadTickets();
                LoadSummary();
            }
            else
            {
                lblMessage.Text = "Unable to start work.";
            }
        }

        // Resolve ticket
        protected void btnResolve_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(hdnTicketId.Value, out ticketId))
                return;

            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
                return;

            int assignedTo = 0;

            int.TryParse(
                GetColumnValue(row, "AssignedTo"),
                out assignedTo
            );

            if (assignedTo != CurrentEmployeeId())
            {
                lblMessage.Text = "You are not assigned to this ticket.";
                return;
            }

            string solution = txtSolution.Text.Trim();
            string notes = txtNotes.Text.Trim();

            if (solution == "")
            {
                lblMessage.Text = "Please enter the solution.";
                return;
            }

            int result = ts.Resolve(
                ticketId,
                CurrentEmployeeId(),
                solution,
                notes
            );

            if (result > 0)
            {
                lblMessage.Text = "Solution submitted successfully.";

                ShowTicketDetails(ticketId);
                LoadTickets();
                LoadSummary();
            }
            else
            {
                lblMessage.Text = "Unable to resolve ticket.";
            }
        }

        // Requester accepts solution and closes ticket
        protected void btnAccept_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(hdnTicketId.Value, out ticketId))
                return;

            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
                return;

            int raisedBy = 0;

            int.TryParse(
                GetColumnValue(row, "RaisedBy"),
                out raisedBy
            );

            if (raisedBy != CurrentEmployeeId())
            {
                lblMessage.Text = "Only the requester can accept the solution.";
                return;
            }

            int result = ts.Close(
                ticketId,
                CurrentEmployeeId(),
                "Solution accepted by requester"
            );

            if (result > 0)
            {
                lblMessage.Text = "Ticket closed successfully.";

                pnlDetails.Visible = false;
                LoadTickets();
                LoadSummary();
            }
            else
            {
                lblMessage.Text = "Unable to close ticket.";
            }
        }

        // Requester reopens ticket
        protected void btnReopen_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(hdnTicketId.Value, out ticketId))
                return;

            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
                return;

            int raisedBy = 0;

            int.TryParse(
                GetColumnValue(row, "RaisedBy"),
                out raisedBy
            );

            if (raisedBy != CurrentEmployeeId())
            {
                lblMessage.Text = "Only the requester can reopen the ticket.";
                return;
            }

            int result = ts.Reopen(
                ticketId,
                CurrentEmployeeId(),
                "Ticket reopened by requester"
            );

            if (result > 0)
            {
                lblMessage.Text = "Ticket reopened successfully.";

                ShowTicketDetails(ticketId);
                LoadTickets();
                LoadSummary();
            }
            else
            {
                lblMessage.Text = "Unable to reopen ticket.";
            }
        }

        // Close details popup
        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = false;
            hdnTicketId.Value = "";

            LoadTickets();
        }
    }
}
