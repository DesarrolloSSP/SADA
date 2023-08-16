<%@ Page Title="Solicitud de Artículos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteSolicitud.aspx.cs" Inherits="alimentos.Reportes.ReporteSolicitud" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
      <script src="<%= ResolveUrl("~/Scripts/jquery-1.8.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/jquery-ui-1.8.24.min.js") %>"></script>
    <%-- <link rel="stylesheet" href="/Content/themes/base/jquery.ui.autocomplete.css" /> --%>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery.ui.autocomplete.css") %>" />
    <%-- <link rel="stylesheet" href="/Content/themes/base/jquery-ui.css" /> --%>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery-ui.css") %>" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

            <asp:Button ID="btn_AsigProv_Dummy" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpe_AsigProv" runat="server" TargetControlID="btn_AsigProv_Dummy"
                PopupControlID="pnl_AsignacionProveedores" BackgroundCssClass="modalBackground" DropShadow="true"
                OkControlID="btn_AsigProv_Ok" CancelControlID="btn_AsigProv_No">                
            </ajaxToolkit:ModalPopupExtender>

            <asp:Panel ID="pnl_AsignacionProveedores" runat="server" CssClass="modalPopupAsigProv" align="center" Style="display: none">
                <asp:EntityDataSource ID="edsProveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                    EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
                </asp:EntityDataSource>
                <h3>ASIGNACIÓN DE PROVEEDORES</h3>
                <asp:Label ID="lbl_AsigProv_NombreDestino" runat="server" Text=""></asp:Label>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria1" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor1" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov1" runat="server" ControlToValidate="ddl_AsigProv_Proveedor1" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor1" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color:darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria2" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor2" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov2" runat="server" ControlToValidate="ddl_AsigProv_Proveedor2" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor2" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color: darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria3" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor3" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov3" runat="server" ControlToValidate="ddl_AsigProv_Proveedor3" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor3" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color: darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria4" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor4" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov4" runat="server" ControlToValidate="ddl_AsigProv_Proveedor4" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor4" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                </table>
                <hr style="border-color: darkblue; border-width: 1px;" />
                <asp:Button ID="btn_AsigProv_Guardar" runat="server" Text="Guardar" OnClick="btn_AsigProv_Guardar_Click" CausesValidation="true" ValidationGroup="AsignacionProveedor" />
                <asp:Button ID="btn_AsigProv_Cancelar" runat="server" Text="Cancelar" OnClick="btn_AsigProv_Cancelar_Click" CausesValidation="false" />
                <asp:Button ID="btn_AsigProv_Ok" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btn_AsigProv_No" runat="server" Text="N" Style="display: none" />
            </asp:Panel>


    <table style="width:100%;">
        <tr>
            <td style="width:20%;"></td>
            <td style="width:30%;"></td>
            <td style="width:10%;"></td>
            <td style="width:40%;"></td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMsjFolio" Text="FOLIO:" runat="server"></asp:Label></td>
            <td><asp:Label runat="server" ID="lblFolio"></asp:Label></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMsjStatus" Text="ESTATUS:" runat="server"></asp:Label></td>
            <td><asp:Label runat="server" ID="lblStatus"></asp:Label></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <%--<td><asp:Button ID="btnNuevaSolicitud" runat="server" Text="Nueva Solicitud" OnClick="btnNuevaSolicitud_Click" /></td>
            <td><asp:Button ID="btnTodasSolicitudes" runat="server" Text="Ver todas las solicitudes" OnClick="btnTodasSolicitudes_Click" /></td>--%>
            <td><asp:Label ID="lblExportarToda" Text="EXPORTAR TODA LA SOLICITUD:" runat="server"></asp:Label></td>
            <td><asp:Button ID="btnExportarToda" runat="server" Text="PDF" OnClick="btnExportar_Click"/></td>
            <asp:PlaceHolder ID="plhDynamicLinks" runat="server"></asp:PlaceHolder>
            <td colspan="2">
                &nbsp;</td>
        </tr>
           <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                <Animations>
            <OnShowing>
                <FadeIn Duration=".8" Fps="20" />
            </OnShowing>
            <OnShown>
                <FadeIn Duration="1.2" Fps="20" />
            </OnShown>
            <OnHiding>
                <FadeOut Duration=".8" Fps="20" />
            </OnHiding>
            <OnHidden>
                <FadeOut Duration=".8" Fps="20" />
            </OnHidden>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />
        <tr>
            <td>
                <asp:Label ID="lblExportarProveedor" Text="EXPORTAR POR PROVEEDOR:" runat="server"></asp:Label>
                 <%--<asp:Label ID="lblNoHayProveedores" runat="server" Text="SIN PROVEEDORES ASIGNADOS A LA SOLICITUD, ¿ASIGNAR PROVEEDORES?:" />--%>
            </td>
            <td>
                <asp:DropDownList ID="ddlExportarProveedor" runat="server" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" 
                    OnSelectedIndexChanged="ddlExportarProveedor_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="-Toda-" Value="0"/>
                </asp:DropDownList>
                <asp:EntityDataSource ID="edsProveedores" runat="server" ConnectionString="name=alimentacionEntities" 
                    DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
                </asp:EntityDataSource>
               <%--<asp:ImageButton ID="imgBtn_asignarProveedores" runat="server" ImageUrl="~/Images/Iconos/Asignar_Proveedores.png" OnClick="imgBtn_asignarProveedores_Click"
                    ToolTip="Asignar Proveedores a la solicitud" AlternateText="[ASIGNAR PROVEEDORES]" />--%>
            </td>
            <td>
                <asp:Button ID="btnExportarProveedor" runat="server" Text="PDF" OnClick="btnExportarProveedor_Click" CausesValidation="true" ValidationGroup="reporteProveedor"/>
                
            </td>
            <td>
                <%--<asp:Label ID="lbl_categoriasXproveedor" runat="server" />
                <br />--%>
                <asp:RequiredFieldValidator ID="req_Proveedor" runat="server"
                                            ControlToValidate="ddlExportarProveedor" EnableClientScript="True" Display="Dynamic"
                                            ForeColor="DarkRed" ValidationGroup="reporteProveedor" InitialValue="0" Text="*Seleccione un proveedor" />
            </td>
        </tr>
        </table>
   <%-- <asp:UpdatePanel ID="upRep" runat="server">
        <ContentTemplate>--%>
            <rsweb:ReportViewer ID="RVSolicitud" runat="server" Width="90%"
        Height="600px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False" AsyncRendering="false"></rsweb:ReportViewer>
        <%--</ContentTemplate>
    </asp:UpdatePanel>
   --%>
    <rsweb:ReportViewer ID="RVSolicitudEspecifica" runat="server" Width="10px"
        Height="10px" ZoomPercent="90" ZoomMode="Percent" ShowParameterPrompts="False" ></rsweb:ReportViewer>
    
</asp:Content>
