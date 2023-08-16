<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Remision.aspx.cs" Inherits="alimentos.OfAlmacen.Remision" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 10%;
        }
    </style>

    <script src="../Scripts/jquery-1.8.2.min.js"></script>
    <script src="../Scripts/jquery-ui-1.8.24.min.js"></script>
    <link rel="stylesheet" href="../Content/themes/base/jquery.ui.autocomplete.css" />
    <link rel="stylesheet" href="../Content/themes/base/jquery-ui.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Remision" runat="server">
        <ContentTemplate>

            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                <Animations>
                        <OnShowing>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShowing>
                        <OnShown>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShown>
                        <OnHiding>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHiding>
                        <OnHidden>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHidden>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />


            <ajaxToolkit:ModalPopupExtender ID="mpe_ReemplazoArticulo" runat="server" PopupControlID="pnl_ReemplazarArticulo"
                OkControlID="btnOkReemp" TargetControlID="btnDummyReemp" BackgroundCssClass="modalBackground">
                <%--  <Animations>
                        <OnShowing>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShowing>
                        <OnShown>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShown>
                        <OnHiding>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHiding>
                        <OnHidden>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHidden>
                </Animations>--%>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Button ID="btnDummyReemp" runat="server" Style="display: none" />
            <asp:Panel ID="pnl_ReemplazarArticulo" runat="server" CssClass="modalPopupEnorme" align="center" Style="display: none">
                <asp:Label ID="lblReemplazarArticulo" runat="server" Text="Por favor, seleccione el o los artículos que reemplazarán al artículo solicitado."></asp:Label>
                <br />
                <asp:Label ID="lblReemCategoriaText" runat="server" Text="Categoría:" />
                <asp:Label ID="lblReemCategoria" runat="server" />
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table style="width: 90%;">
                    <tr>
                        <td style="width: 50%; text-align: center;">DESCRIPCIÓN</td>
                        <td style="width: 15%; text-align: center;">CANTIDAD SOLICITADA</td>
                        <td style="width: 15%; text-align: center;">U.M.</td>
                        <td style="width: 20%; text-align: center;">OBSERVACIÓN DE CAPTURISTA</td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:Label ID="lblReem_Descripcion" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:Label ID="lblReem_Cantidad" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:Label ID="lblReem_UM" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:Label ID="lblReem_Observ" runat="server" /></td>
                    </tr>
                </table>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table style="width: 90%;">
                    <tr>
                        <td style="width: 30%; text-align: center;">DESCRIPCIÓN</td>
                        <td style="width: 15%; text-align: center;">CANTIDAD SOLICITADA</td>
                        <td style="width: 15%; text-align: center;">U.M.</td>
                        <td style="width: 20%; text-align: center;">OBSERVACIÓN DE CAPTURISTA</td>
                        <td style="width: 10%; text-align: center;">//+\\</td>
                        <td style="width: 10%; text-align: center;">//+++\\</td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:TextBox ID="txtReem_NA_Descrip" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:TextBox ID="txtReem_NA_Cantidad" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:Label ID="txtReem_NA_UM" runat="server" /></td>
                        <td style="text-align: center;">
                            <asp:TextBox ID="txtReem_NA_Observ" runat="server" /></td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="6" style="text-align: center;">
                            <asp:GridView ID="gvReem_NuevosArticulos" runat="server">
                                <Columns>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" style="text-align: center;">
                            <hr />
                            <asp:Button ID="btnReem_Cerrar" runat="server" Text="CERRAR" />
                        </td>
                    </tr>
                </table>
                <asp:Button ID="btnOkReemp" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoReemp" runat="server" Text="N" Style="display: none" />
            </asp:Panel>



            <asp:EntityDataSource ID="edsProveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
            </asp:EntityDataSource>

            <asp:Button ID="btn_AsigProv_Dummy" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpe_AsigProv" runat="server" TargetControlID="btn_AsigProv_Dummy"
                PopupControlID="pnl_AsignacionProveedor" BackgroundCssClass="modalBackground" DropShadow="true"
                OkControlID="btn_AsigProv_Ok" CancelControlID="btn_AsigProv_No">
                <%-- <Animations>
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
                </Animations>--%>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_AsignacionProveedor" runat="server" CssClass="modalPopupAsigProv" align="center" Style="display: none">

                <h3>ASIGNACIÓN DE PROVEEDOR</h3>
                <asp:Label ID="lblDato" runat="server"
                    Text="Está creando una remisión que no tiene algún proveedor anteriormente asignado, por lo que debe seleccionar al proveedor que está suertiendo/o surtió esta remisión. <b>NOTA: Una vez que seleccione el proveedor y de clic en aceptar ya no se podrá cambiar el proveedor</b>"></asp:Label>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lblNombreProveedor" runat="server" Text="Seleccione el proveedor que surtirá:" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv" runat="server" DataTextField="nombre" DataValueField="id">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov" runat="server" ControlToValidate="ddl_AsigProv" ErrorMessage="*" ForeColor="Red" InitialValue="0"
                                ValidationGroup="AsignacionProveedor" />
                        </td>
                    </tr>
                </table>
                <hr style="border-color: darkblue; border-width: 1px;" />
                <asp:Button ID="btn_AsigProv_Guardar" runat="server" Text="Guardar" OnClick="btn_AsigProv_Guardar_Click" CausesValidation="true" ValidationGroup="AsignacionProveedor" />
                <asp:Button ID="btn_AsigProv_Cancelar" runat="server" Text="Cancelar" OnClick="btn_AsigProv_Cancelar_Click" CausesValidation="false" />
                <asp:Button ID="btn_AsigProv_Ok" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btn_AsigProv_No" runat="server" Text="N" Style="display: none" />
            </asp:Panel>


            <asp:Button ID="btnDummy_ConfirmaSalida" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaSalida" runat="server" TargetControlID="btnDummy_ConfirmaSalida"
                PopupControlID="pnl_ConfirmaSalida" BackgroundCssClass="modalBackground" DropShadow="true"
                OkControlID="btnOkCS" CancelControlID="btnNoCS">
                <Animations>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel runat="server" ID="pnl_ConfirmaSalida" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_ConfirmarSalida" runat="server" Text="¿Salir sin guardar cambios?"></asp:Label>
                <hr />
                <asp:Button ID="btn_ConfirmarSalida" runat="server" Text="Salir" OnClick="btn_ConfirmarSalida_Click" />
                <asp:Button ID="btn_CancelarSalida" runat="server" Text="Cancelar" OnClick="btn_CancelarSalida_Click" />
                <asp:Button ID="btnOkCS" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoCS" runat="server" Text="N" Style="display: none" />
            </asp:Panel>


            <asp:Button ID="btnDummy_ConfirmaFinalizacion" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaFinalizacion" runat="server" TargetControlID="btnDummy_ConfirmaFinalizacion"
                PopupControlID="pnl_ConfirmaFinalizacion" BackgroundCssClass="modalBackground" DropShadow="true"
                OkControlID="btnOkCF" CancelControlID="btnNoCF">
                <Animations>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel runat="server" ID="pnl_ConfirmaFinalizacion" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_ConfirmarFinalizacion" runat="server" Text="Atención, una vez finalizada la remisión no podrá ser editada de nuevo. ¿Seguro que desea finalizar?"></asp:Label>
                <hr />
                <asp:Button ID="btn_ConfirmarFinalizacion" runat="server" Text="Guardar y Finalizar" OnClick="btn_ConfirmarFinalizacion_Click" />
                <asp:Button ID="btn_CancelarFinalizacion" runat="server" Text="Cancelar" OnClick="btn_CancelarFinalizacion_Click" />
                <asp:Button ID="btnOkCF" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoCF" runat="server" Text="N" Style="display: none" />
            </asp:Panel>



            <table style="width: 100%; height: 100%;">
                <tr style="height: 5%;">
                    <td style="width: 5%;"></td>
                    <td style="width: 90%;"></td>
                    <td style="width: 5%;"></td>
                </tr>
                <tr style="height: 30%;">
                    <td></td>
                    <td>
                        <fieldset>
                            <legend>DETALLES DE LA SOLICITUD</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblDestino" runat="server" Text="DESTINO:" /><br />
                                        <asp:TextBox ID="txtDestino" runat="server" ReadOnly="true" Style="width: 500px;" />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFolioSolicitud" runat="server" Text="FOLIO:" /><br />
                                        <asp:TextBox ID="txtFolioSolicitud" runat="server" ReadOnly="true" Style="width: 150px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 34%;">
                                        <asp:Label ID="lblNumPersonas" runat="server" Text="TOTAL DE PERSONAS (NO. PERSONAS + NO. PERSONAS EXTRA):" /><br />
                                        <asp:TextBox ID="txtNumPersonas" runat="server" ReadOnly="true" Style="width: 150px;" />
                                    </td>
                                    <td style="width: 33%;">
                                        <asp:Label ID="lblPeriodo" runat="server" Text="PERIODO DE CONSUMO:" /><br />
                                        <asp:TextBox ID="txtPeriodo" runat="server" ReadOnly="true" Style="width: 250px;" />
                                    </td>
                                    <td style="width: 33%;">
                                        <asp:Label ID="lblDiaSurtir" runat="server" Text="DÍA A SURTIR:" /><br />
                                        <asp:TextBox ID="txtDiaSurtir" runat="server" ReadOnly="true" Style="width: 150px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="text-align: center">
                                        <asp:Label ID="lblObservSolicitud" runat="server" Text="OBSERVACIONES DE LA SOLICITUD" /><br />
                                        <asp:TextBox ID="txtObservSolicitud" runat="server" ReadOnly="true" TextMode="MultiLine" Style="height: 120px; width: 80%;" />

                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset>
                            <legend>LISTA DE REMISIONES DE LA SOLICITUD</legend>
                            <table style="width: 100%; text-align: center">
                                <tr>
                                    <td style="width: 10%;"></td>
                                    <td style="text-align: center;">
                                        <asp:GridView ID="gvRemisiones" runat="server"
                                            GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                                            AutoGenerateColumns="false" DataKeyNames="id"
                                            OnRowCommand="gvRemisiones_RowCommand"
                                            OnRowDataBound="gvRemisiones_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="NombreProveedor" HeaderText="PROVEEDOR" SortExpression="NombreProveedor" />
                                                <asp:TemplateField HeaderText="¿REMISIÓN CREADA?">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemisionado" runat="server" Style="font-size: x-large; font-weight: bold" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="¿REMISIÓN FINALIZADA?">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFinalizado" runat="server" Style="font-size: x-large; font-weight: bold" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" SortExpression="">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgBtnCrearRemision" runat="server" AlternateText="Crear Remision" ToolTip="Crear Remision" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="CrearRemision" ImageUrl="~/Images/Iconos/agregar.png" Style="width: 40px; height: 40px;" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="" SortExpression="">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgBtnEditarRemision" runat="server" AlternateText="Editar Remision" ToolTip="Editar Remision" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="EditarRemision" ImageUrl="~/Images/Iconos/Editar.png" Style="width: 40px; height: 40px;" />
                                                        <asp:ImageButton ID="imgBtnVisualizar" runat="server" AlternateText="Visualizar Remision" ToolTip="Visualizar Remision" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="VisualizarRemision" ImageUrl="~/Images/Iconos/VerDetalle.png" Style="width: 40px; height: 40px;" />
                                                        <asp:ImageButton ID="imgBtnReporte" runat="server" AlternateText="Reporte de la Remision" ToolTip="Reporte de la Remision" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="ReporteRemision" ImageUrl="~/Images/Iconos/Solicitud.png" Style="width: 40px; height: 40px;" />
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                    <td style="width: 10%;"></td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset id="fieldSet_DetallesRemision" runat="server">
                            <legend>DETALLES REMISIÓN</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 34%;"></td>
                                    <td style="width: 33%;"></td>
                                    <td style="width: 33%;"></td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblProveedor" runat="server" Text="PROVEEDOR QUE SURTIRÁ:" /><br />
                                        <asp:DropDownList ID="ddlProveedor" runat="server" AppendDataBoundItems="true" DataTextField="nombre" DataValueField="id"
                                            DataSourceID="edsProveedor">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>

                                    </td>
                                    <td>
                                        <asp:ValidationSummary ID="valSum_Remision" runat="server" ValidationGroup="finalizarRemision" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:"
                                            ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFolioRemision" runat="server" Text="FOLIO DE LA REMISIÓN:" /><br />
                                        <asp:TextBox ID="txtFolioRemision" runat="server" Style="width: 180px;" />
                                        <%--<ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_FolioRem" runat="server" WatermarkText="Folio, ID, Consecutivo..." TargetControlID="txtFolioRemision" WatermarkCssClass="marcaAgua" />--%>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFechaEmision" runat="server" Text="FECHA DE EMISIÓN DE LA REMISIÓN:" /><br />
                                        <asp:TextBox ID="txtFechaEmision" runat="server" Style="width: 126px;" />
                                        <ajaxToolkit:CalendarExtender ID="ce_FechaEmision" runat="server" TargetControlID="txtFechaEmision" PopupButtonID="txtFechaEmision" />
                                    </td>
                                    <td></td>
                                </tr>
                                <%-- <tr>
                                    <td colspan="3" style="text-align: center">
                                        <asp:Label ID="lblObservRemision" runat="server" Text="OBSERVACIONES DE LA REMISIÓN:" /><br />
                                        <asp:TextBox ID="txtObservRemision" runat="server" TextMode="MultiLine" Style="height: 120px; width: 80%;" />
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_ObservRem" runat="server" WatermarkText="Observaciones generales que la nota de remisión del proveedor trae..." TargetControlID="txtObservRemision" WatermarkCssClass="marcaAgua" />
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblNombreRecepcion" runat="server" Text="NOMBRE DE QUIEN RECIBIÓ:" /><br />
                                        <asp:TextBox ID="txtNombreRecepcion" runat="server" Style="width: 350px;" />
                                        <%--<ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_NombreRecepcion" runat="server" WatermarkText="Persona que recibió..." TargetControlID="txtNombreRecepcion" WatermarkCssClass="marcaAgua" />--%>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFechaYHoraRecep" runat="server" Text="FECHA Y HORA DE RECEPCIÓN:" />
                                        <asp:RequiredFieldValidator ID="rfv_FechaYHora" runat="server" ControlToValidate="txtFechaRecep" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="FECHA Y HORA DE RECEPCIÓN" ForeColor="DarkRed" ValidationGroup="finalizarRemision" Text="*" />
                                        <br />
                                        <asp:TextBox ID="txtFechaRecep" runat="server" Style="width: 126px;" />
                                        <ajaxToolkit:CalendarExtender ID="ce_FechaRecep" runat="server" TargetControlID="txtFechaRecep" PopupButtonID="txtFechaRecep" />
                                        <asp:DropDownList ID="ddlHoraRecep" runat="server" Width="70px" /><asp:Label ID="lblSeparador" runat="server" Style="font-size: 15px;" Text=":" Font-Bold="true" /><asp:DropDownList ID="ddlMinRecep" runat="server" Width="70px" /><asp:Label ID="lblHrs" runat="server" Text="HRS." Font-Bold="true"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="text-align: center">
                                        <asp:Label ID="lblObservRecepcion" runat="server" Text="OBSERVACIONES DE LA RECEPCIÓN:" /><br />
                                        <asp:TextBox ID="txtObservRecepcion" runat="server" TextMode="MultiLine" Style="height: 120px; width: 80%;" />
                                        <%--<ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_ObservRecepcion" runat="server" WatermarkText="Observaciones generales de la persona que recibió o/y capturó..." TargetControlID="txtObservRecepcion" WatermarkCssClass="marcaAgua" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:Label ID="lblCategoria" runat="server" Text="SELECCIONE LA CATEGORÍA (O LAS CATEGORÍAS) A RECIBIR DEL PROVEEDOR:" /><br />
                                                    <asp:DropDownList ID="ddlCategoria" AppendDataBoundItems="true" runat="server" Style="width: 400px;" DataTextField="tipocategoria"
                                                        DataValueField="idtipocategoria" AutoPostBack="true"
                                                        OnSelectedIndexChanged="ddlCategoria_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <%-- <asp:Label ID="lblBuscar" runat="server" Text="BUSCAR:" /><br />
                                        <asp:TextBox ID="txtBuscar" runat="server" Style="width: 300px;" AutoPostBack="true" />
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWMBuscar" runat="server" WatermarkText="Pulsar enter para buscar..." TargetControlID="txtBuscar" />--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <h4>ARTÍCULOS</h4>
                                                    <asp:GridView ID="gvArticulosSolicitados" runat="server"
                                                        GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                                                        AllowSorting="true" AutoGenerateColumns="false"
                                                        DataSourceID="edsArticulosSolicitud" DataKeyNames="id"
                                                        OnRowCommand="gvArticulosSolicitados_RowCommand"
                                                        OnRowDataBound="gvArticulosSolicitados_RowDataBound">
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                        <EmptyDataTemplate>
                                                            <table id="tNoRegistros" runat="server" style="width: 100%;">
                                                                <tr>
                                                                    <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay datos para esta categoría, favor de seleccionar otra</td>
                                                                </tr>
                                                            </table>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="NO.">
                                                                <ItemTemplate>
                                                                    <%# (gvArticulosSolicitados.PageSize * gvArticulosSolicitados.PageIndex) + (Container.DisplayIndex + 1) %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CATEGORÍA" SortExpression="cat_licitacion.tipo_cat.tipocategoria">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCategoria" runat="server" Text='<%# Eval("cat_licitacion.tipo_cat.tipocategoria") == null ? "S/D" :Eval("cat_licitacion.tipo_cat.tipocategoria").ToString().Equals("")? "S/D" : Eval("cat_licitacion.tipo_cat.tipocategoria")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CANTIDAD SOLICITADA" SortExpression="cantidad">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="U.M." SortExpression="cat_licitacion.medida.unidad_medida">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                                   Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="OBSERVACIÓN DE CAPTURISTA" SortExpression="observacion">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="¿ENTREGADO?" SortExpression="">
                                                                <ItemTemplate>
                                                                    <asp:RadioButtonList ID="rblSiNoEntregadoSolicitud" runat="server" RepeatDirection="Horizontal" AutoPostBack="true"
                                                                        OnSelectedIndexChanged="rblSiNoEntregadoSolicitud_SelectedIndexChanged">
                                                                        <asp:ListItem Text="SI" Value="1"></asp:ListItem>
                                                                        <asp:ListItem Text="NO" Value="2"></asp:ListItem>
                                                                        <%--<asp:ListItem Text="OTRO ARTÍCULO" Value="3"></asp:ListItem>--%>
                                                                        <asp:ListItem Text="PARA OTRO PROVEEDOR" Value="4"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CANTIDAD RECIBIDA" SortExpression="cantidad">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCantidadRecibida" runat="server" style="width:80px;"></asp:TextBox>
                                                                    <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="txtCantidadRecibida" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                                    <%--<asp:RequiredFieldValidator ID="rqf_CantidadArticulo" runat="server" ControlToValidate="txtCantidadRecibida" InitialValue="0.00"  ValidationGroup="CEROS" Text="X" ToolTip="ARTÍCULO RECIBIDO CON 0, CAMBIAR A OTRO"></asp:RequiredFieldValidator>--%>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="OBSERVACIÓN DE LA RECEPCIÓN" SortExpression="observacion">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtObservRecep" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="¿CAMBIAR?" SortExpression="">
                                                                <ItemTemplate>
                                                                    <%--<asp:ImageButton ID="imgBtnCambiar" runat="server" AlternateText="CAMBIAR POR" ToolTip="CAMBIAR UN ARTÍCULO POR OTRO(S)" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="CambiarArticulo" ImageUrl="~/Images/Iconos/Actualizar.png" Style="width: 20px; height: 20px;" />--%>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                    <%--<asp:EntityDataSource runat="server" ID="edsArticulosSolicitud" DefaultContainerName="alimentacionEntities"
                                                        ConnectionString="name=alimentacionEntities" EnableFlattening="False" EnableUpdate="True" EntitySetName="solicitud_art_details"
                                                        EntityTypeFilter="solicitud_art_detail" Include="cat_licitacion,cat_licitacion.medida,cat_licitacion.tipo_cat"
                                                        Where="(it.id_solicitud == @id_solicitud) AND (it.cat_licitacion.idtipocategoria == @idtipocategoria OR @idtipocategoria== 0) AND (it.idProveedorAsignado == @idProveedorAsignado OR it.idProveedorAsignado is null)"
                                                        OrderBy="it.cat_licitacion.descripcion">--%>
                                                    <asp:EntityDataSource runat="server" ID="edsArticulosSolicitud" DefaultContainerName="alimentacionEntities"
                                                        ConnectionString="name=alimentacionEntities" EnableFlattening="False" EnableUpdate="True" EntitySetName="solicitud_art_details"
                                                        EntityTypeFilter="solicitud_art_detail" Include="cat_licitacion,cat_licitacion.medida,cat_licitacion.tipo_cat"
                                                        Where="(it.id_solicitud == @id_solicitud) AND (it.cat_licitacion.idtipocategoria == @idtipocategoria OR @idtipocategoria== 0) AND ((@relacionadaDAntemano == TRUE AND it.idProveedorAsignado == @idProveedorAsignado) OR (@relacionadaDAntemano == FALSE AND (it.idProveedorAsignado == @idProveedorAsignado OR it.idProveedorAsignado is NULL)) )"
                                                        OrderBy="it.cat_licitacion.descripcion">
                                                        <WhereParameters>
                                                            <asp:SessionParameter SessionField="idSolARemisionar" Name="id_solicitud" DefaultValue="0" Type="Int32" />
                                                            <asp:ControlParameter ControlID="ddlCategoria" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                            <asp:SessionParameter SessionField="idProveedorAsignado" Name="idProveedorAsignado" DefaultValue="0" Type="Int32" />
                                                            <asp:SessionParameter SessionField="relacionadaDeAntemano" Name="relacionadaDAntemano" DefaultValue="false" Type="Boolean" />
                                                        </WhereParameters>
                                                    </asp:EntityDataSource>
                                                    <asp:QueryExtender ID="qe_Articulos" runat="server" TargetControlID="edsArticulosSolicitud">
                                                        
                                                    </asp:QueryExtender>
                                                    <%--<asp:EntityDataSource runat="server" ID="edsArticulosSolicitud" DefaultContainerName="alimentacionEntities"
                                                        ConnectionString="name=alimentacionEntities" EnableFlattening="False" EnableUpdate="True" EntitySetName="solicitud_art_details"
                                                        EntityTypeFilter="solicitud_art_detail" Include="cat_licitacion,cat_licitacion.medida,cat_licitacion.tipo_cat"
                                                        Where="(it.id_solicitud == @id_solicitud) AND (it.cat_licitacion.idtipocategoria == @idtipocategoria OR @idtipocategoria== 0) AND (it.checkRequisicion is null) AND (it.idProveedorAsignado == @idProveedorAsignado OR @idProveedorAsignado == 0)"
                                                        OrderBy="it.cat_licitacion.descripcion">
                                                        <WhereParameters>
                                                            <asp:SessionParameter SessionField="idSolARemisionar" Name="id_solicitud" DefaultValue="0" Type="Int32" />
                                                            <asp:ControlParameter ControlID="ddlCategoria" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                            <asp:SessionParameter SessionField="idProveedorAsignado" Name="idProveedorAsignado" DefaultValue="0" Type="Int32" />
                                                        </WhereParameters>
                                                    </asp:EntityDataSource>
                                                    <asp:QueryExtender ID="qe_Articulos" runat="server" TargetControlID="edsArticulosSolicitud">
                                                    </asp:QueryExtender>--%>


                                                    <%--<h3>ARTÍCULOS REMISIÓN</h3>
                                                    <asp:GridView ID="gvArticulosRemision" runat="server"
                                                        GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                                                        AllowSorting="true" AllowPaging="true" PageSize="15" AutoGenerateColumns="false" DataKeyNames="id" DataSourceID="edsArticulosRemision"
                                                        OnRowDataBound="gvArticulosRemision_RowDataBound">
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                        <EmptyDataTemplate>
                                                            <table id="tNoRegistros" runat="server" style="width: 100%;">
                                                                <tr>
                                                                    <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay datos para esta categoría, favor de seleccionar otra</td>
                                                                </tr>
                                                            </table>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="NO.">
                                                                <ItemTemplate>
                                                                    <%# (gvArticulosRemision.PageSize * gvArticulosRemision.PageIndex) + (Container.DisplayIndex + 1) %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CATEGORÍA" SortExpression="cat_licitacion.tipo_cat.tipocategoria">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCategoria" runat="server" Text='<%# Eval("cat_licitacion.tipo_cat.tipocategoria") == null ? "S/D" :Eval("cat_licitacion.tipo_cat.tipocategoria").ToString().Equals("")? "S/D" : Eval("cat_licitacion.tipo_cat.tipocategoria")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CANTIDAD SOLICITADA" SortExpression="cantidad">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("solicitud_art_details.cantidad")!=null? (Math.Truncate(Double.Parse(Eval("solicitud_art_details.cantidad").ToString()))==0 ? Eval("solicitud_art_details.cantidad","{0:F3}") : Eval("solicitud_art_details.cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="U.M." SortExpression="cat_licitacion.medida.unidad_medida">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="OBSERVACIÓN DE CAPTURISTA" SortExpression="observacion">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("solicitud_art_details.observacion") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="¿ENTREGADO?" SortExpression="">
                                                                <ItemTemplate>
                                                                    <asp:RadioButtonList ID="rblSiNoEntregadoRemision" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblSiNoEntregadoRemision_SelectedIndexChanged"
                                                                        AutoPostBack="true">
                                                                        <asp:ListItem Text="SI" Value="1"></asp:ListItem>
                                                                        <asp:ListItem Text="NO" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="PARA OTRO PROVEEDOR" Value="3"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="CANTIDAD RECIBIDA" SortExpression="cantidad">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCantidadRecibida" runat="server"></asp:TextBox>
                                                                    <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="txtCantidadRecibida" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="OBSERVACIÓN DE LA RECEPCIÓN" SortExpression="observacion">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtObservRecep" runat="server"></asp:TextBox>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="¿CAMBIAR?" SortExpression="">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="imgBtnCambiar" runat="server" AlternateText="CAMBIAR POR" ToolTip="CAMBIAR UN ARTÍCULO POR OTRO(S)" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="CambiarArticulo" ImageUrl="~/Images/Iconos/Actualizar.png" Style="width: 20px; height: 20px;" />
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="ClassPunteado" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                    <asp:EntityDataSource runat="server" ID="edsArticulosRemision" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                                        EnableFlattening="False" EnableDelete="True" EnableInsert="True" EnableUpdate="True" EntitySetName="remision_art_details"
                                                        EntityTypeFilter="remision_art_details"
                                                        Include="cat_licitacion, cat_licitacion.medida, cat_licitacion.tipo_cat, solicitud_art_details"
                                                        Where="(it.id_remision == @id_remision) AND (it.AND (it.cat_licitacion.idtipocategoria == @idtipocategoria OR @idtipocategoria== 0)"
                                                        OrderBy="it.cat_licitacion.descripcion">
                                                        <WhereParameters>
                                                            <asp:SessionParameter SessionField="idRemisionSeleccionada" Name="id_remision" DefaultValue="0" Type="Int32" />
                                                            <asp:ControlParameter ControlID="ddlCategoria" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                        </WhereParameters>
                                                    </asp:EntityDataSource>
                                                    <asp:QueryExtender ID="qe_ArticulosRemision" runat="server" TargetControlID="edsArticulosRemision">
                                                    </asp:QueryExtender>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td class="auto-style1"></td>
                    <td style="text-align: center;" class="auto-style1">
                        <table style="width: 100%;">
                            <tr>
                                <td style="text-align: center;">
                                    <asp:Button ID="btnGuardar" runat="server" Text="GUARDAR Y CERRAR" ToolTip="Guarda la información, pero no finaliza la captura de la remisión" OnClick="btnGuardar_Click"/>
                                </td>
                                <td>
                                    <asp:Button ID="btnGuardarYFinalizar" runat="server" Text="GUARDAR Y FINALIZAR REMISIÓN" ToolTip="Guarda y finaliza la remisión" OnClick="btnGuardarYFinalizar_Click" CausesValidation="true" ValidationGroup="finalizarRemision" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" colspan="2">
                                    <asp:Button ID="btnCancelar" runat="server" Text="SALIR A LA BANDEJA" OnClick="btnSalir_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="auto-style1"></td>
                </tr>
                <tr style="height: 5%;">
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
