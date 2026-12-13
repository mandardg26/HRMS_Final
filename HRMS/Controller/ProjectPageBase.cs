using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller
{
    /// <summary>
    /// Base page for the Projects module providing master selection, service access, and shared UI helpers.
    /// </summary>
    public class ProjectPageBase : Page
    {
        protected IProjectService ProjectSvc { get; } = new ProjectService();
        protected ITaskService TaskSvc { get; } = new TaskService();
        protected ITaskBoardService TaskBoardSvc { get; } = new TaskBoardService();

        protected void Page_PreInit(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (Session["Manager"] != null && Session["Admin"] == null)
            {
                MasterPageFile = "~/Controller/Manager.Master";
            }
            else
            {
                MasterPageFile = "~/Controller/Admin.Master";
            }
        }

        protected string UploadPhysicalRoot => Server.MapPath("~/uploads/projects");

        protected string ResolveMediaPath(string dbPath, string fallbackControllerAsset)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                return fallbackControllerAsset;
            }

            string clean = dbPath.Trim().Replace("\\", "/");
            if (clean.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                clean.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return clean;
            }

            if (clean.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
            {
                clean = clean.Substring("wwwroot/".Length);
            }

            clean = clean.TrimStart('~', '/');
            if (clean.StartsWith("assets/", StringComparison.OrdinalIgnoreCase))
            {
                return clean;
            }

            return ResolveUrl("~/" + clean);
        }

        protected string GetPriorityDotClass(string priority)
        {
            switch ((priority ?? string.Empty).Trim())
            {
                case "High":
                    return "text-danger";
                case "Low":
                    return "text-success";
                default:
                    return "text-warning";
            }
        }

        protected string GetPriorityDotBgClass(string priority)
        {
            switch ((priority ?? string.Empty).Trim())
            {
                case "High":
                    return "bg-transparent-danger";
                case "Low":
                    return "bg-transparent-success";
                default:
                    return "bg-transparent-warning";
            }
        }

        protected string GetPriorityBadgeClass(string priority)
        {
            switch ((priority ?? string.Empty).Trim())
            {
                case "High":
                    return "badge-danger";
                case "Low":
                    return "badge-success";
                default:
                    return "badge-warning";
            }
        }

        protected string GetProjectStatusBadgeClass(string status)
        {
            return string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "badge-danger"
                : "badge-success";
        }

        protected string GetTaskStatusBadgeClass(string status)
        {
            switch ((status ?? string.Empty).Trim())
            {
                case "Completed":
                    return "badge-success";
                case "Inprogress":
                    return "badge-warning";
                case "Onhold":
                    return "badge-danger";
                default:
                    return "badge-info";
            }
        }

        protected string RenderAvatarStack(IEnumerable<ProjectMember> members, int maxVisible = 3)
        {
            var list = members != null ? members.ToList() : new List<ProjectMember>();
            if (list.Count == 0)
            {
                return "<span class=\"text-muted fs-12\">Unassigned</span>";
            }

            var sb = new StringBuilder();
            sb.Append("<div class=\"avatar-list-stacked avatar-group-sm\">");
            int take = Math.Min(maxVisible, list.Count);
            for (int i = 0; i < take; i++)
            {
                var m = list[i];
                string fallback = $"assets/img/profiles/avatar-0{(i % 9) + 1}.jpg";
                string imgSrc = HttpUtility.HtmlAttributeEncode(ResolveMediaPath(m.ProfilePicture, fallback));
                string title = HttpUtility.HtmlAttributeEncode(string.IsNullOrWhiteSpace(m.FullName) ? "Member" : m.FullName);
                sb.AppendFormat(
                    "<span class=\"avatar avatar-rounded\" title=\"{0}\"><img class=\"border border-white\" src=\"{1}\" alt=\"{0}\" /></span>",
                    title, imgSrc);
            }

            if (list.Count > maxVisible)
            {
                sb.AppendFormat(
                    "<span class=\"avatar bg-primary avatar-rounded text-fixed-white fs-12 fw-medium\">+{0}</span>",
                    list.Count - maxVisible);
            }
            sb.Append("</div>");
            return sb.ToString();
        }

        protected void ShowAlert(Literal alertLiteral, string message, bool isSuccess, bool isWarning = false)
        {
            if (alertLiteral == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                alertLiteral.Text = string.Empty;
                alertLiteral.Visible = false;
                return;
            }

            string css = isWarning
                ? "alert-warning"
                : (isSuccess ? "alert-success" : "alert-danger");
            string icon = isWarning
                ? "ti-alert-triangle"
                : (isSuccess ? "ti-circle-check" : "ti-alert-circle");

            alertLiteral.Text = string.Format(
                "<div class=\"alert {0} alert-dismissible fade show d-flex align-items-center mb-3\" role=\"alert\">" +
                "<i class=\"ti {1} me-2 fs-18\"></i><div>{2}</div>" +
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Close\"></button></div>",
                css,
                icon,
                HttpUtility.HtmlEncode(message));
            alertLiteral.Visible = true;
        }

        protected void ShowServiceResult(Literal alertLiteral, ServiceResult result)
        {
            if (result == null)
            {
                return;
            }

            if (!result.Success)
            {
                ShowAlert(alertLiteral, result.Message, isSuccess: false);
                return;
            }

            string combined = result.Message;
            bool hasWarning = !string.IsNullOrWhiteSpace(result.WarningMessage);
            if (hasWarning)
            {
                combined = string.IsNullOrWhiteSpace(combined)
                    ? result.WarningMessage
                    : $"{combined} {result.WarningMessage}";
            }
            ShowAlert(alertLiteral, combined, isSuccess: true, isWarning: hasWarning);
        }

        protected void OpenBootstrapModal(string modalId)
        {
            string script = $@"
                document.addEventListener('DOMContentLoaded', function() {{
                    var el = document.getElementById('{modalId}');
                    if (el && window.bootstrap) {{
                        bootstrap.Modal.getOrCreateInstance(el).show();
                    }}
                }});";
            ClientScript.RegisterStartupScript(GetType(), "OpenModal_" + modalId, script, true);
        }

        protected void WriteCsvResponse(string fileName, string[] headers, IEnumerable<string[]> rows)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
            Response.ContentEncoding = Encoding.UTF8;

            var sb = new StringBuilder();
            sb.Append('\uFEFF'); // UTF-8 BOM for Excel
            sb.AppendLine(string.Join(",", headers.Select(EscapeCsvCell)));
            foreach (var row in rows)
            {
                sb.AppendLine(string.Join(",", row.Select(EscapeCsvCell)));
            }

            Response.Write(sb.ToString());
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        private static string EscapeCsvCell(string value)
        {
            string v = value ?? string.Empty;
            if (v.Length > 0 && (v[0] == '=' || v[0] == '+' || v[0] == '-' || v[0] == '@'))
            {
                v = "'" + v;
            }
            if (v.Contains("\"") || v.Contains(",") || v.Contains("\n") || v.Contains("\r"))
            {
                v = "\"" + v.Replace("\"", "\"\"") + "\"";
            }
            return v;
        }

        protected static string GetSelectedCsv(ListBox listBox)
        {
            if (listBox == null)
            {
                return string.Empty;
            }
            var selected = new List<string>();
            foreach (ListItem item in listBox.Items)
            {
                if (item.Selected && !string.IsNullOrWhiteSpace(item.Value))
                {
                    selected.Add(item.Value);
                }
            }
            return string.Join(",", selected);
        }

        protected static void SetSelectedValues(ListBox listBox, IEnumerable<int> userIds)
        {
            if (listBox == null)
            {
                return;
            }
            var set = new HashSet<string>((userIds ?? Enumerable.Empty<int>()).Select(id => id.ToString()));
            foreach (ListItem item in listBox.Items)
            {
                item.Selected = set.Contains(item.Value);
            }
        }

        protected static DateTime? ParseDateInput(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            DateTime parsed;
            if (DateTime.TryParseExact(value.Trim(), new[] { "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                return parsed;
            }
            if (DateTime.TryParse(value.Trim(), out parsed))
            {
                return parsed;
            }
            return null;
        }

        protected void PopulateUserListBox(ListBox listBox)
        {
            if (listBox == null)
            {
                return;
            }
            var users = ProjectSvc.GetUserDropdown();
            listBox.Items.Clear();
            foreach (var u in users)
            {
                string label = string.IsNullOrWhiteSpace(u.FullName) ? $"User #{u.UserId}" : u.FullName.Trim();
                listBox.Items.Add(new ListItem(label, u.UserId.ToString()));
            }
        }

        protected void PopulateProjectDropdown(DropDownList ddl, bool includeAllOption = false, string allText = "All Projects", bool includeInactive = true)
        {
            if (ddl == null)
            {
                return;
            }
            var projects = ProjectSvc.GetProjectDropdown(null, includeInactive ? null : "Active");
            ddl.Items.Clear();
            if (includeAllOption)
            {
                ddl.Items.Add(new ListItem(allText, "0"));
            }
            foreach (var p in projects)
            {
                ddl.Items.Add(new ListItem(p.ProjectName, p.ProjectId.ToString()));
            }
        }

        protected void ExportProjectsCsv(string search, string priority, string status, string sortBy, string sortOrder)
        {
            int total;
            var projects = ProjectSvc.GetAllProjects(search, priority, status, sortBy, sortOrder, 1, int.MaxValue, out total);
            var headers = new[] { "Project ID", "Project Name", "Client", "Manager", "Start Date", "Deadline", "Priority", "Value", "Price Type", "Status", "Team Count" };
            var rows = projects.Select(p => new[]
            {
                $"PRO-{p.ProjectId:D4}",
                p.ProjectName ?? string.Empty,
                p.ClientName ?? string.Empty,
                p.ManagerName ?? string.Empty,
                p.StartDate.HasValue ? p.StartDate.Value.ToString("dd MMM yyyy") : string.Empty,
                p.EndDate.HasValue ? p.EndDate.Value.ToString("dd MMM yyyy") : string.Empty,
                p.Priority ?? string.Empty,
                p.ProjectValue.HasValue ? p.ProjectValue.Value.ToString("0.##") : "0",
                p.PriceType ?? string.Empty,
                p.Status ?? string.Empty,
                p.TeamCount.ToString()
            });
            WriteCsvResponse($"Projects_{DateTime.Now:yyyyMMdd_HHmm}.csv", headers, rows);
        }

        protected sealed class ProjectModalRefs
        {
            public Literal ModalTitle { get; set; }
            public HiddenField EditProjectId { get; set; }
            public TextBox ProjectName { get; set; }
            public TextBox ClientName { get; set; }
            public TextBox ManagerName { get; set; }
            public TextBox StartDate { get; set; }
            public TextBox EndDate { get; set; }
            public DropDownList Priority { get; set; }
            public TextBox ProjectValue { get; set; }
            public DropDownList PriceType { get; set; }
            public DropDownList Status { get; set; }
            public TextBox Description { get; set; }
            public ListBox Members { get; set; }
            public System.Web.UI.WebControls.FileUpload LogoUpload { get; set; }
            public Label CurrentLogoLabel { get; set; }
            public System.Web.UI.WebControls.FileUpload AttachmentUpload { get; set; }
            public Label CurrentFileLabel { get; set; }
        }

        protected void ResetProjectForm(ProjectModalRefs refs)
        {
            refs.ModalTitle.Text = "Add Project";
            refs.EditProjectId.Value = "0";
            refs.ProjectName.Text = string.Empty;
            refs.ClientName.Text = string.Empty;
            refs.ManagerName.Text = string.Empty;
            refs.StartDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            refs.EndDate.Text = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd");
            refs.Priority.SelectedValue = "Medium";
            refs.ProjectValue.Text = "0";
            refs.PriceType.SelectedValue = "$";
            refs.Status.SelectedValue = "Active";
            refs.Description.Text = string.Empty;
            refs.CurrentLogoLabel.Text = string.Empty;
            refs.CurrentFileLabel.Text = string.Empty;
            SetSelectedValues(refs.Members, Enumerable.Empty<int>());
        }

        protected void PopulateProjectForm(ProjectModalRefs refs, Project project)
        {
            refs.ModalTitle.Text = $"Edit Project (PRO-{project.ProjectId:D4})";
            refs.EditProjectId.Value = project.ProjectId.ToString();
            refs.ProjectName.Text = project.ProjectName ?? string.Empty;
            refs.ClientName.Text = project.ClientName ?? string.Empty;
            refs.ManagerName.Text = project.ManagerName ?? string.Empty;
            refs.StartDate.Text = project.StartDate.HasValue ? project.StartDate.Value.ToString("yyyy-MM-dd") : string.Empty;
            refs.EndDate.Text = project.EndDate.HasValue ? project.EndDate.Value.ToString("yyyy-MM-dd") : string.Empty;
            if (refs.Priority.Items.FindByValue(project.Priority) != null)
            {
                refs.Priority.SelectedValue = project.Priority;
            }
            refs.ProjectValue.Text = project.ProjectValue.HasValue ? project.ProjectValue.Value.ToString("0.##") : "0";
            if (refs.PriceType.Items.FindByValue(project.PriceType) != null)
            {
                refs.PriceType.SelectedValue = project.PriceType;
            }
            if (refs.Status.Items.FindByValue(project.Status) != null)
            {
                refs.Status.SelectedValue = project.Status;
            }
            refs.Description.Text = project.Description ?? string.Empty;
            refs.CurrentLogoLabel.Text = string.IsNullOrWhiteSpace(project.LogoPath) ? string.Empty : $"Current logo: {project.LogoPath}";
            refs.CurrentFileLabel.Text = string.IsNullOrWhiteSpace(project.FilePath) ? string.Empty : $"Current file: {project.FilePath}";

            var members = ProjectSvc.GetProjectMembers(project.ProjectId);
            SetSelectedValues(refs.Members, members.Select(m => m.UserId));
        }

        protected bool TrySaveProjectForm(ProjectModalRefs refs, Literal alertLiteral)
        {
            if (!Page.IsValid)
            {
                return false;
            }

            int.TryParse(refs.EditProjectId.Value, out int editId);
            double parsedValue = 0;
            if (!string.IsNullOrWhiteSpace(refs.ProjectValue.Text) && !double.TryParse(refs.ProjectValue.Text.Trim(), out parsedValue))
            {
                ShowAlert(alertLiteral, "Project Value must be a valid number.", isSuccess: false);
                return false;
            }

            var model = new Project
            {
                ProjectId = editId,
                ProjectName = refs.ProjectName.Text,
                ClientName = refs.ClientName.Text,
                Description = refs.Description.Text,
                StartDate = ParseDateInput(refs.StartDate.Text),
                EndDate = ParseDateInput(refs.EndDate.Text),
                Priority = refs.Priority.SelectedValue,
                ProjectValue = parsedValue,
                PriceType = refs.PriceType.SelectedValue,
                Status = refs.Status.SelectedValue,
                ManagerName = refs.ManagerName.Text
            };

            string memberIds = GetSelectedCsv(refs.Members);
            var logoFile = refs.LogoUpload.HasFile ? refs.LogoUpload.PostedFile : null;
            var attachFile = refs.AttachmentUpload.HasFile ? refs.AttachmentUpload.PostedFile : null;

            ServiceResult result = editId > 0
                ? ProjectSvc.UpdateProject(model, memberIds, logoFile, attachFile, UploadPhysicalRoot)
                : ProjectSvc.CreateProject(model, memberIds, logoFile, attachFile, UploadPhysicalRoot);

            ShowServiceResult(alertLiteral, result);
            return result.Success;
        }

        protected sealed class TaskModalRefs
        {
            public Literal ModalTitle { get; set; }
            public HiddenField EditTaskId { get; set; }
            public DropDownList ProjectDropdown { get; set; }
            public TextBox Title { get; set; }
            public TextBox Deadline { get; set; }
            public DropDownList Priority { get; set; }
            public DropDownList Status { get; set; }
            public TextBox Percentage { get; set; }
            public TextBox Description { get; set; }
            public ListBox Members { get; set; }
            public System.Web.UI.WebControls.FileUpload AttachmentUpload { get; set; }
            public Label CurrentFileLabel { get; set; }
        }

        protected void ResetTaskForm(TaskModalRefs refs, int? defaultProjectId = null)
        {
            refs.ModalTitle.Text = "Add New Task";
            refs.EditTaskId.Value = "0";
            if (defaultProjectId.HasValue && refs.ProjectDropdown != null &&
                refs.ProjectDropdown.Items.FindByValue(defaultProjectId.Value.ToString()) != null)
            {
                refs.ProjectDropdown.SelectedValue = defaultProjectId.Value.ToString();
            }
            refs.Title.Text = string.Empty;
            refs.Deadline.Text = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");
            refs.Priority.SelectedValue = "Medium";
            refs.Status.SelectedValue = "Pending";
            refs.Percentage.Text = "0";
            refs.Description.Text = string.Empty;
            refs.CurrentFileLabel.Text = string.Empty;
            SetSelectedValues(refs.Members, Enumerable.Empty<int>());
        }

        protected void PopulateTaskForm(TaskModalRefs refs, ProjectTask task)
        {
            refs.ModalTitle.Text = $"Edit Task (#{task.TaskId})";
            refs.EditTaskId.Value = task.TaskId.ToString();
            if (refs.ProjectDropdown != null &&
                refs.ProjectDropdown.Items.FindByValue(task.ProjectId.ToString()) != null)
            {
                refs.ProjectDropdown.SelectedValue = task.ProjectId.ToString();
            }
            refs.Title.Text = task.Title ?? string.Empty;
            refs.Deadline.Text = task.Deadline.HasValue ? task.Deadline.Value.ToString("yyyy-MM-dd") : string.Empty;
            if (refs.Priority.Items.FindByValue(task.Priority) != null)
            {
                refs.Priority.SelectedValue = task.Priority;
            }
            if (refs.Status.Items.FindByValue(task.Status) != null)
            {
                refs.Status.SelectedValue = task.Status;
            }
            refs.Percentage.Text = task.Percentage.ToString("0.##");
            refs.Description.Text = task.Description ?? string.Empty;
            refs.CurrentFileLabel.Text = string.IsNullOrWhiteSpace(task.FilePath) ? string.Empty : $"Current file: {task.FilePath}";

            var members = TaskSvc.GetTaskMembers(task.TaskId);
            SetSelectedValues(refs.Members, members.Select(m => m.UserId));
        }

        protected bool TrySaveTaskForm(TaskModalRefs refs, Literal alertLiteral, int? forcedProjectId = null)
        {
            if (!Page.IsValid)
            {
                return false;
            }

            int.TryParse(refs.EditTaskId.Value, out int editTaskId);
            int projectId = forcedProjectId ?? (int.TryParse(refs.ProjectDropdown?.SelectedValue, out int pid) ? pid : 0);

            decimal percentage = 0m;
            if (!string.IsNullOrWhiteSpace(refs.Percentage.Text) && !decimal.TryParse(refs.Percentage.Text.Trim(), out percentage))
            {
                ShowAlert(alertLiteral, "Percentage must be a valid number between 0 and 100.", isSuccess: false);
                return false;
            }

            var model = new ProjectTask
            {
                TaskId = editTaskId,
                ProjectId = projectId,
                Title = refs.Title.Text,
                Description = refs.Description.Text,
                Status = refs.Status.SelectedValue,
                Priority = refs.Priority.SelectedValue,
                Deadline = ParseDateInput(refs.Deadline.Text),
                Percentage = percentage
            };

            string memberIds = GetSelectedCsv(refs.Members);
            var attachFile = refs.AttachmentUpload.HasFile ? refs.AttachmentUpload.PostedFile : null;

            ServiceResult result = editTaskId > 0
                ? TaskSvc.UpdateTask(model, memberIds, attachFile, UploadPhysicalRoot)
                : TaskSvc.CreateTask(model, memberIds, attachFile, UploadPhysicalRoot);

            ShowServiceResult(alertLiteral, result);
            return result.Success;
        }
    }
}
