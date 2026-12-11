using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface ITrainingTypeService
    {
        List<TrainingTypeModel> FetchAll();

        bool Save(string name, string description, string status);

        bool Update(int id, string name, string description, string status);

        bool Delete(int id);
    }
}
