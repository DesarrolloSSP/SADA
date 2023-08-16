<%@ Page Title="Validación de Solicitudes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecepcionSolicitudes.aspx.cs" Inherits="alimentos.OfAbastecimientos.RecepcionSolicitudes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <%--<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/css/bootstrap.min.css">--%>
    <style>
        /* Tooltip container */
        .tooltip {
            position: relative;
            display: inline-block;
            border-bottom: 1px dotted black; /* If you want dots under the hoverable text */
        }
        

            /* Tooltip text */
            .tooltip .tooltiptext {
                visibility: hidden;
                width: 220px;
                background-color: black;
                color: #fff;
                text-align: center;
                padding: 5px 0;
                border-radius: 6px;
                /* Position the tooltip text - see examples below! */
                position: absolute;
                z-index: 1;
            }

            /* Show the tooltip text when you mouse over the tooltip container */
            .tooltip:hover .tooltiptext {
                visibility: visible;
            }
        .auto-style1 {
            width: 10%;
        }
    </style>
    <asp:HiddenField ID="hfIdAcuerdoActual" runat="server" />

    <asp:UpdatePanel ID="updPanel_BandejaSolicitudes" runat="server">
        <ContentTemplate>
            <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
          EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, delegaciones, delegaciones.tipo_delegacion, delegaciones.cat_almacen, cat_acuerdo, cat_menu, solicitud_proveedores, solicitud_proveedores.cat_proveedores, solicitud_art_details, solicitud_art_details.cat_licitacion, solicitud_art_details.cat_licitacion.tipo_cat" OrderBy="it.fechaGuardado DESC"
          EnableDelete="True" EnableInsert="True" EnableUpdate="True">
            </asp:EntityDataSource>
            <fieldset>
                <legend>Filtros</legend>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 20%;">Filtrar por Status:<br />
                            <asp:DropDownList ID="DDLStatus" runat="server" DataSourceID="edsStatus" DataTextField="descipcion" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="True" OnSelectedIndexChanged="DDLStatus_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-VER TODOS-"></asp:ListItem>
                            </asp:DropDownList>
                            <%--<asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status"
                                Where="it.id==10 OR it.id==12 OR it.id==5 OR it.id==7 OR it.id==8 OR it.id==6">--%>
                            <asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableFlattening="False" EntitySetName="status" OrderBy="it.descipcion" Where="it.id != 15">
                            </asp:EntityDataSource>
                        </td>
                        <td class="auto-style1">Folio:<br />
                            <asp:TextBox ID="txtFiltroFolio" runat="server" Width="126px" OnTextChanged="txtFiltroFolio_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td class="auto-style1">Destino:<br />
                            <asp:TextBox ID="txtFiltroDestino" runat="server" Width="126px" AutoPostBack="true" OnTextChanged="txtFiltroDestino_TextChanged"></asp:TextBox>
                        </td>
                        <td style="width: 20%;">Creado por:<br />
                            <asp:DropDownList ID="ddlusuarios" runat="server" AutoPostBack="true" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlusuarios_SelectedIndexChanged">
                                 <asp:ListItem Value="0" Text="--Todos--"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 20%;">Ver solo<br />
                            <asp:CheckBox ID="chkMispedidos" runat="server" AutoPostBack="true" Text="Mis Solicitudes" OnCheckedChanged="chkMispedidos_CheckedChanged"/>
                        </td>
                        <td style="width: 15%;">

                            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                <ProgressTemplate>
                                    <table style="width: 100%; height: 100%;">
                                        <tr>
                                            <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                                                <asp:Image ID="imgCargandoTabla" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                                            </td>
                                        </tr>
                                    </table>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                        <td style="width: 15%;">
                            <asp:Button ID="btnActualizarLista" runat="server" Text="Actualizar Lista" OnClick="btnActualizarLista_Click" />
                        </td>
                    </tr>
                </table>
            </fieldset>

            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                <%--<Animations>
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
                </Animations>--%>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />


            <ajaxToolkit:ModalPopupExtender ID="mpeEspecifEntrega" runat="server" PopupControlID="pntlEspecifEntrega" OkControlID="btn_EE_Ok" TargetControlID="btnDummy2" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pntlEspecifEntrega" runat="server" CssClass="modalPopupAsigProv" align="center" Style="display: none">
                <asp:HiddenField ID="idSol" runat="server" />
                <asp:UpdatePanel ID="upEE" runat="server">
                    <ContentTemplate>
                        <h3>ESPECIFICACIÓN DE ENTREGA</h3>
                        <asp:Label ID="lblEspecificacionTexto" runat="server" Text=""></asp:Label>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                        <table>
                            <tr>
                                <td style="text-align: center;">
                                    <asp:Label ID="Label1" runat="server" Text="CATEGORÍA" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:Label ID="Label6" runat="server" Text="PROVEEDOR" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:Label ID="Label7" runat="server" Text="¿ENTREGA COMPLETA?" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lbl_EE_Categoria1" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lbl_EE_Proveedor1" runat="server" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:RadioButtonList ID="rblEE1" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="SÍ" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    <%--<asp:CheckBox ID="chbxEntregadoCompleto1" runat="server" />--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <hr style="border-color: darkblue; border-width: 1px;" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lbl_EE_Categoria2" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lbl_EE_Proveedor2" runat="server" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:RadioButtonList ID="rblEE2" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="SÍ" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    <%--<asp:CheckBox ID="chbxEntregadoCompleto2" runat="server" />--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <hr style="border-color: darkblue; border-width: 1px;" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lbl_EE_Categoria3" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lbl_EE_Proveedor3" runat="server" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:RadioButtonList ID="rblEE3" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="SÍ" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    <%--<asp:CheckBox ID="chbxEntregadoCompleto3" runat="server" />--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <hr style="border-color: darkblue; border-width: 1px;" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lbl_EE_Categoria4" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lbl_EE_Proveedor4" runat="server" />
                                </td>
                                <td style="text-align: center;">
                                    <asp:RadioButtonList ID="rblEE4" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="SÍ" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    <%--<asp:CheckBox ID="chbxEntregadoCompleto4" runat="server" />--%>
                                </td>
                            </tr>
                        </table>
                        <hr style="border-color: darkblue; border-width: 1px;" />
                        <asp:Label ID="lblEEAdvertencia" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
                        <hr style="border-color: darkblue; border-width: 1px;" />
                        <asp:Button ID="btn_EE_Guardar" runat="server" Text="Guardar" OnClick="btn_EE_Guardar_Click" />
                        <asp:Button ID="btn_EE_Cancelar" runat="server" Text="Cancelar" OnClick="btn_EE_Cancelar_Click" />
                        <asp:Button ID="btn_EE_Ok" runat="server" Text="Y" Style="display: none" />
                        <asp:Button ID="btn_EE_No" runat="server" Text="N" Style="display: none" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
            <asp:Button ID="btnDummy2" runat="server" Style="display: none" />



            <ajaxToolkit:ModalPopupExtender ID="mpeCambiarAcuerdo" runat="server" PopupControlID="pnlCambiarAcuerdo" OkControlID="Button3" TargetControlID="btnDummyCA" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnlCambiarAcuerdo" runat="server" CssClass="modalPopupAsigProv" align="center" Style="display: none">
                <asp:HiddenField ID="hfIDSolicitudCA" runat="server" />
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <h3>Modificación de acuerdo</h3>
                        <asp:Label ID="lblMsjAcuerdo" runat="server"></asp:Label>
                        <hr style="border-color: darkorange; border-width: 3px;" />

                        <asp:Button ID="btnGuardarCA" runat="server" Text="Aceptar y cambiar" OnClick="btnGuardarCA_Click" />
                        <asp:Button ID="btnCancelarCA" runat="server" Text="Cancelar" OnClick="btnCancelarCA_Click" />
                        <asp:Button ID="Button3" runat="server" Text="Y" Style="display: none" />
                        <asp:Button ID="Button4" runat="server" Text="N" Style="display: none" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdateProgress ID="updPanProg_CrearUsuario" runat="server">
                    <ProgressTemplate>
                        <table style="width: 100%; height: 100%;">
                            <tr>
                                <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                                    <h1>Espere por favor...</h1>
                                    <asp:Image ID="imgCargando" runat="server" ImageUrl="~/Images/Procesamiento/cargando_4.gif" Width="80px" />
                                </td>
                            </tr>
                        </table>
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </asp:Panel>
            <asp:Button ID="btnDummyCA" runat="server" Style="display: none" />






            <legend>Lista de Solicitudes</legend>
            <br />
            A: Abarrote | C: Carnes, Embutidos y Lácteos | F: Frutas y Verduras | D: Desechable | P: Platillos | Ag: Agua | T: Tortilla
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
                    <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" Visible="false" />
                    <asp:TemplateField HeaderText="NO.">
                        <ItemTemplate>
                            <%# (GVSolicitudes.PageSize * GVSolicitudes.PageIndex) + (Container.DisplayIndex + 1) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Folio">
                        <EditItemTemplate>
                            <asp:Label ID="Label13" runat="server" Text='<%# Eval("folio") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("folio") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Proveedor(es)">
                        <EditItemTemplate>
                            <div style="text-align: left">
                                <asp:Label ID="lblProveedoresSolicitud" runat="server"></asp:Label>
                            </div>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <div style="text-align: left">
                                <asp:Label ID="lblProveedoresSolicitud" runat="server"></asp:Label>
                            </div>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>
                    <%-- <asp:TemplateField HeaderText="Tipo de Destino" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="lbltdEdit" runat="server" Text='<%# Eval("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbltd" runat="server" Text='<%# Bind("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Tipo de Solicitud" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="lbltpEdit" runat="server" Text='<%# Eval("tipoDePedido.pedido") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbltp" runat="server" Text='<%# Bind("tipoDePedido.pedido") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Destino" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <%--<div class="tooltip">--%>
                            <asp:Label ID="Label15" runat="server" Text='<%# Eval("delegaciones.delegacion") %>'></asp:Label>
                            <%--                 <span class="tooltiptext"><%# Eval("observaciones") %></span>--%>
                            <%--  </div>--%>
                            <%--<br />
                            <span class="glyphicon glyphicon-comment" title='<%# Eval("observaciones") %>'></span>--%>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <%--           <div class="tooltip">--%>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                            <%--      <span class="tooltiptext"><%# Eval("observaciones") %></span>--%>
                            <%--            </div>--%>
                            <%--<br />
                            <span class="glyphicon glyphicon-comment" title='<%# Eval("observaciones") %>'></span>--%>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Día a surtir" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="Label17" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%#Eval("dia_surtir") != null ? Convert.ToDateTime(Eval("dia_surtir")).ToString("MMMM dd, yyyy") : "" %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Periodo de Consumo" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="Label16" runat="server" Text='<%# Eval("periodo_consumo") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("periodo_consumo") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Creado Por" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="Label20" runat="server" Text='<%# Eval("userName") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label8" runat="server" Text='<%# Bind("userName") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>
                    <%--  <asp:TemplateField HeaderText="Fecha y Hora de Guardado" ItemStyle-CssClass="ClassPunteado">
                        <EditItemTemplate>
                            <asp:Label ID="Label21" runat="server" Text='<%# Eval("fechaGuardado") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label9" runat="server" Text='<%# Bind("fechaGuardado") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="ClassPunteado" />
                    </asp:TemplateField>--%>
                    <%-- <asp:TemplateField HeaderText="Observaciones de la Solicitud" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="Label12" runat="server" Text='<%# Bind("observaciones") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="Label22" runat="server" Text='<%# Eval("observaciones") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>--%>
                    <%--LISTADO DE ALMACENES--%>
                    <%-- <asp:TemplateField HeaderText="Almacén" ItemStyle-Width="130px" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:Label ID="lblAlmacenRelacionado" runat="server" Text='<%# Bind("delegaciones.cat_almacen.nombre") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblAlmacenRelacionadoEdit" runat="server" Text='<%# Eval("delegaciones.cat_almacen.nombre") %>'></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Observaciones de Validador" ItemStyle-Width="130px" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:Label ID="Label10" runat="server" Text='<%# Bind("observacionesValidador") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtObserVal" runat="server" Text='<%# Bind("observacionesValidador") %>' TextMode="MultiLine" Width="100px"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtWE_observVal" runat="server" TargetControlID="txtObserVal" WatermarkText="Observaciones" WatermarkCssClass="marcaAgua"></ajaxToolkit:TextBoxWatermarkExtender>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <%--  <asp:TemplateField HeaderText="ACUERDO" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:Label ID="lblGVAcuerdo" runat="server" Text='<%# Bind("cat_acuerdo.descripcion") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblGVAcuerdoEdit" runat="server" Text='<%# Eval("cat_acuerdo.descripcion") %>'></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="MENÚ UTILIZADO" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:Label ID="lblgvMenuUtilizado" runat="server" Text='<%#Eval("cat_menu") != null ? Eval("cat_menu.descripcion").ToString().ToUpper() : " ---- "%>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblgvMenuUtilizado" runat="server" Text='<%#Eval("cat_menu") != null ? Eval("cat_menu.descripcion").ToString().ToUpper() : " ---- "%>'></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Font-Bold="true" Text='<%# Bind("tipoStatus.descipcion") %>'></asp:Label>
                            <br />
                            <asp:Label ID="lblDetalleEstatus" runat="server" Font-Bold="true"></asp:Label>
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
                    <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:ImageButton ID="btnEspecificarEntrega" Width="30px" runat="server" CausesValidation="false" CommandName="EspecificarEntrega" Text="Especificar Entrega" ImageUrl="~/Images/Iconos/Solicitud2.png" ToolTip="Especificar Entrega" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                        </ItemTemplate>
                        <EditItemTemplate></EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                        <ItemTemplate>
                            <asp:ImageButton ID="btnCambiarAcuerdo" Width="30px" runat="server" CausesValidation="false" CommandName="CambiarAcuerdo" Text="Actualizar el Acuerdo" ImageUrl="~/Images/Iconos/Actualizar_Acuerdo.png" ToolTip="Cambiar el acuerdo" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                        </ItemTemplate>
                        <EditItemTemplate></EditItemTemplate>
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
