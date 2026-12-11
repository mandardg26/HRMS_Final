<%@ Page Title="Knowledge Base" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="KnowledgeBase.aspx.cs" Inherits="HRMS.Controller.KnowledgeBase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrapper">
        <div class="content">

            <!-- Knowledge Base Header -->
            <div class="card mb-4">
                <div class="card-body d-flex align-items-center justify-content-between flex-wrap">
                    <h4 class="mb-0">Knowledgebase</h4>

                    <div class="input-group" style="max-width: 250px;">
                        <asp:TextBox ID="txtSearch" runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control"
                            placeholder="Search topics..."
                            onkeyup="searchTopics()" />
                        <span class="input-group-text">
                            <i class="ti ti-search"></i>
                        </span>
                    </div>
                </div>
            </div>

            <!-- Knowledge Base Categories -->
            <div class="row" id="knowledgeContainer">

                <asp:Repeater ID="rptKnowledgeBase" runat="server"
                    OnItemDataBound="rptKnowledgeBase_ItemDataBound">

                    <ItemTemplate>

                        <div class="col-xl-4 col-md-6 mb-4 knowledge-card">

                            <div class="card h-100">

                                <div class="card-header text-center"
                                    style="background-color: #f36b21; color: white;">

                                    <h5 class="mb-0 text-white">
                                        <%# Eval("MasterTopic") %>
                                    </h5>

                                </div>

                                <div class="card-body">

                                    <div class="list-group">

                                        <asp:Repeater ID="rptSubTopics" runat="server">

                                            <ItemTemplate>
                                                <div class="list-group-item knowledge-topic">
                                                    <%# Eval("Title") %>
                                                </div>
                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </div>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>

        </div>
    </div>

    <!-- Search Topics -->

<script type="text/javascript">
function searchTopics() {

    var searchValue = document.getElementById("txtSearch").value.toLowerCase();

    var cards = document.querySelectorAll('.knowledge-card');

    cards.forEach(function (card) {

        var topics = card.querySelectorAll('.knowledge-topic');

        var header = card.querySelector('.card-header');
        var heading = header ? header.textContent.toLowerCase() : "";

        var found = heading.includes(searchValue);

        topics.forEach(function (topic) {
            if (topic.textContent.toLowerCase().includes(searchValue)) {
                found = true;
            }
        });

        card.classList.toggle('d-none', !found);

    });
}
</script>

</asp:Content>
