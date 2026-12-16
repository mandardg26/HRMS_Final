<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="UserTicketList.aspx.cs" Inherits="HRMS.Controller.UserTicketList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <style>
        /* ---------- Dashboard cards (same look as EmployeeTickets) ---------- */
        .dashboard-card {
            position: relative;
            background: #fff;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            padding: 20px;
            height: 155px;
            box-shadow: 0 2px 5px rgba(0,0,0,.05);
        }

        .dashboard-icon {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            border: 1px dashed currentColor;
            font-size: 20px;
        }

        .dashboard-content {
            position: absolute;
            bottom: 18px;
            left: 20px;
        }

            .dashboard-content h6 {
                color: #666;
                font-size: 13px;
            }

            .dashboard-content h3 {
                font-size: 23px;
                font-weight: 600;
                margin: 0;
            }

        .total-card .dashboard-icon { color: #e5a16e; background: #fff5ed; }
        .progress-card .dashboard-icon { color: #e9c52b; background: #fff9df; }
        .high-card .dashboard-icon { color: #e35c7d; background: #fff0f3; }
        .low-card .dashboard-icon { color: #5cc3b5; background: #e5faf5; }

        /* ---------- Buttons ---------- */
        .btn.orange-btn {
            background: #f36b21 !important;
            color: #fff !important;
            border: none !important;
        }

            .btn.orange-btn:hover {
                background: #dc5c18 !important;
                color: #fff !important;
            }

        /* ---------- Ticket card ---------- */
        .employee-ticket-card {
            border: 1px solid #e5e5e5;
            border-radius: 6px;
            margin-bottom: 22px;
            box-shadow: 0 1px 3px rgba(0,0,0,.06);
        }

            .employee-ticket-card .card-header {
                background: #fff;
                padding: 16px 20px;
            }

            .employee-ticket-card .card-body {
                padding: 20px;
            }

        .ticket-title {
            color: #3485dc;
            font-weight: 600;
        }

        .ticket-id {
            background: #2589ed;
            color: white;
            padding: 4px 12px;
            border-radius: 15px;
            font-size: 12px;
        }

        .ticket-priority {
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 600;
        }

        .p-high { background: #f8d7da; color: #dc3545; }
        .p-medium { background: #fff3cd; color: #856404; }
        .p-low { background: #d1e7dd; color: #198754; }

        .ticket-status {
            padding: 3px 10px;
            border-radius: 4px;
            font-size: 12px;
        }

        .s-raised { background: #3b5b9d; color: white; }
        .s-assigned { background: #7b4fa8; color: white; }
        .s-progress { background: #e07b00; color: white; }
        .s-solution { background: #12877f; color: white; }
        .s-reopened { background: #c0392b; color: white; }
        .s-closed { background: #6c757d; color: white; }

        .ticket-info {
            color: #777;
            font-size: 14px;
        }

        .ticket-description {
            border-top: 1px solid #ddd;
            padding-top: 15px;
            margin-top: 12px;
            color: #777;
        }

        .tk-empty {
            display: block;
            padding: 25px;
            text-align: center;
            color: #777;
        }

        .tk-message {
            display: block;
            margin: 10px 0;
            font-weight: 600;
        }

        /* ---------- Popups ---------- */
        .tk-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,.45);
            z-index: 99999;
            overflow: auto;
            display: block;
        }

        .tk-modal {
            background: white;
            width: 680px;
            max-width: 94%;
            margin: 40px auto;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 2px 5px rgba(0,0,0,.05);
        }

        .detail-label {
            color: #777;
            font-size: 13px;
            margin-bottom: 4px;
        }

        .detail-value {
            font-weight: 600;
            color: #333;
            margin-bottom: 15px;
            word-break: break-word;
        }

        .tk-section {
            border-top: 1px solid #eee;
            margin-top: 14px;
            padding-top: 12px;
        }

        .history-item {
            background: #fafafa;
            border: 1px solid #eee;
            border-radius: 5px;
            padding: 12px;
            margin-bottom: 10px;
        }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <!-- PAGE HEADER -->
            <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">

                <div>
                    <h3 class="mb-1">My Tickets</h3>

                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <i class="fa fa-home"></i>
                            </li>
                            <li class="breadcrumb-item">Employee</li>
                            <li class="breadcrumb-item active">Tickets</li>
                        </ol>
                    </nav>
                </div>

                <div class="d-flex align-items-center gap-2 flex-wrap">

                    <asp:LinkButton ID="btnAddNew" runat="server"
                        CssClass="btn orange-btn"
                        CausesValidation="false"
                        OnClientClick="return openRaise();"
                        OnClick="btnAddNew_Click">
                        <i class="fa fa-plus-circle"></i>
                        Raise New Ticket
                    </asp:LinkButton>

                </div>
            </div>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="tk-message text-success" />

            <!-- DASHBOARD -->
            <div class="row mb-4">

                <div class="col-xl-3 col-md-6 mb-3">
                    <div class="dashboard-card total-card">
                        <div class="dashboard-icon">
                            <i class="fa fa-folder-open"></i>
                        </div>
                        <div class="dashboard-content">
                            <h6>Total Tickets</h6>
                            <h3>
                                <asp:Label ID="lblTotal" runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6 mb-3">
                    <div class="dashboard-card progress-card">
                        <div class="dashboard-icon">
                            <i class="fa fa-spinner"></i>
                        </div>
                        <div class="dashboard-content">
                            <h6>In Progress</h6>
                            <h3>
                                <asp:Label ID="lblInProgress" runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6 mb-3">
                    <div class="dashboard-card high-card">
                        <div class="dashboard-icon">
                            <i class="fa fa-exclamation-circle"></i>
                        </div>
                        <div class="dashboard-content">
                            <h6>High Priority</h6>
                            <h3>
                                <asp:Label ID="lblHigh" runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6 mb-3">
                    <div class="dashboard-card low-card">
                        <div class="dashboard-icon">
                            <i class="fa fa-check-circle"></i>
                        </div>
                        <div class="dashboard-content">
                            <h6>Low Priority</h6>
                            <h3>
                                <asp:Label ID="lblLow" runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>
                </div>

            </div>

            <!-- TICKET LIST HEADER + FILTERS -->
            <div class="card mb-4">
                <div class="card-body d-flex justify-content-between align-items-center flex-wrap">

                    <h5 class="mb-0">Ticket List</h5>

                    <div class="d-flex flex-wrap align-items-center gap-3">

                        <div>
                            Priority:
                            <asp:DropDownList ID="ddlPriority" runat="server"
                                CssClass="form-select d-inline-block w-auto"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="Filter_Changed">

                                <asp:ListItem Text="All" Value="All" />
                                <asp:ListItem Text="High" Value="High" />
                                <asp:ListItem Text="Medium" Value="Medium" />
                                <asp:ListItem Text="Low" Value="Low" />

                            </asp:DropDownList>
                        </div>

                        <div>
                            Status:
                            <asp:DropDownList ID="ddlStatus" runat="server"
                                CssClass="form-select d-inline-block w-auto"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="Filter_Changed">

                                <asp:ListItem Text="All" Value="All" />
                                <asp:ListItem Text="Open" Value="Open" />
                                <asp:ListItem Text="Raised" Value="Raised" />
                                <asp:ListItem Text="Assigned" Value="Assigned" />
                                <asp:ListItem Text="In Progress" Value="In Progress" />
                                <asp:ListItem Text="Solution Provided" Value="Solution Provided" />
                                <asp:ListItem Text="Reopened" Value="Reopened" />
                                <asp:ListItem Text="Closed" Value="Closed" />

                            </asp:DropDownList>
                        </div>

                        <div>
                            Sort:
                            <asp:DropDownList ID="ddlSort" runat="server"
                                CssClass="form-select d-inline-block w-auto"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="Filter_Changed">

                                <asp:ListItem Text="Newest First" Value="Newest" />
                                <asp:ListItem Text="Oldest First" Value="Oldest" />

                            </asp:DropDownList>
                        </div>

                    </div>
                </div>
            </div>

            <!-- CARD VIEW -->
            <asp:Repeater ID="rptTickets" runat="server"
                OnItemCommand="rptTickets_ItemCommand">

                <ItemTemplate>

                    <div class="card employee-ticket-card">

                        <div class="card-header d-flex justify-content-between align-items-center">

                            <span class="ticket-title">
                                <%#: TicketNo(Container.DataItem) %> -
                                <%#: Eval("Subject") %>
                            </span>

                            <span class='ticket-priority <%# PriorityClass(Eval("Priority")) %>'>
                                <%#: Eval("Priority") %>
                            </span>

                        </div>

                        <div class="card-body">

                            <div class="mb-3">
                                <span class="ticket-id">
                                    Ticket ID: <%#: Eval("TicketId") %>
                                </span>

                                <span class='ticket-status ms-2 <%# StatusClass(Eval("Status")) %>'>
                                    <%#: Eval("Status") %>
                                </span>
                            </div>

                            <div class="ticket-info mb-1">
                                <strong>Raised by:</strong>
                                <%#: Eval("RaisedByName") %>
                                &nbsp;&nbsp;|&nbsp;&nbsp;
                                <strong>Assigned to:</strong>
                                <%#: AssignedText(Eval("AssignedToName")) %>
                            </div>

                            <div class="ticket-info mb-3">
                                <strong>Created:</strong>
                                <%# Eval("CreatedDate") %>
                            </div>

                            <div class="ticket-description">
                                <strong>Description:</strong>
                                <%#: Eval("Description") %>
                            </div>

                            <div class="mt-3">
                                <asp:LinkButton ID="lnkView" runat="server"
                                    CssClass="btn btn-light border btn-sm"
                                    CommandName="view"
                                    CommandArgument='<%# Eval("TicketId") %>'
                                    CausesValidation="false">
                                    <i class="fa fa-eye"></i>
                                    View Details
                                </asp:LinkButton>
                            </div>

                        </div>
                    </div>

                </ItemTemplate>

            </asp:Repeater>

            <asp:Label ID="lblEmpty" runat="server"
                CssClass="tk-empty"
                Text="No tickets found."
                Visible="false" />

        </div>
    </div>


    <!-- ================= RAISE TICKET POPUP ================= -->
    <asp:Panel ID="pnlAdd" runat="server"
        CssClass="tk-overlay" style="display:none">

        <div class="tk-modal">

            <h5 class="mb-4">Raise New Ticket</h5>

            <asp:Label ID="lblAddMessage" runat="server"
                CssClass="d-block mb-3 fw-bold"
                ForeColor="Red" />

            <div class="mb-3">
                <label class="form-label">Subject <span class="text-danger">*</span></label>

                <asp:TextBox ID="txtSubject" runat="server"
                    CssClass="form-control"
                    MaxLength="200"
                    placeholder="Enter ticket subject" />
            </div>

            <div class="mb-3">
                <label class="form-label">Description <span class="text-danger">*</span></label>

                <asp:TextBox ID="txtDescription" runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine" Rows="5"
                    placeholder="Describe your issue" />
            </div>

            <div class="mb-3">
                <label class="form-label">Priority <span class="text-danger">*</span></label>

                <asp:DropDownList ID="ddlNewPriority" runat="server"
                    CssClass="form-select">

                    <asp:ListItem Text="-- Select Priority --" Value="" Selected="True" />
                    <asp:ListItem Text="High" Value="High" />
                    <asp:ListItem Text="Medium" Value="Medium" />
                    <asp:ListItem Text="Low" Value="Low" />

                </asp:DropDownList>
            </div>

            <div class="mb-4">
                <label class="form-label">Attachment (Optional)</label>

                <asp:FileUpload ID="fuAttachment" runat="server"
                    CssClass="form-control" />

                <small class="text-muted">Allowed files: PDF, DOC, DOCX, JPG, JPEG, PNG, TXT. Maximum size: 5 MB.
                </small>
            </div>

            <div class="d-flex gap-2">

                <asp:Button ID="btnSave" runat="server"
                    Text="Submit Ticket"
                    CssClass="btn orange-btn"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnCancelAdd" runat="server"
                    Text="Cancel"
                    CssClass="btn btn-light border"
                    CausesValidation="false"
                    OnClientClick="return closeRaise();"
                    OnClick="btnCancelAdd_Click" />

            </div>

        </div>

    </asp:Panel>


    <!-- ================= TICKET DETAILS POPUP ================= -->
    <asp:Panel ID="pnlDetails" runat="server"
        CssClass="tk-overlay" Visible="false">

        <asp:HiddenField ID="hdnTicketId" runat="server" />

        <div class="tk-modal">

            <h5 class="mb-4">Ticket Details</h5>

            <asp:Label ID="lblDetailMessage" runat="server"
                CssClass="d-block mb-3 fw-bold text-danger" />

            <div class="row">

                <div class="col-md-4">
                    <div class="detail-label">Ticket No</div>
                    <div class="detail-value">
                        <asp:Label ID="lblTicketNo" runat="server" />
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="detail-label">Priority</div>
                    <div class="detail-value">
                        <asp:Label ID="lblPriority" runat="server" />
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="detail-label">Status</div>
                    <div class="detail-value">
                        <asp:Label ID="lblStatus" runat="server" />
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="detail-label">Subject</div>
                    <div class="detail-value">
                        <asp:Label ID="lblSubject" runat="server" />
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="detail-label">Description</div>
                    <div class="detail-value">
                        <asp:Label ID="lblDescription" runat="server" />
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="detail-label">Raised By</div>
                    <div class="detail-value">
                        <asp:Label ID="lblRaisedBy" runat="server" />
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="detail-label">Assigned To</div>
                    <div class="detail-value">
                        <asp:Label ID="lblAssignedTo" runat="server" />
                    </div>
                </div>

                <div class="col-md-4">
                    <div class="detail-label">Assigned By</div>
                    <div class="detail-value">
                        <asp:Label ID="lblAssignedBy" runat="server" />
                    </div>
                </div>

                <div class="col-md-12">
                    <div class="detail-label">Solution</div>
                    <div class="detail-value">
                        <asp:Label ID="lblSolution" runat="server" />
                    </div>
                </div>

            </div>


            <!-- Attachments -->
            <div class="tk-section">

                <h6>Attachments</h6>

                <asp:Repeater ID="rptAttachments" runat="server">
                    <ItemTemplate>

                        <div class="history-item">

                            <i class="fa fa-paperclip"></i>

                            <asp:HyperLink ID="lnkAttachment" runat="server"
                                Text='<%# Eval("FileName") %>'
                                NavigateUrl='<%# ResolveUrl(Convert.ToString(Eval("FilePath"))) %>'
                                Target="_blank" />

                            <br />

                            <small class="text-muted">Uploaded by <%#: Eval("UploadedByName") %>
                            </small>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

                <asp:Label ID="lblNoAttachments" runat="server"
                    CssClass="text-muted d-block mb-2"
                    Text="No attachments available."
                    Visible="false" />

            </div>


            <!-- Comments -->
            <div class="tk-section">

                <h6>Comments &amp; Solution History</h6>

                <asp:Repeater ID="rptComments" runat="server">
                    <ItemTemplate>

                        <div class="history-item">

                            <div class="d-flex justify-content-between flex-wrap">
                                <strong><%#: Eval("CommentByName") %></strong>
                                <small class="text-muted"><%# Eval("CreatedDate") %></small>
                            </div>

                            <p class="mt-2 mb-0"><%#: Eval("CommentText") %></p>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

                <asp:Label ID="lblNoComments" runat="server"
                    CssClass="text-muted d-block mb-2"
                    Text="No comments or solutions yet."
                    Visible="true" />

                <asp:Panel ID="pnlComment" runat="server">

                    <asp:TextBox ID="txtComment" runat="server"
                        CssClass="form-control mb-2"
                        TextMode="MultiLine"
                        Rows="2"
                        placeholder="Enter your comment" />

                    <asp:FileUpload ID="fuCommentFile" runat="server"
                        CssClass="form-control mb-2" />

                    <asp:Button ID="btnAddComment" runat="server"
                        Text="Add Comment"
                        CssClass="btn btn-secondary btn-sm"
                        OnClick="btnAddComment_Click" />

                </asp:Panel>

            </div>


            <!-- Solution Confirmation -->
            <asp:Panel ID="pnlConfirm" runat="server"
                CssClass="tk-section" Visible="false">

                <h6>Review Submitted Solution</h6>

                <asp:Button ID="btnAccept" runat="server"
                    Text="Accept and Close"
                    CssClass="btn btn-success btn-sm"
                    OnClick="btnAccept_Click" />

                <asp:Button ID="btnReopen" runat="server"
                    Text="Reopen Ticket"
                    CssClass="btn btn-warning btn-sm"
                    OnClick="btnReopen_Click" />

            </asp:Panel>


            <!-- Close Details -->
            <div class="tk-section">

                <asp:Button ID="btnCloseDetails" runat="server"
                    Text="Close Window"
                    CssClass="btn btn-light border"
                    CausesValidation="false"
                    OnClick="btnCloseDetails_Click" />

            </div>

        </div>

    </asp:Panel>

    <script type="text/javascript">
        // Opens / closes the Raise Ticket form in the browser, with no postback,
        // so it works even if the theme's JavaScript interferes with __doPostBack.
        function openRaise() {
            var p = document.getElementById('<%= pnlAdd.ClientID %>');
            if (p) { p.style.display = 'block'; }
            return false;
        }

        function closeRaise() {
            var p = document.getElementById('<%= pnlAdd.ClientID %>');
            if (p) { p.style.display = 'none'; }
            return false;
        }
    </script>

</asp:Content>
