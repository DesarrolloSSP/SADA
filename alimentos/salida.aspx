<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="salida.aspx.cs" Inherits="alimentos.salida" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:EntityDataSource ID="edsSalida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="salidas" Include="cat_licitacion">
    </asp:EntityDataSource>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <asp:Label ID="Label1" runat="server" Text="Inventario."></asp:Label>
            <!-- <asp:Label ID="Label3" runat="server" Text="Label">que que</asp:Label> -->
            <asp:GridView ID="gvInventario" runat="server" AutoGenerateColumns="False" DataKeyNames="idinventario" DataSourceID="edsInventario" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" CellPadding="4" ForeColor="#333333" GridLines="None">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" />
                    <asp:BoundField DataField="idmovimiento" HeaderText="idmovimiento" ReadOnly="True" SortExpression="idmovimiento" Visible="False" />
                    <asp:BoundField DataField="idarticulo" HeaderText="idarticulo" SortExpression="idarticulo" Visible ="false"   />
                    <asp:BoundField DataField="cat_licitacion.CLASIFICACION" HeaderText="Clasificación" SortExpression="cat_licitacion.CLASIFICACION" />
                    <asp:BoundField DataField="cat_licitacion.DESCRIPCION" HeaderText="Descripción" SortExpression="cat_licitacion.DESCRIPCION" />                    
                    <asp:BoundField DataField="inventariomovil" HeaderText="Inventario Móvil" SortExpression="inventariomovil" />                    
                    <asp:BoundField DataField="cantidadmaxima" HeaderText="Cant. Máxima" SortExpression="cantidadmaxima" />
                    <asp:BoundField DataField="cantidadminima" HeaderText="Cant. Mínima" SortExpression="cantidadminima" />                    
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle Font-Bold="True" ForeColor="White" HorizontalAlign="Center" CssClass="titulotabla" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" HorizontalAlign="Left" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView>
            <asp:EntityDataSource ID="edsInventario" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="inventario" Include="cat_licitacion">
            </asp:EntityDataSource>
            <asp:FormView ID="FormView1" runat="server" DataKeyNames="idmovimiento" DataSourceID="edsSalida" DefaultMode="Insert" OnItemInserting="FormView1_ItemInserting" AllowPaging="True" EnableViewState="False" OnPageIndexChanging="FormView1_PageIndexChanging">
                <EditItemTemplate>
                    id:
                    <asp:Label ID="idLabel1" runat="server" Text='<%# Eval("idmovimiento") %>' />
                    <br />
                    id_articulo:
                    <asp:TextBox ID="id_articuloTextBox" runat="server" Text='<%# Bind("idarticulo") %>' />
                    <br />
                    cantidad:
                    <asp:TextBox ID="cantidadTextBox" runat="server" Text='<%# Bind("cantidad") %>' />
                    <br />
                    fecha:
                    <asp:TextBox ID="fechaTextBox" runat="server" Text='<%# Bind("fechamovimiento") %>' />
                    <br />
                    hora:
                    <asp:TextBox ID="horaTextBox" runat="server" Text='<%# Bind("hora") %>' />
                    <br />
                    prod_estado:
                    <asp:TextBox ID="prod_estadoTextBox" runat="server" Text='<%# Bind("idestadoproducto") %>' />
                    <br />
                    observacion:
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
                    cat_licitacion:
                    <asp:TextBox ID="cat_licitacionTextBox" runat="server" Text='<%# Bind("cat_licitacion") %>' />
                    <br />
                    <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
                    &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </EditItemTemplate>
                <InsertItemTemplate>
                    <hr />
                    <table border="0">

            <tr>
                <td class="ProductPropertyLabel">Descripci&oacute;n:</td>
                <td class="ProductPropertyValue">
                <asp:DropDownList ID="ddlLicitacion" runat="server" DataSourceID="edsLicitacion" DataTextField="DESCRIPCION" DataValueField="idarticulo" Enabled="False">
                    </asp:DropDownList></td>
                
            </tr>
                 <tr>
                <td class="ProductPropertyLabel">Cantidad:
                    </td>
                <td class="ProductPropertyValue">               
                    <asp:TextBox ID="cantidadTextBox" runat="server" Text='<%# Bind("cantidad") %>' AutoPostBack="True" OnTextChanged="cantidadTextBox_TextChanged" />
                    <asp:RequiredFieldValidator 
                         id="RequiredFieldValidator1" runat="server" 
                         ErrorMessage="Required!" 
                         ControlToValidate="cantidadTextBox" EnableClientScript="false">
                    </asp:RequiredFieldValidator>
                </td>                
            </tr>
                 <tr>
                <td class="ProductPropertyLabel">Fecha:
                    </td>
                <td class="ProductPropertyValue">               
                    <asp:TextBox ID="fechaTextBox" runat="server" Text='<%# Bind("fecha") %>' />
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="fechaTextBox" TargetControlID="fechaTextBox">
                    </ajaxToolkit:CalendarExtender>
                </td>                
            </tr>
                 <tr>
                <td class="ProductPropertyLabel">Estado del producto:
                    </td>
                <td class="ProductPropertyValue">               
                    <asp:TextBox ID="prod_estadoTextBox" runat="server" Text='<%# Bind("prod_estado") %>' />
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
                <td class="ProductPropertyLabel">Observaciones:
                    </td>
                <td class="ProductPropertyValue">               
                    <asp:TextBox ID="observacionTextBox" runat="server" Text='<%# Bind("observacion") %>' />
                </td>                
            </tr>

                   </table>
                    <hr />
                    
                    <asp:EntityDataSource ID="edsLicitacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion">
                    </asp:EntityDataSource>
                    <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
                    &nbsp;<asp:LinkButton ID="InsertCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </InsertItemTemplate>                    
                    
                    <%--id_delegacion:
                    <asp:TextBox ID="id_delegacionTextBox" runat="server" Text='<%# Bind("id_delegacion") %>' />
                    <br />
                    id_inventario:
                    <asp:TextBox ID="id_inventarioTextBox" runat="server" Text='<%# Bind("id_inventario") %>' />
                    <br />
                    inventario:
                    <asp:TextBox ID="inventarioTextBox" runat="server" Text='<%# Bind("inventario") %>' />
                    <br />
                    cat_licitacion:
                    <asp:TextBox ID="cat_licitacionTextBox" runat="server" Text='<%# Bind("cat_licitacion") %>' />
                    <br />--%>
                    
                <ItemTemplate>
                    id:
                    <asp:Label ID="idLabel" runat="server" Text='<%# Eval("id") %>' />
                    <br />
                    id_articulo:
                    <asp:Label ID="id_articuloLabel" runat="server" Text='<%# Bind("id_articulo") %>' />
                    <br />
                    cantidad:
                    <asp:Label ID="cantidadLabel" runat="server" Text='<%# Bind("cantidad") %>' />
                    <br />
                    fecha:
                    <asp:Label ID="fechaLabel" runat="server" Text='<%# Bind("fecha") %>' />
                    <br />
                    hora:
                    <asp:Label ID="horaLabel" runat="server" Text='<%# Bind("hora") %>' />
                    <br />
                    prod_estado:
                    <asp:Label ID="prod_estadoLabel" runat="server" Text='<%# Bind("prod_estado") %>' />
                    <br />
                    observacion:
                    <asp:Label ID="observacionLabel" runat="server" Text='<%# Bind("observacion") %>' />
                    <br />
                    id_delegacion:
                    <asp:Label ID="id_delegacionLabel" runat="server" Text='<%# Bind("id_delegacion") %>' />
                    <br />
                    id_inventario:
                    <asp:Label ID="id_inventarioLabel" runat="server" Text='<%# Bind("id_inventario") %>' />
                    <br />
                    inventario:
                    <asp:Label ID="inventarioLabel" runat="server" Text='<%# Bind("inventario") %>' />
                    <br />
                    cat_licitacion:
                    <asp:Label ID="cat_licitacionLabel" runat="server" Text='<%# Bind("cat_licitacion") %>' />
                    <br />
                    <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" />
                    &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" CommandName="Delete" Text="Delete" />
                    &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" CommandName="New" Text="New" />
                </ItemTemplate>
            </asp:FormView>

            <asp:Label ID="Label2" runat="server" Text="SALIDA"></asp:Label>
            <asp:GridView ID="gvSalida" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" OnSelectedIndexChanged="GridView2_SelectedIndexChanged">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#0C1B32" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
