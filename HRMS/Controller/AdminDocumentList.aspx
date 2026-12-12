<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDocumentList.aspx.cs" Inherits="HRMS.AdminDocumentList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
    <div class="content">

        <div class="mb-4">
            <h2>Uploaded Document List</h2>

            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item">
                        <a href="Admin.aspx">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">Documents</li>

                    <li class="breadcrumb-item active">
                        Uploaded Document List
                    </li>
                </ol>
            </nav>
        </div>

        <div class="card">

            <div class="card-header">
                <h5>Uploaded Document List</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                  <table id="tblDocuments" 
    class="table table-hover text-center datatable">
                        <thead class="table-secondary">
                            <tr>
                                <th>Document ID</th>
                                <th>Document Name</th>
                                <th>User ID</th>
                                <th>Action</th>
                            </tr>
                        </thead>

                        <tbody>

                            <asp:Repeater ID="rptDocuments" runat="server">

                                <ItemTemplate>

                                    <tr>
                                        <td>
                                            <%# Eval("AdminDocId") %>
                                        </td>

                                        <td>
                                            <%# Eval("DocName") %>
                                        </td>

                                        <td>
                                            <%# Eval("UserId") %>
                                        </td>

                                        <td>
                                            <asp:LinkButton ID="btnView"
    runat="server"
    CommandArgument='<%# Eval("AdminDocId") %>'
    OnClick="btnView_Click">

    <i class="ti ti-eye"></i>

</asp:LinkButton>

                                           <asp:LinkButton ID="btnDownload"
    runat="server"
    CommandArgument='<%# Eval("AdminDocId") %>'
    OnClick="btnDownload_Click">

    <i class="ti ti-download"></i>

</asp:LinkButton>

                                           <asp:LinkButton ID="btnDelete"
    runat="server"
    CommandArgument='<%# Eval("AdminDocId") %>'
    OnClick="btnDelete_Click"
    OnClientClick="return confirm('Are you sure you want to delete this document?');">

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



    <script>
$(document).ready(function () {

    $('#tblDocuments').DataTable({

        pageLength: 5,

        lengthMenu: [5, 10, 25, 50],

        language: {
            lengthMenu: "Row Per Page _MENU_ Entries",
            search: "Search:"
        },

        columnDefs: [
            { orderable: false, targets: 3 }
        ]

    });

});
</script>
</asp:Content>
