<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDocumentNameList.aspx.cs" Inherits="HRMS.Controller.AdminDocumentNameList" %>
<asp:Content ID="Content1" 
    ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2" 
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <!-- Page Header -->
            <div class="d-md-flex d-block align-items-center 
                justify-content-between page-breadcrumb mb-3">

                <div class="my-auto mb-2">

                    <h2 class="mb-1">Admin Document Name List</h2>

                    <nav>
                        <ol class="breadcrumb mb-0">

                            <li class="breadcrumb-item">
                                <a href="Admin.aspx">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>

                            <li class="breadcrumb-item">
                                Admin
                            </li>

                            <li class="breadcrumb-item active">
                                Admin Document Name List
                            </li>

                        </ol>
                    </nav>

                </div>

                <!-- Add Document Button -->
                <div class="mb-2">

                    <a href="AddAdminDocumentName.aspx"
                        class="btn btn-primary">

                        <i class="ti ti-circle-plus me-2"></i>
                        Add Document

                    </a>

                </div>

            </div>

            <!-- Card -->
            <div class="card">

                <div class="card-header">
                    <h5>Admin Document Name List</h5>
                </div>

                <div class="card-body">

                    <div class="table-responsive">

                        <table class="table datatable text-center">

                            <thead class="table-light">

                                <tr>
                                    <th>Document ID</th>
                                    <th>Document Name</th>
                                    <th>Action</th>
                                </tr>

                            </thead>

                            <tbody>

                                <asp:Repeater ID="rptDocNames"
                                    runat="server">

                                    <ItemTemplate>

                                        <tr>

                                            <td>
                                                <%#: Eval("Id") %>
                                            </td>

                                            <td>
                                                <%#: Eval("DocName") %>
                                            </td>

                                            <td>

                                                <!-- Edit -->
                                                <asp:LinkButton
                                                    ID="btnEdit"
                                                    runat="server"
                                                    CssClass="text-dark me-2"
                                                    CommandArgument='<%# Eval("Id") %>'
                                                    OnClick="btnEdit_Click">

                                                    <i class="ti ti-edit"></i>

                                                </asp:LinkButton>

                                                <!-- Delete -->
                                                <asp:LinkButton
                                                    ID="btnDelete"
                                                    runat="server"
                                                    CssClass="text-dark"
                                                    CommandArgument='<%# Eval("Id") %>'
                                                    OnClick="btnDelete_Click"
                                                    OnClientClick="return confirm('Are you sure you want to delete this document name?');">

                                                    <i class="ti ti-trash"></i>

                                                </asp:LinkButton>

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
    </div>

    <!-- Edit Document Name Modal -->
<div class="modal fade" id="edit_document">

    <div class="modal-dialog modal-dialog-centered">

        <div class="modal-content">

            <div class="modal-header">

                <h4 class="modal-title">Edit Document Name</h4>

                <button type="button" class="btn-close"
                    data-bs-dismiss="modal">
                </button>

            </div>

            <div class="modal-body">

                <asp:HiddenField ID="hfDocId" runat="server" />

                <div class="mb-3">

                    <label class="form-label">Document Name</label>

                    <asp:TextBox ID="txtEditDocName"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>

                <asp:Label ID="lblEditMessage"
                    runat="server" ForeColor="Red">
                </asp:Label>

            </div>

            <div class="modal-footer">

                <button type="button"
                    class="btn btn-light"
                    data-bs-dismiss="modal">
                    Cancel
                </button>

                <asp:Button ID="btnUpdate"
                    runat="server"
                    Text="Update"
                    CssClass="btn btn-primary"
                    OnClick="btnUpdate_Click" />

            </div>

        </div>

    </div>

</div>
</asp:Content>