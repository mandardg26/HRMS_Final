<%@ Page Title="Salary Payslip" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="EmployeePayslipView.aspx.cs" Inherits="HRMS.Controller.EmployeePayslipView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">Salary Payslip</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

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
            <h2 class="mb-1">Salary Payslip</h2>
            <nav>
<ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">
<a href="UserMaster.aspx">
<i class="ti ti-smart-home">
</i>
</a>
</li>
                <li class="breadcrumb-item">Payroll</li>
                <li class="breadcrumb-item active">Salary Payslip</li>
            </ol>
</nav>
        </div>
        <div class="d-flex align-items-center flex-wrap hrms-no-print">
<div class="d-flex flex-wrap align-items-center mb-2">
<a href="EmployeePayslip.aspx" class="btn btn-light me-2 mb-2">Back</a>
<button type="button" class="btn btn-primary mb-2" onclick="window.print()">Print / Save PDF</button>
</div>
</div>
    </div>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <asp:Panel ID="pnlPayslip" runat="server" Visible="false">
<div class="card">
<div class="card-header">
<h5 class="mb-0">Salary Payslip</h5>
</div>
<div class="card-body">
 <div class="text-center mb-4">
<h3>Salary Payslip</h3>
<p>For <asp:Label ID="lblMonth" runat="server" CssClass="" Text="" /> <asp:Label ID="lblYear" runat="server" CssClass="" Text="" />
</p>
</div>
 <div class="row border-bottom pb-3 mb-3">
<div class="col-md-6">
<h5>From:</h5>
<h4>
<asp:Label ID="lblOrg" runat="server" CssClass="" Text="" />
</h4>
<p>
<asp:Label ID="lblAddress" runat="server" CssClass="" Text="" />
</p>
<p>
<asp:Label ID="lblOrgEmail" runat="server" CssClass="" Text="" />
</p>
<p>
<asp:Label ID="lblOrgPhone" runat="server" CssClass="" Text="" />
</p>
</div>
 <div class="col-md-6">
<h5>To:</h5>
<h4>
<asp:Label ID="lblName" runat="server" CssClass="" Text="" />
</h4>
<p>
<asp:Label ID="lblDesignation" runat="server" CssClass="" Text="" />
</p>
<p>
<asp:Label ID="lblEmail" runat="server" CssClass="" Text="" />
</p>
</div>
</div>
 <div class="row mb-3">
<div class="col-md-4">Total Working Hours: <strong>
<asp:Label ID="lblStandard" runat="server" CssClass="" Text="" />
</strong>
</div>
<div class="col-md-4">Worked Hours: <strong>
<asp:Label ID="lblWorked" runat="server" CssClass="" Text="" />
</strong>
</div>
<div class="col-md-4">Hourly Rate: <strong>
<asp:Label ID="lblRate" runat="server" CssClass="" Text="" />
</strong>
</div>
</div>
 <div class="row">
<div class="col-md-6">
<h5>Earnings</h5>
<div class="table-responsive">
<asp:GridView ID="gvEarnings" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No records found." UseAccessibleHeader="true">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="hrms-pager" HorizontalAlign="Right" />
<Columns>
<asp:BoundField DataField="ItemName" HeaderText="Description" SortExpression="ItemName" HtmlEncode="true" />
<asp:BoundField DataField="Amount" HeaderText="Amount" SortExpression="Amount" HtmlEncode="true" DataFormatString="{0:0.00}" />
</Columns>
</asp:GridView>
</div>
<p class="text-end fw-bold">Total: <asp:Label ID="lblEarn" runat="server" CssClass="" Text="" />
</p>
</div>
 <div class="col-md-6">
<h5>Deductions</h5>
<div class="table-responsive">
<asp:GridView ID="gvDeductions" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No records found." UseAccessibleHeader="true">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="hrms-pager" HorizontalAlign="Right" />
<Columns>
<asp:BoundField DataField="ItemName" HeaderText="Description" SortExpression="ItemName" HtmlEncode="true" />
<asp:BoundField DataField="Amount" HeaderText="Amount" SortExpression="Amount" HtmlEncode="true" DataFormatString="{0:0.00}" />
</Columns>
</asp:GridView>
</div>
<p class="text-end fw-bold">Total: <asp:Label ID="lblDeduct" runat="server" CssClass="" Text="" />
</p>
</div>
</div>
 <div class="border-top pt-3 text-end">
<h4>Net Salary: <asp:Label ID="lblNet" runat="server" CssClass="" Text="" />
</h4>
</div>
 </div>
</div>
</asp:Panel>
</div>

<script>
function hrmsSelectAll(source) {
    var boxes = source.closest('table').querySelectorAll('tbody input[type="checkbox"]');
    for (var i = 0; i < boxes.length; i++) boxes[i].checked = source.checked;
}
</script>
</asp:Content>
