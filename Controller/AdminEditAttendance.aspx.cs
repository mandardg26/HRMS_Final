using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminEditAttendance : Page
    {
        private IHrmsInterface sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Admin";
            string sessionKey = ModuleTools.SessionKey(role);
            if (Session[sessionKey] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();
            email = Convert.ToString(Session[sessionKey]);
            sr = new Service();
            DataTable user = sr.GetUser(email, role);
            if (user.Rows.Count == 0)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }
            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
            employeeName = Convert.ToString(user.Rows[0]["EmployeeName"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    Initialize();
                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void Initialize()
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id)) throw new Exception("Select an attendance record.");
            hfId.Value = id.ToString();
        }
        private void BindData()
        {
            DataTable table = sr.GetAttendance(Convert.ToInt32(hfId.Value));
            if (table.Rows.Count == 0) throw new Exception("Attendance record not found.");
            DataRow data = table.Rows[0];
            txtDate.Text = ModuleTools.DateText(data["Date"], "yyyy-MM-dd");
            txtCheckIn.Text = ModuleTools.DateText(data["CheckIn"], "yyyy-MM-ddTHH:mm");
            txtLunchIn.Text = ModuleTools.DateText(data["LunchIn"], "yyyy-MM-ddTHH:mm");
            txtLunchOut.Text = ModuleTools.DateText(data["LunchOut"], "yyyy-MM-ddTHH:mm");
            txtCheckOut.Text = ModuleTools.DateText(data["CheckOut"], "yyyy-MM-ddTHH:mm");
            ModuleTools.SelectValue(ddlStatus, data["Status"]);
        }
        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }
        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(ModuleTools.Message(sr.EditAttendance(Convert.ToInt32(hfId.Value), ModuleTools.DateValue(txtDate), ModuleTools.DateValue(txtCheckIn), ModuleTools.DateValue(txtLunchIn), ModuleTools.DateValue(txtLunchOut), ModuleTools.DateValue(txtCheckOut), ddlStatus.SelectedValue)));
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

    }
}
