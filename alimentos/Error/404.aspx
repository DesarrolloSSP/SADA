<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="404.aspx.cs"
    Inherits="alimentos.Error._404" %>

<!DOCTYPE html>

<html lang="es-MX">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>404 - Página no encontrada</title>

    <link href="../Content/CSS/Basico.css" rel="stylesheet" />
    <link href="../Content/CSS/Pages.css" rel="stylesheet" />

</head>

<body class="error-404">

<form id="form1" runat="server">

    <main class="error-container">

        <h1 class="error-code">
            404
        </h1>

        <h2 class="error-title">
            Página no encontrada
        </h2>

        <p class="error-description">

            La página solicitada no existe, fue movida
            o la dirección URL es incorrecta.

        </p>

        <span class="http-code">
            HTTP 404
        </span>

        <asp:Button
            ID="btnInicio"
            runat="server"
            CssClass="error-button"
            Text="Regresar al inicio"
            OnClick="btnInicio_Click" />

        <footer class="error-footer">

            <strong>SADA</strong><br />

            Sistema de Abastecimiento de Alimentos<br />

            Secretaría de Seguridad Pública

        </footer>

    </main>

</form>

</body>

</html>