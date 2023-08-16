<%@ Page Title="Control de Remisiones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="ControlRemisiones.aspx.cs" Inherits="alimentos.Remisiones.ControlRemisiones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="updPanel_Remision" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblTit" runat="server" Text="Solicitudes Validadas"></asp:Label>
    <asp:GridView ID="GVSolicitudes" runat="server" AllowPaging="True" PageSize="15" AutoGenerateColumns="False" DataKeyNames="id"
        GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
        OnRowCommand="GVSolicitudes_RowCommand"
        OnRowCreated="GVSolicitudes_RowCreated1">
        <Columns>
             <asp:TemplateField HeaderText="NO.">
                            <ItemTemplate>
                                <%# (GVSolicitudes.PageSize * GVSolicitudes.PageIndex) + (Container.DisplayIndex + 1) %>
                            </ItemTemplate>
                        </asp:TemplateField>
            <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" Visible="false" />
            <asp:BoundField DataField="folio" HeaderText="Folio" SortExpression="folio" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="observaciones" HeaderText="Observaciones" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="delegaciones.delegacion" HeaderText="Destino" SortExpression="delegacion" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="periodo_consumo" HeaderText="Periodo de Consumo" SortExpression="periodo_consumo" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:TemplateField HeaderText="Día a Surtir" SortExpression="dia_surtir">
                <EditItemTemplate>
                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("dia_surtir") %>'></asp:TextBox>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") %>'></asp:Label>
                </ItemTemplate>
                <ItemStyle CssClass="ClassPunteado" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado" SortExpression="tipoStatus.descipcion">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Font-Bold="true" Text='<%# Bind("tipoStatus.descipcion") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                               
                            </EditItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
            <asp:BoundField DataField="tipoDePedido.pedido" HeaderText="Tipo de Pedido" SortExpression="tipoDePedido.pedido" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="folioRequisicion" HeaderText="Folio Requisición" SortExpression="folioRequisicion" Visible="false" />
            <asp:BoundField DataField="time" HeaderText="time" SortExpression="time" Visible="false" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="fechaGuardado" HeaderText="fechaGuardado" SortExpression="fechaGuardado" Visible="false" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:BoundField DataField="status" HeaderText="status" SortExpression="status" Visible="false" ItemStyle-CssClass="ClassPunteado">
                <ItemStyle CssClass="ClassPunteado"></ItemStyle>
            </asp:BoundField>
            <asp:ButtonField Text="Recibir Solicitud" CommandName="CrearRem" ButtonType="Image" HeaderText="Recibir Remisión" ImageUrl="~/Images/Iconos/Solicitud2.png" />
        </Columns>
        <HeaderStyle CssClass="titulotabla" />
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
    <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
        EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, solicitud_art_details, delegaciones" OrderBy="it.fechaGuardado DESC">
        <%--Where="it.Status ==1" --%>
        <%--<WhereParameters>
            <asp:Parameter />
        </WhereParameters>--%>
    </asp:EntityDataSource>
    <asp:QueryExtender ID="QESolicitud" runat="server" TargetControlID="edsSolicitud">
    </asp:QueryExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
