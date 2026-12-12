using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using HRMS.Models;

namespace HRMS.Controller
{
    public partial class task_board : ProjectPageBase
    {
        private Dictionary<int, List<ProjectMember>> _assigneesByTask;

        private string SelectedPriority
        {
            get => ViewState["SelectedPriority"] as string ?? string.Empty;
            set => ViewState["SelectedPriority"] = value ?? string.Empty;
        }

        private int SelectedProjectId => int.TryParse(ddlProject.SelectedValue, out int pid) ? pid : 0;

        private TaskModalRefs TaskRefs => new TaskModalRefs
        {
            ModalTitle = litTaskModalTitle,
            EditTaskId = hdnEditTaskId,
            ProjectDropdown = ddlTaskProject,
            Title = txtTaskTitle,
            Deadline = txtTaskDeadline,
            Priority = ddlTaskPriority,
            Status = ddlTaskStatus,
            Percentage = txtTaskPercentage,
            Description = txtTaskDescription,
            Members = lstTaskMembers,
            AttachmentUpload = fuTaskAttachment,
            CurrentFileLabel = lblCurrentTaskFile
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProjectDropdown(null);
                PopulateProjectDropdown(ddlTaskProject, includeAllOption: false, includeInactive: true);
                PopulateUserListBox(lstTaskMembers);

                if (int.TryParse(Request.QueryString["projectId"], out int qid) &&
                    ddlProject.Items.FindByValue(qid.ToString()) != null)
                {
                    ddlProject.SelectedValue = qid.ToString();
                }

                BindBoard();
            }
        }

        private void LoadProjectDropdown(string search)
        {
            var projects = ProjectSvc.GetProjectDropdown(search, null);
            ddlProject.Items.Clear();
            foreach (var p in projects)
            {
                ddlProject.Items.Add(new ListItem(p.ProjectName, p.ProjectId.ToString()));
            }
        }

        private void BindBoard()
        {
            UpdatePriorityTabStyles();
            int projectId = SelectedProjectId;
            if (projectId <= 0)
            {
                litSelectedProjectName.Text = "No Projects Found";
                litProjectTeamAvatars.Text = string.Empty;
                litTotalCount.Text = litPendingCount.Text = litInprogressCount.Text = litOnholdCount.Text = litCompletedCount.Text = "0";
                rptColumns.DataSource = BuildColumns(new List<TaskBoardItem>());
                rptColumns.DataBind();
                return;
            }

            litSelectedProjectName.Text = HttpUtility.HtmlEncode(ddlProject.SelectedItem?.Text ?? $"Project #{projectId}");
            litProjectTeamAvatars.Text = RenderAvatarStack(ProjectSvc.GetProjectMembers(projectId), 4);

            var counts = TaskBoardSvc.GetTaskBoardCounts(projectId);
            litTotalCount.Text = counts.TotalTasks.ToString();
            litPendingCount.Text = counts.PendingTasks.ToString();
            litInprogressCount.Text = counts.InprogressTasks.ToString();
            litOnholdCount.Text = counts.OnholdTasks.ToString();
            litCompletedCount.Text = counts.CompletedTasks.ToString();

            var items = TaskBoardSvc.GetTaskBoardByProject(projectId, SelectedPriority, ddlStatusFilter.SelectedValue);
            _assigneesByTask = TaskSvc.GetTaskMembersByProjectGrouped(projectId);

            rptColumns.DataSource = BuildColumns(items);
            rptColumns.DataBind();
        }

        private List<KanbanColumnViewModel> BuildColumns(List<TaskBoardItem> items)
        {
            var specs = new[]
            {
                new { Status = "Pending", Display = "Pending", Dot = "bg-info" },
                new { Status = "Inprogress", Display = "Inprogress", Dot = "bg-warning" },
                new { Status = "Onhold", Display = "Onhold", Dot = "bg-danger" },
                new { Status = "Completed", Display = "Completed", Dot = "bg-success" }
            };

            return specs.Select(s =>
            {
                var bucket = items
                    .Where(t => string.Equals(t.Status, s.Status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new KanbanColumnViewModel
                {
                    Status = s.Status,
                    DisplayName = s.Display,
                    DotClass = s.Dot,
                    Count = bucket.Count,
                    Items = bucket
                };
            }).ToList();
        }

        protected string GetTaskAssigneesHtml(int taskId)
        {
            return _assigneesByTask != null && _assigneesByTask.TryGetValue(taskId, out var members)
                ? RenderAvatarStack(members, 3)
                : RenderAvatarStack(null);
        }

        private void UpdatePriorityTabStyles()
        {
            var buttons = new[] { btnPriAll, btnPriHigh, btnPriMedium, btnPriLow };
            foreach (var btn in buttons)
            {
                bool active = string.Equals(btn.CommandArgument ?? string.Empty, SelectedPriority ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                btn.CssClass = active ? "btn btn-primary" : "btn btn-outline-secondary";
            }
        }

        protected void PriorityTab_Click(object sender, EventArgs e)
        {
            if (sender is LinkButton btn)
            {
                SelectedPriority = btn.CommandArgument;
            }
            BindBoard();
        }

        protected void BoardFilter_Changed(object sender, EventArgs e)
        {
            BindBoard();
        }

        protected void btnSearchProject_Click(object sender, EventArgs e)
        {
            LoadProjectDropdown(txtProjectSearch.Text);
            BindBoard();
        }

        protected void btnExportBoardCsv_Click(object sender, EventArgs e)
        {
            int projectId = SelectedProjectId;
            var items = projectId > 0
                ? TaskBoardSvc.GetTaskBoardByProject(projectId, SelectedPriority, ddlStatusFilter.SelectedValue)
                : new List<TaskBoardItem>();

            var headers = new[] { "Task ID", "Project", "Title", "Status", "Priority", "Progress %", "Due Date" };
            string projectName = ddlProject.SelectedItem?.Text ?? string.Empty;
            var rows = items.Select(t => new[]
            {
                t.TaskId.ToString(),
                projectName,
                t.Title ?? string.Empty,
                t.Status ?? string.Empty,
                t.Priority ?? string.Empty,
                t.Percentage.ToString("0.##"),
                t.DueDate.HasValue ? t.DueDate.Value.ToString("dd MMM yyyy") : string.Empty
            });
            WriteCsvResponse($"TaskBoard_{DateTime.Now:yyyyMMdd_HHmm}.csv", headers, rows);
        }

        protected void btnOpenAddTask_Click(object sender, EventArgs e)
        {
            ResetTaskForm(TaskRefs, SelectedProjectId > 0 ? SelectedProjectId : (int?)null);
            BindBoard();
            OpenBootstrapModal("task_modal");
        }

        protected void rptCards_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditTask" && int.TryParse(Convert.ToString(e.CommandArgument), out int taskId))
            {
                var task = TaskSvc.GetTaskById(taskId);
                if (task == null)
                {
                    ShowAlert(litAlert, "Selected task was not found.", isSuccess: false);
                    BindBoard();
                    return;
                }
                PopulateTaskForm(TaskRefs, task);
                BindBoard();
                OpenBootstrapModal("task_modal");
                return;
            }

            if (e.CommandName == "MoveStatus")
            {
                string[] parts = Convert.ToString(e.CommandArgument).Split('|');
                if (parts.Length == 2 && int.TryParse(parts[0], out int moveTaskId))
                {
                    ShowServiceResult(litAlert, TaskBoardSvc.MoveTaskStatus(moveTaskId, parts[1]));
                }
                BindBoard();
            }
        }

        protected void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (!TrySaveTaskForm(TaskRefs, litAlert))
            {
                BindBoard();
                OpenBootstrapModal("task_modal");
                return;
            }
            ResetTaskForm(TaskRefs, SelectedProjectId > 0 ? SelectedProjectId : (int?)null);
            BindBoard();
        }

        protected void btnConfirmDeleteTask_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hdnDeleteTaskId.Value, out int taskId) && taskId > 0)
            {
                ShowServiceResult(litAlert, TaskSvc.DeleteTask(taskId));
            }
            hdnDeleteTaskId.Value = "0";
            BindBoard();
        }

        private sealed class KanbanColumnViewModel
        {
            public string Status { get; set; }
            public string DisplayName { get; set; }
            public string DotClass { get; set; }
            public int Count { get; set; }
            public List<TaskBoardItem> Items { get; set; }
        }
    }
}
