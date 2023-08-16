<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Actualizacion_CategoriaRelacionSolProv.aspx.cs" Inherits="alimentos.Pruebas.Actualizacion_CategoriaRelacionSolProv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <script>
        function validateAdd() {
            var myExtender = $find('ProgressBarModalPopupExtender');
            myExtender.show();
            return true;
        }
    </script>
     <ajaxToolkit:ModalPopupExtender ID="ProgressBarModalPopupExtender" runat="server"
        BackgroundCssClass="ModalBackground" BehaviorID="ProgressBarModalPopupExtender"
        TargetControlID="hiddenField" PopupControlID="Panel1" DynamicServicePath="" Enabled="True" />
    <asp:Panel ID="Panel1" runat="server" Style="display: none; text-align: center;">
        <p class="wait">PROCESANDO, ESPERE POR FAVOR...</p>
        <br />
        <asp:Image ID="imgProcesando" ImageUrl="~/Images/Iconos/imgCargando.gif" runat="server" />
    </asp:Panel>
    <asp:HiddenField ID="hiddenField" runat="server" />

    <asp:UpdatePanel ID="up" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnActual" runat="server" Text="APLICAR" OnClick="btnActual_Click" OnClientClick="javascript:return validateAdd();" />
            <br />FOLIOS ANÓMALOS<br />
            <asp:Label ID="lblFoliosANomalos" runat="server"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
