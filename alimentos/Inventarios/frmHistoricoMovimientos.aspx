<%@ Page Title="Movimientos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmHistoricoMovimientos.aspx.cs" Inherits="alimentos.Inventario.frmHistoricoMovimientos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">

    <table width='100%'>
        <tr>
            <td width='2%'></td>
            <td width='96%'>
                <!-- Aqui va el contenido-->
                <asp:Panel ID="PanelGral" runat="server" Visible="true">
                    <table>
                        <tr>
                            <td>Delegación</td>
                            <td>
                                <asp:DropDownList ID="ddlDelegacion" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="edsDelegaciones" DataTextField="delegacion" DataValueField="iddelegacion">
                                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                                </asp:DropDownList>
                                <asp:EntityDataSource ID="edsDelegaciones" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones">
                                </asp:EntityDataSource>
                            </td>
                            <td>Folio</td>
                            <td>
                                <asp:TextBox ID="txtFolio" runat="server" CausesValidation="True"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="Button1" runat="server" Text="Buscar" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:GridView ID="gvLoteMovimientos" runat="server" AllowPaging="True" AllowSorting="True"
                        AutoGenerateColumns="False"
                        DataKeyNames="idLotedeMovimientos" DataSourceID="edsLoteMovimientos"
                        OnSelectedIndexChanged="gvLoteMovimientos_SelectedIndexChanged"
                        RowStyle-CssClass="ClassRenglonResultados" GridLines="None"
                        BorderStyle="None" CssClass="ClassRenglon">
                        <Columns>

                            <asp:BoundField DataField="idLotedeMovimientos" HeaderText="idLotedeMovimientos" ReadOnly="True" SortExpression="idLotedeMovimientos" Visible="False" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="cat_personas1.NombrePersona" HeaderText="Entregó" SortExpression="cat_personas1.NombrePersona" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="cat_personas2.NombrePersona" HeaderText="Recibió" SortExpression="cat_personas2.NombrePersona" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="FolioRemision" HeaderText="Folio Remisión" SortExpression="FolioRemision" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Proposito" HeaderText="Próposito" SortExpression="Proposito" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="cat_personas.NombrePersona" HeaderText="Autorizó" SortExpression="cat_personas.NombrePersona" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Username" HeaderText="Usuario" SortExpression="Username" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="iddelegacion" HeaderText="Delegacion" SortExpression="iddelegacion" ItemStyle-CssClass="ClassPunteado" Visible="False">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="catalogo.valorcatalogo" HeaderText="Motivo" SortExpression="catalogo.valorcatalogo" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="catalogo1.valorcatalogo" HeaderText="Tipo" SortExpression="catalogo1.valorcatalogo" ItemStyle-CssClass="ClassPunteado">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="fechapago" HeaderText="Fecha " SortExpression="fechapago" ItemStyle-CssClass="ClassPunteado" Visible="False">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:BoundField DataField="factura" HeaderText="factura" SortExpression="factura" ItemStyle-CssClass="ClassPunteado" Visible="False">
                                <ItemStyle CssClass="ClassPunteado" />
                            </asp:BoundField>
                            <asp:CommandField ShowSelectButton="True" SelectText="Ver" ButtonType="Image" SelectImageUrl="~/Images/Iconos/VerDetalle.png" />
                        </Columns>

                        <RowStyle CssClass="ClassRenglonResultados" />

                    </asp:GridView>
                    <asp:EntityDataSource ID="edsLoteMovimientos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="LotedeMovimientos" Include="catalogo,catalogo1,cat_personas,cat_personas1,cat_personas2">
                    </asp:EntityDataSource>
                    <asp:QueryExtender ID="QueryExtender3" runat="server" TargetControlID="edsLoteMovimientos">
                        <asp:PropertyExpression>
                            <asp:ControlParameter ControlID="ddlDelegacion" PropertyName="SelectedValue" Name="iddelegacion" DbType="Int32" DefaultValue="0" />
                        </asp:PropertyExpression>
                        <asp:SearchExpression SearchType="Contains" DataFields="FolioRemision">
                            <asp:ControlParameter ControlID="txtFolio" DefaultValue="" Name="FolioRemision" />
                        </asp:SearchExpression>


                    </asp:QueryExtender>
                    <%--
                    --%>
                </asp:Panel>

                <asp:Panel ID="PanelD" runat="server" Visible="false">
                    <asp:Button ID="btnVerPanel" runat="server" Text="Regresar" OnClick="btnVerPanel_Click" />
                    <asp:FormView ID="FormView1" runat="server" DataKeyNames="idLotedeMovimientos" DataSourceID="edsLoteMovimientosI" >

                        <ItemTemplate>
                            <table >
                                <tr>
                                    <td>Fecha</td>
                                    <td><asp:TextBox ID="FechaLabel" runat="server" Text='<%# Bind("Fecha") %>' ReadOnly="true" /></td>
                                    <td></td>
                                    <td>Entregó</td>
                                    <td ><asp:TextBox ID="identregoLabel" runat="server" Text='<%# Bind("cat_personas1.NombrePersona") %>' ReadOnly="true" /></td>
                                    
                                </tr>                               
                                <tr>
                                    <td>Recibió:</td>
                                    <td>
                                        <asp:TextBox ID="idrecibioLabel" runat="server" Text='<%# Bind("cat_personas2.NombrePersona") %>' ReadOnly="true" /></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Folio Remisión</td>
                                    <td>
                                        <asp:TextBox ID="FolioRemisionLabel" runat="server" Text='<%# Bind("FolioRemision") %>' ReadOnly="true" />
                                    </td>
                                    <td></td>
                                    <td>Propósito</td>
                                    <td>
                                        <asp:TextBox ID="PropositoLabel" runat="server" Text='<%# Bind("Proposito") %>' ReadOnly="true" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Autorizó</td>
                                    <td>
                                        <asp:TextBox ID="idautorizoLabel" runat="server" Text='<%# Bind("cat_personas.NombrePersona") %>' ReadOnly="true" />
                                    </td>
                                    <td></td>
                                    <td>Usuario</td>
                                    <td>
                                        <asp:TextBox ID="UsernameLabel" runat="server" Text='<%# Bind("Username") %>' ReadOnly="true" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Delegación</td>
                                    <td>
                                        <asp:TextBox ID="iddelegacionLabel" runat="server" Text='<%# Bind("delegaciones.delegacion") %>' ReadOnly="true" />
                                    </td>
                                    <td>&nbsp;</td>
                                    <td>Motivo</td>
                                    <td>
                                        <asp:TextBox ID="idmotivomovimientoLabel" runat="server" Text='<%# Bind("catalogo1.valorcatalogo") %>' ReadOnly="true" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Tipo</td>
                                    <td>
                                        <asp:TextBox ID="idtipomovimientoLabel" runat="server" Text='<%# Bind("catalogo.valorcatalogo") %>' ReadOnly="true" />
                                    </td>
                                    <td>&nbsp;</td>
                                    <td>Fecha Pago</td>
                                    <td>
                                        <asp:TextBox ID="fehcapagoLabel" runat="server" Text='<%# Bind("fechapago") %>' ReadOnly="true" />
                                    </td>
                                </tr>
                            </table>

                        </ItemTemplate>
                    </asp:FormView>
                    <br />

                    <asp:EntityDataSource ID="edsLoteMovimientosI" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False"
                        EntitySetName="LotedeMovimientos" Include="catalogo,catalogo1,cat_personas,cat_personas1,cat_personas2,delegaciones">
                    </asp:EntityDataSource>
                    <asp:QueryExtender ID="QueryExtender1" runat="server" TargetControlID="edsLoteMovimientosI">
                        <asp:PropertyExpression>
                            <asp:ControlParameter ControlID="gvLoteMovimientos" DefaultValue="0" PropertyName="SelectedValue" Name="idLotedeMovimientos" DbType="Int32" />
                        </asp:PropertyExpression>
                    </asp:QueryExtender>
                    <br />
                    <asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="False" DataKeyNames="idmovimiento"
                        DataSourceID="edsMovimientos" RowStyle-CssClass="ClassRenglonResultados" GridLines="None"
                        BorderStyle="None" CssClass="ClassRenglon">
                        <Columns>
                            <asp:BoundField DataField="idmovimiento" HeaderText="idmovimiento" ReadOnly="True" SortExpression="idmovimiento" Visible="false" />
                            <asp:BoundField DataField="cat_licitacion.descripcion" HeaderText="Artículo" SortExpression="cat_licitacion.descripcion" />
                            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad" />
                            <asp:BoundField DataField="fechamovimiento" HeaderText="Fecha" SortExpression="fechamovimiento" Visible="False" />
                            <asp:BoundField DataField="hora" HeaderText="Hora" SortExpression="hora" />
                            <asp:BoundField DataField="catalogo.valorcatalogo" HeaderText="Estado" SortExpression="catalogo.valorcatalogo" />
                            <asp:BoundField DataField="observacion" HeaderText="Observación" SortExpression="observacion" />
                            <asp:BoundField DataField="idinventario" HeaderText="idinventario" SortExpression="idinventario" Visible="false" />
                            <asp:BoundField DataField="fecharegistro" HeaderText="fecharegistro" SortExpression="fecharegistro" Visible="False" />
                            <asp:BoundField DataField="idLotedeMovimientos" HeaderText="idLotedeMovimientos" SortExpression="idLotedeMovimientos" Visible="False" />
                        </Columns>
                        <HeaderStyle CssClass="titulotabla" />
                    </asp:GridView>
                    <asp:EntityDataSource ID="edsMovimientos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                        EnableFlattening="False" EntitySetName="movimientos" Include="cat_licitacion,cat_licitacion.cat_gramaje">
                    </asp:EntityDataSource>
                    <asp:QueryExtender ID="QueryExtender2" runat="server" TargetControlID="edsMovimientos">
                        <asp:PropertyExpression>
                            <asp:ControlParameter ControlID="gvLoteMovimientos" DefaultValue="0" PropertyName="SelectedValue" Name="idLotedeMovimientos" DbType="Int32" />
                        </asp:PropertyExpression>
                    </asp:QueryExtender>

                </asp:Panel>

            </td>
            <td width='2%'></td>
        </tr>
    </table>




</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
