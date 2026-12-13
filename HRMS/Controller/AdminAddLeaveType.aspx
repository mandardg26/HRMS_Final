
<%@ Page Title="Leaves" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddLeaveType.aspx.cs" Inherits="HRMS.Controller.AdminAddLeaveType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Leaves
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>

        .leave-page .btn-orange {
            background-color: #F26522;
            border: 1px solid #F26522;
            color: white;
        }

        .leave-page .btn-orange:hover {
            background-color: #df5618;
            color: white;
        }

        .leave-page .card {
            border: 1px solid #ddd;
            border-radius: 4px;
            box-shadow: 0 2px 3px rgba(0,0,0,0.06);
        }

        .leave-page .card-header {
            background-color: white;
            padding: 16px 20px;
            border-bottom: 1px solid #e5e5e5;
        }

        .leave-page .card-body {
            padding: 20px;
        }

        .leave-page .leave-table {
            width: 100%;
            margin-bottom: 0;
            border-bottom: 1px solid #999;
        }

        .leave-page .leave-table th {
            background-color: #e5e7eb !important;
            color: #111827;
            font-weight: 600;
            padding: 12px 18px;
            border-bottom: 1px solid #333;
        }

        .leave-page .leave-table th a {
            color: #111827;
            text-decoration: none;
        }

        .leave-page .leave-table td {
            padding: 11px 18px;
            vertical-align: middle;
            border-bottom: 1px solid #ddd;
        }

        .leave-page .leave-table th:nth-child(1) {
            width: 37%;
        }

        .leave-page .leave-table th:nth-child(2) {
            width: 33%;
        }

        .leave-page .status-active,
        .leave-page .status-inactive {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 3px 7px;
            border-radius: 4px;
            color: white;
            font-size: 11px;
            font-weight: 600;
        }

        .leave-page .status-active {
            background-color: #03c95a;
        }

        .leave-page .status-inactive {
            background-color: #e70d0d;
        }

        .leave-page .status-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            background-color: white;
            display: inline-block;
        }

        .leave-page .delete-icon {
            color: #374151;
            font-size: 14px;
            text-decoration: none;
        }

        .leave-page .delete-icon:hover {
            color: #dc3545;
        }

        .leave-page .table-controls {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 14px;
        }

        .leave-page .entries-select {
            width: auto;
            padding: 3px;
            border: 1px solid #aaa;
            background-color: white;
            border-radius: 2px;
        }

        .leave-page .search-input {
            width: 160px;
            height: 32px;
            border: 1px solid #aaa;
            border-radius: 2px;
            padding: 4px 8px;
        }

        .leave-page .hrms-pager td {
            padding: 6px;
            border: none;
            background: white;
        }

        .leave-page .hrms-pager table {
            margin-left: auto;
        }

        .leave-page .hrms-pager a,
        .leave-page .hrms-pager span {
            display: inline-block;
            padding: 7px 12px;
            color: #555;
        }

        .leave-page .hrms-pager span {
            border: 1px solid #aaa;
            background: #f5f5f5;
        }

        .leave-page .table-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding-top: 16px;
            flex-wrap: wrap;
            gap: 10px;
        }

        .leave-page .table-info {
            color: #555;
        }

        .leave-page .single-page-pagination {
            display: flex;
            align-items: center;
            gap: 15px;
            color: #555;
        }

        .leave-page .current-page {
            border: 1px solid #aaa;
            background-color: #f8f8f8;
            padding: 7px 12px;
        }

    </style>

    <div class="page-wrapper">

        <div class="content leave-page">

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
                                Add LeaveType
                            </li>

                        </ol>
                    </nav>

                </div>

                <div class="d-flex align-items-center gap-2 mb-2">

                    <button type="button"
                        class="btn btn-orange"
                        data-bs-toggle="modal"
                        data-bs-target="#addLeaveModal"
                        onclick="clearLeaveForm()">

                        <i class="bi bi-plus-circle me-1"></i>
                        Add Leave Type

                    </button>

                    <div class="head-icons">

                        <a href="javascript:void(0);"
                            data-bs-toggle="tooltip"
                            data-bs-placement="top"
                            title="Collapse"
                            id="collapse-header">

                            <i class="ti ti-chevrons-up"></i>

                        </a>

                    </div>

                </div>

            </div>

            <!-- Success and Error Message -->

            <asp:Label ID="lblMessage"
                runat="server"
                Visible="false">
            </asp:Label>

            <!-- Leave Type List Card -->

            <div class="card">

                <div class="card-header">

                    <h5 class="mb-0">LeaveType List</h5>

                </div>

                <div class="card-body">

                    <!-- Entries and Search -->

                    <div class="table-controls">

                        <div class="d-flex align-items-center gap-1">

                            <span>Show</span>

                            <asp:DropDownList
                                ID="ddlSizegvTypes"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="entries-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSizegvTypes_Changed">

                                <asp:ListItem Value="5">5</asp:ListItem>
                                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                <asp:ListItem Value="25">25</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>
                                <asp:ListItem Value="100">100</asp:ListItem>

                            </asp:DropDownList>

                            <span>entries per page</span>

                        </div>

                        <div class="d-flex align-items-center gap-1">

                            <label for="txtSearch">Search:</label>

                            <input type="text"
                                id="txtSearch"
                                class="search-input"
                                onkeyup="searchLeaveTypes()" />

                        </div>

                    </div>

                    <!-- Leave Type Table -->

                    <div class="table-responsive">

                        <asp:GridView
                            ID="gvTypes"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="table leave-table"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            EmptyDataText="No records found."
                            ShowHeaderWhenEmpty="true"
                            UseAccessibleHeader="true"
                            DataKeyNames="LeaveTypeId"
                            AllowPaging="true"
                            PageSize="10"
                            AllowSorting="true"
                            OnPageIndexChanging="Grid_PageIndexChanging"
                            OnSorting="Grid_Sorting"
                            OnRowCommand="gvTypes_RowCommand">

                            <PagerStyle
                                CssClass="hrms-pager"
                                HorizontalAlign="Right" />

                            <PagerSettings
                                Mode="NumericFirstLast"
                                FirstPageText="First"
                                LastPageText="Last" />

                            <Columns>

                                <asp:BoundField
                                    DataField="LeaveType"
                                    HeaderText="Leave Type"
                                    SortExpression="LeaveType"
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

                                <asp:TemplateField HeaderText="Actions">

                                    <ItemTemplate>

                                        <asp:LinkButton
                                            runat="server"
                                            CommandName="DeleteRecord"
                                            CommandArgument='<%# Eval("LeaveTypeId") %>'
                                            CssClass="delete-icon"
                                            ToolTip="Delete Leave Type"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this leave type?');">

                                            <i class="bi bi-trash"></i>

                                        </asp:LinkButton>

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                    <!-- Table Footer -->

                    <div class="table-footer">

                        <div class="table-info">

                            <span id="entriesInfo"></span>

                        </div>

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

            <!-- Existing Export Controls -->

            <asp:LinkButton ID="btnExport"
                runat="server"
                Visible="false"
                OnClick="btnExport_Click"
                CausesValidation="false" />

            <asp:LinkButton ID="btnPrint"
                runat="server"
                Visible="false"
                OnClick="btnPrint_Click"
                CausesValidation="false" />

            <!-- Add Leave Type Modal -->

            <div class="modal fade"
                id="addLeaveModal"
                tabindex="-1"
                aria-hidden="true">

                <div class="modal-dialog modal-dialog-centered">

                    <div class="modal-content">

                        <div class="modal-header">

                            <h4 class="modal-title">
                                Add Leave Type
                            </h4>

                            <button type="button"
                                class="btn-close"
                                data-bs-dismiss="modal"
                                aria-label="Close">
                            </button>

                        </div>

                        <div class="modal-body">

                            <asp:HiddenField
                                ID="hfId"
                                ClientIDMode="Static"
                                runat="server"
                                Value="0" />

                            <div class="mb-3">

                                <label class="form-label" for="txtName">

                                    Leave Type
                                    <span class="text-danger">*</span>

                                </label>

                                <asp:TextBox
                                    ID="txtName"
                                    ClientIDMode="Static"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Enter Leave Type">
                                </asp:TextBox>

                            </div>

                            <div class="mb-3">

                                <label class="form-label" for="ddlStatus">
                                    Status
                                </label>

                                <asp:DropDownList
                                    ID="ddlStatus"
                                    ClientIDMode="Static"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Value="Active">
                                        Active
                                    </asp:ListItem>

                                    <asp:ListItem Value="Inactive">
                                        Inactive
                                    </asp:ListItem>

                                </asp:DropDownList>

                            </div>

                        </div>

                        <div class="modal-footer">

                            <button type="button"
                                class="btn btn-light"
                                data-bs-dismiss="modal">

                                Cancel

                            </button>

                            <asp:Button
                                ID="btnSave"
                                runat="server"
                                Text="Add Leave Type"
                                CssClass="btn btn-orange"
                                OnClick="btnSave_Click"
                                OnClientClick="return validateLeaveType();"
                                CausesValidation="false" />

                            <asp:Button
                                ID="btnClear"
                                runat="server"
                                Text="Clear"
                                Visible="false"
                                OnClick="btnClear_Click"
                                CausesValidation="false" />

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

    <script>

// Clear modal fields

function clearLeaveForm() {

    document.getElementById("hfId").value = "0";

    document.getElementById("txtName").value = "";

    document.getElementById("ddlStatus").value = "Active";

}


// Validate leave type

function validateLeaveType() {

    var leaveType = document.getElementById("txtName").value.trim();

    if (leaveType == "") {

        alert("Please enter leave type.");

        document.getElementById("txtName").focus();

        return false;

    }

    return true;

}


// Search leave types on the current page

function searchLeaveTypes() {

    var search = document.getElementById("txtSearch").value.toLowerCase();

    var table = document.getElementById("gvTypes");

    if (!table) {

        document.getElementById("entriesInfo").innerText =
            "Showing 0 entries";

        return;

    }

    var rows = table.rows;

    var total = 0;

    var visible = 0;

    for (var i = 0; i < rows.length; i++) {

        if (rows[i].cells.length != 3 ||
            rows[i].querySelector("th") ||
            rows[i].classList.contains("hrms-pager")) {

            continue;

        }

        total++;

        var leaveType = rows[i].cells[0].innerText.toLowerCase();

        var status = rows[i].cells[1].innerText.toLowerCase();

        if (leaveType.indexOf(search) != -1 ||
            status.indexOf(search) != -1) {

            rows[i].style.display = "";

            visible++;

        }
        else {

            rows[i].style.display = "none";

        }

    }

    var pager = table.querySelector(".hrms-pager");

    var pagination = document.getElementById("singlePagePagination");

    if (pager) {

        pagination.style.display = "none";

        document.getElementById("entriesInfo").innerText =
            "Showing " + visible + " of " + total + " entries on this page";

    }
    else {

        pagination.style.display = "flex";

        var first = visible > 0 ? 1 : 0;

        document.getElementById("entriesInfo").innerText =
            "Showing " + first + " to " + visible + " of " + total + " entries";

    }

}


// Run when page loads

document.addEventListener("DOMContentLoaded", function () {

    searchLeaveTypes();

});

</script>

</asp:Content>
