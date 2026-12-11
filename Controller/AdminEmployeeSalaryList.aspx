<%@ Page Title="Employee Salary List" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminEmployeeSalaryList.aspx.cs"
    Inherits="HRMS.Controller.AdminEmployeeSalaryList" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder2"
    runat="server">

    Employee Salary List

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <link rel="stylesheet"
        href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .salary-page {
            padding-top: 20px;
        }

        .salary-page .btn-orange {
            background-color: #f26522;
            border: 1px solid #f26522;
            color: white;
            font-weight: 500;
        }

        .salary-page .btn-orange:hover {
            background-color: #dd5416;
            color: white;
        }

        .salary-page .salary-toolbar {
            display: flex;
            justify-content: flex-end;
            margin-bottom: 24px;
        }

        .salary-page .salary-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            padding: 18px 20px;
        }

        .salary-page .salary-filters {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
        }

        .salary-page .date-input {
            width: 145px;
        }

        .salary-page .sort-input {
            width: 160px;
        }

        .salary-page .salary-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
        }

        .salary-page .salary-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 600;
            padding: 11px 15px;
            border-bottom: 1px solid #1f2937;
            white-space: nowrap;
        }

        .salary-page .salary-table td {
            padding: 10px 15px;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
            white-space: nowrap;
            color: #6b7280;
        }

        .salary-page .employee-name {
            color: #111827;
            font-weight: 500;
        }

        .salary-page .employee-photo {
            width: 34px;
            height: 34px;
            object-fit: cover;
            border-radius: 50%;
        }

        .salary-page .default-avatar {
            font-size: 30px;
            color: #9ca3af;
        }

        .salary-page .action-icon {
            color: #374151;
            font-size: 15px;
            text-decoration: none;
            margin-right: 8px;
        }

        .salary-page .action-icon:hover {
            color: #f26522;
        }

        .salary-page .delete-icon:hover {
            color: #dc3545;
        }

        .salary-page .payslip-link {
            background: none;
            border: none;
            padding: 0;
            color: #1f2937;
            cursor: pointer;
            font-size: inherit;
        }

        .salary-page .payslip-link:hover {
            color: #f26522;
        }

        .salary-page .salary-table input[type="checkbox"] {
            accent-color: #f26522;
            cursor: pointer;
        }

        .salary-page .salary-pager a,
        .salary-page .salary-pager span {
            padding: 6px 12px;
        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="salary-page">

                <div class="salary-toolbar">

                    <button type="button"
                        class="btn btn-orange"
                        onclick="openBulkPayslip()">

                        Generate Payslips for Selected Employees

                    </button>

                </div>

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <div class="card">

                    <div class="card-header salary-header">

                        <h5 class="mb-0">
                            Employee Salary List
                        </h5>

                        <div class="salary-filters">

                            <asp:TextBox ID="txtStart"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control date-input"
                                ToolTip="Joining date from" />

                            <span> - </span>

                            <asp:TextBox ID="txtEnd"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control date-input"
                                ToolTip="Joining date to" />

                            <asp:DropDownList ID="ddlSort"
                                runat="server"
                                CssClass="form-select sort-input">

                                <asp:ListItem Value="Recent">
                                    Recently Added
                                </asp:ListItem>

                                <asp:ListItem Value="ASC">
                                    Ascending
                                </asp:ListItem>

                                <asp:ListItem Value="DESC">
                                    Descending
                                </asp:ListItem>

                                <asp:ListItem Value="LastMonth">
                                    Last Month
                                </asp:ListItem>

                                <asp:ListItem Value="Last7Days">
                                    Last 7 Days
                                </asp:ListItem>

                            </asp:DropDownList>

                            <asp:Button ID="btnSearch"
                                runat="server"
                                Text="Filter"
                                CssClass="btn btn-orange"
                                OnClick="btnSearch_Click"
                                CausesValidation="false" />

                            <div class="dropdown">

                                <button type="button"
                                    class="btn btn-light"
                                    data-bs-toggle="dropdown"
                                    title="More options">

                                    <i class="bi bi-three-dots-vertical"></i>

                                </button>

                                <div class="dropdown-menu dropdown-menu-end">

                                    <a href="AdminAddEmployeeSalary.aspx"
                                        class="dropdown-item">
                                        Add Employee Salary
                                    </a>

                                    <a href="AdminGeneratePayslips.aspx"
                                        class="dropdown-item">
                                        Generate Monthly Payslips
                                    </a>

                                    <button type="button"
                                        class="dropdown-item"
                                        data-bs-toggle="collapse"
                                        data-bs-target="#additionalFilters">

                                        Additional Filters

                                    </button>

                                    <asp:LinkButton ID="btnExport"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnExport_Click"
                                        CausesValidation="false">

                                        Export Excel (CSV)

                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnPrint"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnPrint_Click"
                                        CausesValidation="false">

                                        Print / Save as PDF

                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnReset"
                                        runat="server"
                                        CssClass="dropdown-item"
                                        OnClick="btnReset_Click"
                                        CausesValidation="false">

                                        Reset Filters

                                    </asp:LinkButton>

                                </div>

                            </div>

                        </div>

                    </div>

                    <div id="additionalFilters" class="collapse">

                        <div class="card-body border-bottom">

                            <div class="row align-items-end">

                                <div class="col-md-4 mb-2">

                                    <label class="form-label">
                                        Search Employee
                                    </label>

                                    <asp:TextBox ID="txtSearch"
                                        runat="server"
                                        CssClass="form-control"
                                        placeholder="Search employee" />

                                </div>

                                <div class="col-md-4 mb-2">

                                    <label class="form-label">
                                        Designation
                                    </label>

                                    <asp:DropDownList ID="ddlDesignation"
                                        runat="server"
                                        CssClass="form-select" />

                                </div>

                                <div class="col-md-2 mb-2">

                                    <label class="form-label">
                                        Rows Per Page
                                    </label>

                                    <asp:DropDownList ID="ddlSizegvSalaries"
                                        runat="server"
                                        AutoPostBack="true"
                                        CssClass="form-select"
                                        OnSelectedIndexChanged="ddlSizegvSalaries_Changed">

                                        <asp:ListItem Value="5">5</asp:ListItem>
                                        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                        <asp:ListItem Value="25">25</asp:ListItem>
                                        <asp:ListItem Value="50">50</asp:ListItem>

                                    </asp:DropDownList>

                                </div>

                            </div>

                        </div>

                    </div>

                    <div class="card-body">

                        <div class="table-responsive">

                            <asp:GridView ID="gvSalaries"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="table salary-table"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                EmptyDataText="No salary records found."
                                DataKeyNames="SalaryId,UserId"
                                AllowPaging="true"
                                PageSize="10"
                                UseAccessibleHeader="true"
                                OnPageIndexChanging="Grid_PageIndexChanging"
                                OnRowCommand="gvSalaries_RowCommand">

                                <PagerStyle CssClass="salary-pager"
                                    HorizontalAlign="Right" />

                                <Columns>

                                    <asp:TemplateField>

                                        <HeaderTemplate>

                                            <input type="checkbox"
                                                id="selectAllEmployees"
                                                aria-label="Select all employees"
                                                onclick="selectAllEmployees(this)" />

                                        </HeaderTemplate>

                                        <ItemTemplate>

                                            <asp:CheckBox ID="chkSelect"
                                                runat="server" />

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Emp ID">

                                        <ItemTemplate>

                                            Emp-<%#: Eval("UserId") %>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Name">

                                        <ItemTemplate>

                                            <div class="d-flex align-items-center gap-2">

                                                <asp:Image runat="server"
                                                    CssClass="employee-photo"
                                                    ImageUrl='<%# GetProfileUrl(Eval("ProfilePicture")) %>'
                                                    Visible='<%# GetProfileUrl(Eval("ProfilePicture")) != "" %>'
                                                    AlternateText="Employee" />

                                                <asp:PlaceHolder runat="server"
                                                    Visible='<%# GetProfileUrl(Eval("ProfilePicture")) == "" %>'>

                                                    <i class="bi bi-person-circle default-avatar"></i>

                                                </asp:PlaceHolder>

                                                <span class="employee-name">

                                                    <%#: Eval("EmployeeName") %>

                                                </span>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="Email"
                                        HeaderText="Email" />

                                    <asp:BoundField
                                        DataField="PhoneNumber"
                                        HeaderText="Phone" />

                                    <asp:BoundField
                                        DataField="DateOfJoining"
                                        HeaderText="Joining Date"
                                        DataFormatString="{0:dd MMM yyyy}" />

                                    <asp:TemplateField HeaderText="Salary">

                                        <ItemTemplate>

                                            $<%#: Eval("TotalSalary", "{0:0.00}") %>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="GeneratePayslip PDF">

                                        <ItemTemplate>

                                            <button type="button"
                                                class="payslip-link"
                                                onclick="openSinglePayslip(this)">

                                                GeneratePayslip PDF

                                            </button>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Actions">

                                        <ItemTemplate>

                                            <asp:LinkButton runat="server"
                                                CommandName="ViewRecord"
                                                CommandArgument='<%# Eval("SalaryId") %>'
                                                CssClass="action-icon"
                                                ToolTip="View Salary Details"
                                                CausesValidation="false">

                                                <i class="bi bi-eye"></i>

                                            </asp:LinkButton>

                                            <asp:LinkButton runat="server"
                                                CommandName="DeleteRecord"
                                                CommandArgument='<%# Eval("SalaryId") %>'
                                                CssClass="action-icon delete-icon"
                                                ToolTip="Delete Salary"
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Are you sure you want to delete this salary record?');">

                                                <i class="bi bi-trash"></i>

                                            </asp:LinkButton>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>

                </div>

                <asp:Panel ID="pnlDetails"
                    runat="server"
                    Visible="false">

                    <div class="card">

                        <div class="card-header">

                            <h5>Salary Details</h5>

                        </div>

                        <div class="card-body">

                            <asp:GridView ID="gvItems"
                                runat="server"
                                CssClass="table salary-table"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                EmptyDataText="No salary details found.">

                                <Columns>

                                    <asp:BoundField
                                        DataField="ItemType"
                                        HeaderText="Type" />

                                    <asp:BoundField
                                        DataField="ItemName"
                                        HeaderText="Description" />

                                    <asp:BoundField
                                        DataField="Amount"
                                        HeaderText="Amount"
                                        DataFormatString="{0:0.00}" />

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

                <div class="modal fade"
                    id="generatePayslipModal"
                    tabindex="-1"
                    aria-labelledby="payslipModalTitle"
                    aria-hidden="true">

                    <div class="modal-dialog modal-dialog-centered">

                        <div class="modal-content">

                            <div class="modal-header">

                                <h5 class="modal-title"
                                    id="payslipModalTitle">

                                    Generate Payslip

                                </h5>

                                <button type="button"
                                    class="btn-close"
                                    data-bs-dismiss="modal">
                                </button>

                            </div>

                            <div class="modal-body">

                                <div class="mb-3">

                                    <label class="form-label">
                                        Select Month
                                    </label>

                                    <asp:DropDownList ID="ddlMonth"
                                        runat="server"
                                        CssClass="form-select" />

                                </div>

                                <div class="mb-3">

                                    <label class="form-label">
                                        Select Year
                                    </label>

                                    <asp:DropDownList ID="ddlYear"
                                        runat="server"
                                        CssClass="form-select" />

                                </div>

                            </div>

                            <div class="modal-footer">

                                <button type="button"
                                    class="btn btn-light"
                                    data-bs-dismiss="modal">

                                    Cancel

                                </button>

                                <asp:Button ID="btnGenerate"
                                    runat="server"
                                    Text="Generate Payslip"
                                    CssClass="btn btn-orange"
                                    CausesValidation="false"
                                    OnClick="btnGenerate_Click" />

                            </div>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

    <script>

function getEmployeeCheckboxes() {

    return document.querySelectorAll(
        '#gvSalaries td input[type="checkbox"]'
    );

}

function selectAllEmployees(source) {

    var boxes = getEmployeeCheckboxes();

    for (var i = 0; i < boxes.length; i++) {

        boxes[i].checked = source.checked;

    }

}

function showPayslipModal() {

    var modal = document.getElementById(
        'generatePayslipModal'
    );

    bootstrap.Modal.getOrCreateInstance(modal).show();

}

function openBulkPayslip() {

    var boxes = getEmployeeCheckboxes();
    var selected = false;

    for (var i = 0; i < boxes.length; i++) {

        if (boxes[i].checked) {

            selected = true;
            break;

        }

    }

    if (!selected) {

        alert('Please select at least one employee.');
        return;

    }

    showPayslipModal();

}

function openSinglePayslip(button) {

    var boxes = getEmployeeCheckboxes();

    for (var i = 0; i < boxes.length; i++) {

        boxes[i].checked = false;

    }

    var header = document.getElementById(
        'selectAllEmployees'
    );

    if (header) {

        header.checked = false;

    }

    var row = button.closest('tr');

    row.querySelector(
        'input[type="checkbox"]'
    ).checked = true;

    showPayslipModal();

}

</script>

</asp:Content>