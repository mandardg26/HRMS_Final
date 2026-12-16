using HRMS.Models;
using HRMS.Models.HRMS.Models;
using System.Collections.Generic;

namespace HRMS.Interface
{
    public interface IEmployeeUploadedDocument
    {
        List<EmployeeUploadedDocument> GetEmployeeUploadedDocuments();
    }
}