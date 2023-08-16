<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteSolicitudRapido_Bandeja.aspx.cs" Inherits="alimentos.Pruebas.ReporteSolicitudRapido_Bandeja" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_BandejaSolicitudes" runat="server">
        <ContentTemplate>
            <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, delegaciones, delegaciones.tipo_delegacion, delegaciones.cat_almacen, cat_acuerdo" OrderBy="it.fechaGuardado DESC"
                EnableDelete="True" EnableInsert="True" EnableUpdate="True">
            </asp:EntityDataSource>
            <fieldset>
                <legend>Filtros</legend>
                <table style="width:100%;">
                    <tr>
                        <td style="width:20%;">Filtrar por Status:<br />
                            <asp:DropDownList ID="DDLStatus" runat="server" DataSourceID="edsStatus" DataTextField="descipcion" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="True" OnSelectedIndexChanged="DDLStatus_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-VER TODOS-"></asp:ListItem>
                            </asp:DropDownList>
                            <%--<asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status"
                                Where="it.id==10 OR it.id==12 OR it.id==5 OR it.id==7 OR it.id==8 OR it.id==6">--%>
                            <asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status">
                            </asp:EntityDataSource>
                        </td>
                        <td style="width:15%;">
                            Folio:<br />
                            <asp:TextBox ID="txtFiltroFolio" runat="server" Width="126px" OnTextChanged="txtFiltroFolio_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td style="width:15%;">
                            Destino:<br />
                            <asp:TextBox ID="txtFiltroDestino" runat="server" Width="126px" AutoPostBack="true" OnTextChanged="txtFiltroDestino_TextChanged"></asp:TextBox>
                        </td>
                        <td style="width:20%;">
                        </td>
                        <td style="width:15%;">
                        </td>
                        <td style="width:15%;">
                            <asp:Button ID="btnActualizarLista" runat="server" Text="Actualizar Lista" OnClick="btnActualizarLista_Click"/>
                        </td>
                    </tr>
                </table>
            </fieldset>
                <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                    <Animations>
                        <OnShowing>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShowing>
                        <OnShown>
                            <FadeIn Duration=".5" Fps="30" />
                        </OnShown>
                        <OnHiding>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHiding>
                        <OnHidden>
                            <FadeOut Duration=".5" Fps="30" />
                        </OnHidden>
                    </Animations>
                </ajaxToolkit:ModalPopupExtender>
                <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                    <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                    <hr />
                    <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
                </asp:Panel>
                <asp:Button ID="btn_dummy" runat="server" Style="display: none" />
                <legend>Lista de Solicitudes</legend>
                <asp:GridView ID="GVSolicitudes" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsSolicitud" GridLines="None"
                    RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"
                    AllowPaging="true"
                    PageSize="15"
                    OnRowUpdating="GVSolicitudes_RowUpdating"
                    OnRowUpdated="GVSolicitudes_RowUpdated"
                    OnRowDataBound="GVSolicitudes_RowDataBound"
                    OnRowCommand="GVSolicitudes_RowCommand"
                    OnRowCreated="GVSolicitudes_RowCreated"
                    OnPageIndexChanged="GVSolicitudes_PageIndexChanged"
                    OnSorted="GVSolicitudes_Sorted">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" Visible="false" />
                        <asp:TemplateField HeaderText="NO.">
                            <ItemTemplate>
                                <%# (GVSolicitudes.PageSize * GVSolicitudes.PageIndex) + (Container.DisplayIndex + 1) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Folio" SortExpression="folio">
                            <EditItemTemplate>
                                <asp:Label ID="Label13" runat="server" Text='<%# Eval("folio") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" runat="server" Text='<%# Bind("folio") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo de Destino" SortExpression="delegaciones.tipo_delegacion.tipo" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="lbltdEdit" runat="server" Text='<%# Eval("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltd" runat="server" Text='<%# Bind("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo de Solicitud" SortExpression="tipoDePedido.pedido" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="lbltpEdit" runat="server" Text='<%# Eval("tipoDePedido.pedido") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltp" runat="server" Text='<%# Bind("tipoDePedido.pedido") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" SortExpression="delegaciones.delegacion" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label15" runat="server" Text='<%# Eval("delegaciones.delegacion") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Día a surtir" SortExpression="dia_surtir" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label17" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Periodo de Consumo" SortExpression="periodo_consumo" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label16" runat="server" Text='<%# Eval("periodo_consumo") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" runat="server" Text='<%# Bind("periodo_consumo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Creado Por" SortExpression="userName" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label20" runat="server" Text='<%# Eval("userName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label8" runat="server" Text='<%# Bind("userName") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Fecha y Hora de Guardado" SortExpression="fechaGuardado" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label21" runat="server" Text='<%# Eval("fechaGuardado") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label9" runat="server" Text='<%# Bind("fechaGuardado") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Observaciones de la Solicitud" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="Label12" runat="server" Text='<%# Bind("observaciones") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="Label22" runat="server" Text='<%# Eval("observaciones") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <%--LISTADO DE ALMACENES--%>
                        <asp:TemplateField HeaderText="Almacén" SortExpression="delegaciones.cat_almacen.nombre" ItemStyle-Width="130px" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="lblAlmacenRelacionado" runat="server" Text='<%# Bind("delegaciones.cat_almacen.nombre") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblAlmacenRelacionadoEdit" runat="server" Text='<%# Eval("delegaciones.cat_almacen.nombre") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Observaciones de Validador" SortExpression="observaciones" ItemStyle-Width="130px" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="Label10" runat="server" Text='<%# Bind("observacionesValidador") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtObserVal" runat="server" Text='<%# Bind("observacionesValidador") %>' TextMode="MultiLine" Width="100px"></asp:TextBox>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="txtWE_observVal" runat="server" TargetControlID="txtObserVal" WatermarkText="Observaciones" WatermarkCssClass="marcaAgua"></ajaxToolkit:TextBoxWatermarkExtender>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ACUERDO" SortExpression="cat_acuerdo.descripcion" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="lblGVAcuerdo" runat="server" Text='<%# Bind("cat_acuerdo.descripcion") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblGVAcuerdoEdit" runat="server" Text='<%# Eval("cat_acuerdo.descripcion") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado" SortExpression="tipoStatus.descipcion">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Font-Bold="true" Text='<%# Bind("tipoStatus.descipcion") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="GVDDLStatus" runat="server" DataTextField="descipcion" DataValueField="id" AutoPostBack="true" OnSelectedIndexChanged="GVDDLStatus_SelectedIndexChanged"></asp:DropDownList>
                            </EditItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnReporte" Width="30px" runat="server" CausesValidation="false" CommandName="ReporteSolicitud" ImageUrl="~/Images/Iconos/VerDetalle.png" Text="Ver Solicitud" ToolTip="Ver Solicitud" CommandArgument='<%# Container.DataItemIndex %>' />
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnRevisar" Width="30px" runat="server" CausesValidation="false" CommandName="RevisarSolicitud" ImageUrl="~/Images/Iconos/Solicitud2.png" Text="Revisar" ToolTip="Revisar" CommandArgument='<%# Container.DataItemIndex %>' />
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnModificarStatus" Width="30px" runat="server" CausesValidation="false" CommandName="ModificarStatus" Text="Modificar Status" ImageUrl="~/Images/Iconos/ModificarEstatus.png" ToolTip="Modificar Estatus" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:ImageButton ID="lnkbtnActualizar" Width="30px" runat="server" CausesValidation="false" Text="Guardar" OnClick="lnkbtnActualizar_Click" ToolTip="Guardar" ImageUrl="~/Images/Iconos/Guardar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                <asp:ImageButton ID="lnkbtnCancelar" Width="30px" runat="server" CausesValidation="false" Text="Cancelar" OnClick="lnkbtnCancelar_Click" ToolTip="Cancelar" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                            </EditItemTemplate>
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
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
