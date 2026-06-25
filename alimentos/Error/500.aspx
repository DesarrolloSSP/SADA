<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="500.aspx.cs"
    Inherits="alimentos.Error._500" %>

<!DOCTYPE html>

<html lang="es-MX">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>500 - Error interno del servidor</title>

    <link href="../Content/CSS/Basico.css" rel="stylesheet" />
    <link href="../Content/CSS/Pages.css" rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

<div class="error-container">

    <h1 class="error-code">500</h1>

    <h2 class="error-title">
        Ocurrió un error inesperado
    </h2>

    <p class="error-description">
        Se produjo un problema mientras procesábamos tu solicitud.<br />
        Inténtalo nuevamente en unos minutos. Si el problema persiste,
        comunícate con el administrador del sistema.
    </p>

    <asp:Button
        ID="btnInicio"
        runat="server"
        CssClass="error-button"
        Text="Regresar al inicio"
        OnClick="btnInicio_Click" />

    <div class="error-footer">

        Sistema de Abastecimiento de Alimentos<br />
        Secretaría de Seguridad Pública

    </div>

</div>

</form>

</body>

</html>