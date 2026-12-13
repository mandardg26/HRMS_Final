<%@ Page Title="Timesheet Management" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerTimesheet.aspx.cs" Inherits="HRMS.Controller.ManagerTimesheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Timesheet Management
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>
        .manager-timesheet .card {
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }

        .manager-timesheet .timesheet-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
            padding: 30px 20px;
            border-bottom: 1px solid #e5e7eb;
        }

        .manager-timesheet .timesheet-header h5 {
            margin: 0;
            font-size: 16px;
            font-weight: 600;
        }

        .manager-timesheet .filter-section {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .manager-timesheet .filter-control {
            height: 36px;
            font-size: 14px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            background-color: white;
            color: #646b72;
        }

        .manager-timesheet .search-input {
            width: 180px;
        }

        .manager-timesheet .status-dropdown {
            width: 140px;
        }

        .manager-timesheet .project-dropdown {
            width: 130px;
        }

        .manager-timesheet .btn-approve {
            background-color: #03c95a;
            border: 1px solid #03c95a;
            color: white;
            border-radius: 4px;
            padding: 10px 15px;
            font-size: 14px;
            font-weight: 500;
        }

        .manager-timesheet .btn-approve:hover {
            background-color: #02a94b;
        }

        .manager-timesheet .btn-reject {
            background-color: #e60000;
            border: 1px solid #e60000;
            color: white;
            border-radius: 4px;
            padding: 10px 15px;
            font-size: 14px;
            font-weight: 500;
        }

        .manager-timesheet .btn-reject:hover {
            background-color: #bf0000;
        }

        .manager-timesheet .entries-dropdown {
            width: 68px;
            height: 40px;
            font-size: 14px;
        }

        .manager-timesheet .timesheet-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 0;
            font-size: 14px;
        }

        .manager-timesheet .timesheet-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 600;
            padding: 11px 20px;
            border-bottom: 1px solid #212529;
            white-space: nowrap;
        }

        .manager-timesheet .timesheet-table td {
            padding: 9px 20px;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
        }

        .manager-timesheet .timesheet-table tr:hover td {
            background-color: #fafafa;
        }

        .manager-timesheet .employee-info {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .manager-timesheet .employee-avatar {
            width: 32px;
            height: 32px;
            border-radius: 50%;
            background: #eef0f3;
            color: #7b8794;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
            flex-shrink: 0;
        }

        .manager-timesheet .employee-name {
            color: #172b4d;
            font-weight: 500;
            white-space: nowrap;
        }

        .manager-timesheet .timesheet-status {
            color: white;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 7px;
            border-radius: 3px;
            display: inline-block;
            white-space: nowrap;
        }

        .manager-timesheet .status-approved {
            background-color: #03c95a;
        }

        .manager-timesheet .status-rejected {
            background-color: #e60000;
        }

        .manager-timesheet .status-pending {
            background-color: #ffc107;
            color: #333;
        }

        .manager-timesheet input[type="checkbox"] {
            width: 14px;
            height: 14px;
            cursor: pointer;
            accent-color: #f26522;
        }

        .manager-timesheet .timesheet-pager > td {
            padding: 15px 15px 10px;
            border: none;
        }

        .manager-timesheet .timesheet-pager table {
            margin-left: auto;
            border-collapse: separate;
            border-spacing: 0;
        }

        .manager-timesheet .timesheet-pager table td {
            padding: 0;
            border: none;
            background: white;
        }

        .manager-timesheet .timesheet-pager a,
        .manager-timesheet .timesheet-pager span {
            display: inline-block;
            padding: 9px 13px;
            border: 1px solid #e5e7eb;
            color: #646b72;
            text-decoration: none;
        }

        .manager-timesheet .timesheet-pager span {
            background-color: #f26522;
            border-color: #f26522;
            color: white;
        }
    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="manager-timesheet">

                <div class="d-md-flex d-block align-items-center justify-content-between mb-4">

                    <h2 class="mb-0">
                        Admin Timesheet Management
                    </h2>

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
                                    OnClick="btnPrint_Click"
                                    CausesValidation="false">

                                    <i class="bi bi-file-earmark-pdf me-2"></i>
                                    Export as PDF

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
                                    Export for Excel

                                </asp:LinkButton>

                            </li>

                        </ul>

                    </div>

                </div>

                <div class="d-flex align-items-center gap-2 mb-3">

                    <asp:Button
                        ID="btnApprove"
                        runat="server"
                        Text="Approve Selected"
                        CssClass="btn-approve"
                        OnClick="btnApprove_Click"
                        CausesValidation="false"
                        OnClientClick="return confirm('Approve selected timesheets?');" />

                    <asp:Button
                        ID="btnReject"
                        runat="server"
                        Text="Reject Selected"
                        CssClass="btn-reject"
                        OnClick="btnReject_Click"
                        CausesValidation="false"
                        OnClientClick="return confirm('Reject selected timesheets?');" />

                </div>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    Visible="false">
                </asp:Label>

                <div class="card">

                    <div class="timesheet-header">

                        <h5>Timesheet</h5>

                        <asp:Panel
                            ID="pnlFilters"
                            runat="server"
                            CssClass="filter-section"
                            DefaultButton="btnSearch">

                            <asp:TextBox
                                ID="txtSearch"
                                runat="server"
                                CssClass="form-control filter-control search-input"
                                placeholder="Search by Project Name">
                            </asp:TextBox>

                            <asp:DropDownList
                                ID="ddlStatus"
                                runat="server"
                                CssClass="form-select filter-control status-dropdown"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="Filter_Changed"
                                aria-label="Filter by status">

                                <asp:ListItem Value="">All Status</asp:ListItem>

                                <asp:ListItem Value="Pending">Pending</asp:ListItem>

                                <asp:ListItem Value="Pending Approval">Pending Approval</asp:ListItem>

                                <asp:ListItem Value="Approved">Approved</asp:ListItem>

                                <asp:ListItem Value="Rejected">Rejected</asp:ListItem>

                            </asp:DropDownList>

                            <asp:DropDownList
                                ID="ddlProject"
                                runat="server"
                                CssClass="form-select filter-control project-dropdown"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="Filter_Changed"
                                aria-label="Filter by project">
                            </asp:DropDownList>

                            <asp:Button
                                ID="btnSearch"
                                runat="server"
                                Text="Search"
                                Style="display:none;"
                                OnClick="btnSearch_Click"
                                CausesValidation="false" />

                        </asp:Panel>

                    </div>

                    <div class="card-body">

                        <div class="d-flex align-items-center gap-2 mb-3">

                            <span>Show</span>

                            <asp:DropDownList
                                ID="ddlSizegvTimesheets"
                                runat="server"
                                CssClass="form-select entries-dropdown"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSizegvTimesheets_Changed"
                                aria-label="Entries per page">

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
                                ClientIDMode="Static"
                                CssClass="timesheet-table"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                EmptyDataText="No timesheets found."
                                ShowHeaderWhenEmpty="true"
                                UseAccessibleHeader="true"
                                DataKeyNames="TimesheetId"
                                AllowPaging="true"
                                PageSize="5"
                                OnPageIndexChanging="Grid_PageIndexChanging">

                                <PagerStyle
                                    CssClass="timesheet-pager"
                                    HorizontalAlign="Right" />

                                <PagerSettings
                                    Mode="NumericFirstLast"
                                    FirstPageText="«"
                                    LastPageText="»"
                                    Position="Bottom"
                                    PageButtonCount="5" />

                                <Columns>

                                    <asp:TemplateField>

                                        <HeaderTemplate>

                                            <input
                                                type="checkbox"
                                                id="chkAllTimesheets"
                                                aria-label="Select all visible timesheets"
                                                onclick="selectAllTimesheets(this)" />

                                        </HeaderTemplate>

                                        <ItemTemplate>

                                            <input
                                                type="checkbox"
                                                name="selectedTimesheet"
                                                aria-label="Select timesheet"
                                                value='<%# Eval("TimesheetId") %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee">

                                        <ItemTemplate>

                                            <div class="employee-info">

                                                <span class="employee-avatar">
                                                    <i class="bi bi-person-circle"></i>
                                                </span>

                                                <span class="employee-name">
                                                    <%#: Eval("EmployeeName") %>
                                                </span>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="Date"
                                        HeaderText="Created At"
                                        DataFormatString="{0:M/d/yyyy}" />

                                    <asp:BoundField
                                        DataField="ProjectName"
                                        HeaderText="Project" />

                                    <asp:BoundField
                                        DataField="WorkHours"
                                        HeaderText="Worked Hours" />

                                    <asp:TemplateField HeaderText="Status">

                                        <ItemTemplate>

                                            <span class='<%# GetStatusClass(Eval("Status")) %>'>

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
function selectAllTimesheets(source) {

    var table = document.getElementById("gvTimesheets");

    var checkboxes = table.querySelectorAll(
        'input[name="selectedTimesheet"]'
    );

    for (var i = 0; i < checkboxes.length; i++) {

        checkboxes[i].checked = source.checked;

    }
}
</script>

</asp:Content>
