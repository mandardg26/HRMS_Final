using System;

namespace HRMS.Controller
{
    public partial class AdminDepartment : System.Web.UI.Page
    {
        Service se = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
          

        }

   

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;
            string status=DropDownList1.SelectedValue;
            var em = new Department()
            {
                DName=name,
                Status=status
            };
            string msg = se.AddDepartment(em);


             Response.Write("<script>alert('" + msg+"');</script>");



        }
    }
}