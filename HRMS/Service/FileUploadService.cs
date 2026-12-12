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

        public List<FileUpload> GetFiles(int UserId)
        {
            List<FileUpload> list = new List<FileUpload>();
            string q = $"exec dbo.sp_FileUploads @Action='SELECT', @UserId={UserId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["id"]);
                string FileName = rdr["FileName"].ToString();
                string FilePath = rdr["FilePath"].ToString();
                int uid = Convert.ToInt32(rdr["UserId"]);

                FileUpload obj = new FileUpload()
                {
                    id = id,
                    FileName = FileName,
                    FilePath = FilePath,
                    UserId = uid
                };
                list.Add(obj);
            }
            return list;
        }


        public FileUpload GetFileById(int id, int UserId)
        {
            string q = "exec dbo.sp_FileUploads @Action='VIEW', @id=@Id, @UserId=@Uid";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Uid", UserId);

            SqlDataReader rdr = cmd.ExecuteReader();

            FileUpload obj = null;

            if (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["id"]);
                string FileName = rdr["FileName"].ToString();
                string FilePath = rdr["FilePath"].ToString();
                int uid = Convert.ToInt32(rdr["UserId"]);

                obj = new FileUpload()
                {
                    id = Id,
                    FileName = FileName,
                    FilePath = FilePath,
                    UserId = uid
                };
            }

            rdr.Close();

            return obj;
        }


        public void DeleteFile(int id, int UserId)
        {
            string q = "exec dbo.sp_FileUploads @Action='DELETE', @id=@Id, @UserId=@Uid";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Uid", UserId);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
    
