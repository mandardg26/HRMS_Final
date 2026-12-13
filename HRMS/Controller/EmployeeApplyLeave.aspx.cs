using System;
using System.Data;
using System.Web.UI;

namespace HRMS.Controller
{
    public partial class EmployeeApplyLeave : Page
    {
        private IHrmsInterface sr;
        private int userId;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();

            sr = new Service();

            string email = Session["Usession"].ToString();

            DataTable user = sr.GetUser(email, "Employee");

            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadLeaveBalances();
                    LoadLeaveTypes();
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void LoadLeaveBalances()
        {
            DataTable dt = sr.MyLeaveBalances(userId);

            rptBalances.DataSource = dt;
            rptBalances.DataBind();
        }

        private void LoadLeaveTypes()
        {
            DataTable dt = sr.MyLeaveTypes(userId);

            ModuleTools.FillList(
                ddlApplyType,
                dt,
                "LeaveTypeId",
                "LeaveType",
                "Select Leave Type"
            );
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                if (ddlApplyType.SelectedValue == "")
                {
                    ShowError("Please select a leave type.");
                    return;
                }

                DateTime? startDate =
                    ModuleTools.DateValue(txtApplyStart);

                DateTime? endDate =
                    ModuleTools.DateValue(txtApplyEnd);

                if (!startDate.HasValue || !endDate.HasValue)
                {
                    ShowError("Please select start date and end date.");
                    return;
                }

                if (endDate.Value < startDate.Value)
                {
                    ShowError("End date cannot be earlier than start date.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    ShowError("Please enter a reason.");
                    return;
                }

                int leaveTypeId =
                    Convert.ToInt32(ddlApplyType.SelectedValue);

                DataTable result = sr.ApplyLeave(
                    userId,
                    leaveTypeId,
                    startDate,
                    endDate,
                    txtReason.Text.Trim()
                );

                ShowSuccess(ModuleTools.Message(result));

                txtApplyStart.Text = "";
                txtApplyEnd.Text = "";
                txtReason.Text = "";

                LoadLeaveBalances();
                LoadLeaveTypes();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ShowSuccess(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}