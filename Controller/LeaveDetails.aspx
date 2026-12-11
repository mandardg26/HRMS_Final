<%@ Page Title="Department Leave Details" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="LeaveDetails.aspx.cs" Inherits="HRMS.Controller.LeaveDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Department Leave Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .department-leave-page .page-title {
            font-size: 24px;
            font-weight: 600;
            color: #202c4b;
        }

        .department-leave-page .page-breadcrumb {
            margin-bottom: 35px !important;
        }

        .department-leave-page .card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.04);
        }

        .department-leave-page .card-header {
            padding: 16px 20px;
            background: #ffffff;
            border-bottom: 1px solid #e5e7eb;
        }

        .department-leave-page .card-header h5 {
            font-size: 16px;
            font-weight: 600;
            color: #202c4b;
        }

        .department-leave-page .card-body {
            padding: 20px;
        }

        .leave-table-controls {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 16px;
        }

        .leave-table-controls label {
            font-size: 14px;
            font-weight: normal;
            color: #646b72;
            margin: 0;
        }

        .leave-page-size {
            height: 29px;
            padding: 2px 5px;
            border: 1px solid #aaaaaa;
            background-color: white;
            color: #646b72;
        }

        .leave-search {
            width: 165px;
            height: 32px;
            padding: 5px 8px;
            border: 1px solid #aaaaaa;
            border-radius: 2px;
            background: white;
            outline: none;
        }

        .department-leave-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
        }

        .department-leave-table th {
            padding: 12px 20px !important;
            background-color: #e5e7eb !important;
            border-bottom: 1px solid #202c4b !important;
            font-size: 14px;
            font-weight: 600;
            color: #202c4b;
            white-space: nowrap;
        }

        .department-leave-table th a {
            display: block;
            color: #202c4b;
            text-decoration: none;
        }

        .department-leave-table th a::after {
            content: "\2195";
            float: right;
            color: #b5b8bf;
            margin-left: 10px;
        }

        .department-leave-table td {
            padding: 12px 20px !important;
            font-size: 14px;
            font-weight: 400;
            color: #646b72;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
        }

        .department-leave-table tr:last-child td {
            border-bottom: 1px solid #aaaaaa;
        }

        .department-leave-table .badge {
            font-size: 11px;
            font-weight: 600;
            padding: 4px 7px;
            border-radius: 4px;
        }

        .department-leave-table .bg-success {
            background-color: #03c95a !important;
            color: #ffffff !important;
        }

        .department-leave-table .bg-danger {
            background-color: #e70d0d !important;
            color: #ffffff !important;
        }

        .status-dot {
            width: 5px;
            height: 5px;
            background-color: white;
            border-radius: 50%;
            display: inline-block;
            margin-right: 4px;
            vertical-align: middle;
        }

        .leave-table-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            padding-top: 16px;
            font-size: 14px;
            color: #646b72;
        }

        .leave-pagination {
            display: flex;
            align-items: center;
            gap: 16px;
        }

        .leave-pagination a {
            color: #646b72;
            text-decoration: none;
        }

        .leave-pagination a.aspNetDisabled {
            opacity: 0.5;
            pointer-events: none;
        }

        .leave-current-page {
            display: inline-block;
            min-width: 38px;
            padding: 8px 12px;
            border: 1px solid #aaaaaa;
            background-color: #f5f5f5;
            text-align: center;
        }

        .leave-export-button {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            color: #202c4b;
        }

    </style>

    <div class="department-leave-page">

        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb">

            <div class="my-auto mb-2">

                <h2 class="page-title mb-1">Leaves</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="UserMaster.aspx">
                                <i class="bi bi-house-door"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            Department Leave Allocation
                        </li>

                    </ol>
                </nav>

            </div>

            <div class="d-flex align-items-center gap-3 mb-2">

                <div class="dropdown">

                    <button type="button"
                        class="btn leave-export-button dropdown-toggle"
                        data-bs-toggle="dropdown">

                        <i class="bi bi-file-earmark-arrow-down me-1"></i>
                        Export

                    </button>

                    <ul class="dropdown-menu dropdown-menu-end">

                        <li>
                            <asp:LinkButton
                                ID="btnPrint"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnPrint_Click"
                                CausesValidation="false">

                                <i class="bi bi-file-earmark-pdf me-2"></i>
                                Print / Save as PDF

                            </asp:LinkButton>
                        </li>

                        <li>
                            <asp:LinkButton
                                ID="btnExport"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnExport_Click"
                                CausesValidation="false">

                                <i class="bi bi-file-earmark-excel me-2"></i>
                                Export CSV (Excel)

                            </asp:LinkButton>
                        </li>

                    </ul>

                </div>

                <div class="head-icons">

                    <a href="javascript:void(0);"
                        id="collapse-header"
                        title="Collapse">

                        <i class="bi bi-chevron-double-up"></i>

                    </a>

                </div>

            </div>

        </div>

        <asp:Label
            ID="lblMessage"
            runat="server"
            Visible="false">
        </asp:Label>

        <div class="card">

            <div class="card-header">

                <h5 class="mb-0">
                    Department Leave Details
                </h5>

            </div>

            <div class="card-body">

                <div class="leave-table-controls">

                    <div class="d-flex align-items-center gap-1">

                        <label for="ddlSizegvLeaves">Show</label>

                        <asp:DropDownList
                            ID="ddlSizegvLeaves"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="leave-page-size"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlSizegvLeaves_Changed">

                            <asp:ListItem Value="5">5</asp:ListItem>

                            <asp:ListItem Value="10" Selected="True">
                                10
                            </asp:ListItem>

                            <asp:ListItem Value="25">25</asp:ListItem>

                            <asp:ListItem Value="50">50</asp:ListItem>

                        </asp:DropDownList>

                        <label>entries</label>

                    </div>

                    <asp:Panel
                        ID="pnlSearch"
                        runat="server"
                        DefaultButton="btnSearch"
                        CssClass="d-flex align-items-center gap-1">

                        <label for="txtSearch">Search:</label>

                        <asp:TextBox
                            ID="txtSearch"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="leave-search"
                            MaxLength="100"
                            AutoPostBack="true"
                            OnTextChanged="btnSearch_Click">
                        </asp:TextBox>

                        <asp:Button
                            ID="btnSearch"
                            runat="server"
                            Text="Search"
                            Style="display:none;"
                            OnClick="btnSearch_Click"
                            CausesValidation="false" />

                    </asp:Panel>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvLeaves"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table department-leave-table"
                        GridLines="None"
                        AllowPaging="true"
                        PageSize="10"
                        AllowSorting="true"
                        OnSorting="Grid_Sorting"
                        UseAccessibleHeader="true"
                        ShowHeaderWhenEmpty="true"
                        EmptyDataText="No matching records found.">

                        <PagerSettings Visible="false" />

                        <Columns>

                            <asp:BoundField
                                DataField="DepartmentName"
                                HeaderText="Department Name"
                                SortExpression="DepartmentName" />

                            <asp:BoundField
                                DataField="LeaveType"
                                HeaderText="Leave Type"
                                SortExpression="LeaveType" />

                            <asp:BoundField
                                DataField="LeavesCount"
                                HeaderText="No. of Leaves"
                                SortExpression="LeavesCount" />

                            <asp:TemplateField
                                HeaderText="Status"
                                SortExpression="Status">

                                <ItemTemplate>

                                    <span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'>

                                        <span class="status-dot"></span>

                                        <%#: Eval("Status") %>

                                    </span>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

                <div class="leave-table-footer">

                    <asp:Label
                        ID="lblEntries"
                        runat="server"
                        Text="Showing 0 to 0 of 0 entries">
                    </asp:Label>

                    <div class="leave-pagination">

                        <asp:LinkButton
                            ID="btnPrevious"
                            runat="server"
                            Text="Previous"
                            OnClick="btnPrevious_Click"
                            CausesValidation="false">
                        </asp:LinkButton>

                        <asp:Label
                            ID="lblCurrentPage"
                            runat="server"
                            CssClass="leave-current-page"
                            Text="1">
                        </asp:Label>

                        <asp:LinkButton
                            ID="btnNext"
                            runat="server"
                            Text="Next"
                            OnClick="btnNext_Click"
                            CausesValidation="false">
                        </asp:LinkButton>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>