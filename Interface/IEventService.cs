using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    public  interface IEventService
    {
        List<EventItem> FetchEvents();
        List<EventTypeItem> FetchEventTypes();
        bool AddEvent(string title, DateTime eventDate, int eventTypeId);
    }
}
