<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AddEmployeeDocumentName.aspx.cs" Inherits="HRMS.Controller.AddEmployeeDocumentName" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-wrapper">
    <div class="content">

        <div class="mb-4">
            <h2>Add Employee Document Name</h2>

            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item">
                        <a href="Admin.aspx">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">Admin</li>

                    <li class="breadcrumb-item active">
                        Add Employee Document Name
                    </li>
                </ol>
            </nav>
        </div>

        <div class="card">

            <div class="card-header">
                <h5>Add Employee Document Name</h5>
            </div>

            <div class="card-body p-4">

                <div class="row">
                    <div class="col-md-4">

                        <label class="form-label">
                            Document Name
                        </label>

                        <asp:TextBox
                            ID="txtDocName"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter Document Name">
                        </asp:TextBox>

                    </div>
                </div>

                <div class="mt-5">

                    <asp:Button
                        ID="btnAdd"
                        runat="server"
                        Text="Add"
                        CssClass="btn btn-primary"
                        OnClick="btnAdd_Click" />

                    <asp:Label
                        ID="lblMessage"
                        runat="server">
                    </asp:Label>

                </div>

            </div>
        </div>
    </div>
</div>
</asp:Content>
