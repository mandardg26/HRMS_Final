<%@ Page Title="Salary Payslip" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminPayslipView.aspx.cs"
    Inherits="HRMS.Controller.AdminPayslipView" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder2"
    runat="server">

    Salary Payslip

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <link rel="stylesheet"
        href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .payslip-sheet {
            width: 86%;
            max-width: 1300px;
            margin: 0 auto;
            padding-top: 4px;
            color: #172238;
        }

        .payslip-title {
            text-align: center;
            font-size: 24px;
            font-weight: 600;
            margin-bottom: 24px;
        }

        .payslip-month {
            text-align: center;
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 30px;
        }

        .payslip-details h5 {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 4px;
        }

        .payslip-details p {
            color: #6b7280;
            font-size: 14px;
            margin-bottom: 18px;
        }

        .working-hours {
            text-align: center;
            margin-top: 18px;
            margin-bottom: 32px;
        }

        .working-hours h5 {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 2px;
        }

        .hourly-rate {
            color: #16a34a;
        }

        .payslip-table-title {
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 14px;
        }

        .payslip-table {
            width: 100%;
            border-collapse: collapse;
            background-color: white;
            margin-bottom: 0;
        }

        .payslip-table th {
            background-color: #212529 !important;
            color: white !important;
            font-size: 14px;
            font-weight: 600;
            padding: 10px 18px;
            border: 1px solid #e5e7eb;
        }

        .payslip-table td {
            padding: 10px 18px;
            border: 1px solid #e5e7eb;
            font-size: 14px;
            color: #6b7280;
        }

        .payslip-total-row td {
            font-weight: 600;
        }

        .net-salary {
            text-align: center;
            margin-top: 32px;
        }

        .net-salary h4 {
            font-size: 20px;
            font-weight: 600;
            color: #f26522;
            margin-bottom: 2px;
        }

        .net-salary p {
            font-size: 14px;
            color: #6b7280;
        }

        .payslip-actions {
            display: flex;
            justify-content: center;
            gap: 10px;
            margin-top: 25px;
        }

        .payslip-actions .btn-orange {
            background-color: #f26522;
            border-color: #f26522;
            color: white;
        }

        .payslip-actions .btn-orange:hover {
            background-color: #dc5419;
            color: white;
        }

        @media (max-width: 767px) {

            .payslip-sheet {
                width: 100%;
            }

            .payslip-table {
                margin-bottom: 20px;
            }

        }

        @media print {

            body {
                background: white !important;
            }

            .header,
            .sidebar,
            .sidebar-horizontal,
            .sidebar-menu,
            .footer,
            .head-icons,
            .payslip-actions {
                display: none !important;
            }

            .page-wrapper {
                margin: 0 !important;
                padding: 0 !important;
            }

            .content {
                margin: 0 !important;
                padding: 0 !important;
            }

            .payslip-sheet {
                width: 100%;
                max-width: none;
                margin: 0;
            }

            .payslip-table {
                break-inside: avoid;
                print-color-adjust: exact;
                -webkit-print-color-adjust: exact;
            }

        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="payslip-sheet">

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <asp:Panel ID="pnlPayslip"
                    runat="server"
                    Visible="false">

                    <h2 class="payslip-title">

                        Salary Payslip

                    </h2>

                    <h4 class="payslip-month">

                        Month:

                        <asp:Label ID="lblMonth"
                            runat="server" />

                        <asp:Label ID="lblYear"
                            runat="server" />

                    </h4>

                    <div class="row payslip-details">

                        <div class="col-md-6">

                            <h5>

                                From:

                                <asp:Label ID="lblOrg"
                                    runat="server" />

                            </h5>

                            <p>

                                <asp:Label ID="lblAddress"
                                    runat="server" />

                            </p>

                            <p>

                                Email:

                                <asp:Label ID="lblOrgEmail"
                                    runat="server" />

                            </p>

                            <p>

                                Phone:

                                <asp:Label ID="lblOrgPhone"
                                    runat="server" />

                            </p>

                        </div>

                        <div class="col-md-6">

                            <h5>

                                To:

                                <asp:Label ID="lblName"
                                    runat="server" />

                            </h5>

                            <p>

                                <asp:Label ID="lblDesignation"
                                    runat="server" />

                            </p>

                            <p>

                                Email:

                                <asp:Label ID="lblEmail"
                                    runat="server" />

                            </p>

                            <p>

                                Phone:

                                <asp:Label ID="lblEmployeePhone"
                                    runat="server" />

                            </p>

                        </div>

                    </div>

                    <div class="working-hours">

                        <h5>

                            Total Working Hours in

                            <asp:Label ID="lblHoursMonth"
                                runat="server" />:

                            <asp:Label ID="lblStandard"
                                runat="server" />

                        </h5>

                        <h5>

                            Worked Hours:

                            <asp:Label ID="lblWorked"
                                runat="server" />

                        </h5>

                        <h5>

                            Hourly Rate:

                            <span class="hourly-rate">

                                $<asp:Label ID="lblRate"
                                    runat="server" />

                            </span>

                        </h5>

                    </div>

                    <div class="row">

                        <div class="col-md-6">

                            <h4 class="payslip-table-title">

                                Earnings

                            </h4>

                            <div class="table-responsive">

                                <asp:GridView ID="gvEarnings"
                                    runat="server"
                                    CssClass="table payslip-table"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    UseAccessibleHeader="true">

                                    <Columns>

                                        <asp:BoundField
                                            DataField="ItemName"
                                            HeaderText="Description">

                                            <HeaderStyle Width="60%" />

                                        </asp:BoundField>

                                        <asp:BoundField
                                            DataField="Amount"
                                            HeaderText="Amount"
                                            DataFormatString="${0:N2}" />

                                    </Columns>

                                </asp:GridView>

                            </div>

                        </div>

                        <div class="col-md-6">

                            <h4 class="payslip-table-title">

                                Deductions

                            </h4>

                            <div class="table-responsive">

                                <asp:GridView ID="gvDeductions"
                                    runat="server"
                                    CssClass="table payslip-table"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    UseAccessibleHeader="true">

                                    <Columns>

                                        <asp:BoundField
                                            DataField="ItemName"
                                            HeaderText="Description">

                                            <HeaderStyle Width="60%" />

                                        </asp:BoundField>

                                        <asp:BoundField
                                            DataField="Amount"
                                            HeaderText="Amount"
                                            DataFormatString="${0:N2}" />

                                    </Columns>

                                </asp:GridView>

                            </div>

                        </div>

                    </div>

                    <div class="net-salary">

                        <h4>

                            Net Salary:

                            $<asp:Label ID="lblNet"
                                runat="server" />

                        </h4>

                        <p>

                            ($<asp:Label ID="lblNetDisplay"
                                runat="server" />)

                        </p>

                    </div>

                    <div class="payslip-actions">

                        <a href="AdminTransactionHistory.aspx"
                            class="btn btn-light">

                            <i class="bi bi-arrow-left me-1"></i>

                            Back

                        </a>

                        <button type="button"
                            class="btn btn-orange"
                            onclick="window.print()">

                            <i class="bi bi-file-earmark-pdf me-1"></i>

                            Print / Save PDF

                        </button>

                    </div>

                </asp:Panel>

            </div>

        </div>

    </div>

</asp:Content>