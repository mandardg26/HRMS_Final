<%@ Page Title="Transaction History" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminTransactionHistory.aspx.cs"
    Inherits="HRMS.Controller.AdminTransactionHistory" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder2"
    runat="server">

    Employee Salary Transaction History

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <link rel="stylesheet"
        href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .transaction-page .btn-orange {
            background-color: #f26522;
            border-color: #f26522;
            color: white;
        }

        .transaction-page .btn-orange:hover {
            background-color: #dc5419;
            border-color: #dc5419;
            color: white;
        }

        .transaction-page .transaction-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            padding: 16px 20px;
        }

        .transaction-page .transaction-filters {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .transaction-page .filter-select {
            width: auto;
            min-width: 100px;
            font-size: 14px;
        }

        .transaction-page .table-toolbar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
            padding: 12px 4px;
        }

        .transaction-page .entries-select {
            border: 1px solid #cccccc;
            border-radius: 3px;
            padding: 4px;
            width: 52px;
        }

        .transaction-page .search-input {
            width: 170px;
            height: 35px;
            border: 1px solid #cccccc;
            border-radius: 3px;
            padding: 6px 10px;
        }

        .transaction-page .transaction-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 0;
        }

        .transaction-page .transaction-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-size: 14px;
            font-weight: 600;
            padding: 12px 20px;
            border-bottom: 1px solid #212529;
            white-space: nowrap;
        }

        .transaction-page .transaction-table th a {
            color: #111827;
            text-decoration: none;
        }

        .transaction-page .transaction-table td {
            padding: 10px 20px;
            border-bottom: 1px solid #d5d5d5;
            vertical-align: middle;
            font-size: 14px;
            color: #6b7280;
            white-space: nowrap;
        }

        .transaction-page .table-even {
            background-color: #f5f5f5;
        }

        .transaction-page .table-odd {
            background-color: #ffffff;
        }

        .transaction-page .employee-photo {
            width: 35px;
            height: 35px;
            object-fit: cover;
            border-radius: 50%;
        }

        .transaction-page .default-avatar {
            font-size: 32px;
            color: #9ca3af;
        }

        .transaction-page .employee-name {
            font-weight: 600;
            font-size: 14px;
            color: #111827;
        }

        .transaction-page .employee-designation {
            font-size: 12px;
            color: #6b7280;
            margin-top: 3px;
        }

        .transaction-page .action-icon {
            color: #374151;
            font-size: 15px;
            margin-right: 10px;
            text-decoration: none;
        }

        .transaction-page .action-icon:hover {
            color: #f26522;
        }

        .transaction-page .delete-icon:hover {
            color: #dc3545;
        }

        .transaction-page .table-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            padding: 15px 5px;
            border-top: 1px solid #dddddd;
        }

        .transaction-page .pagination-button {
            background: white;
            color: #6b7280;
            border: none;
            padding: 7px 12px;
        }

        .transaction-page .pagination-button:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }

        .transaction-page .current-page {
            display: inline-block;
            padding: 8px 13px;
            border: 1px solid #cccccc;
            background-color: #f5f5f5;
            color: #374151;
        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="transaction-page">

                <div class="d-flex justify-content-between
                    align-items-center flex-wrap mb-3">

                    <div>

                        <h2 class="mb-1">
                            Transaction History
                        </h2>

                        <nav>

                            <ol class="breadcrumb mb-0">

                                <li class="breadcrumb-item">

                                    <a href="Admin.aspx">
                                        <i class="bi bi-house-door"></i>
                                    </a>

                                </li>

                                <li class="breadcrumb-item">
                                    HR
                                </li>

                                <li class="breadcrumb-item active">
                                    Employee Salary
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

                                    <asp:LinkButton ID="btnPrint"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnPrint_Click"
                                        CausesValidation="false">

                                        <i class="bi bi-file-earmark-pdf me-2"></i>
                                        Export as PDF

                                    </asp:LinkButton>

                                </li>

                                <li>

                                    <asp:LinkButton ID="btnExport"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnExport_Click"
                                        CausesValidation="false">

                                        <i class="bi bi-file-earmark-excel me-2"></i>
                                        Export as Excel (CSV)

                                    </asp:LinkButton>

                                </li>

                            </ul>

                        </div>

                        <button type="button"
                            class="btn btn-white"
                            data-bs-toggle="collapse"
                            data-bs-target="#historyFilters"
                            title="Show or hide filters">

                            <i class="bi bi-chevron-double-up"></i>

                        </button>

                    </div>

                </div>

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <asp:Panel ID="pnlHistory"
                    runat="server"
                    DefaultButton="btnSearch">

                    <div class="card">

                        <div class="card-header transaction-header">

                            <h5 class="mb-0">
                                Payslip List
                            </h5>

                            <div id="historyFilters"
                                class="collapse show">

                                <div class="transaction-filters">

                                    <asp:DropDownList ID="ddlMonth"
                                        runat="server"
                                        CssClass="form-select filter-select" />

                                    <asp:DropDownList ID="ddlYear"
                                        runat="server"
                                        CssClass="form-select filter-select" />

                                    <asp:DropDownList ID="ddlDepartment"
                                        runat="server"
                                        CssClass="form-select filter-select"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlDepartment_Changed" />

                                    <asp:DropDownList ID="ddlDesignation"
                                        runat="server"
                                        CssClass="form-select filter-select" />

                                    <asp:Button ID="btnSearch"
                                        runat="server"
                                        Text="Apply Filters"
                                        CssClass="btn btn-orange"
                                        OnClick="btnSearch_Click"
                                        CausesValidation="false" />

                                </div>

                            </div>

                        </div>

                        <div class="card-body p-0">

                            <div class="table-toolbar">

                                <div class="d-flex align-items-center gap-1">

                                    Show

                                    <asp:DropDownList
                                        ID="ddlSizegvPayslips"
                                        runat="server"
                                        CssClass="entries-select"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlSizegvPayslips_Changed">

                                        <asp:ListItem Value="5">5</asp:ListItem>

                                        <asp:ListItem Value="10"
                                            Selected="True">10</asp:ListItem>

                                        <asp:ListItem Value="25">25</asp:ListItem>

                                        <asp:ListItem Value="50">50</asp:ListItem>

                                        <asp:ListItem Value="100">100</asp:ListItem>

                                    </asp:DropDownList>

                                    entries per page

                                </div>

                                <div class="d-flex align-items-center gap-2">

                                    <asp:Button ID="btnReset"
                                        runat="server"
                                        Text="Reset"
                                        CssClass="btn btn-light btn-sm"
                                        OnClick="btnReset_Click"
                                        CausesValidation="false" />

                                    <label>
                                        Search:
                                    </label>

                                    <asp:TextBox ID="txtSearch"
                                        runat="server"
                                        CssClass="search-input"
                                        AutoPostBack="true"
                                        OnTextChanged="txtSearch_TextChanged"
                                        MaxLength="100" />

                                </div>

                            </div>

                            <div class="table-responsive">

                                <asp:GridView ID="gvPayslips"
                                    runat="server"
                                    CssClass="table transaction-table"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    EmptyDataText="No records found."
                                    DataKeyNames="PayslipId"
                                    AllowPaging="true"
                                    PageSize="10"
                                    AllowSorting="true"
                                    UseAccessibleHeader="true"
                                    OnSorting="Grid_Sorting"
                                    OnRowCommand="gvPayslips_RowCommand">

                                    <PagerSettings Visible="false" />

                                    <RowStyle CssClass="table-even" />

                                    <AlternatingRowStyle CssClass="table-odd" />

                                    <Columns>

                                        <asp:BoundField
                                            DataField="UserId"
                                            HeaderText="Emp ID"
                                            SortExpression="UserId" />

                                        <asp:TemplateField
                                            HeaderText="Employee"
                                            SortExpression="EmployeeName">

                                            <ItemTemplate>

                                                <div class="d-flex
                                                    align-items-center gap-2">

                                                    <asp:Image runat="server"
                                                        CssClass="employee-photo"
                                                        ImageUrl='<%# GetProfileUrl(Eval("ProfilePicture")) %>'
                                                        Visible='<%# GetProfileUrl(Eval("ProfilePicture")) != "" %>'
                                                        AlternateText="Employee" />

                                                    <asp:PlaceHolder
                                                        runat="server"
                                                        Visible='<%# GetProfileUrl(Eval("ProfilePicture")) == "" %>'>

                                                        <i class="bi bi-person-circle default-avatar"></i>

                                                    </asp:PlaceHolder>

                                                    <div>

                                                        <div class="employee-name">

                                                            <%#: Eval("EmployeeName") %>

                                                        </div>

                                                        <div class="employee-designation">

                                                            <%#: Eval("DesignationName") %>

                                                        </div>

                                                    </div>

                                                </div>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:BoundField
                                            DataField="Email"
                                            HeaderText="Email"
                                            SortExpression="Email" />

                                        <asp:BoundField
                                            DataField="PhoneNumber"
                                            HeaderText="Phone"
                                            SortExpression="PhoneNumber" />

                                        <asp:BoundField
                                            DataField="DepartmentName"
                                            HeaderText="Department"
                                            SortExpression="DepartmentName" />

                                        <asp:BoundField
                                            DataField="GeneratedOn"
                                            HeaderText="Generated On"
                                            DataFormatString="{0:dd/MM/yyyy}"
                                            SortExpression="GeneratedOn" />

                                        <asp:TemplateField
                                            HeaderText="Month / Year"
                                            SortExpression="Year">

                                            <ItemTemplate>

                                                <%#: Eval("Month") %> /
                                                <%#: Eval("Year") %>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Actions">

                                            <ItemTemplate>

                                                <asp:PlaceHolder runat="server"
                                                    Visible='<%# Convert.ToString(Eval("Status")) == "Generated" %>'>

                                                    <a href='<%# "AdminPayslipView.aspx?id=" + Eval("PayslipId") %>'
                                                        class="action-icon"
                                                        title="View Payslip">

                                                        <i class="bi bi-eye"></i>

                                                    </a>

                                                    <a href='<%# "AdminPayslipView.aspx?id=" + Eval("PayslipId") %>'
                                                        target="_blank"
                                                        rel="noopener"
                                                        class="action-icon"
                                                        title="Open Payslip to Save as PDF">

                                                        <i class="bi bi-download"></i>

                                                    </a>

                                                    <asp:LinkButton
                                                        runat="server"
                                                        CssClass="action-icon delete-icon"
                                                        CommandName="DeleteRecord"
                                                        CommandArgument='<%# Eval("PayslipId") %>'
                                                        CausesValidation="false"
                                                        ToolTip="Delete Payslip"
                                                        OnClientClick="return confirm('Are you sure you want to delete this payslip?');">

                                                        <i class="bi bi-trash"></i>

                                                    </asp:LinkButton>

                                                </asp:PlaceHolder>

                                                <asp:PlaceHolder runat="server"
                                                    Visible='<%# Convert.ToString(Eval("Status")) == "Legacy" %>'>

                                                    <span class="badge bg-light text-muted"
                                                        title="Original MVC payslip">

                                                        Legacy

                                                    </span>

                                                </asp:PlaceHolder>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>

                            </div>

                            <div class="table-footer">

                                <asp:Label ID="lblEntries"
                                    runat="server" />

                                <div class="d-flex align-items-center gap-1">

                                    <asp:Button ID="btnPrevious"
                                        runat="server"
                                        Text="Previous"
                                        CssClass="pagination-button"
                                        OnClick="btnPrevious_Click"
                                        CausesValidation="false" />

                                    <asp:Label ID="lblPageNumber"
                                        runat="server"
                                        CssClass="current-page"
                                        Text="1" />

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

                </asp:Panel>

            </div>

        </div>

    </div>

</asp:Content>