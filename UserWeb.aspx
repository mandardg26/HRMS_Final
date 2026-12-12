<%@ Page Title="" Language="C#" MasterPageFile="~/UserMaster.Master" AutoEventWireup="true" CodeBehind="UserWeb.aspx.cs" Inherits="HRMS.User" %>
<!DOCTYPE html>
<html>
<head runat="server">

    <title>
        <asp:ContentPlaceHolder ID="head" runat="server">
        </asp:ContentPlaceHolder>
    </title>

    <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" />

    <!-- Bootstrap Icons -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <!-- Custom CSS -->
    <link href="<%= ResolveUrl("~/CSS/Admin.css") %>" rel="stylesheet" />

    <!-- JavaScript -->
   <script src="https://code.jquery.com/jquery-3.2.1.slim.min.js" integrity="sha384-KJ3o2DKtIkvYIK3UENzmM7KCkRr/rE9/Qpg6aAZGJwFDMVNA/GpGFF93hXpG5KkN" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/popper.js@1.12.9/dist/umd/popper.min.js" integrity="sha384-ApNbgh9B+Y1QKtv3Rn7W3mgPxhU9K/ScQsAP7hUibX39j7fakFPskvXusvfa0b4Q" crossorigin="anonymous"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/js/bootstrap.min.js" integrity="sha384-JZR6Spejh4U02d8jOt6vLEHfe/JQGiRRSQQxSfFWpi1MquVdAyjUar5+76PVCmYl" crossorigin="anonymous"></script>

</head>

<body>

    <form id="form1" runat="server">

        
        <div class="top-navigation">

          
            <button type="button" class="nav-toggle">
                <i class="bi bi-arrow-bar-left"></i>
            </button>


            <div class="nav-search">
                <i class="bi bi-search"></i>
                <input type="text" placeholder="Search in Pulse360" />
                <span>CTRL + /</span>
            </div>

        
            <button type="button" class="nav-button">
                <i class="bi bi-grid"></i>
            </button>

         
            <button type="button" class="nav-button">
                <i class="bi bi-gear"></i>
            </button>

         
            <div class="nav-right">

                <button type="button" class="nav-button"
                        onclick="toggleFullscreen()">
                    <i class="bi bi-arrows-fullscreen"></i>
                </button>

              <div class="dropdown profile">

             <button type="button"
         class="profile-btn"
         data-toggle="dropdown">

        <img src="<%= ResolveUrl("~/Images/admin.png") %>" alt="Admin" />

        <span class="online"></span>
      </button>

      <div class="dropdown-menu dropdown-menu-right">
        <a class="dropdown-item text-danger" href="Logout.aspx">
            <i class="bi bi-box-arrow-right"></i>
            Logout
        </a>
    </div>

    </div>

        </div class="main-content">
            <asp:ContentPlaceHolder ID="ContentPlaceHolder1" runat="server">
            </asp:ContentPlaceHolder>
        </div>
    </form>
</body>
</html>