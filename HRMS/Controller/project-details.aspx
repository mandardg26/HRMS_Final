<%@ Page Title="Project Details" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="project-details.aspx.cs" Inherits="HRMS.Controller.project_details" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Project Details | Pulse360</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="row align-items-center mb-4">
                <div class="d-md-flex d-sm-block justify-content-between align-items-center flex-wrap">
                    <h6 class="fw-medium d-inline-flex align-items-center mb-3 mb-sm-0">
                        <a href="Projects.aspx"><i class="ti ti-arrow-left me-2"></i>Back to List</a>
                    </h6>
                    <div class="d-flex align-items-center flex-wrap gap-2">
                        <asp:HyperLink ID="lnkOpenBoard" runat="server" CssClass="btn btn-white border" Text="Open Task Board" />
                        <asp:LinkButton ID="btnOpenAddTask" runat="server" CssClass="btn btn-primary" CausesValidation="false" OnClick="btnOpenAddTask_Click">
                            <i class="ti ti-circle-plus me-1"></i>Add Task
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <asp:Literal ID="litAlert" runat="server" Visible="false" />

            <div class="row">
                <!-- Left Column: Project Info & Team -->
                <div class="col-xl-4">
                    <div class="card mb-4">
                        <div class="card-body">
                            <div class="d-flex align-items-center pb-3 mb-3 border-bottom">
                                <span class="avatar avatar-lg border avatar-rounded me-3 flex-shrink-0">
                                    <asp:Image ID="imgLogo" runat="server" CssClass="img-fluid" AlternateText="Project Logo" />
                                </span>
                                <div>
                                    <span class="badge badge-soft-primary mb-1"><asp:Literal ID="litProjectCode" runat="server" /></span>
                                    <h5 class="mb-0"><asp:Literal ID="litProjectName" runat="server" /></h5>
                                </div>
                            </div>
                            <p class="text-muted mb-3"><asp:Literal ID="litDescription" runat="server" /></p>
                            <div class="border-top pt-3">
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Client</span>
                                    <span class="fw-medium"><asp:Literal ID="litClientName" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Manager</span>
                                    <span class="fw-medium"><asp:Literal ID="litManagerName" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Start Date</span>
                                    <span class="fw-medium"><asp:Literal ID="litStartDate" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Deadline</span>
                                    <span class="fw-medium"><asp:Literal ID="litEndDate" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Value</span>
                                    <span class="fw-medium"><asp:Literal ID="litProjectValue" runat="server" /></span>
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Priority</span>
                                    <asp:Label ID="lblPriority" runat="server" />
                                </div>
                                <div class="d-flex justify-content-between mb-2">
                                    <span class="text-muted">Status</span>
                                    <asp:Label ID="lblStatus" runat="server" />
                                </div>
                                <asp:PlaceHolder ID="phAttachment" runat="server" Visible="false">
                                    <div class="d-flex justify-content-between align-items-center pt-2 border-top mt-2">
                                        <span class="text-muted">Attachment</span>
                                        <asp:HyperLink ID="lnkAttachment" runat="server" Target="_blank" CssClass="btn btn-sm btn-outline-primary">
                                            <i class="ti ti-download me-1"></i>Download
                                        </asp:HyperLink>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                        </div>
                    </div>

                    <!-- Team Members Card -->
                    <div class="card">
                        <div class="card-header d-flex align-items-center justify-content-between">
                            <h5 class="mb-0">Team Members</h5>
                            <span class="badge bg-light text-dark"><asp:Literal ID="litMemberCount" runat="server" Text="0" /></span>
                        </div>
                        <div class="card-body">
                            <div class="input-group input-group-sm mb-3">
                                <asp:DropDownList ID="ddlAddMember" runat="server" CssClass="form-select" />
                                <asp:Button ID="btnAddMember" runat="server" Text="Add" CssClass="btn btn-primary" CausesValidation="false" OnClick="btnAddMember_Click" />
                            </div>
                            <asp:Repeater ID="rptTeamMembers" runat="server" OnItemCommand="rptTeamMembers_ItemCommand">
                                <ItemTemplate>
                                    <div class="d-flex align-items-center justify-content-between py-2 border-bottom">
                                        <div class="d-flex align-items-center">
                                            <span class="avatar avatar-sm avatar-rounded me-2">
                                                <img src='<%# ResolveMediaPath(Convert.ToString(Eval("ProfilePicture")), "assets/img/profiles/avatar-01.jpg") %>' class="img-fluid" alt="member" />
                                            </span>
                                            <span class="fw-medium fs-13"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></span>
                                        </div>
                                        <asp:LinkButton ID="lnkRemoveMember" runat="server" CssClass="btn btn-sm btn-icon text-danger"
                                            CommandName="RemoveMember" CommandArgument='<%# Eval("UserId") %>' CausesValidation="false" ToolTip="Remove">
                                            <i class="ti ti-x"></i>
                                        </asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:PlaceHolder ID="phNoMembers" runat="server" Visible="false">
                                <p class="text-muted fs-13 mb-0">No team members assigned yet.</p>
                            </asp:PlaceHolder>
                        </div>
                    </div>
                </div>

                <!-- Right Column: Project Tasks -->
                <div class="col-xl-8">
                    <div class="card">
                        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-2">
                            <h5 class="mb-0">Project Tasks</h5>
                            <div class="d-flex align-items-center gap-2">
                                <asp:DropDownList ID="ddlTaskPriorityFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="TaskFilterChanged">
                                    <asp:ListItem Text="All Priority" Value="" />
                                    <asp:ListItem Text="High" Value="High" />
                                    <asp:ListItem Text="Medium" Value="Medium" />
                                    <asp:ListItem Text="Low" Value="Low" />
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlTaskStatusFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="TaskFilterChanged">
                                    <asp:ListItem Text="All Status" Value="" />
                                    <asp:ListItem Text="Pending" Value="Pending" />
                                    <asp:ListItem Text="Inprogress" Value="Inprogress" />
                                    <asp:ListItem Text="Onhold" Value="Onhold" />
                                    <asp:ListItem Text="Completed" Value="Completed" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <table class="table table-hover mb-0">
                                    <thead class="thead-light">
                                        <tr>
                                            <th>Task</th>
                                            <th>Priority</th>
                                            <th>Status</th>
                                            <th>Progress</th>
                                            <th>Deadline</th>
                                            <th>Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptTasks" runat="server" OnItemCommand="rptTasks_ItemCommand">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <div class="fw-medium"><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></div>
                                                        <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %></small>
                                                    </td>
                                                    <td>
                                                        <span class='<%# "badge badge-xs " + GetPriorityBadgeClass(Convert.ToString(Eval("Priority"))) %>'>
                                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %>
                                                        </span>
                                                    </td>
                                                    <td>
                                                        <span class='<%# "badge badge-xs " + GetTaskStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                                        </span>
                                                    </td>
                                                    <td style="min-width:120px;">
                                                        <div class="d-flex align-items-center">
                                                            <div class="progress progress-xs flex-fill me-2">
                                                                <div class="progress-bar bg-primary" style='<%# "width:" + Convert.ToDecimal(Eval("Percentage")).ToString("0") + "%" %>'></div>
                                                            </div>
                                                            <small><%# Convert.ToDecimal(Eval("Percentage")).ToString("0") %>%</small>
                                                        </div>
                                                    </td>
                                                    <td><%# Eval("Deadline") != null ? Convert.ToDateTime(Eval("Deadline")).ToString("dd MMM yyyy") : "-" %></td>
                                                    <td>
                                                        <div class="d-inline-flex align-items-center">
                                                            <asp:LinkButton ID="lnkEditTask" runat="server" CssClass="me-2" CommandName="EditTask" CommandArgument='<%# Eval("TaskId") %>' CausesValidation="false" ToolTip="Edit Task">
                                                                <i class="ti ti-edit"></i>
                                                            </asp:LinkButton>
                                                            <a href="javascript:void(0);" class="text-danger" title="Delete Task"
                                                               onclick='<%# "openDeleteTaskModal(" + Eval("TaskId") + ", \"" + HttpUtility.JavaScriptStringEncode(Convert.ToString(Eval("Title"))) + "\");" %>'>
                                                                <i class="ti ti-trash"></i>
                                                            </a>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <asp:PlaceHolder ID="phNoTasks" runat="server" Visible="false">
                                            <tr>
                                                <td colspan="6" class="text-center py-4 text-muted">No tasks found for this project.</td>
                                            </tr>
                                        </asp:PlaceHolder>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
            <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
            <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
        </div>
    </div>
    <!-- /Page Wrapper -->

    <!-- Add / Edit Task Modal -->
    <div class="modal fade" id="task_modal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Literal ID="litTaskModalTitle" runat="server" Text="Add New Task" /></h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hdnEditTaskId" runat="server" Value="0" />
                    <asp:ValidationSummary ID="vsTask" runat="server" ValidationGroup="TaskForm" CssClass="alert alert-danger py-2 mb-3" />
                    <div class="row">
                        <div class="col-md-8 mb-3">
                            <label class="form-label">Task Title <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTaskTitle" runat="server" CssClass="form-control" MaxLength="200" />
                            <asp:RequiredFieldValidator ID="rfvTaskTitle" runat="server" ControlToValidate="txtTaskTitle"
                                ErrorMessage="Task Title is required." ValidationGroup="TaskForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Deadline</label>
                            <asp:TextBox ID="txtTaskDeadline" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Priority</label>
                            <asp:DropDownList ID="ddlTaskPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Text="High" Value="High" />
                                <asp:ListItem Text="Medium" Value="Medium" Selected="True" />
                                <asp:ListItem Text="Low" Value="Low" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlTaskStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Pending" Value="Pending" />
                                <asp:ListItem Text="Inprogress" Value="Inprogress" />
                                <asp:ListItem Text="Onhold" Value="Onhold" />
                                <asp:ListItem Text="Completed" Value="Completed" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Progress (%)</label>
                            <asp:TextBox ID="txtTaskPercentage" runat="server" CssClass="form-control" Text="0" />
                            <asp:RangeValidator ID="rvTaskPercentage" runat="server" ControlToValidate="txtTaskPercentage"
                                MinimumValue="0" MaximumValue="100" Type="Double" ErrorMessage="Percentage must be between 0 and 100."
                                ValidationGroup="TaskForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Description</label>
                            <asp:TextBox ID="txtTaskDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" />
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Assignees</label>
                            <asp:ListBox ID="lstTaskMembers" runat="server" CssClass="form-select" SelectionMode="Multiple" Rows="4" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Attachment (max 5 MB)</label>
                            <asp:FileUpload ID="fuTaskAttachment" runat="server" CssClass="form-control" />
                            <asp:Label ID="lblCurrentTaskFile" runat="server" CssClass="text-muted fs-12 d-block mt-1" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveTask" runat="server" Text="Save Task" CssClass="btn btn-primary" ValidationGroup="TaskForm" OnClick="btnSaveTask_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Add / Edit Task Modal -->

    <!-- Delete Task Modal -->
    <div class="modal fade" id="delete_task_modal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center p-4">
                    <asp:HiddenField ID="hdnDeleteTaskId" runat="server" Value="0" />
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">Delete task <strong id="delTaskTitle">this task</strong>?</p>
                    <div class="d-flex justify-content-center">
                        <button type="button" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</button>
                        <asp:Button ID="btnConfirmDeleteTask" runat="server" Text="Yes, Delete" CssClass="btn btn-danger" CausesValidation="false" OnClick="btnConfirmDeleteTask_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        function openDeleteTaskModal(taskId, title) {
            document.getElementById('<%= hdnDeleteTaskId.ClientID %>').value = taskId;
            document.getElementById('delTaskTitle').textContent = title || 'this task';
            if (window.bootstrap) {
                bootstrap.Modal.getOrCreateInstance(document.getElementById('delete_task_modal')).show();
            }
        }
    </script>

</asp:Content>
