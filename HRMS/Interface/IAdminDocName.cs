using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    internal interface IAdminDocName
    {
        void AddAdminDocName(AdminDocName d);

        List<AdminDocName> GetAdminDocNames();

        AdminDocName GetAdminDocNameById(int Id);

        void UpdateAdminDocName(AdminDocName d);

        void DeleteAdminDocName(int Id);
    }
}