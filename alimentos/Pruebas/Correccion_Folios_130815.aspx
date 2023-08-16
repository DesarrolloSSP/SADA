<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Correccion_Folios_130815.aspx.cs" Inherits="alimentos.Pruebas.Correccion_Folios_130815" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdateProgress ID="updPanProg_Modificacion" runat="server" AssociatedUpdatePanelID="updPanel_Correccion">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Modificando, espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Modificacion" runat="server" TargetControlID="updPanel_Correccion">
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
                    <td>
                        <asp:Button ID="btnCoreccion" runat="server" Text="CORREGIR" OnClick="btnCoreccion_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        ID's que sufrieron correcciones en sus solicitudes:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtCorregidas" runat="server" TextMode="MultiLine" Width="200px" Height="500px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
