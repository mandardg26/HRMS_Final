using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
  public interface ITicketService
    {

        DataTable FetchSummary(int? employeeId = null);

        DataTable FetchAll(string priority, string status,
                           string sort, int? employeeId = null);

        DataTable FetchById(int ticketId);

        List<Employee> FetchUsers();

        int Create(string title, string category, string subject,
                    string description, string priority,
                    string visibility, int employeeId);

        int Assign(int ticketId, int assignedTo,
                   int managerId, string comment);

        int StartWork(int ticketId, int employeeId);

        int AddComment(int ticketId, string comment, int employeeId);

        int Resolve(int ticketId, int employeeId,
                    string solution, string notes);

        int Close(int ticketId, int employeeId, string remarks);

        int Reopen(int ticketId, int employeeId, string remarks);

        int AddAttachment(int ticketId, string fileName,
                          string filePath, int employeeId);


        int Update(int ticketId, string title, string category,
           string subject, string description,
           string priority, string visibility);

        int Delete(int ticketId);

    }
}
