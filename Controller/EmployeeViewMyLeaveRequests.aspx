
<%@ Page Title="Leave Requests" Language="C#"
    MasterPageFile="~/Controller/UserWeb.Master"
    AutoEventWireup="true"
    CodeBehind="EmployeeViewMyLeaveRequests.aspx.cs"
    Inherits="HRMS.Controller.EmployeeViewMyLeaveRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Leave Requests
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />
    <link rel="stylesheet" href="assets/css/dataTables.bootstrap5.min.css" />

    <style>

        .employee-leaves .leave-heading {
            margin-bottom: 35px;
        }

        .employee-leaves .leave-balances {
            margin-bottom: 20px;
        }

        .employee-leaves .leave-card {
            position: relative;
            min-height: 110px;
            overflow: hidden;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            background-color: #fff;
            background-image: url('assets/img/bg/bg-blue-le.svg');
            background-position: right top;
            background-repeat: no-repeat;
            background-size: contain;
            box-shadow: 0 2px 4px rgba(0,0,0,.05);
        }

        .employee-leaves .leave-icon {
            position: absolute;
            right: 30px;
            top: 26px;
            font-size: 30px;
            color: white;
        }

        .employee-leaves .remaining-badge {
            background: #dbeafe;
            color: #2580d8;
            font-size: 11px;
            font-weight: 600;
            padding: 3px 7px;
            border-radius: 3px;
        }

        .employee-leaves .btn-orange {
            background: #f26522;
            border: 1px solid #f26522;
            color: white;
        }

        .employee-leaves .btn-orange:hover {
            background: #df5517;
            color: white;
        }

        .employee-leaves .requests-header {
            min-height: 50px;
            padding: 12px 20px;
        }

        .employee-leaves .leave-table {
            width: 100% !important;
            border-collapse: collapse !important;
            margin-top: 0 !important;
            margin-bottom: 0 !important;
        }

        .employee-leaves .leave-table thead th {
            background: #e5e7eb !important;
            color: #111827 !important;
            border: 0;
            border-bottom: 1px solid #333 !important;
            padding: 11px 18px;
            font-weight: 600;
            white-space: nowrap;
        }

        .employee-leaves .leave-table tbody td {
            background: #fff;
            border: 1px solid #e5e5e5;
            color: #6b7280;
            padding: 11px 18px;
            vertical-align: middle;
        }

        .employee-leaves .leave-status {
            font-size: 11px;
            font-weight: 600;
            padding: 3px 9px;
            border-radius: 4px;
            color: white;
        }

        .employee-leaves .status-approved {
            background: #03c95a;
        }

        .employee-leaves .status-rejected {
            background: #e70000;
        }

        .employee-leaves .status-pending {
            background: #ff9f43;
        }

        .employee-leaves .table-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 10px;
        }

        .employee-leaves .dataTables_length,
        .employee-leaves .dataTables_filter {
            padding: 0 !important;
            margin: 0 !important;
        }

        .employee-leaves .dataTables_length label,
        .employee-leaves .dataTables_filter label {
            margin: 0 !important;
            font-size: 14px;
            color: #6b7280;
        }

        .employee-leaves .dataTables_length select {
            display: inline-block !important;
            width: auto !important;
            height: 28px;
            margin: 0 4px !important;
            padding: 2px 22px 2px 7px;
            border: 1px solid #bfc3c8;
            border-radius: 2px !important;
        }

        .employee-leaves .dataTables_filter input {
            height: 32px;
            width: 160px !important;
            background: white;
            border: 1px solid #bfc3c8;
            border-radius: 2px;
        }

        .employee-leaves .table-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 10px;
        }

        .employee-leaves .dataTables_info {
            font-size: 14px;
            color: #6b7280;
            padding: 0 !important;
        }

        .employee-leaves .dataTables_paginate {
            margin: 0 !important;
        }

        .employee-leaves .dataTables_paginate .pagination {
            margin: 0 !important;
            gap: 2px;
        }

        .employee-leaves .dataTables_paginate .pagination li {
            margin: 0 !important;
        }

        .employee-leaves .dataTables_paginate .pagination li a {
            background: transparent !important;
            color: #666 !important;
            border: 1px solid transparent !important;
            border-radius: 2px !important;
            width: 36px !important;
            height: 36px !important;
            font-size: 13px !important;
            padding: 6px !important;
            box-shadow: none !important;
        }

        .employee-leaves .dataTables_paginate .pagination li.active a {
            background: #f5f5f5 !important;
            border: 1px solid #aaa !important;
            color: #555 !important;
        }

        .employee-leaves .dataTables_paginate .pagination li.disabled a {
            color: #aaa !important;
        }

        .employee-leaves .dataTables_paginate .pagination li a:hover {
            background: #eee !important;
        }

    </style>

    <div class="employee-leaves">

        <div class="d-flex justify-content-between align-items-center flex-wrap leave-heading">

            <div class="mb-2">

                <h2 class="mb-1">Leave Requests</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="UserMaster.aspx">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">Employee</li>

                        <li class="breadcrumb-item active">Leave Requests</li>

                    </ol>
                </nav>

            </div>

            <div class="d-flex align-items-center gap-2 mb-2">

                <a href="EmployeeApplyLeave.aspx" class="btn btn-orange">
                    <i class="bi bi-plus-circle me-1"></i>
                    Apply Leave
                </a>

                <div class="head-icons">
                    <a href="javascript:void(0);" id="collapse-header"
                        title="Collapse Header" aria-label="Collapse Header">
                        <i class="ti ti-chevrons-up"></i>
                    </a>
                </div>

            </div>

        </div>

        <asp:Label ID="lblMessage" runat="server" Visible="false" />

        <div class="row leave-balances">

            <asp:Repeater ID="rptBalances" runat="server">

                <ItemTemplate>

                    <div class="col-xl-3 col-lg-4 col-md-6">

                        <div class="card leave-card">

                            <div class="card-body">

                                <p class="mb-1">
                                    <%#: Eval("LeaveType") %>
                                </p>

                                <h4 class="mb-1">
                                    <%#: Eval("TotalLeaves") %>
                                </h4>

                                <span class="remaining-badge">
                                    Remaining Leaves : <%#: Eval("RemainingLeaves") %>
                                </span>

                                <i class="ti ti-calendar-event leave-icon"></i>

                            </div>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <div class="card">

            <div class="card-header requests-header d-flex align-items-center justify-content-between">

                <h5 class="mb-0">My Leave Requests</h5>

                <div class="dropdown">

                    <button type="button"
                        class="btn p-0 border-0"
                        data-bs-toggle="dropdown"
                        aria-label="More options">

                        <i class="bi bi-three-dots-vertical"></i>

                    </button>

                    <ul class="dropdown-menu dropdown-menu-end">

                        <li>
                            <button type="button"
                                class="dropdown-item"
                                data-bs-toggle="collapse"
                                data-bs-target="#advancedLeaveFilters">

                                <i class="bi bi-funnel me-2"></i>
                                Advanced Filters

                            </button>
                        </li>

                        <li>
                            <asp:LinkButton ID="btnExport"
                                runat="server"
                                CssClass="dropdown-item"
                                CausesValidation="false"
                                OnClick="btnExport_Click">

                                <i class="bi bi-file-earmark-excel me-2"></i>
                                Export CSV

                            </asp:LinkButton>
                        </li>

                        <li>
                            <asp:LinkButton ID="btnPrint"
                                runat="server"
                                CssClass="dropdown-item"
                                CausesValidation="false"
                                OnClick="btnPrint_Click">

                                <i class="bi bi-file-earmark-pdf me-2"></i>
                                Print / Save PDF

                            </asp:LinkButton>
                        </li>

                        <li>
                            <a href="LeaveDetails.aspx" class="dropdown-item">
                                Department Leave Details
                            </a>
                        </li>

                    </ul>

                </div>

            </div>

            <div class="card-body">

                <div class="collapse mb-3" id="advancedLeaveFilters">

                    <div class="row">

                        <div class="col-md-3 mb-3">

                            <label for="ddlType">Leave Type</label>

                            <asp:DropDownList ID="ddlType"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="form-select" />

                        </div>

                        <div class="col-md-3 mb-3">

                            <label for="ddlStatus">Status</label>

                            <asp:DropDownList ID="ddlStatus"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="form-select">

                                <asp:ListItem Value="">All Status</asp:ListItem>
                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                <asp:ListItem Value="Rejected">Rejected</asp:ListItem>

                            </asp:DropDownList>

                        </div>

                        <div class="col-md-3 mb-3">

                            <label for="txtStart">From Date</label>

                            <asp:TextBox ID="txtStart"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-3 mb-3">

                            <label for="txtEnd">To Date</label>

                            <asp:TextBox ID="txtEnd"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>

                    </div>

                    <asp:Button ID="btnSearch"
                        runat="server"
                        Text="Apply Filters"
                        CssClass="btn btn-orange"
                        CausesValidation="false"
                        OnClick="btnSearch_Click" />

                    <asp:Button ID="btnReset"
                        runat="server"
                        Text="Reset"
                        CssClass="btn btn-light"
                        CausesValidation="false"
                        OnClick="btnReset_Click" />

                    <hr />

                </div>

                <div class="table-responsive">

                    <table id="myLeaveRequestsTable" class="table table-bordered leave-table">

                        <thead>

                            <tr>
                                <th class="text-end">Leave ID</th>
                                <th>Leave Type</th>
                                <th>Start Date</th>
                                <th>End Date</th>
                                <th>Reason</th>
                                <th class="text-end">No of Days</th>
                                <th>Status</th>
                            </tr>

                        </thead>

                        <tbody>

                            <asp:Repeater ID="rptRequests" runat="server">

                                <ItemTemplate>

                                    <tr>

                                        <td class="text-end">
                                            <%#: Eval("LeaveRequestId") %>
                                        </td>

                                        <td>
                                            <%#: Eval("LeaveType") %>
                                        </td>

                                        <td data-order='<%#: Eval("StartDate", "{0:yyyy-MM-dd}") %>'>
                                            <%#: Eval("StartDate", "{0:M/d/yyyy}") %>
                                        </td>

                                        <td data-order='<%#: Eval("EndDate", "{0:yyyy-MM-dd}") %>'>
                                            <%#: Eval("EndDate", "{0:M/d/yyyy}") %>
                                        </td>

                                        <td>
                                            <%#: Eval("Reason") %>
                                        </td>

                                        <td class="text-end">
                                            <%#: Eval("NumberOfDays") %>
                                        </td>

                                        <td>

                                            <span class='<%# GetStatusClass(Eval("Status")) %>'>

                                                <i class="bi bi-circle-fill me-1"
                                                    style="font-size: 6px;"></i>

                                                <%#: Eval("Status") %>

                                            </span>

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

    <script src="assets/js/jquery.dataTables.min.js" defer></script>
    <script src="assets/js/dataTables.bootstrap5.min.js" defer></script>

    <script>

document.addEventListener("DOMContentLoaded", function () {

    $('#myLeaveRequestsTable').DataTable({

        paging: true,
        searching: true,
        ordering: true,
        lengthChange: true,
        info: true,

        pageLength: 5,

        lengthMenu: [5, 10, 25, 50, 100],

        pagingType: "full_numbers",

        order: [[0, "asc"]],

        dom: '<"table-toolbar"lf>t<"table-footer"ip>',

        language: {

            lengthMenu: "Row Per Page _MENU_ Entries",

            search: "Search:",

            emptyTable: "No leave requests found.",

            zeroRecords: "No matching records found.",

            paginate: {

                first: "\u00AB",
                previous: "\u2039",
                next: "\u203A",
                last: "\u00BB"

            }

        }

    });

});

</script>

</asp:Content>
