<%@ Page Title="Tasks" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="tasks.aspx.cs" Inherits="HRMS.Controller.tasks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Tasks | Pulse360</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Tasks</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Projects.aspx"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Projects</li>
                            <li class="breadcrumb-item active" aria-current="page">Tasks</li>
                        </ol>
                    </nav>
                </div>
                <div class="my-xl-auto right-content d-flex align-items-center gap-2">
                    <a href="task-board.aspx" class="btn btn-white border mb-2"><i class="ti ti-layout-kanban me-1"></i>Task Board</a>
                    <asp:LinkButton ID="btnOpenAddTask" runat="server" CssClass="btn btn-primary d-flex align-items-center mb-2" CausesValidation="false" OnClick="btnOpenAddTask_Click">
                        <i class="ti ti-circle-plus me-2"></i>Add Task
                    </asp:LinkButton>
                    <div class="head-icons ms-1 mb-2">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <asp:Literal ID="litAlert" runat="server" Visible="false" />

            <div class="row">
                <!-- Left Column: Project Summary Cards -->
                <div class="col-xl-4">
                    <asp:Repeater ID="rptProjectSummaries" runat="server">
                        <ItemTemplate>
                            <div class="card mb-3">
                                <div class="card-body">
                                    <div class="d-flex align-items-center justify-content-between pb-3 mb-3 border-bottom">
                                        <div class="d-flex align-items-center">
                                            <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="avatar avatar-md border avatar-rounded flex-shrink-0 me-2">
                                                <img src='<%# ResolveMediaPath(Convert.ToString(Eval("LogoPath")), "assets/img/company/company-01.svg") %>' class="img-fluid" alt="logo" />
                                            </a>
                                            <div>
                                                <h6 class="mb-1">
                                                    <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>'><%# Server.HtmlEncode(Convert.ToString(Eval("ProjectName"))) %></a>
                                                </h6>
                                                <div class="d-flex align-items-center fs-12 text-muted">
                                                    <span><%# Eval("TotalTasks") %> tasks</span>
                                                    <span class="mx-1"><i class="ti ti-point-filled text-primary"></i></span>
                                                    <span><%# Eval("CompletedTasks") %> Completed</span>
                                                </div>
                                            </div>
                                        </div>
                                        <span class='<%# "badge badge-xs " + GetProjectStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                        </span>
                                    </div>
                                    <div class="row">
                                        <div class="col-4">
                                            <div class="mb-3">
                                                <span class="mb-1 d-block fs-12 text-muted">Deadline</span>
                                                <p class="text-dark fs-13 mb-0"><%# Eval("Deadline") != null ? Convert.ToDateTime(Eval("Deadline")).ToString("dd MMM yyyy") : "-" %></p>
                                            </div>
                                        </div>
                                        <div class="col-4">
                                            <div class="mb-3">
                                                <span class="mb-1 d-block fs-12 text-muted">Value</span>
                                                <p class="text-dark fs-13 mb-0"><%# Server.HtmlEncode(Convert.ToString(Eval("PriceType") ?? "$")) %> <%# Eval("ProjectValue") != null ? Convert.ToDouble(Eval("ProjectValue")).ToString("0.##") : "0" %></p>
                                            </div>
                                        </div>
                                        <div class="col-4">
                                            <div class="mb-3">
                                                <span class="mb-1 d-block fs-12 text-muted">Priority</span>
                                                <span class='<%# "badge badge-xs " + GetPriorityBadgeClass(Convert.ToString(Eval("Priority"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %></span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="bg-light p-2 rounded">
                                        <div class="row align-items-center">
                                            <div class="col-6">
                                                <span class="fw-medium d-flex align-items-center fs-12">
                                                    <i class="ti ti-clock text-primary me-1"></i>Total <%# Eval("TotalHours") %> Hrs
                                                </span>
                                            </div>
                                            <div class="col-6">
                                                <div class="d-flex align-items-center justify-content-between mb-1">
                                                    <small class="text-dark"><%# Eval("PercentCompleted") %>% Completed</small>
                                                </div>
                                                <div class="progress progress-xs">
                                                    <div class="progress-bar bg-info" role="progressbar" style='<%# "width:" + Eval("PercentCompleted") + "%" %>'></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:PlaceHolder ID="phNoSummaries" runat="server" Visible="false">
                        <div class="card">
                            <div class="card-body text-center text-muted py-4">No projects match the selected filters.</div>
                        </div>
                    </asp:PlaceHolder>
                </div>

                <!-- Right Column: Priority Tabs, Filters, Tasks Done & Task List -->
                <div class="col-xl-8">
                    <div class="row align-items-center mb-3 row-gap-2">
                        <div class="col-lg-6">
                            <div class="d-flex align-items-center flex-wrap gap-2">
                                <h6 class="mb-0 me-1">Priority</h6>
                                <div class="btn-group btn-group-sm" role="group">
                                    <asp:LinkButton ID="btnPriAll" runat="server" CssClass="btn btn-primary" CommandArgument="" CausesValidation="false" OnClick="PriorityTab_Click">All</asp:LinkButton>
                                    <asp:LinkButton ID="btnPriHigh" runat="server" CssClass="btn btn-outline-secondary" CommandArgument="High" CausesValidation="false" OnClick="PriorityTab_Click">High</asp:LinkButton>
                                    <asp:LinkButton ID="btnPriMedium" runat="server" CssClass="btn btn-outline-secondary" CommandArgument="Medium" CausesValidation="false" OnClick="PriorityTab_Click">Medium</asp:LinkButton>
                                    <asp:LinkButton ID="btnPriLow" runat="server" CssClass="btn btn-outline-secondary" CommandArgument="Low" CausesValidation="false" OnClick="PriorityTab_Click">Low</asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="d-flex align-items-center justify-content-lg-end flex-wrap gap-2">
                                <asp:TextBox ID="txtDueDateFilter" runat="server" CssClass="form-control form-control-sm" style="width:155px;" TextMode="Date" />
                                <asp:DropDownList ID="ddlProjectStatusFilter" runat="server" CssClass="form-select form-select-sm" style="width:130px;" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                                    <asp:ListItem Text="All Projects" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                                <asp:Button ID="btnApplyDate" runat="server" Text="Filter" CssClass="btn btn-sm btn-primary" CausesValidation="false" OnClick="Filter_Changed" />
                                <asp:Button ID="btnClearDate" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-secondary" CausesValidation="false" OnClick="btnClearDate_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Overall Tasks Done Card -->
                    <div class="card mb-3">
                        <div class="card-body">
                            <div class="d-flex align-items-center justify-content-between mb-2">
                                <h5 class="mb-0">Tasks Overview</h5>
                                <span class="fs-13 text-muted">Filtered Summary</span>
                            </div>
                            <div class="bg-light p-3 rounded">
                                <span class="d-block mb-1 fs-13">Tasks Done</span>
                                <h4 class="mb-2"><asp:Literal ID="litTasksDoneCount" runat="server" Text="0 / 0" /></h4>
                                <div class="progress progress-xs mb-2">
                                    <div id="divOverallProgress" runat="server" class="progress-bar bg-info" role="progressbar" style="width: 0%;"></div>
                                </div>
                                <p class="mb-0 fs-13"><asp:Literal ID="litTasksDonePercent" runat="server" Text="0% Completed" /></p>
                            </div>
                        </div>
                    </div>

                    <!-- Task Items List -->
                    <div class="list-group list-group-flush mb-4">
                        <asp:Repeater ID="rptAllTasks" runat="server" OnItemCommand="rptAllTasks_ItemCommand">
                            <ItemTemplate>
                                <div class="list-group-item list-item-hover shadow-sm rounded mb-2 p-3 border">
                                    <div class="row align-items-center row-gap-2">
                                        <div class="col-lg-6 col-md-7">
                                            <div class="d-flex align-items-center flex-wrap gap-2">
                                                <h6 class="mb-0 fs-14"><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></h6>
                                                <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="badge badge-soft-primary text-decoration-none">
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("ProjectName"))) %>
                                                </a>
                                                <span class="badge bg-light text-dark rounded-pill">
                                                    <i class="ti ti-calendar me-1"></i><%# Eval("Deadline") != null ? Convert.ToDateTime(Eval("Deadline")).ToString("dd MMM yyyy") : "-" %>
                                                </span>
                                            </div>
                                        </div>
                                        <div class="col-lg-6 col-md-5">
                                            <div class="d-flex align-items-center justify-content-md-end flex-wrap gap-2">
                                                <span class='<%# "badge badge-xs " + GetPriorityBadgeClass(Convert.ToString(Eval("Priority"))) %>'>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %>
                                                </span>
                                                <span class='<%# "badge badge-xs " + GetTaskStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                                </span>
                                                <span class="badge bg-light text-dark"><%# Convert.ToDecimal(Eval("Percentage")).ToString("0") %>%</span>
                                                <a href='<%# "task-board.aspx?projectId=" + Eval("ProjectId") %>' class="btn btn-sm btn-icon text-primary" title="Open Board"><i class="ti ti-layout-kanban"></i></a>
                                                <asp:LinkButton ID="lnkEditTask" runat="server" CssClass="btn btn-sm btn-icon text-secondary"
                                                    CommandName="EditTask" CommandArgument='<%# Eval("TaskId") %>' CausesValidation="false" ToolTip="Edit">
                                                    <i class="ti ti-edit"></i>
                                                </asp:LinkButton>
                                                <a href="javascript:void(0);" class="btn btn-sm btn-icon text-danger" title="Delete"
                                                   onclick='<%# "openDeleteTaskModal(" + Eval("TaskId") + ", \"" + HttpUtility.JavaScriptStringEncode(Convert.ToString(Eval("Title"))) + "\");" %>'>
                                                    <i class="ti ti-trash"></i>
                                                </a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:PlaceHolder ID="phNoTasks" runat="server" Visible="false">
                            <div class="card">
                                <div class="card-body text-center text-muted py-4">No tasks found matching the selected filters.</div>
                            </div>
                        </asp:PlaceHolder>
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
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Project <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlTaskProject" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Task Title <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTaskTitle" runat="server" CssClass="form-control" MaxLength="200" />
                            <asp:RequiredFieldValidator ID="rfvTaskTitle" runat="server" ControlToValidate="txtTaskTitle"
                                ErrorMessage="Task Title is required." ValidationGroup="TaskForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Deadline</label>
                            <asp:TextBox ID="txtTaskDeadline" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Priority</label>
                            <asp:DropDownList ID="ddlTaskPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Text="High" Value="High" />
                                <asp:ListItem Text="Medium" Value="Medium" Selected="True" />
                                <asp:ListItem Text="Low" Value="Low" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlTaskStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Pending" Value="Pending" />
                                <asp:ListItem Text="Inprogress" Value="Inprogress" />
                                <asp:ListItem Text="Onhold" Value="Onhold" />
                                <asp:ListItem Text="Completed" Value="Completed" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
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
