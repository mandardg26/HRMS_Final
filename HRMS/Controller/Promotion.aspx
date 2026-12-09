<%@ Page Title="Promotion" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Promotion.aspx.cs" Inherits="HRMS.Controller.Promotion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <!-- Breadcrumb -->
            <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

                <div class="my-auto mb-2">
                    <h2 class="mb-1">Promotion</h2>

                    <nav>
                        <ol class="breadcrumb mb-0">
                            <li class="breadcrumb-item">
                                <a href="Admin.aspx">
                                    <i class="ti ti-smart-home"></i>
                                </a>
                            </li>

                            <li class="breadcrumb-item">
                                Performance
                            </li>

                            <li class="breadcrumb-item active">
                                Promotion
                            </li>
                        </ol>
                    </nav>
                </div>

                <div class="mb-2">
                    <a href="#" class="btn btn-primary d-flex align-items-center"
                        data-bs-toggle="modal"
                        data-bs-target="#new_promotion">

                        <i class="ti ti-circle-plus me-2"></i>
                        Add Promotion

                    </a>
                </div>

            </div>
            <!-- /Breadcrumb -->


            <!-- Promotion List -->
            <div class="card">

                <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                    <h5>Promotion List</h5>

                    <div class="d-flex align-items-center">

                        <div class="input-icon-end position-relative me-2">
                            <input type="text"
                                class="form-control date-range bookingrange"
                                placeholder="dd/mm/yyyy" />

                            <span class="input-icon-addon">
                                <i class="ti ti-chevron-down"></i>
                            </span>
                        </div>

                        <div class="dropdown">
                            <a href="javascript:void(0);"
                                class="dropdown-toggle btn btn-white"
                                data-bs-toggle="dropdown">

                                Sort By : Last 7 Days
                            </a>

                            <ul class="dropdown-menu">
                                <li>
                                    <a href="#" class="dropdown-item">Recently Added</a>
                                </li>
                                <li>
                                    <a href="#" class="dropdown-item">Ascending</a>
                                </li>
                                <li>
                                    <a href="#" class="dropdown-item">Descending</a>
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
                                    <th>Promoted Employee</th>
                                    <th>Designation From</th>
                                    <th>Designation To</th>
                                    <th>Promotion Date</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>

                            <tbody>

                                <asp:Repeater ID="rptPromotion" runat="server">

                                    <ItemTemplate>

                                        <tr>

                                            <td>
                                                <%#: Eval("EmployeeName") %>
                                            </td>

                                            <td>
                                                <%#: Eval("DesignationFrom") %>
                                            </td>

                                            <td>
                                                <%#: Eval("DesignationTo") %>
                                            </td>

                                            <td>
                                                <%# Eval("Date", "{0:dd MMM yyyy}") %>
                                            </td>

                                            <td>
                                                <div class="action-icon d-inline-flex">

                                                    <asp:LinkButton
                                                        ID="btnEdit"
                                                        runat="server"
                                                        CssClass="me-2"
                                                        CommandArgument='<%# Eval("PromotionId") %>'
                                                        OnClick="btnEdit_Click"
                                                        CausesValidation="false">

                                                        <i class="ti ti-edit"></i>

                                                    </asp:LinkButton>

                                                    <asp:LinkButton
                                                        ID="btnDelete"
                                                        runat="server"
                                                        CommandArgument='<%# Eval("PromotionId") %>'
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
            <!-- /Promotion List -->

        </div>
    </div>


    <!-- Add Promotion Modal -->

    <div class="modal fade" id="new_promotion">

        <div class="modal-dialog modal-dialog-centered modal-md">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">Add Promotion</h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">

                        <i class="ti ti-x"></i>

                    </button>

                </div>

                <div class="modal-body pb-0">

                    <div class="row">

                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">Promotion For</label>

                                <asp:DropDownList
                                    ID="ddlEmployee"
                                    runat="server"
                                    CssClass="form-select">
                                </asp:DropDownList>

                            </div>

                            <div class="mb-3">

                                <label class="form-label">Promotion From</label>

                                <asp:TextBox
                                    ID="txtDesignationFrom"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100">
                                </asp:TextBox>

                            </div>

                            <div class="mb-3">

                                <label class="form-label">Promotion To</label>

                                <asp:TextBox
                                    ID="txtDesignationTo"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="100">
                                </asp:TextBox>

                            </div>

                            <div class="mb-3">

                                <label class="form-label">Promotion Date</label>

                                <div class="input-icon-end position-relative">

                                    <asp:TextBox
                                        ID="txtPromotionDate"
                                        runat="server"
                                        CssClass="form-control datetimepicker"
                                        placeholder="dd/mm/yyyy">
                                    </asp:TextBox>

                                    <span class="input-icon-addon">
                                        <i class="ti ti-calendar text-gray-7"></i>
                                    </span>

                                </div>

                            </div>

                            <asp:Label
                                ID="lblAddMessage"
                                runat="server"
                                ForeColor="Red">
                            </asp:Label>

                        </div>

                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-white border me-2"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>

                    <asp:Button
                        ID="btnAddPromotion"
                        runat="server"
                        Text="Add Promotion"
                        CssClass="btn btn-primary"
                        OnClick="btnAddPromotion_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- /Add Promotion Modal -->


    <!-- Edit Promotion Modal -->

    <div class="modal fade" id="edit_promotion">

        <div class="modal-dialog modal-dialog-centered modal-md">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">Edit Promotion</h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">

                        <i class="ti ti-x"></i>

                    </button>

                </div>

                <div class="modal-body pb-0">

                    <asp:HiddenField
                        ID="hfPromotionId"
                        runat="server" />

                    <div class="mb-3">

                        <label class="form-label">Promotion For</label>

                        <asp:TextBox
                            ID="txtEditEmployee"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">Promotion From</label>

                        <asp:TextBox
                            ID="txtEditDesignationFrom"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">Promotion To</label>

                        <asp:TextBox
                            ID="txtEditDesignationTo"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">Promotion Date</label>

                        <div class="input-icon-end position-relative">

                            <asp:TextBox
                                ID="txtEditPromotionDate"
                                runat="server"
                                CssClass="form-control datetimepicker"
                                placeholder="dd/mm/yyyy">
                            </asp:TextBox>

                            <span class="input-icon-addon">
                                <i class="ti ti-calendar text-gray-7"></i>
                            </span>

                        </div>

                    </div>

                    <asp:Label
                        ID="lblEditMessage"
                        runat="server"
                        ForeColor="Red">
                    </asp:Label>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-white border me-2"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>

                    <asp:Button
                        ID="btnUpdatePromotion"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        OnClick="btnUpdatePromotion_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- /Edit Promotion Modal -->


    <!-- Delete Modal -->

    <div class="modal fade" id="delete_modal">

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <div class="modal-body text-center">

                    <asp:HiddenField
                        ID="hfDeletePromotionId"
                        runat="server" />

                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">

                        <i class="ti ti-trash-x fs-36"></i>

                    </span>

                    <h4 class="mb-1">Confirm Delete</h4>

                    <p class="mb-3">
                        Are you sure you want to delete this promotion?
                    </p>

                    <div class="d-flex justify-content-center">

                        <button type="button"
                            class="btn btn-light me-3"
                            data-bs-dismiss="modal">

                            Cancel

                        </button>

                        <asp:Button
                            ID="btnConfirmDelete"
                            runat="server"
                            Text="Yes, Delete"
                            CssClass="btn btn-danger"
                            OnClick="btnConfirmDelete_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </div>

        </div>

    </div>

    <!-- /Delete Modal -->

</asp:Content>