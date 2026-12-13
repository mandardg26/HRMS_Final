<%@ Page Title="Resignation" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Resignation.aspx.cs" Inherits="HRMS.Controller.Resignation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    


    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

                <div class="my-auto mb-2">
                    <h2 class="mb-1">Resignation</h2>

                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Admin.aspx">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>

                            <li class="breadcrumb-item">
                                Performance
                            </li>

                            <li class="breadcrumb-item active"
                                aria-current="page">
                                Resignation
                            </li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

                    <div class="mb-2">
                        <a href="#"
                            class="btn btn-primary d-flex align-items-center"
                            data-bs-toggle="modal"
                            data-bs-target="#new_resignation">

                            <i class="ti ti-circle-plus me-2"></i>
                            Add Resignation
                        </a>
                    </div>

                    <div class="head-icons ms-2">
                        <a href="javascript:void(0);"
                            data-bs-toggle="tooltip"
                            data-bs-placement="top"
                            data-bs-original-title="Collapse"
                            id="collapse-header">

                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>

                </div>
            </div>
            <!-- /Breadcrumb -->

            <!-- Resignation List -->
            <div class="row">
                <div class="col-sm-12">

                    <div class="card">

                        <!-- Card Header -->
                        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                            <h5 class="d-flex align-items-center">
                                Resignation List
                            </h5>

                            <div class="d-flex align-items-center flex-wrap row-gap-3">

                                <div class="input-icon position-relative me-2">

                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar"></i>
                                    </span>

                                    <input type="text"
                                        class="form-control date-range bookingrange"
                                        placeholder="dd/mm/yyyy - dd/mm/yyyy" />

                                </div>

                                <div class="dropdown">

                                    <a href="javascript:void(0);"
                                        class="dropdown-toggle btn btn-white d-inline-flex align-items-center fs-12"
                                        data-bs-toggle="dropdown">

                                        <p class="fs-12 d-inline-flex me-1">
                                            Sort By :
                                        </p>

                                        Last 7 Days
                                    </a>

                                    <ul class="dropdown-menu dropdown-menu-end p-3">

                                        <li>
                                            <a href="javascript:void(0);"
                                                class="dropdown-item rounded-1">
                                                Recently Added
                                            </a>
                                        </li>

                                        <li>
                                            <a href="javascript:void(0);"
                                                class="dropdown-item rounded-1">
                                                Ascending
                                            </a>
                                        </li>

                                        <li>
                                            <a href="javascript:void(0);"
                                                class="dropdown-item rounded-1">
                                                Descending
                                            </a>
                                        </li>

                                    </ul>

                                </div>

                            </div>
                        </div>
                        <!-- /Card Header -->

                        <!-- Card Body -->
                        <div class="card-body p-0">

                            <div class="custom-datatable-filter table-responsive">

                                <table class="table datatable">

                                    <thead class="thead-light">
                                        <tr>

                                            <th class="no-sort">
                                                <div class="form-check form-check-md">

                                                    <input class="form-check-input"
                                                        type="checkbox"
                                                        id="select-all" />

                                                </div>
                                            </th>

                                            <th>Resigning Employee</th>

                                            <th>Department</th>

                                            <th>Reason</th>

                                            <th>Notice Date</th>

                                            <th>Resignation Date</th>

                                            <th>Actions</th>

                                        </tr>
                                    </thead>

                                    <tbody>

                                        <asp:Repeater ID="rptResignation"
                                            runat="server">

                                            <ItemTemplate>

                                                <tr>

                                                    <td>
                                                        <div class="form-check form-check-md">

                                                            <input class="form-check-input"
                                                                type="checkbox" />

                                                        </div>
                                                    </td>

                                                    <!-- Employee Name -->
                                                    <td>
                                                        <div class="d-flex align-items-center">

                                                            <div class="avatar avatar-md bg-light rounded-circle me-2">

                                                                <i class="ti ti-user fs-20"></i>

                                                            </div>

                                                            <h6 class="fw-medium mb-0">

                                                                <%#: Eval("EmployeeName") %>

                                                            </h6>

                                                        </div>
                                                    </td>

                                                    <!-- Department -->
                                                    <td>

                                                        <%#: Eval("DepartmentName") %>

                                                    </td>

                                                    <!-- Reason -->
                                                    <td>

                                                        <%#: Eval("Reason") %>

                                                    </td>

                                                    <!-- Notice Date -->
                                                    <td>

                                                        <%# Eval("NoticeDate", "{0:dd MMM yyyy}") %>

                                                    </td>

                                                    <!-- Resignation Date -->
                                                    <td>

                                                        <%# Eval("ResignDate", "{0:dd MMM yyyy}") %>

                                                    </td>

                                                    <!-- Actions -->
                                                    <td>

                                                        <div class="action-icon d-inline-flex">

                                                            <!-- Edit Button -->
                                                            <asp:LinkButton
                                                                ID="btnEdit"
                                                                runat="server"
                                                                CssClass="me-2"
                                                                CommandArgument='<%# Eval("ResignationId") %>'
                                                                OnClick="btnEdit_Click"
                                                                CausesValidation="false">

                                                                <i class="ti ti-edit"></i>

                                                            </asp:LinkButton>

                                                            <!-- Delete Button -->
                                                            <asp:LinkButton
                                                                ID="btnDelete"
                                                                runat="server"
                                                                CommandArgument='<%# Eval("ResignationId") %>'
                                                                OnClick="btnDelete_Click"
                                                                CausesValidation="false">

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
                        <!-- /Card Body -->

                    </div>

                </div>
            </div>
            <!-- /Resignation List -->

        </div>

        <!-- Footer -->
        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">

            <p class="mb-0">
                2026 &copy; Pulse360.
            </p>

            <p class="mb-0">
                All Rights Reserved.
            </p>

        </div>

    </div>
    <!-- /Page Wrapper -->


    <!-- ======================================= -->
    <!-- ADD RESIGNATION MODAL -->
    <!-- ======================================= -->

    <div class="modal fade" id="new_resignation">

        <div class="modal-dialog modal-dialog-centered modal-md">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">
                        Add Resignation
                    </h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal"
                        aria-label="Close">

                        <i class="ti ti-x"></i>

                    </button>

                </div>

                <div class="modal-body pb-0">

                    <div class="row">

                        <!-- Employee -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Resigning Employee
                                </label>

                                <asp:DropDownList
                                    ID="ddlEmployee"
                                    runat="server"
                                    CssClass="form-select">

                                </asp:DropDownList>

                            </div>

                        </div>

                        <!-- Notice Date -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Notice Date
                                </label>

                                <div class="input-icon-end position-relative">

                                    <asp:TextBox
                                        ID="txtNoticeDate"
                                        runat="server"
                                        CssClass="form-control datetimepicker"
                                        placeholder="dd/mm/yyyy">

                                    </asp:TextBox>

                                    <span class="input-icon-addon">

                                        <i class="ti ti-calendar text-gray-7"></i>

                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- Resignation Date -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Resignation Date
                                </label>

                                <div class="input-icon-end position-relative">

                                    <asp:TextBox
                                        ID="txtResignDate"
                                        runat="server"
                                        CssClass="form-control datetimepicker"
                                        placeholder="dd/mm/yyyy">

                                    </asp:TextBox>

                                    <span class="input-icon-addon">

                                        <i class="ti ti-calendar text-gray-7"></i>

                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- Reason -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Reason
                                </label>

                                <asp:TextBox
                                    ID="txtReason"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    MaxLength="500">

                                </asp:TextBox>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblAddMessage"
                            runat="server"
                            CssClass="text-danger">
                        </asp:Label>

                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-white border me-2"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>

                    <asp:Button
                        ID="btnAddResignation"
                        runat="server"
                        Text="Add Resignation"
                        CssClass="btn btn-primary"
                        OnClick="btnAddResignation_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- /Add Resignation -->


    <!-- ======================================= -->
    <!-- EDIT RESIGNATION MODAL -->
    <!-- ======================================= -->

    <div class="modal fade" id="edit_resignation">

        <div class="modal-dialog modal-dialog-centered modal-md">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">
                        Edit Resignation
                    </h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal"
                        aria-label="Close">

                        <i class="ti ti-x"></i>

                    </button>

                </div>

                <asp:HiddenField
                    ID="hfResignationId"
                    runat="server" />

                <div class="modal-body pb-0">

                    <div class="row">

                        <!-- Employee -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Resigning Employee
                                </label>

                                <asp:TextBox
                                    ID="txtEditEmployee"
                                    runat="server"
                                    CssClass="form-control"
                                    ReadOnly="true">

                                </asp:TextBox>

                            </div>

                        </div>

                        <!-- Notice Date -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Notice Date
                                </label>

                                <div class="input-icon-end position-relative">

                                    <asp:TextBox
                                        ID="txtEditNoticeDate"
                                        runat="server"
                                        CssClass="form-control datetimepicker"
                                        placeholder="dd/mm/yyyy">

                                    </asp:TextBox>

                                    <span class="input-icon-addon">

                                        <i class="ti ti-calendar text-gray-7"></i>

                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- Resignation Date -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Resignation Date
                                </label>

                                <div class="input-icon-end position-relative">

                                    <asp:TextBox
                                        ID="txtEditResignDate"
                                        runat="server"
                                        CssClass="form-control datetimepicker"
                                        placeholder="dd/mm/yyyy">

                                    </asp:TextBox>

                                    <span class="input-icon-addon">

                                        <i class="ti ti-calendar text-gray-7"></i>

                                    </span>

                                </div>

                            </div>

                        </div>

                        <!-- Reason -->
                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">
                                    Reason
                                </label>

                                <asp:TextBox
                                    ID="txtEditReason"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    MaxLength="500">

                                </asp:TextBox>

                            </div>

                        </div>

                        <asp:Label
                            ID="lblEditMessage"
                            runat="server"
                            CssClass="text-danger">
                        </asp:Label>

                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-white border me-2"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>

                    <asp:Button
                        ID="btnUpdateResignation"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        OnClick="btnUpdateResignation_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- /Edit Resignation -->


    <!-- ======================================= -->
    <!-- DELETE RESIGNATION MODAL -->
    <!-- ======================================= -->

    <div class="modal fade" id="delete_modal">

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <asp:HiddenField
                    ID="hfDeleteResignationId"
                    runat="server" />

                <div class="modal-body text-center">

                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">

                        <i class="ti ti-trash-x fs-36"></i>

                    </span>

                    <h4 class="mb-1">
                        Confirm Delete
                    </h4>

                    <p class="mb-3">
                        Are you sure you want to delete this
                        resignation record? This action cannot
                        be undone.
                    </p>

                    <div class="d-flex justify-content-center">

                        <button type="button"
                            class="btn btn-light me-3"
                            data-bs-dismiss="modal">

                            Cancel

                        </button>

                        <asp:Button
                            ID="btnConfirmDelete"
                            runat="server"
                            Text="Yes, Delete"
                            CssClass="btn btn-danger"
                            OnClick="btnConfirmDelete_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </div>

        </div>

    </div>

    <!-- /Delete Resignation -->

</asp:Content>

