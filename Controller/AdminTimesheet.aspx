
<%@ Page Title="Admin Timesheet Management" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminTimesheet.aspx.cs" Inherits="HRMS.Controller.AdminTimesheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    Admin Timesheet Management

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>

        .timesheet-page {
            padding: 24px;
        }

        .timesheet-page .page-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 16px;
        }

        .timesheet-page .page-heading h2 {
            font-weight: 600;
            color: #111827;
            margin-bottom: 0;
        }

        .timesheet-page .action-buttons {
            display: flex;
            gap: 10px;
            margin-bottom: 16px;
        }

        .timesheet-page .btn-approve {
            background-color: #03c95a;
            border: 1px solid #03c95a;
            color: white;
            font-weight: 500;
            padding: 10px 15px;
        }

        .timesheet-page .btn-approve:hover {
            background-color: #02ad4e;
            color: white;
        }

        .timesheet-page .btn-reject {
            background-color: #e70d0d;
            border: 1px solid #e70d0d;
            color: white;
            font-weight: 500;
            padding: 10px 15px;
        }

        .timesheet-page .btn-reject:hover {
            background-color: #c90b0b;
            color: white;
        }

        .timesheet-page .card {
            background-color: white;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-shadow: 0 2px 3px rgba(0,0,0,0.06);
        }

        .timesheet-page .card-header {
            background-color: white;
            padding: 35px 20px;
            border-bottom: 1px solid #ddd;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
        }

        .timesheet-page .card-body {
            padding: 16px;
        }

        .timesheet-page .filter-controls {
            display: flex;
            align-items: center;
            gap: 16px;
            flex-wrap: wrap;
        }

        .timesheet-page .search-input {
            width: 175px;
            height: 36px;
            border: 1px solid #ddd;
            border-radius: 4px;
            padding: 6px 10px;
            background-color: white;
        }

        .timesheet-page .status-filter {
            width: 132px;
            height: 36px;
            border: 1px solid #ddd;
            border-radius: 4px;
            padding: 6px 10px;
            background-color: white;
        }

        .timesheet-page .project-filter {
            width: 110px;
            height: 36px;
            border: 1px solid #ddd;
            border-radius: 4px;
            padding: 6px 10px;
            background-color: white;
        }

        .timesheet-page .entries-control {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 16px;
        }

        .timesheet-page .entries-select {
            width: 65px;
            height: 40px;
            border: 1px solid #ddd;
            border-radius: 4px;
            background-color: white;
            padding: 5px 10px;
        }

        .timesheet-page .timesheet-table {
            width: 100%;
            margin-bottom: 0;
        }

        .timesheet-page .timesheet-table th {
            background-color: #e5e7eb !important;
            color: #111827;
            font-weight: 600;
            padding: 10px 18px;
            border-bottom: 1px solid #333;
            white-space: nowrap;
        }

        .timesheet-page .timesheet-table th a {
            color: #111827;
            text-decoration: none;
        }

        .timesheet-page .timesheet-table td {
            padding: 7px 18px;
            vertical-align: middle;
            border-bottom: 1px solid #e5e5e5;
        }

        .timesheet-page .timesheet-table th:nth-child(1) {
            width: 8%;
        }

        .timesheet-page .timesheet-table th:nth-child(2) {
            width: 24%;
        }

        .timesheet-page .timesheet-table th:nth-child(3) {
            width: 17%;
        }

        .timesheet-page .timesheet-table th:nth-child(4) {
            width: 17%;
        }

        .timesheet-page .timesheet-table th:nth-child(5) {
            width: 20%;
        }

        .timesheet-page .employee-info {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .timesheet-page .employee-name {
            font-weight: 500;
            color: #111827;
        }

        .timesheet-page .status-badge {
            display: inline-block;
            padding: 3px 6px;
            border-radius: 3px;
            font-size: 11px;
            font-weight: 600;
            color: white;
        }

        .timesheet-page .status-approved {
            background-color: #03c95a;
        }

        .timesheet-page .status-rejected {
            background-color: #e70d0d;
        }

        .timesheet-page .status-pending {
            background-color: #F26522;
        }

        .timesheet-page .status-draft {
            background-color: #6c757d;
        }

        .timesheet-page input[type="checkbox"] {
            accent-color: #F26522;
            cursor: pointer;
        }

        .timesheet-page .hrms-pager td {
            border: none;
            background-color: white;
            padding: 16px 0;
        }

        .timesheet-page .hrms-pager table {
            margin-left: auto;
            border-collapse: collapse;
        }

        .timesheet-page .hrms-pager table td {
            padding: 0;
        }

        .timesheet-page .hrms-pager a,
        .timesheet-page .hrms-pager span {
            display: inline-block;
            padding: 8px 12px;
            border: 1px solid #e5e5e5;
            text-decoration: none;
            color: #646b72;
        }

        .timesheet-page .hrms-pager span {
            background-color: #F26522;
            border-color: #F26522;
            color: white;
        }

        .timesheet-page .hrms-pager a:hover {
            background-color: #fff1e8;
            color: #F26522;
        }

        @media (max-width: 767px) {

            .timesheet-page {
                padding: 10px;
            }

            .timesheet-page .filter-controls {
                width: 100%;
            }

            .timesheet-page .search-input,
            .timesheet-page .status-filter,
            .timesheet-page .project-filter {
                width: 100%;
            }

        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="timesheet-page">

                <div class="page-heading">

                    <h2>Admin Timesheet Management</h2>

                    <div class="dropdown">

                        <button type="button"
                            class="btn btn-white dropdown-toggle"
                            data-bs-toggle="dropdown"
                            aria-expanded="false">

                            <i class="bi bi-file-earmark-arrow-down me-1"></i>
                            Export

                        </button>

                        <ul class="dropdown-menu dropdown-menu-end">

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

                        </ul>

                    </div>

                </div>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    Visible="false">
                </asp:Label>

                <div class="action-buttons">

                    <asp:Button
                        ID="btnApprove"
                        runat="server"
                        Text="Approve Selected"
                        CssClass="btn btn-approve"
                        OnClick="btnApprove_Click"
                        CausesValidation="false" />

                    <asp:Button
                        ID="btnReject"
                        runat="server"
                        Text="Reject Selected"
                        CssClass="btn btn-reject"
                        OnClick="btnReject_Click"
                        CausesValidation="false"
                        OnClientClick="return confirm('Are you sure you want to reject selected timesheets?');" />

                </div>

                <div class="card">

                    <div class="card-header">

                        <h5 class="mb-0">Timesheet</h5>

                        <div class="filter-controls">

                            <asp:TextBox
                                ID="txtSearch"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="search-input"
                                placeholder="Search by Project Name"
                                oninput="searchTimesheets()">
                            </asp:TextBox>

                            <asp:DropDownList
                                ID="ddlStatus"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="status-filter"
                                onchange="applyFilters()">

                                <asp:ListItem Value="">All Status</asp:ListItem>
                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                <asp:ListItem Value="Pending Approval">Pending Approval</asp:ListItem>
                                <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                <asp:ListItem Value="Rejected">Rejected</asp:ListItem>

                            </asp:DropDownList>

                            <asp:DropDownList
                                ID="ddlProject"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="project-filter"
                                onchange="applyFilters()">
                            </asp:DropDownList>

                            <asp:DropDownList
                                ID="ddlPeriod"
                                runat="server"
                                Visible="false">

                                <asp:ListItem Value="All">All</asp:ListItem>
                                <asp:ListItem Value="Weekly">Weekly</asp:ListItem>
                                <asp:ListItem Value="Monthly">Monthly</asp:ListItem>

                            </asp:DropDownList>

                            <asp:Button
                                ID="btnSearch"
                                ClientIDMode="Static"
                                runat="server"
                                Text="Filter"
                                Style="display:none;"
                                OnClick="btnSearch_Click"
                                CausesValidation="false" />

                            <asp:Button
                                ID="btnReset"
                                runat="server"
                                Text="Reset"
                                Visible="false"
                                OnClick="btnReset_Click"
                                CausesValidation="false" />

                        </div>

                    </div>

                    <div class="card-body">

                        <div class="entries-control">

                            <span>Show</span>

                            <asp:DropDownList
                                ID="ddlSizegvTimesheets"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="entries-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSizegvTimesheets_Changed">

                                <asp:ListItem Value="5" Selected="True">5</asp:ListItem>
                                <asp:ListItem Value="10">10</asp:ListItem>
                                <asp:ListItem Value="25">25</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>

                            </asp:DropDownList>

                            <span>entries</span>

                        </div>

                        <div class="table-responsive">

                            <asp:GridView
                                ID="gvTimesheets"
                                runat="server"
                                CssClass="table timesheet-table"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                EmptyDataText="No records found."
                                ShowHeaderWhenEmpty="true"
                                UseAccessibleHeader="true"
                                DataKeyNames="TimesheetId"
                                AllowPaging="true"
                                PageSize="5"
                                AllowSorting="true"
                                OnPageIndexChanging="Grid_PageIndexChanging"
                                OnSorting="Grid_Sorting">

                                <PagerStyle
                                    CssClass="hrms-pager"
                                    HorizontalAlign="Right" />

                                <PagerSettings
                                    Mode="NumericFirstLast"
                                    FirstPageText="&#171;"
                                    LastPageText="&#187;" />

                                <Columns>

                                    <asp:TemplateField>

                                        <HeaderTemplate>

                                            <input type="checkbox"
                                                id="chkAll"
                                                aria-label="Select all timesheets"
                                                onclick="hrmsSelectAll(this)" />

                                        </HeaderTemplate>

                                        <ItemTemplate>

                                            <asp:CheckBox
                                                ID="chkSelect"
                                                runat="server" />

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField
                                        HeaderText="Employee"
                                        SortExpression="EmployeeName">

                                        <ItemTemplate>

                                            <div class="employee-info">

                                                <i class="bi bi-person-circle"
                                                    style="font-size:30px; color:#adb5bd;">
                                                </i>

                                                <span class="employee-name">

                                                    <%#: Eval("EmployeeName") %>

                                                </span>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="CreatedAt"
                                        HeaderText="Created At"
                                        SortExpression="CreatedAt"
                                        DataFormatString="{0:M/d/yyyy}"
                                        HtmlEncode="true" />

                                    <asp:BoundField
                                        DataField="ProjectName"
                                        HeaderText="Project"
                                        SortExpression="ProjectName"
                                        HtmlEncode="true" />

                                    <asp:BoundField
                                        DataField="WorkHours"
                                        HeaderText="Worked Hours"
                                        SortExpression="WorkHours"
                                        HtmlEncode="true" />

                                    <asp:TemplateField
                                        HeaderText="Status"
                                        SortExpression="Status">

                                        <ItemTemplate>

                                            <span class='<%# "status-badge " + (Convert.ToString(Eval("Status")) == "Approved" ? "status-approved" : Convert.ToString(Eval("Status")) == "Rejected" ? "status-rejected" : Convert.ToString(Eval("Status")) == "Draft" ? "status-draft" : "status-pending") %>'>

                                                <%#: Eval("Status") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

    <script>

var searchTimer;

function hrmsSelectAll(source) {

    var table = source.closest("table");

    var boxes = table.querySelectorAll(
        'input[type="checkbox"]'
    );

    for (var i = 0; i < boxes.length; i++) {

        boxes[i].checked = source.checked;

    }

}


function applyFilters() {

    clearTimeout(searchTimer);

    document.getElementById("btnSearch").click();

}


function searchTimesheets() {

    clearTimeout(searchTimer);

    searchTimer = setTimeout(function () {

        applyFilters();

    }, 800);

}


document.addEventListener("DOMContentLoaded", function () {

    var project = document.getElementById("ddlProject");

    if (project && project.options.length > 0) {

        project.options[0].text = "Projects";

    }

    var form = document.getElementById("btnSearch").form;

    if (form) {

        form.addEventListener("submit", function () {

            clearTimeout(searchTimer);

        });

    }

});

</script>

</asp:Content>
