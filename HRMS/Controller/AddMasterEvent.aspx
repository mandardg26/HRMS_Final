<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AddMasterEvent.aspx.cs" Inherits="HRMS.Controller.AddMasterEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    Holidays
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .color-box { display: inline-block; width: 38px; height: 38px; border-radius: 5px; }
    </style>

    <div class="page-wrapper">
        <div class="content">

            <h2 class="mb-1">Holidays</h2>
            <p>Event / Holidays List</p>

            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" CssClass="d-block mb-3 text-danger"></asp:Label>

            <div class="row">
                <div class="col-lg-6">
                    <asp:Panel ID="pnlAdd" runat="server" DefaultButton="btnAdd" CssClass="card">
                        <div class="card-header"><h4>Add Event Type</h4></div>
                        <div class="card-body">
                            <label class="form-label">Event Type Name</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control mb-3" MaxLength="50"></asp:TextBox>

                            <label class="form-label d-block">Color</label>
                            <asp:TextBox ID="txtColor" runat="server" TextMode="Color" Text="#563d7c" CssClass="form-control form-control-color"></asp:TextBox>
                            <small class="d-block text-muted mb-3">Choose a color for this event type</small>

                            <asp:Button ID="btnAdd" runat="server" Text="+ Add Event Type" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                        </div>
                    </asp:Panel>
                </div>

                <div class="col-lg-6">
                    <div class="card">
                        <div class="card-header"><h4>Existing Event Types</h4></div>
                        <div class="card-body">
                            <div class="table-responsive">
                                <table class="table">
                                    <thead class="thead-light">
                                        <tr><th>Name</th><th>Color</th><th>Sample</th><th>Action</th></tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptTypes" runat="server" OnItemCommand="rptTypes_ItemCommand">
                                            <ItemTemplate>
                                                <tr>
                                                    <td><%#: Eval("Name") %></td>
                                                    <td><%#: Eval("Color") %></td>
                                                    <td><span class="color-box" style="background:<%# Eval("Color") %>"></span></td>
                                                    <td>
                                                        <asp:LinkButton runat="server" CommandName="DeleteType" CommandArgument='<%# Eval("Id") %>'
                                                            OnClientClick="return confirm('Delete this event type?');" ToolTip="Delete">
                                                            <i class="ti ti-trash"></i>
                                                        </asp:LinkButton>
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

        </div>
    </div>

</asp:Content>