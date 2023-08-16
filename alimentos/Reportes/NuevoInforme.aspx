<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevoInforme.aspx.cs" Inherits="alimentos.Reportes.NuevoInforme" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <script src="../Scripts/jquery-1.8.2.min.js"></script>
    <script src="../Scripts/jquery-ui-1.8.24.min.js"></script>
    <script src="../Scripts/Highcharts-4.0.1/js/highcharts.js" type="text/javascript"></script>
    <asp:UpdateProgress ID="updPanProg_Informe" runat="server" AssociatedUpdatePanelID="updPanel_Informes">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Procesando, espere por favor...</h1>
                        <asp:Image ID="imgCargando_4" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_Informe" runat="server" TargetControlID="updPanel_Informes">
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
    <%-- <asp:UpdatePanel ID="updPrueba" runat="server">
        <ContentTemplate>
                ID'S:<br />
            <asp:Timer ID="timPrueba" runat="server" Interval="5000" OnTick="timPrueba_Tick"></asp:Timer>
            <asp:Label ID="lblDummy" runat="server" Font-Size="Larger"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>--%>
    <asp:UpdatePanel ID="updPanel_Informes" runat="server">
        <ContentTemplate>
            <table style="width: 100%;">
                <tr>
                    <td style="width: 5%;"></td>
                    <td style="width: 35%;">
                        <asp:Label ID="lblPresentacion" runat="server" Text="SELECCIONE UN TIPO DE INFORME DE LA LISTA:" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 55%;"></td>
                    <td style="width: 5%;"></td>
                </tr>
                <tr>
                    <td></td>
                    <td style="text-align: center;">
                        <asp:DropDownList ID="ddl_TipoDeInforme" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_TipoDeInforme_SelectedIndexChanged">
                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            <asp:ListItem Text="INFORME POR SOLICITUD" Value="1" />
                            <%--<asp:ListItem Text="INFORME POR SOLICITUD-'SEGMENTO'" Value="11" />--%>
                            <asp:ListItem Text="INFORME POR DESTINO" Value="2" />
                            <asp:ListItem Text="INFORME POR TIPO DE DESTINO" Value="3" />
                            <asp:ListItem Text="INFORME POR PROVEEDOR" Value="4" />
                            <asp:ListItem Text="INFORME POR ALMACÉN" Value="5" />
                            <%--<asp:ListItem Text="INFORME POR DEPENDENCIA" Value="7" />
                            <asp:ListItem Text="INFORME POR FUNCIÓN" Value="8" />
                            <asp:ListItem Text="INFORME POR PROGRAMA" Value="9" />
                            <asp:ListItem Text="INFORME POR ORGANIZACIÓN" Value="10" />
                            <asp:ListItem Text="INFORME COMPLETO" Value="6" />--%>
                        </asp:DropDownList>
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2">
                        <asp:Label ID="lblNota" runat="server" Text="<b>IMPORTANTE</b>:La información desplegada corresponde a artículos solicitados, mas no entregados, además de que puede o no contener artículos no licitados (cuyo precio puede variar), por lo que las cantidades son solo aproximadas." />
                        <asp:HiddenField ID="hfIdInforme" runat="server" />
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <%-- #################################################### SECCIÓN - INFORME POR SOLICITUD ####################################################--%>
                        <fieldset id="FSSeccion_Solicitud" runat="server">
                            <legend>INFORME POR SOLICITUD</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFolioSolicitud" Text="FOLIO:" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfv_FolioSolicitud" ControlToValidate="txtFolioSolicitud" runat="server" InitialValue="" Text="*" ForeColor="Red" ValidationGroup="folio" />
                                        <br />
                                        <asp:TextBox ID="txtFolioSolicitud" runat="server" OnTextChanged="txtFolioSolicitud_TextChanged" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR SOLICITUD-SEGMENTO ####################################################--%>
                        <fieldset id="FSSeccion_SolicitudSegmento" runat="server">
                            <legend>INFORME POR SOLICITUD - 'SEGMENTO'</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFolioSolSeg" Text="FOLIO:" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfv_FolioSolSeg" ControlToValidate="txtFolioSolSeg" runat="server" InitialValue="" Text="*" ForeColor="Red" ValidationGroup="folio" />
                                        <br />
                                        <asp:TextBox ID="txtFolioSolSeg" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR DESTINO ##############################################--%>
                        <fieldset id="FSSeccion_Destino" runat="server">
                            <legend>INFORME POR DESTINO</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE UN TIPO DE DESTINO:
                                        <asp:RequiredFieldValidator ID="rfvTipoDestino_SeccionDestino" ControlToValidate="ddlTipoDestino_SeccionDestino" runat="server" InitialValue="0"
                                            Text="*" ForeColor="Red" ValidationGroup="ci" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlTipoDestino_SeccionDestino" runat="server" AppendDataBoundItems="true" DataSourceID="eds_TiposDestino" DataTextField="tipo"
                                            DataValueField="id" AutoPostBack="true">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%;">SELECCIONE UN DESTINO:
                                        <asp:RequiredFieldValidator ID="rfvDestino" ControlToValidate="ddlTipoDestino_SeccionDestino" runat="server" InitialValue="0" Text="*" ForeColor="Red"
                                            ValidationGroup="ci" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlDestino" runat="server" DataSourceID="edsDestino" DataTextField="delegacion" DataValueField="iddelegacion"
                                            OnSelectedIndexChanged="ddlDestino_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsDestino" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="delegaciones" AutoGenerateWhereClause="false"
                                            Where="(it.id_tipo_delegacion == @id_tipo_delegacion)"
                                            OrderBy="it.delegacion">
                                            <WhereParameters>
                                                <asp:ControlParameter ControlID="ddlTipoDestino_SeccionDestino" DefaultValue="0" Name="id_tipo_delegacion" PropertyName="SelectedValue" Type="Int32" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>

                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center">
                                        <hr style="border: groove" />
                                        <h5>DESTINO SELECCIONADO:</h5>
                                        <b>
                                            <asp:Label ID="lblDestinoSeleccionado" runat="server" /></b>
                                        <asp:ImageButton ID="imgBtnCancelarDestino" runat="server" ImageUrl="~/Images/Iconos/Cancelar.png" ToolTip="Cancelar" AlternateText="Cancelar" Height="25px" OnClick="imgBtnCancelarDestino_Click" />
                                        <asp:HiddenField ID="hfIdDestino" runat="server" />
                                        <hr style="border: groove" />

                                    </td>
                                </tr>
                                <tr>
                                    <td>Ó BUSQUE UN DESTINO POR NOMBRE:
                                        <asp:TextBox ID="txtDestino" runat="server" AutoPostBack="true" />
                                        <asp:EntityDataSource ID="edsDestinos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="delegaciones" EntityTypeFilter="delegaciones" Include="tipo_delegacion">
                                        </asp:EntityDataSource>
                                        <asp:QueryExtender ID="qe_BuscarDestinoPorNombre" runat="server" TargetControlID="edsDestinos">
                                            <asp:SearchExpression SearchType="Contains" DataFields="delegacion">
                                                <asp:ControlParameter ControlID="txtDestino" />
                                            </asp:SearchExpression>
                                        </asp:QueryExtender>

                                        <asp:GridView ID="gvDestinos" runat="server" AutoGenerateColumns="False"
                                            AllowPaging="True" PageSize="5"
                                            GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="True"
                                            DataSourceID="edsDestinos" DataKeyNames="iddelegacion"
                                            OnRowCreated="gvDestinos_RowCreated"
                                            OnRowUpdated="gvDestinos_RowUpdated"
                                            OnRowCommand="gvDestinos_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="NO.">
                                                    <ItemTemplate>
                                                        <%# (gvDestinos.PageSize * gvDestinos.PageIndex) + (Container.DisplayIndex + 1) %>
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
                                                <asp:TemplateField HeaderText="TIPO DE DESTINO" SortExpression="id_tipo_delegacion">
                                                    <EditItemTemplate>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblid_tipo_delegacion" runat="server" Text='<%# Bind("tipo_delegacion.tipo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DESTINO" SortExpression="delegacion">
                                                    <EditItemTemplate>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldelegacion" runat="server" Text='<%# Bind("delegacion") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No. ELEMENTOS" SortExpression="elementos">
                                                    <EditItemTemplate>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblelementos" runat="server" Text='<%# Bind("elementos") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle CssClass="ClassPunteado" />
                                                </asp:TemplateField>
                                                <asp:TemplateField ShowHeader="False">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgBtnSeleccionar" runat="server" CausesValidation="false" CommandName="SeleccionarDestino" Text="Seleccionar" ToolTip="Seleccionar Destino"
                                                            ImageUrl="~/Images/Iconos/Seleccionar.png" CommandArgument='<%# Container.DataItemIndex %>' Width="30px" Height="25px"></asp:ImageButton>
                                                    </ItemTemplate>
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
                        <%-- #################################################### SECCIÓN - INFORME POR TIPO DE DESTINO ######################################--%>
                        <fieldset id="FSSeccion_Tipo_Destino" runat="server">
                            <legend>INFORME POR TIPO DE DESTINO</legend>

                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE UN TIPO DE DESTINO:
                                        <asp:RequiredFieldValidator ID="frv_TipoDestino" ControlToValidate="ddl_TipoDestino" runat="server" InitialValue="0" Text="*" ForeColor="Red" ValidationGroup="CreacionInforme" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddl_TipoDestino" runat="server" AppendDataBoundItems="true" DataSourceID="eds_TiposDestino" DataTextField="tipo" DataValueField="id">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="eds_TiposDestino" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="tipo_delegacion"
                                            OrderBy="it.tipo">
                                        </asp:EntityDataSource>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>

                        <%-- #################################################### SECCIÓN - INFORME POR PROVEEDOR ##############################################--%>
                        <fieldset id="FSSeccion_Proveedor" runat="server">
                            <legend>INFORME POR PROVEEDOR</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE UN PROVEEDOR:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlProveedor" runat="server" AppendDataBoundItems="true" DataSourceID="edsProveedores" DataTextField="nombre" DataValueField="id">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsProveedores" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores" OrderBy="it.nombre">
                                        </asp:EntityDataSource>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR ALMACÉN ##############################################--%>
                        <fieldset id="FSSeccion_Almacen" runat="server">
                            <legend>INFORME POR ALMACÉN</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE UN ALMACÉN:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlAlmacen" runat="server" AppendDataBoundItems="true" DataSourceID="edsAlmacen" DataTextField="nombre" DataValueField="idAlmacen">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0" />
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsAlmacen" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_almacen" EntityTypeFilter="cat_almacen">
                                        </asp:EntityDataSource>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>



                        <%-- #################################################### SECCIÓN - INFORME POR DEPENDENCIA ##############################################--%>
                        <fieldset id="FSSeccion_Dependencia" runat="server">
                            <legend>INFORME POR DEPENDENCIA</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE LA DEPENDENCIA:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlDependencia" runat="server" AppendDataBoundItems="true"
                                            AutoPostBack="true" DataSourceID="edsDependencia" DataTextField="descripcion" DataValueField="id">
                                            <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:EntityDataSource runat="server" ID="edsDependencia" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_Dependencia" EntityTypeFilter="cat_Dependencia">
                                        </asp:EntityDataSource>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR FUNCIÓN ##############################################--%>
                        <fieldset id="FSSeccion_Funcion" runat="server">
                            <legend>INFORME POR FUNCIÓN</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE LA FUNCIÓN:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlFuncion" runat="server" AppendDataBoundItems="true"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR PROGRAMA ##############################################--%>
                        <fieldset id="FSSeccion_Programa" runat="server">
                            <legend>INFORME POR PROGRAMA</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE EL PROGRAMA:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlPrograma" runat="server" AppendDataBoundItems="True"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <%-- #################################################### SECCIÓN - INFORME POR ORGANIZACIÓN ##############################################--%>
                        <fieldset id="FSSeccion_Organizacion" runat="server">
                            <legend>INFORME POR ORGANIZACIÓN</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">SELECCIONE LA ORGANIZACIÓN:
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlOrganizacion" runat="server" AppendDataBoundItems="True"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>




                        <%-- #################################################### SECCIÓN - INFORME COMPLETO ####################################################--%>
                        <fieldset id="FSSeccion_Completo" runat="server">
                            <legend>INFORME COMPLETO</legend>
                            <%--<h4>SELECCIONE ALGÚN FILTRO DE FECHA PARA LA GENERACIÓN DE INFORMACIÓN TOTAL</h4>--%>
                            <h5>En remodelación, disculpe las molestias</h5>
                        </fieldset>
                    </td>
                    <td>
                        <%-- #################################################### SECCIÓN - FILTROS ####################################################--%>
                        <fieldset id="FSSeccion_Filtros" runat="server">
                            <legend>FILTROS</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 15%;">
                                        <asp:RadioButtonList ID="rblFiltro_Seleccion" runat="server" OnSelectedIndexChanged="rblFiltro_Seleccion_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="NINGUNO" Value="0" Selected="True" />
                                            <%--<asp:ListItem Text="DÍA" Value="1" />--%>
                                            <asp:ListItem Text="MES" Value="2" />
                                            <asp:ListItem Text="AÑO" Value="3" />
                                            <asp:ListItem Text="PERIODO" Value="4" />
                                        </asp:RadioButtonList>
                                    </td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="lblFiltro_FechaInicio" runat="server" /><br />
                                        <asp:TextBox ID="txtFiltro_FechaInicio" runat="server" />
                                        <ajaxToolkit:CalendarExtender ID="ceFiltro_Inicio" runat="server" TargetControlID="txtFiltro_FechaInicio" PopupButtonID="txtFiltro_FechaInicio" />
                                    </td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="lblFiltro_FechaFin" runat="server" /><br />
                                        <asp:TextBox ID="txtFiltro_FechaFin" runat="server" />
                                        <ajaxToolkit:CalendarExtender ID="ceFiltro_Fin" runat="server" TargetControlID="txtFiltro_FechaFin" PopupButtonID="txtFiltro_FechaFin" />
                                    </td>
                                    <td style="width: 55%;">
                                        <asp:Button ID="btnCrearInforme" runat="server" Text="CREAR INFORME" CausesValidation="true" ValidationGroup="tipo_destino" OnClick="btnCrearInforme_Click" />

                                        <asp:CompareValidator ID="cvFiltroFechas" runat="server" Display="Dynamic" ControlToValidate="txtFiltro_FechaFin" ControlToCompare="txtFiltro_FechaInicio" Operator="GreaterThanEqual"
                                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="La fecha final debe ser mayor o igual a la inicial"
                                            ValidationGroup="tipo_destino" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2">
                        <%-- <====================================================> SECCIÓN - INFORMACIÓN DINÁMICA <===============================================>--%>
                        <fieldset id="FSSeccion_Informacion" runat="server">
                            <legend>INFORMACIÓN</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td colspan="2" style="text-align: center; font-size: x-large; font-weight: bold;">
                                        <asp:Label ID="lblInfoFechaFiltrado" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="text-align: center; font-size: larger; font-weight: bold;">
                                        <asp:Label ID="lblInfoGeneralInforme" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="text-align: right;">
                                        <br />
                                        <asp:Label ID="lblInfoFechaGeneracionInforme" runat="server" Font-Bold="true" />
                                        <br />
                                        <asp:Label ID="lblTiempoRealizacion" Font-Size="Small" runat="server" Font-Bold="true" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%; vertical-align: central;">
                                        <fieldset id="FSInforme_Categorias" runat="server">
                                            <legend>RESUMEN POR CATEGORÍAS</legend>
                                            <table>
                                                <tr>
                                                    <td>ABARROTES:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeAbarrote" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>CARNES:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeCarnes" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>FRUTAS Y VERDURAS:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeFrutasYVerduras" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>DESECHABLES:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeDesechables" runat="server" />
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td>PLATILLOS:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformePlatillos" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>AGUA:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeAgua" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>TORTILLA:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeTortilla" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <hr />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>TOTAL:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblInformeTotal" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <hr />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>CANTIDAD TOTAL DE ARTÍCULOS:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblTotalArticulos" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>CANTIDAD TOTAL DE ARTÍCULOS CON PROVEEDOR:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblTotalArticulosProveedor" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                    <td rowspan="4" style="width: 70%; text-align: center; align-content: center;">
                                        <fieldset id="FSInforme_Listado_General" runat="server">
                                            <legend>LISTADO</legend>
                                            <asp:GridView ID="gvListadoGeneral" runat="server" AutoGenerateColumns="False" DataKeyNames="idItem"
                                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                                                OnSorting="gvListadoGeneral_Sorting">
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="lblNoDatos" runat="server" Text="SIN DATOS"></asp:Label>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="NO.">
                                                        <ItemTemplate>
                                                            <%# (gvListadoGeneral.PageSize * gvListadoGeneral.PageIndex) + (Container.DisplayIndex + 1) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionItem" runat="server" Text='<%# Eval("DescripcionItem") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField DataField="DescripcionItem" HeaderText="DESCRIPCIÓN" SortExpression="DescripcionItem" />--%>
                                                    <asp:BoundField DataField="TotalArticulos" HeaderText="ARTÍCULOS" SortExpression="TotalArticulos" />
                                                    <asp:TemplateField HeaderText="ABARROTES" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvA" runat="server" Text='<%# Eval("SubCantidadA", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CARNES" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvC" runat="server" Text='<%# Eval("SubCantidadC", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="FRUTAS Y VERDURAS" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvFV" runat="server" Text='<%# Eval("SubCantidadFV", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DESECHABLES" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvD" runat="server" Text='<%# Eval("SubCantidadD", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="PLATILLOS" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvP" runat="server" Text='<%# Eval("SubCantidadP", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="AGUA" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvD" runat="server" Text='<%# Eval("SubCantidadAg", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="TORTILLA" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvT" runat="server" Text='<%# Eval("SubCantidadTo", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="TOTAL" SortExpression="CantidadItem">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItem" runat="server" Text='<%# Eval("CantidadItem", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ShowHeader="False">
                                                        <ItemTemplate>
                                                            <%--<asp:ImageButton ID="imgBtnVisualizar" runat="server" AlternateText="Visualizar Información" ToolTip="Visualizar Información de este elemento" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CommandName="VisualizarInformacionItem" ImageUrl="~/Images/Iconos/AsignarTodos.png" Style="width: 40px; height: 40px;" />--%>
                                                        </ItemTemplate>
                                                        <ItemStyle CssClass="ClassPunteado" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </fieldset>
                                        <fieldset id="FSInforme_Listado_Proveedor" runat="server">
                                            <legend>LISTADO</legend>
                                            <asp:GridView ID="gvListadoProveedor" runat="server" AutoGenerateColumns="False" DataKeyNames="idItem"
                                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                                                OnSorting="gvListadoProveedor_Sorting">
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="lblGVLPNoDatos" runat="server" Text="SIN DATOS"></asp:Label>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="NO.">
                                                        <ItemTemplate>
                                                            <%# (gvListadoProveedor.PageSize * gvListadoProveedor.PageIndex) + (Container.DisplayIndex + 1) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SOLICITUD" SortExpression="FolioSolicitud">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFolioSolicitud" runat="server" Text='<%# Eval("FolioSolicitud") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField DataField="FolioSolicitud" HeaderText="SOLICITUD" SortExpression="FolioSolicitud" />--%>
                                                    <asp:BoundField DataField="PeriodoConsumoSolicitud" HeaderText="PERIODO DE CONSUMO" SortExpression="PeriodoConsumoSolicitud" />
                                                    <asp:BoundField DataField="totalDiasPeriodo" HeaderText="DÍAS DE CONSUMO" SortExpression="totalDiasPeriodo" />
                                                    <asp:BoundField DataField="totalDiasUtilizados" HeaderText="DÍAS CONSIDERADOS" SortExpression="totalDiasUtilizados" />
                                                    <asp:BoundField DataField="PorcentajePeriodoConsumo" HeaderText="(%) DEL PERIODO DE CONSUMO" SortExpression="PorcentajePeriodoConsumo" DataFormatString="{0:P4}" />
                                                    <asp:BoundField DataField="totalArticulosSolicitud" HeaderText="TOTAL DE ARTÍCULOS" SortExpression="totalArticulosSolicitud" />
                                                    <asp:BoundField DataField="totalArticulosDelProveedor" HeaderText="ARTÍCULOS SOLICITADOS AL PROVEEDOR" SortExpression="totalArticulosDelProveedor" />
                                                    <asp:BoundField DataField="PorcentajeArticulosProv" HeaderText="(%) DE ARTÍCULOS SOLICITADOS DEL PROVEEDOR" SortExpression="PorcentajeArticulosProv" DataFormatString="{0:P4}" />
                                                    <asp:TemplateField HeaderText="CANTIDAD MONETARIA SOLICITADA" SortExpression="CantidadMonetariaSolicitada">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadMonetariaSolicitada" runat="server" Text='<%# Eval("CantidadMonetariaSolicitada", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </fieldset>
                                        <fieldset id="FSInforme_Listado_SolSec" runat="server">
                                            <legend>LISTADO</legend>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 20%;"></td>
                                                    <td style="width: 25%;">FILTRAR POR FOLIO:<br />
                                                        <asp:TextBox ID="txtBuscarSolSegFolio" runat="server" />

                                                    </td>
                                                    <td style="width: 25%;">FILTRAR POR PROVEEDOR:
                                                        <asp:DropDownList ID="ddlBuscarSolSegProveedor" runat="server"></asp:DropDownList>
                                                    </td>
                                                    <td style="width: 20%;">
                                                        <asp:Button ID="btnSolSegBuscar" runat="server" Text="BUSCAR" OnClick="btnSolSegBuscar_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:GridView ID="gvSolicitudesSegmento" runat="server" AutoGenerateColumns="False" DataKeyNames="idItemSD"
                                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true">
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="lblGVSDNoDatos" runat="server" Text="SIN DATOS"></asp:Label>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="NO.">
                                                        <ItemTemplate>
                                                            <%# (gvSolicitudesSegmento.PageSize * gvSolicitudesSegmento.PageIndex) + (Container.DisplayIndex + 1) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="SOLICITUD" SortExpression="FolioSolicitud">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFolioSolicitud" runat="server" Text='<%# Eval("FolioSolicitud") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField DataField="FolioSolicitud" HeaderText="SOLICITUD" SortExpression="FolioSolicitud" />--%>
                                                    <asp:BoundField DataField="PeriodoConsumoSolicitud" HeaderText="PERIODO DE CONSUMO" SortExpression="PeriodoConsumoSolicitud" />
                                                    <asp:BoundField DataField="TotalArticulos" HeaderText="TOTAL DE ARTÍCULOS" SortExpression="TotalArticulos" />
                                                    <asp:BoundField DataField="Abarrotes" HeaderText="ABARROTES (#)" SortExpression="Abarrotes" />
                                                    <asp:BoundField DataField="Carnes" HeaderText="CARNES, EMBUTIDOS Y LÁCTEOS (#)" SortExpression="Carnes" />
                                                    <asp:BoundField DataField="FrutasVerduras" HeaderText="FRUTAS Y VERDURAS (#)" SortExpression="FrutasVerduras" />
                                                    <asp:BoundField DataField="Desechables" HeaderText="DESECHABLES (#)" SortExpression="Desechables" />
                                                    <asp:BoundField DataField="Platillos" HeaderText="PLATILLOS (#)" SortExpression="Platillos" />
                                                    <asp:BoundField DataField="Agua" HeaderText="AGUA (#)" SortExpression="Agua" />
                                                    <asp:BoundField DataField="Tortilla" HeaderText="TORTILLA (#)" SortExpression="Tortilla" />
                                                    <asp:BoundField DataField="Estatus" HeaderText="ESTATUS" SortExpression="Estatus" />
                                                </Columns>
                                            </asp:GridView>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%; text-align: center; align-content: center; vertical-align: top;">
                                        <fieldset id="FSInforme_Datos" runat="server">
                                            <legend>DATOS</legend>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td colspan="2"><b>MÁXIMO</b></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="lblInformeMaximo" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2"><b>MÍNIMO</b></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="lblInformeMinimo" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2"><b>CANTIDAD PROMEDIO</b></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="lblInformePromedio" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 30%; text-align: center; align-content: center; vertical-align: top;">
                                        <fieldset id="FSInforme_Proveedores" runat="server">
                                            <legend>PROVEEDORES</legend>
                                            <asp:GridView ID="gvProveedoresCorto" runat="server" AutoGenerateColumns="False" DataKeyNames="idItemProv"
                                                GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                                                OnSorting="gvProveedoresCorto_Sorting">
                                                <EmptyDataTemplate>
                                                    <asp:Label ID="lblNoDatos" runat="server" Text="SIN DATOS"></asp:Label>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="NO.">
                                                        <ItemTemplate>
                                                            <%# (gvProveedoresCorto.PageSize * gvProveedoresCorto.PageIndex) + (Container.DisplayIndex + 1) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="PROVEEDOR" SortExpression="DescripcionItemProv">
                                                        <ItemTemplate> 
                                                            <asp:Label ID="lblDescripcionItemProv" runat="server" Text='<%# Eval("DescripcionItemProv").ToString() + (Eval("ListaSolicitudesNoAsignadas") != null ? "<br />" + Eval("ListaSolicitudesNoAsignadas").ToString() : "") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField DataField="DescripcionItemProv" HeaderText="PROVEEDOR" SortExpression="DescripcionItemProv" />--%>
                                                    <asp:BoundField DataField="TotalArticulos" HeaderText="ARTÍCULOS SOLICITADOS" SortExpression="TotalArticulos" />
                                                    <asp:BoundField DataField="PorcentajeSolicitado" HeaderText="ARTÍCULOS SOLICITADOS (%)" SortExpression="PorcentajeSolicitado" DataFormatString="{0:P2}" />
                                                    <asp:TemplateField HeaderText="TOTAL" SortExpression="CantidadItemProv">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCantidadItemProvT" runat="server" Text='<%# Eval("CantidadItemProv", "{0:c}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 60%;"></td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td></td>
                </tr>
            </table>
            <%--<table>
                <tr>
                    <td>
                        <asp:Label ID="lblDumpA" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblDumB" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblDumbC" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
