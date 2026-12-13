using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Eventview : System.Web.UI.Page
    {

        private const string ConnName = "dbconn";
        private const string SP_FETCH_EVENT = "dbo.sp_FetchEvent";

        private static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings[ConnName].ConnectionString; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Usession"] == null && Session["Admin"] == null && Session["Manager"] == null)
            {
                Response.Redirect("~/Login.aspx");  
                return;
            }

            if (!IsPostBack)
                BindGrid();

        }

        private void BindGrid()
        {
            gvEvents.DataSource = GetEventsTable();
            gvEvents.DataBind();
        }

        protected void gvEvents_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEvents.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private static string Col(DataTable dt, params string[] names)
        {
            foreach (string n in names)
                foreach (DataColumn c in dt.Columns)
                    if (string.Equals(c.ColumnName, n, StringComparison.OrdinalIgnoreCase))
                        return c.ColumnName;
            return null;
        }

        private static string Val(DataRow r, string col)
        {
            return (col == null || r[col] == DBNull.Value) ? "" : Convert.ToString(r[col]);
        }

        
        private static DataTable GetEventsTable()
        {
            var src = new DataTable();
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(SP_FETCH_EVENT, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                da.Fill(src);
            }

            string cId = Col(src, "Id", "EventId", "ID");
            string cTitle = Col(src, "Title", "EventTitle", "Name");
            string cDate = Col(src, "EventDate", "Date", "Event_Date", "StartDate");
            string cColor = Col(src, "Color", "Colour", "EventColor");

            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("EventDate", typeof(DateTime));
            dt.Columns.Add("Color", typeof(string));

            foreach (DataRow r in src.Rows)
            {
                DateTime d; DateTime.TryParse(Val(r, cDate), out d);
                int id; int.TryParse(Val(r, cId), out id);
                string color = Val(r, cColor);
                if (string.IsNullOrEmpty(color)) color = "#f26522";
                dt.Rows.Add(id, Val(r, cTitle), d, color);
            }

            DataView dv = dt.DefaultView;
            dv.Sort = "EventDate ASC";
            return dv.ToTable();
        }

        public class EventDto
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Date { get; set; }
            public string Color { get; set; }
        }

        [WebMethod]
        public static List<EventDto> GetEvents()
        {
            var list = new List<EventDto>();
            foreach (DataRow r in GetEventsTable().Rows)
            {
                list.Add(new EventDto
                {
                    Id = Convert.ToInt32(r["Id"]),
                    Title = Convert.ToString(r["Title"]),
                    Date = Convert.ToDateTime(r["EventDate"]).ToString("yyyy-MM-dd"),
                    Color = Convert.ToString(r["Color"])
                });
            }
            return list;
        }
    }
}