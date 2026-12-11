
<%@ Page Title="Manage Leave Settings" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageLeaveSettings.aspx.cs" Inherits="HRMS.Controller.AdminManageLeaveSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    Manage Leave Settings

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>

        .leave-settings-page .settings-heading {
            font-weight: 600;
            color: #111827;
            margin-bottom: 24px;
        }

        .leave-settings-page .settings-table,
        .leave-settings-page .settings-table tbody {
            display: block;
            width: 100%;
            border: none;
        }

        .leave-settings-page .settings-table tbody {
            display: flex;
            flex-wrap: wrap;
            gap: 24px;
        }

        .leave-settings-page .settings-table tr {
            display: block;
            width: calc((100% - 48px) / 3);
            border: none;
        }

        .leave-settings-page .settings-table td {
            display: block;
            padding: 0;
            border: none;
            width: 100%;
        }

        .leave-settings-page .leave-setting-card {
            background-color: #ffffff;
            border: 1px solid #dddddd;
            border-radius: 4px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.06);
            padding: 22px 20px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
        }

        .leave-settings-page .leave-type {
            display: flex;
            align-items: center;
            gap: 5px;
            color: #111827;
            font-weight: 600;
        }

        .leave-settings-page .leave-name {
            font-size: 14px;
        }

        .leave-settings-page .toggle-switch {
            display: inline-block;
            position: relative;
            width: 36px;
            height: 18px;
            border-radius: 20px;
            flex-shrink: 0;
            text-decoration: none;
            transition: background-color 0.2s;
        }

        .leave-settings-page .toggle-switch::before {
            content: "";
            position: absolute;
            width: 12px;
            height: 12px;
            top: 2px;
            left: 3px;
            border-radius: 50%;
            transition: 0.2s;
        }

        .leave-settings-page .toggle-active {
            background-color: #F26522;
            border: 1px solid #F26522;
        }

        .leave-settings-page .toggle-active::before {
            background-color: white;
            transform: translateX(16px);
        }

        .leave-settings-page .toggle-inactive {
            background-color: #f5f5f5;
            border: 1px solid #dddddd;
        }

        .leave-settings-page .toggle-inactive::before {
            background-color: #bcbcbc;
        }

        .leave-settings-page .custom-policy {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            color: #111827;
            font-size: 14px;
            font-weight: 400;
            white-space: nowrap;
        }

        .leave-settings-page .custom-policy:hover {
            color: #F26522;
        }

        .leave-settings-page .policy-text {
            text-decoration: underline;
        }

        .leave-settings-page .btn-orange {
            background-color: #F26522;
            border: 1px solid #F26522;
            color: white;
        }

        .leave-settings-page .btn-orange:hover {
            background-color: #df5618;
            color: white;
        }

        .leave-settings-page .policy-card {
            background-color: white;
            border: 1px solid #dddddd;
            border-radius: 4px;
            padding: 24px;
            margin-bottom: 24px;
        }

        @media (max-width: 1199px) {

            .leave-settings-page .settings-table tr {
                width: calc((100% - 24px) / 2);
            }

        }

        @media (max-width: 767px) {

            .leave-settings-page .settings-table tr {
                width: 100%;
            }

        }

    </style>

    <div class="page-wrapper">

        <div class="content leave-settings-page">

            <h2 class="settings-heading">
                Manage Leave Settings
            </h2>

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false">
            </asp:Label>

            <div id="policyPanel"
                class="policy-card"
                style="display:none;">

                <h4 class="mb-3">
                    Custom Policy
                </h4>

                <asp:HiddenField
                    ID="hfId"
                    ClientIDMode="Static"
                    runat="server"
                    Value="0" />

                <div class="mb-3">

                    <label class="form-label" for="txtName">
                        Leave Type
                    </label>

                    <asp:TextBox
                        ID="txtName"
                        ClientIDMode="Static"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="100">
                    </asp:TextBox>

                </div>

                <div class="mb-3">

                    <label class="form-label" for="ddlStatus">
                        Status
                    </label>

                    <asp:DropDownList
                        ID="ddlStatus"
                        ClientIDMode="Static"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Value="Active">Active</asp:ListItem>
                        <asp:ListItem Value="Inactive">Inactive</asp:ListItem>

                    </asp:DropDownList>

                </div>

                <asp:Button
                    ID="btnSave"
                    runat="server"
                    Text="Save Settings"
                    CssClass="btn btn-orange me-2"
                    OnClick="btnSave_Click"
                    CausesValidation="false" />

                <asp:Button
                    ID="btnClear"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn btn-light"
                    OnClick="btnClear_Click"
                    CausesValidation="false" />

            </div>

            <asp:GridView
                ID="gvTypes"
                runat="server"
                ClientIDMode="Static"
                CssClass="settings-table"
                AutoGenerateColumns="false"
                GridLines="None"
                ShowHeader="false"
                DataKeyNames="LeaveTypeId"
                AllowPaging="false"
                AllowSorting="false"
                EmptyDataText="No leave types available."
                OnRowCommand="gvTypes_RowCommand">

                <Columns>

                    <asp:TemplateField>

                        <ItemTemplate>

                            <div class="leave-setting-card">

                                <div class="leave-type">

                                    <asp:LinkButton
                                        runat="server"
                                        CommandName="Toggle"
                                        CommandArgument='<%# Eval("LeaveTypeId") %>'
                                        CssClass='<%# Convert.ToString(Eval("Status")) == "Active" ? "toggle-switch toggle-active" : "toggle-switch toggle-inactive" %>'
                                        ToolTip='<%# Convert.ToString(Eval("Status")) == "Active" ? "Disable Leave Type" : "Enable Leave Type" %>'
                                        CausesValidation="false">

                                    </asp:LinkButton>

                                    <span class="leave-name">

                                        <%#: Eval("LeaveType") %>

                                    </span>

                                </div>

                                <asp:LinkButton
                                    runat="server"
                                    CommandName="EditRecord"
                                    CommandArgument='<%# Eval("LeaveTypeId") %>'
                                    CssClass="custom-policy"
                                    CausesValidation="false">

                                    <span class="policy-text">
                                        Custom Policy
                                    </span>

                                    <i class="bi bi-gear"></i>

                                </asp:LinkButton>

                            </div>

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

            <asp:DropDownList
                ID="ddlSizegvTypes"
                runat="server"
                Visible="false"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlSizegvTypes_Changed">

                <asp:ListItem Value="5">5</asp:ListItem>
                <asp:ListItem Value="10" Selected="true">10</asp:ListItem>
                <asp:ListItem Value="25">25</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>

            </asp:DropDownList>

            <asp:LinkButton
                ID="btnExport"
                runat="server"
                Visible="false"
                OnClick="btnExport_Click"
                CausesValidation="false" />

            <asp:LinkButton
                ID="btnPrint"
                runat="server"
                Visible="false"
                OnClick="btnPrint_Click"
                CausesValidation="false" />

        </div>

    </div>

    <script>

document.addEventListener("DOMContentLoaded", function () {

    var id = document.getElementById("hfId").value;

    if (id != "" && id != "0") {

        document.getElementById("policyPanel").style.display = "block";

    }
    else {

        document.getElementById("policyPanel").style.display = "none";

    }

});

</script>

</asp:Content>
