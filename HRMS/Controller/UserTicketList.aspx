<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="UserTicketList.aspx.cs" Inherits="HRMS.Controller.UserTicketList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

   <style>
        .tk-card {
            padding: 14px 20px;
            border-bottom: 1px solid #eee;
        }

        .tk-card-top {
            display: flex;
            justify-content: space-between;
            margin-bottom: 10px;
        }

        .tk-card-title {
            font-weight: bold;
        }

        .tk-id {
            background: #c0392b;
            color: white;
            padding: 3px 8px;
            font-size: 11px;
        }

        .tk-pr, .tk-st {
            padding: 3px 8px;
            border-radius: 3px;
            font-size: 11px;
        }

        .p-high {
            background: #c0392b;
            color: white;
        }

        .p-medium {
            background: #f0b429;
            color: #333;
        }

        .p-low {
            background: #2e9e5b;
            color: white;
        }

        .s-raised {
            background: #3b5b9d;
            color: white;
        }

        .s-assigned {
            background: #7b4fa8;
            color: white;
        }

        .s-progress {
            background: #e07b00;
            color: white;
        }

        .s-solution {
            background: #12877f;
            color: white;
        }

        .s-reopened {
            background: #c0392b;
            color: white;
        }

        .s-closed {
            background: #6c757d;
            color: white;
        }

        .tk-meta {
            display: flex;
            justify-content: space-between;
            color: #777;
            font-size: 12px;
            margin: 8px 0;
        }

        .tk-view {
            margin-right: 12px;
        }

        .tk-empty {
            display: block;
            padding: 25px;
            text-align: center;
            color: #777;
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
            background: white;
            width: 620px;
            max-width: 94%;
            margin: 40px auto;
            padding: 22px;
            border-radius: 6px;
        }

        .tk-row {
            margin-bottom: 10px;
            display: flex;
        }

        .tk-row label {
            width: 120px;
            font-weight: bold;
        }

        .tk-row input,
        .tk-row textarea,
        .tk-row select {
            flex: 1;
            padding: 6px;
        }

        .tk-btn {
            background: #3b5b9d;
            color: white;
            border: 0;
            padding: 8px 16px;
            border-radius: 4px;
            cursor: pointer;
            margin: 4px;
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
            padding: 8px;
            margin-bottom: 6px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <!-- Page Header -->
            <div class="d-flex align-items-center justify-content-between mb-3">

                <div>
                    <h2>My Tickets</h2>
                    <p>View and manage your tickets</p>
                </div>

                <asp:LinkButton ID="btnAddNew" runat="server"
                    CssClass="btn btn-primary"
                    OnClick="btnAddNew_Click">
                    Raise New Ticket
                </asp:LinkButton>

            </div>

            <asp:Label ID="lblMessage" runat="server" />

            <!-- Summary Cards -->
            <div class="row">

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">
                            Total Tickets
                            <h4>
                                <asp:Label ID="lblTotal" runat="server" Text="0" />
                            </h4>
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">
                            In Progress
                            <h4>
                                <asp:Label ID="lblInProgress" runat="server" Text="0" />
                            </h4>
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">
                            High Priority
                            <h4>
                                <asp:Label ID="lblHigh" runat="server" Text="0" />
                            </h4>
                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">
                            Low Priority
                            <h4>
                                <asp:Label ID="lblLow" runat="server" Text="0" />
                            </h4>
                        </div>
                    </div>
                </div>

            </div>

            <!-- Filters and Ticket List -->
            <div class="card">

                <div class="card-header">

                    <h5>My Ticket List</h5>

                    Priority:

                    <asp:DropDownList ID="ddlPriority" runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem>All</asp:ListItem>
                        <asp:ListItem>High</asp:ListItem>
                        <asp:ListItem>Medium</asp:ListItem>
                        <asp:ListItem>Low</asp:ListItem>

                    </asp:DropDownList>

                    Status:

                    <asp:DropDownList ID="ddlStatus" runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem>All</asp:ListItem>
                        <asp:ListItem>Raised</asp:ListItem>
                        <asp:ListItem>Assigned</asp:ListItem>
                        <asp:ListItem>In Progress</asp:ListItem>
                        <asp:ListItem>Solution Provided</asp:ListItem>
                        <asp:ListItem>Reopened</asp:ListItem>
                        <asp:ListItem>Closed</asp:ListItem>

                    </asp:DropDownList>

                    Sort:

                    <asp:DropDownList ID="ddlSort" runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="Filter_Changed">

                        <asp:ListItem Value="Newest">Newest First</asp:ListItem>
                        <asp:ListItem Value="Oldest">Oldest First</asp:ListItem>

                    </asp:DropDownList>

                </div>

                <div class="card-body p-0">

                    <asp:Repeater ID="rptTickets" runat="server"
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

                                <p>
                                    <%#: Eval("Description") %>

                                    <span class='tk-st <%# StatusClass(Eval("Status")) %>'>
                                        <%#: Eval("Status") %>
                                    </span>
                                </p>

                                <div class="tk-meta">

                                    <span>
                                        Raised by: <%#: Eval("RaisedByName") %>
                                    </span>

                                    <span>
                                        Assigned to: <%#: Eval("AssignedToName") %>
                                    </span>

                                    <span>
                                        Created: <%# Eval("CreatedDate") %>
                                    </span>

                                </div>

                                <asp:LinkButton ID="lnkView" runat="server"
                                    CssClass="tk-view"
                                    CommandName="view"
                                    CommandArgument='<%# Eval("TicketId") %>'>
                                    View Details
                                </asp:LinkButton>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                    <asp:Label ID="lblEmpty" runat="server"
                        CssClass="tk-empty"
                        Text="No tickets found."
                        Visible="false" />

                </div>

            </div>

        </div>
    </div>

    <!-- Raise Ticket Popup -->
    <asp:Panel ID="pnlAdd" runat="server"
        CssClass="tk-overlay" Visible="false">

        <div class="tk-modal">

            <h3>Raise New Ticket</h3>

            <asp:Label ID="lblAddMessage" runat="server"
                ForeColor="Red" />

            <div class="tk-row">
                <label>Subject</label>

                <asp:TextBox ID="txtSubject" runat="server"
                    MaxLength="200" />
            </div>

            <div class="tk-row">
                <label>Description</label>

                <asp:TextBox ID="txtDescription" runat="server"
                    TextMode="MultiLine" Rows="4" />
            </div>

            <div class="tk-row">
                <label>Priority</label>

                <asp:DropDownList ID="ddlNewPriority" runat="server">
                    <asp:ListItem>High</asp:ListItem>
                    <asp:ListItem Selected="True">Medium</asp:ListItem>
                    <asp:ListItem>Low</asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnSave" runat="server"
                Text="Submit Ticket"
                CssClass="tk-btn"
                OnClick="btnSave_Click" />

            <asp:Button ID="btnCancelAdd" runat="server"
                Text="Cancel"
                CssClass="tk-btn tk-btn-grey"
                OnClick="btnCancelAdd_Click" />

        </div>

    </asp:Panel>

    <!-- Ticket Details Popup -->
    <asp:Panel ID="pnlDetails" runat="server"
        CssClass="tk-overlay" Visible="false">

        <!-- Hidden Ticket ID -->
        <asp:HiddenField ID="hdnTicketId" runat="server" />

        <div class="tk-modal">

            <h3>Ticket Details</h3>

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
                <asp:Label ID="lblStatus" runat="server" />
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

                <asp:Repeater ID="rptComments" runat="server">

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

                <asp:Label ID="lblNoComments" runat="server"
                    Text="No comments yet."
                    Visible="false" />

                <asp:Panel ID="pnlComment" runat="server">

                    <asp:TextBox ID="txtComment" runat="server"
                        Width="70%" />

                    <asp:Button ID="btnAddComment" runat="server"
                        Text="Add Comment"
                        CssClass="tk-btn"
                        OnClick="btnAddComment_Click" />

                </asp:Panel>

            </div>

            <!-- Assigned Employee: Start Work -->
            <asp:Panel ID="pnlStart" runat="server"
                CssClass="tk-section" Visible="false">

                <asp:Button ID="btnStart" runat="server"
                    Text="Start Work"
                    CssClass="tk-btn"
                    OnClick="btnStart_Click" />

            </asp:Panel>

            <!-- Assigned Employee: Submit Solution -->
            <asp:Panel ID="pnlResolve" runat="server"
                CssClass="tk-section" Visible="false">

                <b>Provide Solution</b>

                <div class="tk-row">
                    <label>Solution</label>

                    <asp:TextBox ID="txtSolution" runat="server"
                        TextMode="MultiLine" Rows="3" />
                </div>

                <div class="tk-row">
                    <label>Notes</label>

                    <asp:TextBox ID="txtNotes" runat="server" />
                </div>

                <asp:Button ID="btnResolve" runat="server"
                    Text="Submit Solution"
                    CssClass="tk-btn"
                    OnClick="btnResolve_Click" />

            </asp:Panel>

            <!-- Employee Who Raised Ticket: Accept or Reopen -->
            <asp:Panel ID="pnlConfirm" runat="server"
                CssClass="tk-section" Visible="false">

                <b>Is the solution satisfactory?</b>

                <br /><br />

                <asp:Button ID="btnAccept" runat="server"
                    Text="Accept &amp; Close"
                    CssClass="tk-btn"
                    OnClick="btnAccept_Click" />

                <asp:Button ID="btnReopen" runat="server"
                    Text="Reopen Ticket"
                    CssClass="tk-btn"
                    OnClick="btnReopen_Click" />

            </asp:Panel>

            <!-- Close Details -->
            <div class="tk-section">

                <asp:Button ID="btnCloseDetails" runat="server"
                    Text="Close Window"
                    CssClass="tk-btn tk-btn-grey"
                    OnClick="btnCloseDetails_Click" />

            </div>

        </div>

    </asp:Panel>
</asp:Content>
