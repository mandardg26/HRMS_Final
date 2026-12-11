using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class RoleAdmin : System.Web.UI.Page
    {
        Service se = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                
                getDept();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;
            string status = DropDownList1.SelectedValue;
            
            var em = new Roles()
            {
               RoleName=name,
                Status = status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddRoles(em);


            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            var em = new Roles()
            {
                RoleId = int.Parse(ViewState["RoleId"].ToString()),
                RoleName = TextBox2.Text,
                Status = DropDownList2.SelectedValue,
            };
            string msg = se.EditRoles(em);
            getDept();
        }

        public void getDept() {
            var dv = se.ShowRoles();
            Repeater1.DataSource = dv;
            Repeater1.DataBind();
        
        
        }

        public void FilterRole()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterRoles(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }

        protected void btnDelete_Click(object sender, EventArgs e) {

            LinkButton btn = (LinkButton)sender;

            var em = new Roles()
            {
                RoleId = int.Parse(btn.CommandArgument)
            };
            string msg = se.DelRoles(em);
            getDept();

        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["RoleId"] = id;

            var vd = se.ShowRoles();

            for (int i = 0; i < vd.Count; i++)
            {
                if (vd[i].RoleId == id)
                {
                    TextBox2.Text = vd[i].RoleName;
                    DropDownList2.SelectedValue = vd[i].Status;
                    break;
                }
            }
            ClientScript.RegisterStartupScript(
    this.GetType(),
    "OpenRoleModal",
    "window.addEventListener('load', function() {" +
    "bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_department')).show();" +
    "});",
    true
);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRole();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRole();
        }


    }
}