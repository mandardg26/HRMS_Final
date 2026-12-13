using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class EventItem
    {
        public string Title { get; set; }
        public string Date { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }

    }

    public class EventTypeItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}