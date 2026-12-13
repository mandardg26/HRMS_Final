using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface ITicketService
    {

        
      int CreateTicketAsync(Ticket ticket);
       List<Ticket> FetchTicketsAsync(string priority, string status, string sortBy);
       List<Ticket> FetchTicketByIdAsync(int ticketId);
       bool UpdateTicketAsync(Ticket t);
       bool DeleteTicketAsync(int ticketId);
        List<TicketStats> FetchStatsAsync();
         string AddReplyAsync(TicketReply r);
       List <TicketReply> FetchRepliesAsync(int ticketId);


        //string AddEmp(Emp e);
        //List<Emp2> FetchEmps();
    }
}
