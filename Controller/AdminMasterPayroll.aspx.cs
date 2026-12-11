using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminMasterPayroll : Page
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
            LoadMode();
        }
        private void BindData()
        {
            if (pnlTypes.Visible)
                ModuleTools.BindGrid(gvTypes, GetTypes(), ViewState);
            else
                ModuleTools.BindGrid(gvRules, GetRules(), ViewState);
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
        protected void ddlMode_Changed(object sender, EventArgs e)
        {
            try
            {
                LoadMode();
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void ddlDepartment_Changed(object sender, EventArgs e)
        {
            try
            {
                LoadDesignations();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSaveType_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(hfTypeId.Value);
                if (IsEarning()) ShowMessage(ModuleTools.Message(sr.SaveEarningType(id, txtTypeName.Text.Trim())));
                else ShowMessage(ModuleTools.Message(sr.SaveDeductionType(id, txtTypeName.Text.Trim())));
                hfTypeId.Value = "0";
                txtTypeName.Text = "";
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnClearType_Click(object sender, EventArgs e)
        {
            try
            {
                hfTypeId.Value = "0";
                txtTypeName.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnClearRule_Click(object sender, EventArgs e)
        {
            try
            {
                LoadMode();
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSaveRule_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(hfRuleId.Value);
                int type = ModuleTools.RequiredId(ddlRuleType);
                int department = ModuleTools.RequiredId(ddlDepartment);
                int designation = ModuleTools.RequiredId(ddlDesignation);
                decimal percent = ModuleTools.Amount(txtPercentage);
                if (IsEarning()) ShowMessage(ModuleTools.Message(sr.SaveEarningRule(id, type, department, designation, percent, email)));
                else ShowMessage(ModuleTools.Message(sr.SaveDeductionRule(id, type, department, designation, percent, email)));
                LoadMode();
                BindData();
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
                if (e.CommandName == "DeleteRecord")
                {
                    if (IsEarning()) ShowMessage(ModuleTools.Message(sr.DeleteEarningType(id)));
                    else ShowMessage(ModuleTools.Message(sr.DeleteDeductionType(id)));
                    hfTypeId.Value = "0";
                    txtTypeName.Text = "";
                    BindData();
                }
                else if (e.CommandName == "EditRecord")
                {
                    foreach (DataRow item in GetTypes().Rows)
                    {
                        if (Convert.ToInt32(item["TypeId"]) != id) continue;
                        hfTypeId.Value = id.ToString();
                        txtTypeName.Text = Convert.ToString(item["Name"]);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvRules_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                if (e.CommandName == "DeleteRecord")
                {
                    if (IsEarning()) ShowMessage(ModuleTools.Message(sr.DeleteEarningRule(id)));
                    else ShowMessage(ModuleTools.Message(sr.DeleteDeductionRule(id)));
                    LoadMode();
                    BindData();
                }
                else if (e.CommandName == "EditRecord")
                {
                    foreach (DataRow item in GetRules().Rows)
                    {
                        if (Convert.ToInt32(item["RuleId"]) != id) continue;
                        hfRuleId.Value = id.ToString();
                        ModuleTools.SelectValue(ddlRuleType, item["TypeId"]);
                        ModuleTools.SelectValue(ddlDepartment, item["DepartmentId"]);
                        LoadDesignations();
                        ModuleTools.SelectValue(ddlDesignation, item["DesignationId"]);
                        txtPercentage.Text = Convert.ToString(item["Percentage"], CultureInfo.InvariantCulture);
                        break;
                    }
                }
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
        private bool IsEarning()
        {
            return ddlMode.SelectedValue == "EarningType" || ddlMode.SelectedValue == "Earning";
        }
        private DataTable GetTypes()
        {
            if (IsEarning()) return sr.GetEarningTypes();
            return sr.GetDeductionTypes();
        }
        private DataTable GetRules()
        {
            if (IsEarning()) return sr.GetEarningRules(null, null);
            return sr.GetDeductionRules(null, null);
        }
        private void LoadMode()
        {
            pnlTypes.Visible = ddlMode.SelectedValue.EndsWith("Type");
            pnlRules.Visible = !pnlTypes.Visible;
            hfTypeId.Value = hfRuleId.Value = "0";
            txtTypeName.Text = txtPercentage.Text = "";
            ddlDepartment.SelectedIndex = 0;
            ModuleTools.FillList(ddlRuleType, GetTypes(), "TypeId", "Name", "Select type");
            LoadDesignations();
            gvTypes.PageIndex = gvRules.PageIndex = 0;
        }
        private void LoadDesignations()
        {
            if (ModuleTools.SelectedId(ddlDepartment).HasValue)
                ModuleTools.FillList(ddlDesignation, sr.GetDesignations(ModuleTools.SelectedId(ddlDepartment)), "DesignationId", "Name", "Select designation");
            else
            {
                ddlDesignation.Items.Clear();
                ddlDesignation.Items.Add(new ListItem("Select department first", ""));
            }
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

        protected void ddlSizegvRules_Changed(object sender, EventArgs e)
        {
            try
            {
                gvRules.PageSize = Convert.ToInt32(ddlSizegvRules.SelectedValue);
                gvRules.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
