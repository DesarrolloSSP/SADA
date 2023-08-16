<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InventarioIncial.aspx.cs" Inherits="alimentos.InventarioIncial" MaintainScrollPositionOnPostback="true"%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style2
        {
            width: 183px;
        }
        .auto-style9
        {
            width: 287px;
        }
        .auto-style11
        {
            height: 25px;
            width: 92px;
        }
        .auto-style12
        {
            width: 176px;
            height: 25px;
        }
        .auto-style14
        {
            width: 287px;
            height: 25px;
        }
        .auto-style15
        {
            height: 25px;
            width: 13px;
        }
        .auto-style16
        {
            width: 13px;
        }
        .auto-style17
        {
            width: 46px;
            height: 25px;
        }
        .auto-style18
        {
            width: 46px;
        }
        .auto-style19
        {
            width: 176px;
        }
        .auto-style20
        {
            height: 25px;
            width: 10px;
        }
        .auto-style21
        {
            width: 10px;
        }
        .auto-style22
        {
            width: 21px;
            height: 25px;
        }
        .auto-style23
        {
            width: 21px;
        }
        .auto-style24
        {
            width: 92px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <table style="width:100%;">
        <tr>
            <td>&nbsp;</td>
            <td align="center">
    <asp:Label ID="Label18" runat="server" Font-Size="XX-Large" ForeColor="#000099" Text="CATURAR INVENTARIO INICIAL"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
    <br />
    <br />
    Clasificación:
    <asp:DropDownList ID="ddlCatalogo" runat="server" DataSourceID="edsCatalogo" DataTextField="tipo" DataValueField="id" AutoPostBack="True">
    </asp:DropDownList>
    <br />
    <asp:EntityDataSource ID="edsCatalogo" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
    </asp:EntityDataSource>
    <br />

    <br />
    <br />
    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
        <ContentTemplate>
            <asp:FormView ID="FormView1" runat="server" DataKeyNames="id" DataSourceID="edsInventario" DefaultMode="Insert" OnItemInserted="FormView1_ItemInserted" OnItemInserting="FormView1_ItemInserting" Width="954px">
                <EditItemTemplate>
                    id:
                    <asp:Label ID="idLabel1" runat="server" Text='<%# Eval("id") %>' />
                    <br />
                    cod:
                    <asp:TextBox ID="codTextBox" runat="server" Text='<%# Bind("cod") %>' />
                    <br />
                    inventario_inicial:
                    <asp:TextBox ID="inventario_inicialTextBox" runat="server" Text='<%# Bind("inventario_inicial") %>' />
                    <br />
                    inventario_movil:
                    <asp:TextBox ID="inventario_movilTextBox" runat="server" Text='<%# Bind("inventario_movil") %>' />
                    <br />
                    fecha_inv_ini:
                    <asp:TextBox ID="fecha_inv_iniTextBox" runat="server" Text='<%# Bind("fecha_inv_ini") %>' />
                    <br />
                    delegacion:
                    <asp:TextBox ID="delegacionTextBox" runat="server" Text='<%# Bind("delegacion") %>' />
                    <br />
                    cantidad_maxima:
                    <asp:TextBox ID="cantidad_maximaTextBox" runat="server" Text='<%# Bind("cantidad_maxima") %>' />
                    <br />
                    cantidad_minima:
                    <asp:TextBox ID="cantidad_minimaTextBox" runat="server" Text='<%# Bind("cantidad_minima") %>' />
                    <br />
                    fecha_inv_mov:
                    <asp:TextBox ID="fecha_inv_movTextBox" runat="server" Text='<%# Bind("fecha_inv_mov") %>' />
                    <br />
                    cantidad_existir:
                    <asp:TextBox ID="cantidad_existirTextBox" runat="server" Text='<%# Bind("cantidad_existir") %>' />
                    <br />
                    tipo_cat:
                    <asp:TextBox ID="tipo_catTextBox" runat="server" Text='<%# Bind("tipo_cat") %>' />
                    <br />
                    cat_licitacion:
                    <asp:TextBox ID="cat_licitacionTextBox" runat="server" Text='<%# Bind("cat_licitacion") %>' />
                    <br />
                    entradas:
                    <asp:TextBox ID="entradasTextBox" runat="server" Text='<%# Bind("entradas") %>' />
                    <br />
                    requisicion_almacen:
                    <asp:TextBox ID="requisicion_almacenTextBox" runat="server" Text='<%# Bind("requisicion_almacen") %>' />
                    <br />
                    salidas:
                    <asp:TextBox ID="salidasTextBox" runat="server" Text='<%# Bind("salidas") %>' />
                    <br />
                    tipo_cat1:
                    <asp:TextBox ID="tipo_cat1TextBox" runat="server" Text='<%# Bind("tipo_cat1") %>' />
                    <br />
                    <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
                    &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </EditItemTemplate>
                <InsertItemTemplate>
                    <table style="width: 100%;">
                        <tr>
                            <td class="auto-style2">&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="auto-style2">&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="auto-style2">N° CONTROL:</td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlClave" runat="server" AutoPostBack="True" DataSourceID="edsLicitacion" DataTextField="CLAVE" DataValueField="ID" OnSelectedIndexChanged="ddlClave_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlCatalogo" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <asp:TextBox ID="codTextBox" runat="server" Text='<%# Bind("cod") %>' Visible="False" />
                            </td>
                            <td>DESCRIPCIÓN</td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlClasificacion" runat="server" AutoPostBack="True" DataSourceID="edsLicitacion" DataTextField="DESCRIPCION" DataValueField="ID" OnSelectedIndexChanged="ddlClasificacion_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlCatalogo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <asp:EntityDataSource ID="edsLicitacion" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="" Select="" Where="">
                                    <WhereParameters>
                                        <asp:ControlParameter ControlID="ddlCatalogo" DefaultValue="0" Name="TIPO_CAT" PropertyName="SelectedValue" Type="Int32" />
                                    </WhereParameters>
                                </asp:EntityDataSource>
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="auto-style2">UNIDAD DE MEDIDA</td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlMedida" runat="server" DataSourceID="edsUnidadMedida" DataTextField="unidad_medida" DataValueField="id">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:EntityDataSource ID="edsUnidadMedida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="medida">
                                </asp:EntityDataSource>
                            </td>
                            <td>PRECIO UNITARIO</td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlPrecio" runat="server" DataSourceID="edsLicitacion" DataTextField="PRECIO" DataValueField="ID">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlCatalogo" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="auto-style2">CANTIDAD:</td>
                            <td>
                                <asp:TextBox ID="inventario_inicialTextBox" runat="server" Text='<%# Bind("inventario_inicial") %>' Width="39px" />
                            </td>
                            <td>FECHA</td>
                            <td>
                                <asp:TextBox ID="fecha_inv_iniTextBox" runat="server" Text='<%# Bind("fecha_inv_ini") %>' />
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="fecha_inv_iniTextBox" TargetControlID="fecha_inv_iniTextBox">
                                </ajaxToolkit:CalendarExtender>
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; CALCULO DE MÁXAIMO Y MÍNIMO DE INVENTARIO<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <table style="width:100%;">
                                <tr>
                                    <td class="auto-style17"></td>
                                    <td class="auto-style15"></td>
                                    <td class="auto-style12"></td>
                                    <td class="auto-style20"></td>
                                    <td class="auto-style14"></td>
                                    <td class="auto-style22"></td>
                                    <td class="auto-style11"></td>
                                </tr>
                                <tr>
                                    <td  class="auto-style18">MÍNIMO </td>
                                    <td class="auto-style16">&nbsp;</td>
                                    <td  class="auto-style19">CONSUMO MINIMO DIARIO</td>
                                    <td class="auto-style21">&nbsp;</td>
                                    <td  class="auto-style9">TIEMPO DE REPOSIÓN DE PEDIDO (EN DÍAS)</td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td class="auto-style24">&nbsp;</td>
                                </tr>
                                <tr >
                                    <td  class="auto-style18">
                                        <asp:TextBox ID="cantidad_minimaTextBox" runat="server" Text="0" Width="24px" />
                                    </td>
                                    <td  class="auto-style16">=</td>
                                    <td  class="auto-style19">
                                        <asp:TextBox ID="txtMinima" runat="server" AutoPostBack="True" OnTextChanged="txtMinima_TextChanged" Width="24px">0</asp:TextBox>
                                    </td>
                                    <td  class="auto-style21">*</td>
                                    <td  class="auto-style9">
                                        <asp:TextBox ID="txtReposicion" runat="server" AutoPostBack="True" OnTextChanged="txtReposicion_TextChanged" Width="24px">0</asp:TextBox>
                                    </td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td class="auto-style24">&nbsp;</td>
                                </tr>
                                <tr >
                                    <td class="auto-style18">MÁXIMO</td>
                                    <td  class="auto-style16">&nbsp;</td>
                                    <td  class="auto-style19">CONSUMO MÁXIMO(DIARIO)</td>
                                    <td  class="auto-style21">&nbsp;</td>
                                    <td  class="auto-style9">TIEMPO DE REPOSICIÓN DE PEDIDO (EN DÍAS)</td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td  class="auto-style24">MÍNIMO</td>
                                </tr>
                                <tr >
                                    <td class="auto-style18">
                                        <asp:TextBox ID="cantidad_maximaTextBox" runat="server" Text="0" Width="24px" />
                                    </td>
                                    <td class="auto-style16">=</td>
                                    <td  class="auto-style19">
                                        <asp:TextBox ID="txtConsumoMaximo" runat="server" AutoPostBack="True" OnTextChanged="txtConsumoMaximo_TextChanged" Width="24px">0</asp:TextBox>
                                    </td>
                                    <td  class="auto-style21">*</td>
                                    <td  class="auto-style9">
                                        <asp:TextBox ID="txtTR" runat="server" AutoPostBack="True" Height="16px" OnTextChanged="txtTR_TextChanged" Width="24px">0</asp:TextBox>
                                    </td>
                                    <td  class="auto-style23">+</td>
                                    <td class="auto-style24">
                                        <asp:TextBox ID="txtMinimoSuma" runat="server" AutoPostBack="True" OnTextChanged="txtMinimoSuma_TextChanged" Width="24px">0</asp:TextBox>
                                    </td>
                                </tr>
                                <tr >
                                    <td  class="auto-style18">&nbsp;</td>
                                    <td  class="auto-style16">&nbsp;</td>
                                    <td  class="auto-style19">&nbsp;</td>
                                    <td class="auto-style21">&nbsp;</td>
                                    <td  class="auto-style9">&nbsp;</td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td class="auto-style24">&nbsp;</td>
                                </tr>
                                <tr >
                                    <td  class="auto-style18">&nbsp;</td>
                                    <td  class="auto-style16">&nbsp;</td>
                                    <td  class="auto-style19">&nbsp;</td>
                                    <td  class="auto-style21">&nbsp;</td>
                                    <td  class="auto-style9">&nbsp;</td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td class="auto-style24">&nbsp;</td>
                                </tr>
                                <tr >
                                    <td class="auto-style18">&nbsp;</td>
                                    <td  class="auto-style16">&nbsp;</td>
                                    <td  class="auto-style19">&nbsp;</td>
                                    <td  class="auto-style21">&nbsp;</td>
                                    <td class="auto-style9">&nbsp;</td>
                                    <td class="auto-style23">&nbsp;</td>
                                    <td class="auto-style24">&nbsp;</td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="cantidad_maximaTextBox" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="cantidad_minimaTextBox" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtConsumoMaximo" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtMinima" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtMinimoSuma" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtReposicion" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtTR" EventName="TextChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <br />
                    <br />
                    <br />
                    <%--id:
            <asp:TextBox ID="idTextBox" runat="server" Text='<%# Bind("id") %>' />--%><%-- tipo_cat:
            <asp:TextBox ID="tipo_catTextBox" runat="server" Text='<%# Bind("tipo_cat") %>' />
            <br />
            cat_licitacion:
            <asp:TextBox ID="cat_licitacionTextBox" runat="server" Text='<%# Bind("cat_licitacion") %>' />
            <br />
            entradas:
            <asp:TextBox ID="entradasTextBox" runat="server" Text='<%# Bind("entradas") %>' />
            <br />
            requisicion_almacen:
            <asp:TextBox ID="requisicion_almacenTextBox" runat="server" Text='<%# Bind("requisicion_almacen") %>' />
            <br />
            salidas:
            <asp:TextBox ID="salidasTextBox" runat="server" Text='<%# Bind("salidas") %>' />
            <br />
            tipo_cat1:
            <asp:TextBox ID="tipo_cat1TextBox" runat="server" Text='<%# Bind("tipo_cat1") %>' />
            <br />--%>
                    <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
                    &nbsp;<asp:LinkButton ID="InsertCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                </InsertItemTemplate>
                <ItemTemplate>
                    id:
                    <asp:Label ID="idLabel" runat="server" Text='<%# Eval("id") %>' />
                    <br />
                    cod:
                    <asp:Label ID="codLabel" runat="server" Text='<%# Bind("cod") %>' />
                    <br />
                    inventario_inicial:
                    <asp:Label ID="inventario_inicialLabel" runat="server" Text='<%# Bind("inventario_inicial") %>' />
                    <br />
                    inventario_movil:
                    <asp:Label ID="inventario_movilLabel" runat="server" Text='<%# Bind("inventario_movil") %>' />
                    <br />
                    fecha_inv_ini:
                    <asp:Label ID="fecha_inv_iniLabel" runat="server" Text='<%# Bind("fecha_inv_ini") %>' />
                    <br />
                    delegacion:
                    <asp:Label ID="delegacionLabel" runat="server" Text='<%# Bind("delegacion") %>' />
                    <br />
                    cantidad_maxima:
                    <asp:Label ID="cantidad_maximaLabel" runat="server" Text='<%# Bind("cantidad_maxima") %>' />
                    <br />
                    cantidad_minima:
                    <asp:Label ID="cantidad_minimaLabel" runat="server" Text='<%# Bind("cantidad_minima") %>' />
                    <br />
                    fecha_inv_mov:
                    <asp:Label ID="fecha_inv_movLabel" runat="server" Text='<%# Bind("fecha_inv_mov") %>' />
                    <br />
                    cantidad_existir:
                    <asp:Label ID="cantidad_existirLabel" runat="server" Text='<%# Bind("cantidad_existir") %>' />
                    <br />
                    tipo_cat:
                    <asp:Label ID="tipo_catLabel" runat="server" Text='<%# Bind("tipo_cat") %>' />
                    <br />
                    cat_licitacion:
                    <asp:Label ID="cat_licitacionLabel" runat="server" Text='<%# Bind("cat_licitacion") %>' />
                    <br />
                    entradas:
                    <asp:Label ID="entradasLabel" runat="server" Text='<%# Bind("entradas") %>' />
                    <br />
                    requisicion_almacen:
                    <asp:Label ID="requisicion_almacenLabel" runat="server" Text='<%# Bind("requisicion_almacen") %>' />
                    <br />
                    salidas:
                    <asp:Label ID="salidasLabel" runat="server" Text='<%# Bind("salidas") %>' />
                    <br />
                    tipo_cat1:
                    <asp:Label ID="tipo_cat1Label" runat="server" Text='<%# Bind("tipo_cat1") %>' />
                    <br />
                    <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" />
                    &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" CommandName="Delete" Text="Delete" />
                    &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" CommandName="New" Text="New" />
                </ItemTemplate>
            </asp:FormView>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsInventario" CellPadding="4" ForeColor="#333333" GridLines="None">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
            <%--<asp:BoundField DataField="id" HeaderText="id" SortExpression="id" ReadOnly="True" />--%>


                    <asp:CommandField ShowEditButton="True" />
                    <asp:BoundField DataField="cod" HeaderText="cod" SortExpression="cod"  Visible="False" />
                    <asp:BoundField DataField="cat_licitacion.CLAVE" HeaderText="CLAVE" SortExpression="cat_licitacion.CLAVE" />
                    <asp:BoundField DataField="cat_licitacion.DESCRIPCION" HeaderText="DESCRIPCION" SortExpression="cat_licitacion.DESCRIPCION" />
                    <asp:BoundField DataField="inventario_inicial" HeaderText="CANTIDAD EN INVENTARIO" SortExpression="inventario_inicial" />
            <%--<asp:BoundField DataField="inventario_movil" HeaderText="inventario_movil" SortExpression="inventario_movil" />--%>
                    <asp:BoundField DataField="fecha_inv_ini" HeaderText="FECHA DEL PRODUCTO" SortExpression="fecha_inv_ini" DataFormatString={0:M-dd-yyyy} />
                    <asp:BoundField DataField="delegacion" HeaderText="delegacion" SortExpression="delegacion" />
                    <asp:BoundField DataField="cantidad_maxima" HeaderText="MÁXIMO" SortExpression="cantidad_maxima" />
                    <asp:BoundField DataField="cantidad_minima" HeaderText="MÍNIMA" SortExpression="cantidad_minima" />
            <%--<asp:BoundField DataField="fecha_inv_mov" HeaderText="fecha_inv_mov" SortExpression="fecha_inv_mov" />--%>
                    <%--<asp:BoundField DataField="cantidad_existir" HeaderText="cantidad_existir" SortExpression="cantidad_existir" />--%>
            <%--<asp:BoundField DataField="tipo_cat" HeaderText="tipo_cat" SortExpression="tipo_cat" />--%>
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
            <asp:AsyncPostBackTrigger ControlID="FormView1" EventName="ItemInserting" />
        </Triggers>
    </asp:UpdatePanel>
    <br />

    <asp:EntityDataSource ID="edsInventario" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="inventario" Include="cat_licitacion"  AutoGenerateWhereClause="True" Where="">
    </asp:EntityDataSource>
</asp:Content>
