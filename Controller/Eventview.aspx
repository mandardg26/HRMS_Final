<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="Eventview.aspx.cs" Inherits="HRMS.Controller.Eventview" %>
<%--<%@ Page Title="" Language="C#" MasterPageFile="~/User/User.Master" AutoEventWireup="true" CodeBehind="EventView.aspx.cs" Inherits="HRMS.User.EventView" %>--%>

<%-- CHANGE: MasterPageFile, Inherits namespace, and the 3 ContentPlaceHolderID values below
     to match your other user pages (copy them from any existing user page). --%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">Events</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/fullcalendar@5.10.1/main.min.css" rel="stylesheet" />
    <style>
        .event-panel { background: #f9f9f9; border: 1px solid #ddd; border-radius: 5px; padding: 24px; min-height: 700px; margin-bottom: 20px; }

        .event-panel table.event-grid { width: 100%; border: none; border-collapse: collapse; background: transparent; }
        .event-panel table.event-grid td { border: none; padding: 0 0 18px 0; background: transparent; }
        .event-item { background: #fff; border: 1px solid #ddd; border-radius: 7px; padding: 20px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }
        .event-item h4 { margin: 0 0 14px 0; font-weight: 700; }
        .event-date { color: #39a5aa; font-weight: 700; font-size: 18px; margin: 0; }
        .event-empty { text-align: center; color: #888; padding: 20px 0; }

        .event-panel tr.pager-row td { padding: 6px 0 0 0; }
        .event-panel tr.pager-row table { margin: 0 auto; }
        .event-panel tr.pager-row td td { padding: 0 4px; }
        .event-panel tr.pager-row a, .event-panel tr.pager-row span { display: inline-block; padding: 4px 10px; border: 1px solid #ddd; border-radius: 4px; text-decoration: none; background: #fff; }
        .event-panel tr.pager-row span { background: #f26522; color: #fff; border-color: #f26522; }
    </style>

    <div class="page-wrapper">
        <div class="content">
            <div class="row">
                <div class="col-lg-9">
                    <div class="card"><div class="card-body"><div id="calendar"></div></div></div>
                </div>
                <div class="col-lg-3">
                    <div class="event-panel">
                        <asp:GridView ID="gvEvents" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="event-grid"
                            GridLines="None"
                            ShowHeader="false"
                            AllowPaging="true" PageSize="10"
                            DataKeyNames="Id"
                            OnPageIndexChanging="gvEvents_PageIndexChanging">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <div class="event-item">
                                            <h4><%# Eval("Title") %></h4>
                                            <p class="event-date"><%# Eval("EventDate", "{0:yyyy-MM-dd}") %></p>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pager-row" HorizontalAlign="Center" />
                            <EmptyDataTemplate>
                                <div class="event-empty">No events found.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/fullcalendar@5.10.1/main.min.js"></script>
    <script>
        (function () {
            var pageUrl = '<%= Request.Url.AbsolutePath %>';

            function callServer(method, data) {
                return fetch(pageUrl + '/' + method, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json; charset=utf-8' },
                    body: JSON.stringify(data || {})
                }).then(function (r) {
                    if (!r.ok) {
                        return r.text().then(function (t) {
                            throw new Error(method + ' failed (' + r.status + '): ' + t.substring(0, 600));
                        });
                    }
                    return r.json();
                }).then(function (j) { return j.d; });
            }

            var calendar = new FullCalendar.Calendar(document.getElementById('calendar'), {
                initialView: 'dayGridMonth',
                height: 700,
                headerToolbar: { left: 'prev,next today', center: 'title', right: 'dayGridMonth,timeGridWeek,timeGridDay' }
            });
            calendar.render();

            callServer('GetEvents').then(function (events) {
                events.forEach(function (e) {
                    calendar.addEvent({ title: e.Title, start: e.Date, allDay: true, color: e.Color });
                });
            }).catch(function (err) { alert(err.message); });
        })();
    </script>
</asp:Content>