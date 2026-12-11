<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmployeeDetailsAdmin.aspx.cs" Inherits="HRMS.Controller.EmployeeDetailsAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h6 class="fw-medium d-inline-flex align-items-center mb-3 mb-sm-0"><a href="employees.html">
                        <i class="ti ti-arrow-left me-2"></i>Employee Details</a>
                    </h6>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
                    <div class="mb-2">
                        <a href="#" data-bs-toggle="modal" data-bs-target="#add_bank_satutory" class="btn btn-primary d-flex align-items-center"><i class="ti ti-circle-plus me-2"></i>Bank & Statutory</a>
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


                <div class="col-xl-4 theiaStickySidebar">

                    <div class="card card-bg-1">
                        <div class="card-body p-0">

                            <span class="avatar avatar-xl avatar-rounded border border-2 border-white m-auto d-flex mb-2">
                                <img src="assets/img/users/user-13.jpg" class="w-auto h-auto" alt="Profile">
                            </span>


                            <div class="text-center px-3 pb-3 border-bottom">
                                <div class="mb-3">

                                    <h5 class="d-flex align-items-center justify-content-center mb-1">
                                        <asp:Label ID="lblAdminName" runat="server"></asp:Label>
                                        <i class="ti ti-discount-check-filled text-success ms-1"></i>
                                    </h5>

                                    <span class="badge badge-soft-dark fw-medium me-2">
                                        <i class="ti ti-point-filled me-1"></i>
                                        <asp:Label ID="lblDesignation" runat="server"></asp:Label>
                                    </span>

                                </div>

                                <div>
                                    <div class="d-flex align-items-center justify-content-between mb-2">
                                        <span><i class="ti ti-id me-2"></i>Admin ID</span>
                                        <p class="text-dark">
                                            <asp:Label ID="lblAdminId" runat="server"></asp:Label>
                                        </p>
                                    </div>

                                    <div class="d-flex align-items-center justify-content-between mb-2">
                                        <span><i class="ti ti-star me-2"></i>Department</span>
                                        <p class="text-dark">
                                            <asp:Label ID="lblDepartment" runat="server"></asp:Label>
                                        </p>
                                    </div>

                                    <div class="d-flex align-items-center justify-content-between mb-2">
                                        <span><i class="ti ti-calendar-check me-2"></i>Date Of Join</span>
                                        <p class="text-dark">
                                            <asp:Label ID="lblJoiningDate" runat="server"></asp:Label>
                                        </p>
                                    </div>

                                    <div class="row gx-2 mt-3">
                                        <div class="col-6">
                                            <a href="#" class="btn btn-dark w-100"
                                                data-bs-toggle="modal" data-bs-target="#edit_employee">
                                                <i class="ti ti-edit me-1"></i>Edit Info
                                            </a>
                                        </div>
                                        <div class="col-6">
                                            <a href="chat.html" class="btn btn-primary w-100">
                                                <i class="ti ti-message-heart me-1"></i>Message
                                            </a>
                                        </div>
                                    </div>
                                </div>
                            </div>


                            <div class="p-3 border-bottom">

                                <div class="d-flex align-items-center justify-content-between mb-2">
                                    <h6>Basic Information</h6>
                                </div>

                                <div class="d-flex align-items-center justify-content-between mb-2">
                                    <span><i class="ti ti-phone me-2"></i>Phone</span>
                                    <p class="text-dark">
                                        <asp:Label ID="lblPhone" runat="server"></asp:Label>
                                    </p>
                                </div>

                                <div class="d-flex align-items-center justify-content-between mb-2">
                                    <span><i class="ti ti-mail-check me-2"></i>Email</span>
                                    <asp:Label ID="lblEmail" runat="server" CssClass="text-info"></asp:Label>
                                </div>

                                <div class="d-flex align-items-center justify-content-between mb-2">
                                    <span><i class="ti ti-gender-male me-2"></i>Gender</span>
                                    <p class="text-dark">
                                        <asp:Label ID="lblGender" runat="server"></asp:Label>
                                    </p>
                                </div>

                                <div class="d-flex align-items-center justify-content-between mb-2">
                                    <span><i class="ti ti-cake me-2"></i>Birthday</span>
                                    <p class="text-dark">
                                        <asp:Label ID="lblDOB" runat="server"></asp:Label>
                                    </p>
                                </div>

                                <div class="d-flex align-items-center justify-content-between">
                                    <span><i class="ti ti-map-pin-check me-2"></i>Address</span>
                                    <p class="text-dark">
                                        <asp:Label ID="lblAddress" runat="server"></asp:Label>
                                    </p>
                                </div>

                            </div>

                        </div>
                    </div>
                </div>


                <div class="col-xl-8">

                    <div class="tab-content custom-accordion-items">
                        <div class="tab-pane active show" role="tabpanel">



                            <div class="accordion accordions-items-seperate" id="accordionExample">

                                <!-- About Employee -->
                                <div class="accordion-item">
                                    <div class="accordion-header">
                                        <div class="d-flex align-items-center">
                                            <button class="accordion-button collapsed flex-grow-1" type="button"
                                                data-bs-toggle="collapse" data-bs-target="#aboutEmployee"
                                                aria-expanded="false" aria-controls="aboutEmployee">
                                                <h5 class="mb-0">About Employee</h5>
                                            </button>

                                            <a href="#" class="btn btn-sm btn-icon mx-3"
                                                data-bs-toggle="modal" data-bs-target="#edit_employee">
                                                <i class="ti ti-edit"></i>
                                            </a>
                                        </div>
                                    </div>

                                    <div id="aboutEmployee" class="accordion-collapse collapse"
                                        data-bs-parent="#accordionExample">
                                        <div class="accordion-body border-top">
                                            <asp:Label ID="lblAboutEmployee" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <!-- Bank Information -->
                                <div class="accordion-item">
                                    <div class="accordion-header">
                                        <div class="d-flex align-items-center">
                                            <button class="accordion-button collapsed flex-grow-1" type="button"
                                                data-bs-toggle="collapse" data-bs-target="#bankInformation"
                                                aria-expanded="false" aria-controls="bankInformation">
                                                <h5 class="mb-0">Bank Information</h5>
                                            </button>

                                            <a href="#" class="btn btn-sm btn-icon mx-3"
                                                data-bs-toggle="modal" data-bs-target="#edit_bank">
                                                <i class="ti ti-edit"></i>
                                            </a>
                                            <a href="#" class="btn btn-icon btn-sm"
                                                data-bs-toggle="modal"
                                                data-bs-target="#addBankDetailsModal">
                                                <i class="ti ti-plus"></i>
                                            </a>
                                        </div>
                                    </div>

                                    <div id="bankInformation" class="accordion-collapse collapse"
                                        data-bs-parent="#accordionExample">
                                        <div class="accordion-body border-top">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <span>Bank Name</span>
                                                    <h6 class="mt-1">
                                                        <asp:Label ID="lblBankName" runat="server"></asp:Label>
                                                    </h6>
                                                </div>

                                                <div class="col-md-3">
                                                    <span>Bank Account No</span>
                                                    <h6 class="mt-1">
                                                        <asp:Label ID="lblAccountNumber" runat="server"></asp:Label>
                                                    </h6>
                                                </div>

                                                <div class="col-md-3">
                                                    <span>IFSC Code</span>
                                                    <h6 class="mt-1">
                                                        <asp:Label ID="lblIFSCCode" runat="server"></asp:Label>
                                                    </h6>
                                                </div>

                                                <div class="col-md-3">
                                                    <span>Branch</span>
                                                    <h6 class="mt-1">
                                                        <asp:Label ID="lblBranchName" runat="server"></asp:Label>
                                                    </h6>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- Family Information -->
                                <div class="accordion-item">
                                    <div class="accordion-header">
                                        <div class="d-flex align-items-center">
                                            <button class="accordion-button collapsed flex-grow-1" type="button"
                                                data-bs-toggle="collapse" data-bs-target="#familyInformation"
                                                aria-expanded="false" aria-controls="familyInformation">
                                                <h5 class="mb-0">Family Information</h5>
                                            </button>

                                            <a href="#" class="btn btn-sm btn-icon mx-3"
                                                data-bs-toggle="modal"
                                                data-bs-target="#add_family_details">
                                                <i class="ti ti-plus"></i>
                                            </a>
                                        </div>
                                    </div>

                                    <div id="familyInformation" class="accordion-collapse collapse"
                                        data-bs-parent="#accordionExample">
                                        <div class="accordion-body border-top">
                                            <asp:Repeater ID="rptFamily" runat="server">
                                                <ItemTemplate>
                                                    <div class="row mb-3">
                                                        <div class="col-md-3">
                                                            <span>Name</span>
                                                            <h6 class="mt-1"><%# Eval("Name") %></h6>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <span>Relationship</span>
                                                            <h6 class="mt-1"><%# Eval("Relation") %></h6>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <span>Date of Birth</span>
                                                            <h6 class="mt-1">
                                                                <%# Eval("DateOfBirth", "{0:dd-MM-yyyy}") %>
                                                            </h6>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <span>Phone</span>
                                                            <h6 class="mt-1"><%# Eval("phone") %></h6>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>

                                <!-- Education Details -->
                                <div class="accordion-item">
                                    <div class="accordion-header">
                                        <div class="d-flex align-items-center">
                                            <button class="accordion-button collapsed flex-grow-1" type="button"
                                                data-bs-toggle="collapse" data-bs-target="#educationDetails"
                                                aria-expanded="false" aria-controls="educationDetails">
                                                <h5 class="mb-0">Education Details</h5>
                                            </button>

                                            <a href="#" class="btn btn-sm btn-icon mx-3"
                                                data-bs-toggle="modal" data-bs-target="#edit_education">
                                                <i class="ti ti-edit"></i>
                                            </a>

                                            <a href="#" class="btn btn-icon btn-sm"
                                                data-bs-toggle="modal"
                                                data-bs-target="#add_education_details">
                                                <i class="ti ti-plus"></i>
                                            </a>
                                        </div>
                                    </div>

                                    <div id="educationDetails" class="accordion-collapse collapse"
                                        data-bs-parent="#accordionExample">
                                        <div class="accordion-body border-top">
                                            <asp:Repeater ID="rptEducation" runat="server">
                                                <ItemTemplate>
                                                    <div class="mb-3">
                                                        <div class="d-flex align-items-center justify-content-between">
                                                            <div>
                                                                <span><%# Eval("UniversityName") %></span>
                                                                <h6 class="mt-1"><%# Eval("EducationType") %></h6>
                                                            </div>

                                                            <p class="text-dark">
                                                                <%# Eval("StartDate", "{0:yyyy}") %> -
                                   
                                                                <%# Eval("EndDate", "{0:yyyy}") %>
                                                            </p>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>

                                <!-- Experience -->
                                <div class="accordion-item">
                                    <div class="accordion-header">
                                        <button class="accordion-button collapsed" type="button"
                                            data-bs-toggle="collapse" data-bs-target="#experienceDetails"
                                            aria-expanded="false" aria-controls="experienceDetails">
                                            <h5 class="mb-0">Experience</h5>
                                        </button>
                                    </div>

                                    <div id="experienceDetails" class="accordion-collapse collapse"
                                        data-bs-parent="#accordionExample">

                                        <div class="accordion-body border-top">
                                            <asp:Repeater ID="rptExperience" runat="server">
                                                <ItemTemplate>
                                                    <div class="mb-3">
                                                        <div class="d-flex align-items-center justify-content-between">
                                                            <div>
                                                                <span><%# Eval("CompanyName") %></span>
                                                                <h6 class="mt-1">
                                                                    <%# Eval("DesignationName") %>
                                                                </h6>
                                                            </div>

                                                            <p class="text-dark">
                                                                <%# Eval("FromDate", "{0:yyyy}") %> -
                               
                                                                <%# Eval("ToDate", "{0:yyyy}") %>
                                                            </p>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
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
                            <button class="nav-link active" id="info-tab3" data-bs-toggle="tab" data-bs-target="#basic-info3" type="button" role="tab" aria-selected="true">Basic Information</button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="address-tab3" data-bs-toggle="tab" data-bs-target="#address3" type="button" role="tab" aria-selected="false">Permissions</button>
                        </li>
                    </ul>
                </div>
                <div class="tab-content" id="myTabContent2">
                    <div class="tab-pane fade show active" id="basic-info3" role="tabpanel" aria-labelledby="info-tab3" tabindex="0">
                        <div class="modal-body pb-0 ">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="d-flex align-items-center flex-wrap row-gap-3 bg-light w-100 rounded p-3 mb-4">
                                        <div class="d-flex align-items-center justify-content-center avatar avatar-xxl rounded-circle border border-dashed me-2 flex-shrink-0 text-dark frames">
                                            <img src="assets/img/users/user-13.jpg" alt="img" class="rounded-circle">
                                        </div>
                                        <div class="profile-upload">
                                            <div class="mb-2">
                                                <h6 class="mb-1">Upload Profile Image</h6>
                                                <p class="fs-12">Image should be below 4 mb</p>
                                            </div>
                                            <div class="profile-uploader d-flex align-items-center">
                                                <div class="drag-upload-btn btn btn-sm btn-primary me-2">
                                                    Upload
																<input type="file" class="form-control image-sign" multiple="">
                                                </div>
                                                <a href="javascript:void(0);" class="btn btn-light btn-sm">Cancel</a>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">First Name <span class="text-danger">*</span></label>
                                        <input type="text" class="form-control" value="Anthony">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Last Name</label>
                                        <input type="email" class="form-control" value="Lewis">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Employee ID <span class="text-danger">*</span></label>
                                        <input type="text" class="form-control" value="Emp-001">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Joining Date <span class="text-danger">*</span></label>
                                        <div class="input-icon-end position-relative">
                                            <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy" value="17-10-2022">
                                            <span class="input-icon-addon">
                                                <i class="ti ti-calendar text-gray-7"></i>
                                            </span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Username <span class="text-danger">*</span></label>
                                        <input type="text" class="form-control" value="Anthony">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Email <span class="text-danger">*</span></label>
                                        <input type="email" class="form-control" value="anthony@example.com	">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3 ">
                                        <label class="form-label">Password <span class="text-danger">*</span></label>
                                        <div class="pass-group">
                                            <input type="password" class="pass-input form-control">
                                            <span class="ti toggle-password ti-eye-off"></span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3 ">
                                        <label class="form-label">Confirm Password <span class="text-danger">*</span></label>
                                        <div class="pass-group">
                                            <input type="password" class="pass-inputs form-control">
                                            <span class="ti toggle-passwords ti-eye-off"></span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Phone Number <span class="text-danger">*</span></label>
                                        <input type="text" class="form-control" value="(123) 4567 890">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Company<span class="text-danger"> *</span></label>
                                        <input type="text" class="form-control" value="Abac Company">
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Department</label>
                                        <select class="select">
                                            <option>Select</option>
                                            <option>All Department</option>
                                            <option selected>Finance</option>
                                            <option>Developer</option>
                                            <option>Executive</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Designation</label>
                                        <select class="select">
                                            <option>Select</option>
                                            <option selected>Finance</option>
                                            <option>Developer</option>
                                            <option>Executive</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="mb-3">
                                        <label class="form-label">About <span class="text-danger">*</span></label>
                                        <textarea class="form-control" rows="3">As an award winning designer, I deliver exceptional quality work and bring value to your brand! With 10 years of experience and 350+ projects completed worldwide with satisfied customers, I developed the 360° brand approach, which helped me to create numerous brands that are relevant, meaningful and loved.
													</textarea>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                            <button type="submit" class="btn btn-primary">Save </button>
                        </div>
                    </div>
                    <div class="tab-pane fade" id="address3" role="tabpanel" aria-labelledby="address-tab3" tabindex="0">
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

    <!-- Edit Personal -->
    <div class="modal fade" id="edit_personal">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Edit Personal Info</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Passport No <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Passport Expiry Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Nationality <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Religion</label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Marital status <span class="text-danger">*</span></label>
                                <select class="select">
                                    <option>Select</option>
                                    <option>Yes</option>
                                    <option>Nos</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Employment spouse</label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">No. of children</label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Personal -->

    <!-- Edit Emergency Contact -->
    <div class="modal fade" id="edit_emergency">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Emergency Contact Details</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="border-bottom mb-3 ">
                        <div class="row">
                            <h5 class="mb-3">Secondary Contact Details</h5>
                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Name <span class="text-danger">*</span></label>
                                    <input type="text" class="form-control">
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Relationship </label>
                                    <input type="text" class="form-control">
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Phone No 1 <span class="text-danger">*</span></label>
                                    <input type="text" class="form-control">
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="mb-3">
                                    <label class="form-label">Phone No 2 </label>
                                    <input type="text" class="form-control">
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <h5 class="mb-3">Secondary Contact Details</h5>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Name <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Relationship </label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Phone No 1 <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Phone No 2 </label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Emergency Contact -->
    <!-- Edit Bank -->
    <div class="modal fade" id="edit_bank">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Bank Details</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Bank Details <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Bank account No </label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">IFSC Code</label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Branch Address</label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Bank -->
    <!-- Add Family -->
    <div class="modal fade" id="edit_familyinformation">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Family Information</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Name <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Relationship </label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Phone </label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Passport Expiry Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Family 

            <!-- Add Education -->
    <div class="modal fade" id="edit_education">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Education Information</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Institution Name <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Course <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Start Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">End Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Education -->
    <!-- Add Experience -->
    <div class="modal fade" id="edit_experience">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Company Information</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Previous Company Name <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Designation <span class="text-danger">*</span></label>
                                <input type="text" class="form-control">
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Start Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">End Date <span class="text-danger">*</span></label>
                                <div class="input-icon-end position-relative">
                                    <input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-check-label d-flex align-items-center mt-0">
                                    <input class="form-check-input mt-0 me-2" type="checkbox" checked="">
                                    <span class="text-dark">Check if you working present</span>
                                </label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <button type="submit" class="btn btn-primary">Save</button>
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Experience -->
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


    <!-- Add Bank Details Modal -->
    <div class="modal fade" id="addBankDetailsModal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Bank Details</h4>
                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">

                        <div class="col-md-12 mb-3">
                            <label class="form-label">Bank Name</label>
                            <asp:TextBox ID="txtBankName" runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-12 mb-3">
                            <label class="form-label">Bank Account No</label>
                            <asp:TextBox ID="txtAccountNumber" runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-12 mb-3">
                            <label class="form-label">IFSC Code</label>
                            <asp:TextBox ID="txtIFSCCode" runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-12 mb-3">
                            <label class="form-label">Branch Address</label>
                            <asp:TextBox ID="txtBranchName" runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-white border"
                        data-bs-dismiss="modal">
                        Cancel</button>
                    <asp:Button ID="btnSaveBankDetails" runat="server"
                        Text="Save"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveBankDetails_Click"
                        UseSubmitBehavior="false"
                        CausesValidation="false" />
                </div>

            </div>
        </div>
    </div>
    <!-- /Add Bank Details Modal -->

    <!-- Add Family Details Modal -->
    <div class="modal fade" id="add_family_details" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Add Family Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">

                    <div class="mb-3">
                        <label class="form-label">Name</label>
                        <asp:TextBox ID="txtFamilyName" runat="server"
                            CssClass="form-control" placeholder="Enter name" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Relationship</label>
                        <asp:TextBox ID="txtRelation" runat="server"
                            CssClass="form-control" placeholder="Enter relationship" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Date of Birth</label>
                        <asp:TextBox ID="txtFamilyDOB" runat="server"
                            TextMode="Date" CssClass="form-control" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Phone</label>
                        <asp:TextBox ID="txtFamilyPhone" runat="server"
                            CssClass="form-control" placeholder="Enter phone number" />
                    </div>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel</button>

                    <asp:Button ID="btnSaveFamilyDetails" runat="server"
                        Text="Save" CssClass="btn btn-primary"
                        OnClick="btnSaveFamilyDetails_Click"
                        UseSubmitBehavior="false"
                        CausesValidation="false" />
                </div>

            </div>
        </div>
    </div>
    <!-- Add Education Details Modal -->
<div class="modal fade" id="add_education_details" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">Add Education Details</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>

            <div class="modal-body">

                <div class="mb-3">
                    <label class="form-label">Education Type</label>
                    <asp:TextBox ID="txtEducationType" runat="server"
                        CssClass="form-control" placeholder="Enter education type" />
                </div>

                <div class="mb-3">
                    <label class="form-label">University Name</label>
                    <asp:TextBox ID="txtUniversityName" runat="server"
                        CssClass="form-control" placeholder="Enter university name" />
                </div>

                <div class="mb-3">
                    <label class="form-label">Start Date</label>
                    <asp:TextBox ID="txtStartDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label class="form-label">End Date</label>
                    <asp:TextBox ID="txtEndDate" runat="server"
                        TextMode="Date" CssClass="form-control" />
                </div>

            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-light"
                    data-bs-dismiss="modal">Cancel</button>

                <asp:Button ID="btnSaveEducationDetails" runat="server"
                    Text="Save" CssClass="btn btn-primary"
                    OnClick="btnSaveEducationDetails_Click"
                    UseSubmitBehavior="false"
                    CausesValidation="false" />
            </div>

        </div>
    </div>
</div>













</asp:Content>
