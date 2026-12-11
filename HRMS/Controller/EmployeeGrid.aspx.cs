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
                GetGridDesignations();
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


        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRole.SelectedItem.Text == "Admin")
            {
                divDepartment.Visible = false;
                divManager.Visible = false;
                divDesignation.Visible = false;
            }
            else
            {
                divDepartment.Visible = true;
                divManager.Visible = true;
                divDesignation.Visible = true;
            }
        }



            public void GetGridDesignations()
        {
            var designations = se.ShowDesignationsEmp();

            ddlGridDesignation.DataSource = designations;
            ddlGridDesignation.DataTextField = "Name";
            ddlGridDesignation.DataValueField = "DesignationId";
            ddlGridDesignation.DataBind();

            ddlGridDesignation.Items.Insert(
                0, new ListItem("All Designations", ""));
        }
        protected void ddlGridDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            FilterEmployeeGrid();
        }
        protected void ddlGridSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterEmployeeGrid();
        }

        public void FilterEmployeeGrid()
        {
            int? designationId = null;

            if (!string.IsNullOrEmpty(ddlGridDesignation.SelectedValue))
            {
                designationId = int.Parse(ddlGridDesignation.SelectedValue);
            }

            var emp = se.FilterEmployeeList(null, null, designationId, "All", "DESC");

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
  




    }
}