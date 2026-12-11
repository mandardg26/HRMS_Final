<%@ Page Title="Master Payroll" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminMasterPayroll.aspx.cs" Inherits="HRMS.Controller.AdminMasterPayroll" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Master Payroll
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet"
        href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .payroll-page .payroll-toolbar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
            margin-top: 24px;
            margin-bottom: 30px;
        }

        .payroll-page .payroll-menus {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .payroll-page .menu-button {
            background: #ffffff;
            border: 1px solid #e0e0e0;
            color: #212529;
            border-radius: 4px;
            padding: 8px 14px;
            font-size: 14px;
        }

        .payroll-page .menu-button.active-menu {
            background-color: #3b7280;
            border-color: #3b7280;
            color: #ffffff;
        }

        .payroll-page .dropdown-menu {
            min-width: 160px;
            padding: 8px;
        }

        .payroll-page .btn-orange {
            background-color: #f26522;
            border: 1px solid #f26522;
            color: #ffffff;
            border-radius: 4px;
            padding: 8px 14px;
            font-size: 14px;
            font-weight: 500;
        }

        .payroll-page .btn-orange:hover {
            background-color: #dc5719;
            border-color: #dc5719;
            color: #ffffff;
        }

        .payroll-page .payroll-table {
            width: 100%;
            border-collapse: collapse;
            background-color: #ffffff;
            margin-bottom: 0;
        }

        .payroll-page .payroll-table th {
            background-color: #e5e7eb !important;
            color: #111827;
            font-weight: 600;
            border-bottom: 1px solid #202c4b;
            padding: 9px 18px;
            font-size: 14px;
        }

        .payroll-page .payroll-table td {
            padding: 9px 18px;
            font-size: 14px;
            color: #646b72;
            border-bottom: 1px solid #eeeeee;
            vertical-align: middle;
        }

        .payroll-page .payroll-table th a {
            text-decoration: none;
            color: #111827;
        }

        .payroll-page .type-table th:first-child {
            width: 19%;
        }

        .payroll-page .type-table th:nth-child(2) {
            width: 54%;
        }

        .payroll-page .type-table th:last-child {
            width: 27%;
        }

        .payroll-page .action-icon {
            color: #202c4b;
            font-size: 14px;
            text-decoration: none;
            margin-right: 5px;
        }

        .payroll-page .edit-icon:hover {
            color: #f26522;
        }

        .payroll-page .delete-icon:hover {
            color: #dc3545;
        }

        .payroll-page .modal-title {
            color: #202c4b;
            font-weight: 600;
        }

        .payroll-page .form-control,
        .payroll-page .form-select {
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            min-height: 38px;
        }

        .payroll-page .hrms-pager a,
        .payroll-page .hrms-pager span {
            padding: 6px 10px;
        }

        .payroll-page .hrms-pager span {
            background-color: #f26522;
            color: white;
            border-radius: 4px;
        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="payroll-page">

                <asp:DropDownList
                    ID="ddlMode"
                    ClientIDMode="Static"
                    runat="server"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlMode_Changed"
                    Style="display:none;">

                    <asp:ListItem Value="EarningType">
                        Earning Types
                    </asp:ListItem>

                    <asp:ListItem Value="DeductionType">
                        Deduction Types
                    </asp:ListItem>

                    <asp:ListItem Value="Earning">
                        Earnings
                    </asp:ListItem>

                    <asp:ListItem Value="Deduction">
                        Deductions
                    </asp:ListItem>

                </asp:DropDownList>

                <div class="payroll-toolbar">

                    <div class="payroll-menus">

                        <div class="dropdown">

                            <button
                                type="button"
                                id="earningMenu"
                                class="btn menu-button dropdown-toggle"
                                data-bs-toggle="dropdown"
                                aria-expanded="false">

                                Earning

                            </button>

                            <ul class="dropdown-menu">

                                <li>
                                    <button
                                        type="button"
                                        class="dropdown-item"
                                        onclick="changePayrollMode('EarningType')">

                                        Earning type

                                    </button>
                                </li>

                                <li>
                                    <button
                                        type="button"
                                        class="dropdown-item"
                                        onclick="changePayrollMode('Earning')">

                                        Earning

                                    </button>
                                </li>

                            </ul>

                        </div>

                        <div class="dropdown">

                            <button
                                type="button"
                                id="deductionMenu"
                                class="btn menu-button dropdown-toggle"
                                data-bs-toggle="dropdown"
                                aria-expanded="false">

                                Deduction

                            </button>

                            <ul class="dropdown-menu">

                                <li>
                                    <button
                                        type="button"
                                        class="dropdown-item"
                                        onclick="changePayrollMode('DeductionType')">

                                        Deduction type

                                    </button>
                                </li>

                                <li>
                                    <button
                                        type="button"
                                        class="dropdown-item"
                                        onclick="changePayrollMode('Deduction')">

                                        Deduction

                                    </button>
                                </li>

                            </ul>

                        </div>

                    </div>

                    <button
                        type="button"
                        id="btnOpenType"
                        class="btn btn-orange"
                        onclick="openTypeModal(true)">

                        <i class="bi bi-plus-circle me-1"></i>

                        <span id="addTypeText">
                            Add Earning Type
                        </span>

                    </button>

                </div>

                <asp:Label
                    ID="lblMessage"
                    ClientIDMode="Static"
                    runat="server"
                    Visible="false">
                </asp:Label>

                <%-- EARNING TYPE AND DEDUCTION TYPE --%>

                <asp:Panel
                    ID="pnlTypes"
                    runat="server"
                    Visible="true">

                    <asp:DropDownList
                        ID="ddlSizegvTypes"
                        runat="server"
                        Style="display:none;"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSizegvTypes_Changed">

                        <asp:ListItem Value="10">10</asp:ListItem>
                        <asp:ListItem Value="25">25</asp:ListItem>
                        <asp:ListItem Value="50">50</asp:ListItem>

                    </asp:DropDownList>

                    <div class="table-responsive">

                        <asp:GridView
                            ID="gvTypes"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="table payroll-table type-table"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            DataKeyNames="TypeId"
                            EmptyDataText="No records found."
                            UseAccessibleHeader="true"
                            AllowPaging="false"
                            AllowSorting="true"
                            OnSorting="Grid_Sorting"
                            OnRowCommand="gvTypes_RowCommand">

                            <Columns>

                                <asp:BoundField
                                    DataField="TypeId"
                                    HeaderText="Id"
                                    SortExpression="TypeId"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="Name"
                                    HeaderText="Earning Type Name"
                                    SortExpression="Name"
                                    HtmlEncode="true" />

                                <asp:TemplateField HeaderText="Action">

                                    <ItemTemplate>

                                        <asp:LinkButton
                                            ID="btnEditType"
                                            runat="server"
                                            CssClass="action-icon edit-icon"
                                            CommandName="EditRecord"
                                            CommandArgument='<%# Eval("TypeId") %>'
                                            ToolTip="Edit"
                                            CausesValidation="false">

                                            <i class="bi bi-pencil-square"></i>

                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnDeleteType"
                                            runat="server"
                                            CssClass="action-icon delete-icon"
                                            CommandName="DeleteRecord"
                                            CommandArgument='<%# Eval("TypeId") %>'
                                            ToolTip="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this type?');">

                                            <i class="bi bi-trash"></i>

                                        </asp:LinkButton>

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                    <%-- ADD AND EDIT TYPE MODAL --%>

                    <div class="modal fade"
                        id="typeModal"
                        tabindex="-1"
                        aria-labelledby="typeModalTitle"
                        aria-hidden="true">

                        <div class="modal-dialog modal-dialog-centered">

                            <div class="modal-content">

                                <div class="modal-header">

                                    <h4
                                        class="modal-title"
                                        id="typeModalTitle">

                                        Add Earning Type

                                    </h4>

                                    <button
                                        type="button"
                                        class="btn-close"
                                        data-bs-dismiss="modal"
                                        aria-label="Close">
                                    </button>

                                </div>

                                <div class="modal-body">

                                    <div
                                        id="typeError"
                                        class="alert alert-danger"
                                        style="display:none;">
                                    </div>

                                    <asp:HiddenField
                                        ID="hfTypeId"
                                        ClientIDMode="Static"
                                        runat="server"
                                        Value="0" />

                                    <label
                                        class="form-label"
                                        for="txtTypeName"
                                        id="typeNameLabel">

                                        Earning Name

                                    </label>

                                    <asp:TextBox
                                        ID="txtTypeName"
                                        ClientIDMode="Static"
                                        runat="server"
                                        CssClass="form-control"
                                        MaxLength="100"
                                        placeholder="Enter Earning Type Name">
                                    </asp:TextBox>

                                </div>

                                <div class="modal-footer">

                                    <asp:Button
                                        ID="btnClearType"
                                        runat="server"
                                        Text="Cancel"
                                        CssClass="btn btn-white border"
                                        CausesValidation="false"
                                        OnClick="btnClearType_Click" />

                                    <asp:Button
                                        ID="btnSaveType"
                                        ClientIDMode="Static"
                                        runat="server"
                                        Text="Add Earning Type"
                                        CssClass="btn btn-orange"
                                        OnClick="btnSaveType_Click"
                                        CausesValidation="false"
                                        OnClientClick="return validateTypeName();" />

                                </div>

                            </div>

                        </div>

                    </div>

                </asp:Panel>

                <%-- EARNING AND DEDUCTION RULES --%>

                <asp:Panel
                    ID="pnlRules"
                    runat="server"
                    Visible="false">

                    <div class="card">

                        <div class="card-header">

                            <h5 class="mb-0">
                                Add / Edit Payroll Rule
                            </h5>

                        </div>

                        <div class="card-body">

                            <asp:HiddenField
                                ID="hfRuleId"
                                runat="server"
                                Value="0" />

                            <div class="row align-items-end">

                                <div class="col-lg-3 col-md-6 mb-3">

                                    <label class="form-label">
                                        Type
                                    </label>

                                    <asp:DropDownList
                                        ID="ddlRuleType"
                                        runat="server"
                                        CssClass="form-select">
                                    </asp:DropDownList>

                                </div>

                                <div class="col-lg-3 col-md-6 mb-3">

                                    <label class="form-label">
                                        Department
                                    </label>

                                    <asp:DropDownList
                                        ID="ddlDepartment"
                                        runat="server"
                                        CssClass="form-select"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlDepartment_Changed">
                                    </asp:DropDownList>

                                </div>

                                <div class="col-lg-3 col-md-6 mb-3">

                                    <label class="form-label">
                                        Designation
                                    </label>

                                    <asp:DropDownList
                                        ID="ddlDesignation"
                                        runat="server"
                                        CssClass="form-select">
                                    </asp:DropDownList>

                                </div>

                                <div class="col-lg-3 col-md-6 mb-3">

                                    <label class="form-label">
                                        Percentage (%)
                                    </label>

                                    <asp:TextBox
                                        ID="txtPercentage"
                                        runat="server"
                                        CssClass="form-control"
                                        TextMode="Number"
                                        step="0.01"
                                        min="0"
                                        max="100">
                                    </asp:TextBox>

                                </div>

                            </div>

                            <div class="d-flex gap-2">

                                <asp:Button
                                    ID="btnSaveRule"
                                    runat="server"
                                    Text="Save Rule"
                                    CssClass="btn btn-orange"
                                    CausesValidation="false"
                                    OnClick="btnSaveRule_Click" />

                                <asp:Button
                                    ID="btnClearRule"
                                    runat="server"
                                    Text="Clear"
                                    CssClass="btn btn-light"
                                    CausesValidation="false"
                                    OnClick="btnClearRule_Click" />

                            </div>

                        </div>

                    </div>

                    <div class="card">

                        <div class="card-header">

                            <h5 class="mb-0">
                                Payroll Rules
                            </h5>

                        </div>

                        <div class="card-body">

                            <div class="d-flex align-items-center gap-2 mb-3">

                                <span>Show</span>

                                <asp:DropDownList
                                    ID="ddlSizegvRules"
                                    runat="server"
                                    CssClass="form-select w-auto"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlSizegvRules_Changed">

                                    <asp:ListItem Value="5">5</asp:ListItem>

                                    <asp:ListItem
                                        Value="10"
                                        Selected="true">
                                        10
                                    </asp:ListItem>

                                    <asp:ListItem Value="25">25</asp:ListItem>
                                    <asp:ListItem Value="50">50</asp:ListItem>

                                </asp:DropDownList>

                                <span>entries</span>

                            </div>

                            <div class="table-responsive">

                                <asp:GridView
                                    ID="gvRules"
                                    runat="server"
                                    CssClass="table payroll-table"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    DataKeyNames="RuleId"
                                    EmptyDataText="No records found."
                                    AllowPaging="true"
                                    PageSize="10"
                                    AllowSorting="true"
                                    OnPageIndexChanging="Grid_PageIndexChanging"
                                    OnSorting="Grid_Sorting"
                                    OnRowCommand="gvRules_RowCommand">

                                    <PagerStyle
                                        CssClass="hrms-pager"
                                        HorizontalAlign="Right" />

                                    <Columns>

                                        <asp:BoundField
                                            DataField="RuleId"
                                            HeaderText="Id"
                                            SortExpression="RuleId" />

                                        <asp:BoundField
                                            DataField="Name"
                                            HeaderText="Type"
                                            SortExpression="Name" />

                                        <asp:BoundField
                                            DataField="DepartmentName"
                                            HeaderText="Department"
                                            SortExpression="DepartmentName" />

                                        <asp:BoundField
                                            DataField="DesignationName"
                                            HeaderText="Designation"
                                            SortExpression="DesignationName" />

                                        <asp:BoundField
                                            DataField="Percentage"
                                            HeaderText="Percentage (%)"
                                            DataFormatString="{0:0.00}"
                                            SortExpression="Percentage" />

                                        <asp:TemplateField HeaderText="Action">

                                            <ItemTemplate>

                                                <asp:LinkButton
                                                    ID="btnEditRule"
                                                    runat="server"
                                                    CssClass="action-icon edit-icon"
                                                    CommandName="EditRecord"
                                                    CommandArgument='<%# Eval("RuleId") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Edit">

                                                    <i class="bi bi-pencil-square"></i>

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    ID="btnDeleteRule"
                                                    runat="server"
                                                    CssClass="action-icon delete-icon"
                                                    CommandName="DeleteRecord"
                                                    CommandArgument='<%# Eval("RuleId") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Delete"
                                                    OnClientClick="return confirm('Are you sure you want to delete this rule?');">

                                                    <i class="bi bi-trash"></i>

                                                </asp:LinkButton>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>

                            </div>

                        </div>

                    </div>

                </asp:Panel>

            </div>

        </div>

    </div>

    <script>

function changePayrollMode(mode) {

    var ddl = document.getElementById("ddlMode");

    if (ddl.value === mode) {
        return;
    }

    ddl.value = mode;

    __doPostBack(ddl.name, "");

}

function getTypeName() {

    var mode = document.getElementById("ddlMode").value;

    if (mode === "DeductionType") {
        return "Deduction";
    }

    return "Earning";

}

function openTypeModal(isNew) {

    var hiddenId = document.getElementById("hfTypeId");

    var typeName = document.getElementById("txtTypeName");

    var error = document.getElementById("typeError");

    if (isNew) {

        hiddenId.value = "0";

        typeName.value = "";

        error.style.display = "none";

    }

    var name = getTypeName();

    var action = hiddenId.value === "0"
        ? "Add"
        : "Edit";

    document.getElementById("typeModalTitle").innerText =
        action + " " + name + " Type";

    document.getElementById("typeNameLabel").innerText =
        name + " Name";

    typeName.placeholder =
        "Enter " + name + " Type Name";

    document.getElementById("btnSaveType").value =
        action + " " + name + " Type";

    var modal = bootstrap.Modal.getOrCreateInstance(
        document.getElementById("typeModal")
    );

    modal.show();

}

function validateTypeName() {

    var name = document.getElementById("txtTypeName").value;

    var error = document.getElementById("typeError");

    if (name.trim() === "") {

        error.innerText = "Please enter a type name.";

        error.style.display = "block";

        return false;

    }

    error.style.display = "none";

    return true;

}

document.addEventListener("DOMContentLoaded", function () {

    var mode = document.getElementById("ddlMode").value;

    var isType =
        mode === "EarningType" ||
        mode === "DeductionType";

    var isEarning =
        mode === "EarningType" ||
        mode === "Earning";

    if (isEarning) {

        document.getElementById("earningMenu")
            .classList.add("active-menu");

    }
    else {

        document.getElementById("deductionMenu")
            .classList.add("active-menu");

    }

    var addButton = document.getElementById("btnOpenType");

    if (!isType) {

        addButton.style.display = "none";

        return;

    }

    var name = getTypeName();

    document.getElementById("addTypeText").innerText =
        "Add " + name + " Type";

    var grid = document.getElementById("gvTypes");

    if (grid) {

        var header = grid.querySelector(
            "tr th:nth-child(2)"
        );

        if (header) {

            var link = header.querySelector("a");

            if (link) {

                link.innerText = name + " Type Name";

            }
            else {

                header.innerText = name + " Type Name";

            }

        }

    }

    var hiddenId = document.getElementById("hfTypeId");

    var typeName = document.getElementById("txtTypeName");

    var message = document.getElementById("lblMessage");

    var hasError =
        message &&
        message.classList.contains("alert-danger");

    if (hiddenId.value !== "0" ||
        (hasError && typeName.value.trim() !== "")) {

        openTypeModal(false);

        if (hasError) {

            var error = document.getElementById("typeError");

            error.innerText = message.innerText;

            error.style.display = "block";

        }

    }

    document.getElementById("typeModal")
        .addEventListener("hidden.bs.modal", function () {

            hiddenId.value = "0";

            typeName.value = "";

            document.getElementById("typeError")
                .style.display = "none";

        });

});

</script>

</asp:Content>