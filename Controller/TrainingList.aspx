<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="TrainingList.aspx.cs" Inherits="HRMS.Controller.TrainingList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Training
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-wrapper">
        <div class="content">

            <!-- Page header -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Training</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Admin.aspx"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Performance</li>
                            <li class="breadcrumb-item active" aria-current="page">Training List</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="mb-2">
                        <a href="AddTraining.aspx" class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-circle-plus me-2"></i>Add Training
                        </a>
                    </div>
                    <div class="head-icons ms-2">
                        <a href="javascript:void(0);" id="collapse-header" title="Collapse">
                            <i class="ti ti-chevrons-up"></i>
                        </a>
                    </div>
                </div>
            </div>

            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" CssClass="d-block mb-3 text-danger"></asp:Label>

            <!-- Training list -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5>Training List</h5>
                    <div class="dropdown">
                        <a href="javascript:void(0);" class="btn btn-white border-0 dropdown-toggle d-inline-flex align-items-center fs-12" data-bs-toggle="dropdown">
                            <span id="sortLabel">Sort By: Ascending</span>
                        </a>
                        <ul class="dropdown-menu dropdown-menu-end p-3">
                            <li><a href="javascript:void(0);" class="dropdown-item rounded-1 sort-option" data-dir="asc">Ascending</a></li>
                            <li><a href="javascript:void(0);" class="dropdown-item rounded-1 sort-option" data-dir="desc">Descending</a></li>
                        </ul>
                    </div>
                </div>

                <div class="card-body p-0 py-3">
                    <div class="custom-datatable-filter table-responsive">
                        <table class="table" id="tblTraining">
                            <thead class="thead-light">
                                <tr>
                                    <th>TrainingId</th>
                                    <th>Trainer Name</th>
                                    <th>Training Type</th>
                                    <th>User (Employee)</th>
                                    <th>Training Cost</th>
                                    <th>Description</th>
                                    <th>Status</th>
                                    <th>Start Date</th>
                                    <th>End Date</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTraining" runat="server" OnItemCommand="rptTraining_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("TrainingId") %></td>
                                            <td><%#: Eval("TrainerName") %></td>
                                            <td><%#: Eval("TrainingTypeName") %></td>
                                            <td><%#: Eval("EmployeeName") %></td>
                                            <td><%#: Eval("TrainingCost") %></td>
                                            <td><%#: Eval("Description") %></td>
                                            <td>
                                                <span class='badge <%# Eval("Status").ToString() == "Active" ? "badge-success" : "badge-danger" %> d-inline-flex align-items-center badge-xs'>
                                                    <i class="ti ti-point-filled me-1"></i><%#: Eval("Status") %>
                                                </span>
                                            </td>
                                            <td><%# Eval("StartDate") %></td>
                                            <td><%# Eval("EndDate") %></td>
                                            <td>
                                                <div class="action-icon d-inline-flex">
                                                    <asp:LinkButton runat="server" CommandName="DeleteTraining" CommandArgument='<%# Eval("TrainingId") %>'
                                                        OnClientClick="return confirm('Delete this training?');" ToolTip="Delete" CssClass="me-2">
                                                        <i class="ti ti-trash"></i>
                                                    </asp:LinkButton>
                                                    <a href='AddTraining.aspx?id=<%# Eval("TrainingId") %>' title="Edit"><i class="ti ti-edit"></i></a>
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
    <script>
$(function () {
    if (!$.fn.DataTable) return;

    var table = $('#tblTraining').DataTable({
        pageLength: 5,
        lengthMenu: [5, 10, 25, 50],
        order: [[0, 'asc']],
        columnDefs: [{ orderable: false, targets: 9 }],
        language: {
            search: '',
            searchPlaceholder: 'Search',
            lengthMenu: 'Row Per Page _MENU_ Entries',
            info: 'Showing _START_ to _END_ of _TOTAL_ entries',
            paginate: { previous: 'Previous', next: 'Next' }
        }
    });

    // "Sort By" dropdown
    $('.sort-option').on('click', function () {
        var dir = $(this).data('dir');
        table.order([0, dir]).draw();
        $('#sortLabel').text('Sort By: ' + (dir === 'asc' ? 'Ascending' : 'Descending'));
    });

    // Collapse the page header icon
    $('#collapse-header').on('click', function () {
        $('.page-breadcrumb').slideUp();
    });
});
</script>
</asp:Content>
