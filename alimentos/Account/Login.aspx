<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="alimentos.Account.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="description" content="Bold colors, big photos, and a customisable layout that lets you style every post." />
    <title>SADA | Login</title>
    <%--    <link href="~/Content/Login/CSSLogin.css" rel="stylesheet" />
    <link href="~/Content/Login/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Login/stylesheet.css" rel="stylesheet" />
    <link href="~/Content/Login/interlace.css" rel="stylesheet" />
    <link rel="alternate" type="application/rss+xml" href="http://interlace.themelantic.com/rss" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Raleway:200,400,700" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Roboto:400,400italic,700,700italic" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Raleway:400,400italic,700,700italic" />--%>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>


    <style>
        body {
            background-color: #f5f5f5;
            display: flex;
            align-items: center;
            justify-content: center;
            height: 100vh;
        }

        .login-card {
            width: 100%;
            max-width: 700px;
            align-items: center;
            justify-content: center;
        }

        .system-image {
            width: 300px;
            margin: 0 auto 20px;
            display: block;
        }

        .system-ssp {
            width: 200px;
            margin: 0 auto 20px;
            display: block;
        }

        .btn-marron {
            background-color: #7A1737;
            color: #ffffff;
            border: none;
        }

            .btn-marron:hover {
                background-color: #53031D;
                color: #FFAAAA;
            }
    </style>


</head>
<body>
    <form id="form2" runat="server">
        <div class="card login-card shadow-md p-4">
            <img src="../Images/Cabecera/LogoSada.png" alt="Logo del sistema" class="system-image" />
            <%--<h4 class="text-center mb-3">Acceso al Sistema</h4>--%>

            <div class="form-floating mb-3">
                <%--<asp:Label ID="lblUsuario" runat="server" Text="Usuario" CssClass="form-label" />--%>
                <asp:TextBox runat="server" ID="UserName" CssClass="form-control" placeholder="Usuario" name="Usuario" type="UserName" required autofocus="true" />
                <label for="UserName">Usuario</label>
            </div>
            <div class="form-floating mb-3">
                <%--<asp:Label ID="lblPassword" runat="server" Text="Contraseña" CssClass="form-label" />--%>
                <asp:TextBox ID="Password" TextMode="Password" runat="server" class="form-control" placeholder="Contraseña" name="Contraseña" type="password" value="" required />
                <label for="Password">Contraseña</label>
            </div>
          <%--  <div>
                <br />
                <asp:Label ID="lblError" runat="server" ForeColor="Gray" Font-Bold="true"></asp:Label>
                <br />
            </div>--%>
            <div class="d-grid">
                <asp:Button ID="LoginButton" runat="server" class="btn btn-md btn-marron btn-block" ValidationGroup="Login1" Text="Inicio de sesi&#243;n" OnClick="LoginButton_Click" />
            </div>
            <div class="mt-1" style="color: #830505;">
                <strong>Versión: </strong>3.8
                 <span style="padding-left: 3em;">&copy;  <%: DateTime.Now.Year %></span>
            </div>
            <div class="mt-2">
                <hr />
                <img src="../Images/SSP_Convivencia.png" alt="Logo del sistema" class="system-ssp" />
            </div>
        </div>
    </form>
</body>
</html>
