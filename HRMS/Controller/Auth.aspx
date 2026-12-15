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

                    <div id="g_id_onload"
                        data-client_id="1079445026905-f5ec1dhvb5jdiaikpnj1pb60l2elndjv.apps.googleusercontent.com"
                        data-callback="handleGoogleLogin"
                        data-auto_prompt="false">
                    </div>

                    <div class="google-signin-container">
                        <div class="g_id_signin"
                            data-type="standard"
                            data-size="large"
                            data-theme="outline"
                            data-text="signin_with"
                            data-shape="rectangular"
                            data-logo_alignment="left">
                        </div>
                    </div>

                    <asp:HiddenField ID="hfGoogleToken" runat="server" />

                    <asp:Button ID="btnGoogleLogin"
                        runat="server"
                        OnClick="btnGoogleLogin_Click"
                        Style="display: none;" />

                    <div class="login-footer">
                        Copyright © 2025 - Pal Software
               
                    </div>

                </div>

            </div>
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

    <!-- Google Authentication -->
    <script src="https://accounts.google.com/gsi/client"
        async defer></script>

   




<script type="text/javascript">
function handleGoogleLogin(response) {

    var tokenField = document.getElementById(
        '<%= hfGoogleToken.ClientID %>'
    );

    var loginButton = document.getElementById(
        '<%= btnGoogleLogin.ClientID %>'
    );

    if (response && response.credential && tokenField && loginButton) {
        tokenField.value = response.credential;
        loginButton.click();
    }
    else {
        alert("Unable to receive Google authentication token.");
    }
}</script>


</body>
</html>
