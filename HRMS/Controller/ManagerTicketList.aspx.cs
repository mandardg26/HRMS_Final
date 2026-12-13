
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Models;
using HRMS.TicketServices;


namespace HRMS.Controller
{
    public partial class ManagerTicketList : System.Web.UI.Page
    {

        TicketService ts = new TicketService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Manager"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadTickets();
            }
        }

        private void LoadTickets()
        {
            try
            {
              
                string priority = ddlPriority.SelectedValue;
                string status = ddlStatus.SelectedValue;
                string sort = "Newest";

               
                DataTable dt = ts.FetchAll(
                    priority,
                    status,
                    sort,
                    null
                );

               
                lblCount.Text = "Total Tickets: " + dt.Rows.Count;

               
                rptTickets.DataSource = dt;
                rptTickets.DataBind();


                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text = "No tickets found.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.Text = "";
                    lblMessage.Visible = false;
                }
            }
            catch (Exception ex)
            {
               
                lblCount.Text = "Unable to load tickets.";

                lblMessage.Text =
                    "Error loading tickets: " +
                    Server.HtmlEncode(ex.Message);

                lblMessage.Visible = true;
            }
        }

        
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }
    }


}
