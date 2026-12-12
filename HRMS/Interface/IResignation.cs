using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IResignation
    {
        void AddResignation(Resignation r);

        List<Resignation> GetResignation();

        Resignation GetResignationById(int id);

        void UpdateResignation(Resignation r);

        void DeleteResignation(int ResignationId);

        DataTable GetEmployees();
    }
}
