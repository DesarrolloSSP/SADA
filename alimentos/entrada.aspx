<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="entrada.aspx.cs" Inherits="alimentos.entrada" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <table style="width:100%;">
        <tr>
            <td>&nbsp;</td>
            <td >
    <asp:Label ID="Label18" runat="server" Font-Size="XX-Large" ForeColor="#000099" Text="Registro de entradas."></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>

    <br />
    <br />
    Tipo categor&iacute;a:
    <asp:DropDownList ID="ddlTipoCat" runat="server" DataSourceID="edsCatalogo" DataTextField="tipocategoria" DataValueField="idtipocategoria" AutoPostBack="True">
    </asp:DropDownList>
    <asp:EntityDataSource ID="edsCatalogo" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
    </asp:EntityDataSource>
    <asp:EntityDataSource ID="edsMovimiento" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="movimientos" Include="cat_licitacion" OnSelecting="edsMovimiento_Selecting">
    </asp:EntityDataSource>
    <asp:EntityDataSource ID="edsEstadoProducto" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="catalogo" OnSelecting="edsEstadoProducto_Selecting" AutoGenerateWhereClause="True" Where="">
        <WhereParameters>
            <asp:Parameter DefaultValue="2" Name="idtipocatalogo" Type="Int32" />
        </WhereParameters>
    </asp:EntityDataSource>
    <asp:EntityDataSource ID="edsMotivoMovimiento" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EntitySetName="catalogo" Where="" EnableFlattening="False">
        <WhereParameters>
            <asp:Parameter DefaultValue="3" Name="idtipocatalogo" Type="Int32" />
        </WhereParameters>
    </asp:EntityDataSource>
    <asp:EntityDataSource ID="edsTipoMovimiento" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="catalogo" Where="">
        <WhereParameters>
            <asp:Parameter DefaultValue="1" Name="idtipocatalogo" Type="Int32" />
        </WhereParameters>
    </asp:EntityDataSource>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            
            <br />
            <asp:FormView ID="FormView1" runat="server" DataKeyNames="idmovimiento" DataSourceID="edsMovimiento" DefaultMode="Insert" OnItemInserted="FormView1_ItemInserted" OnItemInserting="FormView1_ItemInserting">
                <EditItemTemplate>
                    id:
                    <asp:Label ID="idLabel1" runat="server" Text='<%# Eval("idmovimiento") %>' />
                    <br />
                    id_articulo:
                    <asp:TextBox ID="id_articuloTextBox" runat="server" Text='<%# Bind("idarticulo") %>' />
                    <br />
                    Cantidad:
                    <asp:TextBox ID="cantidadTextBox" runat="server" Text='<%# Bind("cantidad") %>' />
                    <br />
                    Fecha:
                    <asp:TextBox ID="fechaTextBox" runat="server" Text='<%# Bind("fechamovimiento") %>' />
                    <br />
                    Hora:
                    <asp:TextBox ID="horaTextBox" runat="server" Text='<%# Bind("hora") %>' />
                    <br />
                    Estado del producto:
                    <asp:TextBox ID="prod_estadoTextBox" runat="server" Text='<%# Bind("idestadoproducto") %>' />
                    <br />
                    Observación:
                    <asp:TextBox ID="observacionTextBox" runat="server" Text='<%# Bind("observacion") %>' />
                    <br />
                    id_delegacion:
                    <asp:TextBox ID="id_delegacionTextBox" runat="server" Text='<%# Bind("iddelegacion") %>' />
                    <br />
                    id_inventario:
                    <asp:TextBox ID="id_inventarioTextBox" runat="server" Text='<%# Bind("idinventario") %>' />
                    <br />
                    inventario:
                    <asp:TextBox ID="inventarioTextBox" runat="server" Text='<%# Bind("inventario") %>' />
                    <br />
                    <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
                    &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </EditItemTemplate>
                <InsertItemTemplate>
                    <%--id:
            <asp:TextBox ID="idTextBox" runat="server" Text='<%# Bind("id") %>' />
            <br />--%>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlClave" runat="server" DataSourceID="edsLicitacion" DataTextField="CLAVE" DataValueField="idarticulo" AutoPostBack="True" OnSelectedIndexChanged="ddlClave_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlDescripcion" runat="server" DataSourceID="edsLicitacion" DataTextField="DESCRIPCION" DataValueField="idarticulo" AutoPostBack="True" OnSelectedIndexChanged="ddlDescripcion_SelectedIndexChanged">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlTipoCat" EventName="SelectedIndexChanged" />
                            <asp:AsyncPostBackTrigger ControlID="ddlClave" EventName="SelectedIndexChanged" />
                            <asp:AsyncPostBackTrigger ControlID="ddlDescripcion" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <asp:EntityDataSource ID="edsLicitacion" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter=""  Select="" Where=""  Include="medida,tipo_cat">
                        <WhereParameters>
                            <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                        </WhereParameters>
                    </asp:EntityDataSource>
                    <hr />
            <table border="0">
                <tr>
                
                <td class="ProductPropertyLabel">Tipo de movimiento:
                    </td>
                <td class="ProductPropertyValue">
                    
                <asp:DropDownList ID="ddlTipoMovimiento" runat="server" DataTextField="valorcatalogo" DataValueField="idcatalogo" DataSourceID="edsTipoMovimiento"></asp:DropDownList>
                </td>
                
            </tr>
                <tr>
                
                <td class="ProductPropertyLabel">Motivo del movimiento:
                    </td>
                <td class="ProductPropertyValue">
                    
                <asp:DropDownList ID="ddlMotivoMovimiento" runat="server" DataTextField="valorcatalogo" DataValueField="idcatalogo" DataSourceID="edsMotivoMovimiento"></asp:DropDownList>
                </td>
                
            </tr>
            <tr>
                
                <td class="ProductPropertyLabel">Cantidad:</td>
                <td class="ProductPropertyValue">
                <asp:TextBox ID="cantidadTextBox" runat="server" Text='<%# Bind("cantidad") %>' />
                </td>
                
            </tr>
            <tr>
                
                <td class="ProductPropertyLabel">Fecha:
                    </td>
                <td class="ProductPropertyValue">
                <asp:TextBox ID="fechaTextBox" runat="server" Text='<%# Bind("fechamovimiento") %>' />
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="fechaTextBox" TargetControlID="fechaTextBox">
                    </ajaxToolkit:CalendarExtender>
                </td>
                
            </tr>
            <tr>
                
                <td class="ProductPropertyLabel">Hora:                    
</td>
                <td class="ProductPropertyValue">
                <asp:TextBox ID="horaTextBox" runat="server" Text='<%# Bind("hora") %>' />
                </td>
                
            </tr>
            <tr>
                
                <td class="ProductPropertyLabel">Estado del producto:
                    </td>
                <td class="ProductPropertyValue">
                    
                <asp:DropDownList ID="ddlEstadoProducto" runat="server" DataTextField="valorcatalogo" DataValueField="idcatalogo" DataSourceID="edsEstadoProducto"></asp:DropDownList>
                </td>
                
            </tr>
            <tr>
                
                <td class="ProductPropertyLabel">Observaciones:
                    </td>
                <td class="ProductPropertyValue">
                <asp:TextBox ID="observacionTextBox" runat="server" Text='<%# Bind("observacion") %>' />
                </td>
                
            </tr>

            </table>
                    
<hr />                                                                                                   
                                        
                                
                    <br />
                    <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
                    &nbsp;<asp:LinkButton ID="InsertCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </InsertItemTemplate>
                <ItemTemplate>
                    id:
                    <asp:Label ID="idLabel" runat="server" Text='<%# Eval("idmovimiento") %>' />
                    <br />
                    id_articulo:
                    <asp:Label ID="id_articuloLabel" runat="server" Text='<%# Bind("idarticulo") %>' />
                    <br />
                    Cantidad:
                    <asp:Label ID="cantidadLabel" runat="server" Text='<%# Bind("cantidad") %>' />
                    <br />
                    Fecha:
                    <asp:Label ID="fechaLabel" runat="server" Text='<%# Bind("fechamovimiento") %>' />
                    <br />
                    Hora:
                    <asp:Label ID="horaLabel" runat="server" Text='<%# Bind("hora") %>' align="left"/>
                    <br />
                    Estado del producto:
                    <asp:Label ID="prod_estadoLabel" runat="server" Text='<%# Bind("idestadoproducto") %>' align="center"/>
                    <br />
                    Observación:
                    <asp:Label ID="observacionLabel" runat="server" Text='<%# Bind("observacion") %>' align="right"/>
                    <br />
                    id_delegacion:
                    <asp:Label ID="id_delegacionLabel" runat="server" Text='<%# Bind("iddelegacion") %>' />
                    <br />
                    id_inventario:
                    <asp:Label ID="id_inventarioLabel" runat="server" Text='<%# Bind("idinventario") %>' />
                    <br />
                    inventario:
                    <asp:Label ID="inventarioLabel" runat="server" Text='<%# Bind("inventario") %>' />
                    <br />
                    <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" />
                    &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" CommandName="Delete" Text="Delete" />
                    &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" CommandName="New" Text="New" />
                </ItemTemplate>
            </asp:FormView>
            <br />
            <br />
            ENTRADA<br />
            <asp:GridView ID="gvEntrada" runat="server" AutoGenerateColumns="False" DataKeyNames="idmovimiento" DataSourceID="edsMovimiento" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Justify">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    
                    <asp:BoundField DataField="cat_licitacion.CLAVE" HeaderText="Clave" SortExpression="cat_licitacion.CLAVE" ReadOnly="True" />
                    <asp:BoundField DataField="cat_licitacion.DESCRIPCION" HeaderText="Descripción" SortExpression="cat_licitacion.DESCRIPCION" ReadOnly="True" />
                    <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad" ReadOnly="True" />
                    <asp:BoundField DataField="fechamovimiento" HeaderText="Fecha" SortExpression="fechamovimiento" DataFormatString={0:M-dd-yyyy} ReadOnly="True" />
                    
                    <asp:BoundField DataField="idestadoproducto" HeaderText="Estado del producto" SortExpression="idestadoproducto" ReadOnly="True" />
                    <asp:BoundField DataField="observacion" HeaderText="Observaciones" SortExpression="observacion" ReadOnly="True" />
                    
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle Font-Bold="True" ForeColor="White" HorizontalAlign="Center" CssClass="titulotabla" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" HorizontalAlign="Left" VerticalAlign="Middle" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView>
            <br />
            <br />
            INVENTARIO<br />
            <asp:GridView ID="gvInventario" runat="server" AutoGenerateColumns="False" DataKeyNames="idinventario" DataSourceID="edsInventario" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Justify">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <%--<asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" />--%>
                    <%--<asp:BoundField DataField="cod" HeaderText="cod" SortExpression="cod" />--%>
                    <asp:BoundField DataField="cat_licitacion.CLAVE" HeaderText="Clave" SortExpression="idarticulo" ReadOnly="True" />
                    <asp:BoundField DataField="cat_licitacion.DESCRIPCION" HeaderText="Descripción" SortExpression="idarticulo" ReadOnly="True" />
                    <%--<asp:BoundField DataField="inventario_inicial" HeaderText="inventario_inicial" SortExpression="inventario_inicial" />--%>
                    <asp:BoundField DataField="inventariomovil" HeaderText="Inventario" SortExpression="inventariomovil" ReadOnly="True" />
                    <%--<asp:BoundField DataField="fecha_inv_ini" HeaderText="fecha_inv_ini" SortExpression="fecha_inv_ini " DataFormatString={0:M-dd-yyyy} />--%>
                    <%--<asp:BoundField DataField="delegacion" HeaderText="delegacion" SortExpression="delegacion" />--%>
                    <asp:BoundField DataField="cantidadmaxima" HeaderText="Máxima" SortExpression="cantidadmaxima" ReadOnly="True" />
                    <asp:BoundField DataField="cantidadminima" HeaderText="Mínima" SortExpression="cantidadminima" ReadOnly="True" />
                    <%--<asp:BoundField DataField="fecha_inv_mov" HeaderText="fecha_inv_mov" SortExpression="fecha_inv_mov" DataFormatString={0:M-dd-yyyy}/>--%>
                    <%--<asp:BoundField DataField="cantidad_existir" HeaderText="cantidad_existir" SortExpression="cantidad_existir" />--%>
                    <%--<asp:BoundField DataField="tipo_cat" HeaderText="tipo_cat" SortExpression="tipo_cat" />--%>
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#0C1B32" BorderStyle="None" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" HorizontalAlign="Left" VerticalAlign="Middle" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView>
            <asp:EntityDataSource ID="edsInventario" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EntitySetName="inventario" Include="cat_licitacion">
            </asp:EntityDataSource>
        </ContentTemplate>
        
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="FormView1" EventName="ItemInserting" />
        </Triggers>
        
    </asp:UpdatePanel>
</asp:Content>
