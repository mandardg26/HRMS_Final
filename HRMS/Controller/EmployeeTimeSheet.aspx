<%@ Page Title="Timesheets" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="EmployeeTimeSheet.aspx.cs" Inherits="HRMS.Controller.EmployeeTimeSheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Timesheets
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .timesheet-page .page-title {
            font-size: 24px;
            font-weight: 600;
            color: #202c4b;
        }

        .timesheet-page .card {
            background-color: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }

        .timesheet-page .card-header {
            padding: 16px 20px;
            background-color: #ffffff;
            border-bottom: 1px solid #e5e7eb;
        }

        .timesheet-page .card-header h5 {
            color: #202c4b;
            font-size: 16px;
            font-weight: 600;
        }

        .timesheet-orange {
            background-color: #f26522 !important;
            border: 1px solid #f26522 !important;
            color: white !important;
        }

        .timesheet-orange:hover {
            background-color: #df5517 !important;
        }

        .period-button {
            border: 1px solid #387785;
            color: #387785;
            background-color: transparent;
            border-radius: 4px;
            padding: 8px 15px;
            font-size: 14px;
        }

        .period-button:hover,
        .period-active {
            color: white !important;
            background-color: #387785 !important;
        }

        .approval-button {
            border: 1px solid #f26522;
            background-color: transparent;
            color: #f26522;
            border-radius: 4px;
            font-size: 14px;
            padding: 8px 15px;
        }

        .approval-button:hover:not(:disabled) {
            background-color: #f26522;
            color: white;
        }

        .approval-button:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }

        .timesheet-search {
            width: 180px;
            height: 37px;
            font-size: 13px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            padding: 6px 10px;
        }

        .timesheet-sort {
            width: 120px;
            height: 37px;
            font-size: 13px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
        }

        .timesheet-controls {
            padding: 16px 14px;
            display: flex;
            align-items: center;
            gap: 6px;
            color: #646b72;
            font-size: 14px;
        }

        .timesheet-size {
            width: 65px;
            height: 40px;
            font-size: 13px;
        }

        .timesheet-table {
            width: 100%;
            margin-bottom: 0;
        }

        .timesheet-table th {
            padding: 12px 20px !important;
            background-color: #e5e7eb !important;
            border-bottom: 1px solid #202c4b !important;
            color: #202c4b;
            font-size: 14px;
            font-weight: 600;
            white-space: nowrap;
        }

        .timesheet-table td {
            padding: 10px 20px !important;
            border-bottom: 1px solid #e5e7eb;
            color: #646b72;
            font-size: 14px;
            vertical-align: middle;
            white-space: nowrap;
        }

        .timesheet-table input[type="checkbox"] {
            width: 13px;
            height: 13px;
            cursor: pointer;
            accent-color: #f26522;
        }

        .timesheet-table input[type="checkbox"]:disabled {
            cursor: not-allowed;
        }

        .timesheet-employee {
            display: flex;
            align-items: center;
            gap: 10px;
            color: #202c4b;
            font-weight: 500;
        }

        .timesheet-avatar {
            width: 32px;
            height: 32px;
            background-color: #f1f2f4;
            color: #9ca3af;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
        }

        .timesheet-table .badge {
            font-size: 11px;
            font-weight: 600;
            padding: 4px 8px;
            border-radius: 4px;
        }

        .timesheet-table .bg-success {
            background-color: #03c95a !important;
        }

        .timesheet-table .bg-danger {
            background-color: #e70d0d !important;
        }

        .badge-dot {
            width: 5px;
            height: 5px;
            border-radius: 50%;
            display: inline-block;
            background-color: white;
            vertical-align: middle;
            margin-right: 4px;
        }

        .timesheet-footer {
            padding: 16px 20px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            color: #646b72;
            font-size: 14px;
        }

        .timesheet-pagination {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .timesheet-pagination a {
            color: #646b72;
            text-decoration: none;
        }

        .timesheet-pagination .aspNetDisabled {
            opacity: 0.5;
            pointer-events: none;
        }

        .timesheet-current-page {
            border: 1px solid #aaa;
            background-color: #f5f5f5;
            padding: 7px 12px;
            min-width: 38px;
            text-align: center;
        }

    </style>

    <div class="timesheet-page">

        <div class="d-flex align-items-center justify-content-between flex-wrap gap-2 mb-4">

            <h2 class="page-title mb-0">
                Timesheets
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

                    </ul>

                </div>

                <button type="button"
                    class="btn timesheet-orange"
                    data-bs-toggle="modal"
                    data-bs-target="#addTimesheetModal">

                    Add Timesheet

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


        <div class="d-flex align-items-center flex-wrap gap-2 mb-4">

            <asp:Button
                ID="btnAll"
                runat="server"
                Text="All"
                CssClass="btn period-button"
                OnClick="btnAll_Click"
                CausesValidation="false" />

            <asp:Button
                ID="btnWeekly"
                runat="server"
                Text="Weekly"
                CssClass="btn period-button"
                OnClick="btnWeekly_Click"
                CausesValidation="false" />

            <asp:Button
                ID="btnMonthly"
                runat="server"
                Text="Monthly"
                CssClass="btn period-button"
                OnClick="btnMonthly_Click"
                CausesValidation="false" />

            <asp:Button
                ID="btnSubmit"
                runat="server"
                ClientIDMode="Static"
                Text="Send for Approval"
                CssClass="btn approval-button"
                OnClick="btnSubmit_Click"
                OnClientClick="return confirm('Send selected timesheets for approval?');"
                CausesValidation="false" />

        </div>


        <asp:Label
            ID="lblMessage"
            runat="server"
            Visible="false">
        </asp:Label>


        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap gap-3">

                <h5 class="mb-0">
                    Timesheet
                </h5>

                <div class="d-flex align-items-center gap-3">

                    <asp:Panel
                        ID="pnlSearch"
                        runat="server"
                        DefaultButton="btnSearch">

                        <asp:TextBox
                            ID="txtSearch"
                            runat="server"
                            CssClass="timesheet-search"
                            placeholder="Search by project Name"
                            MaxLength="100"
                            AutoPostBack="true"
                            OnTextChanged="btnSearch_Click" />

                        <asp:Button
                            ID="btnSearch"
                            runat="server"
                            Text="Search"
                            Style="display:none;"
                            OnClick="btnSearch_Click"
                            CausesValidation="false" />

                    </asp:Panel>

                    <asp:DropDownList
                        ID="ddlSort"
                        runat="server"
                        CssClass="form-select timesheet-sort"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSort_Changed">

                        <asp:ListItem Value="">Sort By</asp:ListItem>

                        <asp:ListItem Value="ASC">Ascending</asp:ListItem>

                        <asp:ListItem Value="DESC">Descending</asp:ListItem>

                    </asp:DropDownList>

                </div>

            </div>


            <div class="timesheet-controls">

                <label>Show</label>

                <asp:DropDownList
                    ID="ddlSizegvTimesheets"
                    runat="server"
                    CssClass="form-select timesheet-size"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlSizegvTimesheets_Changed">

                    <asp:ListItem Value="5" Selected="True">5</asp:ListItem>

                    <asp:ListItem Value="10">10</asp:ListItem>

                    <asp:ListItem Value="25">25</asp:ListItem>

                    <asp:ListItem Value="50">50</asp:ListItem>

                </asp:DropDownList>

                <label>entries</label>

            </div>


            <div class="table-responsive"
                onchange="updateTimesheetSelection();">

                <asp:GridView
                    ID="gvTimesheets"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="table timesheet-table"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    DataKeyNames="TimesheetId"
                    AllowPaging="true"
                    PageSize="5"
                    ShowHeaderWhenEmpty="true"
                    EmptyDataText="No timesheets found."
                    UseAccessibleHeader="true">

                    <PagerSettings Visible="false" />

                    <Columns>

                        <asp:TemplateField>

                            <HeaderTemplate>

                                <input type="checkbox"
                                    id="timesheetSelectAll"
                                    aria-label="Select all eligible timesheets"
                                    onchange="selectTimesheets();" />

                            </HeaderTemplate>

                            <ItemTemplate>

                                <asp:CheckBox
                                    ID="chkSelect"
                                    runat="server"
                                    Enabled='<%# CanSubmit(Eval("Status")) %>' />

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Employee">

                            <ItemTemplate>

                                <div class="timesheet-employee">

                                    <span class="timesheet-avatar">

                                        <i class="bi bi-person-circle"></i>

                                    </span>

                                    <%#: Eval("EmployeeName") %>

                                </div>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:BoundField
                            DataField="ProjectName"
                            HeaderText="Project" />


                        <asp:BoundField
                            DataField="Date"
                            HeaderText="Date"
                            DataFormatString="{0:dd/MM/yyyy}" />


                        <asp:BoundField
                            DataField="WorkHours"
                            HeaderText="Worked Hours" />


                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <span class='<%# HRMS.ModuleTools.StatusClass(Eval("Status")) %>'>

                                    <span class="badge-dot"></span>

                                    <%#: Eval("Status") %>

                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>


            <div class="timesheet-footer">

                <asp:Label
                    ID="lblEntries"
                    runat="server"
                    Text="Showing 0 to 0 of 0 entries" />

                <div class="timesheet-pagination">

                    <asp:LinkButton
                        ID="btnPrevious"
                        runat="server"
                        Text="Previous"
                        OnClick="btnPrevious_Click"
                        CausesValidation="false" />

                    <asp:Label
                        ID="lblCurrentPage"
                        runat="server"
                        Text="1"
                        CssClass="timesheet-current-page" />

                    <asp:LinkButton
                        ID="btnNext"
                        runat="server"
                        Text="Next"
                        OnClick="btnNext_Click"
                        CausesValidation="false" />

                </div>

            </div>

        </div>


        <!-- Add Timesheet Modal -->

        <div class="modal fade"
            id="addTimesheetModal"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-dialog-centered">

                <div class="modal-content">

                    <div class="modal-header">

                        <h4 class="modal-title">
                            Add Today's Work
                        </h4>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal"
                            aria-label="Close">
                        </button>

                    </div>

                    <div class="modal-body">

                        <asp:Label
                            ID="lblAddError"
                            runat="server"
                            Visible="false"
                            CssClass="alert alert-danger d-block" />


                        <div class="mb-3">

                            <label class="form-label" for="ddlAddProject">
                                Project
                            </label>

                            <asp:DropDownList
                                ID="ddlAddProject"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="form-select" />

                        </div>


                        <div class="mb-3">

                            <label class="form-label" for="txtDate">
                                Date
                            </label>

                            <asp:TextBox
                                ID="txtDate"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>


                        <div class="mb-3">

                            <label class="form-label" for="txtHours">
                                Hours
                            </label>

                            <asp:TextBox
                                ID="txtHours"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Number"
                                CssClass="form-control"
                                min="1"
                                max="24"
                                step="1"
                                placeholder="Enter worked hours" />

                        </div>

                    </div>

                    <div class="modal-footer">

                        <button type="button"
                            class="btn btn-light"
                            data-bs-dismiss="modal">

                            Cancel

                        </button>

                        <asp:Button
                            ID="btnAdd"
                            runat="server"
                            Text="Add"
                            CssClass="btn timesheet-orange"
                            OnClick="btnAdd_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </div>

        </div>

    </div>


    <script>

function selectTimesheets() {

    var header =
        document.getElementById("timesheetSelectAll");

    if (!(header instanceof HTMLInputElement)) {
        return;
    }

    var boxes = document.querySelectorAll(
        "#gvTimesheets input[type='checkbox']:not(#timesheetSelectAll):enabled"
    );

    for (var i = 0; i < boxes.length; i++) {

        var box = boxes[i];

        if (box instanceof HTMLInputElement) {

            box.checked = header.checked;

        }

    }

    updateTimesheetSelection();

}


function updateTimesheetSelection() {

    var selected = document.querySelectorAll(
        "#gvTimesheets input[type='checkbox']:not(#timesheetSelectAll):enabled:checked"
    );

    var boxes = document.querySelectorAll(
        "#gvTimesheets input[type='checkbox']:not(#timesheetSelectAll):enabled"
    );

    var submitButton =
        document.getElementById("btnSubmit");

    var header =
        document.getElementById("timesheetSelectAll");

    if (submitButton instanceof HTMLInputElement) {

        submitButton.disabled = selected.length === 0;

    }

    if (header instanceof HTMLInputElement) {

        header.checked =
            boxes.length > 0 &&
            selected.length === boxes.length;

        header.indeterminate =
            selected.length > 0 &&
            selected.length < boxes.length;

        header.disabled = boxes.length === 0;

    }

}

window.addEventListener(
    "load",
    updateTimesheetSelection
);

</script>

</asp:Content>