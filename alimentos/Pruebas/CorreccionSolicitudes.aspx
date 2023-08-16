<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CorreccionSolicitudes.aspx.cs" Inherits="alimentos.Pruebas.CorreccionSolicitudes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanelCorreccion" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Filtros</legend>
                PROVEEDOR:
                <asp:DropDownList ID="ddlProveedorFiltro" runat="server" DataSourceID="eds_Proveedores" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true"
                     OnSelectedIndexChanged="ddlProveedorFiltro_SelectedIndexChanged">
                    <asp:ListItem Text="-MOSTRAR TODAS-" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="-SIN PROVEEDOR-" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:EntityDataSource ID="eds_Proveedores" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                    EnableFlattening="False" EntitySetName="cat_proveedores">
                </asp:EntityDataSource>
            </fieldset>
            <fieldset>
                <legend>¡Todas las solicitudes del mundo!</legend>
                <asp:GridView ID="gvCorreccion" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edes_Solicitud"
                    GridLines="None"
                    RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                    AllowPaging="true"
                    PageSize="10"
                    OnRowCreated="gvCorreccion_RowCreated"
                    OnPageIndexChanged="gvCorreccion_PageIndexChanged"
                    OnRowDataBound="gvCorreccion_RowDataBound">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="folio" HeaderText="Folio" SortExpression="folio" />
                        <asp:BoundField DataField="delegacion" HeaderText="Destino" SortExpression="delegacion" />
                        <asp:BoundField DataField="status" HeaderText="Estatus" SortExpression="status" />
                        <asp:BoundField DataField="userName" HeaderText="Persona que los creó" SortExpression="userName" />
                        <asp:BoundField DataField="fechaCreacion" HeaderText="Fecha de Creación" SortExpression="fechaCreacion" />
                        <asp:BoundField DataField="fechaGuardado" HeaderText="Fecha de Guardado" SortExpression="fechaGuardado" />
                        <asp:TemplateField HeaderText="Total- ARTICULOS_SIN_PROVEEDOR">
                            <ItemTemplate>
                                <asp:Label ID="lblSINP" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total- AVI">
                            <ItemTemplate>
                                <asp:Label ID="lblAVI" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total - CARNES MARS">
                            <ItemTemplate>
                                <asp:Label ID="lblJAROCHO" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total - EL POLLO">
                            <ItemTemplate>
                                <asp:Label ID="lblPOLLO" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Proveedor">
                            <ItemTemplate>
                                <asp:Label ID="lblProveedor" runat="server" Text='<%# Bind("cat_proveedores.nombre") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlProveedor" runat="server" DataSourceID="eds_Proveedores" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                    <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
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
                <asp:EntityDataSource ID="edes_Solicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                    EnableFlattening="False" EntitySetName="solicitud_articulos" EnableUpdate="True"
                    Include="cat_proveedores,solicitud_art_details,solicitud_art_details.cat_licitacion">
                </asp:EntityDataSource>
            </fieldset>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
