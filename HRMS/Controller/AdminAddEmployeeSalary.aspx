
<%@ Page Title="Add Employee Salary" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddEmployeeSalary.aspx.cs" Inherits="HRMS.Controller.AdminAddEmployeeSalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    Add Employee Salary

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>

        .salary-page .card {
            background-color: #fff;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            box-shadow: 0 2px 3px rgba(0,0,0,0.05);
        }

        .salary-page .card-body {
            padding: 24px;
        }

        .salary-page .salary-title {
            font-size: 20px;
            font-weight: 600;
            color: #202c4b;
            margin-bottom: 24px;
        }

        .salary-page .salary-label {
            display: block;
            font-size: 14px;
            font-weight: 400;
            color: #646b72;
            margin-bottom: 2px;
        }

        .salary-page .form-control,
        .salary-page .form-select {
            width: 100%;
            min-height: 38px;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            font-size: 14px;
        }

        .salary-page .section-title {
            font-size: 18px;
            font-weight: 600;
            color: #202c4b;
            margin-top: 2px;
            margin-bottom: 2px;
        }

        .salary-page .salary-amount {
            background-color: #e8e9eb !important;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            height: 38px;
            width: 100%;
            color: #646b72;
        }

        .salary-page .salary-item {
            margin-bottom: 5px;
        }

        .salary-page .btn-save {
            background-color: #F26522;
            border: 1px solid #F26522;
            color: white;
            font-size: 14px;
            font-weight: 500;
            padding: 9px 15px;
            border-radius: 4px;
        }

        .salary-page .btn-save:hover {
            background-color: #d95718;
            border-color: #d95718;
            color: white;
        }

        .salary-page .salary-footer {
            display: flex;
            justify-content: flex-end;
            margin-top: 24px;
        }

    </style>

    <div class="page-wrapper">

        <div class="content">

            <div class="salary-page">

                <div class="card">

                    <div class="card-body">

                        <h4 class="salary-title">
                            Add Employee Salary
                        </h4>

                        <asp:Label
                            ID="lblMessage"
                            runat="server"
                            Visible="false">
                        </asp:Label>

                        <div>

                            <label class="salary-label"
                                for="ddlEmployee">

                                Select Employee

                            </label>

                            <asp:DropDownList
                                ID="ddlEmployee"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="form-select"
                                onchange="calculateSalary()">
                            </asp:DropDownList>

                        </div>

                        <div>

                            <label class="salary-label"
                                for="txtSalary">

                                Total Salary

                            </label>

                            <asp:TextBox
                                ID="txtSalary"
                                ClientIDMode="Static"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                step="0.01"
                                min="0.01"
                                oninput="calculateSalary()">
                            </asp:TextBox>

                        </div>

                        <asp:Panel
                            ID="pnlPreview"
                            runat="server">

                            <h5 class="section-title">
                                Earnings
                            </h5>

                            <div class="row">

                                <asp:Repeater
                                    ID="rptEarnings"
                                    runat="server">

                                    <ItemTemplate>

                                        <div class="col-lg-3 col-md-6 salary-item">

                                            <label class="salary-label">

                                                <%#: Eval("ItemName") %>
                                                (<%#: Eval("Percentage", "{0:0.00}") %>%)

                                            </label>

                                            <input
                                                type="text"
                                                class="form-control salary-amount"
                                                data-percentage='<%#: Eval("Percentage", "{0:0.00}") %>'
                                                readonly="readonly" />

                                        </div>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <h5 class="section-title">
                                Deductions
                            </h5>

                            <div class="row">

                                <asp:Repeater
                                    ID="rptDeductions"
                                    runat="server">

                                    <ItemTemplate>

                                        <div class="col-lg-3 col-md-6 salary-item">

                                            <label class="salary-label">

                                                <%#: Eval("ItemName") %>
                                                (<%#: Eval("Percentage", "{0:0.00}") %>%)

                                            </label>

                                            <input
                                                type="text"
                                                class="form-control salary-amount"
                                                data-percentage='<%#: Eval("Percentage", "{0:0.00}") %>'
                                                readonly="readonly" />

                                        </div>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                        </asp:Panel>

                        <asp:Button
                            ID="btnPreview"
                            ClientIDMode="Static"
                            runat="server"
                            Text="Calculate Salary"
                            OnClick="btnPreview_Click"
                            CausesValidation="false"
                            Style="display:none;" />

                        <div style="display:none;">

                            <asp:GridView
                                ID="gvPreview"
                                runat="server">
                            </asp:GridView>

                            <asp:Label
                                ID="lblEarnings"
                                runat="server">
                            </asp:Label>

                            <asp:Label
                                ID="lblDeductions"
                                runat="server">
                            </asp:Label>

                            <asp:Label
                                ID="lblNet"
                                runat="server">
                            </asp:Label>

                        </div>

                        <div class="salary-footer">

                            <asp:Button
                                ID="btnSave"
                                runat="server"
                                Text="Save Salary"
                                CssClass="btn btn-save"
                                OnClick="btnSave_Click"
                                CausesValidation="false" />

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

    <script>

function calculateSalary() {

    var salary = parseFloat(
        document.getElementById("txtSalary").value
    );

    var amounts = document.querySelectorAll(
        ".salary-page .salary-amount"
    );

    for (var i = 0; i < amounts.length; i++) {

        var percentage = parseFloat(
            amounts[i].getAttribute("data-percentage")
        );

        if (isNaN(salary) || salary <= 0) {

            amounts[i].value = "";

        }
        else {

            amounts[i].value =
                (salary * percentage / 100).toFixed(2);

        }

    }

}

document.addEventListener("DOMContentLoaded", function () {

    calculateSalary();

    var employee = document.getElementById("ddlEmployee");

    employee.addEventListener("change", function () {

        document.getElementById("btnPreview").click();

    });

});

</script>

</asp:Content>
