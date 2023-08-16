<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eliminar_Repetidas_FormaSegura.aspx.cs" Inherits="alimentos.Pruebas.Eliminar_Repetidas_FormaSegura" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress ID="updPanProg_Correccion" runat="server" AssociatedUpdatePanelID="updPanel_Correccion">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Procesando, espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Correccion" runat="server" TargetControlID="updPanel_Correccion">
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
    <asp:UpdatePanel ID="updPanel_Correccion" runat="server">
        <ContentTemplate>
            <table>
                <tr>
                    <td>CORRECCIÓN DE DUPLICADOS EN DESECHABLES</td>
                    <td><asp:Button id="btnCorreccion" runat="server" Text="EMPEZAR" OnClick="btnCorreccion_Click" /></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblResultado" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
