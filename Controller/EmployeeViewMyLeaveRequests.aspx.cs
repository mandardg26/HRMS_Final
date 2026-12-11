
using System;
using System.Data;
using System.Web.UI;

namespace HRMS.Controller
{
    public partial class EmployeeViewMyLeaveRequests : Page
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
                    LoadLeaveTypes();
                    LoadLeaveBalances();
                    LoadLeaveRequests();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void LoadLeaveTypes()
        {
            ModuleTools.FillList(
                ddlType,
                sr.GetLeaveTypes(),
                "LeaveTypeId",
                "LeaveType",
                "All Leave Types"
            );
        }

        private void LoadLeaveBalances()
        {
            DataTable dt = sr.MyLeaveBalances(userId);

            rptBalances.DataSource = dt;
            rptBalances.DataBind();
        }

        private DataTable GetRecords()
        {
            ModuleTools.CheckDateRange(txtStart, txtEnd);

            return sr.LeaveRequests(
                userId,
                "Mine",
                ModuleTools.SelectedId(ddlType),
                ddlStatus.SelectedValue,
                "",
                ModuleTools.DateValue(txtStart),
                ModuleTools.DateValue(txtEnd)
            );
        }

        private void LoadLeaveRequests()
        {
            DataTable dt = GetRecords();

            rptRequests.DataSource = dt;
            rptRequests.DataBind();
        }

        protected string GetStatusClass(object value)
        {
            string status = Convert.ToString(value);

            if (status == "Approved")
            {
                return "leave-status status-approved";
            }
            else if (status == "Rejected")
            {
                return "leave-status status-rejected";
            }
            else
            {
                return "leave-status status-pending";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                LoadLeaveBalances();
                LoadLeaveRequests();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                ddlType.SelectedIndex = 0;
                ddlStatus.SelectedIndex = 0;

                txtStart.Text = "";
                txtEnd.Text = "";

                LoadLeaveBalances();
                LoadLeaveRequests();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetRecords();

                ModuleTools.ExportCsv(
                    Response,
                    dt,
                    "My_Leave_Requests"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetRecords();

                ModuleTools.PrintTable(
                    Response,
                    dt,
                    "My Leave Requests"
                );
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);

            lblMessage.CssClass = "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}
