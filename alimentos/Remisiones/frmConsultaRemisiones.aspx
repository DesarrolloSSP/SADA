<%@ Page Title="Consulta de Remisiones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmConsultaRemisiones.aspx.cs" Inherits="alimentos.Remisiones.frmConsultaRemisiones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 67px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <table>
        <tr>
            <td class="auto-style1">Filtrar por Delegación:</td>
            <td class="auto-style1">
                <asp:DropDownList ID="ddlDelegacion" runat="server" DataSourceID="edsDelegacion" DataTextField="delegacion" DataValueField="delegacion">
                </asp:DropDownList>
                <asp:EntityDataSource ID="edsDelegacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones">
                </asp:EntityDataSource>
            </td>

            <td class="auto-style1">Filtrar por Folio:</td>
            <td class="auto-style1">
                <asp:TextBox ID="txtFiltroFolio" runat="server"></asp:TextBox>
            </td>

            <td class="auto-style1">Filtrar por Factura:</td>
            <td class="auto-style1">
                <asp:TextBox ID="txtFiltroFactura" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" />
            </td>
        </tr>
        </table>

    <asp:GridView ID="gvRemisiones" runat="server" AutoGenerateColumns="False" DataSourceID="edsRemisiones" DataKeyNames="idLotedeMovimientos" OnSelectedIndexChanged="gvRemisiones_SelectedIndexChanged" CssClass="ClassRenglon" GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None">
        <Columns>
            <asp:BoundField DataField="idLotedeMovimientos" HeaderText="idLotedeMovimientos" ReadOnly="True" SortExpression="idLotedeMovimientos" Visible="False" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:TemplateField HeaderText="Delegación">
                <EditItemTemplate>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                </ItemTemplate>
                <ItemStyle CssClass="ClassPunteado" />
            </asp:TemplateField>
            <asp:BoundField DataField="FolioRemision" HeaderText="Folio Remision" ReadOnly="True" SortExpression="FolioRemision" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="Proposito" HeaderText="Propósito" ReadOnly="True" SortExpression="Proposito" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="Fecha" DataFormatString="{0:d}" HeaderText="Fecha" ReadOnly="True" SortExpression="Fecha" Visible="False" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="Username" HeaderText="Usuario" ReadOnly="True" SortExpression="Username" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:TemplateField HeaderText="Fecha Pago" SortExpression="fechapago" ItemStyle-CssClass="ClassPunteado">
                <EditItemTemplate>
                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("fechapago", "{0:d}") %>'></asp:TextBox>

                    <ajaxToolkit:CalendarExtender ID="TextBox1_CalendarExtender" runat="server" Enabled="True" TargetControlID="TextBox1">
                    </ajaxToolkit:CalendarExtender>

                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("fechapago", "{0:d}") %>'></asp:Label>
                </ItemTemplate>

                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:TemplateField>
            <asp:BoundField DataField="factura" HeaderText="Factura" SortExpression="factura" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:TemplateField ShowHeader="False">
                <EditItemTemplate>
                    <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="True" CommandName="Update" ImageUrl="~/Images/Iconos/Guardar.png" Text="Update" ToolTip ="Guardar" />
                    &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Cancel" ImageUrl="~/Images/Iconos/Cancelar.png" Text="Cancel" ToolTip ="Cancelar"/>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Edit" ImageUrl="~/Images/Iconos/Editar.png" Text="Edit" ToolTip ="Editar" />
                    &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Select" ImageUrl="~/Images/Iconos/VerDetalle.png" Text="Detalle"  ToolTip ="Ver Detalle"/>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

        <RowStyle CssClass="ClassRenglonResultados"></RowStyle>

        <SelectedRowStyle BackColor="#99CCFF" />
    </asp:GridView>
    <asp:EntityDataSource ID="edsRemisiones" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="LotedeMovimientos" OnSelecting="edsRemisiones_Selecting" EnableUpdate="True" Include="delegaciones" AutoGenerateWhereClause="True" EntityTypeFilter="" Select="" Where="">
        <WhereParameters>
            <asp:Parameter DefaultValue="1" Name="idtipomovimiento" Type="Int32" />
        </WhereParameters>
    </asp:EntityDataSource>
    <br />
    <asp:QueryExtender ID="qeRemisiones" runat="server" TargetControlID="edsRemisiones">
        <asp:SearchExpression DataFields="delegaciones.delegacion" SearchType="Contains">
            <asp:ControlParameter ControlID="ddlDelegacion" Type="String" />
        </asp:SearchExpression>
        <asp:SearchExpression DataFields="FolioRemision" SearchType="Contains">
            <asp:ControlParameter ControlID="txtFiltroFolio" Type="String" />
        </asp:SearchExpression>
        <asp:SearchExpression DataFields="factura" SearchType="Contains">
            <asp:ControlParameter ControlID="txtFiltroFactura" Type="String" />
        </asp:SearchExpression>
    </asp:QueryExtender>


    <asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="False" DataKeyNames="idmovimiento" DataSourceID="edsMovimientos" OnSelectedIndexChanged="gvMovimientos_SelectedIndexChanged" CssClass="ClassRenglon" GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None">
        <Columns>
            <asp:BoundField DataField="idmovimiento" HeaderText="idmovimiento" ReadOnly="True" SortExpression="idmovimiento" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="idarticulo" HeaderText="idarticulo" SortExpression="idarticulo" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="fechamovimiento" HeaderText="fechamovimiento" SortExpression="fechamovimiento" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="hora" HeaderText="hora" SortExpression="hora" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="idestadoproducto" HeaderText="idestadoproducto" SortExpression="idestadoproducto" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="observacion" HeaderText="Observacion" SortExpression="observacion" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="idinventario" HeaderText="idinventario" SortExpression="idinventario" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="fecharegistro" HeaderText="fecharegistro" SortExpression="fecharegistro" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="idLotedeMovimientos" HeaderText="idLotedeMovimientos" SortExpression="idLotedeMovimientos" Visible="False" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cat_licitacion.descripcion" HeaderText="Producto" SortExpression="cat_licitacion.descripcion" Visible="True" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cat_licitacion.cat_gramaje.producto" HeaderText="Gramaje" SortExpression="cat_licitacion.cat_gramaje.producto" Visible="True" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cat_licitacion.cat_gramaje.gramajes" HeaderText=" " SortExpression="cat_licitacion.cat_gramaje.gramajes" Visible="True" />
        </Columns>
        <HeaderStyle CssClass="titulotabla" />
    </asp:GridView>
    <asp:EntityDataSource ID="edsMovimientos" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities"
        DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="movimientos" Where="" Include="cat_licitacion, cat_licitacion.cat_gramaje">
        <WhereParameters>
            <asp:ControlParameter ControlID="gvRemisiones" DbType="Int32" DefaultValue="0" Name="idLotedeMovimientos" PropertyName="SelectedValue" />
        </WhereParameters>
    </asp:EntityDataSource>
    <br />
    <br />
</asp:Content>
