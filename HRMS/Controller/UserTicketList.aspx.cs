using HRMS.TicketServices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class UserTicketList : System.Web.UI.Page
    {

        private const string ConnectionName = "dbconn";


        private const string CommentTable = "TicketComment";
        private const string AttachmentTable = "TicketAttachment";


        private const string UploadFolder = "~/Uploads/Tickets/";

        private const int MaxFileBytes = 5 * 1024 * 1024;

        private static readonly string[] AllowedExt =
            { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png", ".txt" };


        private readonly TicketService ts = new TicketService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (Session["Admin"] != null || Session["Manager"] != null)
            {
                Response.Redirect("~/Controller/TicketList.aspx");
                return;
            }

            if (Session["EmployeeId"] == null)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                int employeeId = ts.GetEmployeeId(userId);

                if (employeeId <= 0)
                {
                    Response.Write("Employee mapping not found for UserId: " + userId);
                    return;
                }

                Session["EmployeeId"] = employeeId;
            }


            if (Page.Form != null)
                Page.Form.Enctype = "multipart/form-data";


            ShowAdd(false);

            if (!IsPostBack)
            {
                LoadTickets();
                LoadSummary();
            }
        }


        private int CurrentEmployeeId()
        {
            if (Session["EmployeeId"] == null)
                throw new Exception("EmployeeId not found. Please login again.");

            return Convert.ToInt32(Session["EmployeeId"]);
        }

        private int CurrentUserId()
        {
            if (Session["UserId"] == null)
                throw new Exception("UserId not found. Please login again.");

            return Convert.ToInt32(Session["UserId"]);
        }

        private void ShowAdd(bool show)
        {
            pnlAdd.Style["display"] = show ? "block" : "none";
        }

        private static Control FindRecursive(Control root, string id)
        {
            if (root.ID == id)
                return root;

            foreach (Control c in root.Controls)
            {
                Control found = FindRecursive(c, id);

                if (found != null)
                    return found;
            }

            return null;
        }

        private T Find<T>(string id) where T : Control
        {
            return FindRecursive(Page, id) as T;
        }


        private void DetailMsg(string text)
        {
            Label lbl = Find<Label>("lblDetailMessage");

            if (lbl != null)
                lbl.Text = text;
            else
                lblMessage.Text = text;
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
            string value = Convert.ToString(status)
                .ToLower()
                .Replace(" ", "");

            if (value == "open" || value == "raised")
                return "s-raised";

            if (value == "assigned")
                return "s-assigned";

            if (value == "inprogress")
                return "s-progress";

            if (value == "solutionprovided" || value == "resolved")
                return "s-solution";

            if (value == "reopened")
                return "s-reopened";

            if (value == "closed")
                return "s-closed";

            return "";
        }


        private bool IsSolutionProvided(string status)
        {
            string v = (status ?? "").Replace(" ", "");

            return v.Equals("SolutionProvided", StringComparison.OrdinalIgnoreCase)
                || v.Equals("Resolved", StringComparison.OrdinalIgnoreCase);
        }


        protected string TicketNo(object dataItem)
        {
            DataRowView drv = dataItem as DataRowView;

            if (drv == null)
                return "";

            string[] cols = { "TicketNo", "TicketId" };

            foreach (string c in cols)
            {
                if (drv.Row.Table.Columns.Contains(c)
                    && drv[c] != DBNull.Value
                    && Convert.ToString(drv[c]) != "")
                {
                    return Convert.ToString(drv[c]);
                }
            }

            return "";
        }

        private string Enc(string value)
        {
            return Server.HtmlEncode(value ?? "");
        }

        protected string AssignedText(object value)
        {
            string s = Convert.ToString(value);

            return string.IsNullOrWhiteSpace(s) ? "Not Assigned" : s;
        }


        private static string ConnStr()
        {
            if (ConnectionName != "")
            {
                ConnectionStringSettings named =
                    ConfigurationManager.ConnectionStrings[ConnectionName];

                if (named == null)
                    throw new Exception(
                        "Connection string '" + ConnectionName + "' not found in web.config.");

                return named.ConnectionString;
            }

            foreach (ConnectionStringSettings c in ConfigurationManager.ConnectionStrings)
            {
                if (!string.Equals(c.Name, "LocalSqlServer", StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(c.ConnectionString))
                {
                    return c.ConnectionString;
                }
            }

            throw new Exception("No connection string found in web.config.");
        }

        private DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnStr()))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                return dt;
            }
        }

        private void Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnStr()))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadComments(int ticketId)
        {
            try
            {
                DataTable dt = Query(
                    "SELECT c.CommentText, " +
                    "       c.CommentDate AS CreatedDate, " +
                    "       e.EmployeeName AS CommentByName " +
                    "FROM " + CommentTable + " c " +
                    "LEFT JOIN Employee e ON e.EmployeeId = c.CommentBy " +
                    "WHERE c.TicketId = @TicketId " +
                    "ORDER BY c.CommentDate",
                    new SqlParameter("@TicketId", ticketId));

                rptComments.DataSource = dt;
                rptComments.DataBind();

                lblNoComments.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                rptComments.DataSource = null;
                rptComments.DataBind();

                lblNoComments.Visible = true;
                DetailMsg("Could not load comments: " + ex.Message);
            }
        }

        private void LoadAttachments(int ticketId)
        {
            Repeater rpt = Find<Repeater>("rptAttachments");
            Label lblNone = Find<Label>("lblNoAttachments");

            if (rpt == null)
                return;

            try
            {
                DataTable dt = Query(
                    "SELECT a.FileName, a.FilePath, a.UploadedDate, " +
                    "       e.EmployeeName AS UploadedByName " +
                    "FROM " + AttachmentTable + " a " +
                    "LEFT JOIN Employee e ON e.EmployeeId = a.UploadedBy " +
                    "WHERE a.TicketId = @TicketId " +
                    "ORDER BY a.UploadedDate",
                    new SqlParameter("@TicketId", ticketId));

                rpt.DataSource = dt;
                rpt.DataBind();

                if (lblNone != null)
                    lblNone.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                rpt.DataSource = null;
                rpt.DataBind();

                if (lblNone != null)
                    lblNone.Visible = true;

                DetailMsg("Could not load attachments: " + ex.Message);
            }
        }


        private string ValidateFile(FileUpload fu)
        {
            if (fu == null || !fu.HasFile)
                return "";

            string ext = Path.GetExtension(fu.FileName).ToLowerInvariant();

            if (!AllowedExt.Contains(ext))
                return "File type not allowed. Allowed: PDF, DOC, DOCX, JPG, JPEG, PNG, TXT.";

            if (fu.PostedFile.ContentLength > MaxFileBytes)
                return "File is too large. Maximum size is 5 MB.";

            return "";
        }

        private void SaveAttachment(FileUpload fu, int ticketId)
        {
            if (fu == null || !fu.HasFile)
                return;

            string folder = Server.MapPath(UploadFolder);
            Directory.CreateDirectory(folder);

            string originalName = Path.GetFileName(fu.FileName);
            string storedName = Guid.NewGuid().ToString("N") + Path.GetExtension(originalName);

            fu.SaveAs(Path.Combine(folder, storedName));

            Execute(
                "INSERT INTO " + AttachmentTable +
                " (TicketId, FileName, FilePath, UploadedBy, UploadedDate) " +
                "VALUES (@TicketId, @FileName, @FilePath, @UploadedBy, GETDATE())",
                new SqlParameter("@TicketId", ticketId),
                new SqlParameter("@FileName", originalName),
                new SqlParameter("@FilePath", UploadFolder + storedName),
                new SqlParameter("@UploadedBy", CurrentEmployeeId()));
        }



        private void LoadTickets()
        {
            int employeeId = CurrentEmployeeId();

            DataTable dt = ts.FetchMyRaisedTickets(
                employeeId,
                ddlPriority.SelectedValue,
                ddlStatus.SelectedValue,
                ddlSort.SelectedValue
            );

            rptTickets.DataSource = dt;
            rptTickets.DataBind();

            lblEmpty.Visible = dt == null || dt.Rows.Count == 0;
        }

        private void LoadSummary()
        {
            int employeeId = CurrentEmployeeId();

            DataTable dt = ts.FetchMyRaisedTicketSummary(employeeId);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                lblTotal.Text = Convert.ToString(row["TotalTickets"]);
                lblInProgress.Text = Convert.ToString(row["InProgressTickets"]);
                lblHigh.Text = Convert.ToString(row["HighPriorityTickets"]);
                lblLow.Text = Convert.ToString(row["LowPriorityTickets"]);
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
            LoadSummary();
        }

        private DataRow GetTicket(int ticketId)
        {
            DataTable dt = ts.FetchById(ticketId);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            return dt.Rows[0];
        }

        private string GetColumnValue(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column))
                return "";

            if (row[column] == DBNull.Value)
                return "";

            return Convert.ToString(row[column]);
        }

        private bool CanAccessTicket(DataRow row)
        {
            if (row == null)
                return false;

            int raisedBy = 0;

            int.TryParse(
                GetColumnValue(row, "RaisedBy"),
                out raisedBy
            );

            return raisedBy == CurrentEmployeeId();
        }


        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            txtSubject.Text = "";
            txtDescription.Text = "";
            ddlNewPriority.SelectedIndex = 0;

            lblAddMessage.Text = "";
            lblMessage.Text = "";

            pnlDetails.Visible = false;
            ShowAdd(true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string subject = txtSubject.Text.Trim();
                string description = txtDescription.Text.Trim();
                string priority = ddlNewPriority.SelectedValue;

                if (string.IsNullOrWhiteSpace(subject))
                {
                    lblAddMessage.Text = "Please enter subject.";
                    ShowAdd(true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(description))
                {
                    lblAddMessage.Text = "Please enter description.";
                    ShowAdd(true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(priority))
                {
                    lblAddMessage.Text = "Please select priority.";
                    ShowAdd(true);
                    return;
                }

                FileUpload fu = Find<FileUpload>("fuAttachment");

                string fileError = ValidateFile(fu);

                if (fileError != "")
                {
                    lblAddMessage.Text = fileError;
                    ShowAdd(true);
                    return;
                }

                int employeeId = CurrentEmployeeId();

                if (employeeId <= 0)
                {
                    lblAddMessage.Text = "Employee mapping not found.";
                    ShowAdd(true);
                    return;
                }

                int newId = ts.Create(
                    subject,
                    "General",
                    subject,
                    description,
                    priority,
                    "Public",
                    CurrentUserId()
                );

                if (newId > 0)
                {
                    string note = "";

                    try
                    {
                        SaveAttachment(fu, newId);
                    }
                    catch (Exception exFile)
                    {
                        note = " (Attachment could not be saved: " + exFile.Message + ")";
                    }

                    lblMessage.Text =
                        "Ticket raised successfully. Ticket ID: " + newId + note;


                    DataRow created = GetTicket(newId);

                    if (created != null && !CanAccessTicket(created))
                    {
                        lblMessage.Text +=
                            " WARNING: this ticket's RaisedBy does not match your EmployeeId, "
                            + "so it will not show in My Tickets. Check what ts.Create expects "
                            + "(UserId or EmployeeId).";
                    }

                    txtSubject.Text = "";
                    txtDescription.Text = "";
                    ddlNewPriority.SelectedIndex = 0;
                    lblAddMessage.Text = "";

                    ShowAdd(false);

                    LoadTickets();
                    LoadSummary();
                }
                else
                {
                    lblAddMessage.Text = "Unable to raise ticket.";
                    ShowAdd(true);
                }
            }
            catch (Exception ex)
            {
                lblAddMessage.Text = "Error: " + ex.Message;
                ShowAdd(true);
            }
        }

        protected void btnCancelAdd_Click(object sender, EventArgs e)
        {
            ShowAdd(false);
            lblAddMessage.Text = "";
        }



        protected void rptTickets_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "view")
                {
                    int ticketId = Convert.ToInt32(e.CommandArgument);
                    ShowTicketDetails(ticketId);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private void ShowTicketDetails(int ticketId)
        {
            DataRow row = GetTicket(ticketId);

            if (row == null || !CanAccessTicket(row))
            {
                lblMessage.Text =
                    "Ticket not found or you do not have permission to view it.";

                pnlDetails.Visible = false;
                return;
            }

            DetailMsg("");

            hdnTicketId.Value = ticketId.ToString();

            lblTicketNo.Text = GetColumnValue(row, "TicketNo");

            if (string.IsNullOrEmpty(lblTicketNo.Text))
            {
                lblTicketNo.Text = GetColumnValue(row, "TicketId");
            }

            lblSubject.Text = Enc(GetColumnValue(row, "Subject"));
            lblDescription.Text = Enc(GetColumnValue(row, "Description"));
            lblPriority.Text = Enc(GetColumnValue(row, "Priority"));
            lblStatus.Text = Enc(GetColumnValue(row, "Status"));

            lblRaisedBy.Text = Enc(GetColumnValue(row, "RaisedByName"));
            lblAssignedTo.Text = Enc(GetColumnValue(row, "AssignedToName"));
            lblAssignedBy.Text = Enc(GetColumnValue(row, "AssignedByName"));
            lblSolution.Text = Enc(GetColumnValue(row, "Solution"));

            string status = GetColumnValue(row, "Status");

            pnlConfirm.Visible = IsSolutionProvided(status);

            pnlComment.Visible = true;

            LoadComments(ticketId);
            LoadAttachments(ticketId);

            txtComment.Text = "";

            ShowAdd(false);
            pnlDetails.Visible = true;
        }

        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId;

                if (!int.TryParse(hdnTicketId.Value, out ticketId))
                    return;

                string comment = txtComment.Text.Trim();

                FileUpload fu = Find<FileUpload>("fuCommentFile");

                if (string.IsNullOrWhiteSpace(comment))
                {
                    DetailMsg("Please enter a comment.");
                    return;
                }

                string fileError = ValidateFile(fu);

                if (fileError != "")
                {
                    DetailMsg(fileError);
                    return;
                }

                DataRow row = GetTicket(ticketId);

                if (row == null || !CanAccessTicket(row))
                {
                    DetailMsg("Access denied.");
                    return;
                }

                int result = ts.AddComment(
                    ticketId,
                    comment,
                    CurrentEmployeeId()
                );

                if (result >= 0)
                {
                    string note = "";

                    try
                    {
                        SaveAttachment(fu, ticketId);
                    }
                    catch (Exception exFile)
                    {
                        note = " Attachment could not be saved: " + exFile.Message;
                    }

                    ShowTicketDetails(ticketId);

                    DetailMsg(
                        string.IsNullOrEmpty(note)
                            ? "Comment added successfully."
                            : "Comment added." + note);
                }
                else
                {
                    DetailMsg("Unable to add comment.");
                }
            }
            catch (Exception ex)
            {
                DetailMsg("Error: " + ex.Message);
            }
        }

        protected void btnAccept_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId;

                if (!int.TryParse(hdnTicketId.Value, out ticketId))
                    return;

                DataRow row = GetTicket(ticketId);

                if (row == null || !CanAccessTicket(row))
                {
                    DetailMsg("Access denied.");
                    return;
                }

                string status = GetColumnValue(row, "Status");

                if (!IsSolutionProvided(status))
                {
                    DetailMsg("This ticket does not have a pending solution.");
                    return;
                }

                int result = ts.Close(
                    ticketId,
                    CurrentEmployeeId(),
                    "Solution accepted by requester"
                );

                if (result >= 0)
                {
                    lblMessage.Text = "Ticket closed successfully.";

                    pnlDetails.Visible = false;
                    hdnTicketId.Value = "";

                    LoadTickets();
                    LoadSummary();
                }
                else
                {
                    DetailMsg("Unable to close ticket.");
                }
            }
            catch (Exception ex)
            {
                DetailMsg("Error: " + ex.Message);
            }
        }

        protected void btnReopen_Click(object sender, EventArgs e)
        {
            try
            {
                int ticketId;

                if (!int.TryParse(hdnTicketId.Value, out ticketId))
                    return;

                DataRow row = GetTicket(ticketId);

                if (row == null || !CanAccessTicket(row))
                {
                    DetailMsg("Access denied.");
                    return;
                }

                string status = GetColumnValue(row, "Status");

                if (!IsSolutionProvided(status))
                {
                    DetailMsg("This ticket does not have a pending solution.");
                    return;
                }

                int result = ts.Reopen(
                    ticketId,
                    CurrentEmployeeId(),
                    "Ticket reopened by requester"
                );

                if (result >= 0)
                {
                    ShowTicketDetails(ticketId);

                    DetailMsg("Ticket reopened successfully.");

                    LoadTickets();
                    LoadSummary();
                }
                else
                {
                    DetailMsg("Unable to reopen ticket.");
                }
            }
            catch (Exception ex)
            {
                DetailMsg("Error: " + ex.Message);
            }
        }

        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = false;
            hdnTicketId.Value = "";

            LoadTickets();
        }
    }
}