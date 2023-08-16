<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Actualizacion_SolArts_160120.aspx.cs" Inherits="alimentos.Pruebas.Actualizacion_SolArts_160120" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress ID="upP" AssociatedUpdatePanelID="up" runat="server">
        <ProgressTemplate>
            <asp:Image ID="imgEspere" runat="server" ImageUrl="~/Images/Procesamiento/cargando_2.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="up" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnGenerar" runat="server" OnClick="btnGenerar_Click" />
            <asp:Label ID="lblInfo" runat="server"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
