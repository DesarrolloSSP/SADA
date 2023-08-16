<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatMenus.aspx.cs" Inherits="alimentos.Catalogos.AdminCatMenus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../Scripts/jquery-1.8.2.min.js"></script>
    <script src="../Scripts/jquery-ui-1.8.24.min.js"></script>
    <%-- <link rel="stylesheet" href="/Content/themes/base/jquery.ui.autocomplete.css" /> --%>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery.ui.autocomplete.css") %>" />
    <%-- <link rel="stylesheet" href="/Content/themes/base/jquery-ui.css" /> --%>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery-ui.css") %>" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <%-- <asp:UpdateProgress ID="updPanProg_Menus" runat="server" AssociatedUpdatePanelID="updPanel_AdminCatMenu">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Espere por favor...</h1>
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_AdminMenus" runat="server" TargetControlID="updPanel_AdminCatMenu">
                <Animations>
                  <OnUpdating>
                      <Sequence>
                      <FadeOut Duration=".3" Fps="30" />
                    </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                       <Sequence>
                      <FadeIn Duration=".3" Fps="30" />
                    </Sequence>
                  </OnUpdated>
                </Animations>
            </ajaxToolkit:UpdatePanelAnimationExtender>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>

    <asp:UpdatePanel ID="updPanel_AdminCatMenu" runat="server">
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

            <%--<asp:Panel ID="pnl_msjConfirmElimMenu" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msjConfirmElimMenu" runat="server" Text="¿Está seguro de eliminar el menú? Se eliminarán todos los registros del mismo, no podrá revertirse."></asp:Label>
                <hr />
                <asp:Button ID="btn_OkConfirm" runat="server" Text="Eliminar" />
                <asp:Button ID="btn_CancelarConfirm" runat="server" Text="Cancelar" />
            </asp:Panel>--%>




            <table style="width: 100%;">
                <tr>
                    <td style="width: 40%; height: 100%;">
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Administración de Menú</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>Acuerdo:<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlAcuerdo" Display="Dynamic" EnableClientScript="True"
                                        InitialValue="0" ErrorMessage="Acuerdo" ForeColor="DarkRed" ValidationGroup="nuevoMenu" Text="*" />
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlAcuerdo" runat="server" DataSourceID="eds_Acuerdo" DataTextField="descripcion" DataValueField="id"
                                            AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlAcuerdo_SelectedIndexChanged" ValidationGroup="nuevoMenu">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="eds_Acuerdo" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities" EnableFlattening="False" EntitySetName="cat_acuerdo" EntityTypeFilter="cat_acuerdo"></asp:EntityDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%;">Buscar:</td>
                                    <td style="width: 70%;">
                                        <asp:TextBox ID="txtBuscarMenu" runat="server" Width="200px" AutoPostBack="true"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_Busqueda" runat="server" TargetControlID="txtBuscarMenu" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre-" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <hr style="border-color: darkorange; border-width: 3px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:HiddenField ID="hfId" runat="server" Value="0" />
                                        <asp:EntityDataSource ID="eds_Menus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                            EnableDelete="True" EnableFlattening="False" EnableUpdate="True" EntitySetName="cat_menu" EntityTypeFilter="cat_menu"
                                            OrderBy="it.descripcion" Where="it.idAcuerdo == @idAcuerdo">
                                            <WhereParameters>
                                                <asp:ControlParameter ControlID="ddlAcuerdo" Name="idAcuerdo" DbType="Int32" DefaultValue="0" Direction="InputOutput" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>

                                        <asp:QueryExtender ID="qe_BusquedaMenu" runat="server" TargetControlID="eds_Menus">
                                            <asp:SearchExpression SearchType="Contains" DataFields="descripcion">
                                                <asp:ControlParameter ControlID="txtBuscarMenu" />
                                            </asp:SearchExpression>
                                        </asp:QueryExtender>

                                        <asp:GridView ID="GVMenus" runat="server" DataKeyNames="idMenu" DataSourceID="eds_Menus" PageSize="10"
                                            GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None"
                                            CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                                            OnRowCreated="GVMenus_RowCreated"
                                            OnRowCommand="GVMenus_RowCommand"
                                            OnRowDataBound="GVMenus_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="NO.">
                                                    <ItemTemplate>
                                                        <%# (GVMenus.PageSize * GVMenus.PageIndex) + (Container.DisplayIndex + 1) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Nombre" SortExpression="descripcion">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtNombreEdit" runat="server" Text='<%# Bind("descripcion") %>' Width="200px"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfv_EditMenu" runat="server" ControlToValidate="txtNombreEdit" Display="Dynamic" EnableClientScript="True"
                                                            InitialValue="" ErrorMessage="Nombre" ForeColor="DarkRed" ValidationGroup="editMenu" Text="*" />
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombre" runat="server" Text='<%# Bind("descripcion") %>' Width="200px"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField ShowHeader="false">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="false" CommandName="VisualizarArticulos" Text="Ver Artículos" ToolTip="Ver / Editar Artículos" ImageUrl="~/Images/Iconos/Solicitud2.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ShowHeader="False">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="LinkButton2" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Cambiar nombre del menú" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                        <%--<asp:ImageButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="EliminarFila" Text="Eliminar" ToolTip="Eliminar Menú Seleccionado" ImageUrl="~/Images/Iconos/Eliminar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>--%>

                                                        <%--<ajaxToolkit:ConfirmButtonExtender ID="cbe_eliminar" runat="server"
                                                            TargetControlID="LinkButton1"
                                                            DisplayModalPopupID="mpe_msjConfirmEliminar" />
                                                        <ajaxToolkit:ModalPopupExtender ID="mpe_msjConfirmEliminar" runat="server" PopupControlID="pnl_msjConfirmElimMenu" OkControlID="btn_OkConfirm" CancelControlID="btn_CancelarConfirm" TargetControlID="LinkButton1" BackgroundCssClass="modalBackground">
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
                                                        </ajaxToolkit:ModalPopupExtender>--%>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField ShowHeader="False">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="true" ValidationGroup="editMenu" Text="Actualizar" ToolTip="Actualizar Artículo Seleccionado" OnClick="imgbtnActualizarMenu_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                        <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelarMenu_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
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
                                                                        <asp:DropDownList ToolTip="Ir A..." ID="ddlSelectorMenu" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSelectorMenu_SelectedIndexChanged" Width="50px">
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
                                            <RowStyle CssClass="ClassRenglonResultados" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <hr style="border-color: darkorange; border-width: 3px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%;">
                                        <asp:Label ID="lblNuevoMenu" runat="server"> Nuevo Menú:</asp:Label>
                                        <asp:RequiredFieldValidator ID="rfv_NuevoMenu" runat="server" ControlToValidate="txtNuevoMenu" Display="Dynamic" EnableClientScript="True"
                                            InitialValue="" ErrorMessage="Nombre" ForeColor="DarkRed" ValidationGroup="nuevoMenu" Text="*" />
                                    </td>
                                    <td style="width: 70%;">
                                        <asp:TextBox ID="txtNuevoMenu" runat="server" Width="200px" ValidationGroup="nuevoMenu"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_NuevoMenu" runat="server" TargetControlID="txtNuevoMenu" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre-" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%;">
                                        <asp:Label ID="Label1" runat="server"> ¿Se reducirá? (%):</asp:Label>
                                    </td>
                                    <td style="width: 70%;">
                                        <asp:RadioButtonList ID="rblReduccion" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblReduccion_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="0" Text="No"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Sí"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <br />
                                        <asp:TextBox ID="txtCantReduccion" runat="server" TextMode="Number"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtCantReduccion" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Porcentaje-" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%;">
                                        <asp:ImageButton ID="imbtn_AgregarMenu" runat="server" CausesValidation="True" Text="Agregar menú" ToolTip="Agregar Menú"
                                            ValidationGroup="nuevoMenu" ImageUrl="~/Images/Iconos/Agregar.png" OnClick="imbtn_AgregarMenu_Click"></asp:ImageButton>
                                    </td>
                                    <td style="width: 70%;">
                                        <asp:Label ID="lblMsjNM" runat="server" ForeColor="Red" Font-Size=".8em"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td style="width: 60%;">
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Agregar Artículos</legend>
                            <script type="text/javascript">
                                function IniciarAutocomplete_NA_Clave() {
                                    $(document).ready(function () {
                                        $("[id*='txtClaveArticulo']").autocomplete({
                                            source: function (request, response) {
                                                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                                $.ajax({
                                                    url: "AdminCatMenus.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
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
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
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
                                                $.ajax({
                                                    url: "AdminCatMenus.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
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
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
                                                $("[id*='txtObservacion']:text").val("");
                                            },
                                            minLength: 2
                                        });
                                    });
                                }
                            </script>
                            <table style="width: 100%;">
                                <tr>
                                    <td colspan="6" style="text-align: center;">
                                        <h3>
                                            <asp:Label ID="lblNombreDelMenu" runat="server" Text=""></asp:Label>
                                        </h3>
                                        <hr style="border-color: darkorange; border-width: 3px;" id="idHrMenu" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center; width: 10%;">CONCEPTO</td>
                                    <td style="text-align: center; width: 20%;">
                                        <asp:DropDownList ID="ddlTipoCat" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="eds_TipoCategoria" DataTextField="tipocategoria" DataValueField="idtipocategoria"
                                            OnSelectedIndexChanged="ddlTipoCat_SelectedIndexChanged">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:EntityDataSource ID="eds_TipoCategoria" runat="server" ConnectionString="name=alimentacionEntities"
                                            DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
                                        </asp:EntityDataSource>
                                    </td>
                                    <td></td>
                                    <td style="text-align: center; width: 10%;"></td>
                                    <td style="text-align: center; width: 10%;"></td>
                                    <td colspan="4">
                                        <asp:ValidationSummary ID="valSumObservacionesArticulo" runat="server" ValidationGroup="nuevoArticulo" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:"
                                            ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                    </td>
                                </tr>
                            </table>
                            <asp:HiddenField ID="hidArtf" runat="server" />
                            <asp:EntityDataSource ID="eds_MenuArticulos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="menu_articulos"
                                Include="cat_licitacion,cat_licitacion.tipo_cat,cat_licitacion.medida"
                                Where="it.idMenu == @idMenu AND (it.cat_licitacion.idtipocategoria== @idtipocategoria OR @idtipocategoria== 0)" OrderBy="it.cat_licitacion.descripcion ASC">
                                <WhereParameters>
                                    <asp:SessionParameter SessionField="idMenuSeleccionado" DefaultValue="0" Type="Int32" Name="idMenu" Direction="InputOutput" />
                                    <%--<asp:ControlParameter ControlID="hfId" DefaultValue="0" Name="idMenu" PropertyName="Value" Type="Int32" />--%>
                                    <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                </WhereParameters>
                            </asp:EntityDataSource>
                            <asp:FormView ID="fvAgregarArticulo" runat="server" Width="100%" DataKeyNames="idMenu_Articulos" DataSourceID="eds_MenuArticulos" DefaultMode="Insert"
                                OnItemInserted="fvAgregarArticulo_ItemInserted"
                                OnItemInserting="fvAgregarArticulo_ItemInserting"
                                OnLoad="fvAgregarArticulo_Load"
                                OnDataBound="fvAgregarArticulo_DataBound">
                                <InsertItemTemplate>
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
                                            <asp:RequiredFieldValidator ID="rfv_Gramaje" runat="server" ControlToValidate="txt_GramajeArticulo" Display="Dynamic" EnableClientScript="True"
                                                InitialValue="" ErrorMessage="Gramaje" ForeColor="DarkRed" ValidationGroup="nuevoArticulo" Text="*" />
                                            <td style="width: 10%; text-align: center;">V.U.
                                                <asp:RequiredFieldValidator ID="rfv_VU" runat="server" ControlToValidate="txtVU" Display="Dynamic" EnableClientScript="True"
                                                    InitialValue="" ErrorMessage="Veces a Utilizar" ForeColor="DarkRed" ValidationGroup="nuevoArticulo" Text="*" />
                                            </td>
                                            <td style="width: 20%; text-align: center;">OBSERVACIONES</td>
                                            <td style="width: 5%; text-align: center;" rowspan="2">
                                                <asp:ImageButton ID="imbtn_Agregar" runat="server" CausesValidation="True" Text="Agregar artículo" ToolTip="Agregar Artículo" CommandName="Insert"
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
                                                <asp:TextBox ID="txt_GramajeArticulo" runat="server"></asp:TextBox>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtVU" runat="server" Text='<%# Bind("uv") %>' Width="50" />
                                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtVU" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("observacion") %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </InsertItemTemplate>
                            </asp:FormView>


                            <asp:GridView ID="GVArticulos" runat="server"
                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                PageSize="15" AutoGenerateColumns="False" DataKeyNames="idMenu_Articulos" DataSourceID="eds_MenuArticulos"
                                OnRowDeleting="GVArticulos_RowDeleting"
                                OnRowDataBound="GVArticulos_RowDataBound"
                                OnRowCommand="GVArticulos_RowCommand"
                                OnRowCreated="GVArticulos_RowCreated"
                                OnRowUpdating="GVArticulos_RowUpdating"
                                OnRowUpdated="GVArticulos_RowUpdated">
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
                                    <asp:TemplateField HeaderText="GRAMAJE" SortExpression="gramajeEnBruto">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtGramajeEditMenu" runat="server" Text='<%# Bind("gramajeEnBruto") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender_editGram" runat="server" TargetControlID="txtGramajeEditMenu" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                            <%--<asp:Label ID="lblGramajeMenu" runat="server" Text='<%# Eval("gramajeEnBruto")==null? "S/G" : Eval("gramajeEnBruto")  %>'></asp:Label>--%>
                                            <asp:Label ID="lblGramajeCatalogo" runat="server" Text='<%# Eval("cat_licitacion.gramajeEnBruto")==null? "S/G" : Eval("cat_licitacion.gramajeEnBruto")  %>'></asp:Label>
                                            <%-- A PARTIR DEL ACUERDO 2017, EL GRAMAJE DEL ARTÍCULO PRESENTE EN EL MENÚ NO NECESARIAMENTE SERÁ IGUAL AL GRAMAJE DEL MISMO ARTÍCULO PRESENTE EN EL CATÁLOGO DE ARTÍCULOS, POR LO QUE LA EDICIÓN SERÁ PERMISIBLE A PARTIR DEL ACUERDO 2017 PARA 'ARRIBA' (PREVINIENDO EL 2018 Y DEMÁS AÑOS), LOS DEMÁS MOSTRARÁN GRAMAJES DE LOS ARTÍCULOS DEL CATÁLOGO --%>
                                            <%--<asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("cat_licitacion.gramajeEnBruto")==null? "S/G" : Eval("cat_licitacion.gramajeEnBruto")  %>'></asp:Label>--%>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGramajeMenu" runat="server" Text='<%# Eval("gramajeEnBruto")==null? "S/G" : Eval("gramajeEnBruto")  %>'></asp:Label>
                                            <asp:Label ID="lblGramajeCatalogo" runat="server" Text='<%# Eval("cat_licitacion.gramajeEnBruto")==null? "S/G" : Eval("cat_licitacion.gramajeEnBruto")  %>'></asp:Label>
                                            <%-- A PARTIR DEL ACUERDO 2017, EL GRAMAJE DEL ARTÍCULO PRESENTE EN EL MENÚ NO NECESARIAMENTE SERÁ IGUAL AL GRAMAJE DEL MISMO ARTÍCULO PRESENTE EN EL CATÁLOGO DE ARTÍCULOS, POR LO QUE LA VISUALIZACIÓN DE MENÚS DEL ACUERDO 2017 PARA 'ARRIBA' (PREVINIENDO EL 2018 Y DEMÁS AÑOS) SERÁ POR EL GRAMAJE GUARDADO EN EL MENÚ, LOS DEMÁS MOSTRARÁN GRAMAJES DE LOS ARTÍCULOS DEL CATÁLOGO --%>
                                            <%--<asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("cat_licitacion.gramajeEnBruto")==null? "S/G" : Eval("cat_licitacion.gramajeEnBruto")  %>'></asp:Label>--%>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="V.U." SortExpression="uv">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtUVEdit" runat="server" Text='<%# Bind("uv") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender_editVU" runat="server" TargetControlID="txtUVEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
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
                                            <asp:ImageButton ID="imgbtnActualizarArticulo" runat="server" CausesValidation="false" Text="Actualizar" ToolTip="Actualizar Artículo Seleccionado" OnClick="imgbtnActualizarArticulo_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                            <asp:ImageButton ID="imgbtnCancelarArticulo" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelarArticulo_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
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
                                                            <asp:DropDownList ToolTip="Ir A..." ID="ddlSelectorArticulo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSelectorArticulo_SelectedIndexChanged" Width="50px">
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
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
