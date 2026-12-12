using System;
using HRMS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface ICompanyLetter
    {
        List<CompanyLetter> GetCompanyLetters(string email);
    }
}
