<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ModificarFirmasSolicitudes.aspx.cs" Inherits="alimentos.Pruebas.ModificarFirmasSolicitudes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdateProgress ID="updPanProg_Informe" runat="server" AssociatedUpdatePanelID="updPanel">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Procesando, espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Informe" runat="server" TargetControlID="updPanel">
                <Animations>
                  <OnUpdating>
                      <Sequence>
                      <FadeOut Duration=".2" Fps="30" />
                    </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                       <Sequence>
                      <FadeIn Duration=".2" Fps="30" />
                    </Sequence>
                  </OnUpdated>
                </Animations>
            </ajaxToolkit:UpdatePanelAnimationExtender>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <asp:UpdatePanel ID="updPanel" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnDisminuir" runat="server" OnClick="btnDisminuir_Click" Text="MODIFICAR FIRMAS" /><br />
            <asp:Label ID="txtResultado" runat="server" >
            </asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
