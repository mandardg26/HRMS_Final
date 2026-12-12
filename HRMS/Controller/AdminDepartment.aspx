<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDepartment.aspx.cs" Inherits="HRMS.Controller.AdminDepartment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">


            <!-- Breadcrumb -->

            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Departments</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="index.html"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Employee
                            </li>
                            <li class="breadcrumb-item active" aria-current="page">Departments</li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">

                    <div class="dropdown me-2 mb-2">
                        <asp:LinkButton ID="btnExport" runat="server"
                            CssClass="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                            OnClientClick="return false;"
                            data-bs-toggle="dropdown">
        <i class="ti ti-file-export me-1"></i>Export
    </asp:LinkButton>

                        <ul class="dropdown-menu dropdown-menu-end p-3">
                            <li>
                                <asp:LinkButton ID="btnExportPDF" runat="server"
                                    CssClass="dropdown-item rounded-1"
                                    OnClick="btnExportPDF_Click">
                <i class="ti ti-file-type-pdf me-1"></i>
                Export as PDF
            </asp:LinkButton>
                            </li>

                            <li>
                                <asp:LinkButton ID="btnExportExcel" runat="server"
                                    CssClass="dropdown-item rounded-1"
                                    OnClick="btnExportExcel_Click">
                <i class="ti ti-file-type-xls me-1"></i>
                Export as Excel
            </asp:LinkButton>
                            </li>
                        </ul>
                    </div>
                    <div class="mb-2">
                        <a href="#" data-bs-toggle="modal" data-bs-target="#add_department"
                            class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-circle-plus me-2"></i>Add Department
                                   </a>
                    </div>
                    <div class="head-icons ms-2">
                        <a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->


            <!-- Performance Indicator list -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5>Department List</h5>

                    <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">

                        <!-- Status Dropdown -->
                        <div class="dropdown me-3">
                            <asp:DropDownList ID="ddlStatus" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">

                                <asp:ListItem Text="Status" Value="All" />
                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />

                            </asp:DropDownList>
                        </div>

                        <!-- Sort Dropdown -->
                        <div class="dropdown">
                            <asp:DropDownList ID="ddlSort" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">

                                <asp:ListItem Text="Sort By" Value="" />

                                <asp:ListItem Text="Ascending" Value="ASC" />
                                <asp:ListItem Text="Descending" Value="DESC" />


                            </asp:DropDownList>
                        </div>

                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="custom-datatable-filter table-responsive">

                        <table class="table datatable">

                            <asp:Repeater ID="Repeater1" runat="server">

                                <HeaderTemplate>
                                    <thead class="thead-light">
                                        <tr>
                                            <th>Id</th>
                                            <th>Name</th>
                                            <th>NoOfEmp</th>
                                            <th>Status</th>
                                            <th>CreatedBy</th>
                                            <th>ModifiedBy</th>
                                            <th>Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                </HeaderTemplate>

                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DepartmentId") %></td>
                                        <td><%# Eval("DName") %></td>
                                        <td><%# Eval("NoOfEmployee") %></td>

                                        <td>
                                            <span class='<%# Convert.ToString(Eval("Status")) == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : "badge badge-danger d-inline-flex align-items-center badge-xs" %>'>
                                                <i class="ti ti-point-filled me-1"></i>
                                                <%# Eval("Status") %>
                                            </span>
                                        </td>

                                        <td><%# Eval("CreatedBy") %></td>
                                        <td><%# Eval("ModifiedBy") %></td>

                                        <td>
                                            <div class="action-icon d-inline-flex">

                                                <asp:LinkButton ID="btnEdit" runat="server"
                                                    CommandArgument='<%# Eval("DepartmentId") %>'
                                                    OnClick="btnEdit_Click"
                                                    CssClass="me-2">
                                                    <i class="ti ti-edit"></i>
                                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnDelete" runat="server"
                                                    CommandArgument='<%# Eval("DepartmentId") %>'
                                                    OnClick="btnDelete_Click">
                                            <i class="ti ti-trash"></i>
                                        </asp:LinkButton>

                                            </div>
                                        </td>
                                    </tr>
                                </ItemTemplate>

                                <FooterTemplate>
                                    </tbody>
   
                                </FooterTemplate>

                            </asp:Repeater>


                        </table>

                    </div>
                </div>
            </div>
            <!-- /Performance Indicator list -->
        </div>

        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
            <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
            <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
        </div>

    </div>

    <!-- Add Department -->
    <div class="modal fade" id="add_department">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Add Department</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Department Name</label>
                                <%--<input type="text" class="form-control">--%>
                                <asp:TextBox ID="TextBox1" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Status</label>

                                <asp:DropDownList ID="DropDownList1"
                                    runat="server"
                                    CssClass="form-select">
                                    <asp:ListItem Text="Select" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <%--<button type="submit" class="btn btn-primary">Add Department</button>--%>
                    <asp:Button ID="Button1" runat="server" Text="Add Department" class="btn btn-primary" OnClick="Button1_Click" />
                </div>

            </div>
        </div>
    </div>
    <!-- /Add Department -->


    <!-- Edit Department -->
    <div class="modal fade" id="edit_department">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Edit Department</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Department Name</label>
                                <%-- <input type="text" class="form-control" value="Finance">--%>
                                <asp:TextBox ID="TextBox2" runat="server" class="form-control"></asp:TextBox>

                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="DropDownList2"
                                    runat="server"
                                    CssClass="form-select">
                                    <asp:ListItem Text="Select" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                    <%--<button type="submit" class="btn btn-primary">Save Department</button>--%>
                    <asp:Button ID="Button2" runat="server" Text="Save Department" class="btn btn-primary" OnClick="Button2_Click" />
                </div>

            </div>
        </div>
    </div>
    <!-- /Edit Department -->

    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>
                    <div class="d-flex justify-content-center">
                        <a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
                        <a href="departments.html" class="btn btn-danger">Yes, Delete</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Modal -->



</asp:Content>
