<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PasarSolicitudesDeUnAcuerdoAOtro.aspx.cs" Inherits="alimentos.Pruebas.PasarSolicitudesDeUnAcuerdoAOtro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress ID="updPanProg_Solicitud" runat="server" AssociatedUpdatePanelID="up" DynamicLayout="true">
        <ProgressTemplate>
            <div style="position: absolute; width: 100%; height: 100%;">
                <table style="width: 100%; height: 100%;">
                    <tr>
                        <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                            <h1>Procesando, espere por favor...</h1>
                            <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" Style="position: relative; top: 45%;" />
                        </td>
                    </tr>
                </table>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <asp:UpdatePanel ID="up" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnEmpezar" runat="server" Text="COMENZAR" OnClick="btnEmpezar_Click" />
            <br />
            <asp:Label ID="Label1" runat="server" Text="RESULTADOS:" AssociatedControlID="txtNoEncontrados"></asp:Label>
            <asp:TextBox ID="txtNoEncontrados" runat="server" Width="100%" Height="500px" TextMode="MultiLine"></asp:TextBox>
            <asp:Label ID="Label2" runat="server" Text="ANOMALÍAS ENCONTRADAS:" AssociatedControlID="txtAnomalias"></asp:Label>
            <asp:TextBox ID="txtAnomalias" runat="server" Width="100%" Height="500px" TextMode="MultiLine"></asp:TextBox>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
