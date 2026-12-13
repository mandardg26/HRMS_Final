using System;
using HRMS.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IPromotion
    {
        void AddPromotion(Promotion p);

        List<Promotion> GetPromotion();

        DataTable GetEmployees();

        Promotion GetPromotionById(int id);

        void UpdatePromotion(Promotion p);

        void DeletePromotion(int PromotionId);
    }
}
