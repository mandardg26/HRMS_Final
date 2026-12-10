using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{  

    
    public partial class EmployeeGrid : System.Web.UI.Page
    {

        Service se = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getEmployeeGrid();
                GetEmployeeCount();
            }
        }

        public void getEmployeeGrid()
        {
            var emp = se.ShowEmployees();
            var stats = se.GetEmployeeProjectStats();

            foreach (var e in emp)
            {
                foreach (var st in stats)
                {
                    if (e.UserId == st.UserId)
                    {
                        e.TotalProjects = st.TotalProjects;
                        e.DoneTasks = st.DoneTasks;
                        e.ProgressTasks = st.ProgressTasks;
                        e.TotalTasks = st.TotalTasks;
                        e.Productivity = st.Productivity;
                    }
                }
            }

            rptEmployeeGrid.DataSource = emp;
            rptEmployeeGrid.DataBind();
        }

        public void GetEmployeeCount()
        {
            var emp = se.GetEmployeesCount();

            lblTotalEmployees.Text = emp.TotalEmployees.ToString();
            lblActiveEmployees.Text = emp.ActiveEmployees.ToString();
            lblInactiveEmployees.Text = emp.InactiveEmployees.ToString();
            lblNewJoiners.Text = emp.NewJoiners.ToString();
        }



    }
}