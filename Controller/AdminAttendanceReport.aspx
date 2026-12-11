<%@ Page Title="Attendance Report" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAttendanceReport.aspx.cs" Inherits="HRMS.Controller.AdminAttendanceReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Attendance Report</asp:Content>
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
            <h2 class="mb-1">Attendance Report</h2>
            <nav>
<ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">
<a href="Admin.aspx">
<i class="ti ti-smart-home">
</i>
</a>
</li>
                <li class="breadcrumb-item">Attendance</li>
                <li class="breadcrumb-item active">Attendance Report</li>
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
<a href="AdminAttendance.aspx" class="btn btn-light me-2 mb-2">Back</a>
</div>
    </div>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card">
<div class="card-header">
<h5 class="mb-0">Attendance Report</h5>
</div>
<div class="card-body">
<div class="row align-items-end">
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtSearch">Search employee</label>
<asp:TextBox ID="txtSearch" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="Employee name"  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlStatus">Status</label>
<asp:DropDownList ID="ddlStatus" ClientIDMode="Static" runat="server" CssClass="form-select">
<asp:ListItem Value="">All status</asp:ListItem>
<asp:ListItem Value="Present">Present</asp:ListItem>
<asp:ListItem Value="Absent">Absent</asp:ListItem>
<asp:ListItem Value="Half Day">Half Day</asp:ListItem>
<asp:ListItem Value="On Leave">On Leave</asp:ListItem>
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlDept">Department</label>
<asp:DropDownList ID="ddlDept" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtStart">From</label>
<asp:TextBox ID="txtStart" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="Date" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtEnd">To</label>
<asp:TextBox ID="txtEnd" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="Date" placeholder=""  />
</div>
</div>
<div class="d-flex flex-wrap align-items-center mb-2">
<asp:Button ID="btnSearch" runat="server" Text="Filter" CssClass="btn btn-primary me-2 mb-2" OnClick="btnSearch_Click" CausesValidation="false" />
<asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-light me-2 mb-2" OnClick="btnReset_Click" CausesValidation="false" />
</div>
<div class="d-flex align-items-center gap-2 mb-3 hrms-no-print">
<label for="ddlSizegvAttendance">Row Per Page</label>
<asp:DropDownList ID="ddlSizegvAttendance" ClientIDMode="Static" runat="server" CssClass="form-select w-auto" AutoPostBack="true" OnSelectedIndexChanged="ddlSizegvAttendance_Changed">
<asp:ListItem Value="5">5</asp:ListItem>
<asp:ListItem Value="10" Selected="true">10</asp:ListItem>
<asp:ListItem Value="25">25</asp:ListItem>
<asp:ListItem Value="50">50</asp:ListItem>
</asp:DropDownList>
</div>
<div class="table-responsive">
<asp:GridView ID="gvAttendance" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No records found." UseAccessibleHeader="true" DataKeyNames="AttendanceId" AllowPaging="true" PageSize="10" OnPageIndexChanging="Grid_PageIndexChanging" AllowSorting="true" OnSorting="Grid_Sorting">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="hrms-pager" HorizontalAlign="Right" />
<Columns>
<asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" HtmlEncode="true" DataFormatString="{0:dd MMM yyyy}" />
<asp:BoundField DataField="EmployeeName" HeaderText="Employee" SortExpression="EmployeeName" HtmlEncode="true" />
<asp:BoundField DataField="DepartmentName" HeaderText="Department" SortExpression="DepartmentName" HtmlEncode="true" />
<asp:TemplateField HeaderText="Status" SortExpression="Status">
<ItemTemplate>
<span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'><%#: Eval("Status") %>
</span>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="CheckIn" HeaderText="Check In" SortExpression="CheckIn" HtmlEncode="true" DataFormatString="{0:hh:mm tt}" />
<asp:BoundField DataField="LunchIn" HeaderText="Lunch In" SortExpression="LunchIn" HtmlEncode="true" DataFormatString="{0:hh:mm tt}" />
<asp:BoundField DataField="LunchOut" HeaderText="Lunch Out" SortExpression="LunchOut" HtmlEncode="true" DataFormatString="{0:hh:mm tt}" />
<asp:BoundField DataField="CheckOut" HeaderText="Check Out" SortExpression="CheckOut" HtmlEncode="true" DataFormatString="{0:hh:mm tt}" />
<asp:BoundField DataField="BreakHours" HeaderText="Break (h)" SortExpression="BreakHours" HtmlEncode="true" DataFormatString="{0:0.00}" />
<asp:BoundField DataField="Late" HeaderText="Late (min)" SortExpression="Late" HtmlEncode="true" />
<asp:BoundField DataField="ProductionHours" HeaderText="Production Hours" SortExpression="ProductionHours" HtmlEncode="true" DataFormatString="{0:0.00}" />
<asp:BoundField DataField="WorkingHours" HeaderText="Working Hours" SortExpression="WorkingHours" HtmlEncode="true" DataFormatString="{0:0.00}" />
<asp:BoundField DataField="OvertimeHours" HeaderText="Overtime" SortExpression="OvertimeHours" HtmlEncode="true" DataFormatString="{0:0.00}" />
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
