<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteRemision.aspx.cs" Inherits="alimentos.Reportes.ReporteRemision" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
   <%-- <asp:UpdatePanel ID="updPanel_Remision" runat="server">
        <ContentTemplate>--%>
            <table style="width: 100%;">
                <tr>
                    <td style="width: 20%;"></td>
                    <td style="width: 30%;"></td>
                    <td style="width: 10%;"></td>
                    <td style="width: 40%;"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMsjFolio" Text="FOLIO SOLICITUD:" runat="server"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFolio"></asp:Label></td>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMsjStatus" Text="ESTATUS SOLICITUD:" runat="server"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblStatus"></asp:Label></td>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMsjFechaRecep" Text="FECHA DE RECEPCIÓN:" runat="server"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblFechaRecep"></asp:Label>
                        <asp:Label runat="server" ID="lblHoraRecep"></asp:Label>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblExportarRemision" Text="EXPORTAR LA REMISIÓN:" runat="server"></asp:Label></td>
                    <td>
                        <asp:Button ID="btnExportarRemision" runat="server" Text="PDF" OnClick="btnExportarRemision_Click" /></td>
                    <td colspan="2"></td>
                </tr>
            </table>
            <rsweb:ReportViewer ID="rvRemision" runat="server" Width="90%"
                Height="600px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False">
            </rsweb:ReportViewer>
  <%--      </ContentTemplate>
    </asp:UpdatePanel>--%>

</asp:Content>
