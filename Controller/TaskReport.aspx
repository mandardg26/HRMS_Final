<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true"
    CodeBehind="TaskReport.aspx.cs" Inherits="HRMS.TaskReport" %>
<%@ Import Namespace="HRMS.ReportLogic" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Task Report
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Task Report</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item"><a href="Admin.aspx"><i class="ti ti-smart-home"></i></a></li>
                            <li class="breadcrumb-item">HR</li>
                            <li class="breadcrumb-item active" aria-current="page">Task Report</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="me-2 mb-2">
                        <div class="dropdown">
                            <a href="javascript:void(0);" class="dropdown-toggle btn btn-outline-secondary d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                <i class="ti ti-file-export me-1"></i>Export
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end p-3">
                                <li>
                                    <asp:LinkButton ID="btnExport" runat="server" CssClass="dropdown-item rounded-1" OnClick="btnExport_Click"><i class="ti ti-file-type-xls me-1"></i>Export as Excel (CSV)</asp:LinkButton>
                                </li>
                            </ul>
                        </div>
                    </div>
                    <div class="head-icons ms-2 mb-2">
                        <a href="javascript:void(0);" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>
            <!-- /Breadcrumb -->

            <div class="row">
                <!-- Summary cards -->
                <div class="col-xl-6 d-flex">
                    <div class="row flex-fill">
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Total Tasks</p>
                        <h3 class="mb-0"><asp:Literal ID="litC0" runat="server" /></h3>
                        </div>
                        <div class="mini-donut" data-percent="<%= pct0 %>" data-color="#FF6F28"></div>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Completed Tasks</p>
                        <h3 class="mb-0"><asp:Literal ID="litC1" runat="server" /></h3>
                        </div>
                        <div class="mini-donut" data-percent="<%= pct1 %>" data-color="#03C95A"></div>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">OnHold Tasks</p>
                        <h3 class="mb-0"><asp:Literal ID="litC2" runat="server" /></h3>
                        </div>
                        <div class="mini-donut" data-percent="<%= pct2 %>" data-color="#FF6F28"></div>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Overdue Tasks</p>
                        <h3 class="mb-0"><asp:Literal ID="litC3" runat="server" /></h3>
                        </div>
                        <div class="mini-donut" data-percent="<%= pct3 %>" data-color="#E70D0D"></div>
                    </div>
                    </div></div></div>
                    </div>
                </div>
                <!-- /Summary cards -->

                <!-- Chart -->
                <div class="col-xl-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-header pb-2">
                            <h5 class="mb-0"><i class="ti ti-chart-bar text-danger me-2"></i>Tasks</h5>
                        </div>
                        <div class="card-body">
                            <div id="reportChart"></div>
                            <asp:HiddenField ID="hfChart" runat="server" />
                        </div>
                    </div>
                </div>
                <!-- /Chart -->
            </div>

            <!-- List -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap pb-0">
                    <h5 class="mb-2">Tasks List</h5>
                    <div class="d-flex align-items-center flex-wrap">
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select w-auto me-2 mb-2" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Text="Select Priority" Value="" />
                            <asp:ListItem Text="High" Value="High" />
                            <asp:ListItem Text="Medium" Value="Medium" />
                            <asp:ListItem Text="Low" Value="Low" />
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select w-auto me-2 mb-2" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Text="Select Status" Value="" />
                            <asp:ListItem Text="Completed" Value="Completed" />
                            <asp:ListItem Text="Inprogress" Value="Inprogress" />
                            <asp:ListItem Text="Onhold" Value="Onhold" />
                            <asp:ListItem Text="Pending" Value="Pending" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive">
                        <table id="reportTable" class="table table-hover text-nowrap mb-0">
                            <thead><tr><th>Task ID</th><th>Task Name</th><th>Project Name</th><th>Due Date</th><th>Priority</th><th>Status</th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptList" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: Eval("TaskId") %></td>
                                            <td><%#: Eval("TaskName") %></td>
                                            <td><%#: Eval("ProjectName") %></td>
                                            <td><%#: Eval("DueDate", "{0:dd-MM-yyyy}") %></td>
                                            <td><span class="badge <%# Eval("PriorityClass") %>"><%#: Eval("Priority") %></span></td>
                                            <td><span class="badge <%# Eval("StatusClass") %>"><%#: Eval("Status") %></span></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <!-- /List -->

        </div>
    </div>
    <!-- /Page Wrapper -->

    <script>
        // jQuery / ApexCharts are loaded by Admin.Master at the bottom of the page,
        // so everything below runs after the page has fully loaded.
        window.addEventListener("load", function () {
            var d = JSON.parse(document.getElementById("<%= hfChart.ClientID %>").value || "[]");

            new ApexCharts(document.querySelector("#reportChart"), {
                chart: { type: 'donut', height: 320 }, noData: { text: 'No data available' },
                series: d.map(function (x) { return x.Value; }),
                labels: d.map(function (x) { return x.Label; }),
                legend: { position: 'right' }
            }).render();

            document.querySelectorAll(".mini-donut").forEach(function (el) {
                new ApexCharts(el, {
                    chart: { type: 'radialBar', height: 90, width: 90, sparkline: { enabled: true } },
                    series: [parseFloat(el.getAttribute("data-percent")) || 0],
                    plotOptions: { radialBar: { hollow: { size: '55%' }, dataLabels: { show: false } } },
                    colors: [el.getAttribute("data-color")]
                }).render();
            });

            // searchable / sortable table ("Show 10 entries" + "Search")
            var css = document.createElement("link");
            css.rel = "stylesheet";
            css.href = "<%= ResolveUrl("~/assets/css/dataTables.bootstrap5.min.css") %>";
            document.head.appendChild(css);
            function loadJs(src, done) {
                var s = document.createElement("script");
                s.src = src; s.onload = done;
                document.body.appendChild(s);
            }
            loadJs("<%= ResolveUrl("~/assets/js/jquery.dataTables.min.js") %>", function () {
                loadJs("<%= ResolveUrl("~/assets/js/dataTables.bootstrap5.min.js") %>", function () {
                    $("#reportTable").DataTable({ order: [], pageLength: 10 });
                });
            });
        });
</script>
</asp:Content>
