<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="alimentos.Account.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="description" content="Bold colors, big photos, and a customisable layout that lets you style every post." />
    <title>Login</title>
    <link href="~/Content/Login/CSSLogin.css" rel="stylesheet" />
    <link href="~/Content/Login/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Login/stylesheet.css" rel="stylesheet" />
    <link href="~/Content/Login/interlace.css" rel="stylesheet" />
    <link rel="alternate" type="application/rss+xml" href="http://interlace.themelantic.com/rss" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Raleway:200,400,700" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Roboto:400,400italic,700,700italic" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Raleway:400,400italic,700,700italic" />
</head>
<body>
    <form id="form2" runat="server">
        <div>
            <div class="container-fluid">
                <div class="row">
                    <div class="col-md-4 blog-sidebar">
                        <div class="row">
                            <div class="col-xs-0 col-md-2"></div>
                            <div class="col-xs-12 col-md-8">
                                <div class="sidebar-content">
                                    <div class="sidebar-module">
                                        <div id="avatar" style="text-align: center;">
                                            <img runat="server" id="escudo" class="blog-description" src="../Images/Cabecera/Escudo.png" />
                                        </div>
                                    </div>
                                    <div class="widget-blocks sidebar-module">
                                        <div class="instagram-photos widget">
                                            <div id="instafeed">
                                                <p style="text-align: justify">SE PROHIBE SU PRODUCCIÓN, REPRODUCCIÓN, IMPORTACIÓN, ALMACENAMIENTO, TRANSPORTE, DISTRIBUCIÓN, COMERCIALIZACIÓN, VENTA O ARRENDAMIENTO, ASÍ COMO SU ADAPTACIÓN O TRANSFORMACIÓN Y COMUNICACIÓN DIRECTA AL PÚBLICO, SIN LA PREVIA AUTORIZACIÓN POR ESCRITO DEL TITULAR. LA VIOLACIÓN A ESTA PROHIBICIÓN CONSTITUYE UN DELITO Y UNA INFRACCIÓN, SANCIONADOS CONFORME A LOS ARTÍCULOS 424, 424 BIS, 424 TER, 425, 426, 427, 428 Y 429 DEL CÓDIGO PENAL FEDERAL Y 231 FRACCIÓN I DE LA LEY FEDERAL DEL DERECHO DE AUTOR.</p>
                                                <p style="text-align: justify">ESTA PLATAFORMA DIGITAL DEBERÁ SER UTILIZADA ÚNICAMENTE POR EL PERSONAL AUTORIZADO Y DEBIDAMENTE CERTIFICADO DE ESTA SECRETARÍA. CUALQUIER VIOLACIÓN DE LA INTEGRIDAD DEL SISTEMA SERA CASTIGADO SEVERAMENTE</p>
                                                <p style="color: #9A9A9C; font-size: 10px;">©  <%: DateTime.Now.Year %> GOBIERNO DEL ESTADO DE VERACRUZ / SECRETARÍA DE SEGURIDAD PÚBLICA DERECHOS RESERVADOS</p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-xs-0 col-md-2"></div>
                        </div>
                    </div>

                    <div class="col-md-8 blog-main blog-main-content">
                        <div class="blog-posts" style="display: block;">
                            <div class="blog-post" id="113336615060">
                                <div class="blog-posts-container stardust">
                                    <div class="blog-post-content video index">
                                        <div class="row" style="text-align: center;">
                                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                                <img runat="server" id="logo" src="~/Images/Cabecera/CintilloSada.png" style="padding-top: 50PX; max-width: 65%; min-height: 100%;" />
                                            </div>
                                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12" style="text-align: center;">
                                                <img src="../Images/Cabecera/LogoSada.png" style="padding-top: 50PX; max-width: 70%; min-height: 100%;" />
                                            </div>
                                        </div>
                                        <div class="container">
                                            <div class="overlay">
                                                <h1 class="header" style="color: white">INICIO DE SESIÓN </h1>
                                                <div class="input-group">
                                                    <span class="input-group-addon"></span>
                                                    <asp:TextBox runat="server" ID="UserName" CssClass="form-control" placeholder="Usuario" name="Usuario" type="UserName" required autofocus Width="220px" />
                                                </div>
                                                <br />
                                                <div class="input-group">
                                                    <span class="input-group-addon"></span>
                                                    <asp:TextBox ID="Password" TextMode="Password" runat="server" class="form-control" placeholder="Contraseña" name="Contraseña" type="password" value="" required Width="220px" />
                                                </div>
                                                <div>
                                                    <br />
                                                    <asp:Label ID="lblError" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                                                    <br />
                                                </div>
                                                <asp:Button ID="LoginButton" runat="server" class="btn btn-lg btn-primary btn-block" ValidationGroup="Login1" Text="Inicio de sesi&#243;n" OnClick="LoginButton_Click" Width="220px" />

                                                <div style="color: white;">
                                                    <strong>Versión: </strong>3.7
                                                                            <span style="padding-left: 3em;">&copy;  <%: DateTime.Now.Year %></span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
