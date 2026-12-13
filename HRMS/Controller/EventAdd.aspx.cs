using HRMS.EventServices;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{

    public partial class EventAdd : System.Web.UI.Page
    {
        EventService es = new EventService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEvents();
            }
        }

        private void BindEvents()
        {
            gvEvents.DataSource = es.FetchEvents();
            gvEvents.DataBind();
        }

     
        protected void gvEvents_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvEvents.PageIndex = e.NewPageIndex;
            BindEvents();
        }

      
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<EventItem> GetEvents()
        {
            EventService service = new EventService();

            return service.FetchEvents();
        }

        
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<EventTypeItem> GetEventTypes()
        {
            EventService service = new EventService();

            return service.FetchEventTypes();
        }

      
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string AddEvent(
            string title,
            string date,
            int typeId)
        {
            if (HttpContext.Current.Session["Admin"] == null)
            {
                return "Please login as Admin.";
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(date) ||
                typeId <= 0)
            {
                return "Please enter valid event details.";
            }

            DateTime eventDate;

            if (!DateTime.TryParseExact(
                date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out eventDate))
            {
                return "Please select a valid event date.";
            }

            EventService service = new EventService();

            bool result = service.AddEvent(
                title.Trim(),
                eventDate,
                typeId
            );

            return result ? "OK" : "Event not added.";
        }


    }
}