<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true"
    CodeBehind="PayslipReport.aspx.cs" Inherits="HRMS.PayslipReport" %>
<%@ Import Namespace="HRMS.ReportLogic" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Payslip Report
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Wrapper -->
    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Payslip Report</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item"><a href="Admin.aspx"><i class="ti ti-smart-home"></i></a></li>
                            <li class="breadcrumb-item">HR</li>
                            <li class="breadcrumb-item active" aria-current="page">Payslip Report</li>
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
                        <p class="small mb-1">Total Payroll</p>
                        <h3 class="mb-0"><asp:Literal ID="litC0" runat="server" /></h3>
                        </div>
                        <span class="rounded-circle bg-primary text-white d-inline-flex align-items-center justify-content-center flex-shrink-0" style="width:48px;height:48px"><i class="ti ti-cash" style="font-size:22px"></i></span>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Deductions</p>
                        <h3 class="mb-0"><asp:Literal ID="litC1" runat="server" /></h3>
                        </div>
                        <span class="rounded-circle bg-danger text-white d-inline-flex align-items-center justify-content-center flex-shrink-0" style="width:48px;height:48px"><i class="ti ti-receipt-tax" style="font-size:22px"></i></span>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Net Pay</p>
                        <h3 class="mb-0"><asp:Literal ID="litC2" runat="server" /></h3>
                        </div>
                        <span class="rounded-circle bg-success text-white d-inline-flex align-items-center justify-content-center flex-shrink-0" style="width:48px;height:48px"><i class="ti ti-wallet" style="font-size:22px"></i></span>
                    </div>
                    </div></div></div>
                    <div class="col-md-6 d-flex"><div class="card flex-fill"><div class="card-body">
                    <div class="d-flex align-items-center justify-content-between">
                        <div>
                        <p class="small mb-1">Earnings</p>
                        <h3 class="mb-0"><asp:Literal ID="litC3" runat="server" /></h3>
                        </div>
                        <span class="rounded-circle bg-info text-white d-inline-flex align-items-center justify-content-center flex-shrink-0" style="width:48px;height:48px"><i class="ti ti-coin" style="font-size:22px"></i></span>
                    </div>
                    </div></div></div>
                    </div>
                </div>
                <!-- /Summary cards -->

                <!-- Chart -->
                <div class="col-xl-6 d-flex">
                    <div class="card flex-fill">
                        <div class="card-header pb-2">
                            <h5 class="mb-0"><i class="ti ti-chart-bar text-danger me-2"></i>Payroll</h5>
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
                    <h5 class="mb-2">Payslip List</h5>
                    <div class="d-flex align-items-center flex-wrap">
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select w-auto me-2 mb-2" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                            <asp:ListItem Text="Month" Value="" />
                            <asp:ListItem Text="January" Value="January" />
                            <asp:ListItem Text="February" Value="February" />
                            <asp:ListItem Text="March" Value="March" />
                            <asp:ListItem Text="April" Value="April" />
                            <asp:ListItem Text="May" Value="May" />
                            <asp:ListItem Text="June" Value="June" />
                            <asp:ListItem Text="July" Value="July" />
                            <asp:ListItem Text="August" Value="August" />
                            <asp:ListItem Text="September" Value="September" />
                            <asp:ListItem Text="October" Value="October" />
                            <asp:ListItem Text="November" Value="November" />
                            <asp:ListItem Text="December" Value="December" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive">
                        <table id="reportTable" class="table table-hover text-nowrap mb-0">
                            <thead><tr><th>Payslip ID</th><th>Name</th><th>Paid Amount</th><th>Paid Month</th><th>Paid Year</th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptList" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: Eval("PayslipId") %></td>
                                            <td><img src="<%# ResolveUrl(Eval("ProfilePicture").ToString()) %>" class="rounded-circle me-2" width="32" height="32" alt="" style="object-fit:cover" onerror="this.onerror=null;this.src='data:image/svg+xml;utf8,<svg xmlns=%22http://www.w3.org/2000/svg%22 width=%2232%22 height=%2232%22><rect width=%2232%22 height=%2232%22 fill=%22%23adb5bd%22/></svg>'" /><%#: Eval("FullName") %></td>
                                            <td><%#: Eval("PaidAmount", "{0:0.00}") %></td>
                                            <td><%#: Eval("Month") %></td>
                                            <td><%#: Eval("Year") %></td>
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
                chart: { type: 'area', height: 300, toolbar: { show: false } }, noData: { text: 'No data available' },
                stroke: { curve: 'smooth', width: 3 },
                series: [{ name: 'Total Salary', data: d.map(function (x) { return x.Total; }) }],
                xaxis: { categories: d.map(function (x) { return x.Month; }) },
                colors: ['#FF6EB4'], legend: { position: 'top' }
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
