<%@ Page Title="Administrar Catálogo de Menús" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatMenus_Propuesta.aspx.cs" Inherits="alimentos.Catalogos.AdminCatMenus_Propuesta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_AdminMenus" runat="server">
        <ContentTemplate>
            <ajaxToolkit:TabContainer ID="tabCont_AdminMenus" runat="server"
                ActiveTabIndex="0"
                AutoPostBack="false"
                TabStripPlacement="Top"
                CssClass="ajax__tab_xp"
                ScrollBars="None"
                UseVerticalStripPlacement="true"
                VerticalStripWidth="120px">
                <ajaxToolkit:TabPanel ID="tabPanel_Platillos" runat="server"
                    HeaderText="1- Platillos"
                    Enabled="true"
                    ScrollBars="Auto"
                    OnDemandMode="Once">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="updPanel_Platillos" runat="server">
                            <ContentTemplate>
                                <table style="width: 100%;">
                                    <tr>
                                        <td colspan="5">
                                            <h2 style="text-align: center;">1.- PLATILLOS</h2>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Artículos</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;">Categoría:
                                                            <asp:DropDownList ID="ddlFiltArt_Cat_TPlat" AppendDataBoundItems="true" AutoPostBack="true" runat="server"
                                                                DataSourceID="eds_Categoria" DataTextField="tipocategoria" DataValueField="idtipocategoria"
                                                                OnSelectedIndexChanged="ddlFiltArt_Cat_TPlat_SelectedIndexChanged">
                                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:EntityDataSource ID="eds_Categoria" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat" EntityTypeFilter="tipo_cat">
                                                            </asp:EntityDataSource>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">Proveedor:
                                                            <asp:DropDownList ID="ddlFiltArt_Prov_TPlat" AppendDataBoundItems="true" AutoPostBack="true" runat="server"
                                                                DataSourceID="eds_Proveedor" DataTextField="nombre" DataValueField="id"
                                                                OnSelectedIndexChanged="ddlFiltArt_Prov_TPlat_SelectedIndexChanged">
                                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:EntityDataSource ID="eds_Proveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_proveedores">
                                                            </asp:EntityDataSource>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltArt_Nombre_TPlat" runat="server" OnTextChanged="txtFiltArt_Nombre_TPlat_TextChanged"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_NomArt_TPlat" runat="server" WatermarkText="- Buscar artículo... -"
                                                                TargetControlID="txtFiltArt_Nombre_TPlat" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%; text-align: center;">
                                                            <asp:GridView ID="gvArticulos_TPlat" runat="server" AutoGenerateColumns="False" DataKeyNames="idarticulo" DataSourceID="eds_Articulos"
                                                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                                                PageSize="10">
                                                                <Columns>
                                                                    <asp:BoundField DataField="descripcion" HeaderText="Artículo" SortExpression="descripcion" />
                                                                </Columns>
                                                            </asp:GridView>
                                                            <asp:EntityDataSource ID="eds_Articulos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" 
                                                                EnableFlattening="False" EntitySetName="cat_licitacion" AutoGenerateWhereClause="true">
                                                                <WhereParameters>
                                                                    <asp:ControlParameter ControlID="ddlFiltArt_Cat_TPlat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                                </WhereParameters>
                                                                <%--<WhereParameters>
                                                                    <asp:ControlParameter ControlID="ddlCatalogo" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                                                    <asp:ControlParameter ControlID="ddlProveedorMaster" DefaultValue="0" Name="idProveedor" PropertyName="SelectedValue" Type="Int32" />
                                                                    <asp:ControlParameter ControlID="rbl_Licitado" DefaultValue="1" Name="esLicitado" Type="Boolean" />
                                                                    <asp:ControlParameter ControlID="rbl_Activo" DefaultValue="1" Name="activo" Type="Boolean" />
                                                                </WhereParameters>--%>
                                                            </asp:EntityDataSource>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Art_TPlat" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar Artículo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirar_Art_TPlat" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar Artículo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirarTodos_Art_TPlat" runat="server" ImageUrl="~/Images/Iconos/RetirarTodos.png" ToolTip="Retirar Todos Los Artículos" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 30%;">
                                            <fieldset>
                                                <legend>Integración del Platillo</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 60%; text-align: center;" colspan="2">
                                                            <asp:ListBox ID="listBox_IntegracionPlatillo_TPlat" runat="server" Rows="15"></asp:ListBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_CancelarPlatillo_TPlat" runat="server" ImageUrl="~/Images/Iconos/Cancelar.png" ToolTip="Cancelar Cambios" />
                                                        </td>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_GuardarPlatillo_TPlat" runat="server" ImageUrl="~/Images/Iconos/Guardar.png" ToolTip="Guardar Cambios" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Platillo_TPlat" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Asignar Platillo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">

                                                        <asp:ImageButton ID="imgBtnRetirar_Platillo_TPlat" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Retirar Platillo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirarTodos_Platillo_TPlat" runat="server" ImageUrl="~/Images/Iconos/AsignarTodos.png" ToolTip="Retirar Todos Los Platillos" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Platillos</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltPlat_Contiene_TPlat" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FiltContienePlat_TPlat" runat="server" WatermarkText="- Buscar platillo que contenga... -"
                                                                TargetControlID="txtFiltPlat_Contiene_TPlat" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltPlat_Nombre_TPlat" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FiltNomPlat_TPlat" runat="server" WatermarkText="- Buscar platillo... -"
                                                                TargetControlID="txtFiltPlat_Nombre_TPlat" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%;">
                                                            <asp:GridView ID="gvPlatillos_TPlat" runat="server"></asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tabPabel_Comidas" runat="server"
                    HeaderText="2.- Comidas"
                    Enabled="true"
                    ScrollBars="Auto"
                    OnDemandMode="Once">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="updPanel_Comidas" runat="server">
                            <ContentTemplate>
                                <table style="width: 100%;">
                                    <tr>
                                        <td colspan="5">
                                            <h2 style="text-align: center;">2.- COMIDAS</h2>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Platillos</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltPlat_Contiene_TCom" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FiltContienePlat_TCom" runat="server" WatermarkText="- Buscar platillo que contenga... -"
                                                                TargetControlID="txtFiltPlat_Contiene_TCom" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltPlat_Nombre_TCom" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FiltNomPlat_TCom" runat="server" WatermarkText="- Buscar platillo... -"
                                                                TargetControlID="txtFiltPlat_Nombre_TCom" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%;">
                                                            <asp:GridView ID="gvPlatillos_TCom" runat="server"></asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Platillo_TCom" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar Platillo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">

                                                        <asp:ImageButton ID="imgBtnRetirar_Platillo_TCom" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar Platillo" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirarTodos_Platillo_TCom" runat="server" ImageUrl="~/Images/Iconos/RetirarTodos.png" ToolTip="Retirar Todos Los Platillos" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 30%;">
                                            <fieldset>
                                                <legend>Integración de la Comida</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 60%; text-align: center;" colspan="2">
                                                            <asp:ListBox ID="listBox_IntegracionPlatillo_TCom" runat="server" Rows="15"></asp:ListBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_CancelarPlatillo_TCom" runat="server" ImageUrl="~/Images/Iconos/Cancelar.png" ToolTip="Cancelar Cambios" />
                                                        </td>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_GuardarPlatillo_TCom" runat="server" ImageUrl="~/Images/Iconos/Guardar.png" ToolTip="Guardar Cambios" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Com_TCom" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar Comida" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirar_Com_TCom" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar Comida" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Comidas</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltCom_Nombre_TCom" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_NomCom_TCom" runat="server" WatermarkText="- Buscar comida... -"
                                                                TargetControlID="txtFiltCom_Nombre_TCom" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%; text-align: center;">
                                                            <asp:GridView ID="gvComidas_TCom" runat="server"></asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tabPanel_Menus" runat="server"
                    HeaderText="3.- Menús"
                    Enabled="true"
                    ScrollBars="Auto"
                    OnDemandMode="Once">
                    <ContentTemplate>
                        <asp:UpdatePanel ID="updPanel_Menus" runat="server">
                            <ContentTemplate>
                                <table style="width: 100%;">
                                    <tr>
                                        <td colspan="5">
                                            <h2 style="text-align: center;">3.- MENÚS</h2>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Comidas</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltCom_Nombre_TMenu" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FiltNomCom_TMenu" runat="server" WatermarkText="- Buscar comida... -"
                                                                TargetControlID="txtFiltCom_Nombre_TMenu" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%;">
                                                            <asp:GridView ID="gvComidas_TMenu" runat="server"></asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Comidas_TMenu" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar Comida" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">

                                                        <asp:ImageButton ID="imgBtnRetirar_Comidas_TMenu" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar Comida" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirarTodos_Comidas_TMenu" runat="server" ImageUrl="~/Images/Iconos/RetirarTodos.png" ToolTip="Retirar Todos Las Comidas" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 30%;">
                                            <fieldset>
                                                <legend>Integración del Menú</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center;" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 60%; text-align: center;" colspan="2">
                                                            <asp:ListBox ID="listBox_IntegracionMenu_TMenu" runat="server" Rows="15"></asp:ListBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_CancelarMenu_TMenu" runat="server" ImageUrl="~/Images/Iconos/Cancelar.png" ToolTip="Cancelar Cambios" />
                                                        </td>
                                                        <td style="height: 10%; text-align: center">
                                                            <asp:ImageButton ID="imgBtn_GuardarMenu_TMenu" runat="server" ImageUrl="~/Images/Iconos/Guardar.png" ToolTip="Guardar Cambios" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                        <td style="width: 10%;">
                                            <table style="width: 100%; height: 500px">
                                                <tr>
                                                    <td style="height: 32%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnAsignar_Menu_TMenu" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar Menú" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;">
                                                        <asp:ImageButton ID="imgBtnRetirar_Menu_TMenu" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar Menú" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8%; text-align: center;"></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18%;"></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 25%;">
                                            <fieldset>
                                                <legend>Lista de Menús</legend>
                                                <table style="width: 100%; height: 500px">
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 10%;">
                                                            <asp:TextBox ID="txtFiltMenu_Nombre_TMenu" runat="server"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_NomMenu_TMenu" runat="server" WatermarkText="- Buscar menú... -"
                                                                TargetControlID="txtFiltMenu_Nombre_TMenu" WatermarkCssClass="marcaAgua">
                                                            </ajaxToolkit:TextBoxWatermarkExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 70%; text-align: center;">
                                                            <asp:GridView ID="gvMenu_TMenu" runat="server"></asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
            </ajaxToolkit:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
