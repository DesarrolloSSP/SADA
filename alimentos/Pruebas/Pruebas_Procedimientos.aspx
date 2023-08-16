<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Pruebas_Procedimientos.aspx.cs" Inherits="alimentos.Pruebas.Pruebas_Procedimientos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Prueba" runat="server">
        <ContentTemplate>
            <table>
                <tr>
                    <td>
                        ORIGEN
                        <asp:TextBox ID="origen" runat="server"></asp:TextBox><br />
                        <asp:Button ID="probarSplit" runat="server" Text="SPLIT" OnClick="probarSplit_Click" />
                        <br />
                        RESULTADO
                        <asp:TextBox ID="txtResultado_1" runat="server" TextMode="MultiLine" Height="100px" Width="100px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
