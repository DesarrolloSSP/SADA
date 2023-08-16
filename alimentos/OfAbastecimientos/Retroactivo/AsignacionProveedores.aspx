<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AsignacionProveedores.aspx.cs" Inherits="alimentos.OfAbastecimientos.Retroactivo.AsignacionProveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="hfidPagina" runat="server" />
    <asp:UpdatePanel ID="updPanel_AsigRetroactiva" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td colspan="3">
                        <fieldset>
                            <legend>FILTROS</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 20%;">POR FOLIO
                                        <br />
                                        <asp:TextBox ID="txtFolio" runat="server" AutoPostBack="true" OnTextChanged="txtFolio_TextChanged"></asp:TextBox>
                                        <br />
                                        <hr />
                                        <i>Presione <b>'enter'</b> al terminar de escribir el folio <b>completo</b> para realizar la búsqueda.</i>
                                    </td>
                                    <td style="width: 10%;"></td>
                                    <td style="width: 20%;">SELECCIONE TIPO DE DESTINO
                                        <br />
                                        <asp:DropDownList ID="ddlTipoDestino" runat="server" DataSourceID="edsTipoDestino" DataTextField="tipo" DataValueField="id" AppendDataBoundItems="true"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlTipoDestino_SelectedIndexChanged">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsTipoDestino" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="tipo_delegacion" EntityTypeFilter="tipo_delegacion" OrderBy="it.tipo">
                                        </asp:EntityDataSource>
                                        <br />
                                        SELECCIONE DESTINO
                                        <br />
                                        <asp:DropDownList ID="ddlDestino" runat="server" DataSourceID="edsDestinos" DataTextField="delegacion" DataValueField="iddelegacion" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlDestino_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsDestinos" DefaultContainerName="alimentacionEntities"
                                            ConnectionString="name=alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones" EntityTypeFilter="delegaciones"
                                            AutoGenerateWhereClause="false"
                                            Where="(it.id_tipo_delegacion == @id_tipo_delegacion)"
                                            OrderBy="it.delegacion">
                                            <WhereParameters>
                                                <asp:ControlParameter ControlID="ddlTipoDestino" DefaultValue="0" Name="id_tipo_delegacion"
                                                    PropertyName="SelectedValue" Type="Int32" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>
                                        <br />
                                        <hr />
                                        <i>Seleccione primero el <b>'tipo de destino'</b> y después el <b>'destino'</b> para realizar la búsqueda.</i>
                                    </td>
                                    <td style="width: 50%;"></td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td style="width: 45%; align-content: center; vertical-align: top">
                        <fieldset>
                            <legend>SOLICITUDES SIN RELACIONAR</legend>
                            <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, delegaciones, delegaciones.tipo_delegacion, cat_proveedores, solicitud_proveedores"
                                OrderBy="it.fechaGuardado DESC" EnableDelete="True" EnableInsert="True" EnableUpdate="True"
                                Where="(it.status==5 || it.status==7 || it.status==8) 
                                && (((it.delegaciones.tipo_delegacion.id==@idTipoDestino) && (it.delegaciones.iddelegacion==@idDestino)) 
                                || (it.folio == @folio)) ">
                                <WhereParameters>
                                    <asp:ControlParameter ControlID="ddlTipoDestino" DefaultValue="0" Name="idTipoDestino" PropertyName="SelectedValue" Type="Int32" />
                                    <asp:ControlParameter ControlID="ddlDestino" DefaultValue="0" Name="idDestino" PropertyName="SelectedValue" Type="Int32" />
                                    <asp:ControlParameter ControlID="txtFolio" DefaultValue="" Name="folio" PropertyName="Text" Type="string" />
                                </WhereParameters>
                            </asp:EntityDataSource>
                            <%-- <asp:QueryExtender ID="QESolicitudes" runat="server" TargetControlID="edsSolicitud">
                                <asp:SearchExpression SearchType="Contains" DataFields="userName">
                                    <asp:ControlParameter ControlID="txtFolio" Type="String" />
                                </asp:SearchExpression>
                            </asp:QueryExtender>--%>

                            <fieldset>
                                <asp:GridView ID="GVSolicitudes" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsSolicitud" GridLines="None"
                                    RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                                    AllowPaging="true"
                                    PageSize="15"
                                    OnRowCreated="GVSolicitudes_RowCreated"
                                    OnRowCommand="GVSolicitudes_RowCommand"
                                    OnRowDataBound="GVSolicitudes_RowDataBound">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" Visible="false" />
                                        <asp:TemplateField HeaderText="NO.">
                                            <ItemTemplate>
                                                <%# (GVSolicitudes.PageSize * GVSolicitudes.PageIndex) + (Container.DisplayIndex + 1) %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Folio" SortExpression="folio">
                                            <EditItemTemplate>
                                                <asp:Label ID="Label13" runat="server" Text='<%# Eval("folio") %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("folio") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tipo de Destino" SortExpression="delegaciones.tipo_delegacion.tipo" ItemStyle-CssClass="ClassPunteado">
                                            <EditItemTemplate>
                                                <asp:Label ID="lbltdEdit" runat="server" Text='<%# Eval("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbltd" runat="server" Text='<%# Bind("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Destino" SortExpression="delegaciones.delegacion" ItemStyle-CssClass="ClassPunteado">
                                            <EditItemTemplate>
                                                <asp:Label ID="Label15" runat="server" Text='<%# Eval("delegaciones.delegacion") %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Día a surtir" SortExpression="dia_surtir" ItemStyle-CssClass="ClassPunteado">
                                            <EditItemTemplate>
                                                <asp:Label ID="Label17" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label3" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Periodo de Consumo" SortExpression="periodo_consumo" ItemStyle-CssClass="ClassPunteado">
                                            <EditItemTemplate>
                                                <asp:Label ID="Label16" runat="server" Text='<%# Eval("periodo_consumo") %>'></asp:Label>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="Label5" runat="server" Text='<%# Bind("periodo_consumo") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observaciones de la Solicitud" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado">
                                            <ItemTemplate>
                                                <asp:Label ID="Label12" runat="server" Text='<%# Bind("observaciones") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:Label ID="Label22" runat="server" Text='<%# Eval("observaciones") %>'></asp:Label>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado" SortExpression="tipoStatus.descipcion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Font-Bold="true" Text='<%# Bind("tipoStatus.descipcion") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                            </EditItemTemplate>
                                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnRelacionarProvs" Width="30px" runat="server" CausesValidation="false" CommandName="RelacionarProveedores" Text="Seleccionar Proveedores" ImageUrl="~/Images/Iconos/Asignar_Proveedores.png" ToolTip="Seleccionar proveedor(es)" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                            </ItemTemplate>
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
                    </td>
                    <td style="width: 5%;"></td>
                    <td style="width: 50%; align-content: center; vertical-align: top">
                        <fieldset id="FSASIGNACION_PROVEEDORES" runat="server">
                            <legend>ASIGNACIÓN DE PROVEEDORES</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <h4>ASIGNACIÓN GENÉRICA</h4>
                                        <hr />
                                        <i>En esta sección, se visualizan los proveedores que están asignados de forma mayoritaria por categoría/concepto. Es posible asignar o volver a asignar proveedores de forma genérica a <b>todos los artículos de la categoría/concepto</b>.</i>
                                        <br />
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:EntityDataSource ID="edsProveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
                                        </asp:EntityDataSource>
                                        <asp:Label ID="lbl_AsigProv_NombreDestino" runat="server" Text=""></asp:Label>
                                        <hr style="border-color: darkorange; border-width: 3px;" />
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 30%;">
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
                                                    <hr style="border-color: darkblue; border-width: 1px;" />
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
                                            <!-- -->
                                            <tr>
                                                <td colspan="2">
                                                    <hr style="border-color: darkblue; border-width: 1px;" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lbl_AsigProv_Categoria5" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddl_AsigProv_Proveedor5" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov5" runat="server" ControlToValidate="ddl_AsigProv_Proveedor5" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                                                    <asp:Label ID="lbl_AsigProv_NoProveedor5" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <hr style="border-color: darkblue; border-width: 1px;" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lbl_AsigProv_Categoria6" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddl_AsigProv_Proveedor6" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov6" runat="server" ControlToValidate="ddl_AsigProv_Proveedor6" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                                                    <asp:Label ID="lbl_AsigProv_NoProveedor6" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                                                </td>
                                            </tr>

                                        </table>
                                        <hr style="border-color: darkblue; border-width: 1px;" />
                                        <asp:Button ID="btn_AsigProv_Guardar" runat="server" Text="Guardar" OnClick="btn_AsigProv_Guardar_Click" CausesValidation="false" ValidationGroup="AsignacionProveedor" />
                                        <asp:Button ID="btn_AsigProv_Ok" runat="server" Text="Y" Style="display: none" />
                                        <asp:Button ID="btn_AsigProv_No" runat="server" Text="N" Style="display: none" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <hr style="border-color: darkorange; border-width: 3px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <h4>VISUALIZACIÓN</h4>
                                        <%--<hr />--%>
                                        <%--<i>En esta sección, es posible asignar a <b>uno o varios artículos</b> en particular un proveedor que no sea el asignado de forma genérica a toda la categoría/concepto que pertenece.</i>--%>
                                        <%--<br />--%>
                                        <%--<hr />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center;">CONCEPTOS
                                        <br />
                                        <asp:DropDownList ID="ddlConceptos" runat="server" DataSourceID="edsCategorias" DataTextField="tipocategoria"
                                            DataValueField="idtipocategoria" AppendDataBoundItems="true" AutoPostBack="true" Width="300px">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsCategorias" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat" EntityTypeFilter="tipo_cat"></asp:EntityDataSource>
                                        <br />
                                        <asp:EntityDataSource ID="edsMasterDetails" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True"
                                            EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_art_details"
                                            Include="cat_licitacion,cat_licitacion.cat_gramaje,cat_gramaje,cat_licitacion.tipo_cat,cat_licitacion.medida,cat_licitacion.cat_proveedores,cat_proveedores"
                                            Where="it.id_solicitud == @idSolicitud AND (it.cat_licitacion.idtipocategoria== @idtipocategoria OR @idtipocategoria== 0) " OrderBy="it.cat_licitacion.descripcion ASC">
                                            <WhereParameters>
                                                <%--<asp:SessionParameter SessionField="idSolicitudSeleccionada" Name="idSolicitud" Type="Int32" DefaultValue="0" />--%>
                                                <asp:Parameter Name="idSolicitud" Type="Int32" />
                                                <asp:ControlParameter ControlID="ddlConceptos" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>

                                        <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                            GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                            PageSize="15"
                                            OnRowDataBound="GVArticulos_RowDataBound"
                                            OnRowCommand="GVArticulos_RowCommand"
                                            OnRowUpdating="GVArticulos_RowUpdating"
                                            OnRowCreated="GVArticulos_RowCreated"
                                            OnRowUpdated="GVArticulos_RowUpdated">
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
                                                        <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Observación" SortExpression="observacion">
                                                    <EditItemTemplate>
                                                        <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PROVEEDOR" SortExpression="cat_proveedores.nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProveedorArticulo" runat="server" Text='<%# Eval("cat_proveedores")!=null?Eval("cat_proveedores.nombre"):"" %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:DropDownList ID="ddlProveedorArticulo" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </EditItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField ShowHeader="False">
                                                    <ItemTemplate>
                                                        <%--<asp:ImageButton ID="LinkButton2" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Artículo Seleccionado" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>--%>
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
                                                                        <asp:DropDownList ToolTip="Ir A..." ID="ddlSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSelector_SelectedIndexChangedArticulos" Width="50px">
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
                                    <td></td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
