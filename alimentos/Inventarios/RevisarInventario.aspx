<%@ Page Title="Revisar Inventario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RevisarInventario.aspx.cs" Inherits="alimentos.Inventarios.RevisarInventario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 50%;">
        <table>
            <tr>
                <td>Seleccionar Delegación:</td>
                <td>
                    <asp:DropDownList ID="ddlDelegaciones" runat="server" DataSourceID="edsDelegaciones" DataTextField="delegacion" DataValueField="delegacion" AutoPostBack="true"></asp:DropDownList>
                </td>
                <td>Filtrar por Concepto:</td>
                <td>
                    <asp:TextBox ID="txtFiltroConcepto" runat="server"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtFiltroConcepto" InvalidChars="<!>=*¿?{}[]" FilterMode="InvalidChars"></ajaxToolkit:FilteredTextBoxExtender>
                </td>
                <td>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" /></td>
            </tr>
        </table>
    </div>
    <asp:EntityDataSource ID="edsDelegaciones" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones"></asp:EntityDataSource>

    <asp:GridView ID="GVInventario" runat="server" AutoGenerateColumns="False" DataKeyNames="idinventario" DataSourceID="edsInventario"
        GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon">
        <Columns>
            <asp:BoundField DataField="iddelegacion" HeaderText="iddelegacion" SortExpression="iddelegacion" Visible="false" />
            <asp:BoundField DataField="delegaciones.delegacion" HeaderText="Delegación" SortExpression="iddelegacion" Visible="false" />
            <asp:BoundField DataField="idinventario" HeaderText="idinventario" ReadOnly="True" SortExpression="idinventario" Visible="false" />
            <asp:BoundField DataField="cat_licitacion.descripcion" HeaderText="Concepto" SortExpression="cat_licitacion.descripcion" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="tipo_cat.tipocategoria" HeaderText="Categoría" SortExpression="tipo_cat.tipocategoria" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="inventarioinicial" HeaderText="inventarioinicial" SortExpression="inventarioinicial" Visible="false" />
            <asp:BoundField DataField="inventariomovil" HeaderText="Cantidad en Inventario" SortExpression="inventariomovil" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cantidadmaxima" HeaderText="Cantidad Máxima" SortExpression="cantidadmaxima" ItemStyle-CssClass="ClassPunteado" />
            <asp:BoundField DataField="cantidadminima" HeaderText="Cantidad Mínima" SortExpression="cantidadminima" />
            <asp:BoundField DataField="cantidadexistir" HeaderText="cantidadexistir" SortExpression="cantidadexistir" Visible="false" />
        </Columns>
    </asp:GridView>
    <asp:EntityDataSource ID="edsInventario" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
        EnableFlattening="False" EntitySetName="inventario" Include="delegaciones, cat_licitacion, tipo_cat">
    </asp:EntityDataSource>
    <asp:QueryExtender ID="QEDelegaciones" runat="server" TargetControlID="edsInventario">
        <asp:SearchExpression DataFields="delegaciones.delegacion" SearchType="Contains">
            <asp:ControlParameter ControlID="ddlDelegaciones" Type="String" />
        </asp:SearchExpression>
        <asp:SearchExpression DataFields="cat_licitacion.descripcion" SearchType="Contains">
            <asp:ControlParameter ControlID="txtFiltroConcepto" Type="String" />
        </asp:SearchExpression>
    </asp:QueryExtender>
</asp:Content>
