<%@ Page Title="Projects Grid" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="projects-grid.aspx.cs" Inherits="HRMS.Controller.projects_grid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Projects Grid | Pulse360</asp:Content>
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
                            <li class="breadcrumb-item active" aria-current="page">Projects Grid</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="me-2 mb-2">
                        <div class="d-flex align-items-center border bg-white rounded p-1 me-2 icon-list">
                            <a href="Projects.aspx" class="btn btn-icon btn-sm me-1" title="List View"><i class="ti ti-list-tree"></i></a>
                            <a href="projects-grid.aspx" class="btn btn-icon btn-sm active bg-primary text-white" title="Grid View"><i class="ti ti-layout-grid"></i></a>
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

            <!-- Filter Card -->
            <div class="card">
                <div class="card-body p-3">
                    <div class="d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                        <h5 class="mb-0">Projects Grid</h5>
                        <div class="d-flex align-items-center flex-wrap row-gap-2">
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
                                    <asp:ListItem Text="8 / page" Value="8" Selected="True" />
                                    <asp:ListItem Text="12 / page" Value="12" />
                                    <asp:ListItem Text="24 / page" Value="24" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- /Filter Card -->

            <!-- Project Grid -->
            <div class="row">
                <asp:Repeater ID="rptProjects" runat="server" OnItemCommand="rptProjects_ItemCommand">
                    <ItemTemplate>
                        <div class="col-xxl-3 col-lg-4 col-md-6">
                            <div class="card">
                                <div class="card-body">
                                    <div class="d-flex align-items-center justify-content-between mb-2">
                                        <div class="d-flex align-items-center">
                                            <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="avatar avatar-sm border avatar-rounded me-2 flex-shrink-0">
                                                <img src='<%# ResolveMediaPath(Convert.ToString(Eval("LogoPath")), "assets/img/company/company-01.svg") %>' class="img-fluid" alt="logo" />
                                            </a>
                                            <h6 class="mb-0">
                                                <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>'><%# Server.HtmlEncode(Convert.ToString(Eval("ProjectName"))) %></a>
                                            </h6>
                                        </div>
                                        <div class="dropdown">
                                            <a href="javascript:void(0);" class="d-inline-flex align-items-center" data-bs-toggle="dropdown" aria-expanded="false">
                                                <i class="ti ti-dots-vertical"></i>
                                            </a>
                                            <ul class="dropdown-menu dropdown-menu-end p-3">
                                                <li>
                                                    <a href='<%# "project-details.aspx?id=" + Eval("ProjectId") %>' class="dropdown-item rounded-1"><i class="ti ti-eye me-2"></i>View Details</a>
                                                </li>
                                                <li>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" CssClass="dropdown-item rounded-1" CommandName="EditProject" CommandArgument='<%# Eval("ProjectId") %>' CausesValidation="false">
                                                        <i class="ti ti-edit me-2"></i>Edit
                                                    </asp:LinkButton>
                                                </li>
                                                <li>
                                                    <a href="javascript:void(0);" class="dropdown-item rounded-1 text-danger"
                                                       onclick='<%# "openDeleteProjectModal(" + Eval("ProjectId") + ", \"" + HttpUtility.JavaScriptStringEncode(Convert.ToString(Eval("ProjectName"))) + "\");" %>'>
                                                        <i class="ti ti-trash me-2"></i>Delete
                                                    </a>
                                                </li>
                                            </ul>
                                        </div>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between mb-2">
                                        <span class="badge badge-soft-primary fs-11"><%# "PRO-" + Convert.ToInt32(Eval("ProjectId")).ToString("D4") %></span>
                                        <span class='<%# "badge d-inline-flex align-items-center badge-xs " + GetProjectStatusBadgeClass(Convert.ToString(Eval("Status"))) %>'>
                                            <i class="ti ti-point-filled me-1"></i><%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                        </span>
                                    </div>
                                    <div class="mb-3 pb-3 border-bottom">
                                        <p class="text-truncate line-clamb-3 mb-0 fs-13 text-muted">
                                            <%# Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(Eval("Description"))) ? "No description provided." : Convert.ToString(Eval("Description"))) %>
                                        </p>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between mb-3 pb-3 border-bottom">
                                        <div>
                                            <span class="fs-12 fw-normal text-muted">Project Manager</span>
                                            <h6 class="fw-medium fs-12 mb-0"><%# Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(Eval("ManagerName"))) ? "-" : Convert.ToString(Eval("ManagerName"))) %></h6>
                                        </div>
                                        <div class="text-end">
                                            <span class="fs-12 fw-normal text-muted">Deadline</span>
                                            <p class="mb-0 fs-12 fw-medium"><%# Eval("EndDate") != null ? Convert.ToDateTime(Eval("EndDate")).ToString("dd MMM yyyy") : "-" %></p>
                                        </div>
                                    </div>
                                    <div class="d-flex align-items-center justify-content-between">
                                        <span class="d-inline-flex align-items-center fs-12">
                                            <span class='<%# "rounded-circle d-inline-flex justify-content-center align-items-center me-1 " + GetPriorityDotBgClass(Convert.ToString(Eval("Priority"))) %>'>
                                                <i class='<%# "ti ti-point-filled " + GetPriorityDotClass(Convert.ToString(Eval("Priority"))) %>'></i>
                                            </span>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Priority"))) %>
                                        </span>
                                        <%# GetMembersHtml(Convert.ToInt32(Eval("ProjectId"))) %>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body text-center py-5 text-muted">
                                No projects found matching your criteria.
                            </div>
                        </div>
                    </div>
                </asp:PlaceHolder>
            </div>
            <!-- /Project Grid -->

            <!-- Pagination -->
            <div class="card">
                <div class="card-body d-flex align-items-center justify-content-between flex-wrap row-gap-2 py-2">
                    <asp:Label ID="lblPagingInfo" runat="server" CssClass="text-muted fs-13" />
                    <div class="btn-group btn-group-sm">
                        <asp:Button ID="btnPrevPage" runat="server" Text="Previous" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnPrevPage_Click" />
                        <asp:Button ID="btnNextPage" runat="server" Text="Next" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnNextPage_Click" />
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
        function openDeleteProjectModal(projectId, projectName) {
            document.getElementById('<%= hdnDeleteProjectId.ClientID %>').value = projectId;
            document.getElementById('delProjectName').textContent = projectName || 'this project';
            if (window.bootstrap) {
                bootstrap.Modal.getOrCreateInstance(document.getElementById('delete_modal')).show();
            }
        }
    </script>

</asp:Content>
