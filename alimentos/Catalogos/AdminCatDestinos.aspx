<%@ Page Title="Administrar Destinos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatDestinos.aspx.cs" Inherits="alimentos.Delegacion.AdminCatDestinos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        var xPos, yPos;
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_beginRequest(BeginRequestHandler);
        prm.add_endRequest(EndRequestHandler);
        function BeginRequestHandler(sender, args) {
            xPos = $get('scrollDiv').scrollLeft;
            yPos = $get('scrollDiv').scrollTop;
        }
        function EndRequestHandler(sender, args) {
            $get('scrollDiv').scrollLeft = xPos;
            $get('scrollDiv').scrollTop = yPos;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress ID="updPanProg_AdminCatDestinos" runat="server" AssociatedUpdatePanelID="updPanel_AdminCatDestinos">
        <ProgressTemplate>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="150px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_AdminDestinos" runat="server" TargetControlID="updPanel_AdminCatDestinos">
                <Animations>
                  <OnUpdating>
                      <Sequence>
                      <FadeOut Duration=".2" Fps="30" />
                    </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                       <Sequence>
                      <FadeIn Duration=".2" Fps="30" />
                    </Sequence>
                  </OnUpdated>
                </Animations>
            </ajaxToolkit:UpdatePanelAnimationExtender>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="updPanel_AdminCatDestinos" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />
            <asp:EntityDataSource ID="eds_Almacen" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_almacen" EntityTypeFilter="cat_almacen"></asp:EntityDataSource>
            <asp:EntityDataSource ID="edsDelegacion" OnInserted="edsDelegacion_Inserted" runat="server" ConnectionString="name=alimentacionEntities"
                DefaultContainerName="alimentacionEntities" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="delegaciones" EnableDelete="True"
                Include="localidad.municipio,tipo_delegacion,cat_almacen,cat_Dependencia, cat_Dependencia.cat_Organizacion, delegaciones_opciones ">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasFiltradoEnlace" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas"
                OrderBy="it.NombrePersona"
                Where="it.CargoPersona=='Enlace Administrativo' OR it.CargoPersona=='Jefe de la Oficina de Servicios de Alimentación' OR it.CargoPersona=='Revisión de Alimentos' OR it.CargoPersona == 'Revisión de Almacén' OR it.CargoPersona == 'Administrador Abastecimientos'">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasFiltradoAdministradores" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas"
                OrderBy="it.NombrePersona"
                Where="it.CargoPersona=='Jefe de la Oficina de Servicios de Alimentación' OR it.CargoPersona=='Revisión de Alimentos' OR it.CargoPersona == 'Jefa de la Oficina de Abastecimiento' OR it.CargoPersona == 'Validador_Transito' OR it.CargoPersona == 'Validador_FuerzaCivil' OR it.CargoPersona == 'Validador_Logistica' OR it.CargoPersona == 'Administrador Abastecimientos'">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasFiltradoAutorizadores" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas"
                OrderBy="it.NombrePersona"
                Where="it.CargoPersona=='Delegado Administrativo' OR it.CargoPersona=='Autorizador_FuerzaCivil'">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasFiltradoVoBo" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas"
                OrderBy="it.NombrePersona"
                Where="it.CargoPersona=='VoBo'">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsPersonasFiltradoCapturista" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas"
                OrderBy="it.NombrePersona"
                Where="it.CargoPersona=='Capturista de Solicitudes'">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsTipoDelegacion" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_delegacion" EntityTypeFilter="tipo_delegacion" AutoGenerateWhereClause="True"
                OrderBy="it.tipo">
            </asp:EntityDataSource>
            <asp:EntityDataSource ID="edsCentroTrabajo" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="false" EntitySetName="cat_CentroTrabajo" EntityTypeFilter="cat_CentroTrabajo" OrderBy="it.Nombre" Where="it.Activo == true">
            </asp:EntityDataSource>
            <%--<asp:EntityDataSource ID="edsLocalidad" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="localidad" EntityTypeFilter="localidad">
                            </asp:EntityDataSource>--%>
            <asp:EntityDataSource ID="edsMunicipios" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="municipio"
                OrderBy="it.nombre_mpio">
            </asp:EntityDataSource>
            <fieldset id="field_agregaNuevo" runat="server">
                <%--<legend>NUEVO REGISTRO</legend>--%>
                <div class="card shadow-sm">
                    <div class="card-body">
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 70%;">
                                    <asp:FormView ID="fvDelegaciones" runat="server" DataKeyNames="iddelegacion" DataSourceID="edsDelegacion" DefaultMode="Insert" Width="900px"
                                        OnItemInserting="fvDelegaciones_ItemInserting"
                                        OnItemInserted="fvDelegaciones_ItemInserted">
                                        <InsertItemTemplate>
                                            <table id="tbDatosCapturaDelegacion" style="width: 100%">
                                                <tr>
                                                    <td style="width: 40%;">
                                                        <asp:Label ID="lblTipoDestino" runat="server" Text="TIPO DE DESTINO:"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfvTipoDestino" runat="server" ControlToValidate="ddlTipoDelegacion" InitialValue="0" ErrorMessage="Tipo de Destino" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />
                                                        <asp:DropDownList ID="ddlTipoDelegacion" AppendDataBoundItems="true" AutoPostBack="true" runat="server" DataSourceID="edsTipoDelegacion" DataTextField="tipo" DataValueField="id" OnSelectedIndexChanged="ddlTipoDelegacion_SelectedIndexChanged">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 30%;">
                                                        <asp:Label ID="lblDestino" runat="server" Text="NOMBRE:"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfvDestino" runat="server"
                                                            ControlToValidate="tbDestino" EnableClientScript="True" Display="Dynamic" InitialValue=""
                                                            ErrorMessage="Nombre" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />
                                                        <asp:TextBox ID="tbDestino" runat="server" Text='<%# Bind("delegacion") %>' />
                                                    </td>
                                                    <td style="width: 30%;">
                                                        <asp:Label ID="lblElementos" runat="server" Text="NÚMERO DE ELEMENTOS:"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfvElementos" runat="server"
                                                            ControlToValidate="tbElementos" EnableClientScript="True" Display="Dynamic" InitialValue=""
                                                            ErrorMessage="Número de Elementos" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />
                                                        <asp:TextBox ID="tbElementos" runat="server" Text='<%# Bind("elementos") %>' />
                                                        <ajaxToolkit:FilteredTextBoxExtender ID="ftbe_elementosAgregar" runat="server" TargetControlID="tbElementos" FilterMode="ValidChars" ValidChars="1234567890"></ajaxToolkit:FilteredTextBoxExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblTelefono" runat="server" Text="TELÉFONO:"></asp:Label>
                                                        <asp:TextBox ID="tbTelefono" runat="server" Text='<%# Bind("telefono") %>' />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDireccion" runat="server" Text="DIRECCIÓN:"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfvDireccion" runat="server"
                                                            ControlToValidate="tbDireccion" EnableClientScript="True" Display="Dynamic" InitialValue=""
                                                            ErrorMessage="Dirección" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />
                                                        <asp:TextBox ID="tbDireccion" runat="server" Text='<%# Bind("direccion") %>' />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCentroTrabajo" runat="server" Text="CENTRO DE TRABAJO"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfvCentroTrabajo" runat="server" ControlToValidate="ddlCentroTrabajo" InitialValue="0" ErrorMessage="Centro de trabajo" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />
                                                        <asp:DropDownList ID="ddlCentroTrabajo" AppendDataBoundItems="true" AutoPostBack="false" runat="server" DataSourceID="edsCentroTrabajo" DataTextField="Nombre" DataValueField="Id">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDiaEntrega" runat="server" Text="DÍA DE ENTREGA"></asp:Label>
                                                        <asp:DropDownList ID="ddlDiaEntrega" AppendDataBoundItems="true" runat="server">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                            <asp:ListItem Text="LUNES" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="MARTES" Value="2"></asp:ListItem>
                                                            <asp:ListItem Text="MIÉRCOLES" Value="3"></asp:ListItem>
                                                            <asp:ListItem Text="JUEVES" Value="4"></asp:ListItem>
                                                            <asp:ListItem Text="VIERNES" Value="5"></asp:ListItem>
                                                            <asp:ListItem Text="SÁBADO" Value="6"></asp:ListItem>
                                                            <asp:ListItem Text="DOMINGO" Value="7"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <%--<asp:RequiredFieldValidator ID="rfvDiaEntrega" runat="server" ControlToValidate="ddlDiaEntrega" InitialValue="0" ErrorMessage="<br><div align=center><b>DEBES SELECCIONAR DÍA DE ENTREGA</b></div>" ForeColor="Red" ValidationGroup="capturaDelegacion" />--%>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblMunicipio" runat="server" Text="MUNICIPIO:"></asp:Label>
                                                        <%-- <asp:RequiredFieldValidator ID="rfvMunicipio" runat="server" ControlToValidate="ddlMunicipio" InitialValue="0"
                    ErrorMessage="Municipio" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />--%>
                                                        <asp:DropDownList ID="ddlMunicipio" runat="server" AppendDataBoundItems="true" DataSourceID="edsMunicipios" DataTextField="nombre_mpio" DataValueField="cve_mpio" AutoPostBack="true" OnSelectedIndexChanged="ddlMunicipio_SelectedIndexChanged">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblLocalidad" runat="server" Text="LOCALIDAD:" Enabled="False"></asp:Label>
                                                        <%-- <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ControlToValidate="ddlLocalidad" InitialValue="0"
                    ErrorMessage="Localidad" ForeColor="Red" ValidationGroup="capturaDelegacion" Text="*" />--%>
                                                        <asp:DropDownList ID="ddlLocalidad" runat="server" DataTextField="NOM_LOC" DataValueField="idlocalidad" AppendDataBoundItems="true">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="3">
                                                        <hr />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblResponsable" runat="server" Text="RESPONSABLE/ENLACE:"></asp:Label>
                                                        <asp:DropDownList ID="ddlResponsable" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoEnlace"
                                                            DataTextField="NombrePersona" DataValueField="idpersona">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>

                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblValidador" runat="server" Text="VALIDADOR:"></asp:Label>
                                                        <asp:DropDownList ID="ddlValidador" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoAdministradores"
                                                            DataTextField="NombrePersona" DataValueField="idPersona">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblAutorizador" runat="server" Text="AUTORIZADOR:"></asp:Label>
                                                        <asp:DropDownList ID="ddlAutorizador" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoAutorizadores"
                                                            DataTextField="NombrePersona" DataValueField="idPersona">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblVoBo" runat="server" Text="Vo. Bo.:"></asp:Label>
                                                        <asp:DropDownList ID="ddlVoBo" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoVoBo"
                                                            DataTextField="NombrePersona" DataValueField="idPersona">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCapturista" runat="server" Text="CAPTURISTA:"></asp:Label>
                                                        <asp:DropDownList ID="ddlCapturista" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoCapturista" DataTextField="NombrePersona" DataValueField="idpersona">
                                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <div class="row justify-content-center">
                                                            <asp:Button ID="btnInsertar" CssClass="btn btn-outline-danger" runat="server" CausesValidation="True" CommandName="Insert" Text="Guardar nuevo destino" ValidationGroup="capturaDelegacion" />
                                                        </div>
                                                    </td>
                                                </tr>
                                                <%--<tr class="mt-3">
                                                            <td>
                                                                
                                                            </td>
                                                        </tr>--%>
                                            </table>
                                        </InsertItemTemplate>
                                    </asp:FormView>
                                </td>
                                <td>
                                    <asp:ValidationSummary ID="valSumObservaciones" runat="server" ValidationGroup="capturaDelegacion" DisplayMode="BulletList"
                                        HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                </td>
                            </tr>
                        </table>
                        <%--<hr />--%>
                    </div>
                </div>
            </fieldset>
            <br />
            <hr />
            <br />
            <fieldset>
                <legend>Lista de Destinos</legend>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 30%;">
                            <%--Buscar por Tipo de Destino:
                            <asp:TextBox ID="txtFiltro" runat="server" AutoPostBack="true" ToolTip="Filtrar por Unidad de Medida (Presione 'Enter' para buscar)"></asp:TextBox>--%>
                            <asp:Label ID="lblFiltroTipoDestino" runat="server" Text="Filtrar por Tipo de Destino:"></asp:Label>
                            <asp:DropDownList ID="ddlFiltroTipoDelegacion" AppendDataBoundItems="true" runat="server" AutoPostBack="true" DataSourceID="edsTipoDelegacion" DataTextField="tipo" DataValueField="id" OnSelectedIndexChanged="ddlFiltroTipoDelegacion_SelectedIndexChanged">
                                <asp:ListItem Text="-MOSTRAR TODOS-" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 30%;">
                            <asp:Label ID="lblFiltroDestino" runat="server" Text="Buscar Destino:"></asp:Label>
                            <asp:TextBox ID="txtFiltroDestino" runat="server" AutoPostBack="true" ToolTip="Buscar Destino (Presione 'Enter' para buscar)" OnTextChanged="txtFiltroDestino_TextChanged"></asp:TextBox>
                        </td>
                        <td style="width: 40%;">
                            <asp:RadioButtonList ID="rbl_Activo" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbl_Activo_SelectedIndexChanged">
                                <asp:ListItem Value="True" Selected="True">Activos</asp:ListItem>
                                <asp:ListItem Value="False">Inactivos</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:EntityDataSource runat="server" ID="eds_Dependencia" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                EnableFlattening="False" EntitySetName="cat_Dependencia" EntityTypeFilter="cat_Dependencia" OrderBy="it.descripcion">
                            </asp:EntityDataSource>
                            <asp:GridView ID="gvDelegaciones" runat="server" DataSourceID="edsDelegacion" AutoGenerateColumns="False" DataKeyNames="iddelegacion" AllowPaging="True" PageSize="10"
                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="True"
                                OnRowUpdating="gvDelegaciones_RowUpdating"
                                OnRowCommand="gvDelegaciones_RowCommand"
                                OnRowDataBound="gvDelegaciones_RowDataBound"
                                OnRowCreated="gvDelegaciones_RowCreated"
                                OnRowUpdated="gvDelegaciones_RowUpdated">
                                <Columns>
                                    <%--<asp:BoundField DataField="iddelegacion" HeaderText="ID" ReadOnly="True" SortExpression="iddelegacion" />--%>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (gvDelegaciones.PageSize * gvDelegaciones.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ID" SortExpression="iddelegacion">
                                        <EditItemTemplate>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblIDDeleg" runat="server" Text='<%# Bind("iddelegacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="id_tipo_delegacion" HeaderText="TIPO DE DESTINO" SortExpression="id_tipo_delegacion"/>--%>
                                    <asp:TemplateField HeaderText="TIPO DE DESTINO" SortExpression="id_tipo_delegacion">
                                        <EditItemTemplate>
                                            <%--  <%--ES MUCHO PODER!!!!--%>
                                            <asp:DropDownList ID="ddlGVTipoDelegacion" runat="server" DataSourceID="edsTipoDelegacion" DataTextField="tipo" DataValueField="id"
                                                SelectedValue='<%# Bind("id_tipo_delegacion") %>' AppendDataBoundItems="True">
                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <%--<asp:Label ID="lblid_tipo_delegacion" runat="server" Text='<%# Bind("id_tipo_delegacion") %>'></asp:Label>--%>
                                            <asp:Label ID="lblid_tipo_delegacion" runat="server" Text='<%# Bind("tipo_delegacion.tipo") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="delegacion" HeaderText="DESTINO" SortExpression="delegacion" />--%>
                                    <asp:TemplateField HeaderText="DESTINO" SortExpression="delegacion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="tbdelegacion" runat="server" Text='<%# Bind("delegacion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldelegacion" runat="server" Text='<%# Bind("delegacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="telefono" HeaderText="TELÉFONO" SortExpression="telefono" />--%>
                                    <asp:TemplateField HeaderText="TELÉFONO" SortExpression="telefono">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="tbtelefono" runat="server" Text='<%# Bind("telefono") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbltelefono" runat="server" Text='<%# Bind("telefono") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="direccion" HeaderText="DIRECCIÓN" SortExpression="direccion" />--%>
                                    <asp:TemplateField HeaderText="DIRECCIÓN" SortExpression="direccion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="tbdireccion" runat="server" Text='<%# Bind("direccion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldireccion" runat="server" Text='<%# Bind("direccion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="elementos" HeaderText="No. ELEMENTOS" SortExpression="elementos" />--%>
                                    <asp:TemplateField HeaderText="No. ELEMENTOS" SortExpression="elementos">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="tbelementos" runat="server" Text='<%# Bind("elementos") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbe_elementos" runat="server" TargetControlID="tbelementos" FilterMode="ValidChars" ValidChars="1234567890"></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblelementos" runat="server" Text='<%# Bind("elementos") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="diaentrega" HeaderText="DÍA DE ENTREGA" SortExpression="diaentrega" />--%>
                                    <asp:TemplateField HeaderText="DÍA DE ENTREGA" SortExpression="diaentrega">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlGVDiaEntrega" runat="server" AppendDataBoundItems="true">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="LUNES" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="MARTES" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="MIÉRCOLES" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="JUEVES" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="VIERNES" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="SÁBADO" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="DOMINGO" Value="7"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiaentrega" runat="server" Text='<%# Bind("diaentrega") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="idlocalidad" HeaderText="MUNICIPIO" SortExpression="idlocalidad" />--%>
                                    <asp:TemplateField HeaderText="MUNICIPIO" SortExpression="localidad.municipio.nombre_mpio">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlGVMunicipio" runat="server" AutoPostBack="true" DataSourceID="edsMunicipios" DataTextField="nombre_mpio" DataValueField="cve_mpio"
                                                OnSelectedIndexChanged="ddlGVMunicipio_SelectedIndexChanged"
                                                AppendDataBoundItems="True">
                                                <%--'<%# Bind("localidad.municipio.cve_mpio") %>'--%>
                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMunicipio" runat="server" Text='<%# Bind("localidad.municipio.nombre_mpio") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="idlocalidad" HeaderText="LOCALIDAD" SortExpression="idlocalidad" />--%>
                                    <asp:TemplateField HeaderText="LOCALIDAD" SortExpression="localidad.NOM_LOC">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlGVLocalidad" runat="server" DataTextField="NOM_LOC" DataValueField="idlocalidad"
                                                AppendDataBoundItems="True">
                                                <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblidlocalidad" runat="server" Text='<%# Bind("localidad.NOM_LOC") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PERSONAS RELACIONADAS">
                                        <EditItemTemplate>
                                            <asp:Label ID="gvlblPersonasRelacionadasResponsable" runat="server" Text="Responsable:"></asp:Label>
                                            <asp:DropDownList ID="gvddlResponsable" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoEnlace" DataTextField="NombrePersona" DataValueField="idpersona">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="gvlblPersonasRelacionadasValidador" runat="server" Text="Valida (Solicita):"></asp:Label>
                                            <asp:DropDownList ID="gvddlValidador" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoAdministradores" DataTextField="NombrePersona" DataValueField="idpersona">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="gvlblPersonasRelacionadasAutorizador" runat="server" Text="Autoriza:"></asp:Label>
                                            <asp:DropDownList ID="gvddlAutorizador" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoAutorizadores" DataTextField="NombrePersona" DataValueField="idpersona">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="gvlblPersonasRelacionadasVoBo" runat="server" Text="VoBo:"></asp:Label>
                                            <asp:DropDownList ID="gvddlVoBo" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoVoBo" DataTextField="NombrePersona" DataValueField="idpersona">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <%--<asp:Label ID="gvlblPersonasRelacionadasCapturista" runat="server" Text="Capturista:"></asp:Label>
                                            <asp:DropDownList ID="gvddlCapturista" runat="server" AppendDataBoundItems="true" DataSourceID="edsPersonasFiltradoCapturista" DataTextField="NombrePersona" DataValueField="idpersona">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>--%>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="gvlblPersonasRelacionadas" runat="server" Text=""></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ALMACÉN" SortExpression="cat_almacen.nombre">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlGVAlmacen" runat="server" AutoPostBack="true" AppendDataBoundItems="true" DataSourceID="eds_Almacen" DataTextField="nombre" DataValueField="idAlmacen">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAlmacen" runat="server" Text='<%# Eval("cat_almacen")!=null? Eval("cat_almacen.nombre"):"" %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DEPENDENCIA" SortExpression="cat_Dependencia.descripcion">
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlDependencia" runat="server" AutoPostBack="true" DataSourceID="eds_Dependencia" DataTextField="descripcion" DataValueField="id"
                                                AppendDataBoundItems="true">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDependencia" runat="server" Text='<%# Eval("cat_Dependencia")!=null? Eval("cat_Dependencia.descripcion"):"" %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="AGUA Y TORTILLA" ItemStyle-CssClass="ClassPunteado">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chbxAguaTortilla" runat="server" Checked='<%# Eval("delegaciones_opciones") != null && Convert.ToBoolean(Eval("delegaciones_opciones.PedidosAguaYTortilla").ToString()) == true %>' Enabled="false" />
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="chbxAguaTortilla" runat="server" Checked='<%# Eval("delegaciones_opciones") != null && Convert.ToBoolean(Eval("delegaciones_opciones.PedidosAguaYTortilla").ToString()) == true %>' />
                                        </EditItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:CheckBoxField DataField="delegaciones_opciones.PedidosAguaYTortilla" HeaderText="AGUA Y TORTILLA" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="ClassPunteado" />--%>
                                    <asp:CheckBoxField DataField="activo" HeaderText="ACTIVO" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="lbEditar" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Destino" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="false" Text="Actualizar" ToolTip="Actualizar Destino" OnClick="imgbtnActualizar_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                            <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelar_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        </EditItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                </Columns>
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
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
