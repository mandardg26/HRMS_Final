<%@ Page Title="Employee Attendance" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="AttendanceEmployee.aspx.cs" Inherits="HRMS.Controller.AttendanceEmployee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Employee Attendance
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .attendance-page {
            padding: 0;
        }

        .attendance-page .page-title {
            font-size: 24px;
            font-weight: 600;
            color: #202c4b;
        }

        .attendance-page .card {
            background-color: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.04);
        }

        .attendance-page .card-body {
            padding: 20px;
        }

        .attendance-page .card-header {
            padding: 16px 20px;
            background-color: white;
        }

        .attendance-page .card-header h5 {
            font-size: 16px;
            font-weight: 600;
            color: #202c4b;
        }

        .attendance-orange {
            background-color: #f26522 !important;
            border-color: #f26522 !important;
            color: white !important;
        }

        .attendance-orange:hover {
            background-color: #df5517 !important;
        }

        .punch-card {
            min-height: 350px;
        }

        .employee-profile {
            width: 110px;
            height: 110px;
            margin: 16px auto;
            border-radius: 50%;
            background-color: #f1f2f4;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #9ca3af;
            font-size: 85px;
        }

        .production-badge {
            background-color: #f26522;
            color: white;
            display: inline-block;
            border-radius: 4px;
            padding: 6px 12px;
            font-size: 13px;
            font-weight: 600;
        }

        .punch-status {
            font-size: 14px;
            color: #202c4b;
            font-weight: 500;
        }

        .attendance-stat {
            min-height: 155px;
        }

        .stat-icon {
            height: 25px;
            width: 25px;
            border-radius: 4px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            color: white;
            margin-bottom: 12px;
        }

        .stat-icon-orange {
            background-color: #f26522;
        }

        .stat-icon-dark {
            background-color: #212529;
        }

        .stat-icon-blue {
            background-color: #1b84ff;
        }

        .stat-icon-pink {
            background-color: #f43f93;
        }

        .stat-number {
            font-size: 20px;
            font-weight: 600;
            color: #646b72;
            margin-bottom: 8px;
        }

        .stat-title {
            color: #646b72;
            font-size: 14px;
            margin-bottom: 10px;
        }

        .stat-footer {
            border-top: 1px solid #e5e7eb;
            padding-top: 8px;
            font-size: 12px;
            color: #646b72;
        }

        .timeline-label {
            font-size: 14px;
            color: #646b72;
            margin-bottom: 5px;
        }

        .timeline-number {
            font-size: 20px;
            font-weight: 600;
            color: #202c4b;
        }

        .timeline-dot {
            width: 7px;
            height: 7px;
            border-radius: 50%;
            display: inline-block;
            margin-right: 5px;
        }

        .attendance-timeline {
            position: relative;
            height: 24px;
            margin-top: 18px;
            background-color: #f1f2f4;
            border-radius: 4px;
            overflow: hidden;
        }

        .shift-segment {
            position: absolute;
            height: 100%;
            top: 0;
            border-radius: 3px;
        }

        .shift-work {
            background-color: #03c95a;
        }

        .shift-break {
            background-color: #ffc107;
        }

        .shift-overtime {
            background-color: #1b84ff;
        }

        .timeline-time {
            display: flex;
            justify-content: space-between;
            margin-top: 12px;
            font-size: 10px;
            color: #646b72;
        }

        .attendance-filter {
            height: 38px;
            font-size: 13px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            background-color: white;
        }

        .date-filter {
            width: 145px;
        }

        .table-controls {
            padding: 12px 20px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
            color: #646b72;
        }

        .attendance-search {
            width: 200px;
            height: 32px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            padding: 5px 10px;
        }

        .attendance-table {
            margin-bottom: 0;
            width: 100%;
        }

        .attendance-table th {
            padding: 12px 20px !important;
            background-color: #e5e7eb !important;
            color: #202c4b;
            border-bottom: 1px solid #202c4b !important;
            font-size: 14px;
            font-weight: 600;
            white-space: nowrap;
        }

        .attendance-table td {
            padding: 11px 20px !important;
            border-bottom: 1px solid #e5e7eb;
            color: #646b72;
            font-size: 14px;
            vertical-align: middle;
            white-space: nowrap;
        }

        .attendance-table .badge {
            font-size: 11px;
            font-weight: 600;
            padding: 4px 8px;
            border-radius: 4px;
        }

        .attendance-table .bg-success {
            background-color: #03c95a !important;
        }

        .attendance-table .bg-danger {
            background-color: #e70d0d !important;
        }

        .badge-dot {
            height: 5px;
            width: 5px;
            display: inline-block;
            background-color: white;
            border-radius: 50%;
            margin-right: 4px;
            vertical-align: middle;
        }

        .table-footer {
            padding: 16px 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            font-size: 14px;
            color: #646b72;
        }

        .attendance-pagination {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .attendance-pagination a {
            color: #646b72;
            text-decoration: none;
        }

        .attendance-pagination .aspNetDisabled {
            opacity: 0.5;
            pointer-events: none;
        }

        .current-page {
            border: 1px solid #aaa;
            background-color: #f5f5f5;
            min-width: 38px;
            padding: 7px 12px;
            text-align: center;
        }

    </style>

    <div class="attendance-page">

        <div class="d-flex align-items-center justify-content-between flex-wrap gap-2 mb-4">

            <h2 class="page-title mb-0">
                Employee Attendance
            </h2>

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
                                Print / Save as PDF

                            </asp:LinkButton>

                        </li>

                        <li>

                            <asp:LinkButton ID="btnExport"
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

                <button type="button"
                    class="btn attendance-orange"
                    data-bs-toggle="modal"
                    data-bs-target="#attendanceReport">

                    <i class="bi bi-file-earmark-text me-1"></i>
                    Report

                </button>

                <div class="head-icons">

                    <a href="javascript:void(0);"
                        id="collapse-header"
                        title="Collapse">

                        <i class="bi bi-chevron-double-up"></i>

                    </a>

                </div>

            </div>

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false">
        </asp:Label>

        <div class="row g-3 mb-4">

            <div class="col-xl-3 col-lg-4">

                <div class="card punch-card h-100 mb-0">

                    <div class="card-body text-center">

                        <p class="mb-2">

                            <asp:Label ID="lblEmployee"
                                runat="server">
                            </asp:Label>

                        </p>

                        <h5 class="fw-semibold">

                            <asp:Label ID="lblDate"
                                runat="server">
                            </asp:Label>

                        </h5>

                        <div class="employee-profile">
                            <i class="bi bi-person-circle"></i>
                        </div>

                        <div class="production-badge mb-3">

                            Production :

                            <div>

                                <asp:Label ID="lblPunchProduction"
                                    runat="server"
                                    Text="0h:0m">
                                </asp:Label>

                            </div>

                        </div>

                        <div class="punch-status mb-4">

                            <i class="bi bi-fingerprint"
                                style="color:#f26522;">
                            </i>

                            <asp:Label ID="lblPunchStatus"
                                runat="server">
                            </asp:Label>

                        </div>

                        <asp:Button ID="btnPunch"
                            runat="server"
                            Text="Check-In"
                            CssClass="btn attendance-orange px-3 py-2"
                            OnClick="btnPunch_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </div>

            <div class="col-xl-9 col-lg-8">

                <div class="row g-3 mb-3">

                    <div class="col-xl-3 col-md-6">

                        <div class="card attendance-stat h-100 mb-0">

                            <div class="card-body">

                                <span class="stat-icon stat-icon-orange">
                                    <i class="bi bi-clock-history"></i>
                                </span>

                                <div class="stat-number">

                                    <asp:Label ID="lblToday"
                                        runat="server"
                                        Text="0" />

                                </div>

                                <div class="stat-title">
                                    Total Hours Today
                                </div>

                                <div class="stat-footer">

                                    <i class="bi bi-calendar-check text-success me-1"></i>
                                    Today

                                </div>

                            </div>

                        </div>

                    </div>

                    <div class="col-xl-3 col-md-6">

                        <div class="card attendance-stat h-100 mb-0">

                            <div class="card-body">

                                <span class="stat-icon stat-icon-dark">
                                    <i class="bi bi-clock-history"></i>
                                </span>

                                <div class="stat-number">

                                    <asp:Label ID="lblWeek"
                                        runat="server"
                                        Text="0" />

                                </div>

                                <div class="stat-title">
                                    Total Hours Week
                                </div>

                                <div class="stat-footer">

                                    <i class="bi bi-calendar-week text-success me-1"></i>
                                    This Week

                                </div>

                            </div>

                        </div>

                    </div>

                    <div class="col-xl-3 col-md-6">

                        <div class="card attendance-stat h-100 mb-0">

                            <div class="card-body">

                                <span class="stat-icon stat-icon-blue">
                                    <i class="bi bi-calendar-check"></i>
                                </span>

                                <div class="stat-number">

                                    <asp:Label ID="lblMonth"
                                        runat="server"
                                        Text="0" />

                                </div>

                                <div class="stat-title">
                                    Total Hours Month
                                </div>

                                <div class="stat-footer">

                                    <i class="bi bi-calendar-month text-primary me-1"></i>
                                    This Month

                                </div>

                            </div>

                        </div>

                    </div>

                    <div class="col-xl-3 col-md-6">

                        <div class="card attendance-stat h-100 mb-0">

                            <div class="card-body">

                                <span class="stat-icon stat-icon-pink">
                                    <i class="bi bi-calendar-plus"></i>
                                </span>

                                <div class="stat-number">

                                    <asp:Label ID="lblOver"
                                        runat="server"
                                        Text="0" />

                                </div>

                                <div class="stat-title">
                                    Overtime this Month
                                </div>

                                <div class="stat-footer">

                                    <i class="bi bi-clock text-primary me-1"></i>
                                    This Month

                                </div>

                            </div>

                        </div>

                    </div>

                </div>

                <div class="card mb-0">

                    <div class="card-body">

                        <div class="row g-3">

                            <div class="col-6 col-xl-3">

                                <div class="timeline-label">

                                    <span class="timeline-dot"
                                        style="background:#d1d5db;">
                                    </span>

                                    Total Working hours

                                </div>

                                <div class="timeline-number">

                                    <asp:Label ID="lblWork"
                                        runat="server"
                                        Text="0h:0m" />

                                </div>

                            </div>

                            <div class="col-6 col-xl-3">

                                <div class="timeline-label">

                                    <span class="timeline-dot"
                                        style="background:#03c95a;">
                                    </span>

                                    Productive Hours

                                </div>

                                <div class="timeline-number">

                                    <asp:Label ID="lblProduction"
                                        runat="server"
                                        Text="0h:0m" />

                                </div>

                            </div>

                            <div class="col-6 col-xl-3">

                                <div class="timeline-label">

                                    <span class="timeline-dot"
                                        style="background:#ffc107;">
                                    </span>

                                    Break hours

                                </div>

                                <div class="timeline-number">

                                    <asp:Label ID="lblBreak"
                                        runat="server"
                                        Text="0h:0m" />

                                </div>

                            </div>

                            <div class="col-6 col-xl-3">

                                <div class="timeline-label">

                                    <span class="timeline-dot"
                                        style="background:#1b84ff;">
                                    </span>

                                    Overtime

                                </div>

                                <div class="timeline-number">

                                    <asp:Label ID="lblTodayOvertime"
                                        runat="server"
                                        Text="0h:0m" />

                                </div>

                            </div>

                        </div>

                        <div class="attendance-timeline">

                            <asp:Literal ID="litTimeline"
                                runat="server" />

                        </div>

                        <div class="timeline-time">

                            <span>00:00</span>
                            <span>03:00</span>
                            <span>06:00</span>
                            <span>09:00</span>
                            <span>12:00</span>
                            <span>15:00</span>
                            <span>18:00</span>
                            <span>21:00</span>
                            <span>24:00</span>

                        </div>

                    </div>

                </div>

            </div>

        </div>

        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap gap-3">

                <h5 class="mb-0">
                    Employee Attendance
                </h5>

                <div class="d-flex align-items-center flex-wrap gap-2">

                    <label for="txtStart">Start:</label>

                    <asp:TextBox ID="txtStart"
                        runat="server"
                        ClientIDMode="Static"
                        TextMode="Date"
                        CssClass="form-control attendance-filter date-filter"
                        AutoPostBack="true"
                        OnTextChanged="Filter_Changed" />

                    <label for="txtEnd">End:</label>

                    <asp:TextBox ID="txtEnd"
                        runat="server"
                        ClientIDMode="Static"
                        TextMode="Date"
                        CssClass="form-control attendance-filter date-filter"
                        AutoPostBack="true"
                        OnTextChanged="Filter_Changed" />

                    <asp:DropDownList ID="ddlStatus"
                        runat="server"
                        CssClass="form-select attendance-filter w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem Value="">Select Status</asp:ListItem>
                        <asp:ListItem Value="Present">Present</asp:ListItem>
                        <asp:ListItem Value="Absent">Absent</asp:ListItem>
                        <asp:ListItem Value="Half Day">Half Day</asp:ListItem>
                        <asp:ListItem Value="On Leave">On Leave</asp:ListItem>

                    </asp:DropDownList>

                    <asp:DropDownList ID="ddlSort"
                        runat="server"
                        CssClass="form-select attendance-filter w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSort_Changed">

                        <asp:ListItem Value="recent">Recently Added</asp:ListItem>
                        <asp:ListItem Value="asc">Ascending</asp:ListItem>
                        <asp:ListItem Value="desc">Descending</asp:ListItem>
                        <asp:ListItem Value="lastMonth">Last Month</asp:ListItem>
                        <asp:ListItem Value="last7Days">Last 7 Days</asp:ListItem>

                    </asp:DropDownList>

                </div>

            </div>

            <div class="table-controls">

                <div class="d-flex align-items-center gap-2">

                    <label>Row</label>

                    <asp:DropDownList ID="ddlSizegvAttendance"
                        runat="server"
                        CssClass="form-select attendance-filter w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSizegvAttendance_Changed">

                        <asp:ListItem Value="5">5</asp:ListItem>

                        <asp:ListItem Value="10" Selected="True">
                            10
                        </asp:ListItem>

                        <asp:ListItem Value="25">25</asp:ListItem>
                        <asp:ListItem Value="50">50</asp:ListItem>

                    </asp:DropDownList>

                    <label>Entries</label>

                </div>

                <asp:Panel ID="pnlSearch"
                    runat="server"
                    DefaultButton="btnSearch">

                    <asp:TextBox ID="txtSearch"
                        runat="server"
                        CssClass="attendance-search"
                        placeholder="Search"
                        MaxLength="100"
                        AutoPostBack="true"
                        OnTextChanged="Filter_Changed" />

                    <asp:Button ID="btnSearch"
                        runat="server"
                        Text="Search"
                        Style="display:none;"
                        OnClick="Filter_Changed"
                        CausesValidation="false" />

                </asp:Panel>

            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvAttendance"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table attendance-table"
                    GridLines="None"
                    AllowPaging="true"
                    PageSize="10"
                    ShowHeaderWhenEmpty="true"
                    EmptyDataText="No attendance records found."
                    UseAccessibleHeader="true">

                    <PagerSettings Visible="false" />

                    <Columns>

                        <asp:BoundField
                            DataField="Date"
                            HeaderText="Date"
                            DataFormatString="{0:yyyy/MM/dd}" />

                        <asp:BoundField
                            DataField="CheckIn"
                            HeaderText="Check In"
                            DataFormatString="{0:hh:mm tt}" />

                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'>

                                    <span class="badge-dot"></span>

                                    <%#: Eval("Status") %>

                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:BoundField
                            DataField="CheckOut"
                            HeaderText="Check Out"
                            DataFormatString="{0:hh:mm tt}" />

                        <asp:BoundField
                            DataField="BreakHours"
                            HeaderText="Break"
                            DataFormatString="{0:0.00} hrs" />

                        <asp:BoundField
                            DataField="Late"
                            HeaderText="Late"
                            DataFormatString="{0} min" />

                        <asp:BoundField
                            DataField="OvertimeHours"
                            HeaderText="Overtime"
                            DataFormatString="{0:0.00} hrs" />

                        <asp:TemplateField HeaderText="Production Hours">

                            <ItemTemplate>

                                <span class='<%# ProductionClass(Eval("ProductionHours")) %>'>

                                    <span class="badge-dot"></span>

                                    <%#: NumberText(Eval("ProductionHours"), "0.00") %>

                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

            <div class="table-footer">

                <asp:Label ID="lblEntries"
                    runat="server"
                    Text="Showing 0 to 0 of 0 entries" />

                <div class="attendance-pagination">

                    <asp:LinkButton ID="btnPrevious"
                        runat="server"
                        Text="Previous"
                        OnClick="btnPrevious_Click"
                        CausesValidation="false" />

                    <asp:Label ID="lblCurrentPage"
                        runat="server"
                        CssClass="current-page"
                        Text="1" />

                    <asp:LinkButton ID="btnNext"
                        runat="server"
                        Text="Next"
                        OnClick="btnNext_Click"
                        CausesValidation="false" />

                </div>

            </div>

        </div>


        <!-- Attendance Report Modal -->

        <div class="modal fade"
            id="attendanceReport"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-dialog-centered modal-lg">

                <div class="modal-content">

                    <div class="modal-header">

                        <h4 class="modal-title">
                            Attendance
                        </h4>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal"
                            aria-label="Close">
                        </button>

                    </div>

                    <div class="modal-body">

                        <div class="card shadow-none">

                            <div class="card-body">

                                <div class="row g-3">

                                    <div class="col-md-3 col-6">

                                        <p>Date</p>

                                        <strong>

                                            <asp:Label ID="lblReportDate"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Punch In at</p>

                                        <strong>

                                            <asp:Label ID="lblIn"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Punch Out at</p>

                                        <strong>

                                            <asp:Label ID="lblOut"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Status</p>

                                        <strong>

                                            <asp:Label ID="lblReportStatus"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Lunch In</p>

                                        <strong>

                                            <asp:Label ID="lblLunchIn"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Lunch Out</p>

                                        <strong>

                                            <asp:Label ID="lblLunchOut"
                                                runat="server" />

                                        </strong>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Late</p>

                                        <strong>

                                            <asp:Label ID="lblLate"
                                                runat="server" />

                                        </strong>

                                    </div>

                                </div>

                            </div>

                        </div>

                        <div class="card mb-0 shadow-none">

                            <div class="card-body">

                                <div class="row g-3">

                                    <div class="col-md-3 col-6">

                                        <p>Total Working hours</p>

                                        <h4>

                                            <asp:Label ID="lblReportWork"
                                                runat="server" />

                                        </h4>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Productive Hours</p>

                                        <h4>

                                            <asp:Label ID="lblReportProduction"
                                                runat="server" />

                                        </h4>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Break hours</p>

                                        <h4>

                                            <asp:Label ID="lblReportBreak"
                                                runat="server" />

                                        </h4>

                                    </div>

                                    <div class="col-md-3 col-6">

                                        <p>Overtime</p>

                                        <h4>

                                            <asp:Label ID="lblReportOvertime"
                                                runat="server" />

                                        </h4>

                                    </div>

                                </div>

                                <div class="attendance-timeline">

                                    <asp:Literal ID="litReportTimeline"
                                        runat="server" />

                                </div>

                                <div class="timeline-time">

                                    <span>00:00</span>
                                    <span>03:00</span>
                                    <span>06:00</span>
                                    <span>09:00</span>
                                    <span>12:00</span>
                                    <span>15:00</span>
                                    <span>18:00</span>
                                    <span>21:00</span>
                                    <span>24:00</span>

                                </div>

                            </div>

                        </div>

                    </div>

                    <div class="modal-footer">

                        <button type="button"
                            class="btn btn-light"
                            data-bs-dismiss="modal">

                            Close

                        </button>

                    </div>

                </div>

            </div>

        </div>

    </div>
        </div>
    </div>

</asp:Content>