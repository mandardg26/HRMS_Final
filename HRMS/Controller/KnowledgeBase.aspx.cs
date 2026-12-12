using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class KnowledgeBase : System.Web.UI.Page
    {
        Service se = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowKnowledgeBase();
            }
        }

        private void ShowKnowledgeBase()
        {
            rptKnowledgeBase.DataSource = se.ShowKnowledgeBaseTopics();
            rptKnowledgeBase.DataBind();
        }

        protected void rptKnowledgeBase_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                KnowledgeBaseTopics topic =
                    (KnowledgeBaseTopics)e.Item.DataItem;

                Repeater rptSubTopics =
                    (Repeater)e.Item.FindControl("rptSubTopics");

                rptSubTopics.DataSource = se.ShowSubTopics(topic.Id);
                rptSubTopics.DataBind();
            }
        }



    }
}