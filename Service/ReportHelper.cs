//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Linq;
//using System.Text;
//using System.Web;

//namespace HRMS.ReportLogic
//{
//    /// Small display helpers used by the report pages (badges, avatars, card text, CSV export)
//    public static class ReportHelper
//    {
//        /// Summary card text. fmt = "int" or "money"
//        public static string CardValue(object v, string fmt)
//        {
//            if (v == null) return fmt == "money" ? "$0.00" : "0";
//            if (fmt == "money")
//                return "$" + Convert.ToDecimal(v).ToString("0.00", CultureInfo.InvariantCulture);
//            return Convert.ToString(v, CultureInfo.InvariantCulture);
//        }

//        /// Percentage text for progress bars / mini donuts
//        public static string Percent(object value, object total)
//        {
//            double v = Convert.ToDouble(value, CultureInfo.InvariantCulture);
//            double t = Convert.ToDouble(total, CultureInfo.InvariantCulture);
//            if (t <= 0) return "0";
//            return Math.Round(v * 100.0 / t, 1).ToString("0.#", CultureInfo.InvariantCulture);
//        }

//        /// Coloured status / priority pill
//        public static string Badge(object value)
//        {
//            string t = (value ?? "").ToString().Trim();
//            if (t.Length == 0) return "";
//            string cls;
//            switch (t.ToLower().Replace(" ", ""))
//            {
//                case "present":
//                case "active":
//                case "completed":
//                case "approved":
//                case "paid":
//                case "low":
//                    cls = "badge-success"; break;
//                case "absent":
//                case "inactive":
//                case "rejected":
//                case "high":
//                    cls = "badge-danger"; break;
//                case "pending":
//                case "inprogress":
//                    cls = "badge-info"; break;
//                case "onhold":
//                case "medium":
//                case "halfday":
//                    cls = "badge-warning"; break;
//                default:
//                    cls = "badge-secondary"; break;
//            }
//            return "<span class=\"badge " + cls + " d-inline-flex align-items-center badge-xs\">" +
//                   "<i class=\"ti ti-point-filled me-1\"></i>" + HttpUtility.HtmlEncode(t) + "</span>";
//        }

//        private const string DefaultAvatar = "assets/img/users/user-01.jpg";

//        public static string AvatarUrl(object path)
//        {
//            string p = (path ?? "").ToString().Trim();
//            if (p.Length == 0) return VirtualPathUtility.ToAbsolute("~/" + DefaultAvatar);
//            if (p.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return p;
//            return VirtualPathUtility.ToAbsolute("~/" + p.TrimStart('~', '/'));
//        }

//        private static string AvatarImg(object path, string imgClass)
//        {
//            string fallback = VirtualPathUtility.ToAbsolute("~/" + DefaultAvatar);
//            return "<img src=\"" + HttpUtility.HtmlAttributeEncode(AvatarUrl(path)) + "\" class=\"" + imgClass +
//                   "\" alt=\"img\" onerror=\"this.onerror=null;this.src='" + fallback + "'\">";
//        }

//        /// Avatar + name cell
//        public static string Person(object name, object picture)
//        {
//            return "<div class=\"d-flex align-items-center\"><span class=\"avatar avatar-sm me-2 flex-shrink-0\">" +
//                   AvatarImg(picture, "rounded-circle") + "</span><h6 class=\"fw-medium fs-14 mb-0\">" +
//                   HttpUtility.HtmlEncode((name ?? "").ToString()) + "</h6></div>";
//        }

//        /// Stacked avatars for the Project "Members" column (comma separated picture paths)
//        public static string MemberAvatars(object pics)
//        {
//            string s = (pics ?? "").ToString();
//            if (s.Length == 0) return "-";
//            var sb = new StringBuilder("<div class=\"avatar-list-stacked avatar-group-sm\">");
//            foreach (string p in s.Split(',').Take(3))
//                sb.Append("<span class=\"avatar avatar-rounded\">" + AvatarImg(p, "border border-white") + "</span>");
//            sb.Append("</div>");
//            return sb.ToString();
//        }

//        /// Download the list as a CSV file (opens in Excel)
//        public static void ExportCsv<T>(HttpResponse response, List<T> rows, string fileName)
//        {
//            var cols = typeof(T).GetProperties()
//                                .Where(p => p.Name != "ProfilePicture" && p.Name != "MemberPics").ToList();
//            var sb = new StringBuilder();
//            sb.AppendLine(string.Join(",", cols.Select(c => Csv(c.Name))));
//            foreach (T row in rows)
//                sb.AppendLine(string.Join(",", cols.Select(c => Csv(c.GetValue(row, null)))));

//            response.Clear();
//            response.ContentType = "text/csv";
//            response.AddHeader("Content-Disposition", "attachment; filename=" + fileName + ".csv");
//            response.Write("\uFEFF" + sb);
//            response.Flush();
//            response.SuppressContent = true;
//            HttpContext.Current.ApplicationInstance.CompleteRequest();
//        }

//        private static string Csv(object v)
//        {
//            string s = v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture);
//            return "\"" + s.Replace("\"", "\"\"") + "\"";
//        }
//    }
//}
