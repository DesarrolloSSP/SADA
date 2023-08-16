<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteSolicitudExtraordinaria.aspx.cs" Inherits="alimentos.Reportes.ReporteSolicitudExtraordinaria" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upReporte" runat="server">
        <ContentTemplate>
            <h3>GENERACIÓN DE SOLICITUD EXTRAORDINARIA</h3>
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblFolio" runat="server"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtFolio" runat="server"></asp:TextBox></td>
                    <td>
                        <asp:Button ID="btnBuscarFolio" runat="server" Text="BUSCAR FOLIO" OnClick="btnBuscarFolio_Click" /></td>
                </tr>
                <tr>
                   <td>
                       <asp:Button ID="btnExportarToda" runat="server" Text="EXPORTAR A PDF" OnClick="btnExportar_Click" />
                   </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExportarToda" />
        </Triggers>
    </asp:UpdatePanel>

    <rsweb:ReportViewer ID="RVSolicitud" runat="server" Width="90%"
        Height="600px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False" AsyncRendering="false">
    </rsweb:ReportViewer>
</asp:Content>
