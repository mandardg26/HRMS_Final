using System;
using System.Web;
using System.Web.UI.WebControls;
using HRMS.Models;

namespace HRMS.Controller
{
    public partial class project_details : ProjectPageBase
    {
        private int ProjectId
        {
            get => ViewState["ProjectId"] is int id ? id : 0;
            set => ViewState["ProjectId"] = value;
        }

        private TaskModalRefs TaskRefs => new TaskModalRefs
        {
            ModalTitle = litTaskModalTitle,
            EditTaskId = hdnEditTaskId,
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
                if (!int.TryParse(Request.QueryString["id"], out int id) || id <= 0)
                {
                    RedirectWithMessage("Invalid or missing project ID.");
                    return;
                }

                var project = ProjectSvc.GetProjectById(id);
                if (project == null)
                {
                    RedirectWithMessage("The requested project does not exist or has been deleted.");
                    return;
                }

                ProjectId = id;
                PopulateUserControls();
                BindProject(project);
                BindTeamMembers();
                BindTasks();
            }
        }

        private void RedirectWithMessage(string message)
        {
            Response.Redirect("Projects.aspx?msg=" + Server.UrlEncode(message), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void PopulateUserControls()
        {
            var users = ProjectSvc.GetUserDropdown();
            ddlAddMember.Items.Clear();
            ddlAddMember.Items.Add(new ListItem("-- Select user to add --", "0"));
            lstTaskMembers.Items.Clear();

            foreach (var u in users)
            {
                string label = string.IsNullOrWhiteSpace(u.FullName) ? $"User #{u.UserId}" : u.FullName.Trim();
                ddlAddMember.Items.Add(new ListItem(label, u.UserId.ToString()));
                lstTaskMembers.Items.Add(new ListItem(label, u.UserId.ToString()));
            }
        }

        private void BindProject(Project project)
        {
            lnkOpenBoard.NavigateUrl = $"task-board.aspx?projectId={project.ProjectId}";
            imgLogo.ImageUrl = ResolveMediaPath(project.LogoPath, "assets/img/company/company-01.svg");
            litProjectCode.Text = $"PRO-{project.ProjectId:D4}";
            litProjectName.Text = HttpUtility.HtmlEncode(project.ProjectName);
            litDescription.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(project.Description) ? "No description provided." : project.Description);
            litClientName.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(project.ClientName) ? "-" : project.ClientName);
            litManagerName.Text = HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(project.ManagerName) ? "-" : project.ManagerName);
            litStartDate.Text = project.StartDate.HasValue ? project.StartDate.Value.ToString("dd MMM yyyy") : "-";
            litEndDate.Text = project.EndDate.HasValue ? project.EndDate.Value.ToString("dd MMM yyyy") : "-";
            litProjectValue.Text = $"{HttpUtility.HtmlEncode(project.PriceType ?? "$")} {(project.ProjectValue ?? 0):0.##}";

            lblPriority.CssClass = $"badge badge-xs {GetPriorityBadgeClass(project.Priority)}";
            lblPriority.Text = HttpUtility.HtmlEncode(project.Priority);
            lblStatus.CssClass = $"badge badge-xs {GetProjectStatusBadgeClass(project.Status)}";
            lblStatus.Text = HttpUtility.HtmlEncode(project.Status);

            if (!string.IsNullOrWhiteSpace(project.FilePath))
            {
                phAttachment.Visible = true;
                lnkAttachment.NavigateUrl = ResolveMediaPath(project.FilePath, "#");
            }
            else
            {
                phAttachment.Visible = false;
            }
        }

        private void BindTeamMembers()
        {
            var members = ProjectSvc.GetProjectMembers(ProjectId);
            litMemberCount.Text = members.Count.ToString();
            rptTeamMembers.DataSource = members;
            rptTeamMembers.DataBind();
            phNoMembers.Visible = members.Count == 0;
        }

        private void BindTasks()
        {
            var tasks = TaskSvc.GetTasksByProject(ProjectId, ddlTaskPriorityFilter.SelectedValue, ddlTaskStatusFilter.SelectedValue);
            rptTasks.DataSource = tasks;
            rptTasks.DataBind();
            phNoTasks.Visible = tasks.Count == 0;
        }

        protected void TaskFilterChanged(object sender, EventArgs e)
        {
            BindTasks();
        }

        protected void btnAddMember_Click(object sender, EventArgs e)
        {
            if (int.TryParse(ddlAddMember.SelectedValue, out int userId) && userId > 0)
            {
                ShowServiceResult(litAlert, ProjectSvc.AddProjectMember(ProjectId, userId));
            }
            else
            {
                ShowAlert(litAlert, "Please select a user to add.", isSuccess: false);
            }
            BindTeamMembers();
        }

        protected void rptTeamMembers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveMember" && int.TryParse(Convert.ToString(e.CommandArgument), out int userId))
            {
                ShowServiceResult(litAlert, ProjectSvc.RemoveProjectMember(ProjectId, userId));
                BindTeamMembers();
            }
        }

        protected void btnOpenAddTask_Click(object sender, EventArgs e)
        {
            ResetTaskForm(TaskRefs, ProjectId);
            OpenBootstrapModal("task_modal");
        }

        protected void rptTasks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditTask" && int.TryParse(Convert.ToString(e.CommandArgument), out int taskId))
            {
                var task = TaskSvc.GetTaskById(taskId);
                if (task == null)
                {
                    ShowAlert(litAlert, "Selected task was not found.", isSuccess: false);
                    BindTasks();
                    return;
                }
                PopulateTaskForm(TaskRefs, task);
                OpenBootstrapModal("task_modal");
            }
        }

        protected void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (!TrySaveTaskForm(TaskRefs, litAlert, ProjectId))
            {
                BindTasks();
                OpenBootstrapModal("task_modal");
                return;
            }
            ResetTaskForm(TaskRefs, ProjectId);
            BindTasks();
        }

        protected void btnConfirmDeleteTask_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hdnDeleteTaskId.Value, out int taskId) && taskId > 0)
            {
                ShowServiceResult(litAlert, TaskSvc.DeleteTask(taskId));
            }
            hdnDeleteTaskId.Value = "0";
            BindTasks();
        }
    }
}
