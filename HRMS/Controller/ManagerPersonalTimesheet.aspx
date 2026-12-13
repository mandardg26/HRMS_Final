<%@ Page Title="Timesheets" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerPersonalTimesheet.aspx.cs" Inherits="HRMS.Controller.ManagerPersonalTimesheet" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">Timesheets</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-wrapper">
<div class="content">
<div class="hrms-module">
    <style>
        .hrms-module .hrms-pager td { padding: 8px; }
        .hrms-module .hrms-pager a, .hrms-module .hrms-pager span { padding: 6px 10px; }
        .hrms-module .table th { white-space: nowrap; }
        .hrms-module .table td { vertical-align: middle; }
        @media print {
            .header, .sidebar, .sidebar-horizontal, .sidebar-menu, .head-icons, .hrms-no-print, .footer { display: none !important; }
            .page-wrapper { margin: 0 !important; padding: 0 !important; }
            .hrms-module { color: #111; }
            .hrms-module .card { break-inside: avoid; }
        }
    </style>
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Timesheets</h2>
            <nav>
<ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">
<a href="Manager.aspx">
<i class="ti ti-smart-home">
</i>
</a>
</li>
                <li class="breadcrumb-item">Attendance</li>
                <li class="breadcrumb-item active">Timesheets</li>
            </ol>
</nav>
        </div>
        <div class="d-flex align-items-center flex-wrap hrms-no-print">
<div class="dropdown me-2 mb-2">
<button type="button" class="btn btn-white dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
<i class="ti ti-file-export me-1">
</i>Export</button>
<ul class="dropdown-menu dropdown-menu-end p-2">
<li>
<asp:LinkButton ID="btnExport" runat="server" CssClass="dropdown-item" OnClick="btnExport_Click" CausesValidation="false">
<i class="ti ti-file-type-xls me-1">
</i>Export CSV (Excel)</asp:LinkButton>
</li>
<li>
<asp:LinkButton ID="btnPrint" runat="server" CssClass="dropdown-item" OnClick="btnPrint_Click" CausesValidation="false">
<i class="ti ti-file-type-pdf me-1">
</i>Print / Save as PDF</asp:LinkButton>
</li>
</ul>
</div>
</div>
    </div>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card">
<div class="card-header">
<h5 class="mb-0">Add Today's Work</h5>
</div>
<div class="card-body">
<div class="row align-items-end">
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlAddProject">Project</label>
<asp:DropDownList ID="ddlAddProject" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtDate">Work Date</label>
<asp:TextBox ID="txtDate" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="Date" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtHours">Worked Hours</label>
<asp:TextBox ID="txtHours" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="Number" placeholder="" min="1" max="24" />
</div>
</div>
<asp:Button ID="btnAdd" runat="server" Text="Add Timesheet" CssClass="btn btn-primary me-2 mb-2" OnClick="btnAdd_Click" CausesValidation="false" />
</div>
</div>
<div class="card">
<div class="card-header">
<h5 class="mb-0">Timesheet</h5>
</div>
<div class="card-body">
<div class="row align-items-end">
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtSearch">Search</label>
<asp:TextBox ID="txtSearch" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="Project or employee"  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlStatus">Status</label>
<asp:DropDownList ID="ddlStatus" ClientIDMode="Static" runat="server" CssClass="form-select">
<asp:ListItem Value="">All status</asp:ListItem>
<asp:ListItem Value="Pending">Pending</asp:ListItem>
<asp:ListItem Value="Pending Approval">Pending Approval</asp:ListItem>
<asp:ListItem Value="Approved">Approved</asp:ListItem>
<asp:ListItem Value="Rejected">Rejected</asp:ListItem>
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlProject">Project</label>
<asp:DropDownList ID="ddlProject" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlPeriod">Period</label>
<asp:DropDownList ID="ddlPeriod" ClientIDMode="Static" runat="server" CssClass="form-select">
<asp:ListItem Value="All">All</asp:ListItem>
<asp:ListItem Value="Weekly">Weekly</asp:ListItem>
<asp:ListItem Value="Monthly">Monthly</asp:ListItem>
</asp:DropDownList>
</div>
</div>
<div class="d-flex flex-wrap align-items-center mb-2">
<asp:Button ID="btnSearch" runat="server" Text="Filter" CssClass="btn btn-primary me-2 mb-2" OnClick="btnSearch_Click" CausesValidation="false" />
<asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-light me-2 mb-2" OnClick="btnReset_Click" CausesValidation="false" />
</div>
<div class="d-flex flex-wrap align-items-center mb-2">
<asp:Button ID="btnSubmit" runat="server" Text="Send for Approval" CssClass="btn btn-success me-2 mb-2" OnClick="btnSubmit_Click" CausesValidation="false" />
</div>
<p class="text-muted small">Select rows on this page, then use the action above.</p>
<div class="d-flex align-items-center gap-2 mb-3 hrms-no-print">
<label for="ddlSizegvTimesheets">Row Per Page</label>
<asp:DropDownList ID="ddlSizegvTimesheets" ClientIDMode="Static" runat="server" CssClass="form-select w-auto" AutoPostBack="true" OnSelectedIndexChanged="ddlSizegvTimesheets_Changed">
<asp:ListItem Value="5">5</asp:ListItem>
<asp:ListItem Value="10" Selected="true">10</asp:ListItem>
<asp:ListItem Value="25">25</asp:ListItem>
<asp:ListItem Value="50">50</asp:ListItem>
</asp:DropDownList>
</div>
<div class="table-responsive">
<asp:GridView ID="gvTimesheets" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No records found." UseAccessibleHeader="true" DataKeyNames="TimesheetId" AllowPaging="true" PageSize="10" OnPageIndexChanging="Grid_PageIndexChanging" AllowSorting="true" OnSorting="Grid_Sorting">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="hrms-pager" HorizontalAlign="Right" />
<Columns>
<asp:TemplateField HeaderText="Select">
<HeaderTemplate>
<input type="checkbox" aria-label="Select all visible rows" onclick="hrmsSelectAll(this)" />
</HeaderTemplate>
<ItemTemplate>
<asp:CheckBox ID="chkSelect" runat="server" />
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="EmployeeName" HeaderText="Employee" SortExpression="EmployeeName" HtmlEncode="true" />
<asp:BoundField DataField="ProjectName" HeaderText="Project" SortExpression="ProjectName" HtmlEncode="true" />
<asp:BoundField DataField="Date" HeaderText="Work Date" SortExpression="Date" HtmlEncode="true" DataFormatString="{0:dd MMM yyyy}" />
<asp:BoundField DataField="CreatedAt" HeaderText="Created At" SortExpression="CreatedAt" HtmlEncode="true" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />
<asp:BoundField DataField="WorkHours" HeaderText="Worked Hours" SortExpression="WorkHours" HtmlEncode="true" />
<asp:TemplateField HeaderText="Status" SortExpression="Status">
<ItemTemplate>
<span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'><%#: Eval("Status") %>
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
function hrmsSelectAll(source) {
    var boxes = source.closest('table').querySelectorAll('tbody input[type="checkbox"]');
    for (var i = 0; i < boxes.length; i++) boxes[i].checked = source.checked;
}
</script>
</asp:Content>
