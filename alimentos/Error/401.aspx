<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="401.aspx.cs"
    Inherits="alimentos.Error._401" %>

<!DOCTYPE html>

<html lang="es-MX">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>401 - No autorizado</title>

    <link href="../Content/CSS/Basico.css" rel="stylesheet" />
    <link href="../Content/CSS/Pages.css" rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

<div class="error-container">

    <h1 class="error-code">401</h1>

    <h2 class="error-title">
        Acceso no autorizado
    </h2>

    <p class="error-description">
        Debe iniciar sesión para acceder a este recurso.
    </p>

    <asp:Button
        ID="btnInicio"
        runat="server"
        CssClass="error-button"
        Text="Iniciar sesión"
        OnClick="btnInicio_Click" />

    <div class="error-footer">

        Sistema de Abastecimiento de Alimentos<br />
        Secretaría de Seguridad Pública

    </div>

</div>

</form>

</body>

</html>