
<%@ Page Title="Allocate Leave Deptwise" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminAddLeavesDeptwise.aspx.cs" Inherits="HRMS.Controller.AdminAddLeavesDeptwise" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    Allocate Leave Deptwise

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>

        .allocate-leave-page .card {
            background-color: #ffffff;
            border: 1px solid #dddddd;
            border-radius: 4px;
            box-shadow: 0 2px 3px rgba(0, 0, 0, 0.06);
        }

        .allocate-leave-page .card-body {
            padding: 24px;
        }

        .allocate-leave-page .form-heading {
            font-size: 20px;
            font-weight: 600;
            color: #111827;
            margin-bottom: 24px;
        }

        .allocate-leave-page .form-label {
            color: #646b72;
            font-weight: 400;
            margin-bottom: 4px;
        }

        .allocate-leave-page .form-control {
            width: 100%;
            height: 38px;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            background-color: #ffffff;
            color: #111827;
            padding: 8px 10px;
        }

        .allocate-leave-page .form-control:focus {
            border-color: #F26522;
            box-shadow: none;
            outline: none;
        }

        .allocate-leave-page .form-group {
            margin-bottom: 16px;
        }

        .allocate-leave-page .btn-orange {
            background-color: #F26522;
            border: 1px solid #F26522;
            color: #ffffff;
            font-weight: 500;
            padding: 10px 15px;
            border-radius: 4px;
        }

        .allocate-leave-page .btn-orange:hover {
            background-color: #df5618;
            border-color: #df5618;
            color: #ffffff;
        }

    </style>

    <div class="page-wrapper">

        <div class="content allocate-leave-page">

            <div class="card">

                <div class="card-body">

                    <!-- Page Heading -->

                    <h4 class="form-heading">
                        Allocate Leave Deptwise
                    </h4>

                    <!-- Success and Error Message -->

                    <asp:Label
                        ID="lblMessage"
                        runat="server"
                        Visible="false">
                    </asp:Label>

                    <!-- Select Department -->

                    <div class="form-group">

                        <label class="form-label" for="ddlDepartment">
                            Select Department
                        </label>

                        <asp:DropDownList
                            ID="ddlDepartment"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="form-control">
                        </asp:DropDownList>

                    </div>

                    <!-- Select Leave Type -->

                    <div class="form-group">

                        <label class="form-label" for="ddlLeaveType">
                            Select Leave Type
                        </label>

                        <asp:DropDownList
                            ID="ddlLeaveType"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="form-control">
                        </asp:DropDownList>

                    </div>

                    <!-- Number of Leaves Allocated -->

                    <div class="form-group">

                        <label class="form-label" for="txtCount">
                            Number of Leaves Allocated
                        </label>

                        <asp:TextBox
                            ID="txtCount"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            min="1"
                            step="1">
                        </asp:TextBox>

                    </div>

                    <!-- Allocate Leave Button -->

                    <asp:Button
                        ID="btnAllocate"
                        runat="server"
                        Text="Allocate Leave"
                        CssClass="btn btn-orange"
                        OnClick="btnAllocate_Click"
                        CausesValidation="false" />

                </div>

            </div>

        </div>

    </div>

    <script>

document.addEventListener("DOMContentLoaded", function () {

    var department = document.getElementById("ddlDepartment");
    var leaveType = document.getElementById("ddlLeaveType");

    if (department && department.options.length > 0) {

        department.options[0].text = "Select Department";

    }

    if (leaveType && leaveType.options.length > 0) {

        leaveType.options[0].text = "Select Leave Type";

    }

});

</script>

</asp:Content>
