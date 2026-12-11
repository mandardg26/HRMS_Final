<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmployeeListAdmin.aspx.cs" Inherits="HRMS.Controller.EmployeeListAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Employee</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="index.html"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Employee
                            </li>
                            <li class="breadcrumb-item active" aria-current="page">Employee List</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
                    <div class="me-2 mb-2">
                        <div class="d-flex align-items-center border bg-white rounded p-1 me-2 icon-list">
                            <a href="EmployeeListAdmin.aspx" class="btn btn-icon btn-sm active bg-primary text-white me-1"><i class="ti ti-list-tree"></i></a>
                            <a href="EmployeeGrid.aspx" class="btn btn-icon btn-sm"><i class="ti ti-layout-grid"></i></a>
                        </div>
                    </div>
                    <div class="me-2 mb-2">
                        <div class="dropdown">
                            <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                <i class="ti ti-file-export me-1"></i>Export
                            </a>
                            <ul class="dropdown-menu  dropdown-menu-end p-3">
                                <li>
                                    <a href="javascript:void(0);" class="dropdown-item rounded-1"><i class="ti ti-file-type-pdf me-1"></i>Export as PDF</a>
                                </li>
                                <li>
                                    <a href="javascript:void(0);" class="dropdown-item rounded-1"><i class="ti ti-file-type-xls me-1"></i>Export as Excel </a>
                                </li>
                            </ul>
                        </div>
                    </div>
                    <div class="mb-2">
                        <asp:LinkButton ID="btnAddEmployee" runat="server"
                            CssClass="btn btn-primary d-flex align-items-center"
                            OnClientClick="return false;"
                            data-bs-toggle="modal"
                            data-bs-target="#add_employee">
                            <i class="ti ti-circle-plus me-2"></i>Add Employee
                              </asp:LinkButton>

                    </div>
                    <div class="head-icons ms-2">
                        <a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->
            <div class="row">

                <!-- Total Plans -->
                <div class="col-lg-3 col-md-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div class="d-flex align-items-center overflow-hidden">
                                <div>
                                    <span class="avatar avatar-lg bg-dark rounded-circle"><i class="ti ti-users"></i></span>
                                </div>
                                <div class="ms-2 overflow-hidden">
                                    <p class="fs-12 fw-medium mb-1 text-truncate">Total Employee</p>
                                    <h4>
                                        <asp:Label ID="lblTotalEmployees" runat="server" Text="0"></asp:Label>
                                    </h4>
                                </div>
                            </div>
                            <div>
                                <span class="badge badge-soft-purple badge-sm fw-normal">
                                    <i class="ti ti-arrow-wave-right-down"></i>
                                    +19.01%
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /Total Plans -->

                <!-- Total Plans -->
                <div class="col-lg-3 col-md-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div class="d-flex align-items-center overflow-hidden">
                                <div>
                                    <span class="avatar avatar-lg bg-success rounded-circle"><i class="ti ti-user-share"></i></span>
                                </div>
                                <div class="ms-2 overflow-hidden">
                                    <p class="fs-12 fw-medium mb-1 text-truncate">Active</p>
                                    <h4>
                                        <asp:Label ID="lblActiveEmployees" runat="server" Text="0"></asp:Label>
                                    </h4>
                                </div>
                            </div>
                            <div>
                                <span class="badge badge-soft-primary badge-sm fw-normal">
                                    <i class="ti ti-arrow-wave-right-down"></i>
                                    +19.01%
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /Total Plans -->

                <!-- Inactive Plans -->
                <div class="col-lg-3 col-md-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div class="d-flex align-items-center overflow-hidden">
                                <div>
                                    <span class="avatar avatar-lg bg-danger rounded-circle"><i class="ti ti-user-pause"></i></span>
                                </div>
                                <div class="ms-2 overflow-hidden">
                                    <p class="fs-12 fw-medium mb-1 text-truncate">InActive</p>
                                    <h4>
                                        <asp:Label ID="lblInactiveEmployees" runat="server" Text="0"></asp:Label>
                                    </h4>
                                </div>
                            </div>
                            <div>
                                <span class="badge badge-soft-dark badge-sm fw-normal">
                                    <i class="ti ti-arrow-wave-right-down"></i>
                                    +19.01%
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /Inactive Companies -->

                <!-- No of Plans  -->
                <div class="col-lg-3 col-md-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div class="d-flex align-items-center overflow-hidden">
                                <div>
                                    <span class="avatar avatar-lg bg-info rounded-circle"><i class="ti ti-user-plus"></i></span>
                                </div>
                                <div class="ms-2 overflow-hidden">
                                    <p class="fs-12 fw-medium mb-1 text-truncate">New Joiners</p>
                                    <h4>
                                        <asp:Label ID="lblNewJoiners" runat="server" Text="0"></asp:Label>
                                    </h4>
                                </div>
                            </div>
                            <div>
                                <span class="badge badge-soft-secondary badge-sm fw-normal">
                                    <i class="ti ti-arrow-wave-right-down"></i>
                                    +19.01%
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /No of Plans -->

            </div>

            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5>Plan List</h5>
                    <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">
                        <div class="me-3">
                            <asp:TextBox ID="txtStartDate" runat="server"
                                CssClass="form-control"
                                TextMode="Date"
                                AutoPostBack="true"
                                OnTextChanged="txtStartDate_TextChanged"
                                ToolTip="Start Date" />
                        </div>

                        <div class="me-3">
                            <asp:TextBox ID="txtEndDate" runat="server"
                                CssClass="form-control"
                                TextMode="Date"
                                AutoPostBack="true"
                                OnTextChanged="txtEndDate_TextChanged"
                                ToolTip="End Date" />
                        </div>

                        <div class="me-3">
                            <asp:DropDownList ID="ddlFilterDesignation" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlFilterDesignation_SelectedIndexChanged">
                                <asp:ListItem Text="All Designations" Value="" />
                            </asp:DropDownList>
                        </div>

                        <div class="me-3">
                            <asp:DropDownList ID="ddlFilterStatus" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                                <asp:ListItem Text="All Status" Value="All" />
                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />
                            </asp:DropDownList>
                        </div>

                        <div>
                            <asp:DropDownList ID="ddlSortBy" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSortBy_SelectedIndexChanged">
                                <asp:ListItem Text="Sort By" Value="" />
                                <asp:ListItem Text="Ascending" Value="ASC" />
                                <asp:ListItem Text="Descending" Value="DESC" />
                                <asp:ListItem Text="Last 7 Days" Value="Last7Days" />
                                <asp:ListItem Text="This Month" Value="ThisMonth" />
                                <asp:ListItem Text="This Year" Value="ThisYear" />
                            </asp:DropDownList>
                        </div>

                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="custom-datatable-filter table-responsive">
                        <table class="table datatable">
                            <thead class="thead-light">
                                <tr>
                                    <th class="no-sort">
                                        <div class="form-check form-check-md">
                                            <input class="form-check-input" type="checkbox" id="select-all">
                                        </div>
                                    </th>
                                    <th>Emp ID</th>
                                    <th>Name</th>
                                    <th>Email</th>
                                    <th>Phone</th>
                                    <th>Designation</th>
                                    <th>Joining Date</th>
                                    <th>Status</th>
                                    <th>Reporting Manager</th>
                                    <th>Created By</th>
                                    <th>Modified By</th>
                                    <th></th>
                                </tr>
                            </thead>

                            <tbody>
                                <asp:Repeater ID="rptEmployees" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <div class="form-check form-check-md">
                                                    <input class="form-check-input" type="checkbox" />
                                                </div>
                                            </td>
                                            <td><%# Eval("UserId") %></td>
                                            <td>
                                                <div class="d-flex align-items-center">
                                                    <img src='<%# "../" + Eval("ProfilePicture") %>'
                                                        class="avatar avatar-md rounded-circle" alt="Profile" />
                                                    <div class="ms-2">
                                                        <p class="text-dark mb-0"><%# Eval("EmployeeName") %></p>
                                                        <span class="fs-12"><%# Eval("DepartmentName") %></span>
                                                    </div>
                                                </div>
                                            </td>
                                            <td><%# Eval("Email") %></td>
                                            <td><%# Eval("PhoneNumber") %></td>
                                            <td><%# Eval("DesignationName") %></td>
                                            <td><%# Eval("DateOfJoining", "{0:dd MMM yyyy}") %></td>
                                            <td>
                                                <span class="badge badge-success d-inline-flex align-items-center badge-xs">
                                                    <i class="ti ti-point-filled me-1"></i>
                                                    <%# Eval("Status") %>
                                                         </span>
                                                             </td>

                                                    
                                                    <td><%# Eval("ReportingManagerName") %></td>
                                                    <td><%# Eval("CreatedBy") %></td>
                                                    <td><%# Eval("ModifiedBy") %></td>

                                                    <td>
                                                <div class="action-icon d-inline-flex">
                                                    <asp:LinkButton ID="btnEdit" runat="server"
                                                        CommandArgument='<%# Eval("UserId") %>'
                                                        OnClick="btnEdit_Click"
                                                        CssClass="me-2">
                                            <i class="ti ti-edit"></i>
                                                            </asp:LinkButton>
                                                    <asp:LinkButton ID="btnDelete" runat="server"
                                                        CommandArgument='<%# Eval("UserId") %>'
                                                        OnClick="btnDelete_Click"
                                                        CssClass="me-2"
                                                        OnClientClick="return confirm('Are you sure you want to delete this employee?');">
                                                    <i class="ti ti-trash"></i>
                                                        </asp:LinkButton>
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

        </div>
        <!-- /Page Wrapper -->

        <!-- Add Employee -->
        <div class="modal fade" id="add_employee">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h4 class="modal-title">Add New Employee</h4>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="contact-grids-tab">
                        <ul class="nav nav-underline" id="myTab" role="tablist">
                            <li class="nav-item" role="presentation">
                                <button class="nav-link active" id="info-tab" data-bs-toggle="tab" data-bs-target="#basic-info" type="button" role="tab" aria-selected="true">Basic Information</button>
                            </li>
                            <li class="nav-item" role="presentation">
                                <button class="nav-link" id="address-tab" data-bs-toggle="tab" data-bs-target="#address" type="button" role="tab" aria-selected="false">Permissions</button>
                            </li>
                        </ul>
                    </div>
                    <div class="tab-content" id="myTabContent">
                        <div class="tab-pane fade show active" id="basic-info" role="tabpanel" aria-labelledby="info-tab" tabindex="0">
                            <div class="modal-body pb-0">
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="d-flex align-items-center flex-wrap row-gap-3 bg-light w-100 rounded p-3 mb-4">
                                            <div class="d-flex align-items-center justify-content-center avatar avatar-xxl rounded-circle border border-dashed me-2 flex-shrink-0 text-dark frames">
                                                <i class="ti ti-photo text-gray-2 fs-16"></i>
                                            </div>
                                            <div class="profile-upload">
                                                <div class="mb-2">
                                                    <h6 class="mb-1">Upload Profile Image</h6>
                                                    <p class="fs-12">Image should be below 4 mb</p>
                                                </div>
                                                <asp:FileUpload ID="fuProfileImage" runat="server" CssClass="form-control image-sign" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">First Name <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter First Name" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Last Name</label>
                                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter Last Name" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Email <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter Email" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Password <span class="text-danger">*</span></label>
                                            <div class="pass-group">
                                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter Password" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Joining Date <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtDateOfJoining" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Birth Date <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtDateOfBirth" runat="server" CssClass="form-control" TextMode="Date" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Role</label>
                                            <asp:DropDownList ID="ddlRole" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6" id="divDepartment" runat="server">
                                        <div class="mb-3">
                                            <label class="form-label">Department</label>
                                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="-- Select Department --" Value="0" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6" id="divManager" runat="server">
                                        <div class="mb-3">
                                            <label class="form-label">Manager</label>
                                            <asp:DropDownList ID="ddlManager" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="-- Select Manager --" Value="0" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6" id="divDesignation" runat="server">
                                        <div class="mb-3">
                                            <label class="form-label">Designation</label>
                                            <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="-- Select Designation --" Value="0" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Phone Number <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" TextMode="Phone" placeholder="Enter Phone Number" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Address <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Enter Address" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Gender</label>
                                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="Select" Value="" />
                                                <asp:ListItem Text="Male" Value="Male" />
                                                <asp:ListItem Text="Female" Value="Female" />
                                                <asp:ListItem Text="Other" Value="Other" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="mb-3">
                                            <label class="form-label">Status</label>
                                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                                <asp:ListItem Text="Select" Value="" />
                                                <asp:ListItem Text="Active" Value="Active" />
                                                <asp:ListItem Text="Inactive" Value="Inactive" />
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="mb-3">
                                            <label class="form-label">About <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtAbout" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter About Employee" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                                <asp:Button ID="btnSaveEmployee" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveEmployee_Click" />
                            </div>
                        </div>
                        <div class="tab-pane fade" id="address" role="tabpanel" aria-labelledby="address-tab" tabindex="0">
                            <div class="modal-body">
                                <div class="card bg-light-500 shadow-none">
                                    <div class="card-body d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                                        <h6>Enable Options</h6>
                                        <div class="d-flex align-items-center justify-content-end">
                                            <div class="form-check form-switch me-2">
                                                <label class="form-check-label mt-0">
                                                    <input class="form-check-input me-2" type="checkbox" role="switch">
                                                    Enable all Module
                                               
                                                </label>
                                            </div>
                                            <div class="form-check d-flex align-items-center">
                                                <label class="form-check-label mt-0">
                                                    <input class="form-check-input" type="checkbox" checked="">
                                                    Select All
                                               
                                                </label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="table-responsive border rounded">
                                    <table class="table">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch" checked>
                                                            Holidays
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox" checked="">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox" checked="">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Leaves
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Clients
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Projects
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Tasks
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Chats
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch" checked>
                                                            Assets
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox" checked="">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox" checked="">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="form-check form-switch me-2">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input me-2" type="checkbox" role="switch">
                                                            Timing Sheets
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Read
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Write
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Create
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Delete
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Import
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="form-check d-flex align-items-center">
                                                        <label class="form-check-label mt-0">
                                                            <input class="form-check-input" type="checkbox">
                                                            Export
                                                       
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#success_modal">Save </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- /Add Employee -->

    <!-- Edit Employee -->
    <div class="modal fade" id="edit_employee">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="d-flex align-items-center">
                        <h4 class="modal-title me-2">Edit Employee</h4>
                        <span>Employee  ID : EMP -0024</span>
                    </div>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                    <div class="contact-grids-tab">
                        <ul class="nav nav-underline" id="myTab2" role="tablist">
                            <li class="nav-item" role="presentation">
                                <button class="nav-link active" id="info-tab2" data-bs-toggle="tab" data-bs-target="#basic-info2" type="button" role="tab" aria-selected="true">Basic Information</button>
                            </li>
                            <li class="nav-item" role="presentation">
                                <button class="nav-link" id="address-tab2" data-bs-toggle="tab" data-bs-target="#address2" type="button" role="tab" aria-selected="false">Permissions</button>
                            </li>
                        </ul>
                    </div>
                    <div class="tab-content" id="myTabContent2">
                        <div class="tab-pane fade show active" id="basic-info2" role="tabpanel" aria-labelledby="info-tab2" tabindex="0">

                            <div class="tab-pane fade show active" id="basic-info2" role="tabpanel" aria-labelledby="info-tab2" tabindex="0">
                                <div class="modal-body pb-0">
                                    <div class="row">

                                        <!-- Profile Image -->
                                        <div class="col-md-12">
                                            <div class="d-flex align-items-center flex-wrap row-gap-3 bg-light w-100 rounded p-3 mb-4">
                                                <div class="avatar avatar-xxl rounded-circle border border-dashed me-2">
                                                    <i class="ti ti-photo text-gray-2 fs-16"></i>
                                                </div>
                                                <div class="profile-upload">
                                                    <h6 class="mb-1">Upload Profile Image</h6>
                                                    <p class="fs-12">Image should be below 4 mb</p>
                                                    <asp:FileUpload ID="fuEditProfileImage" runat="server" CssClass="form-control image-sign" />
                                                </div>
                                            </div>
                                        </div>

                                        <!-- First Name -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">First Name <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditFirstName" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <!-- Last Name -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Last Name</label>
                                                <asp:TextBox ID="txtEditLastName" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <!-- Email -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Email <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" TextMode="Email" />
                                            </div>
                                        </div>

                                        <!-- Password -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Password</label>
                                                <asp:TextBox ID="txtEditPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                                <small class="text-muted">Leave blank to keep the existing password.</small>
                                            </div>
                                        </div>

                                        <!-- Joining Date -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Joining Date <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditDateOfJoining" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>
                                        </div>

                                        <!-- Birth Date -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Birth Date <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditDateOfBirth" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>
                                        </div>

                                        <!-- Role -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Role</label>
                                                <asp:DropDownList ID="ddlEditRole" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="-- Select Role --" Value="0" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- Department -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Department</label>
                                                <asp:DropDownList ID="ddlEditDepartment" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="-- Select Department --" Value="0" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- Manager -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Manager</label>
                                                <asp:DropDownList ID="ddlEditManager" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="-- Select Manager --" Value="0" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- Designation -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Designation</label>
                                                <asp:DropDownList ID="ddlEditDesignation" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="-- Select Designation --" Value="0" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- Phone Number -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Phone Number <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditPhoneNumber" runat="server" CssClass="form-control" TextMode="Phone" />
                                            </div>
                                        </div>

                                        <!-- Address -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Address <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditAddress" runat="server" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <!-- Gender -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Gender</label>
                                                <asp:DropDownList ID="ddlEditGender" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="Select" Value="" />
                                                    <asp:ListItem Text="Male" Value="Male" />
                                                    <asp:ListItem Text="Female" Value="Female" />
                                                    <asp:ListItem Text="Other" Value="Other" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- Status -->
                                        <div class="col-md-6">
                                            <div class="mb-3">
                                                <label class="form-label">Status</label>
                                                <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="Select" Value="" />
                                                    <asp:ListItem Text="Active" Value="Active" />
                                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <!-- About -->
                                        <div class="col-md-12">
                                            <div class="mb-3">
                                                <label class="form-label">About <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtEditAbout" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                                            </div>
                                        </div>

                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                                    <asp:Button ID="btnUpdateEmployee" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnUpdateEmployee_Click" />
                                </div>
                            </div>


                            <div class="tab-pane fade" id="address2" role="tabpanel" aria-labelledby="address-tab2" tabindex="0">
                                <div class="modal-body">
                                    <div class="card bg-light-500 shadow-none">
                                        <div class="card-body d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                                            <h6>Enable Options</h6>
                                            <div class="d-flex align-items-center justify-content-end">
                                                <div class="form-check form-switch me-2">
                                                    <label class="form-check-label mt-0">
                                                        <input class="form-check-input me-2" type="checkbox" role="switch">
                                                        Enable all Module
                                                    </label>
                                                </div>
                                                <div class="form-check d-flex align-items-center">
                                                    <label class="form-check-label mt-0">
                                                        <input class="form-check-input" type="checkbox" checked="">
                                                        Select All
                                                    </label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="table-responsive border rounded">
                                        <table class="table">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch" checked>
                                                                Holidays
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox" checked="">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox" checked="">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Leaves
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Clients
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Projects
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Tasks
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Chats
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch" checked>
                                                                Assets
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox" checked="">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox" checked="">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="form-check form-switch me-2">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input me-2" type="checkbox" role="switch">
                                                                Timing Sheets
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Read
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Write
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Create
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Delete
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Import
                                                            </label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="form-check d-flex align-items-center">
                                                            <label class="form-check-label mt-0">
                                                                <input class="form-check-input" type="checkbox">
                                                                Export
                                                            </label>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                                    <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#success_modal">Save </button>
                                </div>
                            </div>
                        </div>
                
            </div>
        </div>
    </div>
    <!-- /Edit Employee -->

    <!-- Add Employee Success -->
    <div class="modal fade" id="success_modal" role="dialog">
        <div class="modal-dialog modal-dialog-centered modal-sm">
            <div class="modal-content">
                <div class="modal-body">
                    <div class="text-center p-3">
                        <span class="avatar avatar-lg avatar-rounded bg-success mb-3"><i class="ti ti-check fs-24"></i></span>
                        <h5 class="mb-2">Employee Added Successfully</h5>
                        <p class="mb-3">
                            Stephan Peralt has been added with Client ID : <span class="text-primary">#EMP - 0001</span>
                        </p>
                        <div>
                            <div class="row g-2">
                                <div class="col-6">
                                    <a href="employees.html" class="btn btn-dark w-100">Back to List</a>
                                </div>
                                <div class="col-6">
                                    <a href="employee-details.html" class="btn btn-primary w-100">Detail Page</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Client Success -->

    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal">
        <div class="modal-dialog modal-dialog-centered modal-sm">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>
                    <div class="d-flex justify-content-center">
                        <a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
                        <a href="employees.html" class="btn btn-danger">Yes, Delete</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Modal -->
</asp:Content>
