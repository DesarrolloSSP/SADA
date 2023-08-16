<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InventarioControl.aspx.cs" Inherits="alimentos.InventarioControl" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <br />

    <table style="width:100%;">
        <tr>
            <td>&nbsp;</td>
            <td align="center">
    <asp:Label ID="Label18" runat="server" Font-Size="XX-Large" ForeColor="#000099" Text="VISUALIZAR INVENTARIO"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>

    <br />  
    <BR />

    <asp:DropDownList ID="ddlDelegacion" runat="server"></asp:DropDownList>

    <br />

    <asp:GridView ID="gdvInventario" runat="server" AllowPaging="True" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsInventario" PageSize="50">
        <Columns>
            <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" />
            <asp:BoundField DataField="cod" HeaderText="cod" SortExpression="cod" />
            <asp:BoundField DataField="inventario_inicial" HeaderText="inventario_inicial" SortExpression="inventario_inicial" />
            <asp:BoundField DataField="inventario_movil" HeaderText="inventario_movil" SortExpression="inventario_movil" />
            <asp:BoundField DataField="fecha_inv_ini" HeaderText="fecha_inv_ini" SortExpression="fecha_inv_ini" />
            <asp:BoundField DataField="delegacion" HeaderText="delegacion" SortExpression="delegacion" />
            <asp:BoundField DataField="cantidad_maxima" HeaderText="cantidad_maxima" SortExpression="cantidad_maxima" />
            <asp:BoundField DataField="cantidad_minima" HeaderText="cantidad_minima" SortExpression="cantidad_minima" />
            <asp:BoundField DataField="fecha_inv_mov" HeaderText="fecha_inv_mov" SortExpression="fecha_inv_mov" />
            <asp:BoundField DataField="cantidad_existir" HeaderText="cantidad_existir" SortExpression="cantidad_existir" />
            <asp:BoundField DataField="tipo_cat" HeaderText="tipo_cat" SortExpression="tipo_cat" />
        </Columns>
    </asp:GridView>
    <br />
    <asp:EntityDataSource ID="edsInventario" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="inventarios">
    </asp:EntityDataSource>
</asp:Content>
