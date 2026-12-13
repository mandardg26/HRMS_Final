using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminDocument
    {
        void AddAdminDocument(AdminDocument d);

        DataTable GetEmployees();

        List<AdminDocument> GetAdminDocuments();

        AdminDocument GetAdminDocumentById(int AdminDocId);

        void DeleteAdminDocument(int AdminDocId);
    }
}
