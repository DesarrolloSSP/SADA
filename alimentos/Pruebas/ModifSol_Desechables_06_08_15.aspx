<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ModifSol_Desechables_06_08_15.aspx.cs" Inherits="alimentos.Pruebas.ModifSol_Desechables_06_08_15" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

     <asp:UpdateProgress ID="updPanProg_Informe" runat="server" AssociatedUpdatePanelID="updPanel_Modificacion_060815">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Procesando, espere por favor...</h1>
                        <%--<asp:Image ID="imgCargando_1" runat="server" ImageUrl="~/Images/Procesamiento/cargando_1.gif" />
                        <asp:Image ID="imgCargando_2" runat="server" ImageUrl="~/Images/Procesamiento/cargando_2.gif" />
                        <asp:Image ID="imgCargando_3" runat="server" ImageUrl="~/Images/Procesamiento/cargando_3.gif" />--%>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                        <%--<asp:Image ID="imgCargando_5" runat="server" ImageUrl="~/Images/Procesamiento/cargando_5.gif" />
                        <asp:Image ID="imgCargando_6" runat="server" ImageUrl="~/Images/Procesamiento/cargando_6.gif" />
                        <asp:Image ID="imgCargando_7" runat="server" ImageUrl="~/Images/Procesamiento/cargando_7.gif" />--%>
                    </td>
                </tr>
            </table>
        </ProgressTemplate>
    </asp:UpdateProgress>


    <asp:UpdatePanel ID="updPanel_Modificacion_060815" runat="server">
        <ContentTemplate>
            <table style="width: 30%;">
                <tr>
                    <td colspan="2">
                        <%--<asp:Button ID="btnClonar" runat="server" Text="Clonar-060815" OnClick="btnClonar_Click" />--%>
                        <asp:Button ID="btnClonarNuevo" runat="server" Text="Clonar-240915" OnClick="btnClonar_Click" />
                    </td>
                </tr>
                <tr>
                    <td style="width: 50%;">
                        NÚMERO DE SOLICITUDES A CAMBIAR:
                    </td>
                    <td style="width: 50%;">
                        <asp:Label ID="lblNumSolicitadas" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>NÚMERO DE SOLICITUDES CLONADAS:
                    </td>
                    <td>
                        <asp:Label ID="lblNumClonadas" runat="server">
                        </asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>FOLIOS YA AFECTADOS CON ANTERIODIDAD:
                    </td>
                    <td>
                        <asp:Label ID="lblFoliosPrevios" runat="server">
                        </asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
