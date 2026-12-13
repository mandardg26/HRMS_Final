<%@ Page Title="Trainers" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Trainers.aspx.cs" Inherits="HRMS.Controller.Trainers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-wrapper">
        <div class="content">

            <!-- Page header -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
                <div class="my-auto mb-2">
                    <h2 class="mb-1">Trainers</h2>
                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Admin.aspx"><i class="ti ti-smart-home"></i></a>
                            </li>
                            <li class="breadcrumb-item">Performance</li>
                            <li class="breadcrumb-item active" aria-current="page">Trainers List</li>
                        </ol>
                    </nav>
                </div>
                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                    <div class="mb-2">
                        <a href="javascript:void(0);" id="btnAddNew" class="btn btn-primary d-flex align-items-center">
                            <i class="ti ti-circle-plus me-2"></i>Add Trainer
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

            <!-- List -->
            <div class="card">
                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                    <h5>Trainer List</h5>
                    <div class="dropdown">
                        <a href="javascript:void(0);" class="btn btn-white border-0 dropdown-toggle d-inline-flex align-items-center fs-12" data-bs-toggle="dropdown">
                            <span id="sortLabel">Sort By: Recently Added</span>
                        </a>
                        <ul class="dropdown-menu dropdown-menu-end p-3">
                            <li><a href="javascript:void(0);" class="dropdown-item rounded-1 sort-option" data-dir="desc" data-label="Recently Added">Recently Added</a></li>
                            <li><a href="javascript:void(0);" class="dropdown-item rounded-1 sort-option" data-dir="asc" data-label="Ascending">Ascending</a></li>
                        </ul>
                    </div>
                </div>

                <div class="card-body p-0 py-3">
                    <div class="custom-datatable-filter table-responsive">
                        <table class="table" id="tblTrainers">
                            <thead class="thead-light">
                                <tr>
                                    <th>TrainerId</th>
                                    <th>Name</th>
                                    <th>Phone</th>
                                    <th>Email</th>
                                    <th>Description</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTrainers" runat="server" OnItemCommand="rptTrainers_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("TrainerId") %></td>
                                            <td>
                                                <div class="d-flex align-items-center">
                                                    <img src='<%# PhotoUrl(Eval("ProfilePicture")) %>' class="avatar avatar-sm rounded-circle me-2" alt="" />
                                                    <span><%#: Eval("FullName") %></span>
                                                </div>
                                            </td>
                                            <td><%#: Eval("Phone") %></td>
                                            <td><%#: Eval("Email") %></td>
                                            <td><%#: Eval("Description") %></td>
                                            <td>
                                                <span class='badge <%# Eval("Status").ToString() == "Active" ? "badge-success" : "badge-danger" %> d-inline-flex align-items-center badge-xs'>
                                                    <i class="ti ti-point-filled me-1"></i><%#: Eval("Status") %>
                                                </span>
                                            </td>
                                            <td>
                                                <div class="action-icon d-inline-flex">
                                                    <asp:LinkButton runat="server" CommandName="EditTrainer" CommandArgument='<%# Eval("TrainerId") %>' ToolTip="Edit" CssClass="me-2">
                                                        <i class="ti ti-edit"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton runat="server" CommandName="DeleteTrainer" CommandArgument='<%# Eval("TrainerId") %>'
                                                        OnClientClick="return confirm('Delete this trainer?');" ToolTip="Delete">
                                                        <i class="ti ti-trash"></i>
                                                    </asp:LinkButton>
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

    <!-- Add / Edit popup -->
    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
    <asp:HiddenField ID="hdnShowModal" runat="server" Value="0" />

    <div class="modal fade" id="trainerModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Literal ID="litModalTitle" runat="server" Text="Add Trainer"></asp:Literal></h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Label ID="lblModalMessage" runat="server" EnableViewState="false" CssClass="d-block mb-3 text-danger"></asp:Label>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">First Name</label>
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Last Name</label>
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Role</label>
                            <asp:TextBox ID="txtRole" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Phone</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Description</label>
                            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label">Profile Photo (JPG, PNG or GIF, up to 2 MB)</label>
                            <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png,.gif" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
    <script>
        $(function () {
            var modal = new bootstrap.Modal(document.getElementById('trainerModal'));

            // Add button: clear the form and open the popup
            $('#btnAddNew').on('click', function () {
                document.getElementById('<%= hdnId.ClientID %>').value = '0';
                $('#trainerModal input[type=text], #trainerModal textarea').val('');
                document.getElementById('<%= ddlStatus.ClientID %>').value = 'Active';
                $('#trainerModal .modal-title').text('Add Trainer');
                $('#trainerModal .text-danger').text('');
                modal.show();
            });

            // After a postback (edit, or a validation message) open the popup again
            if (document.getElementById('<%= hdnShowModal.ClientID %>').value === '1') {
                modal.show();
            }

            if ($.fn.DataTable) {
                var table = $('#tblTrainers').DataTable({
                    pageLength: 10,
                    lengthMenu: [5, 10, 25, 50],
                    order: [[0, 'desc']],
                    columnDefs: [{ orderable: false, targets: 6 }],
                    language: {
                        search: '',
                        searchPlaceholder: 'Search',
                        lengthMenu: 'Row Per Page _MENU_ Entries',
                        info: 'Showing _START_ to _END_ of _TOTAL_ entries',
                        paginate: { previous: 'Previous', next: 'Next' }
                    }
                });

                $('.sort-option').on('click', function() {
                    table.order([0, $(this).data('dir')]).draw();
                    $('#sortLabel').text('Sort By: ' + $(this).data('label'));
                });
            }

            $('#collapse-header').on('click', function() {
                $('.page-breadcrumb').slideUp();
            });
        });
    </script>
</asp:Content>
