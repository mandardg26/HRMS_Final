using System;
using System.Data;
using System.Web.UI;

namespace HRMS.Controller
{
    public partial class EmployeePayslip : Page
    {
        private IHrmsInterface sr = new Service();

        private int userId;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            string sessionKey = ModuleTools.SessionKey("Employee");

            if (Session[sessionKey] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            string email = Convert.ToString(Session[sessionKey]);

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
                    LoadDropdowns();

                    BindPayslips();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void LoadDropdowns()
        {
            ModuleTools.FillMonths(ddlMonth, true);

            ModuleTools.FillYears(ddlYear, true);

            ddlMonth.Items[0].Text = "Select Month";

            ddlYear.Items[0].Text = "Select Year";
        }

        private void BindPayslips()
        {
            int? month = ModuleTools.SelectedId(ddlMonth);

            int? year = ModuleTools.SelectedId(ddlYear);

            DataTable dt = sr.PayslipList(
                userId,
                month,
                year,
                null,
                null,
                ""
            );

            gvPayslips.DataSource = dt;

            gvPayslips.DataBind();

            gvPayslips.Visible = dt.Rows.Count > 0;

            pnlEmpty.Visible = dt.Rows.Count == 0;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                BindPayslips();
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

            gvPayslips.Visible = false;

            pnlEmpty.Visible = false;
        }
    }
}
