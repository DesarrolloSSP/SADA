<%@ Page Title="Solicitud" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SolicitudDeViveres.aspx.cs" Inherits="alimentos.SolicitudDeViveres" %>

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

    <asp:HiddenField ID="hfIdAcuerdoActual" runat="server" />

    <asp:UpdateProgress ID="updPanProg_Solicitud" runat="server" AssociatedUpdatePanelID="updPanel_ElaboracionSolicitud" DynamicLayout="true">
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
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Solicitud" runat="server" TargetControlID="updPanel_ElaboracionSolicitud">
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

    <asp:Button ID="btnDummy_ConfirmaCreacion" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaCreacion" runat="server" TargetControlID="btnDummy_ConfirmaCreacion"
        PopupControlID="pnl_ConfirmaCreacion" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCC" CancelControlID="btnNoCC">
        <Animations>
                    <OnShowing>
                        <FadeIn Duration=".9" Fps="30" />
                    </OnShowing>
                    <OnShown>
                        <FadeIn Duration=".9" Fps="30" />
                    </OnShown>
                    <OnHiding>
                        <FadeOut Duration=".9" Fps="30" />
                    </OnHiding>
                    <OnHidden>
                        <FadeOut Duration=".9" Fps="30" />
                    </OnHidden>
        </Animations>
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaCreacion" CssClass="modalPopup" align="center" Style="display: none">
        <asp:Label ID="lbl_ConfirmarCreacion" runat="server" Text="¿Desea crear una nueva solicitud? (Se crearía un nuevo folio)"></asp:Label>
        <hr />
        <asp:Button ID="btn_ConfirmarCreacion" runat="server" Text="Crear Nueva Solicitud" OnClick="btn_ConfirmarCreacion_Click" />
        <asp:Button ID="btn_CancelarCreacion" runat="server" Text="Cancelar" OnClick="btn_CancelarCreacion_Click" />
        <asp:Button ID="btnOkCC" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCC" runat="server" Text="N" Style="display: none" />
    </asp:Panel>


    <asp:Button ID="btnDummy_ConfirmaCambioProveedor" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaCambioProveedor" runat="server" TargetControlID="btnDummy_ConfirmaCambioProveedor"
        PopupControlID="pnl_ConfirmaCambioProveedor" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCCP" CancelControlID="btnNoCCP">
        <Animations>
                    <OnShowing>
                        <FadeIn Duration=".9" Fps="30" />
                    </OnShowing>
                    <OnShown>
                        <FadeIn Duration=".9" Fps="30" />
                    </OnShown>
                    <OnHiding>
                        <FadeOut Duration=".9" Fps="30" />
                    </OnHiding>
                    <OnHidden>
                        <FadeOut Duration=".9" Fps="30" />
                    </OnHidden>
        </Animations>
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaCambioProveedor" CssClass="modalPopup" align="center" Style="display: none">
        <asp:Label ID="lbl_ConfirmaCambioProveedor" runat="server" Text="Cambiar el proveedor eliminará todos los artículos seleccionados. ¿Seguro de que desea cambiar el proveedor?"></asp:Label>
        <hr />
        <asp:Button ID="btn_ConfirmarCambioProveedor" runat="server" Text="Cambiar Proveedor" OnClick="btn_ConfirmarCambioProveedor_Click" />
        <asp:Button ID="btn_CancelarCambioProveedor" runat="server" Text="Cancelar" OnClick="btn_CancelarCambioProveedor_Click" />
        <asp:Button ID="btnOkCCP" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCCP" runat="server" Text="N" Style="display: none" />
    </asp:Panel>



    <asp:UpdatePanel ID="updPanel_ElaboracionSolicitud" runat="server">
        <ContentTemplate>

            <script type="text/javascript">
                // if you use jQuery, you can load them when dom is read.
                $(document).ready(function () {
                    var prm = Sys.WebForms.PageRequestManager.getInstance();
                    prm.add_initializeRequest(InitializeRequest);
                    prm.add_endRequest(EndRequest);

                    // Place here the first init of the autocomplete

                    IniciarAutocomplete_NA_Clave();
                    IniciarAutocomplete_NA_Descripcion();
                });

                function InitializeRequest(sender, args) {
                }

                function EndRequest(sender, args) {
                    // after update occur on UpdatePanel re-init the Autocomplete

                    IniciarAutocomplete_NA_Clave();
                    IniciarAutocomplete_NA_Descripcion();
                }
            </script>


            <asp:Panel ID="pnl_msjConfirm" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msjConfirm" runat="server" Text="¿Está seguro de re-calcular los registros? Re-calcular tomará en cuenta el gramaje y las veces a utilizar pre-existentes junto con el número de elementos y/o el número de elementos extra (según sea el caso) para realizar el cálculo. No podrá revertirse la acción una vez confirmada."></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirm" runat="server" Text="Recalcular" />
                <asp:Button ID="btn_CancelarConfirm" runat="server" Text="Cancelar" />
            </asp:Panel>
            <asp:Panel ID="pnl_msjConfirmMenu" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msjConfirmMenu" runat="server" Text="¿Está seguro de integrar este menú a la solicitud? Integrar el menú ingresará todos los artículos a la solicitud y no podrá ser revertido. En caso de querer sustituir un menú previo por otro, se eliminarán todos los artículos del anterior menú.<b>NOTA: Revisar artículos con cantidad 0.0</b>"></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirmMenu" runat="server" Text="Utilizar Menú" />
                <asp:Button ID="btn_CancelarConfirmMenu" runat="server" Text="Cancelar" />
            </asp:Panel>
            <asp:Panel ID="pnl_ConfirmaCreaOP" runat="server" CssClass="modalPopupGrande" align="center" Style="display: none">
                <asp:Label ID="lblConfirmCrearOper" runat="server" Text="¿Está seguro de crear un nuevo Operativo Emergente? Compruebe que el operativo emergente <b>NO esté contenido</b> en la lista de destinos <b>antes de crearlo</b>"></asp:Label>
                <hr />
                <asp:Label ID="OPNombre" runat="server">Nombre</asp:Label>
                <asp:RequiredFieldValidator ID="rfv_OPNombre" runat="server" ControlToValidate="txtOPNombre" ErrorMessage="*" ForeColor="Red" InitialValue="" ValidationGroup="CrearOP"></asp:RequiredFieldValidator>
                <asp:TextBox ID="txtOPNombre" runat="server"></asp:TextBox>
                <br />
                <asp:Label ID="OPElementos" runat="server">Elementos</asp:Label>
                <asp:RequiredFieldValidator ID="rfv_OPElementos" runat="server" ControlToValidate="txtOPElementos" ErrorMessage="*" ForeColor="Red" InitialValue="" ValidationGroup="CrearOP"></asp:RequiredFieldValidator>
                <asp:TextBox ID="txtOPElementos" runat="server"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="ftxte_OPElementos" runat="server" TargetControlID="txtOPElementos" ValidChars="1234567890"></ajaxToolkit:FilteredTextBoxExtender>
                <hr />
                <asp:Button ID="btn_CrearOP" runat="server" Text="Crear Operativo" OnClick="btn_CrearOP_Click" CausesValidation="true" ValidationGroup="CrearOP" />
                <asp:Button ID="btn_CrearOPYSolicitud" runat="server" Text="Crear Operativo y Generar Solicitud" OnClick="btn_CrearOPYSolicitud_Click" CausesValidation="true" ValidationGroup="CrearOP" />
                <asp:Button ID="btn_CancelaCrearOP" runat="server" Text="Cancelar" OnClick="btn_CancelaCrearOP_Click" CausesValidation="false" />
                <asp:Button ID="btnOkOP" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoOP" runat="server" Text="N" Style="display: none" />
            </asp:Panel>
            <asp:Panel ID="pnl_msjConfirmaEliminarArticulos" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="Label1" runat="server" Text="¿Está seguro de eliminar <b>todos</b> los artículos y <b>quitar</b> el menú? No podrá revertirse la operación"></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirmBorrarArts" runat="server" Text="Aceptar" />
                <asp:Button ID="btn_CancelBorrarArts" runat="server" Text="Cancelar" />
            </asp:Panel>
            <asp:Panel ID="pnl_msjConfirmaEliminarCatego" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="Label3" runat="server" Text="¿Está seguro de eliminar esta <b>categoria</b>?"></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirmBorrarCatego" runat="server" Text="Aceptar" />
                <asp:Button ID="btn_CancelBorrarCatego" runat="server" Text="Cancelar" />
            </asp:Panel>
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


            <asp:EntityDataSource ID="edsMasterDetails" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True"
                EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_art_details"
                Include="cat_licitacion,cat_licitacion.cat_gramaje,cat_gramaje,cat_licitacion.tipo_cat,cat_licitacion.medida,cat_licitacion.cat_proveedores"
                Where="it.id_solicitud == @id_solicitud AND (it.cat_licitacion.idtipocategoria== @idtipocategoria OR @idtipocategoria== 0) " OrderBy="it.cat_licitacion.descripcion ASC">
                <WhereParameters>
                    <asp:ControlParameter ControlID="hfId" DefaultValue="0" Name="id_solicitud" PropertyName="Value" Type="Int32" />
                    <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                </WhereParameters>
            </asp:EntityDataSource>

            <asp:Button ID="btnDummyAT" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmarAguaTortilla" runat="server" PopupControlID="pnlConfirmaAguaTortilla" TargetControlID="btnDummyAT"
                BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnlConfirmaAguaTortilla" runat="server" CssClass="modalPopupGrande" align="center" Style="display: none">
                <asp:UpdatePanel ID="upConfirmAT" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lbl_AccionTortilla" runat="server"></asp:Label>
                        <asp:HiddenField ID="hfAccionAT" runat="server" />
                        <hr />
                        <asp:Button ID="btnConfirmarAccionAT" runat="server" Text="Confirmar" OnClick="btnConfirmarAccionAT_Click" />
                        <asp:Button ID="btnCancelarAccionAT" runat="server" Text="Cancelar" OnClick="btnCancelarAccionAT_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>

            <%-- <asp:QueryExtender ID="qe_Articulos" runat="server" TargetControlID="edsMasterDetails">
                <asp:CustomExpression OnQuerying="Unnamed_Querying"></asp:CustomExpression>
            </asp:QueryExtender>--%>

            <%--<asp:EntityDataSource ID="edsMaster" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_articulos"></asp:EntityDataSource>--%>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <asp:HiddenField ID="hfdidTipoCat" runat="server" Value="0" />
            <table style="width: 100%;">
                <tr>
                    <td>
                        <span style="font-family: Flama; font-size: 22px; color: #003457;">
                            <asp:Label ID="txtMensaje" runat="server" Text=""></asp:Label>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Datos Principales
                            </legend>

                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 40%; vertical-align: top">
                                        <table style="width: 100%; height: auto">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label91" runat="server" Text="SELECCIONE EL TIPO DE DESTINO"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="DDLTiposEntidadCocina" runat="server" OnSelectedIndexChanged="DDLTiposEntidadCocina_SelectedIndexChanged" DataTextField="tipo" DataValueField="id" AutoPostBack="true">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <%--<asp:EntityDataSource ID="edsTiposEntidadesCocina" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" 
                                                        EnableFlattening="False" EntitySetName="tipo_delegacion" AutoGenerateWhereClause="false" Where="it.id == 7"></asp:EntityDataSource>--%>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label20" runat="server" Text="DESTINO"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="ddlDelegaciones" runat="server" AppendDataBoundItems="True" DataTextField="delegacion" DataValueField="iddelegacion" OnSelectedIndexChanged="ddlDelegaciones_SelectedIndexChanged" AutoPostBack="True">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Button ID="btnAddOperativo" runat="server" OnClick="btnAddOperativo_Click" Text="Añadir un nuevo Operativo Emergente" />
                                                    <ajaxToolkit:ConfirmButtonExtender ID="cbe_crearOperativo" runat="server"
                                                        TargetControlID="btnAddOperativo"
                                                        DisplayModalPopupID="mpe_msjConfirmCreaOP" />
                                                    <ajaxToolkit:ModalPopupExtender ID="mpe_msjConfirmCreaOP" runat="server" PopupControlID="pnl_ConfirmaCreaOP"
                                                        OkControlID="btnOkOP" CancelControlID="btnNoOP" TargetControlID="btnAddOperativo" BackgroundCssClass="modalBackground">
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
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label16" runat="server" Text="TIPO DE SOLICITUD"></asp:Label><br />
                                                    <asp:DropDownList ID="ddlTipoPedido" runat="server" AutoPostBack="true"
                                                        DataSourceID="edsTipoPedido" DataTextField="pedido" DataValueField="id" ValidationGroup="Maestro"
                                                        OnSelectedIndexChanged="ddlTipoPedido_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Label ID="lbIdSolAnterior" runat="server" Text="Folio a complementar" Visible="False"></asp:Label>
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlTipoPedido" InitialValue="0"
                                                        ErrorMessage="<br><div align=center><b>DEBES SELECCIONAR UNA OPCIÓN</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                                    <asp:EntityDataSource ID="edsTipoPedido" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                                        EnableFlattening="False" EntitySetName="tipo_pedido" Where="@MostrarAgua == 1 OR (@MostrarAgua == 0 && it.id != 20)">
                                                        <WhereParameters>
                                                            <asp:Parameter Name="MostrarAgua" Type="Int32" />
                                                        </WhereParameters>
                                                    </asp:EntityDataSource>

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 20%"></td>
                                    <td style="width: 40%">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label7" runat="server" Text="FOLIO"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:TextBox ID="txtFolio" runat="server" ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label8" runat="server" Text="FECHA CREACIÓN"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFecha" runat="server" Width="180px" ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <%-- <asp:Label ID="Label1" runat="server" Text="FECHA GUARDADO"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaGuardado" runat="server" Width="180px" ReadOnly="True"></asp:TextBox>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="right">
                                                        <asp:Label ID="lblNElem" runat="server" Text="NO. ELEMENTOS"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtNoElementos" runat="server" Width="51px" Height="22px" OnTextChanged="txtNoElementos_TextChanged" AutoPostBack="true" onblur="checkTextField(this);">0</asp:TextBox>
                                                        <%--<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ControlToValidate="txtNoElementos" ValidationExpression="^([\d]{0,10})$" ErrorMessage="<br><div align=center><b>SOLO NÚMEROS</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />--%>
                                                        <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexNoElementos" runat="server" TargetControlID="txtNoElementos" ValidChars="1234567890"></ajaxToolkit:FilteredTextBoxExtender>

                                                        <br />
                                                        <asp:Label ID="lblNElemCompl" runat="server" Text="NO. ELEMENTOS EXTRA"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtComplementoElem" runat="server" Width="51px" Height="22px" OnTextChanged="txtComplementoElem_TextChanged" AutoPostBack="true" onblur="checkTextField(this);">0</asp:TextBox>
                                                        <%--<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="txtComplementoElem" ValidationExpression="^([\d]{0,10})$" ErrorMessage="<br><div align=center><b>SOLO NÚMEROS</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />--%>
                                                        <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexNoElementosExtra" runat="server" TargetControlID="txtComplementoElem" ValidChars="1234567890"></ajaxToolkit:FilteredTextBoxExtender>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Agregar Artículos
                            </legend>
                            <script type="text/javascript">

                                function IniciarAutocomplete_NA_Clave() {
                                    $(document).ready(function () {
                                        $("[id*='txtClaveArticulo']").autocomplete({
                                            source: function (request, response) {
                                                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                                //var idAcuerdo = '< %=HttpContext.Current.Session["idAcuerdoSol"].ToString()%>';
                                                $.ajax({
                                                    url: "SolicitudDeViveres.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
                                                    //data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "CLAVE" + "','idAcuerdo':'" + idAcuerdo + "'}",
                                                    data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "CLAVE" + "'}",
                                                    dataFilter: function (data) { return data; },
                                                    contentType: "application/json; charset=utf-8",
                                                    success: function (data) {
                                                        response($.map(data.d,
                                                            function (item) {
                                                                return { label: item.txt, value: item.clv, clave: item.clv, id: item.id, descrip: item.des, conctext: item.txt, um: item.um, inv: item.ninv, gramaje: item.gr };
                                                            }))
                                                    },
                                                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                                                        alert("Alerta:" + textStatus + " : " + errorThrown);
                                                    }
                                                });
                                            },
                                            select: function (e, i) {
                                                $("[id*='txtDescripcionArticulo']:text").val(i.item.descrip);
                                                $("[id*='txt_UMArticulo']:text").val(i.item.um);
                                                //$("[id*='lblEnInventario']").text(i.item.inv);
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
                                                $("[id*='txtCantAPedir']:text").val("");
                                                $("[id*='txtObservacion']:text").val("");
                                            },
                                            minLength: 2
                                        });
                                    });
                                }

                                function IniciarAutocomplete_NA_Descripcion() {
                                    $(document).ready(function () {
                                        $("[id*='txtDescripcionArticulo']").autocomplete({
                                            source: function (request, response) {
                                                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                                //var idAcuerdo = '< %=HttpContext.Current.Session["idAcuerdoSol"].ToString()%>';
                                                $.ajax({
                                                    url: "SolicitudDeViveres.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
                                                    //data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "DESCRIPCION" + "','idAcuerdo':'" + idAcuerdo + "'}",
                                                    data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "DESCRIPCION" + "'}",
                                                    dataFilter: function (data) { return data; },
                                                    contentType: "application/json; charset=utf-8",
                                                    success: function (data) {
                                                        response($.map(data.d,
                                                            function (item) {
                                                                return { label: item.txt, value: item.des, clave: item.clv, id: item.id, descrip: item.des, um: item.um, inv: item.ninv, gramaje: item.gr };
                                                            }))
                                                    },
                                                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                                                        alert("Alerta:" + textStatus + " : " + errorThrown);
                                                    }
                                                });
                                            },
                                            select: function (e, i) {
                                                $("[id*='txtClaveArticulo']:text").val(i.item.clave);
                                                $("[id*='txt_UMArticulo']:text").val(i.item.um);
                                                //$("[id*='lblEnInventario']").text(i.item.inv);
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
                                                $("[id*='txtCantAPedir']:text").val("");
                                                $("[id*='txtObservacion']:text").val("");
                                            },
                                            minLength: 2
                                        });
                                    });
                                }
                            </script>

                            <asp:Label ID="lblActualizarRegistros" runat="server">ACTUALIZAR CANTIDADES DE ARTÍCULOS</asp:Label>
                            <asp:ImageButton ID="imgbtnActualizarTabla" runat="server" CausesValidation="false" Text="Recalcular Registros" ToolTip="Recalcular Registros" OnClick="imgbtnActualizarTabla_Click" ImageUrl="~/Images/Iconos/Actualizar.png"></asp:ImageButton>
                            <ajaxToolkit:ConfirmButtonExtender ID="cbe_recalcular" runat="server"
                                TargetControlID="imgbtnActualizarTabla"
                                DisplayModalPopupID="mpe_msjConfirmRecalcular" />
                            <ajaxToolkit:ModalPopupExtender ID="mpe_msjConfirmRecalcular" runat="server" PopupControlID="pnl_msjConfirm" OkControlID="btn_OkConfirm" CancelControlID="btn_CancelarConfirm" TargetControlID="imgbtnActualizarTabla" BackgroundCssClass="modalBackground">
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
                            <hr />
                            <div id="divArticulos" runat="server">
                                <table style="width: 100%; text-align: center;">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblMenuMostrar" runat="server" Text="MOSTRAR MENÚS" />
                                            <asp:CheckBox ID="check_Menu" runat="server" OnCheckedChanged="check_Menu_CheckedChanged" AutoPostBack="true" />
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddl_Menu" runat="server" DataSourceID="eds_Menu" DataTextField="descripcion" DataValueField="idMenu"
                                                AutoPostBack="true">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_Menu" runat="server" ControlToValidate="ddl_Menu" Display="Dynamic" EnableClientScript="True"
                                                InitialValue="0" ErrorMessage="Seleccinar un menú" ForeColor="Red" ValidationGroup="agregarMenu" Text="*" />
                                            <%--<asp:EntityDataSource ID="eds_Menu" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" 
                                            EnableFlattening="False" EntitySetName="cat_menu" OrderBy="it.descripcion">
                                        </asp:EntityDataSource>--%>
                                            <asp:EntityDataSource ID="eds_Menu" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                                EnableFlattening="False" EntitySetName="cat_menu" OrderBy="it.descripcion" Where="it.idAcuerdo = @idAcuerdo">
                                                <WhereParameters>
                                                    <asp:SessionParameter SessionField="idAcuerdoSol" DefaultValue="0" Type="Int32" Name="idAcuerdo" Direction="InputOutput" />
                                                </WhereParameters>
                                            </asp:EntityDataSource>

                                        </td>
                                        <td>
                                            <asp:ImageButton ID="imgBtnAsignarMenu" runat="server" ImageUrl="~/Images/Iconos/AsignarTodos.png" AlternateText="Utilizar Menú"
                                                ToolTip="Utilizar Menú" OnClick="imgBtnAsignarMenu_Click" />
                                            <%--  <asp:ImageButton ID="imgBtnAsignarMenu" runat="server" ImageUrl="~/Images/Iconos/AsignarTodos.png" AlternateText="Utilizar Menú"
                                                ToolTip="Utilizar Menú" OnClick="imgBtnAsignarMenu_Click" CausesValidation="true" ValidationGroup="agregarMenu" />--%>

                                            <ajaxToolkit:ConfirmButtonExtender ID="cfbe_AsignaMenu" runat="server"
                                                TargetControlID="imgBtnAsignarMenu"
                                                DisplayModalPopupID="mpe_AsignarMenu" />
                                            <ajaxToolkit:ModalPopupExtender ID="mpe_AsignarMenu" runat="server" PopupControlID="pnl_msjConfirmMenu" OkControlID="btn_OkConfirmMenu" CancelControlID="btn_CancelarConfirmMenu" TargetControlID="imgBtnAsignarMenu" BackgroundCssClass="modalBackground">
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
                                        </td>
                                        <td>
                                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="agregarMenu" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:"
                                                ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                        </td>
                                        <td>
                                            <%-- <asp:ImageButton ID="imgBtnBorrarMenu" runat="server" ImageUrl="~/Images/Iconos/Cancelar.png" AlternateText="Borrar todo el menú"
                                            ToolTip="Borrar todo el menú" OnClick="imgBtnBorrarMenu_Click" CausesValidation="true" ValidationGroup="agregarMenu"/>
                                        <br />
                                        <asp:Label ID="lblBorrarMenu" runat="server" Text="BORRAR MENÚ"></asp:Label>--%>
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="imgBtnBorrarArticulos" runat="server" ImageUrl="~/Images/Iconos/Eliminar.png" AlternateText="Borrar todos los artículos"
                                                ToolTip="Borrar todos los artículos" OnClick="imgBtnBorrarArticulos_Click" Height="40px" />
                                            <br />
                                            <asp:Label ID="lblBorrarArticulos" runat="server" Text="BORRAR ARTÍCULOS Y QUITAR EL MENÚ"></asp:Label>


                                            <ajaxToolkit:ConfirmButtonExtender ID="cbe_borrarArticulos" runat="server"
                                                TargetControlID="imgBtnBorrarArticulos"
                                                DisplayModalPopupID="mpe_BorrarArticulos" />
                                            <ajaxToolkit:ModalPopupExtender ID="mpe_BorrarArticulos" runat="server" PopupControlID="pnl_msjConfirmaEliminarArticulos" OkControlID="btn_OkConfirmBorrarArts" CancelControlID="btn_CancelBorrarArts" TargetControlID="imgBtnBorrarArticulos" BackgroundCssClass="modalBackground">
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

                                            <ajaxToolkit:ConfirmButtonExtender ID="cbe_borrarCatego" runat="server"
                                                TargetControlID="btnborrarcatego"
                                                DisplayModalPopupID="mpe_BorrarCatego" />
                                            <ajaxToolkit:ModalPopupExtender ID="mpe_BorrarCatego" runat="server" PopupControlID="pnl_msjConfirmaEliminarCatego" OkControlID="btn_OkConfirmBorrarCatego" CancelControlID="btn_CancelBorrarCatego" TargetControlID="btnborrarcatego" BackgroundCssClass="modalBackground">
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
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: center; width: 10%;">CONCEPTO</td>
                                        <td style="text-align: center; width: 20%;">
                                            <asp:DropDownList ID="ddlTipoCat" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="edsTipoCat2"
                                                DataTextField="tipocategoria" DataValueField="idtipocategoria"
                                                OnSelectedIndexChanged="ddlTipoCat_SelectedIndexChanged">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:EntityDataSource ID="edsTipoCat2" Where="it.idtipocategoria != 5" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
                                            </asp:EntityDataSource>
                                        </td>
                                        <td style="text-align: center; width: 20%;">
                                            <asp:Button ID="btnborrarcatego" runat="server" Text="Eliminar Categoria" Enabled="false" OnClick="btnborrarcatego_Click" />
                                        </td>
                                        <td style="width: 5%;"></td>
                                        <td style="width: 35%;">
                                            <asp:ValidationSummary ID="valSumObservacionesArticulo" runat="server" ValidationGroup="nuevoArticulo" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:"
                                                ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                        </td>
                                        <td style="width: 15%;"></td>
                                        <td></td>
                                    </tr>
                                </table>
                                <asp:HiddenField ID="hidArtf" runat="server" />
                                <asp:UpdatePanel ID="upArticulos" runat="server">
                                    <ContentTemplate>
                                        <asp:EntityDataSource ID="edsLicitacion" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities"
                                            DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="" Include="medida,tipo_cat" Select="" Where="" OrderBy="it.descripcion ASC">
                                            <WhereParameters>
                                                <asp:SessionParameter SessionField="ProdActivo" DefaultValue="True" Type="Boolean" Name="activo" Direction="InputOutput" />
                                                <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td colspan="8"></td>
                                            </tr>
                                            <tr>
                                                <td style="width: 10%; text-align: center;">CLAVE
                                                <asp:RequiredFieldValidator ID="rfv_claveArt" runat="server" ControlToValidate="txtClaveArticulo" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="Clave" ForeColor="Red" ValidationGroup="nuevoArticulo" Text="*" />
                                                </td>
                                                <td style="width: 25%; text-align: center;">DESCRIPCIÓN
                                                <asp:RequiredFieldValidator ID="rfv_DescripArt" runat="server" ControlToValidate="txtDescripcionArticulo" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="Descripción" ForeColor="DarkRed" ValidationGroup="nuevoArticulo" Text="*" />
                                                </td>
                                                <td style="width: 10%; text-align: center;">U.M.</td>
                                                <td style="width: 10%; text-align: center;">GRAMAJE</td>
                                                <td style="width: 10%; text-align: center;">V.U.
                                                <asp:RequiredFieldValidator ID="rfv_VU" runat="server" ControlToValidate="txtVU" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="Veces a Utilizar" ForeColor="DarkRed" ValidationGroup="nuevoArticulo" Text="*" />
                                                </td>
                                                <td style="width: 10%; text-align: center;">CANTIDAD
                                                <asp:RequiredFieldValidator ID="rfv_Cantidad" runat="server" ControlToValidate="txtCantAPedir" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="Cantidad" ForeColor="DarkRed" ValidationGroup="nuevoArticulo" Text="*" />
                                                </td>
                                                <td style="width: 20%; text-align: center;">OBSERVACIONES</td>
                                                <td style="width: 5%; text-align: center;" rowspan="2">
                                                    <asp:ImageButton ID="imbtn_Agregar" runat="server" CausesValidation="True" Text="Agregar artículo" ToolTip="Agregar Artículo" OnClick="imbtn_Agregar_Click"
                                                        ValidationGroup="nuevoArticulo" ImageUrl="~/Images/Iconos/Agregar.png"></asp:ImageButton>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txtClaveArticulo" runat="server"></asp:TextBox>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txtDescripcionArticulo" runat="server"></asp:TextBox>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txt_UMArticulo" runat="server" Enabled="false"></asp:TextBox>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txt_GramajeArticulo" runat="server" Enabled="false"></asp:TextBox>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txtVU" runat="server" OnTextChanged="txtVU_TextChanged" Text='<%# Bind("uv") %>' Width="50" AutoPostBack="True" />
                                                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtVU" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txtCantAPedir" runat="server" Text='<%# Bind("cantidad") %>' Width="100" Enabled="true" />
                                                    <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexCantidad" runat="server" TargetControlID="txtCantAPedir" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("observacion") %>' />
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <%--<asp:FormView Width="100%" ID="fvAgregarArticulo" runat="server" DataKeyNames="idarticulo" DataSourceID="edsMasterDetails" DefaultMode="Insert"
                                    OnItemInserted="fvAgregarArticulo_ItemInserted"
                                    OnItemInserting="fvAgregarArticulo_ItemInserting"
                                    OnDataBound="fvAgregarArticulo_DataBound">
                                    <InsertItemTemplate>
                                        
                                    </InsertItemTemplate>
                                </asp:FormView>--%>
                            </div>
                            <div id="divTortillaYAgua" runat="server">
                                <table style="width: 100%; text-align: center;">
                                    <tr>
                                        <td style="text-align: center; width: 10%;">CONCEPTO</td>
                                        <td style="text-align: center; width: 20%; background-color: #CCCCCC;">ABARROTES</td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: center; width: 20%;">DESCRIPCIÓN<br />
                                            <asp:DropDownList ID="ddlArticuloTA" runat="server" DataSourceID="edsArticulosTA" DataTextField="descripcion" DataValueField="idarticulo"
                                                OnSelectedIndexChanged="ddlArticuloTA_SelectedIndexChanged" OnDataBound="ddlArticuloTA_DataBound" AutoPostBack="true">
                                            </asp:DropDownList>
                                            <asp:EntityDataSource runat="server" ID="edsArticulosTA" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                                EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="cat_licitacion"
                                                Select="it.[idarticulo], it.[descripcion], it.[idAcuerdo], it.[idtipocategoria]"
                                                Where="it.idarticulo == @idAgua || it.idarticulo == @idTortilla">
                                                <WhereParameters>
                                                    <asp:Parameter Name="idAgua" Type="Int32" />
                                                    <asp:Parameter Name="idTortilla" Type="Int32" />
                                                </WhereParameters>
                                            </asp:EntityDataSource>
                                        </td>
                                        <td style="text-align: center; width: 20%;">U.M.<br />
                                            <asp:Label ID="lblArticuloUMTA" runat="server" Style="background-color: #CCCCCC;"></asp:Label>
                                        </td>
                                        <td style="text-align: center; width: 20%;">CANTIDAD<br />
                                            <asp:TextBox ID="txtCantidadTA" runat="server"></asp:TextBox></td>
                                        <td style="text-align: center; width: 20%;">OBSERVACIÓN<br />
                                            <asp:TextBox ID="txtObservacionTA" runat="server"></asp:TextBox></td>
                                        <td style="text-align: center; width: 10%;">
                                            <asp:ImageButton ID="imbtn_AgregarConceptoAT" runat="server" CausesValidation="True" Text="Agregar artículo" ToolTip="Agregar Artículo"
                                                OnClick="imbtn_AgregarConceptoAT_Click" ImageUrl="~/Images/Iconos/Agregar.png"></asp:ImageButton>
                                        </td>

                                    </tr>
                                </table>
                            </div>

                            <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                PageSize="15"
                                OnRowDeleting="GVArticulos_RowDeleting"
                                OnRowDataBound="GVArticulos_RowDataBound"
                                OnRowCommand="GVArticulos_RowCommand"
                                OnRowCreated="GVArticulos_RowCreated"
                                OnRowUpdating="GVArticulos_RowUpdating"
                                OnRowUpdated="GVArticulos_RowUpdated"
                                OnPageIndexChanged="GVArticulos_PageIndexChanged">
                                <EmptyDataTemplate>
                                    <table id="tNoRegistros" runat="server" style="width: 100%;">
                                        <tr>
                                            <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay artículos o datos, puede que la solicitud no tenga o esté visualizando un concepto en específico</td>
                                        </tr>
                                    </table>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (GVArticulos.PageSize * GVArticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CLAVE" SortExpression="cat_licitacion.CLAVE">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" : Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" :Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                            <%--<asp:DropDownList ID="ddlDescripcion" runat="server">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>--%>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unidad de Medida" SortExpression="cat_licitacion.medida.unidad_medida">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GRAMAJE" SortExpression="cat_gramaje.gramajes">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="V.U." SortExpression="uv">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtUVEdit" runat="server" Text='<%# Bind("uv") %>' OnTextChanged="txtUVEdit_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtUVEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label  ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>' onmouseout="BalloonPopupControlBehavior.hidePopup();"></asp:Label>--%>
                                            <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtCantidadEdit" runat="server" Text='<%# Bind("cantidad") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="txtCantidadEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>--%>
                                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")%>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observación" SortExpression="observacion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtObservEdit" runat="server" Text='<%# Bind("observacion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="LinkButton2" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Artículo Seleccionado" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                            <asp:ImageButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="EliminarFila" Text="Eliminar" ToolTip="Eliminar Artículo Seleccionado" ImageUrl="~/Images/Iconos/Eliminar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="false" Text="Actualizar" ToolTip="Actualizar Artículo Seleccionado" OnClick="imgbtnActualizar_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                            <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelar_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        </EditItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="ClassRenglonResultados"></RowStyle>
                                <PagerStyle HorizontalAlign="Center" />
                                <PagerSettings Position="TopAndBottom" />
                                <PagerTemplate>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 25%;"></td>
                                            <td style="width: 30%;">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:ImageButton ToolTip="Primera Página" CommandName="Page" CommandArgument="First" runat="server" ID="imgBtnPrimera" ImageUrl="~/Images/Iconos/Paginacion/Primero.png" />
                                                        </td>

                                                        <td>
                                                            <asp:ImageButton ToolTip="Página Anterior" CommandName="Page" CommandArgument="Prev" runat="server" ID="imgBtnAnterior" ImageUrl="~/Images/Iconos/Paginacion/Anterior.png" />
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ToolTip="Ir A..." ID="ddlSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSelector_SelectedIndexChanged" Width="50px">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ToolTip="Página Siguiente" CommandName="Page" CommandArgument="Next" runat="server" ID="imgBtnSiguiente" ImageUrl="~/Images/Iconos/Paginacion/Siguiente.png" />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ToolTip="Última Página" CommandName="Page" CommandArgument="Last" runat="server" ID="imgBtnUltima" ImageUrl="~/Images/Iconos/Paginacion/Ultimo.png" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="width: 20%; text-align: left;">
                                                <asp:Label ID="lblPagActual" CssClass="labelBold" Text="Pagina:" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 25%;"></td>
                                        </tr>
                                    </table>
                                </PagerTemplate>
                            </asp:GridView>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Datos Complementarios
                            </legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="3" style="text-align: center;"></td>
                                    <td colspan="2" style="text-align: center;">
                                        <asp:ValidationSummary ID="valSumObservSolicitud" runat="server" ValidationGroup="Maestro" DisplayMode="BulletList"
                                            HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" EnableClientScript="true" />
                                    </td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:Label ID="Label15" runat="server" Text="JUSTIFICACIÓN"></asp:Label></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:TextBox ID="txtBoxJustificacionPedido" runat="server" Height="85px" TextMode="MultiLine"></asp:TextBox></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="Label5" runat="server" Text="PERIODO DE CONSUMO"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblDiaInicio" runat="server" Text="DEL"></asp:Label>
                                        <asp:RequiredFieldValidator ID="reqFieldDiaInicio" runat="server"
                                            ControlToValidate="txtDiaInicio" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="Día Inicio del Periodo de Consumo" ForeColor="DarkRed" ValidationGroup="Maestro" Text="*" />
                                        <asp:TextBox ID="txtDiaInicio" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="calExtDiaInicio" runat="server" TargetControlID="txtDiaInicio" PopupButtonID="txtDiaInicio">
                                        </ajaxToolkit:CalendarExtender>
                                    </td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblDiaFin" runat="server" Text="AL"></asp:Label>
                                        <asp:RequiredFieldValidator ID="reqFieldDiaFin" runat="server"
                                            ControlToValidate="txtDiaFin" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="Día Final del Periodo de Consumo" ForeColor="DarkRed" ValidationGroup="Maestro" Text="*" />
                                        <asp:TextBox ID="txtDiaFin" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="calExtDiaFin" runat="server" TargetControlID="txtDiaFin" PopupButtonID="txtDiaFin">
                                        </ajaxToolkit:CalendarExtender>
                                        <br />
                                        <asp:CompareValidator ID="CVFechaFin" runat="server" Display="Dynamic" ControlToValidate="txtDiaFin" ControlToCompare="txtDiaInicio" Operator="GreaterThanEqual"
                                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="La fecha final debe ser mayor o igual a la inicial"
                                            ValidationGroup="Maestro" />
                                    </td>
                                    <td style="width: 15%;">DÍA A SURTIR
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                            ControlToValidate="txtDiaSurtir" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="Día a surtir" ForeColor="DarkRed" ValidationGroup="Maestro" Text="*" />
                                    </td>
                                    <td style="width: 20%;">
                                        <asp:TextBox ID="txtDiaSurtir" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDiaSurtir" PopupButtonID="txtDiaSurtir">
                                        </ajaxToolkit:CalendarExtender>
                                        <br />
                                        <asp:CompareValidator ID="cv_FechaConsumo" runat="server" Display="Dynamic" ControlToValidate="txtDiaSurtir" ControlToCompare="txtDiaInicio" Operator="LessThanEqual"
                                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="La fecha a surtir debe ser menor o igual al periodo de consumo" ValidationGroup="Maestro" />
                                    </td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5">
                                        <%--<asp:Label ID="lblLugarSolicitud" runat="server" Text="LUGAR DE ENTREGA"></asp:Label>
                                        <asp:TextBox ID="txtLugarSolicitud" runat="server" Width="300px" ></asp:TextBox>--%>
                                    </td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:Label ID="Label2" runat="server" Text="DOMICILIO PARA SURTIR"></asp:Label></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:TextBox ID="txtDomicilio" runat="server" Height="85px" TextMode="MultiLine"></asp:TextBox></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                            </table>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Firmas
                            </legend>
                            <table style="width: 100%;">
                                <tr style="text-align: center;">
                                    <td id="celdaSolicita" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">SOLICITA
                                <br />
                                        <asp:TextBox ID="txtPuestoSolicita" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtPuestoSolicita" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Solicitante-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <%-- <asp:RequiredFieldValidator ID="rfv_puestoSolicita" runat="server" ControlToValidate="txtPuestoSolicita" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Puesto del Solicitante" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                    </td>
                                    <td id="celdaRevisa" runat="server" style="width: 34%; text-align: center; padding-left: 2%; padding-right: 2%;">VALIDA
                                <br />
                                        <asp:TextBox ID="txtPuestoValida" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtPuestoValida" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Validador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <%--<asp:RequiredFieldValidator ID="rfv_puestoValida" runat="server" ControlToValidate="txtPuestoValida" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Puesto del Validador" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                    </td>

                                </tr>
                                <tr style="text-align: center;">
                                    <td id="celdaSolicitaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtSolicita" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <%-- <asp:RequiredFieldValidator ID="rfv_Solicita" runat="server" ControlToValidate="txtSolicita" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Nombre del Solicitante" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_nomSol" runat="server" TargetControlID="txtSolicita" WatermarkCssClass="marcaAgua" WatermarkText="-Nombre del Solicitante-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaRevisaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtValida" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <%-- <asp:RequiredFieldValidator ID="rfv_valida" runat="server" ControlToValidate="txtValida" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Nombre del Validador" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtValida" WatermarkCssClass="marcaAgua" WatermarkText="-Nombre del Validador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>

                                </tr>
                                <tr>
                                    <td id="celdaVoBo" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">VO.BO.
                                <br />
                                        <asp:TextBox ID="txtPuestoVoBo" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtPuestoVoBo" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Vo.Bo.-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <%--  <asp:RequiredFieldValidator ID="rfv_PuestoBoVo" runat="server" ControlToValidate="txtPuestoVoBo" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Puesto del Vo.Bo." ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                    </td>
                                    <td id="celdaAutoriza" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">AUTORIZA
                                <br />
                                        <asp:TextBox ID="txtPuestoAutoriza" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtPuestoAutoriza" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Autorizador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <%--  <asp:RequiredFieldValidator ID="rfv_PuestoAutoriza" runat="server" ControlToValidate="txtPuestoAutoriza" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Puesto del autorizador" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                    </td>

                                </tr>
                                <tr>
                                    <td id="celdaVoBoTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtVoBo" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="rfv_VoBo" runat="server" ControlToValidate="txtVoBo" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Nombre de la persona con Vo.Bo." Text="*"
                                            ForeColor="DarkRed" ValidationGroup="Maestro" />--%>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtVoBo" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre de la persona con el Vo.Bo.-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaAutorizaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtAutoriza" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <%-- <asp:RequiredFieldValidator ID="rfv_autoriza" runat="server" ControlToValidate="txtAutoriza" Display="Dynamic" EnableClientScript="True"
                                            ErrorMessage="Nombre de quien Autoriza" ForeColor="DarkRed" Text="*"
                                            ValidationGroup="Maestro" />--%>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtAutoriza" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre del Autorizador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend>Datos Internos</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDI_Elaboro" runat="server" Text="ELABORÓ:" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_Elaboro" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDI_RevisadoAbastecimientos" runat="server" Text="REVISÓ DE ABASTECIMIENTOS:" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoAbastecimientos" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDI_RevisadoInterno" runat="server" Text="REVISÓ DE FORMA INTERNA:" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoInterno" runat="server" Enabled="false"></asp:TextBox>
                                    </td>

                                    <td>
                                        <asp:Label ID="lblDI_RevisadoAlmacen" runat="server" Text="REVISÓ DE SERV. DE ALIMENTACIÓN:" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoAlmacen" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div style="align-content: center">
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 40%;"></td>
                                    <td style="width: 10%; text-align: center;">
                                        <asp:Button ID="btnGuardarEditado" runat="server" Text="GUARDAR" OnClick="btnGuardarEditado_Click" CausesValidation="false" />
                                    </td>
                                    <td style="width: 10%; text-align: center;">
                                        <asp:Button ID="btnFinalizar" runat="server" Text="GUARDAR Y FINALIZAR" OnClick="btnFinalizar_Click" ValidationGroup="Maestro" CausesValidation="true" />
                                        <%--<ajaxToolkit:ConfirmButtonExtender ID="btnFinalizar_ConfirmButtonExtender" runat="server" ConfirmText="¿Esta seguro?" Enabled="True" TargetControlID="btnFinalizar">
                                        </ajaxToolkit:ConfirmButtonExtender>--%>
                                    </td>
                                    <td style="width: 40%;"></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td colspan="2" style="text-align: center;">
                                        <asp:Button ID="btnLimpiar" runat="server" Text="IR A BANDEJA DE SOLICITUDES" OnClick="btnLimpiar_Click" CausesValidation="False" />
                                    </td>
                                    <td style="text-align: center;"></td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>


            <!-- Panel de control para la revisión de Abastecimientos -->
            <asp:Panel runat="server" ID="pnlControlesObservaciones" CssClass="controlesRevisionHorizontalMediano" aling="center">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 95%;">
                            <table style="text-align: center; width: 100%;" id="tablaControles" runat="server">
                                <tr>
                                    <td>
                                        <fieldset>
                                            <legend>OBSERVACIONES</legend>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAlim" runat="server" CausesValidation="false" Text="[Observaciones Alimentos]" ToolTip="Observaciones de Alimentos"
                                                            OnClick="imgbtn_MostrarObservAlim_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        <br />
                                                        <asp:Label ID="lblCAPTURISTA" runat="server" Text="CAPTURISTA" />

                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAbast" runat="server" CausesValidation="false" Text="[Observaciones Abastecimientos]" ToolTip="Observaciones de Abastecimientos"
                                                            OnClick="imgbtn_MostrarObservAbast_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        <br />
                                                        <asp:Label ID="lblABASTECIMIENTOS" runat="server" Text="ABASTECIMIENTOS" />

                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAlmacen" runat="server" CausesValidation="false" Text="[Observaciones Almacen]" ToolTip="Mostrar cuadro de observaciones de Serv. de Alimentación"
                                                            OnClick="imgbtn_MostrarObservAlmacen_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        <br />
                                                        <asp:Label ID="lblALMACEN" runat="server" Text="SERV. DE ALIMENTACIÓN" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="vertical-align: top; width: 5%;">
                            <asp:ImageButton ID="imgBtn_Minimizar" runat="server" CausesValidation="false" AlternateText="[Minimizar]" ToolTip="Minimizar ventana de control"
                                OnClick="imgbtn_Minimizar_Click" ImageUrl="~/Images/Iconos/menos.png" Height="20" Width="20" />
                            <asp:ImageButton ID="imgBtn_Maximizar" runat="server" CausesValidation="false" AlternateText="[Maximizar]" ToolTip="Maximizar ventana de control"
                                OnClick="imgBtn_Maximizar_Click" ImageUrl="~/Images/Iconos/agregar.png" Height="20" Width="20" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_RevisarSolicitud" runat="server" TargetControlID="pnlControlesObservaciones"
                HorizontalSide="Center" VerticalSide="Top" HorizontalOffset="0" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>
            <!-- Panel de explicación de Capturista -->
            <asp:Panel runat="server" ID="pnl_ObservacionesAlimentos" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservAlim" runat="server" Text="Observaciones del Capturista"></asp:Label>
                <asp:TextBox ID="txtObservAlim" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="true"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;">
                            <asp:Button ID="btnGuardarObservAlim" runat="server" Text="Guardar" OnClick="btnGuardarObservAlim_Click" />
                        </td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgbtn_CancelarObservAlim" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de observaciones"
                                OnClick="imgbtn_CancelarObservAlim_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservAlim" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_ObservAlim" runat="server" TargetControlID="pnl_ObservacionesAlimentos"
                HorizontalSide="Left" VerticalSide="Bottom" HorizontalOffset="200" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>


            <!-- Panel de observación de Abastecimientos -->
            <asp:Panel runat="server" ID="pnl_ObservacionesRevision" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservRev" runat="server" Text="Observaciones del Revisor de Abastecimientos"></asp:Label>
                <asp:TextBox ID="txtObservRev" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;"></td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgBtn_CancelarObservRev" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de revisión"
                                OnClick="imgBtn_CancelarObservRev_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservRev" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="av_ObservRev" runat="server" TargetControlID="pnl_ObservacionesRevision"
                HorizontalSide="Center" VerticalSide="Bottom" HorizontalOffset="0" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>

            <!-- Panel de verificación de Almacén -->
            <asp:Panel runat="server" ID="pnl_ObservacionesAlmacen" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservAlmacen" runat="server" Text="Observaciones del Revisor de Serv. de Alimentación"></asp:Label>
                <asp:TextBox ID="txtObservAlmacen" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;"></td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgbtn_CerrarVentanaObservAlmacen" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de observaciones"
                                OnClick="imgbtn_CerrarVentanaObservAlmacen_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservAlmacen" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_ObservAlmacen" runat="server" TargetControlID="pnl_ObservacionesAlmacen"
                HorizontalSide="Right" VerticalSide="Bottom" HorizontalOffset="200" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>


            <%--<!-- Panel de control para la revisión de Abastecimientos -->
            <asp:Panel runat="server" ID="pnlControlesRevision" CssClass="controlesRevision" aling="center">
                <table style="text-align: center; width: 100%;">
                    <tr>
                        <td>
                            <asp:ImageButton ID="imgbtn_RevisarSolicitud" runat="server" CausesValidation="false" Text="[Revisar]" ToolTip="Revisar la Solicitud"
                                OnClick="imgbtn_RevisarSolicitud_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:ImageButton ID="imgbtn_MostrarObservAbast" runat="server" CausesValidation="false" Text="[Observaciones Abastecimientos]" ToolTip="Observaciones de Abastecimientos"
                                OnClick="imgbtn_MostrarObservAbast_Click" ImageUrl="~/Images/Iconos/Solicitud.png" Height="50" Width="50"></asp:ImageButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:ImageButton ID="imgbtn_MostrarObservAlim" runat="server" CausesValidation="false" Text="[Observaciones Alimentos]" ToolTip="Observaciones de Alimentos"
                                OnClick="imgbtn_MostrarObservAlim_Click" ImageUrl="~/Images/Iconos/Solicitud.png" Height="50" Width="50"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_RevisarSolicitud" runat="server" TargetControlID="pnlControlesRevision"
                HorizontalSide="Right" VerticalSide="Middle" HorizontalOffset="20" VerticalOffset="100" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>

            <!-- Panel de observación de Abastecimientos -->
            <asp:Panel runat="server" ID="pnl_ObservacionesRevision" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservRev" runat="server" Text="Observaciones de la revisión de Abastecimientos"></asp:Label>
                <asp:TextBox ID="txtObservRev" runat="server" Height="90px" Width="300px" TextMode="MultiLine" OnTextChanged="txtObservRev_TextChanged"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;">
                            <asp:Button ID="btnGuardarObservRev" runat="server" Text="Guardar" OnClick="btnGuardarObservRev_Click" />
                        </td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgBtn_CancelarObservRev" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de revisión"
                                OnClick="imgBtn_CancelarObservRev_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservRev" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="av_ObservRev" runat="server" TargetControlID="pnl_ObservacionesRevision"
                HorizontalSide="Right" VerticalSide="Bottom" HorizontalOffset="30" VerticalOffset="280" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>

            <!-- Panel de explicación de Alimentos -->
            <asp:Panel runat="server" ID="pnl_ObservacionesAlimentos" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservAlim" runat="server" Text="Observaciones del Capturista"></asp:Label>
                <asp:TextBox ID="txtObservAlim" runat="server" Height="90px" Width="300px" TextMode="MultiLine" OnTextChanged="txtObservAlim_TextChanged"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;">
                            <asp:Button ID="btnGuardarObservAlim" runat="server" Text="Guardar" OnClick="btnGuardarObservAlim_Click" />
                        </td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgbtn_CancelarObservAlim" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de observaciones"
                                OnClick="imgbtn_CancelarObservAlim_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr> 
                </table>
                <asp:Label ID="lblMsjObservAlim" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_ObservAlim" runat="server" TargetControlID="pnl_ObservacionesAlimentos"
                HorizontalSide="Right" VerticalSide="Bottom" HorizontalOffset="30" VerticalOffset="30" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>--%>


            <%--<asp:Button ID="btn_ActualizaGramajes" runat="server" OnClick="btn_ActualizaGramajes_Click" Text="Actualiza_Gramajes_Sistema" />--%>


            <%-- <script type="text/javascript">
                function EvalSound(soundobj) {
                    var thissound = document.getElementById(soundobj);
                    thissound.play();
                }
            </script>
            <audio id="audio1" src="Sonidos/battlecruiser operational.mp3" controls preload="auto" autobuffer style="visibility:hidden">
            </audio>
            <asp:Button runat="server" Text="PROBAR SONIDO" ID="btnSonido" OnClick="btnSonido_Click"/>
            <input type="button" value="Play Sound" onClick="EvalSound('audio1')">--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
