<%@ Page Title="Administrar Proveedores" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatProveedores.aspx.cs" Inherits="alimentos.Catalogos.AdminCatProveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Proveedores" runat="server">
        <ContentTemplate>
            <asp:EntityDataSource ID="edsProveedores" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="cat_proveedores" Include="cat_personas, localidad, localidad.municipio">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsMunicipios" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="municipio">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasProveedoras" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" 
                EnableFlattening="False" EntitySetName="cat_personas"
                 Where="it.CargoPersona like 'Proveedor'"></asp:EntityDataSource>
            <fieldset id="field_agregaNuevo" runat="server">
                <legend>Añadir nuevo proveedor</legend>
                <asp:FormView ID="fv_Proveedores" runat="server" DataKeyNames="id" DataSourceID="edsProveedores" DefaultMode="Insert" Style="width: 100%"
                  OnItemInserting="fv_Proveedores_ItemInserting"
                  OnItemInserted="fv_Proveedores_ItemInserted">
                    <InsertItemTemplate>
                        <table>
                            <tr>
                                <td colspan="2">
                                    Nombre:
                                    <asp:RequiredFieldValidator ID="rfv_NombreProveedor" runat="server" ControlToValidate="txt_Nombre" InitialValue=""
                                        ErrorMessage="Nombre" ForeColor="Red" ValidationGroup="AgregarProveedor" Text="*" />
                                    <asp:TextBox ID="txt_Nombre" runat="server" Text='<%# Bind("nombre") %>' />
                                </td>
                                <td>
                                    Teléfono:<asp:TextBox ID="txt_Telefono" runat="server" Text='<%# Bind("telefono") %>' />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    Direccion:<asp:TextBox ID="txt_Direccion" runat="server" Text='<%# Bind("direccion") %>' />
                                </td>
                                <td>
                                    Colonia:<asp:TextBox ID="txt_Colonia" runat="server" Text='<%# Bind("colonia") %>' />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Código Postal:<asp:TextBox ID="txt_CP" runat="server" Text='<%# Bind("cp") %>' />
                                </td>
                                <%--<td>
                                    <asp:Label ID="lblMunicipio" runat="server" Text="MUNICIPIO:"></asp:Label> 
                                    <asp:DropDownList ID="ddlMunicipio" runat="server" AppendDataBoundItems="true" DataSourceID="edsMunicipios" DataTextField="nombre_mpio" DataValueField="cve_mpio" AutoPostBack="true" OnSelectedIndexChanged="ddlMunicipio_SelectedIndexChanged">
                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Label ID="lblLocalidad" runat="server" Text="LOCALIDAD:" Enabled="False"></asp:Label> 
                                    <asp:DropDownList ID="ddlLocalidad" runat="server" DataTextField="NOM_LOC" DataValueField="idlocalidad" AppendDataBoundItems="true">
                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>--%>
                            </tr>
                            <tr>
                                <td>Persona Asociada / Representante:
                                    <asp:DropDownList ID="ddlPersonaAsociada" runat="server" AppendDataBoundItems="True" DataSourceID="edsPersonasProveedoras" DataTextField="NombrePersona" DataValueField="idpersona">
                                        <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td colspan="2">
                                    <asp:ValidationSummary ID="valSum_AgregarProveedor" runat="server" ValidationGroup="AgregarProveedor" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" /> 
                                </td>
                            </tr>
                        </table>
                        <asp:Button ID="btn_Agregar" runat="server" CausesValidation="True" CommandName="Insert" Text="Agregar" ValidationGroup="AgregarProveedor" />
                        <%--<asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Agregar nuevo" />--%>
                    </InsertItemTemplate>
                </asp:FormView>
            </fieldset>
            <fieldset>
                <legend>Filtros</legend>
                <table style="width:100%;">
                    <tr>
                        <td>
                            Nombre:<asp:TextBox ID="txt_FiltroNombre" runat="server" OnTextChanged="txt_FiltroNombre_TextChanged" Width="200px" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td>
                             Persona Asociada:<asp:TextBox ID="txt_FiltroAsociado" runat="server" OnTextChanged="txt_FiltroAsociado_TextChanged" Width="200px" AutoPostBack="true"></asp:TextBox>
                            
                        </td>
                        <td>
                           
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset>
                <legend>Lista de Proveedores</legend>
                <asp:GridView ID="gv_Proveedores" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsProveedores"
                    GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                    
                    OnRowCommand="gv_Proveedores_RowCommand"
                    OnRowCreated="gv_Proveedores_RowCreated"
                    OnRowUpdated="gv_Proveedores_RowUpdated"
                    OnRowUpdating="gv_Proveedores_RowUpdating"
                    OnRowDataBound="gv_Proveedores_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="nombre" HeaderText="Nombre" SortExpression="nombre" />
                        <asp:BoundField DataField="direccion" HeaderText="Dirección" SortExpression="direccion" />
                        <asp:BoundField DataField="colonia" HeaderText="Colonia" SortExpression="colonia" />
                        <asp:BoundField DataField="cp" HeaderText="CP" SortExpression="cp" />
                        <asp:BoundField DataField="telefono" HeaderText="Teléfono" SortExpression="telefono" />
                        <asp:TemplateField HeaderText="Persona Asociada" SortExpression="cat_personas.NombrePersona">
                            <ItemTemplate>
                                <asp:Label ID="lblgv_PersonaAsociada" runat="server" Text='<%# Eval("cat_personas")==null? "" : Eval("cat_personas.NombrePersona")%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlgv_PersonaAsociada" runat="server" AppendDataBoundItems="True" DataSourceID="edsPersonasProveedoras" DataTextField="NombrePersona" DataValueField="idpersona" >
                                    <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="MUNICIPIO" SortExpression="localidad.municipio.nombre_mpio">
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlGVMunicipio" runat="server" AutoPostBack="true" DataSourceID="edsMunicipios" DataTextField="nombre_mpio" DataValueField="cve_mpio"
                                    OnSelectedIndexChanged="ddlGVMunicipio_SelectedIndexChanged"
                                    AppendDataBoundItems="True">
                                    <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblMunicipio" runat="server" Text='<%# Eval("localidad")==null? "" : Eval("localidad.municipio.nombre_mpio")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="LOCALIDAD" SortExpression="localidad.NOM_LOC">
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlGVLocalidad" runat="server" DataTextField="NOM_LOC" DataValueField="idlocalidad"
                                    AppendDataBoundItems="True">
                                    <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblidlocalidad" runat="server" Text='<%# Eval("localidad")==null? "" : Eval("localidad.NOM_LOC")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="¿ACTIVO?">
                            <EditItemTemplate>
                               <asp:RadioButtonList ID="rblgvActivo" runat="server" RepeatDirection="Vertical">
                                   <asp:ListItem Text="SÍ" Value="1"></asp:ListItem>
                                   <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                               </asp:RadioButtonList>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblRegActivo" runat="server" Text='<%# Convert.ToBoolean(Eval("registroActivo"))==true? "SÍ" : "NO"%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="registroActivo" HeaderText="¿ACTIVO?" SortExpression="registroActivo" />--%>
                        <%--<asp:TemplateField ShowHeader="False">
                            <ItemTemplate>
                                <asp:ImageButton ID="lbVisualizarArticulos" runat="server" CausesValidation="false" CommandName="VisualizarArticulos" Text="Ver Artículos" ToolTip="Visualizar Artículos" ImageUrl="~/Images/Iconos/Solicitud2.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>--%>
                        <asp:TemplateField ShowHeader="False">
                            <ItemTemplate>
                                <asp:ImageButton ID="lbEditar" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Proveedor" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False">
                            <EditItemTemplate>
                                <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="false" Text="Actualizar" ToolTip="Actualizar Proveedor" OnClick="imgbtnActualizar_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Proveedor" OnClick="imgbtnCancelar_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                            </EditItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                    </Columns>
                    <RowStyle CssClass="ClassRenglonResultados" />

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
                <h4 style="text-align:center;" id="msjSinRegistros" runat="server">SIN REGISTROS</h4>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
