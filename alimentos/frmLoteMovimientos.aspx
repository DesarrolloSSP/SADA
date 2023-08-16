<%@ Page Title="Registro de Salidas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmLoteMovimientos.aspx.cs" Inherits="alimentos.frmLoteMovimientos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 23px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    
    
        <table id="idtabla">
            <tr>
                <td>Delegación</td><td colspan="3">
                <asp:DropDownList ID="ddlDelegacion" runat="server" AppendDataBoundItems="True" DataSourceID="edsDelegacion" 
                    DataTextField="delegacion" DataValueField="iddelegacion" OnSelectedIndexChanged ="ddlDelegacion_SelectedIndexChanged" AutoPostBack ="true" >
                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="ddlDelegacion" CssClass="error" ErrorMessage="*" MaximumValue="999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsDelegacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones">
                </asp:EntityDataSource>
                </td>
            </tr>
            <tr>
                <td>Tipo de Movimiento</td><td>
                <asp:DropDownList ID="ddlTipoMotivo" runat="server" AppendDataBoundItems="True" DataSourceID="edsMotivoMovimiento" DataTextField="valorcatalogo" DataValueField="idcatalogo">                    
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="ddlTipoMotivo" CssClass="error" ErrorMessage="*" MaximumValue="999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsMotivoMovimiento" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="catalogo" Where="it.idcatalogo == 2">
                </asp:EntityDataSource>
                </td>
                <td>Autoriza</td><td>
                <asp:DropDownList ID="ddlAutoriza" runat="server" AppendDataBoundItems="True" DataSourceID="edsPersonaAutoriza" DataTextField="NombrePersona" DataValueField="idpersona">
                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator3" runat="server"  ControlToValidate="ddlAutoriza" CssClass="error" ErrorMessage="*" MaximumValue="999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsPersonaAutoriza" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas">
                </asp:EntityDataSource>
                </td>
            </tr>
            <tr>
                <td>Entrega</td><td>
                <asp:DropDownList ID="ddlEntrega" runat="server" AppendDataBoundItems="True" DataSourceID="edsPersonaEntrega" DataTextField="NombrePersona" DataValueField="idpersona">
                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="ddlEntrega" CssClass="error" ErrorMessage="*" MaximumValue="999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsPersonaEntrega" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas">
                </asp:EntityDataSource>
                </td>
                <td>Recibe</td><td>
                <asp:DropDownList ID="ddlRecibe" runat="server" AppendDataBoundItems="True" DataSourceID="edsPersonaRecibe" DataTextField="NombrePersona" DataValueField="idpersona">
                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="ddlRecibe" CssClass="error" ErrorMessage="*" MaximumValue="999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsPersonaRecibe" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas">
                </asp:EntityDataSource>
                </td>
            </tr>
            
            <tr>
                <td class="auto-style1">Tipo de Proposito</td><td class="auto-style1">
                <asp:DropDownList ID="ddlTipoProposito" runat="server" AppendDataBoundItems="True" DataSourceID="edsMotivoMovimientoX" DataTextField="valorcatalogo" DataValueField="idcatalogo">
                    <asp:ListItem Value="0">-Seleccione-</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="ddlTipoProposito" ErrorMessage="*" ForeColor="Red" MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
                <asp:EntityDataSource ID="edsMotivoMovimientoX" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="catalogo" Where="it.idtipocatalogo == 3">
                </asp:EntityDataSource>
                </td>
                <td class="auto-style1">Descripción del Proposito</td><td class="auto-style1">
                <asp:TextBox ID="txtProposito" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvInventario" runat="server" AutoGenerateColumns="False" DataKeyNames="idinventario" OnRowDataBound="gvInventario_RowDataBound" CssClass="ClassRenglon" GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None">
                        <Columns>
                            <asp:TemplateField HeaderText="Categoría">
                                <ItemTemplate >
                                    <asp:Label ID="lblCategoria" runat ="server" Text ='<%# Bind("Categoria") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="idinventario" HeaderText="idinventario" ReadOnly="True" SortExpression="idinventario" Visible="False" />
                            <asp:BoundField DataField="idarticulo" HeaderText="idarticulo" SortExpression="idarticulo" Visible="False" />
                            <asp:TemplateField HeaderText="Inventario Inicial" SortExpression="inventarioinicial" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("inventarioinicial") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblinventarioinicial" runat="server" Text='<%# Bind("inventarioinicial") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Existencia" SortExpression="inventariomovil" Visible="True">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("inventariomovil") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblinventariomovil" runat="server" Text='<%# Bind("inventariomovil") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="fechainventarioinicial" HeaderText="fechainventarioinicial" SortExpression="fechainventarioinicial" Visible="False" />
                            <asp:BoundField DataField="iddelegacion" HeaderText="iddelegacion" SortExpression="iddelegacion" Visible="False" />
                            <asp:TemplateField HeaderText="Máxima" SortExpression="cantidadmaxima" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("cantidadmaxima") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcantidadmaxima" runat="server" Text='<%# Bind("cantidadmaxima") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mínima" SortExpression="cantidadminima" Visible="False">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("cantidadminima") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcantidadminima" runat="server" Text='<%# Bind("cantidadminima") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="cantidadexistir" HeaderText="Existencia" SortExpression="cantidadexistir" Visible="false" />
                            <asp:BoundField DataField="fechainventariomovil" HeaderText="fechainventariomovil" SortExpression="fechainventariomovil" Visible="False" />
                            <asp:BoundField DataField="idtipocategoria" HeaderText="idtipocategoria" SortExpression="idtipocategoria" Visible="False" />
                            <asp:TemplateField HeaderText="Categoria">
                                <ItemTemplate >
                                    <asp:Label ID="lblConcepto" runat ="server" Text ='<%# Bind("Concepto") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Gramaje" Visible="False">
                                <ItemTemplate >
                                    <asp:Label ID="lblConceptoY" runat ="server" Text ='<%# Bind("Gramaje") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Unidad de Medida">
                                <ItemTemplate >
                                    <asp:Label ID="lblConceptoX" runat ="server" Text ='<%# Bind("UMedida") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText ="Salida">
                                <ItemTemplate >
                                    <asp:TextBox ID="txtSalida" runat="server" Width ="40px">
                                    </asp:TextBox>                                  
                                    <asp:RangeValidator ID="RangeValidator6" runat="server" ErrorMessage="*" ControlToValidate ="txtSalida"  
                                        MinimumValue = "0" MaximumValue = "0" ForeColor ="Red"  Type ="Double">
                                    </asp:RangeValidator>
                                         <%-- --%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="titulotabla" />

<RowStyle CssClass="ClassRenglonResultados"></RowStyle>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick ="btnGuardar_Click" />
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    

</asp:Content>
