<%@ Page Title="Solicitud de Alimentos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="True" CodeBehind="SolicitudAlimentos.aspx.cs"
    Inherits="alimentos.SolicitudAlimentos" EnableViewState="True" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server"></asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">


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
        <asp:Button ID="btn_CancelarCambioProveedor" runat="server" Text="Cancelar" OnClick="btn_CancelarCambioProveedor_Click"/>
        <asp:Button ID="btnOkCCP" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCCP" runat="server" Text="N" Style="display: none" />
    </asp:Panel>

    <asp:UpdatePanel ID="updPanel_SolicitudAlimentos" runat="server">
        <ContentTemplate>

            <asp:Panel ID="pnl_msjConfirm" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msjConfirm" runat="server" Text="¿Está seguro de re-calcular los registros? Re-calcular tomará en cuenta el gramaje y las veces a utilizar pre-existentes junto con el número de elementos y/o el número de elementos extra (según sea el caso) para realizar el cálculo. No podrá revertirse la acción una vez confirmada."></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirm" runat="server" Text="Recalcular" />
                <asp:Button ID="btn_CancelarConfirm" runat="server" Text="Cancelar" />
            </asp:Panel>

            <asp:Panel ID="pnl_ConfirmaCreaOP" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lblConfirmCrearOper" runat="server" Text="¿Está seguro de crear un nuevo operativo? Recuerde que esta opción es cuando el operativo en cuestión NO depende de algún destino"></asp:Label>
                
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
                <asp:Button ID="btn_CancelaCrearOP" runat="server" Text="Cancelar" OnClick="btn_CancelaCrearOP_Click" CausesValidation="false" />
                <asp:Button ID="btnOkOP" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoOP" runat="server" Text="N" Style="display: none" />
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


            <asp:EntityDataSource ID="edsMasterDetails" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_art_details" Include="cat_licitacion,cat_licitacion.cat_gramaje,cat_gramaje,cat_licitacion.tipo_cat,cat_licitacion.medida,cat_licitacion.cat_proveedores" AutoGenerateWhereClause="True" Where="">
                <WhereParameters>
                    <asp:ControlParameter ControlID="hfId" DefaultValue="0" Name="id_solicitud" PropertyName="Value" Type="Int32" />
                </WhereParameters>
            </asp:EntityDataSource>

            <asp:EntityDataSource ID="edsMaster" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_articulos"></asp:EntityDataSource>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />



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
                            <legend>Datos Principales</legend>
                            <table width="100%">
                                <tr>
                                    <td width="40%" valign="top">
                                        <table style="width: 100%; height: auto">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label91" runat="server" Text="SELECCIONE EL TIPO DE DESTINO"></asp:Label>
                                                    <br />
                                                    <%--  <asp:DropDownList ID="DDLTiposEntidadCocina" AppendDataBoundItems="True" runat="server" DataSourceID="edsTiposEntidadesCocina" OnSelectedIndexChanged="DDLTiposEntidadCocina_SelectedIndexChanged" DataTextField="tipo" DataValueField="id" AutoPostBack="true">
                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                            </asp:DropDownList>--%>
                                                    <asp:DropDownList ID="DDLTiposEntidadCocina" runat="server" OnSelectedIndexChanged="DDLTiposEntidadCocina_SelectedIndexChanged" DataTextField="tipo" DataValueField="id" AutoPostBack="true">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:EntityDataSource ID="edsTiposEntidadesCocina" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_delegacion"></asp:EntityDataSource>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label20" runat="server" Text="DESTINO"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="ddlDelegaciones" runat="server" AppendDataBoundItems="True" DataTextField="delegacion" DataValueField="iddelegacion" OnSelectedIndexChanged="ddlDelegaciones_SelectedIndexChanged" AutoPostBack="True">
                                                        <%--DataSourceID="edsDelegaciones"--%>
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Button ID="btnAddOperativo" runat="server" OnClick="btnAddOperativo_Click" Text="Añadir un nuevo operativo" />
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


                                                    <%--<asp:EntityDataSource ID="edsDelegaciones" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones">
                                                    </asp:EntityDataSource>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label16" runat="server" Text="TIPO DE SOLICITUD"></asp:Label><br />
                                                    <asp:DropDownList ID="ddlTipoPedido" AppendDataBoundItems="True" runat="server" AutoPostBack="true"
                                                        DataSourceID="edsTipoPedido" DataTextField="pedido" DataValueField="id" ValidationGroup="Maestro"
                                                        OnSelectedIndexChanged="ddlTipoPedido_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Label ID="lbIdSolAnterior" runat="server" Text="Folio a complementar" Visible="False"></asp:Label>
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlTipoPedido" InitialValue="0" ErrorMessage="<br><div align=center><b>DEBES SELECCIONAR UNA OPCIÓN</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                                    <asp:EntityDataSource ID="edsTipoPedido" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_pedido">
                                                    </asp:EntityDataSource>
                                                </td>
                                            </tr>
                                            <%--<tr>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text="TIPO DE SOLICITUD"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="ddlComplemento" runat="server" OnSelectedIndexChanged="ddlComplemento_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Value="0">Solicitud Normal</asp:ListItem>
                                                        <asp:ListItem Value="1">Complemento de Folio (Por Solicitud Incompleta)</asp:ListItem>
                                                        <asp:ListItem Value="2">Complemento de Folio (Por Operativo)</asp:ListItem>
                                                        <asp:ListItem Value="3">Complemento de Folio (Por Evento)</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="lbIdSolAnterior" runat="server" Text="Label" Visible="False"></asp:Label>
                                                </td>
                                            </tr>--%>
                                        </table>
                                    </td>
                                    <td width="20%"></td>
                                    <td width="40%">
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
                                                    <asp:Label ID="Label1" runat="server" Text="FECHA GUARDADO"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaGuardado" runat="server" Width="180px" ReadOnly="True"></asp:TextBox>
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
                            <legend>Agregar Artículos</legend>
                            <asp:FormView Width="100%" ID="fvAgregarArticulo" runat="server" DataKeyNames="idarticulo" DataSourceID="edsMasterDetails" DefaultMode="Insert" 
                                OnItemInserted="fvAgregarArticulo_ItemInserted" 
                                OnItemInserting="fvAgregarArticulo_ItemInserting"
                                OnDataBound="fvAgregarArticulo_DataBound">
                                <InsertItemTemplate>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="text-align: center;">PROVEEDOR</td>
                                            <td>
                                                <asp:DropDownList ID="ddlProveedor" AutoPostBack="true" runat="server" DataSourceID="edsProveedor" 
                                                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true"
                                                    OnSelectedIndexChanged="ddlProveedor_SelectedIndexChanged" >
                                                    <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                                </asp:DropDownList> 
                                                <asp:EntityDataSource ID="edsProveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" 
                                                    EnableFlattening="False" EntitySetName="cat_proveedores">
                                                </asp:EntityDataSource>
                                            </td>
                                            <td colspan="2"> </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 15%; text-align: center;">CATEGORÍA DE PRODUCTOS</td>
                                            <td style="width: 35%; text-align: center;">CONCEPTO</td>
                                            <%--<td style="width: 20%; text-align:center;">CLAVE DEL CONCEPTO</td>--%>
                                            <td style="width: 15%; text-align: center;">U.M.</td>
                                            <td style="width: 10%; text-align: center;">EN INVENTARIO</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddlTipoCat" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="edsTipoCat2" DataTextField="tipocategoria" DataValueField="idtipocategoria" 
                                                    OnSelectedIndexChanged="ddlTipoCat_SelectedIndexChanged">
                                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                </asp:DropDownList>

                                                <asp:EntityDataSource ID="edsTipoCat2"  Where="it.idtipocategoria != 5" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat" >
                                                </asp:EntityDataSource>
                                                <asp:EntityDataSource ID="edsLicitacion2" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="" Include="medida,tipo_cat" Select="" Where="">
                                                    <WhereParameters>
                                                        <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="1" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                    </WhereParameters>
                                                </asp:EntityDataSource>
                                                <asp:EntityDataSource ID="edsLicitacion" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities"
                                                    DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="" Include="medida,tipo_cat" Select="" Where="" OrderBy="it.descripcion ASC">
                                                    <WhereParameters>
                                                        <asp:SessionParameter SessionField="ProdActivo" DefaultValue="True" Type="Boolean" Name="activo" Direction="InputOutput" />
                                                        <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                        <asp:ControlParameter ControlID="ddlProveedor" DefaultValue="0" Name="idProveedor" PropertyName="SelectedValue" Type="Int32" />
                                                    </WhereParameters>
                                                </asp:EntityDataSource>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlConcepto" runat="server" AppendDataBoundItems="true" AutoPostBack="True" DataSourceID="edsLicitacion"
                                                    DataTextField="DESCRIPCION" DataValueField="idarticulo"
                                                    OnSelectedIndexChanged="ddlConcepto_SelectedIndexChanged"
                                                    OnDataBound="ddlConcepto_DataBound">
                                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <%--<td>
                        <asp:DropDownList ID="ddlNoControl" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="edsLicitacion" DataTextField="clavelicitacion" DataValueField="idarticulo" OnSelectedIndexChanged="ddlNoControl_SelectedIndexChanged">
                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>--%>
                                            <td>
                                                <asp:DropDownList ID="ddlmedida" runat="server" AppendDataBoundItems="true" DataSourceID="edsMedida" DataTextField="unidad_medida" DataValueField="id" Enabled="false">
                                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:EntityDataSource ID="edsMedida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="medida">
                                                </asp:EntityDataSource>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:Label ID="lblEnInventario" runat="server" Text="Sin Registro"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 20%; text-align: center;">GRAMAJE</td>
                                            <td style="width: 15%; text-align: center;">VALOR</td>
                                            <td style="width: 15%; text-align: center;">V.U.</td>
                                            <td style="width: 10%; text-align: center;">UNIDADES</td>
                                            <td style="width: 10%; text-align: center;">CANTIDAD A PEDIR</td>
                                            <td style="width: 10%; text-align: center;">¿REDONDEAR?</td>
                                            <td style="width: 20%; text-align: center;">OBSERVACIONES</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddlClasificacion" runat="server" AppendDataBoundItems="true" DataSourceID="edsGramaje" AutoPostBack="true"
                                                    DataTextField="producto" DataValueField="idgramaje" OnSelectedIndexChanged="ddlClasificacion_SelectedIndexChanged">
                                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:EntityDataSource ID="edsClasificacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="clasificacion">
                                                </asp:EntityDataSource>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlGramajes" runat="server" AppendDataBoundItems="true" DataSourceID="edsGramaje" DataTextField="gramajes" DataValueField="idgramaje" OnSelectedIndexChanged="ddlGramajes_SelectedIndexChanged" Enabled="false">
                                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:EntityDataSource ID="edsGramaje" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_gramaje" Include="">
                                                </asp:EntityDataSource>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtVU" runat="server" OnTextChanged="txtVU_TextChanged" Text='<%# Bind("uv") %>' Width="50" AutoPostBack="True" />
                                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtVU" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                <%--<asp:RegularExpressionValidator ID="REVuv" runat="server" ErrorMessage="No Válido" ControlToValidate="uvTextBox0" ValidationExpression="[0-9]+(\.[0-9][0-9]?)?"></asp:RegularExpressionValidator>--%>
                        
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtCantUnidades" runat="server" Width="50" Enabled="false" />
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtCantAPedir" runat="server" Text='<%# Bind("cantidad") %>' Width="50" Enabled="true" />
                                                <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexCantidad" runat="server" TargetControlID="txtCantAPedir" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                <%--<asp:RegularExpressionValidator ID="REVuv" runat="server" ErrorMessage="No Válido" ControlToValidate="txtCantAPedir" ValidationExpression="[0-9]+(\.[0-9]+)?" ></asp:RegularExpressionValidator>--%>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:CheckBox ID="checkBoxRedondeo" runat="server" OnCheckedChanged="checkBoxRedondeo_CheckedChanged" Checked="false" AutoPostBack="True" />
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("observacion") %>' />
                                            </td>
                                        </tr>
                                    </table>
                                    <div>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 20%;">
                                                    <asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Agregar" ValidationGroup="Detalle" />
                                                </td>
                                                <td style="width: 50%;">
                                                    <asp:RequiredFieldValidator ID="rfvConcepto" runat="server" ControlToValidate="ddlConcepto" InitialValue="0" ErrorMessage="DEBES SELECCIONAR UN CONCEPTO" ForeColor="DarkRed" ValidationGroup="Detalle" />
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="rfvCantidadPedir" runat="server" ControlToValidate="txtCantAPedir" EnableClientScript="True" Display="Dynamic" InitialValue="" ErrorMessage="INGRESE CANTIDAD A PEDIR" ForeColor="DarkRed" ValidationGroup="Detalle" />
                                                </td>
                                                <td style="width: 20%;">
                                                    <asp:Label ID="lblmsjActualizadaTabla" runat="server"></asp:Label>
                                                </td>
                                                <td style="width: 10%; text-align: center;">
                                                    <asp:Label runat="server" ID="lblRecReg" Font-Bold="true">Recalcular Registros</asp:Label>
                                                    <br />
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
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </InsertItemTemplate>
                            </asp:FormView>

                            <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                PageSize="10"
                                OnRowDeleting="GVArticulos_RowDeleting"
                                OnRowDataBound="GVArticulos_RowDataBound"
                                OnRowCommand="GVArticulos_RowCommand"
                                OnRowCreated="GVArticulos_RowCreated"
                                OnRowUpdating="GVArticulos_RowUpdating"
                                OnRowUpdated="GVArticulos_RowUpdated"
                                OnPageIndexChanged="GVArticulos_PageIndexChanged"
                                 >
                                <Columns>
                                    <%--<asp:TemplateField HeaderText="CLAVE" SortExpression="cat_licitacion.clavelicitacion">
                <EditItemTemplate>                  
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("cat_licitacion.clavelicitacion") %>'></asp:Label>
                </ItemTemplate>
                <ItemStyle CssClass="ClassPunteado" />
            </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (GVArticulos.PageSize * GVArticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CATEGORIA" SortExpression="cat_licitacion.tipo_cat.tipocategoria">
                                        <EditItemTemplate>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("cat_licitacion.tipo_cat.tipocategoria") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="cat_licitacion.elcat_gramaje.producto" HeaderText="REFERENCIA" SortExpression="cat_licitacion.elcat_gramaje.producto" ReadOnly="true" ItemStyle-CssClass="ClassPunteado" Visible="False">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>--%>
                                    <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                        <EditItemTemplate>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Bind("cat_licitacion.DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GRAMAJE" SortExpression="cat_gramaje.gramajes">
                                        <EditItemTemplate>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label ID="lblGramaje" runat="server" Text='<%#Math.Truncate(Double.Parse(Eval("cat_gramaje.gramajes").ToString()))==0 ? Eval("cat_gramaje.gramajes","{0:F3}") : Eval("cat_gramaje.gramajes","{0:F2}") %>'></asp:Label>--%>
                                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("cat_gramaje.gramajes") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="V.U." SortExpression="uv">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtUVEdit" runat="server" Text='<%# Bind("uv") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtUVEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unidad de Medida" SortExpression="cat_licitacion.medida.unidad_medida">
                                        <EditItemTemplate>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Bind("cat_licitacion.medida.unidad_medida") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("cantidad") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="TextBox1" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<%# Eval("UserName").ToString() == "Annons" ? Eval("Name") : Eval("UserName") %>--%>
                                            <%--<asp:Label ID="Label1" runat="server" Text='<%# Bind("cantidad","{0:F3}") %>'></asp:Label>--%>
                                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Precio Unitario" SortExpression="precio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrecioUnitario" runat="server" Text='<%# Eval("cat_licitacion.precio", "{0:c}")%>'   ></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Importe" SortExpression="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblImporte" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observación" SortExpression="observacion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("observacion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Proveedor" SortExpression="cat_proveedores.nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedorArticulo" runat="server" Text='<%# Bind("cat_licitacion.cat_proveedores.nombre") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate></EditItemTemplate>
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
                                            <td style="width: 25%;">
                                                <%--<asp:Label ID="lblImporteTotal" runat="server" CssClass="labelBold" Text="Importe Total:"></asp:Label>--%>
                                            </td>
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
                            <legend>Datos Complementarios</legend>
                            <table style="width:100%;">
                                <tr>
                                    <td style="width:20%;">
                                        <asp:Label ID="Label15" runat="server" Text="OBSERVACIONES"></asp:Label></td>
                                    <td style="width:10%;"></td>
                                    <td style="width:40%;">
                                        <asp:TextBox ID="txtBoxObservPedido" runat="server" Height="85px" TextMode="MultiLine" Width="765px"></asp:TextBox>
                                    </td>
                                    <td style="width: 30%; text-align: center; font-size: large; font-weight:bold;">
                                        <asp:Label ID="lblImporteTotal" runat="server" CssClass="labelBold" Text="Importe Total: $0.00"></asp:Label>
                                    </td>
                                </tr>
                                <%--<tr>
                                    <td>
                                        <asp:Label ID="Label16" runat="server" Text="TIPO DE PEDIDO"></asp:Label></td>
                                    <td></td>
                                    <td>
                                        <asp:DropDownList ID="ddlTipoPedido" AppendDataBoundItems="True" runat="server" DataSourceID="edsTipoPedido" DataTextField="pedido" DataValueField="id" ValidationGroup="Maestro">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlTipoPedido" InitialValue="0" ErrorMessage="<br><div align=center><b>DEBES SELECCIONAR UNA OPCIÓN</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                        <asp:EntityDataSource ID="edsTipoPedido" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_pedido">
                                        </asp:EntityDataSource>
                                        <asp:TextBox ID="txtTipoPedido" runat="server" Width="312px" Visible="False" ValidationGroup="Maestro"></asp:TextBox>
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server" Text="LUGAR DE ENTREGA"></asp:Label></td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtLugar" runat="server" Width="339px"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidatorTXTlUGAR" runat="server"
                                ControlToValidate="txtLugar" EnableClientScript="True" Display="Dynamic"
                                ErrorMessage="<br><div align=center><b>INTRODUCE EL LUGAR</b></div>" ForeColor="DarkRed"  ValidationGroup="Maestro" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label5" runat="server" Text="PERIODO DE CONSUMO"></asp:Label></td>
                                    <td></td>
                                    <td>
                                        <%--<asp:TextBox ID="txtPeriodoConsumo" runat="server" Width="312px" ValidationGroup="Maestro"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidatorPeriodo" runat="server"
                    ControlToValidate="txtPeriodoConsumo" EnableClientScript="True" Display="Dynamic"
                    ErrorMessage="<br><div align=center><b>INTRODUCE EL PERIODO DE CONSUMO</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />--%>

                                        <asp:Label ID="lblDiaInicio" runat="server" Text="Día Inicio"></asp:Label>
                                        <asp:TextBox ID="txtDiaInicio" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="calExtDiaInicio" runat="server" TargetControlID="txtDiaInicio" PopupButtonID="txtDiaInicio">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="reqFieldDiaInicio" runat="server"
                                            ControlToValidate="txtDiaInicio" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="<br><div align=center><b>INTRODUCE EL DÍA INICIO</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />

                                        <asp:Label ID="lblDiaFin" runat="server" Text="Día Final"></asp:Label>
                                        <asp:TextBox ID="txtDiaFin" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="calExtDiaFin" runat="server" TargetControlID="txtDiaFin" PopupButtonID="txtDiaFin">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="reqFieldDiaFin" runat="server"
                                            ControlToValidate="txtDiaFin" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="<br><div align=center><b>INTRODUCE EL DÍA FINAL</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                        <asp:CompareValidator ID="CVFechaFin" runat="server" Display="Dynamic" ControlToValidate="txtDiaFin" ControlToCompare="txtDiaInicio" Operator="GreaterThanEqual"
                                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="<br><div align=center><b>LA FECHA FINAL DEBE SER IGUAL O MAYOR A LA INICIAL</b></div>" ValidationGroup="Maestro" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>DÍA A SURTIR</td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtDiaSurtir" runat="server" Width="126px" ValidationGroup="Maestro"></asp:TextBox>
                                        <br />
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDiaSurtir" PopupButtonID="txtDiaSurtir">
                                        </ajaxToolkit:CalendarExtender>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidatorDiaSurtir" runat="server"
                                            ControlToValidate="txtDiaSurtir" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="<br><div align=center><b>INTRODUCE EL DÍA A SURTIR</b></div>" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                        <asp:CompareValidator ID="cv_diaSurtir" runat="server" Display="Dynamic" ControlToValidate="txtDiaSurtir" ControlToCompare="txtDiaInicio" Operator="LessThanEqual"
                                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="<br><div align=center><b>LA FECHA A SURTIR DEBE SER IGUAL O MENOR A LA INICIAL</b></div>" ValidationGroup="Maestro" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td>DOMICILIO PARA SURTIR</td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtDomicilio" runat="server" Height="85px" TextMode="MultiLine" Width="765px"></asp:TextBox>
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
                            <legend>Firmas</legend>
                            <table style="width: 100%;">
                                <tr style="text-align: center;">
                                    <td style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;" id="celdaSolicita" runat="server">SOLICITA
                <br />
                                        <%--<asp:Label ID="lblPuestoSolicita" runat="server" Text=""></asp:Label>--%>
                                        <asp:TextBox ID="txtPuestoSolicita" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" WatermarkText="-Puesto del Solicitante-" TargetControlID="txtPuestoSolicita" WatermarkCssClass="marcaAgua">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator ID="rfv_puestoSolicita" runat="server"
                                            ControlToValidate="txtPuestoSolicita" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE EL PUESTO DE LA PERSONA QUE SOLICITA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" /></td>
                                    </td>
                                    <td style="width: 34%; text-align: center; padding-left: 2%; padding-right: 2%;" id="celdaRevisa" runat="server">VALIDA
                <br />
                                        <%--<asp:Label ID="lblPuestoReviso" runat="server" Text=""></asp:Label>--%>
                                        <asp:TextBox ID="txtPuestoValida" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" WatermarkText="-Puesto del Validador-" TargetControlID="txtPuestoValida" WatermarkCssClass="marcaAgua">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                         <asp:RequiredFieldValidator ID="rfv_puestoValida" runat="server"
                                            ControlToValidate="txtPuestoValida" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE EL PUESTO DE LA PERSONA QUE VALIDA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" /></td>
                                    </td>
                                    <td style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;" id="celdaAutoriza" runat="server">AUTORIZA
                <br />
                                        <%--<asp:Label ID="lblPuestoAutorizo" runat="server" Text=""></asp:Label>--%>
                                        <asp:TextBox ID="txtPuestoAutoriza" runat="server" Text=""></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" WatermarkText="-Puesto del Autorizador-" TargetControlID="txtPuestoAutoriza" WatermarkCssClass="marcaAgua">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator ID="rfv_PuestoAutoriza" runat="server"
                                            ControlToValidate="txtPuestoAutoriza" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE EL PUESTO DE LA PERSONA QUE AUTORIZA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" /></td>
                                    </td>

                                </tr>
                                <tr style="text-align: center;">
                                    <td style="text-align: center; padding-left: 4%; padding-right: 4%;" id="celdaSolicitaTxt" runat="server">
                                        <asp:TextBox ID="txtSolicita" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_Solicita" runat="server"
                                            ControlToValidate="txtSolicita" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE LA PERSONA QUE SOLICITA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" /></td>

                                    <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_nomSol" runat="server" WatermarkText="-Nombre del Solicitante-" TargetControlID="txtSolicita" WatermarkCssClass="marcaAgua">
                                    </ajaxToolkit:TextBoxWatermarkExtender>

                                    <td style="text-align: center; padding-left: 4%; padding-right: 4%;" id="celdaRevisaTxt" runat="server">

                                        <asp:TextBox ID="txtValida" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_valida" runat="server"
                                            ControlToValidate="txtValida" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE LA PERSONA QUE REVISA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" WatermarkText="-Nombre del Validador-" TargetControlID="txtValida" WatermarkCssClass="marcaAgua">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td style="text-align: center; padding-left: 4%; padding-right: 4%;" id="celdaAutorizaTxt" runat="server">
                                        <asp:TextBox ID="txtAutoriza" runat="server" ValidationGroup="Maestro"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_autoriza" runat="server"
                                            ControlToValidate="txtAutoriza" EnableClientScript="True" Display="Dynamic"
                                            ErrorMessage="&lt;br&gt;&lt;div align=center&gt;&lt;b&gt;INTRODUCE LA PERSONA QUE AUTORIZA&lt;/b&gt;&lt;/div&gt;" ForeColor="DarkRed" ValidationGroup="Maestro" />
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" WatermarkText="-Nombre del Autorizador-" TargetControlID="txtAutoriza" WatermarkCssClass="marcaAgua">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnGuardarEditado" runat="server" Text="GUARDAR" OnClick="btnGuardarEditado_Click" CausesValidation="false" />
                                    </td>
                                    <td>
                                        <asp:Button ID="btnFinalizar" runat="server" Text="GUARDAR Y FINALIZAR" OnClick="btnFinalizar_Click" ValidationGroup="Maestro" CausesValidation="true" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnFinalizar_ConfirmButtonExtender" runat="server" ConfirmText="¿Esta seguro?" Enabled="True" TargetControlID="btnFinalizar">
                                        </ajaxToolkit:ConfirmButtonExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Button ID="btnLimpiar" runat="server" Text="IR A BANDEJA DE SOLICITUDES" OnClick="btnLimpiar_Click" CausesValidation="False" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
