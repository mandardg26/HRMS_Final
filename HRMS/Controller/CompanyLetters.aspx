<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="CompanyLetters.aspx.cs" Inherits="HRMS.Controller.CompanyLetters" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <style type="text/css">
      .company-letter-page {
          padding-top: 80px;
      }

      .company-letter-page .page-header {
          display: flex;
          flex-direction: column;
          align-items: flex-start;
          margin-bottom: 40px;
      }

      .company-letter-page .breadcrumb {
          margin: 0;
          padding: 0;
      }

      .letter-table th {
          background-color: #e5e7eb;
          color: #000;
          text-align: center;
          padding: 15px;
      }

      .letter-table td {
          text-align: center;
          padding: 15px;
      }

      .letter-card {
          border: 1px solid #e5e7eb;
          border-radius: 6px;
          background-color: white;
      }

      .letter-card .card-body {
          padding: 25px;
      }

      .table-controls {
          display: flex;
          justify-content: space-between;
          align-items: center;
          flex-wrap: wrap;
          gap: 15px;
          margin-bottom: 15px;
      }

      .table-footer {
          display: flex;
          justify-content: space-between;
          align-items: center;
          margin-top: 20px;
      }

      .letter-table th {
    position: relative;
    padding-right: 30px;
    cursor: pointer;
}

.letter-table th::before {
    content: "▲";
    position: absolute;
    right: 15px;
    top: 30%;
    font-size: 10px;
    color: #bfc3c7;
}

.letter-table th::after {
    content: "▼";
    position: absolute;
    right: 15px;
    top: 50%;
    font-size: 10px;
    color: #bfc3c7;
}
  </style>
    <div class="page-wrapper company-letter-page">

        <!-- Page Heading -->
        <div class="page-header">

            <h2 class="fw-bold">Generated Letter List</h2>

            <nav>
                <ol class="breadcrumb">

                    <li class="breadcrumb-item">
                        <a href="UserMaster.aspx">
                            <i class="ti ti-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">
                        Employee
                    </li>

                    <li class="breadcrumb-item active">
                        Generated Letter List
                    </li>

                </ol>
            </nav>

        </div>

        <!-- Card -->
        <div class="card letter-card">

            <div class="card-header">
                <h5 class="mb-0 fw-bold">
                    Generated Letter List
                </h5>
            </div>

            <div class="card-body">

                <!-- Row Count and Search -->
                <div class="table-controls">

                    <div class="d-flex align-items-center gap-2">

                        <span>Row Per Page</span>

                        <asp:DropDownList
                            ID="ddlPageSize"
                            runat="server"
                            CssClass="form-select"
                            Width="75px">

                            <asp:ListItem>5</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>

                        </asp:DropDownList>

                        <span>Entries</span>

                    </div>

                    <div class="d-flex align-items-center gap-2">

                        <span>Search:</span>

                        <asp:TextBox
                            ID="txtSearch"
                            runat="server"
                            CssClass="form-control"
                            Width="200px">
                        </asp:TextBox>

                    </div>

                </div>

                <!-- Letter Table -->
                <div class="table-responsive">

                    <table class="table letter-table">

                        <thead>
                            <tr>
                                <th>Document ID</th>
                                <th>Document Name</th>
                                <th>Attachment</th>
                                <th>Action</th>
                            </tr>
                        </thead>

<tbody>
    <asp:Repeater ID="rptCompanyLetters" runat="server">
        <ItemTemplate>
            <tr>
                <td><%#: Eval("AdminDocId") %></td>

                <td><%#: Eval("DocName") %></td>

                <td>
                    <asp:LinkButton ID="btnDownload"
                        runat="server"
                        CommandArgument='<%# Eval("AdminDocId") %>'
                        OnClick="btnDownload_Click"
                        CausesValidation="false"
                        ToolTip="Download">

                        <i class="ti ti-download"></i>

                    </asp:LinkButton>
                </td>

                <td></td>
            </tr>
        </ItemTemplate>
    </asp:Repeater>
</tbody>
                    </table>

                </div>

                <!-- Table Footer -->
                <div class="table-footer">

                    <span class="text-muted">
                        Showing 0 to 0 of 0 entries
                    </span>

                    <div class="d-flex gap-4 text-muted">
                        <span>&laquo;</span>
                        <span>&lsaquo;</span>
                        <span>&rsaquo;</span>
                        <span>&raquo;</span>
                    </div>

                </div>

            </div>

        </div>

    </div>
</asp:Content>
