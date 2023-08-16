<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="registroEntradas.aspx.cs" Inherits="alimentos.registroEntradas" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <table style="width:100%;">
        <tr>
            <td>&nbsp;</td>
            <td align="center">
    <asp:Label ID="Label18" runat="server" Font-Size="XX-Large" ForeColor="#000099" Text="ENTRADAS"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>

    <br />
    <br />
    <asp:EntityDataSource ID="edsLicitacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion">
    </asp:EntityDataSource>
    
    <table style="width:100%;">
        <tr>
            <td>FILTRA POR PRODUCTO</td>
            <td>FILTRAR POR FECHA</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
    <asp:DropDownList ID="ddlDescripcion" runat="server" DataSourceID="edsLicitacion" DataTextField="DESCRIPCION" DataValueField="ID" AutoPostBack="True"></asp:DropDownList>
    
            </td>
            <td>
                <asp:TextBox ID="txtFecha" runat="server" AutoPostBack="True" OnTextChanged="txtFecha_TextChanged"></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFecha" PopupButtonID="txtFecha">
                </ajaxToolkit:CalendarExtender>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsEntradas" PageSize="40" CellPadding="4" ForeColor="#333333" GridLines="None">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <%--<asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" />--%>
                    <%--<asp:BoundField DataField="id_articulo" HeaderText="id_articulo" SortExpression="id_articulo" />--%>
                    <asp:BoundField DataField="cat_licitacion.CLAVE" HeaderText="CLAVE" SortExpression="cat_licitacion.CLAVE" />
                    <asp:BoundField DataField="cat_licitacion.DESCRIPCION" HeaderText="DESCRIPCION" SortExpression="cat_licitacion.DESCRIPCION" />
                    <asp:BoundField DataField="cantidad" HeaderText="CANTIDAD DE ENTRADA" SortExpression="cantidad" />
                    <asp:BoundField DataField="fecha" HeaderText="FECHA DE LA ENTRADA" SortExpression="fecha" DataFormatString={0:M-dd-yyyy}/>
                    <%--<asp:BoundField DataField="hora" HeaderText="hora" SortExpression="hora" />--%>
                    <%--<asp:BoundField DataField="prod_estado" HeaderText="prod_estado" SortExpression="prod_estado" />--%>
                    <asp:BoundField DataField="observacion" HeaderText="OBSERVACIONES" SortExpression="observacion" />
                    <%--<asp:BoundField DataField="id_delegacion" HeaderText="id_delegacion" SortExpression="id_delegacion" />--%>
                    <%--<asp:BoundField DataField="id_inventario" HeaderText="id_inventario" SortExpression="id_inventario" />--%>
                </Columns>
                <EditRowStyle BackColor="#2461BF" />
                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#EFF3FB" />
                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                <SortedDescendingHeaderStyle BackColor="#4870BE" />
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="txtFecha" EventName="TextChanged">
            </asp:AsyncPostBackTrigger>
            <asp:AsyncPostBackTrigger ControlID="ddlDescripcion" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>
    
    <asp:EntityDataSource ID="edsEntradas" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="entradas" Include="cat_licitacion"   AutoGenerateWhereClause="True" >
         <WhereParameters>
            <%--<asp:FormParameter FormField="txtFecha" Type="DateTime" Name="Fecha"/>--%>
            <asp:ControlParameter Name="fecha" ControlID="txtFecha" PropertyName="Text" Type="DateTime" />
            <%--<asp:ControlParameter ControlID="ddlDescripcion"  Name="id_articulo" PropertyName="SelectedValue" Type="Int32" />--%>
        </WhereParameters>
    </asp:EntityDataSource>
    
</asp:Content>
