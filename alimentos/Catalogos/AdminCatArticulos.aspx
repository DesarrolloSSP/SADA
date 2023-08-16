<%@ Page Title="Administrar Catálogo de Artículos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatArticulos.aspx.cs" Inherits="alimentos.form.licitacion1" MaintainScrollPositionOnPostback="true" %>

<%--Pager basado en: http://aspnetsuresh.blogspot.mx/2012/03/gridview-paging-pager-template-example.html Alex --%>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_AdminCatArticulos" runat="server">
        <ContentTemplate>

            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />

            <%-- <asp:EntityDataSource ID="eds_licitacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="cat_licitacion" Include="lamedida,tipo_cat, elcat_gramaje" 
                AutoGenerateWhereClause="True" Where="" OnInserted="eds_licitacion_Inserted" >
                <WhereParameters>
                    <asp:ControlParameter ControlID="ddlCatalogo" DefaultValue="0" Name="TIPO_CAT" PropertyName="SelectedValue" Type="Int32" />
                    <asp:ControlParameter ControlID="ddlAcuerdoSeleccionado" DefaultValue="0" Name="idAcuerdoSelec" PropertyName="SelectedValue" Type="Int32" />
                </WhereParameters>
            </asp:EntityDataSource>--%>
            <asp:EntityDataSource ID="eds_tipoCategoria" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableFlattening="False" EntitySetName="tipo_cat">
            </asp:EntityDataSource>

            <table style="width: 100%;">
                <tr>
                    <td colspan="4" style="text-align: center;">
                        <%--<asp:Label ID="lbl_Proveedor" runat="server" Font-Size="X-Large" Font-Bold="true">Proveedor:</asp:Label>
                        <asp:DropDownList ID="ddlProveedorMaster" runat="server" Width="500px" AppendDataBoundItems="True" AutoPostBack="true" DataSourceID="eds_Proveedores" DataTextField="nombre" DataValueField="id" OnSelectedIndexChanged="ddlProveedorMaster_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="-VISUALIZAR TODOS LOS ARTÍCULOS-"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:EntityDataSource ID="eds_Proveedores" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_proveedores">
                        </asp:EntityDataSource>
                        <hr style="border-color: darkorange; border-width: 3px;" />--%>

                        <asp:Label ID="lblAcuerdo" runat="server" Font-Size="X-Large" Font-Bold="true">Seleccione un Acuerdo:</asp:Label>
                        <asp:RequiredFieldValidator ID="rfv_Acuerdo" runat="server" ErrorMessage="Acuerdo" ControlToValidate="ddlAcuerdoSeleccionado" Text="*" InitialValue="0"
                            ForeColor="Red" ValidationGroup="AgregarNuevoArticulo"></asp:RequiredFieldValidator>


                        <asp:DropDownList ID="ddlAcuerdoSeleccionado" runat="server" DataSourceID="eds_Acuerdo" DataTextField="descripcion" DataValueField="id" Width="250px"
                            AppendDataBoundItems="true" AutoPostBack="true">
                            <asp:ListItem Text="-SELECCIONAR-" Value="0" />
                        </asp:DropDownList>


                        <asp:EntityDataSource runat="server" ID="eds_Acuerdo" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                            EnableFlattening="False" EntitySetName="cat_acuerdo" EntityTypeFilter="cat_acuerdo">
                        </asp:EntityDataSource>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td style="width: 15%;">Seleccione una Categoria:
                <asp:RequiredFieldValidator ID="reqFV_Catalogo" runat="server" ErrorMessage="Categoría" ControlToValidate="ddlCategoria" Text="*" InitialValue="0"
                    ForeColor="Red" ValidationGroup="AgregarNuevoArticulo"></asp:RequiredFieldValidator>
                    </td>
                    <td style="width: 15%;">
                        <%-- <asp:DropDownList ID="ddlCategoria" AppendDataBoundItems="true" runat="server" AutoPostBack="True" DataSourceID="eds_tipoCategoria" 
                            DataTextField="tipocategoria" DataValueField="idtipocategoria" Width="250" ValidationGroup="AgregarNuevoArticulo" 
                            OnSelectedIndexChanged="ddlCatalogo_SelectedIndexChanged">--%>
                        <asp:DropDownList ID="ddlCategoria" AppendDataBoundItems="true" runat="server" AutoPostBack="True" DataSourceID="eds_tipoCategoria"
                            DataTextField="tipocategoria" DataValueField="idtipocategoria" Width="250" ValidationGroup="AgregarNuevoArticulo">
                            <asp:ListItem Text="-MOSTRAR TODOS-" Value="0"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                    <td style="width: 15%; text-align: center;">
                        <%--<asp:CheckBox ID="chb_Licitado" runat="server" Text="Licitado" AutoPostBack="true" OnCheckedChanged="chb_Licitado_CheckedChanged" Checked="true" />--%>
                        <asp:RadioButtonList ID="rbl_Licitado" runat="server" RepeatDirection="Horizontal" AutoPostBack="true">
                            <asp:ListItem Value="True" Selected="True">Licitado</asp:ListItem>
                            <asp:ListItem Value="False">No Licitado</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td style="width: 55%;"></td>
                </tr>
            </table>

            <fieldset id="field_agregaNuevo" runat="server">
                <legend>Agregar Nuevo Artículo</legend>
                <%-- <asp:FormView ID="fv_NuevoArticulo" runat="server" DataKeyNames="idarticulo" DataSourceID="eds_licitacion" DefaultMode="Insert" Width="100%" 
                    OnItemInserted="fv_NuevoArticulo_ItemInserted" OnItemInserting="fv_NuevoArticulo_ItemInserting">
                    <InsertItemTemplate>
                      
                    </InsertItemTemplate>
                </asp:FormView>--%>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 34%;">Descripción: 
                            <asp:RequiredFieldValidator ID="reqFV_Descript" runat="server" ErrorMessage="Descripción" ControlToValidate="txtNADescripcion" Text="*" InitialValue=""
                                ForeColor="Red" ValidationGroup="AgregarNuevoArticulo"></asp:RequiredFieldValidator>

                            <asp:TextBox ID="txtNADescripcion" runat="server" />

                        </td>
                        <td style="width: 33%;">Gramaje Calculado:
                            <asp:RequiredFieldValidator ID="rfv_Gramaje" runat="server"
                                ErrorMessage="Gramaje Calculado" ControlToValidate="txtNAGramajeCalculado" Text="*" InitialValue="" ForeColor="Red"
                                ValidationGroup="AgregarNuevoArticulo"></asp:RequiredFieldValidator>

                            <asp:TextBox ID="txtNAGramajeCalculado" runat="server"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtNAGramajeCalculado" FilterMode="ValidChars"
                                ValidChars="1234567890.">
                            </ajaxToolkit:FilteredTextBoxExtender>
                        </td>
                        <td style="width: 33%;" rowspan="2" ></td>
                    </tr>
                    <tr>
                        <td>Unidad de Medida:
                            <asp:RequiredFieldValidator ID="rfv_UM" runat="server"
                                ErrorMessage="Unidad de Medida" ControlToValidate="ddlNAUnidadMedida" Text="*" InitialValue="0" ForeColor="Red"
                                ValidationGroup="AgregarNuevoArticulo"></asp:RequiredFieldValidator>

                            <asp:DropDownList ID="ddlNAUnidadMedida" AppendDataBoundItems="true" runat="server" DataSourceID="eds_UnidadMedida" DataTextField="unidad_medida"
                                DataValueField="id">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:EntityDataSource ID="eds_UnidadMedida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableFlattening="False" EntitySetName="medida">
                            </asp:EntityDataSource>
                        </td>
                        <td>Precio:
                                    <asp:TextBox ID="txtNAPrecio" runat="server" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="fte_NAPrecio" runat="server" TargetControlID="txtNAPrecio" FilterMode="ValidChars"
                                ValidChars="1234567890.">
                            </ajaxToolkit:FilteredTextBoxExtender>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="InsertButton" runat="server" CausesValidation="True" Text="Agregar" ValidationGroup="AgregarNuevoArticulo" OnClick="InsertButton_Click" /></td>
                        <td colspan="2">
                            <asp:ValidationSummary ID="valSumObservaciones" runat="server" ValidationGroup="AgregarNuevoArticulo" DisplayMode="BulletList"
                                HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset>
                <legend>Lista de Artículos</legend>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 30%;">Filtrar por Descripción:
                            <asp:TextBox ID="txtFiltro" runat="server" AutoPostBack="true" ToolTip="Filtrar por Descripción (Presione 'Enter' para buscar)"></asp:TextBox>
                        </td>
                        <td style="width: 70%;">
                            <asp:RadioButtonList ID="rbl_Activo" runat="server" AutoPostBack="True" RepeatDirection="Horizontal">
                                <asp:ListItem Value="True" Selected="True">Activos</asp:ListItem>
                                <asp:ListItem Value="False">Inactivos</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:GridView ID="gv_Aticulos" runat="server" AllowPaging="True" AutoGenerateColumns="False" DataKeyNames="idarticulo"
                                OnRowEditing="gv_Aticulos_RowEditing"
                                OnRowDataBound="gv_Aticulos_RowDataBound"
                                OnRowCreated="gv_Aticulos_RowCreated"
                                OnPageIndexChanging="gv_Aticulos_PageIndexChanging"
                                OnRowUpdated="gv_Aticulos_RowUpdated"
                                OnRowUpdating="gv_Aticulos_RowUpdating"
                                OnRowCommand="gv_Aticulos_RowCommand"
                                DataSourceID="eds_LicitacionGridView" PageSize="25" AllowSorting="True" CellPadding="4" GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" ShowFooter="True">
                                <Columns>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (gv_Aticulos.PageSize * gv_Aticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Categoría" SortExpression="tipo_cat.tipocategoria">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddCatalogo" runat="server" DataSourceID="edsCatalogo" DataTextField="tipocategoria"
                                                DataValueField="idtipocategoria" SelectedValue='<%# Bind("idtipocategoria") %>' AppendDataBoundItems="true">
                                                <asp:ListItem Value="" Text="Sin Dato"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:EntityDataSource ID="edsCatalogo" runat="server" ConnectionString="name=alimentacionEntities"
                                                DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
                                            </asp:EntityDataSource>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1x" runat="server" Text='<%# Bind("tipo_cat.tipocategoria") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Descripción" SortExpression="descripcion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="gvtxtDescripcion" runat="server" Text='<%# Bind("descripcion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="gvlblDescripcion" runat="server" Text='<%# Bind("descripcion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--<asp:BoundField DataField="descripcion" HeaderText="Descripción" SortExpression="descripcion" />--%>

                                    <asp:TemplateField HeaderText="Unidad de Medida" SortExpression="medida">
                                        <%--<EditItemTemplate>
                                            <asp:DropDownList ID="ddMedida" runat="server" DataSourceID="edsMedida" DataTextField="unidad_medida" DataValueField="id" SelectedValue='<%# Bind("idunidadmedida") %>' AppendDataBoundItems="true">
                                                <asp:ListItem Value="" Text="Sin Dato"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:EntityDataSource ID="edsMedida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                                EnableFlattening="False" EntitySetName="medida">
                                            </asp:EntityDataSource>
                                        </EditItemTemplate>--%>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1y" runat="server" Text='<%# Bind("medida.unidad_medida") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="marca" HeaderText="Marca" SortExpression="marca" />
                                    <asp:TemplateField HeaderText="Precio" SortExpression="precio">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtPrecio" Text='<%# Bind("precio") %>' runat="server"></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftxtext_Precio" runat="server" TargetControlID="txtPrecio" FilterMode="ValidChars"
                                                ValidChars="1234567890.">
                                            </ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
<%--                                        <ItemTemplate>
                                            <asp:Label ID="lblPrecio" runat="server" Text='<%# Eval("precio")!=null? (Math.Truncate(Double.Parse(Eval("precio").ToString()))==0 ? 
                                            Eval("precio","{0:F3}") : Eval("precio","{0:F2}")): "$0.00" %>'></asp:Label>
                                        </ItemTemplate>--%>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="Maximo" HeaderText="Máximo" SortExpression="Maximo" />
                                    <asp:BoundField DataField="Minimo" HeaderText="Mínimo" SortExpression="Minimo" />--%>

                                    <asp:TemplateField HeaderText="Gramaje Calculado" SortExpression="gramajeEnBruto">
                                        <EditItemTemplate>
                                            <%--<asp:DropDownList ID="ddClasificacion" runat="server" DataSourceID="edsClasificacion" DataTextField="producto"
                                                DataValueField="idgramaje" SelectedValue='<%# Bind("clasificacion") %>' AppendDataBoundItems="True">
                                                <asp:ListItem Value="" Text="Sin Dato"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:EntityDataSource ID="edsClasificacion" runat="server" ConnectionString="name=alimentacionEntities"
                                                DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_gramaje">
                                            </asp:EntityDataSource>--%>
                                            <asp:TextBox ID="txtGramajeEnBruto" Text='<%# Bind("gramajeEnBruto") %>' runat="server"></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtGramajeEnBruto" FilterMode="ValidChars"
                                                ValidChars="1234567890.">
                                            </ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label ID="Label1" runat="server" Text='<%# Bind("cat_gramaje.producto") %>'></asp:Label>--%>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("gramajeEnBruto") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gramaje Original" SortExpression="gramajeOriginal">
                                        <EditItemTemplate>
                                            <%--<asp:DropDownList ID="ddClasificacion" runat="server" DataSourceID="edsClasificacion" DataTextField="producto"
                                                DataValueField="idgramaje" SelectedValue='<%# Bind("clasificacion") %>' AppendDataBoundItems="True">
                                                <asp:ListItem Value="" Text="Sin Dato"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:EntityDataSource ID="edsClasificacion" runat="server" ConnectionString="name=alimentacionEntities"
                                                DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_gramaje">
                                            </asp:EntityDataSource>--%>
                                            <asp:TextBox ID="txtGramajeOriginal" Text='<%# Bind("gramajeOriginal") %>' runat="server"></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtenderOriginal" runat="server" TargetControlID="txtGramajeOriginal" FilterMode="ValidChars"
                                                ValidChars="1234567890.">
                                            </ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label ID="Label1" runat="server" Text='<%# Bind("cat_gramaje.producto") %>'></asp:Label>--%>
                                            <asp:Label ID="Label1Original" runat="server" Text='<%# Bind("gramajeOriginal") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Proveedor" SortExpression="cat_proveedores.nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedor" runat="server" Text='<%# Bind("cat_proveedores.nombre") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <%--<asp:DropDownList ID="ddlGV_Proveedor" runat="server" AppendDataBoundItems="True" AutoPostBack="true" DataSourceID="eds_Proveedores" DataTextField="nombre" DataValueField="id">
                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                            </asp:DropDownList>--%>
                                    <%-- </EditItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:CheckBoxField DataField="esLicitado" HeaderText="ES LICITADO" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                    <asp:CheckBoxField DataField="activo" HeaderText="ACTIVO" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                    <asp:TemplateField ShowHeader="False">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="True" CommandName="Update" ImageUrl="~/Images/Iconos/Actualizar.png" Text="Actualizar" ToolTip="Actualiza" CommandArgument='<%# Eval("idarticulo") %>' />
                                            &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Cancel" ImageUrl="~/Images/Iconos/Cancelar.png" Text="Cancelar" ToolTip="Cancelar" />
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Edit" ImageUrl="~/Images/Iconos/Editar.png" Text="Editar" ToolTip="Editar" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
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
                            <%--<h4 style="text-align:center;" id="msjSinRegistros" runat="server">SIN REGISTROS</h4>--%>

                            <asp:EntityDataSource ID="eds_LicitacionGridView" runat="server" ConnectionString="name=alimentacionEntities"
                                DefaultContainerName="alimentacionEntities" EnableFlattening="False" EnableInsert="True" EnableUpdate="True"
                                EntitySetName="cat_licitacion" Include="medida,tipo_cat,cat_gramaje,cat_proveedores" AutoGenerateWhereClause="True">
                                <WhereParameters>
                                    <asp:ControlParameter ControlID="ddlCatalogo" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                    <asp:ControlParameter ControlID="ddlAcuerdoSeleccionado" DefaultValue="0" Name="idAcuerdo" PropertyName="SelectedValue" Type="Int32" />
                                    <%--<asp:ControlParameter ControlID="ddlProveedorMaster" DefaultValue="0" Name="idProveedor" PropertyName="SelectedValue" Type="Int32" />--%>
                                    <asp:ControlParameter ControlID="rbl_Licitado" DefaultValue="1" Name="esLicitado" Type="Boolean" />
                                    <asp:ControlParameter ControlID="rbl_Activo" DefaultValue="1" Name="activo" Type="Boolean" />
                                </WhereParameters>
                            </asp:EntityDataSource>
                            <asp:QueryExtender ID="qe_Busqueda" runat="server" TargetControlID="eds_LicitacionGridView">
                                <asp:SearchExpression SearchType="Contains" DataFields="descripcion">
                                    <asp:ControlParameter ControlID="txtFiltro" />
                                </asp:SearchExpression>
                            </asp:QueryExtender>
                        </td>
                    </tr>
                </table>
            </fieldset>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
