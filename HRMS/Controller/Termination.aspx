<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Termination.aspx.cs" Inherits="HRMS.Controller.Termination" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <!-- Page Wrapper -->
 <div class="page-wrapper">
     <div class="content">

         <!-- Breadcrumb -->
         <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
             <div class="my-auto mb-2">
                 <h2 class="mb-1">Termination</h2>
                 <nav>
                     <ol class="breadcrumb mb-0">
                         <li class="breadcrumb-item">
                             <a href="Admin.aspx"><i class="ti ti-smart-home"></i></a>
                         </li>
                         <li class="breadcrumb-item">
                             Performance
                         </li>
                         <li class="breadcrumb-item active" aria-current="page">Termination</li>
                     </ol>
                 </nav>
             </div>
             <div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
                 
                 <div class="mb-2">
                     <a href="#" class="btn btn-primary d-flex align-items-center" data-bs-toggle="modal" data-bs-target="#new_termination"><i class="ti ti-circle-plus me-2"></i>Add Termination</a>
                 </div>
                 <div class="head-icons ms-2">
                     <a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
                         <i class="ti ti-chevrons-up"></i>
                     </a>
                 </div>
             </div>
         </div>
         <!-- /Breadcrumb -->

         <!-- Termination List -->
         <div class="row">
             <div class="col-sm-12">
                 <div class="card">
                     <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                         <h5 class="d-flex align-items-center">Termination List</h5>
                         <div class="d-flex align-items-center flex-wrap row-gap-3">
                             <div class="input-icon position-relative me-2">
                                 <span class="input-icon-addon">
                                     <i class="ti ti-calendar"></i>
                                 </span>
                                 <input type="text" class="form-control date-range bookingrange" placeholder="dd/mm/yyyy - dd/mm/yyyy ">
                             </div>
                             <div class="dropdown">
                                 <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center fs-12" data-bs-toggle="dropdown">
                                     <p class="fs-12 d-inline-flex me-1">Sort By : </p>
                                     Last 7 Days
                                 </a>
                                 <ul class="dropdown-menu  dropdown-menu-end p-3">
                                     <li>
                                         <a href="javascript:void(0);" class="dropdown-item rounded-1">Recently Added</a>
                                     </li>
                                     <li>
                                         <a href="javascript:void(0);" class="dropdown-item rounded-1">Ascending</a>
                                     </li>
                                     <li>
                                         <a href="javascript:void(0);" class="dropdown-item rounded-1">Desending</a>
                                     </li>
                                 </ul>
                             </div>
                         </div>
                     </div>
                     <div class="card-body p-0">
                         <div class="custom-datatable-filter table-responsive">
                             <table class="table datatable">
                                 <thead class="thead-light">
                                     <tr>
                                         <th class="no-sort">
                                             <div class="form-check form-check-md">
                                                 <input class="form-check-input" type="checkbox" id="select-all">
                                             </div>
                                         </th>
                                         <th>Resigning Employee</th>
                                         <th>Department</th>
                                         <th>Termination Type</th>
                                         <th>Notice Date</th>
                                         <th>Reason</th>
                                         <th>Resignation Date</th>
                                         <th></th>
                                     </tr>
                                 </thead>
                                <tbody>
    <asp:Repeater ID="rptTermination" runat="server">
        <ItemTemplate>
            <tr>
                <td>
                    <div class="form-check form-check-md">
                        <input class="form-check-input" type="checkbox">
                    </div>
                </td>

                <td>
                    <div class="d-flex align-items-center">
                        <h6 class="fw-medium">
                            <a href="javascript:void(0);">
                                <%#: Eval("EmployeeName") %>
                            </a>
                        </h6>
                    </div>
                </td>

                <td><%#: Eval("DepartmentName") %></td>

                <td><%#: Eval("TerminationType") %></td>

                <td><%#: Eval("NoticeDate", "{0:dd MMM yyyy}") %></td>

                <td><%#: Eval("Reason") %></td>

                <td><%#: Eval("ResignDate", "{0:dd MMM yyyy}") %></td>

                <td>
                    <div class="action-icon d-inline-flex">

                        <asp:LinkButton ID="btnEdit" runat="server"
    CssClass="me-2"
    CommandArgument='<%# Eval("TerminationId") %>'
    OnClick="btnEdit_Click"
    CausesValidation="false">

    <i class="ti ti-edit"></i>

</asp:LinkButton>
                       <asp:LinkButton ID="btnDelete" runat="server"
    CommandArgument='<%# Eval("TerminationId") %>'
    OnClick="btnDelete_Click"
    CausesValidation="false">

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
         <!-- /Termination List  -->
     </div>

     
 </div>

 <!-- /Page Wrapper -->

 <!-- Add Termination -->
 <div class="modal fade" id="new_termination">
     <div class="modal-dialog modal-dialog-centered modal-md">
         <div class="modal-content">
             <div class="modal-header">
                 <h4 class="modal-title">Add Termination</h4>
                 <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                     <i class="ti ti-x"></i>
                 </button>
             </div>
             
                 <div class="modal-body pb-0">
                     <div class="row">
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Terminated Employee </label>
                                 <asp:DropDownList ID="ddlEmployee" runat="server"
                                  CssClass="select">
                                 </asp:DropDownList>
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Termination Type</label>
                                 <asp:DropDownList ID="ddlTerminationType" runat="server" CssClass="select">
                                     <asp:ListItem Value="">Select</asp:ListItem>
                                     <asp:ListItem>Retirement</asp:ListItem>
                                     <asp:ListItem>Insubordination</asp:ListItem>
                                     <asp:ListItem>Lack of Skills</asp:ListItem>
                                 </asp:DropDownList>
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Notice Date</label>
                                 <div class="input-icon-end position-relative">
                                     <asp:TextBox ID="txtAddNoticeDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy" />
                                     <span class="input-icon-addon">
											<i class="ti ti-calendar text-gray-7"></i>
										</span>
                                 </div>
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Reason</label>
                                 <asp:TextBox ID="txtAddReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Resignation Date</label>
                                 <div class="input-icon-end position-relative">
                                     <asp:TextBox ID="txtAddResignDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy" />
                                     <span class="input-icon-addon">
											<i class="ti ti-calendar text-gray-7"></i>
										</span>
                                 </div>
                             </div>
                         </div>
                     </div>
                 </div>
                 <div class="modal-footer">
                     <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnAddTermination" runat="server"
    CssClass="btn btn-primary"
    Text="Add Termination"
    OnClick="btnAddTermination_Click" />
                 </div>
             
         </div>
     </div>
 </div>
 <!-- /Add Termination -->

 <!-- Edit Termination -->
 <div class="modal fade" id="edit_termination">
     <div class="modal-dialog modal-dialog-centered modal-md">
         <div class="modal-content">
             <div class="modal-header">
                 <h4 class="modal-title">Edit Termination</h4>
                 <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                     <i class="ti ti-x"></i>
                 </button>
             </div>
             
                 <div class="modal-body pb-0">
                     <asp:HiddenField ID="hfTerminationId" runat="server" />
                     <div class="row">
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Terminated Employee </label>
                                 <asp:TextBox ID="txtEditEmployee" runat="server"
    CssClass="form-control" ReadOnly="true" />
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Termination Type</label>
                                 <asp:DropDownList ID="ddlEditTerminationType" runat="server" CssClass="select">
                                     <asp:ListItem Value="">Select</asp:ListItem>
                                     <asp:ListItem Selected="True">Retirement</asp:ListItem>
                                     <asp:ListItem>Insubordination</asp:ListItem>
                                     <asp:ListItem>Lack of Skills</asp:ListItem>
                                 </asp:DropDownList>
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Notice Date</label>
                                 <div class="input-icon-end position-relative">
                                     <asp:TextBox ID="txtEditNoticeDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy" Text="14 Jan 2024" />
                                     <span class="input-icon-addon">
											<i class="ti ti-calendar text-gray-7"></i>
										</span>
                                 </div>
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Reason</label>
                                 <asp:TextBox ID="txtEditReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Text="Employee retires" />
                             </div>
                         </div>
                         <div class="col-md-12">
                             <div class="mb-3">
                                 <label class="form-label">Resignation Date</label>
                                 <div class="input-icon-end position-relative">
                                     <asp:TextBox ID="txtEditResignDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy" Text="14 Jan 2024" />
                                     <span class="input-icon-addon">
											<i class="ti ti-calendar text-gray-7"></i>
										</span>
                                 </div>
                             </div>
                         </div>
                     </div>
                 </div>
                 <div class="modal-footer">
                     <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnEditTermination" runat="server"
    CssClass="btn btn-primary" Text="Save Changes"
    OnClick="btnEditTermination_Click" />
                 </div>
             
         </div>
     </div>
 </div>
 <!-- /Edi Termination -->

 <!-- Delete Modal -->
 <div class="modal fade" id="delete_modal">

     <div class="modal-dialog modal-dialog-centered">
         <div class="modal-content">
             <div class="modal-body text-center">
                 <asp:HiddenField ID="hfDeleteTerminationId" runat="server" />
                 <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
						<i class="ti ti-trash-x fs-36"></i>
					</span>
                 <h4 class="mb-1">Confirm Delete</h4>
                 <p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>
                <asp:Button ID="btnDeleteTermination" runat="server"
    CssClass="btn btn-danger"
    Text="Yes, Delete"
    OnClick="btnDeleteTermination_Click"
    CausesValidation="false" />
             </div>
         </div>
     </div>
 </div>
</asp:Content>
