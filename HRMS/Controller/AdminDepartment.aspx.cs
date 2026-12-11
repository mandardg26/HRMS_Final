using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminDepartment : System.Web.UI.Page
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
            string status=DropDownList1.SelectedValue;
           
            var em = new Department()
            {
                DName=name,
                Status=status,
                CreatedBy = Session["Admin"].ToString()
            };
            string msg = se.AddDepartment(em);


             Response.Write("<script>alert('" + msg+"');</script>");
            getDept();

        }


        public void getDept() {

            var vd = se.ShowDepartments();
            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            var em = new Department() {
                DepartmentId = int.Parse(ViewState["DepartmentId"].ToString()),
            DName = TextBox2.Text,
                Status = DropDownList2.SelectedValue,
            };
            string msg=se.EditDept(em);
            Response.Write("<script>alert('" + msg + "');</script>");
            getDept();
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            var em = new Department()
            {
                DepartmentId = int.Parse(btn.CommandArgument)
            };
            string msg=se.DelDept(em);
            getDept();


        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            int id = int.Parse(btn.CommandArgument);

            ViewState["DepartmentId"] = id;

            var vd = se.ShowDepartments();

            for (int i = 0; i < vd.Count; i++)
            {
                if (vd[i].DepartmentId == id)
                {
                    TextBox2.Text = vd[i].DName;
                    DropDownList2.SelectedValue = vd[i].Status;
                    break;
                }
            }
            ClientScript.RegisterStartupScript(
         this.GetType(),
         "popup",
         "window.addEventListener('load', function() { bootstrap.Modal.getOrCreateInstance(document.getElementById('edit_department')).show(); });",
         true);




        }

        public void FilterDept()
        {
            string status = ddlStatus.SelectedValue;
            string sort = ddlSort.SelectedValue;

            if (string.IsNullOrEmpty(sort))
            {
                sort = "DESC";
            }

            var vd = se.FilterDepartments(status, sort);

            Repeater1.DataSource = vd;
            Repeater1.DataBind();
        }


        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDept();
        }


        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDept();
        }

    }
}