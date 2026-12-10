using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    internal interface IEmployeeDocName
    {
        void AddEmployeeDocName(EmployeeDocName d);

        List<EmployeeDocName> GetEmployeeDocNames();

        EmployeeDocName GetEmployeeDocNameById(int Id);

        void UpdateEmployeeDocName(EmployeeDocName d);

        void DeleteEmployeeDocName(int Id);
    }
}