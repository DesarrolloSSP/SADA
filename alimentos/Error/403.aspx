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

<body>

<form id="form1" runat="server">

<div class="error-container">

    <h1 class="error-code">403</h1>

    <h2 class="error-title">
        Acceso denegado
    </h2>

    <p class="error-description">
        Su usuario no cuenta con los permisos necesarios para acceder a esta sección.
    </p>

    <asp:Button
        ID="btnInicio"
        runat="server"
        CssClass="error-button"
        Text="Ir al inicio"
        OnClick="btnInicio_Click" />

    <div class="error-footer">

        Sistema de Abastecimiento de Alimentos<br />
        Secretaría de Seguridad Pública

    </div>

</div>

</form>

</body>

</html>