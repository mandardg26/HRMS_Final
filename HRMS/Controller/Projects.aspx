<%@ Page Title="Projects" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Projects.aspx.cs" Inherits="HRMS.Controller.Projects" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Projects | Pulse360</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Projects</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Projects.aspx"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Projects</li>
                            <li class="breadcrumb-item active" aria-current="page">Project List</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="me-2 mb-2">
                        <div class="d-flex align-items-center border bg-white rounded p-1 me-2 icon-list">
                            <a href="Projects.aspx" class="btn btn-icon btn-sm active bg-primary text-white me-1" title="List View"><i class="ti ti-list-tree"></i></a>
                            <a href="projects-grid.aspx" class="btn btn-icon btn-sm" title="Grid View"><i class="ti ti-layout-grid"></i></a>
                        </div>
                    </div>
                    <div class="me-2 mb-2">
                        <div class="dropdown">
                            <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                <i class="ti ti-file-export me-1"></i>Export
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end p-3">
                                <li>
                                    <asp:LinkButton ID="btnExportCsv" runat="server" CssClass="dropdown-item rounded-1" CausesValidation="false" OnClick="btnExportCsv_Click">
                                        <i class="ti ti-file-type-xls me-1"></i>Export as Excel (CSV)
                                    </asp:LinkButton>
                                </li>
                            </ul>
                        </div>
                    </div>
                    <div class="mb-2">
                        <asp:LinkButton ID="btnOpenAddModal" runat="server" CssClass="btn btn-primary d-flex align-items-center" CausesValidation="false" OnClick="btnOpenAddModal_Click">
                            <i class="ti ti-circle-plus me-2"></i>Add Project
                        </asp:LinkButton>
                    </div>
                    <div class="ms-2 head-icons">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <asp:Literal ID="litAlert" runat="server" Visible="false" />

            <!-- Project list -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5>Project List</h5>
                    <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-2">
                        <div class="me-2">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search project, client, manager..." />
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline-primary" CausesValidation="false" OnClick="FilterChanged" />
                            </div>
                        </div>
                        <div class="me-2">
                            <asp:DropDownList ID="ddlPriorityFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                <asp:ListItem Text="All Priority" Value="" />
                                <asp:ListItem Text="High" Value="High" />
                                <asp:ListItem Text="Medium" Value="Medium" />
                                <asp:ListItem Text="Low" Value="Low" />
                            </asp:DropDownList>
                        </div>
                        <div class="me-2">
                            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                <asp:ListItem Text="All Status" Value="" />
                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />
                            </asp:DropDownList>
                        </div>
                        <div class="me-2">
                            <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                <asp:ListItem Text="Sort: ID" Value="ProjectId" />
                                <asp:ListItem Text="Sort: Name" Value="ProjectName" />
                                <asp:ListItem Text="Sort: Deadline" Value="EndDate" />
                                <asp:ListItem Text="Sort: Priority" Value="Priority" />
                                <asp:ListItem Text="Sort: Status" Value="Status" />
                            </asp:DropDownList>
                        </div>
                        <div class="me-2">
                            <asp:DropDownList ID="ddlSortOrder" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                <asp:ListItem Text="Asc" Value="ASC" />
                                <asp:ListItem Text="Desc" Value="DESC" />
                            </asp:DropDownList>
                        </div>
                        <div>
                            <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                <asp:ListItem Text="5 / page" Value="5" />
                                <asp:ListItem Text="10 / page" Value="10" Selected="True" />
                                <asp:ListItem Text="25 / page" Value="25" />
                                <asp:ListItem Text="50 / page" Value="50" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <table class="table table-hover mb-0">
                            <thead class="thead-light">
                                <tr>
                                    <th>Project ID</th>
                                    <th>Project Name</th>
                                    <th>Manager</th>
                                    <th>Team Members</th>
                                    <th>Deadline</th>
                                    <th>Priority</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptProjects" runat="server" OnItemCommand="rptProjects_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="fw-medium text-primary">
                                                    <%# "PRO-" + Convert.ToInt32(Eval("ProjectId")).ToString("D4") %>
                                                </a>
                                            </td>
                                            <td>
                                                <div class="d-flex align-items-center">
                                                    <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="avatar avatar-sm border avatar-rounded me-2 flex-shrink-0">
                                                        <img src='<%# ResolveMediaPath(Convert.ToString(Eval("LogoPath")), "assets/img/company/company-01.svg") %>' class="img-fluid" alt="logo" />
                                                    </a>
                                                    <div>
                                                        <h6 class="fw-medium mb-0">
                                                            <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>'><%# Server.HtmlEncode(Convert.ToString(Eval("ProjectName"))) %></a>
                                                        </h6>
                                                        <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ClientName"))) %></small>
                                                    </div>
                                                </div>
                                            </td>
                                            <td><%# Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(Eval("ManagerName"))) ? "-" : Convert.ToString(Eval("ManagerName"))) %></td>
                                            <td>
                                                <%# GetMembersHtml(Convert.ToInt32(Eval("ProjectId"))) %>
                                            </td>
                                            <td>
                                                <%# Eval("EndDate") != null ? Convert.ToDateTime(Eval("EndDate")).ToString("dd MMM yyyy") : "-" %>
                                            </td>
                                            <td>
                                                <span class="d-inline-flex align-items-center">
                                                    <span class='<%# "rounded-circle d-inline-flex justify-content-center align-items-center me-2 " + GetPriorityDotBgClass(Convert.ToString(Eval("Priority"))) %>'>
                                                        <i class='<%# "ti ti-point-filled " + GetPriorityDotClass(Convert.ToString(Eval("Priority"))) %>'></i>
                                                    </span>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %>
                                                </span>
                                            </td>
                                            <td>
                                                <span class='<%# "badge d-inline-flex align-items-center badge-xs " + GetProjectStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                                    <i class="ti ti-point-filled me-1"></i><%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                                </span>
                                            </td>
                                            <td>
                                                <div class="action-icon d-inline-flex align-items-center">
                                                    <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="me-2" title="Details"><i class="ti ti-eye"></i></a>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" CssClass="me-2" CommandName="EditProject" CommandArgument='<%# Eval("ProjectId") %>' CausesValidation="false" ToolTip="Edit">
                                                        <i class="ti ti-edit"></i>
                                                    </asp:LinkButton>
                                                    <a href="javascript:void(0);" class="text-danger" title="Delete"
                                                       onclick='<%# "openDeleteProjectModal(" + Eval("ProjectId") + ", \"" + HttpUtility.JavaScriptStringEncode(Convert.ToString(Eval("ProjectName"))) + "\");" %>'>
                                                        <i class="ti ti-trash"></i>
                                                    </a>
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                                    <tr>
                                        <td colspan="8" class="text-center py-4 text-muted">
                                            No projects found matching your criteria.
                                        </td>
                                    </tr>
                                </asp:PlaceHolder>
                            </tbody>
                        </table>
                    </div>
                </div>
                <div class="card-footer d-flex align-items-center justify-content-between flex-wrap row-gap-2">
                    <asp:Label ID="lblPagingInfo" runat="server" CssClass="text-muted fs-13" />
                    <div class="btn-group btn-group-sm">
                        <asp:Button ID="btnPrevPage" runat="server" Text="Previous" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnPrevPage_Click" />
                        <asp:Button ID="btnNextPage" runat="server" Text="Next" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnNextPage_Click" />
                    </div>
                </div>
            </div>
            <!-- /Project list -->

        </div>
        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
            <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
            <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
        </div>
    </div>
    <!-- /Page Wrapper -->

    <!-- Add / Edit Project Modal -->
    <div class="modal fade" id="project_modal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header header-border align-items-center justify-content-between">
                    <h5 class="modal-title">
                        <asp:Literal ID="litModalTitle" runat="server" Text="Add Project" />
                    </h5>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hdnEditProjectId" runat="server" Value="0" />
                    <asp:ValidationSummary ID="vsProject" runat="server" ValidationGroup="ProjectForm" CssClass="alert alert-danger py-2 mb-3" />

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Project Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtProjectName" runat="server" CssClass="form-control" MaxLength="200" placeholder="Enter project name" />
                            <asp:RequiredFieldValidator ID="rfvProjectName" runat="server" ControlToValidate="txtProjectName"
                                ErrorMessage="Project Name is required." ValidationGroup="ProjectForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Client Name</label>
                            <asp:TextBox ID="txtClientName" runat="server" CssClass="form-control" MaxLength="200" placeholder="Enter client name" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Start Date</label>
                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">End Date</label>
                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:CompareValidator ID="cvEndDate" runat="server" ControlToValidate="txtEndDate" ControlToCompare="txtStartDate"
                                Operator="GreaterThanEqual" Type="Date" ErrorMessage="End Date cannot be earlier than Start Date."
                                ValidationGroup="ProjectForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label">Manager Name</label>
                            <asp:TextBox ID="txtManagerName" runat="server" CssClass="form-control" MaxLength="200" placeholder="Project manager" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Priority</label>
                            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Text="High" Value="High" />
                                <asp:ListItem Text="Medium" Value="Medium" Selected="True" />
                                <asp:ListItem Text="Low" Value="Low" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Project Value</label>
                            <asp:TextBox ID="txtProjectValue" runat="server" CssClass="form-control" placeholder="0.00" Text="0" />
                            <asp:RangeValidator ID="rvProjectValue" runat="server" ControlToValidate="txtProjectValue"
                                MinimumValue="0" MaximumValue="999999999" Type="Double" ErrorMessage="Project Value must be 0 or greater."
                                ValidationGroup="ProjectForm" CssClass="text-danger fs-12" Display="Dynamic" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Price Type</label>
                            <asp:DropDownList ID="ddlPriceType" runat="server" CssClass="form-select">
                                <asp:ListItem Text="$" Value="$" />
                                <asp:ListItem Text="INR" Value="INR" />
                                <asp:ListItem Text="EUR" Value="EUR" />
                                <asp:ListItem Text="Fixed" Value="Fixed" />
                                <asp:ListItem Text="Hourly" Value="Hourly" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Description</label>
                            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" />
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Team Members (hold Ctrl/Cmd for multiple)</label>
                            <asp:ListBox ID="lstMembers" runat="server" CssClass="form-select" SelectionMode="Multiple" Rows="4" />
                        </div>
                        <div class="col-md-6 mb-2">
                            <label class="form-label">Project Logo (PNG, JPG, GIF, WEBP, max 5 MB)</label>
                            <asp:FileUpload ID="fuLogo" runat="server" CssClass="form-control" accept=".png,.jpg,.jpeg,.gif,.webp" />
                            <asp:Label ID="lblCurrentLogo" runat="server" CssClass="text-muted fs-12 d-block mt-1" />
                        </div>
                        <div class="col-md-6 mb-2">
                            <label class="form-label">Project Attachment (PDF, DOC, XLS, ZIP, max 5 MB)</label>
                            <asp:FileUpload ID="fuAttachment" runat="server" CssClass="form-control" />
                            <asp:Label ID="lblCurrentFile" runat="server" CssClass="text-muted fs-12 d-block mt-1" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveProject" runat="server" Text="Save Project" CssClass="btn btn-primary" ValidationGroup="ProjectForm" OnClick="btnSaveProject_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Add / Edit Project Modal -->

    <!-- Delete Confirmation Modal -->
    <div class="modal fade" id="delete_modal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center p-4">
                    <asp:HiddenField ID="hdnDeleteProjectId" runat="server" Value="0" />
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">Are you sure you want to delete <strong id="delProjectName">this project</strong>? This action cannot be undone.</p>
                    <div class="d-flex justify-content-center">
                        <button type="button" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</button>
                        <asp:Button ID="btnConfirmDelete" runat="server" Text="Yes, Delete" CssClass="btn btn-danger" CausesValidation="false" OnClick="btnConfirmDelete_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Confirmation Modal -->

<script>
// @ts-nocheck

function openDeleteProjectModal(projectId, projectName) {

    var hiddenField = document.getElementById('<%= hdnDeleteProjectId.ClientID %>');
        var projectNameElement = document.getElementById('delProjectName');

        if (hiddenField) {
            hiddenField.value = String(projectId);
        }

        if (projectNameElement) {
            projectNameElement.textContent = projectName || 'this project';
        }

        var modalElement = document.getElementById('delete_modal');

        if (modalElement && window.bootstrap) {
            bootstrap.Modal.getOrCreateInstance(modalElement).show();
        }
    }
</script>
</asp:Content>
