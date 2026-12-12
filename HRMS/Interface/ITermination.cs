using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface ITermination
    {
        void AddTremination(Termination t);

        List<Termination> GetTermination();

        void UpdateTermination(Termination t);

        void DeleteTermination(int TerminationId);

        DataTable GetEmployees();

        Termination GetTerminationById(int id);
    }
}
