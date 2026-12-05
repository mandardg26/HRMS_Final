using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using HRMS.Interface;
using HRMS.Models;

using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace HRMS
{
    public class FileUploadService : IFileUpload

    {
        SqlConnection conn; 
        public FileUploadService(){

            string connStr = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(connStr);
            conn.Open();
        }

        public void UploadFile(FileUpload f)
        {
            string q = "exec dbo.sp_FileUploads @Action='INSERT', @FileName=@Name, @FilePath=@Path, @UserId=@Uid";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Name", f.FileName);
            cmd.Parameters.AddWithValue("@Path", f.FilePath);
            cmd.Parameters.AddWithValue("@Uid", f.UserId);

            cmd.ExecuteNonQuery();
        }


        public int GetUserId(string email)
        {
            string q = "exec sp_GetUserId @Email";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Email", email);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }
    }
}
    
