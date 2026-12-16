
<%@ Page Title="Tickets" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="TicketList.aspx.cs" Inherits="HRMS.Controller.TicketList" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<style>
    .tk-card {
        padding: 14px 20px;
        border-bottom: 1px solid #eee;
    }

    .tk-card:last-child {
        border-bottom: 0;
    }

    .tk-card-top {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 12px;
    }

    .tk-card-title {
        font-weight: bold;
        font-size: 14px;
    }

    .tk-id {
        background: #c0392b;
        color: #fff;
        font-size: 11px;
        font-weight: bold;
        padding: 3px 8px;
        border-radius: 3px;
    }

    .tk-desc {
        margin-top: 8px;
        font-weight: bold;
        font-size: 14px;
        overflow-wrap: anywhere;
    }

    .tk-meta {
        display: flex;
        justify-content: space-between;
        flex-wrap: wrap;
        color: #777;
        font-size: 12px;
        margin-top: 8px;
        gap: 8px;
    }

    .tk-pr {
        font-size: 11px;
        font-weight: bold;
        padding: 3px 9px;
        border-radius: 3px;
        color: #fff;
    }

    .p-high {
        background: #c0392b;
    }

    .p-medium {
        background: #f0b429;
        color: #5a3d00;
    }

    .p-low {
        background: #2e9e5b;
    }

    .tk-st {
        font-size: 11px;
        font-weight: bold;
        padding: 2px 8px;
        border-radius: 3px;
        color: #fff;
        margin-left: 6px;
    }

    .s-raised {
        background: #3b5b9d;
    }

    .s-assigned {
        background: #7b4fa8;
    }

    .s-progress {
        background: #e07b00;
    }

    .s-solution {
        background: #12877f;
    }

    .s-reopened {
        background: #c0392b;
    }

    .s-closed {
        background: #6c757d;
    }

    .tk-view {
        font-size: 12px;
        color: #3b5b9d;
        margin-right: 14px;
        text-decoration: none;
    }

    .tk-empty {
        display: block;
        padding: 25px;
        text-align: center;
        color: #777;
    }

    .tk-ok {
        color: green;
        font-weight: bold;
        display: block;
        margin-bottom: 10px;
    }

    .tk-err {
        color: #c0392b;
        font-weight: bold;
        display: block;
        margin-bottom: 10px;
    }

    .tk-filter-label {
        margin: 0 8px 0 14px;
        color: #666;
    }

    .tk-overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: rgba(0,0,0,.45);
        z-index: 9999;
        overflow: auto;
    }

    .tk-modal {
        background: #fff;
        width: 620px;
        max-width: 94%;
        margin: 40px auto;
        padding: 22px;
        border-radius: 6px;
    }

    .tk-modal h3 {
        margin-top: 0;
        margin-bottom: 18px;
    }

    .tk-row {
        margin-bottom: 12px;
        display: flex;
        align-items: flex-start;
        gap: 10px;
    }

    .tk-row label {
        width: 120px;
        min-width: 120px;
        font-weight: bold;
        font-size: 13px;
        padding-top: 7px;
    }

    .tk-row input[type=text],
    .tk-row textarea,
    .tk-row select {
        flex: 1;
        width: 100%;
        padding: 7px;
        border: 1px solid #ccc;
        border-radius: 4px;
    }

    .tk-btn {
        background: #3b5b9d;
        color: #fff;
        border: 0;
        padding: 8px 16px;
        border-radius: 4px;
        cursor: pointer;
        margin-right: 8px;
    }

    .tk-btn-grey {
        background: #6c757d;
    }

    .tk-section {
        border-top: 1px solid #eee;
        margin-top: 14px;
        padding-top: 12px;
    }

    .tk-comment {
        background: #f5f7fa;
        padding: 8px 10px;
        border-radius: 4px;
        margin-bottom: 6px;
        font-size: 13px;
    }

    .tk-comment small {
        color: #888;
        margin-left: 6px;
    }

    .tk-actions {
        margin-top: 12px;
    }

    @media(max-width:600px) {
        .tk-row {
            display: block;
        }

        .tk-row label {
            display: block;
            margin-bottom: 5px;
        }

        .tk-meta {
            display: block;
        }

        .tk-meta span {
            display: block;
            margin-bottom: 5px;
        }
    }
</style>

<div class="page-wrapper">
    <div class="content">

        <!-- Page Header -->
        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

            <div class="my-auto mb-2">
                <h2 class="mb-1">Tickets</h2>

                <nav>
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item">
                            <a href="#">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">Employee</li>

                        <li class="breadcrumb-item active">
                            Tickets
                        </li>
                    </ol>
                </nav>
            </div>

            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                <div class="mb-2">

                    <asp:LinkButton
                        ID="btnAddNew"
                        runat="server"
                        CssClass="btn btn-primary d-flex align-items-center"
                        OnClick="btnAddNew_Click">

                        <i class="ti ti-circle-plus me-2"></i>
                        Add New Ticket

                    </asp:LinkButton>

                </div>
            </div>

        </div>

        <asp:Label ID="lblMessage" runat="server" />

        <!-- Summary Cards -->
        <div class="row">

            <div class="col-xl-3 col-md-6 d-flex">
                <div class="card flex-fill">
                    <div class="card-body">
                        <span class="d-block mb-1">Total Tickets</span>

                        <h4 class="mb-0">
                            <asp:Label ID="lblTotal" runat="server" Text="0" />
                        </h4>
                    </div>
                </div>
            </div>

            <div class="col-xl-3 col-md-6 d-flex">
                <div class="card flex-fill">
                    <div class="card-body">
                        <span class="d-block mb-1">In Progress Tickets</span>

                        <h4 class="mb-0">
                            <asp:Label ID="lblInProgress" runat="server" Text="0" />
                        </h4>
                    </div>
                </div>
            </div>

            <div class="col-xl-3 col-md-6 d-flex">
                <div class="card flex-fill">
                    <div class="card-body">
                        <span class="d-block mb-1">High Priority Tickets</span>

                        <h4 class="mb-0">
                            <asp:Label ID="lblHigh" runat="server" Text="0" />
                        </h4>
                    </div>
                </div>
            </div>

            <div class="col-xl-3 col-md-6 d-flex">
                <div class="card flex-fill">
                    <div class="card-body">
                        <span class="d-block mb-1">Low Priority Tickets</span>

                        <h4 class="mb-0">
                            <asp:Label ID="lblLow" runat="server" Text="0" />
                        </h4>
                    </div>
                </div>
            </div>

        </div>

        <!-- Ticket List -->
        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                <h5 class="mb-0">Ticket List</h5>

                <div class="d-flex align-items-center flex-wrap row-gap-2">

                    <span class="tk-filter-label">Priority:</span>

                    <asp:DropDownList
                        ID="ddlPriority"
                        runat="server"
                        CssClass="form-select w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem Value="All">All</asp:ListItem>
                        <asp:ListItem Value="High">High</asp:ListItem>
                        <asp:ListItem Value="Medium">Medium</asp:ListItem>
                        <asp:ListItem Value="Low">Low</asp:ListItem>

                    </asp:DropDownList>

                    <span class="tk-filter-label">Status:</span>

                    <asp:DropDownList
                        ID="ddlStatus"
                        runat="server"
                        CssClass="form-select w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem Value="All">All</asp:ListItem>
                        <asp:ListItem Value="Raised">Raised</asp:ListItem>
                        <asp:ListItem Value="Assigned">Assigned</asp:ListItem>
                        <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                        <asp:ListItem Value="Solution Provided">Solution Provided</asp:ListItem>
                        <asp:ListItem Value="Reopened">Reopened</asp:ListItem>
                        <asp:ListItem Value="Closed">Closed</asp:ListItem>

                    </asp:DropDownList>

                    <span class="tk-filter-label">Sort by:</span>

                    <asp:DropDownList
                        ID="ddlSort"
                        runat="server"
                        CssClass="form-select w-auto"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem Value="Newest">Newest First</asp:ListItem>
                        <asp:ListItem Value="Oldest">Oldest First</asp:ListItem>

                    </asp:DropDownList>

                </div>
            </div>

            <div class="card-body p-0">

                <asp:Repeater
                    ID="rptTickets"
                    runat="server"
                    OnItemCommand="rptTickets_ItemCommand">

                    <ItemTemplate>

                        <div class="tk-card">

                            <div class="tk-card-top">

                                <span class="tk-card-title">
                                    <%#: Eval("Subject") %>
                                </span>

                                <span class='tk-pr <%# PriorityClass(Eval("Priority")) %>'>
                                    <%#: Eval("Priority") %>
                                </span>

                            </div>

                            <span class="tk-id">
                                Ticket ID: <%# Eval("TicketId") %>
                            </span>

                            <div class="tk-desc">

                                <%#: Eval("Description") %>

                                <span class='tk-st <%# StatusClass(Eval("Status")) %>'>
                                    <%#: Eval("Status") %>
                                </span>

                            </div>

                            <div class="tk-meta">

                                <span>
                                    Raised by <%#: Eval("RaisedByName") %>
                                </span>

                                <span>
                                    Assigned to <%#: Eval("AssignedToName") %>
                                </span>

                                <span>
                                    Assigned by <%#: Eval("AssignedByName") %>
                                </span>

                                <span>
                                    Created <%# Eval("CreatedDate") %>
                                </span>

                            </div>

                            <div class="tk-actions">

                                <asp:LinkButton
                                    ID="lnkView"
                                    runat="server"
                                    CssClass="tk-view"
                                    CommandName="view"
                                    CommandArgument='<%# Eval("TicketId") %>'>

                                    <i class="ti ti-eye"></i>
                                    View Details

                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnEdit"
                                    runat="server"
                                    CssClass="tk-view"
                                    Visible='<%# CanChange(Eval("Status"), Eval("RaisedBy")) %>'
                                    CommandArgument='<%# Eval("TicketId") %>'
                                    OnClick="btnEdit_Click">

                                    <i class="ti ti-edit"></i>
                                    Edit

                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnDelete"
                                    runat="server"
                                    CssClass="tk-view"
                                    Visible='<%# CanChange(Eval("Status"), Eval("RaisedBy")) %>'
                                    CommandArgument='<%# Eval("TicketId") %>'
                                    OnClick="btnDelete_Click"
                                    OnClientClick="return confirm('Are you sure you want to delete this ticket?');">

                                    <i class="ti ti-trash"></i>
                                    Delete

                                </asp:LinkButton>

                            </div>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <asp:Label
                    ID="lblEmpty"
                    runat="server"
                    CssClass="tk-empty"
                    Text="No tickets found."
                    Visible="false" />

            </div>
        </div>

    </div>
</div>

<!-- Add New / Edit Ticket Popup -->
<asp:Panel
    ID="pnlAdd"
    runat="server"
    CssClass="tk-overlay"
    Visible="false">

    <div class="tk-modal">

        <h3>
            <asp:Literal
                ID="litAddTitle"
                runat="server"
                Text="Add New Ticket" />
        </h3>

        <asp:HiddenField
            ID="hdnTicketId"
            runat="server"
            Value="0" />

        <asp:Label
            ID="lblAddMessage"
            runat="server"
            CssClass="tk-err" />

        <div class="tk-row">
            <label>Subject</label>

            <asp:TextBox
                ID="txtSubject"
                runat="server"
                MaxLength="200" />
        </div>

        <div class="tk-row">
            <label>Description</label>

            <asp:TextBox
                ID="txtDescription"
                runat="server"
                TextMode="MultiLine"
                Rows="3" />
        </div>

        <div class="tk-row">
            <label>Priority</label>

            <asp:DropDownList
                ID="ddlNewPriority"
                runat="server">

                <asp:ListItem Value="High">High</asp:ListItem>
                <asp:ListItem Value="Medium" Selected="True">Medium</asp:ListItem>
                <asp:ListItem Value="Low">Low</asp:ListItem>

            </asp:DropDownList>
        </div>

        <asp:Panel
            ID="pnlAssignOnCreate"
            runat="server"
            Visible="false">

            <div class="tk-row">
                <label>Assign To</label>

                <asp:DropDownList
                    ID="ddlAssignOnCreate"
                    runat="server" />

            </div>

            <div class="tk-row">
                <label>Assign By</label>

                <asp:TextBox
                    ID="txtAssignedBy"
                    runat="server"
                    ReadOnly="true" />
            </div>

        </asp:Panel>

        <div class="tk-section">

            <asp:Button
                ID="btnSave"
                runat="server"
                Text="Submit Ticket"
                CssClass="tk-btn"
                OnClick="btnSave_Click" />

            <asp:Button
                ID="btnCancelAdd"
                runat="server"
                Text="Cancel"
                CssClass="tk-btn tk-btn-grey"
                CausesValidation="false"
                OnClick="btnCancelAdd_Click" />

        </div>

    </div>
</asp:Panel>

<!-- Ticket Details Popup -->
<asp:Panel
    ID="pnlDetails"
    runat="server"
    CssClass="tk-overlay"
    Visible="false">

    <div class="tk-modal">

        <h3>Ticket Details</h3>

        <asp:HiddenField
            ID="hdnDetailsTicketId"
            runat="server" />

        <div class="tk-row">
            <label>Ticket No</label>
            <asp:Label ID="lblTicketNo" runat="server" />
        </div>

        <div class="tk-row">
            <label>Subject</label>
            <asp:Label ID="lblSubject" runat="server" />
        </div>

        <div class="tk-row">
            <label>Description</label>
            <asp:Label ID="lblDescription" runat="server" />
        </div>

        <div class="tk-row">
            <label>Priority</label>
            <asp:Label ID="lblPriority" runat="server" />
        </div>

        <div class="tk-row">
            <label>Status</label>
            <b>
                <asp:Label ID="lblStatus" runat="server" />
            </b>
        </div>

        <div class="tk-row">
            <label>Raised By</label>
            <asp:Label ID="lblRaisedBy" runat="server" />
        </div>

        <div class="tk-row">
            <label>Assigned To</label>
            <asp:Label ID="lblAssignedTo" runat="server" />
        </div>

        <div class="tk-row">
            <label>Assigned By</label>
            <asp:Label ID="lblAssignedBy" runat="server" />
        </div>

        <div class="tk-row">
            <label>Solution</label>
            <asp:Label ID="lblSolution" runat="server" />
        </div>

        <!-- Comments -->
        <div class="tk-section">

            <b>Comments</b>

            <asp:Repeater
                ID="rptComments"
                runat="server">

                <ItemTemplate>

                    <div class="tk-comment">

                        <b>
                            <%#: Eval("CommentByName") %>:
                        </b>

                        <%#: Eval("CommentText") %>

                        <small>
                            <%# Eval("CommentDate") %>
                        </small>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

            <asp:Label
                ID="lblNoComments"
                runat="server"
                Text="No comments yet."
                Visible="false" />

            <asp:Panel
                ID="pnlComment"
                runat="server">

                <div class="tk-row">

                    <asp:TextBox
                        ID="txtComment"
                        runat="server"
                        Width="70%" />

                    <asp:Button
                        ID="btnAddComment"
                        runat="server"
                        Text="Add Comment"
                        CssClass="tk-btn"
                        OnClick="btnAddComment_Click" />

                </div>

            </asp:Panel>

        </div>

        <!-- Manager: Assign -->
        <asp:Panel
            ID="pnlAssign"
            runat="server"
            CssClass="tk-section">

            <b>Assign Ticket</b>

            <div class="tk-row">
                <label>Assign To</label>

                <asp:DropDownList
                    ID="ddlAssignTo"
                    runat="server" />
            </div>

            <div class="tk-row">
                <label>Comment</label>

                <asp:TextBox
                    ID="txtAssignComment"
                    runat="server" />
            </div>

            <asp:Button
                ID="btnAssign"
                runat="server"
                Text="Assign Ticket"
                CssClass="tk-btn"
                OnClick="btnAssign_Click" />

        </asp:Panel>

        <!-- Assigned Employee: Start Work -->
        <asp:Panel
            ID="pnlStart"
            runat="server"
            CssClass="tk-section"
            Visible="false">

            <asp:Button
                ID="btnStart"
                runat="server"
                Text="Start Work"
                CssClass="tk-btn"
                OnClick="btnStart_Click" />

        </asp:Panel>

        <!-- Assigned Employee: Provide Solution -->
        <asp:Panel
            ID="pnlResolve"
            runat="server"
            CssClass="tk-section"
            Visible="false">

            <b>Provide Solution</b>

            <div class="tk-row">
                <label>Solution</label>

                <asp:TextBox
                    ID="txtSolution"
                    runat="server"
                    TextMode="MultiLine"
                    Rows="3" />
            </div>

            <div class="tk-row">
                <label>Notes</label>

                <asp:TextBox
                    ID="txtNotes"
                    runat="server" />
            </div>

            <asp:Button
                ID="btnResolve"
                runat="server"
                Text="Submit Solution"
                CssClass="tk-btn"
                OnClick="btnResolve_Click" />

        </asp:Panel>

        <!-- Sender: Accept or Reopen -->
        <asp:Panel
            ID="pnlConfirm"
            runat="server"
            CssClass="tk-section"
            Visible="false">

            <b>Is the solution satisfactory?</b>

            <br /><br />

            <asp:Button
                ID="btnAccept"
                runat="server"
                Text="Accept &amp; Close"
                CssClass="tk-btn"
                OnClick="btnAccept_Click" />

            <asp:Button
                ID="btnReopen"
                runat="server"
                Text="Reopen Ticket"
                CssClass="tk-btn"
                OnClick="btnReopen_Click" />

        </asp:Panel>

        <div class="tk-section">

            <asp:Button
                ID="btnCloseDetails"
                runat="server"
                Text="Close Window"
                CssClass="tk-btn tk-btn-grey"
                CausesValidation="false"
                OnClick="btnCloseDetails_Click" />

        </div>

    </div>
</asp:Panel>

</asp:Content>