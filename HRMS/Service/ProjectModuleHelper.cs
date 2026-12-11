using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;

namespace HRMS.Services
{
    internal static class ProjectModuleHelper
    {
        public const int MaxUploadBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly HashSet<string> AllowedLogoExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".gif", ".webp"
        };

        private static readonly HashSet<string> AllowedDocumentExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".csv", ".zip", ".png", ".jpg", ".jpeg", ".gif", ".webp"
        };

        public static readonly HashSet<string> AllowedPriorities = new HashSet<string>(StringComparer.Ordinal)
        {
            "High", "Medium", "Low"
        };

        public static readonly HashSet<string> AllowedProjectStatuses = new HashSet<string>(StringComparer.Ordinal)
        {
            "Active", "Inactive"
        };

        public static readonly HashSet<string> AllowedTaskStatuses = new HashSet<string>(StringComparer.Ordinal)
        {
            "Pending", "Inprogress", "Onhold", "Completed"
        };

        public static string SaveUploadedFile(HttpPostedFile file, string uploadPhysicalRoot, bool isLogoOnly, out string errorMessage)
        {
            errorMessage = null;
            if (file == null || file.ContentLength <= 0)
            {
                return null;
            }

            if (file.ContentLength > MaxUploadBytes)
            {
                errorMessage = "Uploaded file exceeds the 5 MB maximum size limit.";
                return null;
            }

            string rawExt = Path.GetExtension(file.FileName) ?? string.Empty;
            var allowedSet = isLogoOnly ? AllowedLogoExtensions : AllowedDocumentExtensions;
            string matchedExt = null;
            foreach (string ext in allowedSet)
            {
                if (string.Equals(rawExt, ext, StringComparison.OrdinalIgnoreCase))
                {
                    matchedExt = ext;
                    break;
                }
            }

            if (matchedExt == null)
            {
                errorMessage = isLogoOnly
                    ? "Logo must be an image file (.png, .jpg, .jpeg, .gif, .webp)."
                    : "Attachment must be a valid document or image file (.pdf, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .txt, .csv, .zip, .png, .jpg, .jpeg).";
                return null;
            }

            if (isLogoOnly && !string.IsNullOrEmpty(file.ContentType) &&
                !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Invalid image content type for project logo.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(uploadPhysicalRoot))
            {
                errorMessage = "Upload directory path is not configured.";
                return null;
            }

            Directory.CreateDirectory(uploadPhysicalRoot);

            string baseName = Path.GetFileNameWithoutExtension(file.FileName) ?? "file";
            string safeBase = Regex.Replace(baseName, @"[^a-zA-Z0-9_-]", "");
            if (safeBase.Length > 30)
            {
                safeBase = safeBase.Substring(0, 30);
            }
            if (string.IsNullOrEmpty(safeBase))
            {
                safeBase = "file";
            }

            string storedFileName = $"{Guid.NewGuid():N}_{safeBase}{matchedExt}";
            string physicalPath = Path.Combine(uploadPhysicalRoot, storedFileName);
            file.SaveAs(physicalPath);

            return $"uploads/projects/{storedFileName}";
        }

        public static string FormatSqlError(SqlException ex, string fallbackMessage)
        {
            if (ex == null)
            {
                return fallbackMessage;
            }

            switch (ex.Number)
            {
                case 50001:
                    return "The selected project could not be found.";
                case 50002:
                    return "This project cannot be deleted because timesheet entries exist for it. Please mark the project as Inactive instead.";
                case 50003:
                    return "Project status must be Active or Inactive.";
                case 50004:
                    return "Task status must be Pending, Inprogress, Onhold, or Completed.";
                case 50005:
                    return "The selected task could not be found.";
                case 50006:
                    return "Task percentage must be between 0 and 100.";
                default:
                    return fallbackMessage;
            }
        }
    }
}
