<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true"
    CodeBehind="ProjectReport.aspx.cs" Inherits="HRMS.ProjectReport" %>
<%@ Import Namespace="HRMS.ReportLogic" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Project Report
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Project Report</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item"><a href="Admin.aspx"><i class="ti ti-smart-home"></i></a></li>
                            <li class="breadcrumb-item">HR</li>
                            <li class="breadcrumb-item active" aria-current="page">Project Report</li>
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
                        <p class="small mb-1">Total Projects</p>
                        <h3 class="mb-0"><asp:Literal ID="litC0" runat="server" /></h3>
                        <div class="progress mt-3" style="height:6px">
                            <div class="progress-bar bg-danger" style="width: <%= pct0 %>%"></div>
                        </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                        <p class="small mb-1">Completed Projects</p>
                        <h3 class="mb-0"><asp:Literal ID="litC1" runat="server" /></h3>
                        <div class="progress mt-3" style="height:6px">
                            <div class="progress-bar bg-success" style="width: <%= pct1 %>%"></div>
                        </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                        <p class="small mb-1">Overdue Projects</p>
                        <h3 class="mb-0"><asp:Literal ID="litC2" runat="server" /></h3>
                        <div class="progress mt-3" style="height:6px">
                            <div class="progress-bar bg-danger" style="width: <%= pct2 %>%"></div>
                        </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                        <p class="small mb-1">Onhold Projects</p>
                        <h3 class="mb-0"><asp:Literal ID="litC3" runat="server" /></h3>
                        <div class="progress mt-3" style="height:6px">
                            <div class="progress-bar bg-secondary" style="width: <%= pct3 %>%"></div>
                        </div>
                    </div></div></div>
                    </div>
                </div>
                <!-- /Summary cards -->

                <!-- Chart -->
                <div class="col-xl-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-header pb-2">
                            <h5 class="mb-0"><i class="ti ti-chart-bar text-danger me-2"></i>Projects By Tasks</h5>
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
                    <h5 class="mb-2">Project List</h5>
                    <div class="d-flex align-items-center flex-wrap">
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select w-auto me-2 mb-2" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Text="Select Priority" Value="" />
                            <asp:ListItem Text="High" Value="High" />
                            <asp:ListItem Text="Medium" Value="Medium" />
                            <asp:ListItem Text="Low" Value="Low" />
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select w-auto me-2 mb-2" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Text="Select Status" Value="" />
                            <asp:ListItem Text="Active" Value="Active" />
                            <asp:ListItem Text="Inactive" Value="Inactive" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive">
                        <table id="reportTable" class="table table-hover text-nowrap mb-0">
                            <thead><tr><th>Project ID</th><th>Project Name</th><th>Leader</th><th>Members</th><th>Deadline</th><th>Priority</th><th>Status</th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptList" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: Eval("ProjectId") %></td>
                                            <td><%#: Eval("ProjectName") %></td>
                                            <td><%#: Eval("Leader") %></td>
                                            <td><span class="d-inline-flex"><img src="<%# ResolveUrl(Eval("Member1").ToString()) %>" class="rounded-circle border border-white" width="28" height="28" alt="" onerror="this.onerror=null;this.src='data:image/svg+xml;utf8,<svg xmlns=%22http://www.w3.org/2000/svg%22 width=%2232%22 height=%2232%22><rect width=%2232%22 height=%2232%22 fill=%22%23adb5bd%22/></svg>'" style="object-fit:cover;display:<%# Eval("Member1").ToString() == "" ? "none" : "inline-block" %>" /><img src="<%# ResolveUrl(Eval("Member2").ToString()) %>" class="rounded-circle border border-white" width="28" height="28" alt="" onerror="this.onerror=null;this.src='data:image/svg+xml;utf8,<svg xmlns=%22http://www.w3.org/2000/svg%22 width=%2232%22 height=%2232%22><rect width=%2232%22 height=%2232%22 fill=%22%23adb5bd%22/></svg>'" style="object-fit:cover;margin-left:-8px;display:<%# Eval("Member2").ToString() == "" ? "none" : "inline-block" %>" /><img src="<%# ResolveUrl(Eval("Member3").ToString()) %>" class="rounded-circle border border-white" width="28" height="28" alt="" onerror="this.onerror=null;this.src='data:image/svg+xml;utf8,<svg xmlns=%22http://www.w3.org/2000/svg%22 width=%2232%22 height=%2232%22><rect width=%2232%22 height=%2232%22 fill=%22%23adb5bd%22/></svg>'" style="object-fit:cover;margin-left:-8px;display:<%# Eval("Member3").ToString() == "" ? "none" : "inline-block" %>" /></span></td>
                                            <td><%#: Eval("Deadline", "{0:dd-MM-yyyy}") %></td>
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
                chart: { type: 'pie', height: 320 }, noData: { text: 'No data available' },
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
