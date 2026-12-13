using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface ITrainerService
    {


        List<TrainerModel> fetchAll();

        bool Save(TrainerModel t);

        bool Update(TrainerModel t);

        bool Delete(int trainerId);
    }
}
