<%@ Page Title="Generate Payslips Monthly" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminGeneratePayslips.aspx.cs"
    Inherits="HRMS.Controller.AdminGeneratePayslips" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder2"
    runat="server">

    Generate Payslips Monthly

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <link rel="stylesheet"
        href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>

        .generate-payslip-container {
            width: 100%;
            max-width: 640px;
            margin: 48px auto 0;
        }

        .generate-payslip-card {
            background-color: #ffffff;
            padding: 20px;
            border: none;
            border-radius: 6px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.15);
        }

        .generate-payslip-card label {
            display: block;
            font-size: 14px;
            color: #6b7280;
            margin-bottom: 4px;
        }

        .generate-payslip-card .form-control,
        .generate-payslip-card .form-select {
            width: 100%;
            min-height: 38px;
            border: 1px solid #e5e7eb;
            border-radius: 4px;
            font-size: 14px;
        }

        .generate-payslip-card .form-group {
            margin-bottom: 16px;
        }

        .generate-payslip-card .btn-generate {
            background-color: #f26522;
            border: 1px solid #f26522;
            color: white;
            width: 100%;
            padding: 10px;
            border-radius: 4px;
            font-size: 14px;
            font-weight: 500;
            text-align: center;
        }

        .generate-payslip-card .btn-generate:hover {
            background-color: #dc5419;
            border-color: #dc5419;
            color: white;
        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="generate-payslip-container">

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <div class="generate-payslip-card">

                    <div class="form-group">

                        <label for="ddlEmployee">
                            Select Employee
                        </label>

                        <asp:DropDownList ID="ddlEmployee"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-select">

                        </asp:DropDownList>

                    </div>

                    <div class="form-group">

                        <label for="ddlMonth">
                            Select Month
                        </label>

                        <asp:DropDownList ID="ddlMonth"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-select">

                            <asp:ListItem Value="">
                                -- Select Month --
                            </asp:ListItem>

                            <asp:ListItem Value="1">January</asp:ListItem>
                            <asp:ListItem Value="2">February</asp:ListItem>
                            <asp:ListItem Value="3">March</asp:ListItem>
                            <asp:ListItem Value="4">April</asp:ListItem>
                            <asp:ListItem Value="5">May</asp:ListItem>
                            <asp:ListItem Value="6">June</asp:ListItem>
                            <asp:ListItem Value="7">July</asp:ListItem>
                            <asp:ListItem Value="8">August</asp:ListItem>
                            <asp:ListItem Value="9">September</asp:ListItem>
                            <asp:ListItem Value="10">October</asp:ListItem>
                            <asp:ListItem Value="11">November</asp:ListItem>
                            <asp:ListItem Value="12">December</asp:ListItem>

                        </asp:DropDownList>

                    </div>

                    <div class="form-group">

                        <label for="txtYear">
                            Enter Year
                        </label>

                        <asp:TextBox ID="txtYear"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control"
                            TextMode="Number"
                            min="2000"
                            max="2100" />

                    </div>

                    <div class="d-grid">

                        <asp:LinkButton ID="btnGenerate"
                            runat="server"
                            CssClass="btn btn-generate"
                            OnClick="btnGenerate_Click"
                            CausesValidation="false">

                            <i class="bi bi-file-earmark-text me-1"></i>
                            Generate Payslips

                        </asp:LinkButton>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>