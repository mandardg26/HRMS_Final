
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Auth.aspx.cs" Inherits="HRMS.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Sign In - Masstech</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" />

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

  <link href="../CSS/Login.css" rel="stylesheet" />
</head>

<body>

<form id="form1" runat="server">

    <div class="page-container">

         <div class="left-section">
        <img src="assets/img/bg/authentication-bg-01.png" alt="Login Image" />
    </div>

        <div class="right-section">

            <div class="login-container">

                <div class="logo">
                   <img src="../masstech-logo.png" alt="Masstech Business Solutions" />
                </div>

                <div class="login-heading">
                    <h1>Sign In</h1>
                    <p>Please enter your details to sign in</p>
                </div>

                <div class="form-group">
                    <label>Email Address</label>

                    <div class="input-group">
                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="form-control"
                            placeholder="Enter Email ID"
                            TextMode="Email">
                        </asp:TextBox>

                        <div class="input-group-append">
                            <span class="input-group-text">
                                <i class="bi bi-envelope"></i>
                            </span>
                        </div>
                    </div>
                </div>

                <div class="form-group password-group">
                    <label>Password</label>

                    <asp:TextBox ID="txtPassword" runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Enter Password">
                    </asp:TextBox>

                    <i class="bi bi-eye-slash password-toggle"
                       onclick="togglePassword()"></i>
                </div>

                <div class="remember-forgot">

                    <label class="remember">
                        <asp:CheckBox ID="chkRemember" runat="server" />
                        Remember Me
                    </label>

                    <a href="ForgotPassword.aspx">Forgot Password?</a>

                </div>

                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-2" Visible="false"></asp:Label>

                <asp:Button ID="btnLogin" runat="server"
                    Text="Sign In"
                    CssClass="login-button"
                    OnClick="btnLogin_Click" />

                <div class="or-section">
                    <span>Or</span>
                </div>

                <button type="button" class="google-button">
                    <span class="google-icon">G</span>
                    Sign in with Google
                </button>

                <div class="login-footer">
                    Copyright © 2025 - Pal Software
                </div>

            </div>
   4     </div>
    </div>

</form>

<script>
   function togglePassword() {
    var password = document.getElementById('<%= txtPassword.ClientID %>');

    if (password) {
        var input = password;

        if (input.getAttribute("type") === "password") {
            input.setAttribute("type", "text");
        }
        else {
            input.setAttribute("type", "password");
        }
    }
   }

</script>

</body>
</html>
