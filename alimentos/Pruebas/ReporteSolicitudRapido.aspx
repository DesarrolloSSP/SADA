<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteSolicitudRapido.aspx.cs" Inherits="alimentos.Pruebas.ReporteSolicitudRapido" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <table style="width:100%;">
        <tr>
            <td style="width:20%;"></td>
            <td style="width:30%;"></td>
            <td style="width:10%;"></td>
            <td style="width:40%;"></td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMsjFolio" Text="FOLIO:" runat="server"></asp:Label></td>
            <td><asp:Label runat="server" ID="lblFolio"></asp:Label></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMsjStatus" Text="ESTATUS:" runat="server"></asp:Label></td>
            <td><asp:Label runat="server" ID="lblStatus"></asp:Label></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <%--<td><asp:Button ID="btnNuevaSolicitud" runat="server" Text="Nueva Solicitud" OnClick="btnNuevaSolicitud_Click" /></td>
            <td><asp:Button ID="btnTodasSolicitudes" runat="server" Text="Ver todas las solicitudes" OnClick="btnTodasSolicitudes_Click" /></td>--%>
            <td><asp:Label ID="lblExportarToda" Text="EXPORTAR TODA LA SOLICITUD:" runat="server"></asp:Label></td>
            <td><asp:Button ID="btnExportarToda" runat="server" Text="PDF" OnClick="btnExportar_Click"/></td>
            <td colspan="2"></td>
        </tr>
        
        </table>

    <rsweb:ReportViewer ID="RVSolicitud" runat="server" Width="90%"
        Height="600px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False"></rsweb:ReportViewer>
    

</asp:Content>
