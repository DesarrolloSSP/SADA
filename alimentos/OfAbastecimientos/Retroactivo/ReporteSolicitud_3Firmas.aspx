<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteSolicitud_3Firmas.aspx.cs" Inherits="alimentos.OfAbastecimientos.Retroactivo.ReporteSolicitud_3Firmas" %>


<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

 <%--   <asp:UpdateProgress ID="updPanProg_Informe" runat="server"  AssociatedUpdatePanelID="pnlReporte">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Calculando, espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Informe" runat="server" TargetControlID="updPanel_Informes">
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
    </asp:UpdateProgress>--%>


    <asp:Panel ID="pnlReporte" runat="server">
        <table style="width: 100%;">
            <tr>
                <td style="width: 15%;"></td>
                <td style="width: 25%;"></td>
                <td style="width: 15%;"></td>
                <td style="width: 20%;"></td>
                <td style="width: 25%;" rowspan="5"></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblMsjFolio" Text="FOLIO:" runat="server"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblFolio"></asp:Label></td>
                <td rowspan="2">
                    <asp:Label ID="lblBorrarVoBo" runat="server" Text="BORRAR FIRMA DEL Vo.Bo.:"></asp:Label>
                </td>
                <td rowspan="2">
                    <asp:Button ID="btnBorrarVoBo" runat="server" Text="BORRAR" OnClick="btnBorrarVoBo_Click" />
                    <br />
                    <asp:Label ID="lblBorradoMensaje" Font-Bold="true" runat="server" ForeColor="ForestGreen"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblMsjStatus" Text="ESTATUS:" runat="server"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblStatus"></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblExportarToda" Text="EXPORTAR TODA LA SOLICITUD:" runat="server"></asp:Label></td>
                <td>
                    <asp:Button ID="btnExportarToda" runat="server" Text="PDF" OnClick="btnExportar_Click" /></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblExportarProveedor" Text="EXPORTAR POR PROVEEDOR:" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlExportarProveedor" runat="server" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"
                        AutoPostBack="true">
                        <asp:ListItem Text="-SELECCIONE-" Value="0" />
                    </asp:DropDownList>
                    <asp:EntityDataSource ID="edsProveedores" runat="server" ConnectionString="name=alimentacionEntities"
                        DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
                    </asp:EntityDataSource>
                </td>
                <td>
                    <asp:Button ID="btnExportarProveedor" runat="server" Text="PDF" OnClick="btnExportarProveedor_Click" CausesValidation="true" ValidationGroup="reporteProveedor" />

                </td>
                <td>
                    <asp:RequiredFieldValidator ID="req_Proveedor" runat="server"
                        ControlToValidate="ddlExportarProveedor" EnableClientScript="True" Display="Dynamic"
                        ForeColor="DarkRed" ValidationGroup="reporteProveedor" InitialValue="0" Text="*Seleccione un proveedor" />
                </td>
            </tr>
        </table>
        <rsweb:ReportViewer ID="RVSolicitud" runat="server" Width="90%"
            Height="600px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False" >
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="RVSolicitudEspecifica" runat="server" Width="10px"
            Height="10px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False">
        </rsweb:ReportViewer>

    </asp:Panel>

</asp:Content>
