<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="FetchOrg.aspx.cs" Inherits="HRMS.Controller.FetchOrg" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">


            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

                <div class="my-auto mb-2">
                    <h2 class="mb-1">Organizations List</h2>

                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="index.html">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>
                            <li class="breadcrumb-item">Organizations</li>
                            <li class="breadcrumb-item active">Organizations List
                            </li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="mb-2">
                        <a href="#" data-bs-toggle="modal" data-bs-target="#add_organization"
                            class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-circle-plus me-2"></i>
                            Add Organizations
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

            <!-- Organizations Table -->
            <div class="card">

                <div class="card-header d-flex align-items-center justify-content-between">
                    <h5 class="mb-0">Organizations List</h5>
                </div>

                <div class="card-body">

                    <div class="table-responsive">

                        <table id="OrgTable" class="table table-bordered">
                            <asp:Repeater ID="Repeater1" runat="server">

                                <HeaderTemplate>
                                    <thead class="thead-light">
                                        <tr>
                                            <th>OrganizationName</th>
                                            <th>OrganizationAddress</th>
                                            <th>OrganizationPhone</th>
                                            <th>OrganizationEmail</th>
                                            <th>OrganizationLogo</th>
                                            <th>Actions</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                </HeaderTemplate>

                                <ItemTemplate>
                                    <tr>

                                        <td>
                                            <%# Eval("OrganizationName") %>
                                        </td>

                                        <td>
                                            <%# Eval("OrganizationAddress") %>
                                        </td>

                                        <td>
                                            <%# Eval("OrganizationPhone") %>
                                        </td>

                                        <td>
                                            <%# Eval("OrganizationEmail") %>
                                        </td>

                                        <td>
                                            <asp:Image
                                                ID="imgOrganization"
                                                runat="server"
                                                ImageUrl='<%# Eval("OrganizationLogo") %>'
                                                Width="100px"
                                                Height="45px"
                                                Style="object-fit: contain;" />
                                        </td>

                                        <td>
                                            <div class="action-icon d-inline-flex">

                                                <%--  <asp:LinkButton
                                                    ID="btnDelete"
                                                    runat="server"
                                                    CommandArgument='<%# Eval("OrganizationId") %>'
                                                    OnClick="btnDelete_Click"
                                                    OnClientClick="return confirm('Are you sure you want to delete this organization?');"
                                                    CssClass="me-2">
                                                    <i class="ti ti-trash"></i>
                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    ID="btnEdit"
                                                    runat="server"
                                                    CommandArgument='<%# Eval("OrganizationId") %>'
                                                    OnClick="btnEdit_Click">
                                                    <i class="ti ti-edit"></i>
                                                </asp:LinkButton>--%>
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

        </div>

        <div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
            <p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
            <p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
        </div>

    </div>


    <!-- Add Organization Modal -->
    <div class="modal fade" id="add_organization" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-xl">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Add Organization</h4>
                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">
                    <div class="row">

                        <!-- Left Column -->
                        <div class="col-md-6">

                            <div class="mb-3">
                                <label class="form-label">Organization Name</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtOrganizationName" runat="server"
                                        CssClass="form-control" required="required" />
                                    <span class="input-group-text">
                                        <i class="ti ti-user"></i>
                                    </span>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Organization Contact</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtOrganizationPhone" runat="server"
                                        CssClass="form-control" required="required" />
                                    <span class="input-group-text">
                                        <i class="ti ti-phone"></i>
                                    </span>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Organization Address</label>
                                <asp:TextBox ID="txtOrganizationAddress" runat="server"
                                    CssClass="form-control" TextMode="MultiLine"
                                    Rows="3" required="required" />
                            </div>

                        </div>

                        <!-- Right Column -->
                        <div class="col-md-6">

                            <div class="mb-3">
                                <label class="form-label">Organization Email</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtOrganizationEmail" runat="server"
                                        CssClass="form-control" TextMode="Email"
                                        required="required" />
                                    <span class="input-group-text">
                                        <i class="ti ti-mail"></i>
                                    </span>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Organization Logo (PNG/JPG only)</label>
                                <asp:FileUpload ID="fuOrganizationLogo" runat="server"
                                    CssClass="form-control"
                                    accept=".png,.jpg,.jpeg" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Organization Description</label>
                                <asp:TextBox ID="txtOrganizationDescription" runat="server"
                                    CssClass="form-control" TextMode="MultiLine"
                                    Rows="3" required="required" />
                            </div>

                        </div>
                    </div>
                </div>

                <div class="modal-footer justify-content-start">
                    <asp:Button ID="btnAddOrganization" runat="server"
                        Text="Add"
                        CssClass="btn btn-primary"
                        OnClick="btnAddOrganization_Click" />

                    <button type="button" class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Cancel
               
                    </button>
                </div>

            </div>
        </div>
    </div>
    <!-- /Add Organization Modal -->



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
                <form action="departments.html">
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
                </form>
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
