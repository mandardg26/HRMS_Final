using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IFileUpload
    {
        void UploadFile(FileUpload f);

        int GetUserId(string email);

        List<FileUpload> GetFiles(int UserId);

        FileUpload GetFileById(int id, int UserId);

        void DeleteFile(int id, int UserId);
    }
}