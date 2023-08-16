<%@ Page Title="Administracion Catálogo de Personas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatPersonas.aspx.cs" Inherits="alimentos.Catalogos.frmCat_personas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <script src="../Scripts/jquery-1.10.2.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js" integrity="sha384-Tc5IQib027qvyjSMfHjOMaLkfuWVxZxUPnCJA7l2mCWNIpG9mGCD8wGNIcPD7Txa" crossorigin="anonymous"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" integrity="sha384-BVYiiSIFeK1dGmJRAkycuHAHRg32OmUcww7on3RYdg4Va+PmSTsz/K68vbdEjh4u" crossorigin="anonymous">


    <script>
        function AccionModal(idModal, accion) {
            $('#' + idModal).modal(accion);

        }
        //function MostarModalEdicion() {
        //    $('#ModalEditarPersona').modal('show');
        //}
        //function OcultarModalEdicion() {
        //    $('#ModalEditarPersona').modal('hide');
        //}
    </script>

    <asp:UpdateProgress ID="updPanProg_AdminCatPersonas" runat="server">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                    </td>
                </tr>
            </table>
        </ProgressTemplate>
    </asp:UpdateProgress>


    <asp:UpdatePanel ID="AdminCatPersonas" runat="server">
        <ContentTemplate>

            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />

            <asp:EntityDataSource ID="edsCat_Personas" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="cat_personas" EntityTypeFilter="cat_personas">
            </asp:EntityDataSource>
            <fieldset id="field_agregaNuevo" runat="server">
                <legend>Catálogo Personas</legend>
                <table style="width: 100%;">
                    <tr style="height: 10%;">
                        <td style="width: 35%;">
                            <%--   CARGO:  <asp:RequiredFieldValidator ID="RFV_Cargo" runat="server" ControlToValidate="ddlCargoPersona" InitialValue="0" ErrorMessage="Cargo" Text="*" ForeColor="Red" ValidationGroup="capturaNuevaPersona" />
                            <asp:DropDownList ID="ddlCargoPersona" runat="server" OnSelectedIndexChanged="ddlCargoPersona_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Capturista de Solicitudes"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Enlace Administrativo"></asp:ListItem>
                                <asp:ListItem Value="3" Text="Administradores"></asp:ListItem>
                                <asp:ListItem Value="4" Text="Proveedor"></asp:ListItem>
                            </asp:DropDownList>--%>
                        </td>
                        <td style="width: 65%;" rowspan="2">
                            <fieldset>
                                <legend>Lista de Personas</legend>
                                <table style="width: 100%;">
                                    <tr>
                                        <td></td>
                                        <td>
                                            <%--<asp:RadioButtonList ID="rblistActInact" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblistActInact_SelectedIndexChanged" RepeatDirection="Horizontal">
                                                <asp:ListItem Selected="True">Activos</asp:ListItem>
                                                <asp:ListItem>Inactivos</asp:ListItem>
                                            </asp:RadioButtonList>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td colspan="2">
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td style="width: 30%;">BÚSQUEDA GENERAL:
                                                                    <br />
                                                                    <asp:TextBox ID="txtFiltroTexto" runat="server" AutoPostBack="true" Width="100%" />
                                                                </td>
                                                                <td style="width: 15%;"></td>
                                                                <td style="width: 15%;"></td>
                                                                <td style="width: 20%;"></td>
                                                                <td style="width: 20%; text-align: center;"></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" rowspan="2">
                                                        <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="False" DataKeyNames="idpersona" DataSourceID="edsPersonas"
                                                            AllowPaging="true" PageSize="15"
                                                            OnRowCommand="gvPersonas_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="NO.">
                                                                    <ItemTemplate>
                                                                        <%# (gvPersonas.PageSize * gvPersonas.PageIndex) + (Container.DisplayIndex + 1) %>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="NombrePersona" HeaderText="Nombre" SortExpression="NombrePersona"></asp:BoundField>
                                                                <asp:BoundField DataField="CargoPersona" HeaderText="Cargo (ROL)" SortExpression="CargoPersona"></asp:BoundField>
                                                                <asp:BoundField DataField="CargoOrganizacional" HeaderText="Cargo Organizacional" SortExpression="CargoOrganizacional"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="" SortExpression="">
                                                                    <ItemTemplate>
                                                                        <asp:ImageButton ID="imgBtnSeleccionar" runat="server" AlternateText="Seleccionar" ToolTip="Editar"
                                                                            CommandArgument='<%# Eval("idpersona") %>' CommandName="EditarPersona"
                                                                            ImageUrl="~/Images/Iconos/Editar.png" Style="width: 40px; height: 40px;" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataTemplate>
                                                                <asp:Label ID="lblGVNoData" runat="server" Text="-SIN REGISTROS-" Font-Bold="true" Font-Size="X-Large"></asp:Label>
                                                            </EmptyDataTemplate>
                                                        </asp:GridView>
                                                        <asp:EntityDataSource runat="server" ID="edsPersonas" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                                            EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas"
                                                            Where="it.usuario = '' || it.usuario is null"
                                                            OrderBy="it.fechaRegistro desc">
                                                        </asp:EntityDataSource>
                                                        <asp:QueryExtender runat="server" ID="qePersonas" TargetControlID="edsPersonas">
                                                            <asp:SearchExpression SearchType="Contains" DataFields="NombrePersona, CargoPersona, CargoOrganizacional">
                                                                <asp:ControlParameter ControlID="txtFiltroTexto" DefaultValue="" Type="String" />
                                                            </asp:SearchExpression>
                                                        </asp:QueryExtender>
                                                    </td>
                                                </tr>
                                            </table>


                                            <%-- <asp:GridView ID="gvCat_Personas" runat="server" AutoGenerateColumns="False" DataKeyNames="idpersona" DataSourceID="edsCat_Personas"
                                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True"
                                                AllowSorting="True"
                                                OnPageIndexChanging="gvCat_Personas_PageIndexChanging"
                                                OnSorting="gvCat_Personas_Sorting"
                                                OnRowCommand="gvCat_Personas_RowCommand"
                                                OnRowUpdating="gvCat_Personas_RowUpdating"
                                                OnRowCreated="gvCat_Personas_RowCreated"
                                                OnRowUpdated="gvCat_Personas_RowUpdated"
                                                PageSize="10">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="NO.">
                                                        <ItemTemplate>
                                                            <%# (gvCat_Personas.PageSize * gvCat_Personas.PageIndex) + (Container.DisplayIndex + 1) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="NombrePersona" HeaderText="NOMBRE" SortExpression="NombrePersona" ItemStyle-CssClass="ClassPunteado" />
                                                    <asp:TemplateField HeaderText="CARGO">
                                                        <ItemTemplate>
                                                            <asp:Label ID="gvlblCargo" runat="server" Text='<%# Bind("CargoPersona") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                        </EditItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CELULAR">
                                                        <ItemTemplate>
                                                            <asp:Label ID="gvlblCelular" runat="server" Text='<%# Bind("celular")%>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="gvtxtCelular" runat="server" Text='<%# Bind("celular")%>'></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="E-MAIL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="gvlblEmail" runat="server" Text='<%# Bind("email")%>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:TextBox ID="gvtxtEmail" runat="server" Text='<%# Bind("email")%>'></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="USUARIO">
                                                        <ItemTemplate>
                                                            <asp:Label ID="gvlblUsuario" runat="server" Text='<%# Bind("usuario")%>'></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                    <asp:CheckBoxField DataField="Activo" HeaderText="ACTIVO" SortExpression="Activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="ClassPunteado" />
                                                    <asp:TemplateField ShowHeader="False">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="linkEditar" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Registro Seleccionado" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                          </ItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ShowHeader="False">
                                                        <EditItemTemplate>
                                                            <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="false" Text="Actualizar" ToolTip="Actualizar Registro Seleccionado" OnClick="imgbtnActualizar_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                            <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelar_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                                        </EditItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="titulotabla" ForeColor="White" />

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
                                             <h4 style="text-align:center;" id="msjSinRegistros" runat="server">SIN REGISTROS</h4>--%>
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr style="height: 90%;">
                        <td>
                            <fieldset id="newPersona" runat="server">
                                <legend>Agregar Nueva Persona</legend>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNombrePersona" runat="server">NOMBRE:</asp:Label>
                                            <asp:RequiredFieldValidator ID="RFV_Nombre" runat="server"
                                                ControlToValidate="txtNombrePersona" EnableClientScript="True" Display="Dynamic" InitialValue=""
                                                ErrorMessage="Nombre" Text="*" ForeColor="Red" ValidationGroup="capturaNuevaPersona" />
                                            <asp:TextBox ID="txtNombrePersona" runat="server"> </asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label2" runat="server">CARGO EN EL SISTEMA (ROL):</asp:Label>
                                            
                                            <asp:DropDownList ID="ddlCargoRolSistema" runat="server" DataSourceID="SDSRoles" DataTextField="RoleName" DataValueField="RoleName"
                                                OnDataBound="ddlCargoRolSistema_DataBound" Width="100%" OnSelectedIndexChanged="ddlCargoRolSistema_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                            <asp:SqlDataSource runat="server" ID="SDSRoles" ConnectionString='<%$ ConnectionStrings:DefaultConnection %>' SelectCommand="SELECT [RoleName] FROM [Roles] WHERE (([ApplicationId] = @ApplicationId) AND ([RoleName] <> @RoleName)) ORDER BY [RoleName]">
                                                <SelectParameters>
                                                    <asp:Parameter DefaultValue="4DEAAF25-58C3-4A1B-893A-FCAB557AFD4A" Name="ApplicationId" Type="String"></asp:Parameter>
                                                    <asp:Parameter DefaultValue="Administrador del Sistema" Name="RoleName" Type="String"></asp:Parameter>
                                                </SelectParameters>
                                            </asp:SqlDataSource>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label1" runat="server">CARGO ORGANIZACIONAL (COMO SE VERÁ EN EL CAMPO DE FIRMA EN CASO DE QUE APLIQUE, PUEDE MODIFICARLO):</asp:Label>
                                            <asp:TextBox ID="txtCargoOrganizacional" runat="server" Width="100%"> </asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnInsertar" runat="server" CausesValidation="True" Text="Agregar" ValidationGroup="capturaNuevaPersona" OnClick="btnInsertar_Click" />
                                            <asp:ValidationSummary EnableClientScript="true" ID="valSumObservaciones" runat="server" ValidationGroup="capturaNuevaPersona"
                                                DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </fieldset>
            <%--<fieldset id="Asignaciones" runat="server">
                <legend>Asignaciones</legend>
                <table id="tablaRelaciones" style="width: 100%;">
                    <tr style="text-align: center;">
                        <td style="width: 5%;" rowspan="10"></td>
                        <td style="width: 35%;" rowspan="10"></td>
                        <td style="width: 20%;"><asp:Label ID="Label1" runat="server" Text="TIPO DE RELACION:"></asp:Label></td>
                        <td style="width: 35%;" rowspan="10"></td>
                        <td style="width: 5%;" rowspan="10"></td>
                    </tr>
                    <tr style="text-align: center;">
                        <td>
                            <asp:DropDownList ID="tblRelTipoRel" runat="server" AutoPostBack="true" AppendDataBoundItems="true" OnSelectedIndexChanged="tblRelTipoRel_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                     <tr style="text-align: center;">
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="OFICINA:"></asp:Label>
                        </td>
                    </tr>
                     <tr style="text-align: center;">
                        <td> 
                            <asp:DropDownList ID="ddlRelOficina" runat="server" DataTextField="NombrePersona" DataValueField="idpersona" AutoPostBack="true" OnSelectedIndexChanged="ddlRelPersona_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="text-align: center;">
                        <td><asp:Label ID="Label2" runat="server" Text="ROL:"></asp:Label></td>
                    </tr>
                    <tr style="text-align: center;">
                        <td>
                            <asp:DropDownList ID="ddlRelCargo" runat="server" AutoPostBack="true" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlRelCargo_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Capturista de Solicitudes"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Enlace Administrativo"></asp:ListItem>
                                <asp:ListItem Value="3" Text="Administradores"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="text-align: center;">
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="PERSONA:"></asp:Label>
                        </td>
                    </tr>
                     <tr style="text-align: center;">
                        <td> 
                            <asp:DropDownList ID="ddlRelPersona" runat="server" DataTextField="NombrePersona" DataValueField="idpersona" AutoPostBack="true" OnSelectedIndexChanged="ddlRelPersona_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="text-align: center;">
                        <td>
                            <asp:Label ID="Label5" runat="server" Text="TIPO DESTINO:"></asp:Label>
                        </td>
                    </tr>
                    <tr style="text-align: center;">
                        <td>
                            <asp:DropDownList ID="DropDownList1" runat="server" DataTextField="NombrePersona" DataValueField="idpersona" AutoPostBack="true" OnSelectedIndexChanged="ddlRelPersona_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="text-align: center;">
                        <td></td>
                        <td>
                            <asp:Label ID="tblRelLblDestDisp" runat="server" Text="DESTINOS DISPONIBLES:" style="font-weight:bold;"></asp:Label>
                        </td>
                        <td></td>
                        <td>
                            <asp:Label ID="tblRelLblDestAsig" runat="server" Text="DESTINOS ASIGNADOS:" style="font-weight:bold;"></asp:Label>
                        </td>
                        <td></td>
                    </tr>
                    <tr style="text-align: center;">
                        <td></td>
                        <td rowspan="6">
                            <asp:ListBox ID="listbxDestinosDisponibles" runat="server" DataValueField="iddelegacion" DataTextField="delegacion" Rows="15"></asp:ListBox>
                        </td>
                        <td style="text-align: center;">
                             <asp:ImageButton ID="imgBtnAsignar" runat="server" ImageUrl="~/Images/Iconos/Asignar.png" ToolTip="Asignar" OnClick="imgBtnAsignar_Click" />
                        <td rowspan="6">
                            <asp:ListBox ID="listbxDestinosAsignados" runat="server" DataValueField="iddelegacion" DataTextField="delegacion" Rows="15"></asp:ListBox>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td style="text-align: center;">
                             <asp:ImageButton ID="imgBtnRetirar" runat="server" ImageUrl="~/Images/Iconos/Retirar.png" ToolTip="Retirar" OnClick="imgBtnRetirar_Click" />
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td style="text-align: center;">
                             <asp:ImageButton ID="imgBtnAsignarTodos" runat="server" ImageUrl="~/Images/Iconos/AsignarTodos.png" ToolTip="Asignar Todos" OnClick="imgBtnAsignarTodos_Click" />
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td style="text-align: center;">
                            <asp:ImageButton ID="imgBtnRetirarTodos" runat="server" ImageUrl="~/Images/Iconos/RetirarTodos.png" ToolTip="Retirar Todos" OnClick="imgBtnRetirarTodos_Click" />
                        <td></td>
                    </tr>
                    <tr style="text-align: center;">
                        <td></td>
                        <td>
                            </td>
                        <td></td>
                    </tr>
                    <tr style="text-align: center;">
                        <td></td>
                        <td>
                             </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </fieldset>--%>
        </ContentTemplate>
    </asp:UpdatePanel>



    <!-- Modal -->
    <div class="modal fade" id="ModalEditarPersona" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true" data-backdrop="static" data-keyboard="false">
        <div class="modal-dialog modalPantallaMediana">
            <div class="modal-content modalContenido">
                <asp:UpdatePanel ID="upConfirmarITA" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hfIDPersonaEdit" runat="server" />
                        <fieldset id="Fieldset1" runat="server" style="padding:10px;">
                            <legend>Editar Persona</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="Label3" runat="server">NOMBRE:</asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                            ControlToValidate="txtNombrePersonaEdit" EnableClientScript="True" Display="Dynamic" InitialValue=""
                                            ErrorMessage="Nombre" Text="*" ForeColor="Red" ValidationGroup="EdicionPersona" />
                                        <asp:TextBox ID="txtNombrePersonaEdit" runat="server"> </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server">CARGO EN EL SISTEMA (ROL):</asp:Label>
                                        <asp:TextBox ID="txtCargoPersonaEdit" runat="server"> </asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label5" runat="server">CARGO ORGANIZACIONAL (COMO SE VERÁ EN EL CAMPO DE FIRMA EN CASO DE QUE APLIQUE, PUEDE MODIFICARLO):</asp:Label>
                                        <asp:TextBox ID="txtCargoOrgPersonaEdit" runat="server" Width="100%"> </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnGardarEdit" runat="server" CausesValidation="True" Text="Actualizar" ValidationGroup="EdicionPersona" OnClick="btnGardarEdit_Click" Width="100%" />
                                        <asp:ValidationSummary EnableClientScript="true" ID="ValidationSummary1" runat="server" ValidationGroup="EdicionPersona"
                                            DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="Button1" runat="server" CausesValidation="False" Text="Cancelar" data-dismiss="modal"  Width="100%" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->


     <!-- Modal -->
    <div class="modal fade" id="ModalMsj" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true" data-backdrop="static" data-keyboard="false">
        <div class="modal-dialog modalPantallaMediana">
            <div class="modal-content modalContenido">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblMsj" runat="server"></asp:Label>
                        <asp:Button ID="Button3" runat="server" CausesValidation="False" Text="Aceptar" data-dismiss="modal"  Width="100%" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->
</asp:Content>
