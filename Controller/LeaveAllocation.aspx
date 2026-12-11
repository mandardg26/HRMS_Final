<%@ Page Title="Department Leave Details" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="LeaveAllocation.aspx.cs" Inherits="HRMS.Controller.LeaveAllocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Department Leave Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .leave-page .page-title {
            font-size: 24px;
            font-weight: 600;
            color: #172b4d;
        }

        .leave-page .breadcrumb {
            font-size: 12px;
        }

        .leave-page .leave-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.04);
        }

        .leave-page .leave-card-header {
            padding: 18px 20px;
            border-bottom: 1px solid #e5e7eb;
            font-weight: 600;
            color: #172b4d;
        }

        .leave-page .leave-card-body {
            padding: 20px;
        }

        .leave-page .btn-orange {
            background-color: #f26522;
            border-color: #f26522;
            color: #ffffff;
        }

        .leave-page .btn-orange:hover {
            background-color: #db5518;
            color: #ffffff;
        }

        .leave-page .btn-white {
            background-color: #ffffff;
            border: 1px solid #e5e7eb;
            color: #172b4d;
        }

        .leave-page .table-toolbar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 15px;
            font-size: 13px;
        }

        .leave-page .entries-dropdown {
            padding: 3px 5px;
            border: 1px solid #bcbfc3;
            border-radius: 2px;
            background: #ffffff;
        }

        .leave-page .search-input {
            width: 165px;
            height: 32px;
            padding: 5px 8px;
            border: 1px solid #bcbfc3;
            border-radius: 2px;
        }

        .leave-page .leave-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
            font-size: 13px;
        }

        .leave-page .leave-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 600;
            padding: 12px 18px;
            border-bottom: 1px solid #111827;
            white-space: nowrap;
        }

        .leave-page .leave-table th a {
            color: #111827;
            text-decoration: none;
        }

        .leave-page .leave-table th a::after {
            content: "\2195";
            color: #b6bac1;
            margin-left: 8px;
        }

        .leave-page .leave-table td {
            padding: 12px 18px;
            color: #6b7280;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
        }

        .leave-page .leave-table tr:hover td {
            background-color: #f8f9fa;
        }

        .leave-page .status-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 4px 7px;
            border-radius: 3px;
            font-size: 10px;
            font-weight: 600;
            color: #ffffff;
        }

        .leave-page .status-active {
            background-color: #03c95a;
        }

        .leave-page .status-inactive {
            background-color: #e60000;
        }

        .leave-page .status-badge i {
            font-size: 7px;
        }

        .leave-page .action-icon {
            color: #344054;
            font-size: 14px;
            text-decoration: none;
            margin-right: 8px;
        }

        .leave-page .edit-icon:hover {
            color: #f26522;
        }

        .leave-page .delete-icon:hover {
            color: #e60000;
        }

        .leave-page .table-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            padding-top: 15px;
            font-size: 13px;
            color: #6b7280;
        }

        .leave-page .pagination-button {
            background: #ffffff;
            border: none;
            color: #6b7280;
            padding: 7px 12px;
        }

        .leave-page .pagination-button:disabled {
            color: #b3b3b3;
            cursor: default;
        }

        .leave-page .current-page {
            display: inline-block;
            padding: 7px 12px;
            border: 1px solid #bcbfc3;
            background-color: #f8f9fa;
        }

        .leave-page .search-button {
            height: 32px;
            border: 1px solid #bcbfc3;
            background: #ffffff;
            border-radius: 2px;
            color: #344054;
            padding: 4px 9px;
        }

    </style>

    <div class="page-wrapper">
        <div class="content">
            <div class="leave-page">

                <div class="d-flex align-items-center justify-content-between flex-wrap mb-4">

                    <div>
                        <h2 class="page-title mb-1">Leaves</h2>

                        <nav>
                            <ol class="breadcrumb mb-0">

                                <li class="breadcrumb-item">
                                    <a href="Manager.aspx">
                                        <i class="bi bi-house-door"></i>
                                    </a>
                                </li>

                                <li class="breadcrumb-item">Manager</li>

                                <li class="breadcrumb-item active">
                                    Department Leave Allocation
                                </li>

                            </ol>
                        </nav>
                    </div>

                    <div class="d-flex align-items-center gap-2">

                        <div class="dropdown">

                            <button type="button"
                                class="btn btn-white dropdown-toggle"
                                data-bs-toggle="dropdown">

                                <i class="bi bi-file-earmark-arrow-down me-1"></i>
                                Export

                            </button>

                            <ul class="dropdown-menu dropdown-menu-end">

                                <li>
                                    <asp:LinkButton ID="btnExport"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnExport_Click"
                                        CausesValidation="false">

                                        <i class="bi bi-file-earmark-excel me-2"></i>
                                        Export Excel (CSV)

                                    </asp:LinkButton>
                                </li>

                                <li>
                                    <asp:LinkButton ID="btnPrint"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnPrint_Click"
                                        CausesValidation="false">

                                        <i class="bi bi-file-earmark-pdf me-2"></i>
                                        Export PDF

                                    </asp:LinkButton>
                                </li>

                            </ul>

                        </div>

                        <button type="button"
                            class="btn btn-white"
                            data-bs-toggle="collapse"
                            data-bs-target="#leaveDetailsCard"
                            aria-label="Collapse or expand leave details"
                            aria-controls="leaveDetailsCard"
                            aria-expanded="true">

                            <i class="bi bi-chevron-double-up"></i>

                        </button>

                    </div>

                </div>

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false">
                </asp:Label>

                <asp:Panel ID="pnlEdit"
                    runat="server"
                    Visible="false"
                    CssClass="leave-card mb-4">

                    <div class="leave-card-header">
                        Edit Department Leave
                    </div>

                    <div class="leave-card-body">

                        <asp:HiddenField ID="hfId" runat="server" />

                        <div class="row">

                            <div class="col-md-4 mb-3">

                                <label class="form-label">
                                    No. of Leaves
                                </label>

                                <asp:TextBox ID="txtCount"
                                    runat="server"
                                    TextMode="Number"
                                    min="0"
                                    CssClass="form-control">
                                </asp:TextBox>

                            </div>

                            <div class="col-md-4 mb-3">

                                <label class="form-label">
                                    Status
                                </label>

                                <asp:DropDownList ID="ddlStatus"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Value="Active">Active</asp:ListItem>
                                    <asp:ListItem Value="Inactive">Inactive</asp:ListItem>

                                </asp:DropDownList>

                            </div>

                        </div>

                        <asp:Button ID="btnSave"
                            runat="server"
                            Text="Save Changes"
                            CssClass="btn btn-orange"
                            OnClick="btnSave_Click"
                            CausesValidation="false" />

                        <asp:Button ID="btnCancel"
                            runat="server"
                            Text="Cancel"
                            CssClass="btn btn-white"
                            OnClick="btnCancel_Click"
                            CausesValidation="false" />

                    </div>

                </asp:Panel>

                <div id="leaveDetailsCard" class="collapse show">

                    <div class="leave-card">

                        <div class="leave-card-header">
                            Department Leave Details
                        </div>

                        <div class="leave-card-body">

                            <div class="table-toolbar">

                                <div class="d-flex align-items-center gap-1">

                                    <span>Show</span>

                                    <asp:DropDownList ID="ddlSizegvLeaves"
                                        runat="server"
                                        CssClass="entries-dropdown"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlSizegvLeaves_Changed">

                                        <asp:ListItem Value="5">5</asp:ListItem>
                                        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                        <asp:ListItem Value="25">25</asp:ListItem>
                                        <asp:ListItem Value="50">50</asp:ListItem>

                                    </asp:DropDownList>

                                    <span>entries</span>

                                </div>

                                <asp:Panel ID="pnlSearch"
                                    runat="server"
                                    DefaultButton="btnSearch"
                                    CssClass="d-flex align-items-center gap-1">

                                    <span>Search:</span>

                                    <asp:TextBox ID="txtSearch"
                                        runat="server"
                                        CssClass="search-input"
                                        MaxLength="100">
                                    </asp:TextBox>

                                    <asp:Button ID="btnSearch"
                                        runat="server"
                                        Text="Search"
                                        CssClass="search-button"
                                        OnClick="btnSearch_Click"
                                        CausesValidation="false" />

                                    <asp:Button ID="btnReset"
                                        runat="server"
                                        Text="Reset"
                                        CssClass="search-button"
                                        OnClick="btnReset_Click"
                                        CausesValidation="false" />

                                </asp:Panel>

                            </div>

                            <div class="table-responsive">

                                <asp:GridView ID="gvLeaves"
                                    runat="server"
                                    CssClass="leave-table"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    DataKeyNames="DepartmentLeavesId"
                                    AllowPaging="true"
                                    PageSize="10"
                                    AllowSorting="true"
                                    OnSorting="Grid_Sorting"
                                    OnRowCommand="gvLeaves_RowCommand"
                                    ShowHeaderWhenEmpty="true"
                                    EmptyDataText="No department leave records available.">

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

                                                <span class='<%# Convert.ToString(Eval("Status")) == "Active" ? "status-badge status-active" : "status-badge status-inactive" %>'>

                                                    <i class="bi bi-circle-fill"></i>

                                                    <%#: Eval("Status") %>

                                                </span>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action">

                                            <ItemTemplate>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CommandName="EditRecord"
                                                    CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                                    CssClass="action-icon edit-icon"
                                                    ToolTip="Edit"
                                                    CausesValidation="false">

                                                    <i class="bi bi-pencil-square"></i>

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CommandName="DeleteRecord"
                                                    CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                                    CssClass="action-icon delete-icon"
                                                    ToolTip="Delete"
                                                    CausesValidation="false"
                                                    OnClientClick="return confirm('Are you sure you want to delete this leave allocation?');">

                                                    <i class="bi bi-trash"></i>

                                                </asp:LinkButton>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>

                            </div>

                            <div class="table-footer">

                                <asp:Label ID="lblEntries"
                                    runat="server">
                                </asp:Label>

                                <div class="d-flex align-items-center">

                                    <asp:Button ID="btnPrevious"
                                        runat="server"
                                        Text="Previous"
                                        CssClass="pagination-button"
                                        OnClick="btnPrevious_Click"
                                        CausesValidation="false" />

                                    <asp:Label ID="lblPage"
                                        runat="server"
                                        CssClass="current-page"
                                        Text="1">
                                    </asp:Label>

                                    <asp:Button ID="btnNext"
                                        runat="server"
                                        Text="Next"
                                        CssClass="pagination-button"
                                        OnClick="btnNext_Click"
                                        CausesValidation="false" />

                                </div>

                            </div>

                        </div>

                    </div>

                </div>

            </div>
        </div>
    </div>

</asp:Content>
