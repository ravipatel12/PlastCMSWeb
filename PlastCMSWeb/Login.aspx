<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PlastCMSWeb.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link rel="icon" type="image/png" href="img/favicon.png" />
    <title>Plast ERP</title>
    <script src="Content/js/jquery-3.6.1.min.js"></script>
    <script src="Content/js/bootstrap.min.js"></script>
    <%--<script src="Content/js/script.js"></script>--%>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="Content/css/style.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.6.0/css/all.min.css" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous" />
    <script type="text/javascript">
        $(document).ready(function () {
            //$("#submit").click(function () {
            //    $(".user-login").hide(1000);
            //    $(".user-selection").show(1000);
            //});
            $("#close").click(function () {
                $(".user-login").show(1000);
                document.getElementById("btnLogin").focus();
                $(".user-selection").hide(1000);
            });
            $('#<%=txtPassword.ClientID%>').keypress(function (event) {
                    if (event.keyCode === 13) {
                        $('#<%=btnLogin.ClientID%>').click();
                    }
                });
            });

        function ShowSelection() {
            //alert();
            $(".user-login").hide(200);
            $(".user-selection").show(200);
            document.getElementById("btnSubmit").focus();

        }

        function ValidateDetails() {
            if ($('#<%=txtUserName.ClientID%>').val() == "") {
                    $('#<%=txtUserName.ClientID%>').focus();
                    alert("Please Enter User Name");
                    return false;
                }
                if ($('#<%=txtPassword.ClientID%>').val() == "") {
                    $('#<%=txtPassword.ClientID%>').focus();
                alert("Please Enter Password");
                return false;
            }
            return true;
        }


    </script>

    <%--<style>
     input[type=checkbox]:after {
         position:relative !important;
         margin-left:0px;
     }
	</style>
    --%>
</head>

<body>

    <!-- Progress scroll totop -->

    <!-- Lines -->

    <!-- Menu -->

    <!-- Logo & Menu Burger -->
    <header class="text-white">
        <nav class="navbar navbar-expand-lg navbar-dark">
            <div class="container-fluid">

                <a class="navbar-brand" href="#">
                    <img src="Content/img/logo.png" alt="Logo" class="logo"></a>

                <%-- <a href="#" class="btn btn-outline-light d-lg-none ms-2">
                    <!-- Add to Cart Button -->
                    <i class="fa fa-home" aria-hidden="true"></i>
                </a>--%>
            </div>
        </nav>
    </header>
    <!-- Slider -->

    <!-- About -->
    <main>
        <div class="login-container">
            <div class="card" style="border: 0px;">
                <span class="title">LOGIN</span>
                <form id="form1" runat="server" class="form">
                    <div class="user-login">
                        <div class="group">
                            <input name="txtUserName" type="text" id="txtUserName" runat="server" />
                            <label for="name"><i class="fa fa-user" aria-hidden="true"></i>Name</label>
                        </div>
                        <div class="group">
                            <input name="txtPassword" type="password" id="txtPassword" runat="server" />
                            <label for="email"><i class="fa fa-lock" aria-hidden="true"></i>Password</label>
                        </div>
                        <asp:CheckBox ID="chkRemember" runat="server" Style="color: black; " />
                        <span style="color: black; ">Remember me:</span>

                       


                        <div class="sw-block">

                            <asp:Button ID="btnLogin" runat="server" OnClick="btnLogin_Click" CssClass="button btn btn-primary"
                                Text="LOGIN" Style="padding: 5px 10px !important" OnClientClick="return ValidateDetails();" />
                        </div>
                    </div>

                </form>

            </div>
        </div>



    </main>
    <!-- Projects 2 -->

    <!-- Footer -->

    <footer>
        <div class="container">
            <div class="row">
                <div class="col-md-4">
                    <p style="color: #fff; margin-bottom: 0px;">© 2023 PlasERP. All right reserved.</p>
                </div>
                <div class="col-md-8">
                    <p style="color: #fff; margin-bottom: 0px;">Designed &amp; Managed by <a href="Plastemart.com" target="_blank" style="color: #fff">Plastemart.com</a></p>
                </div>
            </div>
        </div>
    </footer>


</body>

</html>

