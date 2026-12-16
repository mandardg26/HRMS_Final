<%@ Page Title="Received Documents" Language="C#"
    MasterPageFile="~/Controller/UserWeb.Master"
    AutoEventWireup="true"
    CodeBehind="CompanyLetters.aspx.cs"
    Inherits="HRMS.Controller.CompanyLetters" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <!-- Page Heading -->
            <div class="mb-4">

                <h2>Received Documents</h2>

                <nav>
                    <ol class="breadcrumb">

                        <li class="breadcrumb-item">
                            <a href="UserMaster.aspx">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            Received Documents
                        </li>

                    </ol>
                </nav>

            </div>

            <!-- Card -->
            <div class="card">

                <div class="card-header">
                    <h5>Received Documents</h5>
                </div>

                <div class="card-body">

                    <!-- Row Per Page and Search -->
                    <div class="d-flex justify-content-between
                        align-items-center mb-3">

                        <!-- Row Per Page -->
                        <div class="d-flex align-items-center gap-2">

                            <span>Row Per Page</span>

                            <select class="form-select"
                                style="width:75px;"
                                onchange="changePageSize(this.value)">

                                <option value="5">5</option>
                                <option value="10">10</option>
                                <option value="25">25</option>
                                <option value="50">50</option>

                            </select>

                            <span>Entries</span>

                        </div>

                        <!-- Search -->
                        <div class="d-flex align-items-center gap-2">

                            <span>Search:</span>

                            <input type="text"
                                class="form-control"
                                style="width:200px;"
                                oninput="searchDocuments(this.value)" />

                        </div>

                    </div>

                    <!-- Document Table -->
                    <div class="table-responsive">

                        <table class="table" id="documentTable">

                            <thead>
                                <tr>
                                    <th>Document ID</th>
                                    <th>Document Name</th>
                                    <th>Attachment</th>
                                    <th>Action</th>
                                </tr>
                            </thead>

                            <tbody>

                                <asp:Repeater
                                    ID="rptCompanyLetters"
                                    runat="server">

                                    <ItemTemplate>

                                        <tr>

                                            <td>
                                                <%#: Eval("AdminDocId") %>
                                            </td>

                                            <td>
                                                <%#: Eval("DocName") %>
                                            </td>

                                            <td>
                                                <%#: Eval("DocFile") %>
                                            </td>

                                            <td>

                                                <!-- View Button -->
                                                <asp:LinkButton
                                                    ID="btnView"
                                                    runat="server"
                                                    CommandArgument='<%# Eval("AdminDocId") %>'
                                                    OnClick="btnView_Click"
                                                    CausesValidation="false"
                                                    ToolTip="View">

                                                    <i class="ti ti-eye"></i>

                                                </asp:LinkButton>

                                                <!-- Download Button -->
                                                <asp:LinkButton
                                                    ID="btnDownload"
                                                    runat="server"
                                                    CssClass="ms-2"
                                                    CommandArgument='<%# Eval("AdminDocId") %>'
                                                    OnClick="btnDownload_Click"
                                                    CausesValidation="false"
                                                    ToolTip="Download">

                                                    <i class="ti ti-download"></i>

                                                </asp:LinkButton>

                                            </td>

                                        </tr>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </tbody>

                        </table>

                    </div>

                    <!-- Table Footer and Pagination -->
                    <div class="d-flex justify-content-between
                        align-items-center mt-3">

                        <span id="documentCount"
                            class="text-muted">
                        </span>

                        <div class="d-flex align-items-center gap-3">

                            <button type="button"
                                class="btn btn-light"
                                onclick="changeDocumentPage(-1)">

                                &lsaquo;

                            </button>

                            <span id="documentPage">1</span>

                            <button type="button"
                                class="btn btn-light"
                                onclick="changeDocumentPage(1)">

                                &rsaquo;

                            </button>

                        </div>

                    </div>

                </div>

            </div>

        </div>
    </div>


    <script>

var pageSize = 5;
var currentDocumentPage = 1;
var searchValue = "";


// Search functionality
function searchDocuments(value = "") {

    searchValue = value.toLowerCase();

    currentDocumentPage = 1;

    displayDocuments();

}


// Row per page functionality
function changePageSize(value = "5") {

    pageSize = Number(value);

    currentDocumentPage = 1;

    displayDocuments();

}


// Pagination functionality
function changeDocumentPage(direction = 0) {

    currentDocumentPage += direction;

    displayDocuments();

}


// Display documents
function displayDocuments() {

    var table = document.getElementById("documentTable");

    if (!table) return;

    var rows = Array.from(
        table.getElementsByTagName("tbody")[0]
            .getElementsByTagName("tr")
    );


    // Filter documents
    var filtered = rows.filter(function (row) {

        return (row.textContent || "")
            .toLowerCase()
            .includes(searchValue);

    });


    // Calculate total pages
    var totalPages = Math.max(
        1, Math.ceil(filtered.length / pageSize));


    currentDocumentPage = Math.max(
        1, Math.min(currentDocumentPage, totalPages));


    var start = (currentDocumentPage - 1) * pageSize;

    var end = Math.min(start + pageSize, filtered.length);


    // Hide all rows
    rows.forEach(function (row) {

        row.style.display = "none";

    });


    // Display selected rows
    filtered.slice(start, end).forEach(function (row) {

        row.style.display = "";

    });


    // Update entry count
    var count = document.getElementById("documentCount");

    if (count) {

        count.textContent =
            "Showing " +
            (filtered.length ? start + 1 : 0) +
            " to " + end +
            " of " + filtered.length + " entries";

    }


    // Update page number
    var page = document.getElementById("documentPage");

    if (page) {

        page.textContent = String(currentDocumentPage);

    }

}


// Initial display
displayDocuments();

</script>

</asp:Content>