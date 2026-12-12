<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminFileUpload.aspx.cs" Inherits="HRMS.Controller.AdminFileUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <div class="mb-4">
                <h2>Admin FileUpload</h2>

                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item">
                            <a href="Admin.aspx">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">Admin</li>

                        <li class="breadcrumb-item active">
                            Admin FileUpload
                        </li>
                    </ol>
                </nav>
            </div>

            <div class="card">

                <div class="card-header">
                    <h5>Admin FileUpload</h5>
                </div>

                <div class="card-body p-4">

                    <div class="mb-3">
                        <label class="form-label">User</label>

                        <asp:DropDownList
                            ID="ddlEmployee"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div id="documentContainer">

                        <div class="row mb-3 align-items-center document-row">

                            <div class="col-md-5">
                              <select name="docName" class="form-select">

    <asp:Repeater ID="rptDocNames" runat="server">
        <ItemTemplate>
            <option value='<%#: Eval("DocName") %>'>
                <%#: Eval("DocName") %>
            </option>
        </ItemTemplate>
    </asp:Repeater>

</select>
                            </div>

                            <div class="col-md-5">
                                <input type="file"
                                    name="docFile"
                                    class="form-control"
                                    accept=".pdf" />
                            </div>

                            <div class="col-md-2 d-flex align-items-center gap-2">

                                <button type="button"
                                    class="btn btn-primary"
                                    onclick="addRow()">
                                    <i class="ti ti-plus"></i>
                                </button>

                                <button type="button"
                                    class="btn"
                                    onclick="removeRow(this)">
                                    <i class="ti ti-trash"></i>
                                </button>

                            </div>

                        </div>

                    </div>

                    <div class="d-flex justify-content-end mt-3">

                        <asp:Button
                            ID="btnSave"
                            runat="server"
                            Text="Save"
                            CssClass="btn btn-primary"
                            Style="width: auto;"
                            OnClick="btnSave_Click" />

                    </div>

                    <asp:Label
                        ID="lblMessage"
                        runat="server">
                    </asp:Label>

                </div>

            </div>

        </div>
    </div>

    <script>

function addRow() {

    var container = document.getElementById("documentContainer");

    var row = container.querySelector(".document-row").cloneNode(true);

    row.querySelector("input").value = "";
    row.querySelector("select").selectedIndex = 0;

    container.appendChild(row);
}

function removeRow(btn) {

    var rows = document.querySelectorAll(".document-row");

    if (rows.length > 1) {
        btn.closest(".document-row").remove();
    }
}

</script>

</asp:Content>