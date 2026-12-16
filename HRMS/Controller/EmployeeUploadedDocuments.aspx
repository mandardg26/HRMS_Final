<%@ Page Title="" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="EmployeeUploadedDocuments.aspx.cs"
    Inherits="HRMS.Controller.EmployeeUploadedDocuments" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <div class="mb-4">
                <h2>Employee Uploaded Documents</h2>

                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item">
                            <a href="Admin.aspx">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">Documents</li>

                        <li class="breadcrumb-item active">
                            Employee Uploaded Documents
                        </li>
                    </ol>
                </nav>
            </div>

            <div class="card">

                <div class="card-header">
                    <h5>Employee Document List</h5>
                </div>

                <div class="card-body">

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="text-danger">
                    </asp:Label>

                    <div class="table-responsive">

                        <table class="table datatable">

                            <thead>
                                <tr>
                                    <th>Document ID</th>
                                    <th>Employee Name</th>
                                    <th>Email</th>
                                    <th>Document Name</th>
                                    <th>Action</th>
                                </tr>
                            </thead>

                            <tbody>

                                <asp:Repeater ID="rptDocuments" runat="server">

                                    <ItemTemplate>

                                        <tr>
                                            <td><%#: Eval("id") %></td>

                                            <td><%#: Eval("EmployeeName") %></td>

                                            <td><%#: Eval("Email") %></td>

                                            <td><%#: Eval("FileName") %></td>

                                            <td>

                                                <asp:LinkButton ID="btnView"
                                                    runat="server"
                                                    CommandArgument='<%# Eval("id") %>'
                                                    OnClick="btnView_Click"
                                                    CausesValidation="false"
                                                    ToolTip="View">

                                                    <i class="ti ti-eye"></i>

                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnDownload"
                                                    runat="server"
                                                    CssClass="ms-3"
                                                    CommandArgument='<%# Eval("id") %>'
                                                    OnClick="btnDownload_Click"
                                                    CausesValidation="false"
                                                    ToolTip="Download">

                                                    <i class="ti ti-download"></i>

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

</asp:Content>
