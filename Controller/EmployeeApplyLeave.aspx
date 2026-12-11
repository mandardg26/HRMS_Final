<%@ Page Title="Apply Leave" Language="C#"
    MasterPageFile="~/Controller/UserWeb.Master"
    AutoEventWireup="true"
    CodeBehind="EmployeeApplyLeave.aspx.cs"
    Inherits="HRMS.Controller.EmployeeApplyLeave" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Apply Leave
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="assets/plugins/icons/bootstrap/bootstrap-icons.min.css" />

    <style>
        .apply-leave-page .leave-heading {
            margin-bottom: 35px;
        }

        .apply-leave-page .leave-balances {
            margin-bottom: 20px;
        }

        .apply-leave-page .leave-card {
            position: relative;
            min-height: 110px;
            overflow: hidden;
            background-color: white;
            background-image: url('assets/img/bg/bg-blue-le.svg');
            background-position: right top;
            background-repeat: no-repeat;
            background-size: contain;
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
        }

        .apply-leave-page .leave-icon {
            position: absolute;
            top: 26px;
            right: 30px;
            color: white;
            font-size: 30px;
        }

        .apply-leave-page .remaining-badge {
            background: #dbeafe;
            color: #2580d8;
            font-size: 11px;
            font-weight: 600;
            padding: 3px 7px;
            border-radius: 3px;
        }

        .apply-leave-page .application-card {
            border: 1px solid #e5e7eb;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
        }

        .apply-leave-page .form-control {
            border: 1px solid #e5e7eb;
            border-radius: 4px;
        }

        .apply-leave-page .form-label {
            color: #6b7280;
            font-weight: 400;
            margin-bottom: 4px;
        }

        .apply-leave-page .input-group-text {
            background: white;
            border: 1px solid #e5e7eb;
        }

        .apply-leave-page .reason-box {
            min-height: 85px;
            resize: vertical;
        }

        .apply-leave-page .btn-orange {
            background: #f26522;
            border: 1px solid #f26522;
            color: white;
        }

        .apply-leave-page .btn-orange:hover {
            background: #e05919;
            color: white;
        }

        .apply-leave-page .btn-back {
            background: #3b7080;
            border: 1px solid #3b7080;
            color: white;
        }

        .apply-leave-page .btn-back:hover {
            background: #2c5967;
            color: white;
        }
    </style>

    <div class="apply-leave-page">

        <div class="d-flex align-items-center justify-content-between flex-wrap leave-heading">

            <div class="mb-2">

                <h2 class="mb-1">Leaves</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="UserMaster.aspx">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            Apply Leave
                        </li>

                    </ol>
                </nav>

            </div>

            <div class="head-icons mb-2">
                <a href="javascript:void(0);"
                   id="collapse-header"
                   title="Collapse Header">

                    <i class="ti ti-chevrons-up"></i>

                </a>
            </div>

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false">
        </asp:Label>

        <div class="row leave-balances">

            <asp:Repeater ID="rptBalances" runat="server">

                <ItemTemplate>

                    <div class="col-xl-3 col-lg-4 col-md-6">

                        <div class="card leave-card">

                            <div class="card-body">

                                <p class="mb-1">
                                    <%#: Eval("LeaveType") %>
                                </p>

                                <h4 class="mb-1">
                                    <%#: Eval("TotalLeaves") %>
                                </h4>

                                <span class="remaining-badge">
                                    Remaining Leaves :
                                    <%#: Eval("RemainingLeaves") %>
                                </span>

                                <i class="ti ti-calendar-event leave-icon"></i>

                            </div>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <div class="card application-card">

            <div class="card-header">

                <h3 class="card-title mb-0">
                    Apply Leave
                </h3>

            </div>

            <div class="card-body">

                <div class="row">

                    <div class="col-md-6">

                        <div class="mb-3">

                            <label for="ddlApplyType" class="form-label">
                                Leave Type
                            </label>

                            <div class="input-group">

                                <asp:DropDownList
                                    ID="ddlApplyType"
                                    runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control">

                                </asp:DropDownList>

                                <span class="input-group-text">
                                    <i class="bi bi-calendar-event"></i>
                                </span>

                            </div>

                        </div>

                        <div class="mb-3">

                            <label for="txtApplyStart" class="form-label">
                                Start Date
                            </label>

                            <asp:TextBox
                                ID="txtApplyStart"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Date"
                                CssClass="form-control">

                            </asp:TextBox>

                        </div>

                    </div>

                    <div class="col-md-6">

                        <div class="mb-3">

                            <label for="txtApplyEnd" class="form-label">
                                End Date
                            </label>

                            <asp:TextBox
                                ID="txtApplyEnd"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Date"
                                CssClass="form-control">

                            </asp:TextBox>

                        </div>

                        <div class="mb-3">

                            <label for="txtReason" class="form-label">
                                Reason
                            </label>

                            <asp:TextBox
                                ID="txtReason"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control reason-box">

                            </asp:TextBox>

                        </div>

                    </div>

                </div>

                <div class="d-flex align-items-center gap-1 mt-3">

                    <asp:Button
                        ID="btnApply"
                        runat="server"
                        Text="Apply"
                        CssClass="btn btn-orange"
                        OnClick="btnApply_Click"
                        CausesValidation="false" />

                    <a href="EmployeeViewMyLeaveRequests.aspx"
                       class="btn btn-back">

                        Back to List

                    </a>

                </div>

            </div>

        </div>

    </div>

</asp:Content>