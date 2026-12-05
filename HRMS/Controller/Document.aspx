<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="Document.aspx.cs" Inherits="HRMS.Controller.Document" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

   


    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous" />
    <link rel="stylesheet"
    href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        body {
    background-color: #f6f7f9;
    margin: 0;
    font-family: Arial, sans-serif;
}

.page-wrapper {
    padding: 30px;
    min-height: 100vh;
}

.page-header {
    margin-bottom: 55px;
}

.page-header h2 {
    font-size: 28px;
    font-weight: 700;
    color: #1b2942;
}

.breadcrumb {
    font-size: 14px;
}

.card {
    border: 1px solid #e5e7eb;
    border-radius: 6px;
    box-shadow: 0 2px 5px rgba(0,0,0,0.06);
}

.card-header {
    background-color: white;
    padding: 20px 24px;
}

.card-title {
    font-size: 18px;
    font-weight: 600;
    color: #1b2942;
    margin-bottom: 0;
}

.card-body {
    padding: 32px !important;
}

.form-control {
    height: 42px;
    border: 1px solid #e5e7eb;
    font-size: 15px;
}

.form-control[readonly] {
    background-color: white;
}

.btn-orange {
    background-color: #f26522 !important;
    border-color: #f26522 !important;
    color: white !important;
}

.btn-orange:hover {
    background-color: #df5515 !important;
    border-color: #df5515 !important;
    color: white !important;
}

.btn-add {
    width: 34px;
    height: 32px;
    padding: 0;
}

.btn-save {
    padding: 10px 16px;
    font-weight: 600;
}

input[type="file"].form-control {
    height: 42px !important;
    padding: 0 !important;
    line-height: 40px !important;
}

input[type="file"].form-control::file-selector-button {
    height: 40px !important;
    margin: 0 12px 0 0 !important;
    padding: 0 12px !important;
    background-color: #f8f9fa !important;
    color: #6c757d !important;
    border: none !important;
    border-right: 1px solid #e5e7eb !important;
}

.document-page {
    padding-top: 80px;
}

.document-page .page-header {
    display: flex;
    flex-direction: column;
    align-items: flex-start;
    gap: 5px;
}

.document-page .breadcrumb {
    margin: 0;
    padding: 0;
    justify-content: flex-start;
}
</style>
   


        <div class="page-wrapper document-page">

            <asp:Label ID="lblMsg" runat="server"></asp:Label>

            <!-- Page Heading -->
            <div class="page-header">

                <h2 class="fw-bold">File Upload</h2>

                <nav>
                    <ol class="breadcrumb">

                        <li class="breadcrumb-item">
                            <i class="bi bi-house-door"></i>
                        </li>

                        <li class="breadcrumb-item">
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            File Upload
                        </li>

                    </ol>
                </nav>

            </div>

            <div class="row">
                <div class="col-xl-12">

                    <div class="card">

                        <!-- Card Header -->
                        <div class="card-header">
                            <div class="card-title">
                                File Upload
                            </div>
                        </div>

                        <!-- Card Body -->
                        <div class="card-body p-4">

                            <!-- User Email -->
                            <div class="mb-3 mt-5">

                                <asp:Label ID="lblUser"
                                    runat="server"
                                    Text="User"
                                    AssociatedControlID="txtEmail">
                                </asp:Label>

                                <asp:TextBox ID="txtEmail"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="Email"
                                    ReadOnly="true"
                                    Text="ram@gmail.com">
                                </asp:TextBox>

                            </div>

                            <!-- Document Container -->
                            <div id="documentContainer">

                                <!-- Document Row -->
                                <div class="row align-items-center mb-3">

                                    <!-- Document Name -->
                                    <div class="col-xl-5">

                                        <asp:TextBox ID="txtDocName"
                                            runat="server"
                                            CssClass="form-control">
                                        </asp:TextBox>

                                    </div>

                                    <!-- Choose File -->
                                    <div class="col-xl-5">

                                        <asp:FileUpload ID="fileDocument"
                                            runat="server"
                                            CssClass="form-control" />

                                    </div>

                                    <!-- Add and Delete Buttons -->
                                    <div class="col-xl-2">

                                        <button type="button"
                                            class="btn btn-orange btn-add me-2"
                                            onclick="addDocument()">
                                            +
                                        </button>

                                        <button type="button"
                                            class="btn"
                                            onclick="removeDocument(this)"
                                            aria-label="Delete document">

                                            <i class="bi bi-trash"></i>

                                        </button>

                                    </div>

                                </div>

                            </div>

                            <!-- Save Button -->
                            <asp:Button ID="btnSave"
                                runat="server"
                                Text="Save"
                                CssClass="btn btn-orange btn-save"
                                OnClick="btnSave_Click" />

                        </div>

                    </div>

                </div>
            </div>

        </div>

    

    <script type="text/javascript">


function addDocument() {


    var row = document.createElement("div");

    row.className = "row align-items-center mb-3";

    row.innerHTML =
        '<div class="col-xl-5">' +
        '<input type="text" name="docName" class="form-control" />' +
        '</div>' +

        '<div class="col-xl-5">' +
        '<input type="file" name="docFile" class="form-control" accept=".pdf" />' +
        '</div>' +

        '<div class="col-xl-2">' +

        '<button type="button" class="btn btn-orange me-2" onclick="addDocument()">+</button>' +

        '<button type="button" class="btn" onclick="removeDocument(this)" aria-label="Delete document">' +
        '<i class="bi bi-trash"></i>' +
        '</button>' +

        '</div>';

    var container = document.getElementById("documentContainer");

    if (container != null) {
        container.appendChild(row);
    }
}

function removeDocument(btn = document.createElement("button")) {

    var row = btn.closest(".row");

    var container = document.getElementById("documentContainer");

    if (row != null && container != null) {

        if (container.firstElementChild == row) {
            alert("You cannot delete the first row");
        }
        else {
            row.remove();
        }
    }
}

</script>


</asp:Content>
