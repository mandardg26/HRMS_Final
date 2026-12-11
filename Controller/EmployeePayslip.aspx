<%@ Page Title="Select Payslip Month" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="EmployeePayslip.aspx.cs" Inherits="HRMS.Controller.EmployeePayslip" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Select Payslip Month
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>
        .employee-payslip .payslip-card {
            background: #fff;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.04);
        }

        .employee-payslip .payslip-header {
            padding: 16px 20px;
            border-bottom: 1px solid #e5e7eb;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
        }

        .employee-payslip .payslip-header h5 {
            margin: 0;
            font-size: 16px;
            font-weight: 600;
        }

        .employee-payslip .filter-section {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .employee-payslip .filter-dropdown {
            height: 38px;
            width: auto;
            font-size: 14px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            background-color: #fff;
            padding: 7px 10px;
            color: #212529;
        }

        .employee-payslip .btn-orange {
            background-color: #f26522;
            border: 1px solid #f26522;
            color: #fff;
            padding: 9px 15px;
            border-radius: 4px;
            font-weight: 500;
            font-size: 14px;
        }

        .employee-payslip .btn-orange:hover {
            background-color: #df5518;
            border-color: #df5518;
            color: #fff;
        }

        .employee-payslip .payslip-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
        }

        .employee-payslip .payslip-table th {
            background-color: #e5e7eb;
            color: #111827;
            font-weight: 600;
            padding: 12px 20px;
            border-bottom: 1px solid #212529;
        }

        .employee-payslip .payslip-table td {
            padding: 12px 20px;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
        }

        .employee-payslip .empty-message {
            padding: 3px 0;
            color: #646b72;
            font-size: 14px;
            margin: 0;
        }

        .employee-payslip .payslip-footer {
            padding: 16px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            border-top: 1px solid #e5e7eb;
            color: #646b72;
            font-size: 14px;
        }

        .employee-payslip .payslip-footer p {
            margin: 0;
        }

        .employee-payslip .action-icon {
            color: #212529;
            font-size: 16px;
            text-decoration: none;
        }

        .employee-payslip .action-icon:hover {
            color: #f26522;
        }
    </style>

    <div class="employee-payslip">

        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

            <div class="my-auto mb-2">

                <h2 class="mb-1">Select Payslip Month</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="UserMaster.aspx">
                                <i class="bi bi-house-door"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            HR
                        </li>

                        <li class="breadcrumb-item active">
                            Employee Salary
                        </li>

                    </ol>
                </nav>

            </div>

            <div class="head-icons ms-2">
                <a href="javascript:void(0);"
                    id="collapse-header"
                    title="Collapse">
                    <i class="bi bi-chevron-double-up"></i>
                </a>
            </div>

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false">
        </asp:Label>

        <div class="payslip-card">

            <div class="payslip-header">

                <h5>Payslip</h5>

                <div class="filter-section">

                    <asp:DropDownList
                        ID="ddlMonth"
                        runat="server"
                        CssClass="filter-dropdown"
                        aria-label="Select Month">
                    </asp:DropDownList>

                    <asp:DropDownList
                        ID="ddlYear"
                        runat="server"
                        CssClass="filter-dropdown"
                        aria-label="Select Year">
                    </asp:DropDownList>

                    <asp:Button
                        ID="btnSearch"
                        runat="server"
                        Text="Apply Filters"
                        CssClass="btn-orange"
                        OnClick="btnSearch_Click"
                        CausesValidation="false" />

                </div>

            </div>

            <div class="table-responsive">

                <asp:GridView
                    ID="gvPayslips"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="payslip-table"
                    GridLines="None"
                    ShowHeaderWhenEmpty="false"
                    UseAccessibleHeader="true">

                    <Columns>

                        <asp:TemplateField HeaderText="Month / Year">

                            <ItemTemplate>
                                <%#: Eval("Month") %>
                                <%#: Eval("Year") %>
                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="View Payslip">

                            <ItemTemplate>

                                <asp:HyperLink
                                    ID="lnkView"
                                    runat="server"
                                    NavigateUrl='<%# Eval("PayslipId", "EmployeePayslipView.aspx?id={0}") %>'
                                    Visible='<%# Convert.ToString(Eval("Status")) == "Generated" %>'
                                    CssClass="action-icon"
                                    ToolTip="View Payslip">

                                    <i class="bi bi-eye"></i>

                                </asp:HyperLink>

                                <asp:Label
                                    runat="server"
                                    Text="Unavailable"
                                    CssClass="text-muted"
                                    Visible='<%# Convert.ToString(Eval("Status")) != "Generated" %>' />

                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Download Payslip">

                            <ItemTemplate>

                                <asp:HyperLink
                                    ID="lnkDownload"
                                    runat="server"
                                    NavigateUrl='<%# Eval("PayslipId", "EmployeePayslipView.aspx?id={0}") %>'
                                    Visible='<%# Convert.ToString(Eval("Status")) == "Generated" %>'
                                    Target="_blank"
                                    CssClass="action-icon"
                                    ToolTip="Open Payslip to Print or Save PDF">

                                    <i class="bi bi-download"></i>

                                </asp:HyperLink>

                                <asp:Label
                                    runat="server"
                                    Text="Unavailable"
                                    CssClass="text-muted"
                                    Visible='<%# Convert.ToString(Eval("Status")) != "Generated" %>' />

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

                <asp:Panel
                    ID="pnlEmpty"
                    runat="server"
                    Visible="false">

                    <p class="empty-message">
                        No payslips available.
                    </p>

                </asp:Panel>

            </div>

            <div class="payslip-footer">

                <p>2014 - 2025 &copy; SmartHR.</p>

                <p>
                    Designed &amp; Developed By
                    <span style="color:#f26522;">Dreams</span>
                </p>

            </div>

        </div>

    </div>

</asp:Content>
