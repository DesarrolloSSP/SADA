<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Seguimiento.aspx.cs" Inherits="alimentos.Reportes.Seguimiento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Seguimiento" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Búsquedas</legend>
                <table>
                    <tr>
                        <td>Búsqueda por 'Tipo de Seguimiento'
                            <asp:TextBox ID="txtTipoSeg" runat="server" AutoPostBack="true" OnTextChanged="txtTipoSeg_TextChanged"></asp:TextBox>
                        </td>
                        <td>Búsqueda por 'Folio'
                            <asp:TextBox ID="txtFolio" runat="server" AutoPostBack="true" OnTextChanged="txtFolio_TextChanged"></asp:TextBox>
                        </td>
                        <td>
                            Búsqueda por 'Usuario'
                            <asp:TextBox ID="txtUsuario" runat="server" AutoPostBack="true" OnTextChanged="txtUsuario_TextChanged"></asp:TextBox>
                        </td>
                    </tr>
                   <%-- <tr>
                        <td>
                            Visualizar Manual
                            <asp:Button ID="btnManual" runat="server" OnClick="btnManual_Click" />
                        </td>
                    </tr>--%>
                </table>
            </fieldset>
            <fieldset>
                <legend>Historial</legend>

                <asp:EntityDataSource ID="eds_SeguimientoSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False"
                    EntitySetName="seguimientosolicitud" EntityTypeFilter="seguimientosolicitud" Include="solicitud_articulos,tipo_seguimiento,status" OrderBy="it.fechaRegistro DESC">
                </asp:EntityDataSource>

                <asp:GridView ID="gvSegSolicitud" runat="server" AutoGenerateColumns="False" DataKeyNames="idseguimientosolicitud" DataSourceID="eds_SeguimientoSolicitud" GridLines="None"
                    RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                    AllowPaging="true"
                    PageSize="15"
                    OnRowCreated="gvSegSolicitud_RowCreated"
                    OnRowDataBound="gvSegSolicitud_RowDataBound"
                    >
                    <Columns>
                         <asp:TemplateField HeaderText="NO.">
                            <ItemTemplate>
                                <%# (gvSegSolicitud.PageSize * gvSegSolicitud.PageIndex) + (Container.DisplayIndex + 1) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Solicitud - Folio" SortExpression="solicitud_articulos.folio">
                            <ItemTemplate>
                                <asp:Label ID="lblFolio" runat="server" Text='<%# Bind("solicitud_articulos.folio") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />

                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo de Seguimiento" SortExpression="tipo_seguimiento.descripcion">
                            <ItemTemplate>
                                <asp:Label ID="lblTipoDesc" runat="server" Text='<%# Bind("tipo_seguimiento.descripcion") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Estatus" SortExpression="status.descipcion">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("status.descipcion") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                         <asp:BoundField DataField="fechaRegistro" HeaderText="Fecha del Registro" SortExpression="fechaRegistro" ItemStyle-CssClass="ClassPunteado"/>
                       <%-- <asp:BoundField DataField="statusfecha" HeaderText="Fecha del Estatus" SortExpression="statusfecha" ItemStyle-CssClass="ClassPunteado" />--%>
                        <asp:BoundField DataField="UserName" HeaderText="Usuario" SortExpression="UserName" ItemStyle-CssClass="ClassPunteado"/>
                        <asp:BoundField DataField="notas" HeaderText="Notas" SortExpression="notas" ItemStyle-CssClass="ClassPunteado"/>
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
                <br />
               
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
