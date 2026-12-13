
<%@ Page Title="Employee Tickets" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerTicketList.aspx.cs" Inherits="HRMS.Controller.ManagerTicketList" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .manager-ticket-page {
            position: fixed;
            top: 100px;
            left: 265px;
            right: 20px;
            bottom: 15px;
            overflow-y: auto;
            z-index: 100;
            background: #f5f7fa;
            padding: 25px;
        }

        .ticket-heading {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 22px;
        }

        .ticket-heading h2 {
            font-size: 25px;
            font-weight: 600;
            color: #202c4b;
            margin: 0;
        }

        .ticket-heading p {
            color: #6c757d;
            margin: 5px 0 0;
        }

        .ticket-count {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            padding: 10px 16px;
            border-radius: 8px;
            font-weight: 600;
            color: #202c4b;
        }

        .filter-card {
            background: #fff;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 22px;
            box-shadow: 0 2px 10px rgba(0,0,0,.04);
        }

        .filter-card label {
            display: block;
            font-weight: 600;
            margin-bottom: 7px;
            color: #344054;
        }

        .filter-card .form-select {
            min-height: 42px;
        }

        .filter-btn {
            min-height: 42px;
            width: 100%;
        }

        .ticket-card {
            background: #fff;
            border: 1px solid #e8ebf0;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 16px;
            box-shadow: 0 2px 8px rgba(0,0,0,.035);
        }

        .ticket-card:hover {
            box-shadow: 0 5px 18px rgba(0,0,0,.08);
        }

        .ticket-top {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 15px;
            flex-wrap: wrap;
            border-bottom: 1px solid #edf0f3;
            padding-bottom: 14px;
            margin-bottom: 15px;
        }

        .ticket-title {
            font-size: 18px;
            font-weight: 600;
            color: #202c4b;
            margin-bottom: 5px;
        }

        .ticket-id {
            font-size: 13px;
            color: #777;
        }

        .ticket-info {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
        }

        .ticket-info label {
            display: block;
            font-size: 12px;
            color: #858b98;
            margin-bottom: 5px;
        }

        .ticket-info strong {
            color: #344054;
            font-size: 14px;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        .ticket-description {
            background: #f8f9fb;
            border-radius: 7px;
            padding: 12px;
            margin-top: 17px;
            color: #555;
            font-size: 14px;
            overflow-wrap: anywhere;
        }

        .ticket-description label {
            display: block;
            font-weight: 600;
            color: #344054;
            margin-bottom: 5px;
        }

        .ticket-status {
            display: inline-block;
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            background: #eaf2ff;
            color: #2463c7;
        }

        .ticket-priority {
            display: inline-block;
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            background: #fff4df;
            color: #a66a00;
        }

        .empty-message {
            display: block;
            background: #fff;
            border-radius: 10px;
            padding: 35px;
            text-align: center;
            color: #6c757d;
            border: 1px solid #e8ebf0;
        }

        @media (max-width: 991px) {
            .manager-ticket-page {
                left: 15px;
                right: 15px;
                top: 90px;
                padding: 15px;
            }

            .ticket-info {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 576px) {
            .ticket-info {
                grid-template-columns: 1fr;
            }

            .ticket-heading h2 {
                font-size: 21px;
            }
        }
    </style>

    <div class="manager-ticket-page">

        <!-- Page Heading -->
        <div class="ticket-heading">
            <div>
                <h2>Employee Tickets</h2>
                <p>View and manage employee support tickets.</p>
            </div>

            <div class="ticket-count">
                <asp:Label ID="lblCount" runat="server"
                    Text="Total Tickets: 0"></asp:Label>
            </div>
        </div>

        <!-- Filters -->
        <div class="filter-card">
            <div class="row g-3 align-items-end">

                <div class="col-md-5">
                    <label for="<%= ddlPriority.ClientID %>">Priority</label>

                    <asp:DropDownList ID="ddlPriority" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="All Priorities" Value="All"></asp:ListItem>
                        <asp:ListItem Text="Low" Value="Low"></asp:ListItem>
                        <asp:ListItem Text="Medium" Value="Medium"></asp:ListItem>
                        <asp:ListItem Text="High" Value="High"></asp:ListItem>
                        <asp:ListItem Text="Urgent" Value="Urgent"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-5">
                    <label for="<%= ddlStatus.ClientID %>">Status</label>

                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="All Statuses" Value="All"></asp:ListItem>
                        <asp:ListItem Text="Raised" Value="Raised"></asp:ListItem>
                        <asp:ListItem Text="Assigned" Value="Assigned"></asp:ListItem>
                        <asp:ListItem Text="In Progress" Value="In Progress"></asp:ListItem>
                        <asp:ListItem Text="Solution Provided" Value="Solution Provided"></asp:ListItem>
                        <asp:ListItem Text="Reopened" Value="Reopened"></asp:ListItem>
                        <asp:ListItem Text="Closed" Value="Closed"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-2">
                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search"
                        CssClass="btn btn-primary filter-btn"
                        OnClick="btnSearch_Click"
                        CausesValidation="false" />
                </div>

            </div>
        </div>

        <!-- Error / Empty Message -->
        <asp:Label ID="lblMessage" runat="server"
            CssClass="empty-message"
            Visible="false">
        </asp:Label>

        <!-- Ticket List -->
        <asp:Repeater ID="rptTickets" runat="server">

            <ItemTemplate>

                <div class="ticket-card">

                    <div class="ticket-top">

                        <div>
                            <div class="ticket-title">
                                <%#: Eval("TicketTitle") %>
                            </div>

                            <div class="ticket-id">
                                Ticket ID: #<%#: Eval("TicketId") %>
                            </div>
                        </div>

                        <div>
                            <span class="ticket-status">
                                <%#: Eval("Status") %>
                            </span>

                            &nbsp;

                            <span class="ticket-priority">
                                <%#: Eval("Priority") %>
                            </span>
                        </div>

                    </div>

                    <div class="ticket-info">

                        <div>
                            <label>Subject</label>
                            <strong><%#: Eval("Subject") %></strong>
                        </div>

                        <div>
                            <label>Category</label>
                            <strong><%#: Eval("EventCategory") %></strong>
                        </div>

                        <div>
                            <label>Raised By</label>
                            <strong><%#: Eval("RaisedByName") %></strong>
                        </div>

                        <div>
                            <label>Assigned To</label>
                            <strong><%#: Eval("AssignedToName") %></strong>
                        </div>

                        <div>
                            <label>Assigned By</label>
                            <strong><%#: Eval("AssignedByName") %></strong>
                        </div>

                        <div>
                            <label>Visibility</label>
                            <strong><%#: Eval("Visibility") %></strong>
                        </div>

                        <div>
                            <label>Created Date</label>
                            <strong>
                                <%# Eval("CreatedDate", "{0:dd MMM yyyy}") %>
                            </strong>
                        </div>

                    </div>

                    <div class="ticket-description">
                        <label>Description</label>
                        <%#: Eval("Description") %>
                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

    </div>

</asp:Content>
