<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="MyDocument.aspx.cs" Inherits="HRMS.Controller.MyDocument" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .my-document-page {
            padding-top: 80px;
        }

        .my-document-page .page-header {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
            margin-bottom: 40px;
        }

        .my-document-page .breadcrumb {
            margin: 0;
            padding: 0;
        }

        .document-table th {
            background-color: #e5e7eb;
            color: #111827;
            text-align: center;
            padding: 15px;
        }

        .document-table td {
            text-align: center;
            vertical-align: middle;
            padding: 15px;
        }

        .document-table th .sort-icon {
            float: right;
            color: #bfc3c7;
            font-size: 12px;
        }

        .document-actions i {
            font-size: 18px;
            color: #172b4d;
            margin: 0 3px;
        }

        .document-actions i:hover {
            color: #ff6600;
        }

        .table-controls {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 15px;
        }

        .table-controls select,
        .table-controls input {
            border: 1px solid #aaa;
            border-radius: 3px;
            padding: 7px;
        }

        .table-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-top: 20px;
        }
    </style>

    <div class="page-wrapper my-document-page">
        <div class="content">

            <div class="page-header">
                <h2>Uploaded Document List</h2>

                <ul class="breadcrumb">
                    <li class="breadcrumb-item">
    Home
</li>

                    <li class="breadcrumb-item">
                        Documents
                    </li>

                    <li class="breadcrumb-item active">
                        Uploaded Document List
                    </li>
                </ul>
            </div>

            <div class="card">

                <div class="card-header">
                    <h5>Uploaded Document List</h5>
                </div>

                <div class="card-body">

                    <div class="table-controls">

                        <div>
                            Row Per Page

                            <select id="pageSize">
                                <option>5</option>
                                <option>10</option>
                                <option>25</option>
                                <option>50</option>
                            </select>

                            Entries
                        </div>

                        <div>
                            Search:
                           <input type="text" id="txtSearch"
    onkeydown="if(event.key === 'Enter') return false;" />
                        </div>

                    </div>

                    <div class="table-responsive">

                        <table class="table document-table">

                            <thead>
                                <tr>
                                    <th>
                                        Document ID
                                        <span class="sort-icon">▲▼</span>
                                    </th>

                                    <th>
                                        Document Name
                                        <span class="sort-icon">▲▼</span>
                                    </th>

                                    <th>
                                        User ID
                                        <span class="sort-icon">▲▼</span>
                                    </th>

                                    <th>
                                        Action
                                    </th>
                                </tr>
                            </thead>

                            <tbody>
    <asp:Repeater ID="rptMyDocuments" runat="server">
        <ItemTemplate>
            <tr>
                <td><%#: Eval("id") %></td>

                <td><%#: Eval("FileName") %></td>

                <td><%#: Eval("UserId") %></td>

<td class="document-actions">

    <a href='MyDocument.aspx?view=<%# Eval("id") %>'
       target="_blank"
       title="View Document">
        <i class="ti ti-eye"></i>
    </a>

    <a href='MyDocument.aspx?download=<%# Eval("id") %>'
   title="Download Document">
    <i class="ti ti-download"></i>
</a>
   <asp:LinkButton ID="btnDelete" runat="server"
    CommandArgument='<%# Eval("id") %>'
    OnClick="btnDelete_Click"
    OnClientClick="return confirm('Are you sure you want to delete this document?');">

    <i class="ti ti-trash"></i>

</asp:LinkButton>

</td>
            </tr>
        </ItemTemplate>
    </asp:Repeater>
</tbody>

                        </table>

                    </div>

                 <div class="table-footer">

    <span id="tableInfo">
        Showing 0 to 0 of 0 entries
    </span>

    <div>
        <button type="button" id="btnFirst">&laquo;</button>

        <button type="button" id="btnPrev">&lsaquo;</button>

        <span id="pageNumber">1</span>

        <button type="button" id="btnNext">&rsaquo;</button>

        <button type="button" id="btnLast">&raquo;</button>
    </div>

</div>

                </div>

            </div>

        </div>
    </div>

    <script>
document.addEventListener("DOMContentLoaded", function () {

    let table = document.querySelector(".document-table");
    let rows = Array.from(table.querySelectorAll("tbody tr"));

    let pageSize = document.getElementById("pageSize");
    let search = document.getElementById("txtSearch");

    let currentPage = 1;
    let totalPages = 1;

    function displayTable() {

        let size = parseInt(pageSize.value);
        let value = search.value.toLowerCase();

        let filteredRows = rows.filter(function (row) {
            return row.textContent.toLowerCase().includes(value);
        });

        totalPages = Math.max(1,
            Math.ceil(filteredRows.length / size));

        currentPage = Math.min(currentPage, totalPages);

        rows.forEach(function (row) {
            row.style.display = "none";
        });

        let start = (currentPage - 1) * size;
        let end = Math.min(start + size, filteredRows.length);

        filteredRows.slice(start, end).forEach(function (row) {
            row.style.display = "";
        });

        document.getElementById("tableInfo").innerText =
            "Showing " +
            (filteredRows.length === 0 ? 0 : start + 1) +
            " to " + end +
            " of " + filteredRows.length + " entries";

        document.getElementById("pageNumber").innerText =
            currentPage;
    }

    search.addEventListener("input", function () {
        currentPage = 1;
        displayTable();
    });

    pageSize.addEventListener("change", function () {
        currentPage = 1;
        displayTable();
    });

    document.getElementById("btnFirst").onclick = function () {
        currentPage = 1;
        displayTable();
    };

    document.getElementById("btnPrev").onclick = function () {
        if (currentPage > 1) {
            currentPage--;
            displayTable();
        }
    };

    document.getElementById("btnNext").onclick = function () {
        if (currentPage < totalPages) {
            currentPage++;
            displayTable();
        }
    };

    document.getElementById("btnLast").onclick = function () {
        currentPage = totalPages;
        displayTable();
    };

    displayTable();
});
</script>

</asp:Content>