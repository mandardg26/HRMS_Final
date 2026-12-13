using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminAddLeavesDeptwise : Page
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
            ModuleTools.FillList(ddlDepartment, sr.GetDepartments(), "DepartmentId", "Name", "Select department");
            DataTable types = sr.GetLeaveTypes();
            DataView activeTypes = new DataView(types, "Status = 'Active'", "LeaveType", DataViewRowState.CurrentRows);
            ModuleTools.FillList(ddlLeaveType, activeTypes.ToTable(), "LeaveTypeId", "LeaveType", "Select leave type");
        }
        private void BindData()
        {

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
        protected void btnAllocate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(ModuleTools.Message(sr.AllocateLeave(ModuleTools.RequiredId(ddlDepartment), ModuleTools.RequiredId(ddlLeaveType), ModuleTools.WholeNumber(txtCount))));
                txtCount.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

    }
}
