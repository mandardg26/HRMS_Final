
using HRMS.Models;
using HRMS.TicketServices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TicketList : Page
    {

        private readonly TicketService ts = new TicketService();


        private int CurrentUserId()
        {
            if (Session["UserId"] == null)
                return 0;

            return Convert.ToInt32(Session["UserId"]);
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

            int userId = CurrentUserId();

            if (userId <= 0)
                return 0;

            int employeeId = ts.GetEmployeeId(userId);

            if (employeeId > 0)
                Session["EmployeeId"] = employeeId;

            return employeeId;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsAdminUser())
            {
                Response.Redirect("~/Controller/UserTicketList.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindAssignUsers();
                LoadTickets();
                LoadSummary();
            }
        }

        private void BindAssignUsers()
        {
            var users = ts.FetchUsers();

            ddlAssignTo.DataSource = users;
            ddlAssignTo.DataTextField = "EmployeeName";
            ddlAssignTo.DataValueField = "UserId";
            ddlAssignTo.DataBind();

            ddlAssignTo.Items.Insert(
                0, new ListItem("-- Select Employee --", ""));

            ddlAssignOnCreate.DataSource = users;
            ddlAssignOnCreate.DataTextField = "EmployeeName";
            ddlAssignOnCreate.DataValueField = "UserId";
            ddlAssignOnCreate.DataBind();

            ddlAssignOnCreate.Items.Insert(
                0, new ListItem("-- Select Employee --", ""));
        }



        private void LoadTickets()
        {
            string priority = ddlPriority.SelectedValue;
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(priority))
                priority = "All";

            if (string.IsNullOrEmpty(status))
                status = "All";

            if (string.IsNullOrEmpty(sort))
                sort = "Newest";

            DataTable dt = ts.FetchAll(
                priority,
                status,
                sort,
                null
            );

            rptTickets.DataSource = dt;
            rptTickets.DataBind();

            lblEmpty.Visible = (dt.Rows.Count == 0);
        }


        private void LoadSummary()
        {
            DataTable dt = ts.FetchSummary(null);

            if (dt.Rows.Count == 0)
            {
                lblTotal.Text = "0";
                lblInProgress.Text = "0";
                lblHigh.Text = "0";
                lblLow.Text = "0";
                return;
            }

            DataRow row = dt.Rows[0];

            lblTotal.Text =
                GetValue(row, "TotalTickets", "Total").ToString();

            lblInProgress.Text =
                GetValue(row, "InProgressTickets", "InProgress").ToString();

            lblHigh.Text =
                GetValue(row, "HighPriorityTickets", "High").ToString();

            lblLow.Text =
                GetValue(row, "LowPriorityTickets", "Low").ToString();
        }

        private object GetValue(
            DataRow row, string column1, string column2)
        {
            if (row.Table.Columns.Contains(column1) &&
                row[column1] != DBNull.Value)
                return row[column1];

            if (row.Table.Columns.Contains(column2) &&
                row[column2] != DBNull.Value)
                return row[column2];

            return 0;
        }

        public string PriorityClass(object value)
        {
            string priority =
                Convert.ToString(value).ToLower();

            if (priority == "high")
                return "p-high";

            if (priority == "medium")
                return "p-medium";

            return "p-low";
        }


        public string StatusClass(object value)
        {
            string status =
                Convert.ToString(value).ToLower();

            switch (status)
            {
                case "raised":
                    return "s-raised";

                case "assigned":
                    return "s-assigned";

                case "in progress":
                    return "s-progress";

                case "solution provided":
                    return "s-solution";

                case "reopened":
                    return "s-reopened";

                case "closed":
                    return "s-closed";

                default:
                    return "s-raised";
            }
        }


        public bool CanChange(object status, object raisedBy)
        {
            string currentStatus =
                Convert.ToString(status);

            return currentStatus == "Raised" ||
                   currentStatus == "Reopened";
        }


        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadTickets();
            LoadSummary();
        }


        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            ClearAddForm();

            litAddTitle.Text = "Add New Ticket";

            pnlAssignOnCreate.Visible = true;

            txtAssignedBy.Text = "Current Admin / Manager";

            pnlAdd.Visible = true;
        }

        private void ClearAddForm()
        {
            hdnTicketId.Value = "0";

            txtSubject.Text = "";
            txtDescription.Text = "";

            ddlNewPriority.SelectedValue = "Medium";

            lblAddMessage.Text = "";

            if (ddlAssignOnCreate.Items.Count > 0)
                ddlAssignOnCreate.SelectedIndex = 0;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSubject.Text) ||
                    string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    lblAddMessage.Text =
                        "Please enter subject and description.";

                    pnlAdd.Visible = true;
                    return;
                }

                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                if (ticketId > 0)
                {

                    ts.Update(
                        ticketId,
                        "Ticket",
                        "General",
                        txtSubject.Text.Trim(),
                        txtDescription.Text.Trim(),
                        ddlNewPriority.SelectedValue,
                        "Private");

                    lblMessage.Text =
                        "Ticket updated successfully.";
                }
                else
                {

                    int newTicketId = ts.Create(
                        "Ticket",
                        "General",
                        txtSubject.Text.Trim(),
                        txtDescription.Text.Trim(),
                        ddlNewPriority.SelectedValue,
                        "Private",
                        CurrentUserId());


                    if (!string.IsNullOrEmpty(
                        ddlAssignOnCreate.SelectedValue))
                    {
                        ts.Assign(
                            newTicketId,
                            Convert.ToInt32(
                                ddlAssignOnCreate.SelectedValue),
                            CurrentUserId(),
                            "Ticket assigned during creation");
                    }

                    lblMessage.Text =
                        "Ticket created successfully.";
                }

                lblMessage.CssClass = "tk-ok";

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


        protected void btnCancelAdd_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
        }


        protected void rptTickets_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "view")
            {
                int ticketId =
                    Convert.ToInt32(e.CommandArgument);

                ShowTicketDetails(ticketId);
            }
        }


        private void ShowTicketDetails(int ticketId)
        {
            DataTable dt = ts.FetchById(ticketId);

            if (dt.Rows.Count == 0)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = "Ticket not found.";
                return;
            }

            DataRow row = dt.Rows[0];

            hdnTicketId.Value = ticketId.ToString();

            lblTicketNo.Text =
                ReadValue(row, "TicketNo", "TicketId");

            lblSubject.Text =
                ReadValue(row, "Subject");

            lblDescription.Text =
                ReadValue(row, "Description");

            lblPriority.Text =
                ReadValue(row, "Priority");

            lblStatus.Text =
                ReadValue(row, "Status");

            lblRaisedBy.Text =
                ReadValue(row, "RaisedByName");

            lblAssignedTo.Text =
                ReadValue(row, "AssignedToName");

            lblAssignedBy.Text =
                ReadValue(row, "AssignedByName");

            lblSolution.Text =
                ReadValue(row, "Solution");

            string status = ReadValue(row, "Status");

            pnlAssign.Visible = true;
            pnlStart.Visible = false;
            pnlResolve.Visible = false;
            pnlConfirm.Visible = false;
            pnlComment.Visible = true;

            if (status == "Assigned" || status == "Reopened")
            {
                pnlStart.Visible = true;
            }
            else if (status == "In Progress")
            {
                pnlResolve.Visible = true;
            }

            if (status == "Solution Provided")
            {
                pnlConfirm.Visible = true;
            }

            BindComments(ticketId);

            pnlDetails.Visible = true;
        }


        private string ReadValue(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row[column] == DBNull.Value)
                return "";

            return Convert.ToString(row[column]);
        }

        private string ReadValue(
            DataRow row, string column1, string column2)
        {
            if (row.Table.Columns.Contains(column1))
                return ReadValue(row, column1);

            return ReadValue(row, column2);
        }


        private void BindComments(int ticketId)
        {
            string conStr =
                ConfigurationManager.ConnectionStrings["dbconn"]
                .ConnectionString;

            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    E.EmployeeName AS CommentByName,
                    C.CommentText,
                    C.CommentDate
                FROM dbo.TicketComments C
                LEFT JOIN dbo.Employees E
                    ON E.EmployeeId = C.CommentBy
                WHERE C.TicketId = @TicketId
                ORDER BY C.CommentDate ASC";

            using (SqlConnection con =
                new SqlConnection(conStr))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            {
                cmd.Parameters.Add(
                    "@TicketId", SqlDbType.Int).Value = ticketId;

                using (SqlDataAdapter da =
                    new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            rptComments.DataSource = dt;
            rptComments.DataBind();

            lblNoComments.Visible =
                dt.Rows.Count == 0;
        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;

                int ticketId =
                    Convert.ToInt32(btn.CommandArgument);

                DataTable dt = ts.FetchById(ticketId);

                if (dt.Rows.Count == 0)
                    return;

                DataRow row = dt.Rows[0];

                hdnTicketId.Value = ticketId.ToString();

                txtSubject.Text =
                    ReadValue(row, "Subject");

                txtDescription.Text =
                    ReadValue(row, "Description");

                string priority =
                    ReadValue(row, "Priority");

                if (ddlNewPriority.Items.FindByValue(priority) != null)
                    ddlNewPriority.SelectedValue = priority;

                litAddTitle.Text = "Edit Ticket";

                pnlAssignOnCreate.Visible = false;
                pnlAdd.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;

                int ticketId =
                    Convert.ToInt32(btn.CommandArgument);

                ts.Delete(ticketId);

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Ticket deleted successfully.";

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlAssignTo.SelectedValue))
                {
                    lblMessage.CssClass = "tk-err";
                    lblMessage.Text =
                        "Please select an employee.";

                    return;
                }

                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int assignedTo =
                    Convert.ToInt32(ddlAssignTo.SelectedValue);


                ts.Assign(
                    ticketId,
                    assignedTo,
                    CurrentUserId(),
                    txtAssignComment.Text.Trim());

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Ticket assigned successfully.";

                pnlDetails.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                    throw new Exception("Employee mapping not found.");

                ts.StartWork(ticketId, employeeId);

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Work started successfully.";

                pnlDetails.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnResolve_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSolution.Text))
                {
                    lblMessage.CssClass = "tk-err";
                    lblMessage.Text =
                        "Please enter the solution.";

                    return;
                }

                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                    throw new Exception("Employee mapping not found.");

                ts.Resolve(
                    ticketId,
                    employeeId,
                    txtSolution.Text.Trim(),
                    txtNotes.Text.Trim());

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Solution submitted successfully.";

                pnlDetails.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtComment.Text))
                    return;

                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                    throw new Exception("Employee mapping not found.");

                ts.AddComment(
                    ticketId,
                    txtComment.Text.Trim(),
                    employeeId);

                txtComment.Text = "";

                BindComments(ticketId);
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnAccept_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                    throw new Exception("Employee mapping not found.");

                ts.Close(
                    ticketId,
                    employeeId,
                    "Solution accepted by ticket raiser");

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Ticket closed successfully.";

                pnlDetails.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnReopen_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId =
                    Convert.ToInt32(hdnTicketId.Value);

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                    throw new Exception("Employee mapping not found.");

                ts.Reopen(
                    ticketId,
                    employeeId,
                    "Ticket reopened by raiser");

                lblMessage.CssClass = "tk-ok";
                lblMessage.Text =
                    "Ticket reopened successfully.";

                pnlDetails.Visible = false;

                LoadTickets();
                LoadSummary();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "tk-err";
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = false;
        }
    }
}

