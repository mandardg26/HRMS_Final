using HRMS.EventServices;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class UserEvent : System.Web.UI.Page
    {

        EventService es = new EventService();

        protected void Page_Load(object sender, EventArgs e)
        {
         
            if (Session["Usession"] == null)
            {
                Response.Redirect("~/Controller/Auth.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindEvents();
            }
        }
        public void BindEvents()
        {
            gvEvents.DataSource = es.FetchEvents();
            gvEvents.DataBind();
        }

        protected void gvEvents_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvEvents.PageIndex = e.NewPageIndex;
            BindEvents();
        }

        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<EventItem> GetEvents()
        {
            if (HttpContext.Current.Session["Usession"] == null)
            {
                throw new Exception("Please login again.");
            }

            EventService service = new EventService();

            return service.FetchEvents();
        }

    }
}