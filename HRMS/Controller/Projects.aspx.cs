using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using HRMS.Models;

namespace HRMS.Controller
{
    public partial class Projects : ProjectPageBase
    {
        private Dictionary<int, List<ProjectMember>> _membersByProject;

        private int CurrentPage
        {
            get => ViewState["CurrentPage"] is int p ? p : 1;
            set => ViewState["CurrentPage"] = value < 1 ? 1 : value;
        }

        private ProjectModalRefs ModalRefs => new ProjectModalRefs
        {
            ModalTitle = litModalTitle,
            EditProjectId = hdnEditProjectId,
            ProjectName = txtProjectName,
            ClientName = txtClientName,
            ManagerName = txtManagerName,
            StartDate = txtStartDate,
            EndDate = txtEndDate,
            Priority = ddlPriority,
            ProjectValue = txtProjectValue,
            PriceType = ddlPriceType,
            Status = ddlStatus,
            Description = txtDescription,
            Members = lstMembers,
            LogoUpload = fuLogo,
            CurrentLogoLabel = lblCurrentLogo,
            AttachmentUpload = fuAttachment,
            CurrentFileLabel = lblCurrentFile
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateUserListBox(lstMembers);
                if (!string.IsNullOrWhiteSpace(Request.QueryString["msg"]))
                {
                    ShowAlert(litAlert, Request.QueryString["msg"], isSuccess: false);
                }
                BindProjects();
            }
        }

        private void BindProjects()
        {
            int pageSize = int.TryParse(ddlPageSize.SelectedValue, out int ps) && ps > 0 ? ps : 10;
            int totalRecords;
            var projects = ProjectSvc.GetAllProjects(
                txtSearch.Text, ddlPriorityFilter.SelectedValue, ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue, ddlSortOrder.SelectedValue, CurrentPage, pageSize, out totalRecords);

            int totalPages = totalRecords == 0 ? 1 : (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (CurrentPage > totalPages && totalRecords > 0)
            {
                CurrentPage = totalPages;
                projects = ProjectSvc.GetAllProjects(
                    txtSearch.Text, ddlPriorityFilter.SelectedValue, ddlStatusFilter.SelectedValue,
                    ddlSortBy.SelectedValue, ddlSortOrder.SelectedValue, CurrentPage, pageSize, out totalRecords);
            }

            _membersByProject = ProjectSvc.GetAllProjectMembersGrouped();
            rptProjects.DataSource = projects;
            rptProjects.DataBind();
            phEmpty.Visible = projects.Count == 0;

            int start = totalRecords == 0 ? 0 : ((CurrentPage - 1) * pageSize) + 1;
            int end = Math.Min(CurrentPage * pageSize, totalRecords);
            lblPagingInfo.Text = $"Showing {start} to {end} of {totalRecords} entries (Page {CurrentPage} of {totalPages})";
            btnPrevPage.Enabled = CurrentPage > 1;
            btnNextPage.Enabled = CurrentPage < totalPages;
        }

        protected string GetMembersHtml(int projectId)
        {
            return _membersByProject != null && _membersByProject.TryGetValue(projectId, out var members)
                ? RenderAvatarStack(members, 3)
                : RenderAvatarStack(null);
        }

        protected void FilterChanged(object sender, EventArgs e) { CurrentPage = 1; BindProjects(); }
        protected void btnPrevPage_Click(object sender, EventArgs e) { if (CurrentPage > 1) CurrentPage--; BindProjects(); }
        protected void btnNextPage_Click(object sender, EventArgs e) { CurrentPage++; BindProjects(); }

        protected void btnExportCsv_Click(object sender, EventArgs e)
        {
            ExportProjectsCsv(txtSearch.Text, ddlPriorityFilter.SelectedValue, ddlStatusFilter.SelectedValue, ddlSortBy.SelectedValue, ddlSortOrder.SelectedValue);
        }

        protected void btnOpenAddModal_Click(object sender, EventArgs e)
        {
            ResetProjectForm(ModalRefs);
            BindProjects();
            OpenBootstrapModal("project_modal");
        }

        protected void rptProjects_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditProject" && int.TryParse(Convert.ToString(e.CommandArgument), out int projectId))
            {
                var project = ProjectSvc.GetProjectById(projectId);
                if (project == null)
                {
                    ShowAlert(litAlert, "Selected project was not found.", isSuccess: false);
                    BindProjects();
                    return;
                }
                PopulateProjectForm(ModalRefs, project);
                BindProjects();
                OpenBootstrapModal("project_modal");
            }
        }

        protected void btnSaveProject_Click(object sender, EventArgs e)
        {
            if (!TrySaveProjectForm(ModalRefs, litAlert))
            {
                BindProjects();
                OpenBootstrapModal("project_modal");
                return;
            }
            ResetProjectForm(ModalRefs);
            BindProjects();
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hdnDeleteProjectId.Value, out int projectId) && projectId > 0)
            {
                ShowServiceResult(litAlert, ProjectSvc.DeleteProject(projectId));
            }
            hdnDeleteProjectId.Value = "0";
            BindProjects();
        }
    }
}
