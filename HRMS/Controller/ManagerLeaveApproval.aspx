<%@ Page Title="View Leave Requests" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerLeaveApproval.aspx.cs" Inherits="HRMS.Controller.ManagerLeaveApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    View Leave Requests
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>
        .manager-leave .card {
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.04);
        }

        .manager-leave .leave-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            padding: 16px 20px;
            border-bottom: 1px solid #e5e7eb;
        }

        .manager-leave .leave-header h5 {
            margin: 0;
            font-size: 16px;
            font-weight: 600;
        }

        .manager-leave .filter-dropdown {
            width: auto;
            min-width: 115px;
            background-color: white;
            font-size: 14px;
            height: 40px;
        }

        .manager-leave .table-toolbar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 24px;
        }

        .manager-leave .entries-select {
            height: 28px;
            border: 1px solid #aaa;
            background: white;
            color: #444;
            border-radius: 2px;
        }

        .manager-leave .search-box {
            height: 33px;
            width: 165px;
            border: 1px solid #aaa;
            border-radius: 2px;
            padding: 5px 8px;
            background: white;
        }

        .manager-leave .leave-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
            font-size: 14px;
        }

        .manager-leave .leave-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 600;
            padding: 12px 16px;
            border: 1px solid #dedede;
            border-bottom: 1px solid #212529;
            white-space: nowrap;
        }

        .manager-leave .leave-table th a {
            color: #111827;
            text-decoration: none;
        }

        .manager-leave .leave-table td {
            padding: 10px 16px;
            border: 1px solid #dedede;
            vertical-align: middle;
        }

        .manager-leave .leave-table tr:hover td {
            background-color: #fafafa;
        }

        .manager-leave .leave-status {
            display: inline-block;
            color: white;
            border-radius: 3px;
            font-size: 11px;
            padding: 4px 7px;
            font-weight: 600;
            white-space: nowrap;
        }

        .manager-leave .status-approved {
            background-color: #03c95a;
        }

        .manager-leave .status-rejected {
            background-color: #e60000;
        }

        .manager-leave .btn-approve,
        .manager-leave .btn-reject {
            display: inline-block;
            border: none;
            color: white;
            border-radius: 4px;
            padding: 6px 9px;
            font-size: 12px;
            text-decoration: none;
        }

        .manager-leave .btn-approve {
            background-color: #03c95a;
        }

        .manager-leave .btn-reject {
            background-color: #e60000;
        }

        .manager-leave .btn-approve:hover {
            background-color: #02a94b;
            color: white;
        }

        .manager-leave .btn-reject:hover {
            background-color: #bf0000;
            color: white;
        }

        .manager-leave .action-buttons {
            display: flex;
            align-items: center;
            gap: 4px;
            white-space: nowrap;
        }

        .manager-leave .pagination-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-top: 18px;
        }

        .manager-leave .page-button {
            background: transparent;
            border: none;
            color: #646b72;
            padding: 8px 12px;
        }

        .manager-leave .page-button:disabled {
            color: #aaa;
            cursor: default;
        }

        .manager-leave .current-page {
            display: inline-block;
            border: 1px solid #aaa;
            background-color: #f7f7f7;
            padding: 8px 12px;
        }
    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="manager-leave">

                <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

                    <div class="my-auto mb-2">

                        <h2 class="mb-1">Leave Requests</h2>

                        <nav>
                            <ol class="breadcrumb mb-0">

                                <li class="breadcrumb-item">
                                    <a href="Manager.aspx">
                                        <i class="bi bi-house-door"></i>
                                    </a>
                                </li>

                                <li class="breadcrumb-item">
                                    Manager
                                </li>

                                <li class="breadcrumb-item active">
                                    View Leave Requests
                                </li>

                            </ol>
                        </nav>

                    </div>

                    <div class="d-flex align-items-center gap-3">

                        <div class="dropdown">

                            <button type="button"
                                class="btn btn-white dropdown-toggle"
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
                                        CausesValidation="false"
                                        OnClick="btnPrint_Click">

                                        <i class="bi bi-file-earmark-pdf me-2"></i>
                                        Export as PDF

                                    </asp:LinkButton>
                                </li>

                                <li>
                                    <asp:LinkButton
                                        ID="btnExport"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        CausesValidation="false"
                                        OnClick="btnExport_Click">

                                        <i class="bi bi-file-earmark-excel me-2"></i>
                                        Export for Excel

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

                    <div class="leave-header">

                        <h5>Leave List</h5>

                        <asp:DropDownList
                            ID="ddlType"
                            runat="server"
                            CssClass="form-select filter-dropdown"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="Filter_Changed"
                            aria-label="Leave Type">
                        </asp:DropDownList>

                        <asp:DropDownList
                            ID="ddlFilter"
                            runat="server"
                            CssClass="form-select filter-dropdown"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="Filter_Changed"
                            aria-label="Date Filter">

                            <asp:ListItem Value="">Filters</asp:ListItem>
                            <asp:ListItem Value="Last7Days">Last 7 Days</asp:ListItem>
                            <asp:ListItem Value="LastMonth">Last Month</asp:ListItem>
                            <asp:ListItem Value="Today">Today</asp:ListItem>
                            <asp:ListItem Value="ThisYear">This Year</asp:ListItem>
                            <asp:ListItem Value="Yesterday">Yesterday</asp:ListItem>

                        </asp:DropDownList>

                        <asp:DropDownList
                            ID="ddlSort"
                            runat="server"
                            CssClass="form-select filter-dropdown"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="Sort_Changed"
                            aria-label="Sort Order">

                            <asp:ListItem Value="ASC">Ascending</asp:ListItem>
                            <asp:ListItem Value="DESC">Descending</asp:ListItem>
                            <asp:ListItem Value="Recent">Recently Added</asp:ListItem>

                        </asp:DropDownList>

                    </div>

                    <div class="card-body">

                        <div class="table-toolbar">

                            <div class="d-flex align-items-center gap-1">

                                <span>Show</span>

                                <asp:DropDownList
                                    ID="ddlSizegvRequests"
                                    runat="server"
                                    CssClass="entries-select"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="PageSize_Changed"
                                    aria-label="Entries per page">

                                    <asp:ListItem Value="5">5</asp:ListItem>
                                    <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                    <asp:ListItem Value="25">25</asp:ListItem>
                                    <asp:ListItem Value="50">50</asp:ListItem>

                                </asp:DropDownList>

                                <span>entries</span>

                            </div>

                            <div class="d-flex align-items-center gap-1">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtSearch"
                                    Text="Search:">
                                </asp:Label>

                                <asp:TextBox
                                    ID="txtSearch"
                                    runat="server"
                                    CssClass="search-box"
                                    AutoPostBack="true"
                                    OnTextChanged="Search_Changed">
                                </asp:TextBox>

                            </div>

                        </div>

                        <div class="table-responsive">

                            <asp:GridView
                                ID="gvRequests"
                                runat="server"
                                CssClass="leave-table"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                DataKeyNames="LeaveRequestId"
                                AllowPaging="true"
                                PageSize="10"
                                AllowSorting="true"
                                ShowHeaderWhenEmpty="true"
                                UseAccessibleHeader="true"
                                EmptyDataText="No leave requests found."
                                OnSorting="Grid_Sorting"
                                OnRowCommand="gvRequests_RowCommand">

                                <PagerSettings Visible="false" />

                                <Columns>

                                    <asp:BoundField
                                        DataField="LeaveRequestId"
                                        HeaderText="Leave ID"
                                        SortExpression="LeaveRequestId" />

                                    <asp:BoundField
                                        DataField="LeaveType"
                                        HeaderText="Leave Type"
                                        SortExpression="LeaveType" />

                                    <asp:BoundField
                                        DataField="EmployeeName"
                                        HeaderText="Employees"
                                        SortExpression="EmployeeName" />

                                    <asp:BoundField
                                        DataField="ApprovedBy"
                                        HeaderText="Approved By"
                                        SortExpression="ApprovedBy" />

                                    <asp:BoundField
                                        DataField="StartDate"
                                        HeaderText="Start Date"
                                        DataFormatString="{0:M/d/yyyy}"
                                        SortExpression="StartDate" />

                                    <asp:BoundField
                                        DataField="EndDate"
                                        HeaderText="End Date"
                                        DataFormatString="{0:M/d/yyyy}"
                                        SortExpression="EndDate" />

                                    <asp:BoundField
                                        DataField="Reason"
                                        HeaderText="Reason"
                                        SortExpression="Reason" />

                                    <asp:BoundField
                                        DataField="NumberOfDays"
                                        HeaderText="No of Days"
                                        SortExpression="NumberOfDays" />

                                    <asp:TemplateField
                                        HeaderText="Status"
                                        SortExpression="Status">

                                        <ItemTemplate>

                                            <span class='<%# Convert.ToString(Eval("Status")) == "Approved" ? "leave-status status-approved" : "leave-status status-rejected" %>'>

                                                <i class="bi bi-circle-fill" style="font-size:6px;"></i>

                                                <%#: Eval("Status") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action">

                                        <ItemTemplate>

                                            <div class="action-buttons">

                                                <asp:LinkButton
                                                    ID="btnApprove"
                                                    runat="server"
                                                    Text="Approve"
                                                    CssClass="btn-approve"
                                                    CommandName="ApproveRecord"
                                                    CommandArgument='<%# Eval("LeaveRequestId") %>'
                                                    CausesValidation="false"
                                                    OnClientClick="return confirm('Approve this leave request?');">
                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    ID="btnReject"
                                                    runat="server"
                                                    Text="Reject"
                                                    CssClass="btn-reject"
                                                    CommandName="RejectRecord"
                                                    CommandArgument='<%# Eval("LeaveRequestId") %>'
                                                    CausesValidation="false"
                                                    OnClientClick="return confirm('Reject this leave request?');">
                                                </asp:LinkButton>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>

                        <div class="pagination-footer">

                            <asp:Label
                                ID="lblEntries"
                                runat="server"
                                CssClass="text-muted">
                            </asp:Label>

                            <div class="d-flex align-items-center">

                                <asp:Button
                                    ID="btnPrevious"
                                    runat="server"
                                    Text="Previous"
                                    CssClass="page-button"
                                    CausesValidation="false"
                                    OnClick="btnPrevious_Click" />

                                <asp:Label
                                    ID="lblPage"
                                    runat="server"
                                    CssClass="current-page">
                                </asp:Label>

                                <asp:Button
                                    ID="btnNext"
                                    runat="server"
                                    Text="Next"
                                    CssClass="page-button"
                                    CausesValidation="false"
                                    OnClick="btnNext_Click" />

                            </div>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
