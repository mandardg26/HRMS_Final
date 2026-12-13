using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminManageLeaveSettings : Page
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

        }
        private void BindData()
        {
            ModuleTools.BindGrid(gvTypes, sr.GetLeaveTypes(), ViewState);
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
                ShowMessage(ModuleTools.Message(sr.SaveLeaveType(Convert.ToInt32(hfId.Value), txtName.Text.Trim(), ddlStatus.SelectedValue)));
                ClearForm();
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                DataTable data = sr.GetLeaveTypes();
                foreach (DataRow record in data.Rows)
                {
                    if (Convert.ToInt32(record["LeaveTypeId"]) != id) continue;
                    if (e.CommandName == "EditRecord")
                    {
                        hfId.Value = id.ToString();
                        txtName.Text = Convert.ToString(record["LeaveType"]);
                        ModuleTools.SelectValue(ddlStatus, record["Status"]);
                    }
                    else if (e.CommandName == "Toggle")
                    {
                        string status = Convert.ToString(record["Status"]) == "Active" ? "Inactive" : "Active";
                        ShowMessage(ModuleTools.Message(sr.SaveLeaveType(id, Convert.ToString(record["LeaveType"]), status)));
                        BindData();
                    }
                    else if (e.CommandName == "DeleteRecord")
                    {
                        ShowMessage(ModuleTools.Message(sr.DeleteLeaveType(id)));
                        ClearForm();
                        BindData();
                    }
                    break;
                }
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
                ModuleTools.ExportCsv(Response, sr.GetLeaveTypes(), "Leave_Types");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView grid = (GridView)sender;
                grid.PageIndex = e.NewPageIndex;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                ModuleTools.SortGrid((GridView)sender, e, ViewState);
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
        private void ClearForm()
        {
            hfId.Value = "0";
            txtName.Text = "";
            ddlStatus.SelectedIndex = 0;
        }


        protected void ddlSizegvTypes_Changed(object sender, EventArgs e)
        {
            try
            {
                gvTypes.PageSize = Convert.ToInt32(ddlSizegvTypes.SelectedValue);
                gvTypes.PageIndex = 0;
                BindData();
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
                ModuleTools.PrintTable(Response, sr.GetLeaveTypes(), "Leave Types");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
