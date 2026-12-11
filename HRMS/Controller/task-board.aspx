<%@ Page Title="Task Board" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="task-board.aspx.cs" Inherits="HRMS.Controller.task_board" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Task Board | Pulse360</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Task Board</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Projects.aspx"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Projects</li>
                            <li class="breadcrumb-item active" aria-current="page">Task Board</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap gap-2">
                    <div class="dropdown">
                        <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                            <i class="ti ti-file-export me-2"></i>Export
                        </a>
                        <ul class="dropdown-menu dropdown-menu-end p-3">
                            <li>
                                <asp:LinkButton ID="btnExportBoardCsv" runat="server" CssClass="dropdown-item rounded-1" CausesValidation="false" OnClick="btnExportBoardCsv_Click">
                                    <i class="ti ti-file-type-xls me-1"></i>Export as Excel (CSV)
                                </asp:LinkButton>
                            </li>
                        </ul>
                    </div>
                    <asp:LinkButton ID="btnOpenAddTask" runat="server" CssClass="btn btn-primary d-inline-flex align-items-center" CausesValidation="false" OnClick="btnOpenAddTask_Click">
                        <i class="ti ti-circle-plus me-1"></i>Add Task
                    </asp:LinkButton>
                    <div class="head-icons ms-1 mb-0">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <asp:Literal ID="litAlert" runat="server" Visible="false" />

            <!-- Project Header & Counts -->
            <div class="card mb-3">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <div class="d-flex align-items-center flex-wrap gap-3">
                        <h4 class="mb-0"><asp:Literal ID="litSelectedProjectName" runat="server" Text="Select a Project" /></h4>
                        <asp:Literal ID="litProjectTeamAvatars" runat="server" />
                    </div>
                    <div class="d-flex align-items-center flex-wrap row-gap-2 gap-3">
                        <div class="d-flex align-items-center flex-wrap gap-3 fs-14">
                            <span>Total: <strong class="text-dark"><asp:Literal ID="litTotalCount" runat="server" Text="0" /></strong></span>
                            <span>Pending: <strong class="text-info"><asp:Literal ID="litPendingCount" runat="server" Text="0" /></strong></span>
                            <span>Inprogress: <strong class="text-warning"><asp:Literal ID="litInprogressCount" runat="server" Text="0" /></strong></span>
                            <span>Onhold: <strong class="text-danger"><asp:Literal ID="litOnholdCount" runat="server" Text="0" /></strong></span>
                            <span>Completed: <strong class="text-success"><asp:Literal ID="litCompletedCount" runat="server" Text="0" /></strong></span>
                        </div>
                        <div class="input-group input-group-sm" style="width:230px;">
                            <asp:TextBox ID="txtProjectSearch" runat="server" CssClass="form-control" placeholder="Search project..." />
                            <asp:Button ID="btnSearchProject" runat="server" Text="Go" CssClass="btn btn-outline-primary" CausesValidation="false" OnClick="btnSearchProject_Click" />
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row align-items-center row-gap-3 mb-3">
                        <div class="col-lg-5">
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
                        <div class="col-lg-7">
                            <div class="d-flex align-items-center justify-content-lg-end flex-wrap gap-2">
                                <asp:DropDownList ID="ddlProject" runat="server" CssClass="form-select form-select-sm" style="width:220px;" AutoPostBack="true" OnSelectedIndexChanged="BoardFilter_Changed" />
                                <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select form-select-sm" style="width:160px;" AutoPostBack="true" OnSelectedIndexChanged="BoardFilter_Changed">
                                    <asp:ListItem Text="All Statuses" Value="" />
                                    <asp:ListItem Text="Pending" Value="Pending" />
                                    <asp:ListItem Text="Inprogress" Value="Inprogress" />
                                    <asp:ListItem Text="Onhold" Value="Onhold" />
                                    <asp:ListItem Text="Completed" Value="Completed" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <!-- Kanban Columns -->
                    <div class="row g-3">
                        <asp:Repeater ID="rptColumns" runat="server">
                            <ItemTemplate>
                                <div class="col-xl-3 col-md-6">
                                    <div class="p-3 rounded bg-light h-100">
                                        <div class="bg-white p-2 rounded mb-3 border">
                                            <div class="d-flex align-items-center justify-content-between">
                                                <div class="d-flex align-items-center">
                                                    <span class='<%# "rounded-circle p-1 me-2 " + Eval("DotClass") %>'></span>
                                                    <h5 class="mb-0 me-2 fs-15"><%# Eval("DisplayName") %></h5>
                                                    <span class="badge bg-light text-dark rounded-pill"><%# Eval("Count") %></span>
                                                </div>
                                            </div>
                                        </div>

                                        <asp:Repeater ID="rptCards" runat="server" DataSource='<%# Eval("Items") %>' OnItemCommand="rptCards_ItemCommand">
                                            <ItemTemplate>
                                                <div class="card kanban-card mb-2 border">
                                                    <div class="card-body p-3">
                                                        <div class="d-flex align-items-center justify-content-between mb-2">
                                                            <span class='<%# "badge badge-xs " + GetPriorityBadgeClass(Convert.ToString(Eval("Priority"))) %>'>
                                                                <i class="ti ti-point-filled me-1"></i><%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %>
                                                            </span>
                                                            <div class="dropdown">
                                                                <a href="javascript:void(0);" class="d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                                                    <i class="ti ti-dots-vertical"></i>
                                                                </a>
                                                                <ul class="dropdown-menu dropdown-menu-end p-2">
                                                                    <li>
                                                                        <asp:LinkButton ID="lnkEditCard" runat="server" CssClass="dropdown-item rounded-1" CommandName="EditTask" CommandArgument='<%# Eval("TaskId") %>' CausesValidation="false">
                                                                            <i class="ti ti-edit me-2"></i>Edit Task
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li><hr class="dropdown-divider" /></li>
                                                                    <li><h6 class="dropdown-header fs-11">Move To</h6></li>
                                                                    <li>
                                                                        <asp:LinkButton ID="lnkMovePending" runat="server" CssClass="dropdown-item rounded-1" CommandName="MoveStatus" CommandArgument='<%# Eval("TaskId") + "|Pending" %>' CausesValidation="false">
                                                                            Pending
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton ID="lnkMoveInprogress" runat="server" CssClass="dropdown-item rounded-1" CommandName="MoveStatus" CommandArgument='<%# Eval("TaskId") + "|Inprogress" %>' CausesValidation="false">
                                                                            Inprogress
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton ID="lnkMoveOnhold" runat="server" CssClass="dropdown-item rounded-1" CommandName="MoveStatus" CommandArgument='<%# Eval("TaskId") + "|Onhold" %>' CausesValidation="false">
                                                                            Onhold
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton ID="lnkMoveCompleted" runat="server" CssClass="dropdown-item rounded-1" CommandName="MoveStatus" CommandArgument='<%# Eval("TaskId") + "|Completed" %>' CausesValidation="false">
                                                                            Completed
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li><hr class="dropdown-divider" /></li>
                                                                    <li>
                                                                        <a href="javascript:void(0);" class="dropdown-item rounded-1 text-danger"
                                                                           onclick='<%# "openDeleteTaskModal(" + Eval("TaskId") + ", \"" + HttpUtility.JavaScriptStringEncode(Convert.ToString(Eval("Title"))) + "\");" %>'>
                                                                            <i class="ti ti-trash me-2"></i>Delete
                                                                        </a>
                                                                    </li>
                                                                </ul>
                                                            </div>
                                                        </div>
                                                        <h6 class="mb-1 fs-14"><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></h6>
                                                        <p class="text-muted fs-12 mb-2 text-truncate"><%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %></p>
                                                        <div class="d-flex align-items-center mb-2">
                                                            <div class="progress progress-sm flex-fill">
                                                                <div class="progress-bar bg-primary" style='<%# "width:" + Convert.ToDecimal(Eval("Percentage")).ToString("0") + "%" %>'></div>
                                                            </div>
                                                            <span class="ms-2 fs-12 fw-medium"><%# Convert.ToDecimal(Eval("Percentage")).ToString("0") %>%</span>
                                                        </div>
                                                        <p class="fs-12 text-muted mb-2">
                                                            Due: <strong class="text-dark"><%# Eval("DueDate") != null ? Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") : "-" %></strong>
                                                        </p>
                                                        <div class="border-top pt-2 d-flex align-items-center justify-content-between">
                                                            <%# GetTaskAssigneesHtml(Convert.ToInt32(Eval("TaskId"))) %>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

                                        <asp:PlaceHolder ID="phEmptyCol" runat="server" Visible='<%# Convert.ToInt32(Eval("Count")) == 0 %>'>
                                            <div class="text-center text-muted fs-12 py-3 border rounded bg-white">
                                                No tasks
                                            </div>
                                        </asp:PlaceHolder>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>

        </div>
        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
            <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
            <p>Designed &amp; Developed By <a href="#" class="text-primary">Dreams</a></p>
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
