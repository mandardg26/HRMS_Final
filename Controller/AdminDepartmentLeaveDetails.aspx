
<%@ Page Title="Department Leave Details" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDepartmentLeaveDetails.aspx.cs" Inherits="HRMS.Controller.AdminDepartmentLeaveDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Department Leave Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>

        .department-leave-page .card {
            background-color: white;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-shadow: 0 2px 3px rgba(0,0,0,0.06);
        }

        .department-leave-page .card-header {
            background-color: white;
            padding: 16px 20px;
            border-bottom: 1px solid #e5e5e5;
        }

        .department-leave-page .card-body {
            padding: 20px;
        }

        .department-leave-page .leave-table {
            width: 100%;
            margin-bottom: 0;
            border-bottom: 1px solid #999;
        }

        .department-leave-page .leave-table th {
            background-color: #e5e7eb !important;
            color: #111827;
            font-weight: 600;
            padding: 12px 18px;
            border-bottom: 1px solid #333;
            white-space: nowrap;
        }

        .department-leave-page .leave-table th a {
            color: #111827;
            text-decoration: none;
        }

        .department-leave-page .leave-table td {
            padding: 11px 18px;
            vertical-align: middle;
            border-bottom: 1px solid #ddd;
        }

        .department-leave-page .leave-table th:nth-child(1) {
            width: 27%;
        }

        .department-leave-page .leave-table th:nth-child(2) {
            width: 20%;
        }

        .department-leave-page .leave-table th:nth-child(3) {
            width: 22%;
        }

        .department-leave-page .leave-table th:nth-child(4) {
            width: 17%;
        }

        .department-leave-page .status-active,
        .department-leave-page .status-inactive {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 3px 7px;
            border-radius: 4px;
            color: white;
            font-size: 11px;
            font-weight: 600;
        }

        .department-leave-page .status-active {
            background-color: #03c95a;
        }

        .department-leave-page .status-inactive {
            background-color: #e70d0d;
        }

        .department-leave-page .status-dot {
            display: inline-block;
            width: 5px;
            height: 5px;
            background-color: white;
            border-radius: 50%;
        }

        .department-leave-page .delete-icon {
            color: #374151;
            font-size: 14px;
            text-decoration: none;
        }

        .department-leave-page .delete-icon:hover {
            color: #dc3545;
        }

        .department-leave-page .table-controls {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 14px;
        }

        .department-leave-page .entries-select {
            width: auto;
            padding: 3px;
            border: 1px solid #aaa;
            border-radius: 2px;
            background-color: white;
        }

        .department-leave-page .search-input {
            width: 160px;
            height: 32px;
            border: 1px solid #aaa;
            border-radius: 2px;
            padding: 4px 8px;
        }

        .department-leave-page .table-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            padding-top: 16px;
            gap: 10px;
            color: #555;
        }

        .department-leave-page .single-page-pagination {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .department-leave-page .current-page {
            border: 1px solid #aaa;
            background-color: #f8f8f8;
            padding: 7px 12px;
        }

        .department-leave-page .hrms-pager td {
            padding: 6px;
            border: none;
            background-color: white;
        }

        .department-leave-page .hrms-pager table {
            margin-left: auto;
        }

        .department-leave-page .hrms-pager a,
        .department-leave-page .hrms-pager span {
            display: inline-block;
            padding: 7px 12px;
            color: #555;
        }

        .department-leave-page .hrms-pager span {
            border: 1px solid #aaa;
            background-color: #f8f8f8;
        }

        .department-leave-page .btn-orange {
            background-color: #F26522;
            border: 1px solid #F26522;
            color: white;
        }

        .department-leave-page .btn-orange:hover {
            background-color: #df5618;
            color: white;
        }

    </style>

    <div class="page-wrapper">

        <div class="content department-leave-page">

            <!-- Page Heading -->

            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-4">

                <div class="my-auto mb-2">

                    <h2 class="mb-1">Leaves</h2>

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
                                Department Leave Allocation
                            </li>

                        </ol>
                    </nav>

                </div>

                <div class="d-flex align-items-center gap-2 mb-2">

                    <div class="dropdown">

                        <button type="button"
                            class="btn btn-white dropdown-toggle"
                            data-bs-toggle="dropdown"
                            aria-expanded="false">

                            <i class="bi bi-file-earmark-arrow-down me-1"></i>
                            Export

                        </button>

                        <ul class="dropdown-menu dropdown-menu-end p-2">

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

                    <div class="head-icons">

                        <a href="javascript:void(0);"
                            id="collapse-header"
                            data-bs-toggle="tooltip"
                            data-bs-placement="top"
                            title="Collapse">

                            <i class="ti ti-chevrons-up"></i>

                        </a>

                    </div>

                </div>

            </div>

            <!-- Success and Error Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false">
            </asp:Label>

            <!-- Existing Edit Panel -->

            <asp:Panel
                ID="pnlEdit"
                runat="server"
                Visible="false">

                <div class="card">

                    <div class="card-header">
                        <h5 class="mb-0">Edit Department Leave</h5>
                    </div>

                    <div class="card-body">

                        <asp:HiddenField
                            ID="hfId"
                            runat="server"
                            Value="0" />

                        <div class="row">

                            <div class="col-md-6 mb-3">

                                <label class="form-label" for="txtCount">
                                    Leaves Count
                                </label>

                                <asp:TextBox
                                    ID="txtCount"
                                    ClientIDMode="Static"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="Number"
                                    min="0">
                                </asp:TextBox>

                            </div>

                            <div class="col-md-6 mb-3">

                                <label class="form-label" for="ddlStatus">
                                    Status
                                </label>

                                <asp:DropDownList
                                    ID="ddlStatus"
                                    ClientIDMode="Static"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Value="Active">Active</asp:ListItem>
                                    <asp:ListItem Value="Inactive">Inactive</asp:ListItem>

                                </asp:DropDownList>

                            </div>

                        </div>

                        <asp:Button
                            ID="btnSave"
                            runat="server"
                            Text="Save Changes"
                            CssClass="btn btn-orange me-2"
                            OnClick="btnSave_Click"
                            CausesValidation="false" />

                        <asp:Button
                            ID="btnCancel"
                            runat="server"
                            Text="Cancel"
                            CssClass="btn btn-light"
                            OnClick="btnCancel_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </asp:Panel>

            <!-- Department Leave Details Card -->

            <div class="card">

                <div class="card-header">
                    <h5 class="mb-0">Department Leave Details</h5>
                </div>

                <div class="card-body">

                    <asp:DropDownList
                        ID="ddlDepartment"
                        ClientIDMode="Static"
                        runat="server"
                        Visible="false">
                    </asp:DropDownList>

                    <asp:Button
                        ID="btnReset"
                        runat="server"
                        Text="Reset"
                        Visible="false"
                        OnClick="btnReset_Click"
                        CausesValidation="false" />

                    <!-- Entries and Search -->

                    <div class="table-controls">

                        <div class="d-flex align-items-center gap-1">

                            <span>Show</span>

                            <asp:DropDownList
                                ID="ddlSizegvLeaves"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="entries-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSizegvLeaves_Changed">

                                <asp:ListItem Value="5">5</asp:ListItem>
                                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                <asp:ListItem Value="25">25</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>

                            </asp:DropDownList>

                            <span>entries</span>

                        </div>

                        <asp:Panel
                            runat="server"
                            DefaultButton="btnSearch"
                            CssClass="d-flex align-items-center gap-1">

                            <label for="txtSearch">Search:</label>

                            <asp:TextBox
                                ID="txtSearch"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="search-input"
                                oninput="searchDepartmentLeaves()">
                            </asp:TextBox>

                            <asp:Button
                                ID="btnSearch"
                                ClientIDMode="Static"
                                runat="server"
                                Text="Search"
                                Style="display:none;"
                                OnClick="btnSearch_Click"
                                CausesValidation="false" />

                        </asp:Panel>

                    </div>

                    <!-- Department Leave GridView -->

                    <div class="table-responsive">

                        <asp:GridView
                            ID="gvLeaves"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="table leave-table"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            EmptyDataText="No records found."
                            ShowHeaderWhenEmpty="true"
                            UseAccessibleHeader="true"
                            DataKeyNames="DepartmentLeavesId"
                            AllowPaging="true"
                            PageSize="10"
                            AllowSorting="true"
                            OnPageIndexChanging="Grid_PageIndexChanging"
                            OnSorting="Grid_Sorting"
                            OnRowCommand="gvLeaves_RowCommand">

                            <PagerStyle
                                CssClass="hrms-pager"
                                HorizontalAlign="Right" />

                            <PagerSettings
                                Mode="NumericFirstLast"
                                FirstPageText="First"
                                LastPageText="Last" />

                            <Columns>

                                <asp:BoundField
                                    DataField="DepartmentName"
                                    HeaderText="Department Name"
                                    SortExpression="DepartmentName"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="LeaveType"
                                    HeaderText="Leave Type"
                                    SortExpression="LeaveType"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="LeavesCount"
                                    HeaderText="No. of Leaves"
                                    SortExpression="LeavesCount"
                                    HtmlEncode="true" />

                                <asp:TemplateField
                                    HeaderText="Status"
                                    SortExpression="Status">

                                    <ItemTemplate>

                                        <span class='<%# Convert.ToString(Eval("Status")) == "Active" ? "status-active" : "status-inactive" %>'>

                                            <span class="status-dot"></span>

                                            <%#: Eval("Status") %>

                                        </span>

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action">

                                    <ItemTemplate>

                                        <asp:LinkButton
                                            runat="server"
                                            CommandName="DeleteRecord"
                                            CommandArgument='<%# Eval("DepartmentLeavesId") %>'
                                            CssClass="delete-icon"
                                            ToolTip="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this department leave allocation?');">

                                            <i class="bi bi-trash"></i>

                                        </asp:LinkButton>

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                    <!-- Table Footer -->

                    <div class="table-footer">

                        <span id="entriesInfo"></span>

                        <div id="singlePagePagination"
                            class="single-page-pagination"
                            style="display:none;">

                            <span>Previous</span>

                            <span class="current-page">1</span>

                            <span>Next</span>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

    <script>

var searchTimer;

function searchDepartmentLeaves() {

    clearTimeout(searchTimer);

    searchTimer = setTimeout(function () {

        document.getElementById("btnSearch").click();

    }, 700);

}


function showEntries() {

    var table = document.getElementById("gvLeaves");

    var entriesInfo = document.getElementById("entriesInfo");

    var pagination = document.getElementById("singlePagePagination");

    if (!table) {

        entriesInfo.innerText = "Showing 0 entries";

        return;

    }

    var rows = table.rows;

    var total = 0;

    for (var i = 0; i < rows.length; i++) {

        if (rows[i].cells.length == 5 &&
            !rows[i].querySelector("th") &&
            !rows[i].classList.contains("hrms-pager")) {

            total++;

        }

    }

    var pager = table.querySelector(".hrms-pager");

    if (pager) {

        pagination.style.display = "none";

        entriesInfo.innerText =
            "Showing " + total + " entries on this page";

    }
    else {

        pagination.style.display =
            total > 0 ? "flex" : "none";

        var first = total > 0 ? 1 : 0;

        entriesInfo.innerText =
            "Showing " + first + " to " + total +
            " of " + total + " entries";

    }

}


document.addEventListener("DOMContentLoaded", function () {

    showEntries();

});

</script>

</asp:Content>
