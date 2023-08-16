<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PIFormato.aspx.cs" Inherits="alimentos.OfAbastecimientos.PedidoInterno.PIFormato" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/jquery-1.8.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/jquery-ui-1.8.24.min.js") %>"></script>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery.ui.autocomplete.css") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery-ui.css") %>" />
    <style type="text/css">
        .auto-style1 {
            height: 32px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="updPanel_PedidoInterno" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td>
                        <fieldset>
                            <legend>DATOS</legend>
                            <table>
                                <tr>
                                    <td style="width: 14%;">
                                        <asp:Label ID="lblProveedor" runat="server" Text="PROVEEDOR:" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtProveedor" runat="server" />
                                    </td>
                                    <td style="width: 5%;"></td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="lblFolio" runat="server" Text="FOLIO:" />
                                    </td>
                                    <td style="width: 5%;"></td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="lblOrganizacion" runat="server" Text="ORGANIZACIÓN:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblAntecedente" runat="server" Text="ANTECEDENTE:" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtAntedecente" runat="server" />
                                    </td>
                                    <td></td>
                                    <td rowspan="2">
                                        <asp:TextBox ID="txtFolio" runat="server" />
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtOrganizacion" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFechaAnt" runat="server" Text="FECHA ANTECEDENTE:" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtFechaAntecedente" runat="server" />
                                    </td>
                                    <td></td>
                                    <%--<td> Oculto por el rowspan anterior</td>--%>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="lblFuncion" runat="server" Text="FUNCIÓN:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblSector" runat="server" Text="SECTOR:" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtSector" runat="server" />
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="lblFechaEntrega" runat="server" Text="FECHA ENTREGA:" />
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtFuncion" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDestino" runat="server" Text="DESTINO:" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtDestino" runat="server" />
                                    </td>
                                    <td></td>
                                    <td rowspan="2">
                                        <asp:TextBox ID="txtFechaEntrega" runat="server" />
                                    </td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="lblPrograma" runat="server" Text="PROGRAMA:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style1"></td>
                                    <td colspan="2" style="text-align: center;" class="auto-style1">
                                        <asp:Label ID="lblConcentrado" runat="server" Text="CONCENTRADO POR CUENTA:" />
                                    </td>
                                    <td class="auto-style1"></td>
                                    <td class="auto-style1"></td>
                                    <td class="auto-style1">
                                        <asp:TextBox ID="txtPrograma" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td rowspan="2">
                                        <asp:TextBox ID="txtConcentradoCuenta" runat="server" />
                                    </td>
                                    <td rowspan="2">
                                        <asp:TextBox ID="txtConcentradoTotal" runat="server" />
                                    </td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>
                                        <asp:Label ID="lblTOTAL" runat="server" Text="TOTAL:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtTOTAL" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend>ARTÍCULOS</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td colspan="2">

                                        <asp:EntityDataSource ID="edsMasterDetails" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True"
                                            EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_art_details"
                                            Include="cat_licitacion,cat_licitacion.cat_gramaje,cat_gramaje,cat_licitacion.tipo_cat,cat_licitacion.medida,cat_licitacion.cat_proveedores"
                                            Where="it.id_solicitud == @id_solicitud AND (it.cat_licitacion.idtipocategoria== @idtipocategoria OR @idtipocategoria== 0) " OrderBy="it.cat_licitacion.descripcion ASC">
                                            <WhereParameters>
                                                <asp:ControlParameter ControlID="hfId" DefaultValue="0" Name="id_solicitud" PropertyName="Value" Type="Int32" />
                                                <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>

                                        <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                            GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                            PageSize="15">
                                            <EmptyDataTemplate>
                                                <table id="tNoRegistros" runat="server" style="width: 100%;">
                                                    <tr>
                                                        <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay artículos o datos para este concepto, favor de seleccionar otro</td>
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
                                                <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtCantidadEdit" runat="server" Text='<%# Bind("cantidad") %>'></asp:TextBox>
                                                        <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="txtCantidadEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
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

                                                <asp:TemplateField HeaderText="PRECIO UNITARIO" SortExpression="">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtPrecioUnitario" runat="server" Text='<%# Bind("observacion") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPrecioUnitario" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="IMPORTE" SortExpression="">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtImporte" runat="server" Text='<%# Bind("observacion") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblImporte" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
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
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 75%;">
                                        <fieldset>
                                            <legend>DATOS COMPLEMENTARIOS</legend>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 5%;" rowspan="5"></td>
                                                    <td style="width: 15%; text-align: center;" rowspan="5">CONDICIONES</td>
                                                    <td style="width: 5%;" rowspan="5"></td>
                                                    <td style="width: 20%;">
                                                        <asp:Label ID="lblDCFormaDePago" runat="server" Text="FORMA DE PAGO:" />
                                                    </td>
                                                    <td style="width: 20%;">
                                                        <asp:TextBox ID="txtDCFormaDePago" runat="server" />
                                                    </td>
                                                    <td style="width: 30%; text-align: center;">
                                                        <asp:Label ID="lblDCFactura" runat="server" Text="FACTURA" />
                                                    </td>
                                                    <td style="width: 5%;" rowspan="5"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDCAnticipo" runat="server" Text="ANTICIPO:" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDCAnticipo" runat="server" />
                                                    </td>
                                                    <td rowspan="2">
                                                        <asp:TextBox ID="txtDCFactura" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDCEntrega" runat="server" Text="ENTREGA:" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="tdtDCEntrega" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDCDescuento" runat="server" Text="DESCUENTO:" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDCDescuento" runat="server" />
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lblDCFecha" runat="server" Text="FECHA:" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDCLibre" runat="server" Text="LIBRE A BORDO:" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDCLibre" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtFCFecha" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>

                                    </td>
                                    <td style="width: 25%;">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="text-align: right; width: 50%">
                                                    <asp:Label ID="lblArtSubTOtal" runat="server" Text="SUBTOTAL:" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtArtSubtotal" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right;">
                                                    <asp:Label ID="lblArtIVA" runat="server" Text="IVA:" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtArtIVA" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right;">
                                                    <asp:Label ID="lblArtTotal" runat="server" Text="TOTAL:" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtArtTotal" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;">
                        <fieldset>
                            <legend>LEYENDA
                            </legend>
                            <b>PORQUE CUMPLE CON LOS REQUISITOS SOLICITADOS POR LA DEPENDENCIA EL PROVEEDOR SE COMPROMETE A RESPETAR EL PRECIO Y A SURTIR EL PEDIDO EN SU TOTALIDAD</b>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend>FIRMAS</legend>
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFElaboro" runat="server" Text="ELABORÓ" />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFJefaAbast" runat="server" Text="JEFA DE LA OFICINA DE ABASTECIMIENTO" />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFSubMat" runat="server" Text="SUBDELEGADO DE RECURSOS MATERIALES" />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFDelegado" runat="server" Text="DELEGADO ADMINISTRATIVO" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtFElaboro" runat="server" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFJefaAbast" runat="server" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFSubMat" runat="server" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFDelegado" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
