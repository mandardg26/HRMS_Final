using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace HRMS
{
    public static class ModuleTools
    {
        public static string SessionKey(string role)
        {
            if (role == "Employee") return "Usession";
            return role;
        }

        public static int? SelectedId(DropDownList list)
        {
            int id;
            if (int.TryParse(list.SelectedValue, out id) && id > 0) return id;
            return null;
        }

        public static int RequiredId(DropDownList list)
        {
            int? id = SelectedId(list);
            if (!id.HasValue) throw new Exception("Please select a value.");
            return id.Value;
        }

        public static int WholeNumber(TextBox box)
        {
            int number;
            if (!int.TryParse(box.Text.Trim(), out number))
                throw new Exception("Enter a valid whole number.");
            return number;
        }

        public static decimal Amount(TextBox box)
        {
            decimal number;
            if (!decimal.TryParse(box.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out number))
                throw new Exception("Enter a valid amount (use a decimal point).");
            return number;
        }

        public static DateTime? DateValue(TextBox box)
        {
            if (String.IsNullOrWhiteSpace(box.Text)) return null;
            DateTime date;
            if (!DateTime.TryParse(box.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new Exception("Enter a valid date or time.");
            return date;
        }

        public static void CheckDateRange(TextBox start, TextBox end)
        {
            DateTime? a = DateValue(start);
            DateTime? b = DateValue(end);
            if (a.HasValue && b.HasValue && a.Value > b.Value)
                throw new Exception("End date must not be earlier than start date.");
        }

        public static void FillList(DropDownList list, DataTable table, string value, string text, string first)
        {
            list.DataSource = table;
            list.DataValueField = value;
            list.DataTextField = text;
            list.DataBind();
            if (first != null) list.Items.Insert(0, new ListItem(first, ""));
        }

        public static void SelectValue(DropDownList list, object value)
        {
            string text = Convert.ToString(value);
            if (list.Items.FindByValue(text) != null) list.SelectedValue = text;
        }

        public static string Message(DataTable table)
        {
            if (table.Rows.Count == 0) return "No changes made.";
            return Convert.ToString(table.Rows[0][0]);
        }

        public static string DateText(object value, string format)
        {
            if (value == null || value == DBNull.Value) return "";
            return Convert.ToDateTime(value).ToString(format, CultureInfo.InvariantCulture);
        }

        public static string StatusClass(object value)
        {
            string status = Convert.ToString(value);
            if (status == "Present" || status == "Approved" || status == "Active" || status == "Generated")
                return "badge bg-success";
            if (status == "Absent" || status == "Rejected" || status == "Inactive")
                return "badge bg-danger";
            return "badge bg-warning text-dark";
        }

        public static void BindGrid(GridView grid, DataTable table, StateBag state)
        {
            DataView view = table.DefaultView;
            string sort = Convert.ToString(state[grid.ID + "Sort"]);
            if (!String.IsNullOrEmpty(sort)) view.Sort = sort;
            int last = Math.Max(0, (table.Rows.Count - 1) / grid.PageSize);
            if (grid.PageIndex > last) grid.PageIndex = last;
            grid.DataSource = view;
            grid.DataBind();
        }

        public static void SortGrid(GridView grid, GridViewSortEventArgs e, StateBag state)
        {
            string old = Convert.ToString(state[grid.ID + "Sort"]);
            state[grid.ID + "Sort"] = old == e.SortExpression + " ASC"
                ? e.SortExpression + " DESC" : e.SortExpression + " ASC";
            grid.PageIndex = 0;
        }

        public static string SelectedIds(GridView grid)
        {
            List<string> ids = new List<string>();
            foreach (GridViewRow row in grid.Rows)
            {
                CheckBox box = (CheckBox)row.FindControl("chkSelect");
                if (box != null && box.Checked)
                    ids.Add(Convert.ToString(grid.DataKeys[row.RowIndex].Value));
            }
            if (ids.Count == 0) throw new Exception("Select at least one row.");
            return String.Join(",", ids);
        }

        public static void FillMonths(DropDownList list, bool all)
        {
            list.Items.Clear();
            if (all) list.Items.Add(new ListItem("All months", ""));
            for (int month = 1; month <= 12; month++)
                list.Items.Add(new ListItem(CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month), month.ToString()));
            if (!all) list.SelectedValue = DateTime.Today.Month.ToString();
        }

        public static void FillYears(DropDownList list, bool all)
        {
            list.Items.Clear();
            if (all) list.Items.Add(new ListItem("All years", ""));
            for (int year = 2000; year <= Math.Max(2100, DateTime.Today.Year); year++)
                list.Items.Add(new ListItem(year.ToString(), year.ToString()));
            if (!all) list.SelectedValue = DateTime.Today.Year.ToString();
        }

        // CSV is a real spreadsheet-friendly download. Excel opens it without a package.
        public static void ExportCsv(HttpResponse response, DataTable table, string name)
        {
            StringBuilder csv = new StringBuilder();
            foreach (DataColumn column in table.Columns)
            {
                if (column.Ordinal > 0) csv.Append(",");
                csv.Append(CsvCell(column.ColumnName));
            }
            csv.AppendLine();
            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0) csv.Append(",");
                    csv.Append(CsvCell(Convert.ToString(row[i], CultureInfo.InvariantCulture)));
                }
                csv.AppendLine();
            }
            response.Clear();
            response.ContentType = "text/csv";
            response.ContentEncoding = Encoding.UTF8;
            response.AddHeader("Content-Disposition", "attachment; filename=" + name + ".csv");
            response.Write("\uFEFF" + csv.ToString());
            response.End();
        }

        // Print every filtered row, not just the current GridView page.
        public static void PrintTable(HttpResponse response, DataTable table, string title)
        {
            StringBuilder page = new StringBuilder();
            page.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><title>");
            page.Append(HttpUtility.HtmlEncode(title));
            page.Append("</title><style>body{font-family:Arial;margin:24px;color:#222}table{border-collapse:collapse;width:100%;font-size:11px}th,td{border:1px solid #bbb;padding:7px;text-align:left}th{background:#eee}thead{display:table-header-group}@media print{button{display:none}}</style></head><body>");
            page.Append("<button onclick='window.print()'>Print / Save PDF</button><h2>");
            page.Append(HttpUtility.HtmlEncode(title));
            page.Append("</h2><p>Records: " + table.Rows.Count + "</p><table><thead><tr>");
            foreach (DataColumn column in table.Columns)
                page.Append("<th>" + HttpUtility.HtmlEncode(column.ColumnName) + "</th>");
            page.Append("</tr></thead><tbody>");
            foreach (DataRow row in table.Rows)
            {
                page.Append("<tr>");
                foreach (DataColumn column in table.Columns)
                    page.Append("<td>" + HttpUtility.HtmlEncode(Convert.ToString(row[column])) + "</td>");
                page.Append("</tr>");
            }
            page.Append("</tbody></table><script>window.onload=function(){window.print();};</script></body></html>");
            response.Clear();
            response.ContentType = "text/html";
            response.ContentEncoding = Encoding.UTF8;
            response.Write(page.ToString());
            response.End();
        }

        private static string CsvCell(string value)
        {
            if (value.Length > 0 && "=+-@\t\r".IndexOf(value[0]) >= 0)
                value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
