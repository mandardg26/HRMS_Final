using HRMS.Models;
using HRMS.TrainingServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    public interface ITrainingService
    {
        List<TrainingModel> FetchAll();

        TrainingModel FetchById(int trainingId);

        bool Save(TrainingModel t, string createdBy);

        bool Update(TrainingModel t, string modifiedBy);

        bool Delete(int trainingId);

        List<LookupItem> FetchTrainers();

        List<LookupItem> FetchTrainingTypes();
    }
}
