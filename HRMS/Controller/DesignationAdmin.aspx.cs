using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class DesignationAdmin : System.Web.UI.Page
    {
        Service se=new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getDept();
                GetDepartment();
            }

        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["Admin"] == null)
            {
                Response.Write("Admin Session is NULL");
                return;
            }
            string name = TextBox1.Text;
            int did = int.Parse(DropDownList1.SelectedValue);
            string status = DropDownList2.SelectedValue;

            var em = new Designation()
            {
                Name = name,
                DepartmentId=did,
                Status = status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddDesgns(em);


            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();

        }

        public void GetDepartment() {

            var dv = se.DropDept();
            DropDownList1.DataSource = dv;
            DropDownList1.DataTextField = "Dname";
            DropDownList1.DataValueField = "DepartmentId";
            DropDownList1.DataBind();

        
        }
        public void getDept()
        {
            var dv = se.Showdesignation();
            Repeater1.DataSource = dv;
            Repeater1.DataBind();


        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            var em = new Designation()
            {
                DesignationId = int.Parse(ViewState["DesignationId"].ToString()),
                 DepartmentId=int.Parse(DropDownList1.SelectedValue),
                Status = DropDownList2.SelectedValue,
            };
            string msg = se.EditDesgns(em);
            getDept();

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;

            var em = new Designation()
            {
                DesignationId = int.Parse(btn.CommandArgument)
            };
            string msg = se.DelDesgns(em);
            getDept();

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

        }


        public void FilterDesignation()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterDesignations(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDesignation();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDesignation();
        }

    }
}