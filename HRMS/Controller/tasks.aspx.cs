using System;
using System.Linq;
using System.Web.UI.WebControls;
using HRMS.Models;

namespace HRMS.Controller
{
    public partial class tasks : ProjectPageBase
    {
        private string SelectedPriority
        {
            get => ViewState["SelectedPriority"] as string ?? string.Empty;
            set => ViewState["SelectedPriority"] = value ?? string.Empty;
        }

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
                PopulateProjectDropdown(ddlTaskProject, includeAllOption: false, includeInactive: true);
                PopulateUserListBox(lstTaskMembers);
                BindDashboard();
            }
        }

        private void BindDashboard()
        {
            UpdatePriorityTabStyles();
            DateTime? dueDate = ParseDateInput(txtDueDateFilter.Text);
            string priority = SelectedPriority;
            string status = ddlProjectStatusFilter.SelectedValue;

            var summaries = TaskSvc.GetProjectTaskSummary(priority, dueDate, status);
            rptProjectSummaries.DataSource = summaries;
            rptProjectSummaries.DataBind();
            phNoSummaries.Visible = summaries.Count == 0;

            var allTasks = TaskSvc.GetAllTasksWithProject(priority, dueDate);
            rptAllTasks.DataSource = allTasks;
            rptAllTasks.DataBind();
            phNoTasks.Visible = allTasks.Count == 0;

            int total = allTasks.Count;
            int done = allTasks.Count(t => string.Equals(t.Status, "Completed", StringComparison.OrdinalIgnoreCase));
            int pct = total == 0 ? 0 : (int)Math.Round((done * 100.0) / total);
            litTasksDoneCount.Text = $"{done} / {total}";
            litTasksDonePercent.Text = $"{pct}% Completed";
            divOverallProgress.Style["width"] = $"{pct}%";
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
            BindDashboard();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindDashboard();
        }

        protected void btnClearDate_Click(object sender, EventArgs e)
        {
            txtDueDateFilter.Text = string.Empty;
            ddlProjectStatusFilter.SelectedValue = string.Empty;
            SelectedPriority = string.Empty;
            BindDashboard();
        }

        protected void btnOpenAddTask_Click(object sender, EventArgs e)
        {
            ResetTaskForm(TaskRefs);
            BindDashboard();
            OpenBootstrapModal("task_modal");
        }

        protected void rptAllTasks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditTask" && int.TryParse(Convert.ToString(e.CommandArgument), out int taskId))
            {
                var task = TaskSvc.GetTaskById(taskId);
                if (task == null)
                {
                    ShowAlert(litAlert, "Selected task was not found.", isSuccess: false);
                    BindDashboard();
                    return;
                }
                PopulateTaskForm(TaskRefs, task);
                BindDashboard();
                OpenBootstrapModal("task_modal");
            }
        }

        protected void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (!TrySaveTaskForm(TaskRefs, litAlert))
            {
                BindDashboard();
                OpenBootstrapModal("task_modal");
                return;
            }
            ResetTaskForm(TaskRefs);
            BindDashboard();
        }

        protected void btnConfirmDeleteTask_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hdnDeleteTaskId.Value, out int taskId) && taskId > 0)
            {
                ShowServiceResult(litAlert, TaskSvc.DeleteTask(taskId));
            }
            hdnDeleteTaskId.Value = "0";
            BindDashboard();
        }
    }
}
