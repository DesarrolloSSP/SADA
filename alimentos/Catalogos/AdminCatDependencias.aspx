<%@ Page Title="LISTADO DE DEPENDENCIAS" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatDependencias.aspx.cs" Inherits="alimentos.Catalogos.AdminCatDependencias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Dependencias" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                </tr>
                <tr>
                    <td style="width: 5%;">
                        <asp:Label ID="lblFiltros" runat="server" Text="BUSCAR POR:" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 20%;">
                        <asp:Label ID="lblDepNombre" runat="server" Text="BUSCAR POR NOMBRE:" AssociatedControlID="txtDepNombre" />
                        <br />
                        <asp:TextBox ID="txtDepNombre" runat="server" AutoPostBack="true" OnTextChanged="txtDepNombre_TextChanged" />
                    </td>
                    <td style="width: 20%;">
                        <asp:Label ID="lblFuncion" runat="server" Text="FUNCIÓN:" AssociatedControlID="ddlFuncion" />
                        <br />
                        <%--<asp:DropDownList ID="ddlFuncion" runat="server" AppendDataBoundItems="true" DataSourceID ="edsFuncion"
                            DataTextField="descripcion" DataValueField="id" AutoPostBack="true" OnSelectedIndexChanged="ddlFuncion_SelectedIndexChanged" OnDataBound="ddlFuncion_DataBound">
                            <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:EntityDataSource runat="server" ID="edsFuncion" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                            EnableFlattening="False" EntitySetName="cat_Funcion" EntityTypeFilter="cat_Funcion">
                        </asp:EntityDataSource>--%>

                        <asp:DropDownList ID="ddlFuncion" runat="server" AppendDataBoundItems="true"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlFuncion_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td  style="width: 20%;">
                        <asp:Label ID="lblPrograma" runat="server" Text="PROGRAMA:" AssociatedControlID="ddlPrograma" />
                        <br />
                       <%-- <asp:DropDownList ID="ddlPrograma" runat="server" AppendDataBoundItems="True" DataSourceID="edsPrograma"
                            DataTextField="descripcion" DataValueField="id" AutoPostBack="true" OnSelectedIndexChanged="ddlPrograma_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:EntityDataSource ID="edsPrograma" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                            EnableFlattening="False" EntitySetName="cat_Programa" EntityTypeFilter="cat_Programa">
                        </asp:EntityDataSource>--%>
                        
                         <asp:DropDownList ID="ddlPrograma" runat="server" AppendDataBoundItems="True"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlPrograma_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td style="width: 20%;">
                        <asp:Label ID="lblOrganizacion" runat="server" Text="ORGANIZACIÓN:" AssociatedControlID="ddlOrganizacion" />
                        <br />
                        <%--<asp:DropDownList ID="ddlOrganizacion" runat="server" AppendDataBoundItems="True"  DataSourceID="edsOrganizacion"
                            DataTextField="descripcion" DataValueField="id"  AutoPostBack="true" OnSelectedIndexChanged="ddlOrganizacion_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:EntityDataSource ID="edsOrganizacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                            EnableFlattening="False" EntitySetName="cat_Organizacion" EntityTypeFilter="cat_Organizacion">
                        </asp:EntityDataSource>--%>

                        <asp:DropDownList ID="ddlOrganizacion" runat="server" AppendDataBoundItems="True"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlOrganizacion_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td style="width: 10%;">
                        <asp:Button ID="btnLimpiar" runat="server" Text="QUITAR FILTROS" OnClick="btnLimpiar_Click" />
                    </td>
                    <td style="width: 5%;"></td>
                </tr>
                <tr>
                    <td colspan="7">
                        <hr style="border-color: darkorange; border-width: 3px;" />
                        <asp:EntityDataSource runat="server" ID="edsDependencias" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                            EnableFlattening="False" EntitySetName="cat_Dependencia" EntityTypeFilter="cat_Dependencia" OrderBy="it.descripcion"
                            Include="cat_Funcion, cat_Programa, cat_Organizacion" Where="(it.idFuncion == @idFuncion) OR (it.idPrograma == @idPrograma) OR (it.idOrganizacion == @idOrganizacion)  OR (@idFuncion == 0 AND @idPrograma == 0 AND @idOrganizacion == 0)">
                            <WhereParameters>
                                <asp:ControlParameter ControlID="ddlFuncion" Name="idFuncion" Type="Int32" DefaultValue="0" PropertyName="SelectedValue"  />
                                <asp:ControlParameter ControlID="ddlPrograma" Name="idPrograma" Type="Int32" DefaultValue="0" PropertyName="SelectedValue"  />
                                <asp:ControlParameter ControlID="ddlOrganizacion" Name="idOrganizacion" Type="Int32" DefaultValue="0" PropertyName="SelectedValue"  />
                            </WhereParameters>
                        </asp:EntityDataSource>

                        <asp:QueryExtender ID="qe_buscarDependencia" runat="server" TargetControlID="edsDependencias">
                            <asp:SearchExpression SearchType="Contains" DataFields="descripcion">
                                <asp:ControlParameter ControlID="txtDepNombre" />
                            </asp:SearchExpression>
                        </asp:QueryExtender>
                        
                        <asp:GridView ID="gvDependencias" runat="server" AllowPaging="true" AllowSorting="true" PageSize="15"
                            CellPadding="4" GridLines="Vertical" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" ShowFooter="true"
                            OnRowCreated="gvDependencias_RowCreated" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsDependencias">
                            <Columns>
                                <asp:TemplateField HeaderText="NO.">
                                    <ItemTemplate>
                                        <%# (gvDependencias.PageSize * gvDependencias.PageIndex) + (Container.DisplayIndex + 1) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="descripcion" HeaderText="DEPENDENCIA" SortExpression="descripcion"></asp:BoundField>
                                <asp:TemplateField HeaderText="FUNCIÓN" SortExpression="cat_Funcion.clave">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGVFuncion" runat="server" Text='<%# Eval("cat_Funcion.clave").ToString() + " - " +  Eval("cat_Funcion.descripcion").ToString() %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PROGRAMA" SortExpression="cat_Programa.clave">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGVPrograma" runat="server" Text='<%# Eval("cat_Programa.clave").ToString() + " - " +  Eval("cat_Programa.descripcion").ToString() %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ORGANIZACION" SortExpression="cat_Organizacion.clave">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGVOrganizacion" runat="server" Text='<%# Eval("cat_Organizacion.clave").ToString() + " - " +  Eval("cat_Organizacion.descripcion").ToString() %>' />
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

                        
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
