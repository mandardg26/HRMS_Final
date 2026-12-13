<%@ Page Title="Payslip Report" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminPayslipReport.aspx.cs" Inherits="HRMS.Controller.AdminPayslipReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Payslip Report</asp:Content>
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
            <h2 class="mb-1">Payslip Report</h2>
            <nav>
<ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">
<a href="Admin.aspx">
<i class="ti ti-smart-home">
</i>
</a>
</li>
                <li class="breadcrumb-item">Payroll</li>
                <li class="breadcrumb-item active">Payslip Report</li>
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
<a href="AdminGeneratePayslips.aspx" class="btn btn-primary me-2 mb-2">Generate Payslip Monthly</a>
</div>
    </div>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card">
<div class="card-header">
<h5 class="mb-0">Payslips</h5>
</div>
<div class="card-body">
<div class="row align-items-end">
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlMonth">Month</label>
<asp:DropDownList ID="ddlMonth" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlYear">Year</label>
<asp:DropDownList ID="ddlYear" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlDepartment">Department</label>
<asp:DropDownList ID="ddlDepartment" ClientIDMode="Static" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_Changed">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlDesignation">Designation</label>
<asp:DropDownList ID="ddlDesignation" ClientIDMode="Static" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtSearch">Search Employee</label>
<asp:TextBox ID="txtSearch" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder=""  />
</div>
</div>
<div class="d-flex flex-wrap align-items-center mb-2">
<asp:Button ID="btnSearch" runat="server" Text="Filter" CssClass="btn btn-primary me-2 mb-2" OnClick="btnSearch_Click" CausesValidation="false" />
<asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-light me-2 mb-2" OnClick="btnReset_Click" CausesValidation="false" />
</div>
<div class="d-flex align-items-center gap-2 mb-3 hrms-no-print">
<label for="ddlSizegvPayslips">Row Per Page</label>
<asp:DropDownList ID="ddlSizegvPayslips" ClientIDMode="Static" runat="server" CssClass="form-select w-auto" AutoPostBack="true" OnSelectedIndexChanged="ddlSizegvPayslips_Changed">
<asp:ListItem Value="5">5</asp:ListItem>
<asp:ListItem Value="10" Selected="true">10</asp:ListItem>
<asp:ListItem Value="25">25</asp:ListItem>
<asp:ListItem Value="50">50</asp:ListItem>
</asp:DropDownList>
</div>
<div class="table-responsive">
<asp:GridView ID="gvPayslips" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No records found." UseAccessibleHeader="true" DataKeyNames="PayslipId" AllowPaging="true" PageSize="10" OnPageIndexChanging="Grid_PageIndexChanging" AllowSorting="true" OnSorting="Grid_Sorting" OnRowCommand="gvPayslips_RowCommand">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="hrms-pager" HorizontalAlign="Right" />
<Columns>
<asp:BoundField DataField="EmployeeName" HeaderText="Employee" SortExpression="EmployeeName" HtmlEncode="true" />
<asp:BoundField DataField="DepartmentName" HeaderText="Department" SortExpression="DepartmentName" HtmlEncode="true" />
<asp:BoundField DataField="DesignationName" HeaderText="Designation" SortExpression="DesignationName" HtmlEncode="true" />
<asp:BoundField DataField="Month" HeaderText="Month" SortExpression="Month" HtmlEncode="true" />
<asp:BoundField DataField="Year" HeaderText="Year" SortExpression="Year" HtmlEncode="true" />
<asp:BoundField DataField="GeneratedOn" HeaderText="Generated On" SortExpression="GeneratedOn" HtmlEncode="true" DataFormatString="{0:dd MMM yyyy}" />
<asp:BoundField DataField="NetSalary" HeaderText="Net Salary" SortExpression="NetSalary" HtmlEncode="true" DataFormatString="{0:0.00}" />
<asp:TemplateField HeaderText="Status" SortExpression="Status">
<ItemTemplate>
<span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'><%#: Eval("Status") %>
</span>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Action">
<ItemTemplate>
<asp:LinkButton runat="server" Text="View Payslip" CommandName="ViewRecord" CommandArgument='<%# Eval("PayslipId") %>' CssClass="btn btn-sm btn-primary me-1 mb-1" CausesValidation="false" />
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
