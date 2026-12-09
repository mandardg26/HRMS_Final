using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    internal interface IEmployeeDocName
    {
        void AddEmployeeDocName(EmployeeDocName d);

        List<EmployeeDocName> GetEmployeeDocNames();
    }
}