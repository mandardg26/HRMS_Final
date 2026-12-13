
using System;
using HRMS.Models;

namespace HRMS
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        Service se = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            Employees emp = se.GetEmployeesCount();

            // We will bind these values to dashboard labels next.
        }
    }
}
