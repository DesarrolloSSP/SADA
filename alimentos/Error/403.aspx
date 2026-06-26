<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="403.aspx.cs"
    Inherits="alimentos.Error._403" %>

<!DOCTYPE html>

<html lang="es-MX">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>403 - Acceso denegado</title>

    <link href="../Content/CSS/Basico.css" rel="stylesheet" />
    <link href="../Content/CSS/Pages.css" rel="stylesheet" />

</head>

<body class="error-403">

<form id="form1" runat="server">

<main class="error-container">

    <h1 class="error-code">

        403

    </h1>

    <h2 class="error-title">

        Acceso denegado

    </h2>

    <p class="error-description">

        No cuenta con los permisos necesarios para acceder a este recurso. 
        Si considera que se trata de un error, comuníquese con el administrador del sistema.

    </p>

    <span class="http-code">

        HTTP 403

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