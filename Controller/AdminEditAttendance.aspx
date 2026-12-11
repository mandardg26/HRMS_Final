<%@ Page Title="Edit Attendance" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminEditAttendance.aspx.cs" Inherits="HRMS.Controller.AdminEditAttendance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Edit Attendance</asp:Content>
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
            <h2 class="mb-1">Edit Attendance</h2>
            <nav>
<ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">
<a href="Admin.aspx">
<i class="ti ti-smart-home">
</i>
</a>
</li>
                <li class="breadcrumb-item">Attendance</li>
                <li class="breadcrumb-item active">Edit Attendance</li>
            </ol>
</nav>
        </div>
        <div class="d-flex align-items-center flex-wrap hrms-no-print">
</div>
    </div>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card">
<div class="card-header">
<h5 class="mb-0">Edit Attendance</h5>
</div>
<div class="card-body">
<asp:HiddenField ID="hfId" runat="server" Value="0" />
<div class="row align-items-end">
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtDate">Date</label>
<asp:TextBox ID="txtDate" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="Date" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtCheckIn">Check In</label>
<asp:TextBox ID="txtCheckIn" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="DateTimeLocal" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtLunchIn">Lunch In</label>
<asp:TextBox ID="txtLunchIn" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="DateTimeLocal" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtLunchOut">Lunch Out</label>
<asp:TextBox ID="txtLunchOut" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="DateTimeLocal" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="txtCheckOut">Check Out</label>
<asp:TextBox ID="txtCheckOut" ClientIDMode="Static" runat="server" CssClass="form-control" TextMode="DateTimeLocal" placeholder=""  />
</div>
<div class="col-lg-3 col-md-6 mb-3">
<label class="form-label" for="ddlStatus">Status</label>
<asp:DropDownList ID="ddlStatus" ClientIDMode="Static" runat="server" CssClass="form-select">
<asp:ListItem Value="Present">Present</asp:ListItem>
<asp:ListItem Value="Absent">Absent</asp:ListItem>
<asp:ListItem Value="Half Day">Half Day</asp:ListItem>
<asp:ListItem Value="On Leave">On Leave</asp:ListItem>
</asp:DropDownList>
</div>
</div>
<div class="d-flex flex-wrap align-items-center mb-2">
<asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-primary me-2 mb-2" OnClick="btnSave_Click" CausesValidation="false" />
<a href="AdminAttendance.aspx" class="btn btn-light me-2 mb-2">Cancel</a>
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
