<%@ Page Title="Bandeja de Solicitudes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bandeja.aspx.cs" Inherits="alimentos.Bandeja" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <%--    <script type="text/javascript">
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
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:HiddenField ID="hfIdAcuerdoActual" runat="server" />


    <%-- <asp:Button ID="btnDummy_ConfirmaReutilizacion" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaReutilizacion" runat="server" TargetControlID="btnDummy_ConfirmaReutilizacion"
        PopupControlID="pnl_ConfirmaReutilizacion" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCR" CancelControlID="btnNoCR">
        <Animations>
        </Animations>
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaReutilizacion" CssClass="modalPopup" align="center" Style="display: none">
        <asp:Label ID="lbl_ConfirmarReutilizacion" runat="server"></asp:Label>
        <hr />
        <asp:Button ID="btn_ConfirmarReutilizacion" runat="server" Text="Reutilizar" OnClick="btn_ConfirmarReutilizacion_Click" />
        <asp:Button ID="btn_CancelarReutilizacion" runat="server" Text="Cancelar" OnClick="btn_CancelarReutilizacion_Click" />
        <asp:Button ID="btnOkCR" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCR" runat="server" Text="N" Style="display: none" />
    </asp:Panel>--%>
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
    </style>
    <asp:Button ID="btnDummy_ConfirmaReutilizacion" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaReutilizacion" runat="server" TargetControlID="btnDummy_ConfirmaReutilizacion"
        PopupControlID="pnl_ConfirmaReutilizacion" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCRN" CancelControlID="btnNoCRN">
        <Animations>
        </Animations>
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaReutilizacion" CssClass="modalPopup" align="center" Style="display: none">
        <asp:UpdatePanel ID="upReutilizar" runat="server">
            <ContentTemplate>
                <asp:Label ID="lbl_ConfirmarReutilizacionNormal" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_ConfirmarReutilizacion" runat="server" Text="Reutilizar" OnClick="btn_ConfirmarReutilizacion_Click" />
                <asp:Button ID="btn_CancelarReutilizacion" runat="server" Text="Cancelar" OnClick="btn_CancelarReutilizacion_Click" />
                <asp:Button ID="btnOkCRN" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btnNoCRN" runat="server" Text="N" Style="display: none" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>


    <asp:Button ID="btnDummy_ConfirmaReutilizacionSolicitud" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaReutilizacionSolicitud" runat="server" TargetControlID="btnDummy_ConfirmaReutilizacionSolicitud"
        PopupControlID="pnl_ConfirmaReutilizacionSolicitud" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCR" CancelControlID="btnNoCR">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaReutilizacionSolicitud" CssClass="modalPopupReut" align="center" Style="display: none">
        <asp:Label ID="lbl_ConfirmarReutilizacion" runat="server"></asp:Label>
        <hr />
        <table style="width: 100%; text-align: center;">
            <tr>
                <td style="width: 40%;">
                    <asp:ImageButton ID="imgBtnRNuevoFolio" runat="server" ImageUrl="~/Images/Iconos/Reutilizacion.png" OnClick="imgBtnRNuevoFolio_Click" Width="100px" />
                </td>
                <td style="width: 10%;"></td>
                <td style="width: 40%;">
                    <asp:ImageButton ID="imgBtnRMismoFolio" runat="server" ImageUrl="~/Images/Iconos/ReutilizacionMismoFolio.png" OnClick="imgBtnRMismoFolio_Click" Width="100px" />
                </td>
            </tr>
            <tr>
                <td>
                    <p style="text-align: justify;">
                        <asp:Label ID="lblTextoNuevoFolio" runat="server"
                            Text="Dé clic en la imagen para reutilizar la solicitud, generando un nuevo folio (proceso normal)."></asp:Label>
                    </p>
                </td>
                <td style="width: 10%;"></td>
                <td>
                    <p style="text-align: justify;">
                        <asp:Label ID="lblTextoMismoFolio" runat="server"
                            Text="Dé clic en la imagen para reutilizar la solicitud, se conservará el folio pero se le asignará '-R' al final (para reposición de faltantes).<br /><br /> <b>Nota</b>: limitada a 1 por solicitud."></asp:Label>
                    </p>
                </td>
            </tr>
        </table>
        <asp:Button ID="btn_CancelarReutilizacionSolicitud" runat="server" Text="Cancelar" OnClick="btn_CancelarReutilizacionSolicitud_Click" />
        <asp:Button ID="btnOkCR" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCR" runat="server" Text="N" Style="display: none" />
    </asp:Panel>


    <asp:UpdatePanel ID="updPanel_BandejaSolicitudes" runat="server">
        <ContentTemplate>

            <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, delegaciones, delegaciones.tipo_delegacion, delegaciones.cat_almacen, cat_acuerdo, cat_menu, solicitud_proveedores, solicitud_proveedores.cat_proveedores, solicitud_art_details, solicitud_art_details.cat_licitacion, solicitud_art_details.cat_licitacion.tipo_cat" OrderBy="it.fechaGuardado DESC"
                EnableDelete="True" EnableInsert="True" EnableUpdate="True">
            </asp:EntityDataSource>

            <%--<asp:QueryExtender ID="QESolicitudes" runat="server" TargetControlID="edsSolicitud">
        <%--<asp:SearchExpression SearchType="Contains" DataFields="tipoStatus.descipcion">
            <asp:ControlParameter ControlID="DDLStatus" Type="String" />
        </asp:SearchExpression>--%>
            <%--<asp:SearchExpression SearchType="Contains" DataFields="folio">
            <asp:ControlParameter ControlID="txtFiltroFolio" />
        </asp:SearchExpression>
        <asp:SearchExpression DataFields="userName" SearchType="Contains">
            <asp:SessionParameter Type="String" SessionField="NombreUsuario" />
        </asp:SearchExpression>--%>
            <%--</asp:QueryExtender>--%>
            <fieldset>
                <legend>Filtros</legend>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 20%;">Filtrar por Status:<br />
                            <asp:DropDownList ID="DDLStatus" runat="server" DataSourceID="edsStatus" DataTextField="descipcion" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="True" OnSelectedIndexChanged="DDLStatus_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="-VER TODOS-"></asp:ListItem>
                            </asp:DropDownList>
                            <%--<asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status"
                     Where="it.[descipcion]!='Entregada' && it.[descipcion]!='Borrador' && it.[descipcion]!='Cancelada' && it.[descipcion]!='Entregada Incompleta'"></asp:EntityDataSource>--%>
                            <asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status">
                            </asp:EntityDataSource>
                        </td>
                        <td style="width: 15%;">
                            <asp:Label ID="lblFiltroCreadoPor" runat="server">Creado por:</asp:Label><br />
                            <asp:TextBox ID="txtFiltroCreadoPor" runat="server" Width="140px" OnTextChanged="txtFiltroCreadoPor_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td style="width: 15%;">Folio:<br />
                            <asp:TextBox ID="txtFiltroFolio" runat="server" Width="140px" OnTextChanged="txtFiltroFolio_TextChanged" AutoPostBack="true"></asp:TextBox>

                        </td>
                        <td style="width: 20%;">Destino:<br />
                            <asp:TextBox ID="txtFiltroDestino" runat="server" Width="140px" OnTextChanged="txtFiltroDestino_TextChanged" AutoPostBack="true"></asp:TextBox>

                            <%--<asp:Label ID="lblMostrando" runat="server">Mostrando:</asp:Label>
                            <asp:DropDownList ID="ddlFiltroFechas" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltroFechas_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="Fecha de Creación"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Fecha de Guardado"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Día a Surtir"></asp:ListItem>
                            </asp:DropDownList>--%>
                        </td>
                        <td style="width: 15%;">
                            <%--Proveedor:<br />
                            <asp:TextBox ID="txtFiltroProveedor" runat="server" Width="140px" OnTextChanged="txtFiltroProveedor_TextChanged" AutoPostBack="true"></asp:TextBox>--%>
                            <%--<asp:Label ID="lblDesde" runat="server">Desde:</asp:Label> 
                            <br />
                            <asp:TextBox ID="txtDiaInicio" runat="server" Width="126px" ValidationGroup="Semana" OnTextChanged="txtDiaInicio_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="calExtDiaInicio" runat="server" TargetControlID="txtDiaInicio" PopupButtonID="txtDiaInicio">
                            </ajaxToolkit:CalendarExtender>--%>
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
                            <%--<asp:Label ID="lblHasta" runat="server">Hasta: </asp:Label> 
                            <asp:CompareValidator ID="CVFechaFin" runat="server" Display="Dynamic" ControlToValidate="txtDiaFin" ControlToCompare="txtDiaInicio" Operator="GreaterThanEqual"
                            ForeColor="DarkRed" Type="Date" EnableClientScript="True" Text="*"  /> 
                            <br />
                            <asp:TextBox ID="txtDiaFin" runat="server" Width="126px" ValidationGroup="Maestro" OnTextChanged="txtDiaFin_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="calExtDiaFin" runat="server" TargetControlID="txtDiaFin" PopupButtonID="txtDiaFin">
                            </ajaxToolkit:CalendarExtender>--%>
                            <asp:Button ID="btnActualizarLista" runat="server" Text="Actualizar Lista" OnClick="btnActualizarLista_Click" />
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset>
                <%-- <asp:Panel ID="pnl_msjConfirm" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                    <asp:Label ID="lbl_msjConfirm" runat="server" Text="¿Está seguro de re-utilizar la solicitud? Reutilizarla generará un nuevo folio para ese destino"></asp:Label>
                    <hr />
                    <asp:Button ID="btn_OkConfirm" runat="server" Text="Reutilizar" />
                    <asp:Button ID="btn_CancelarConfirm" runat="server" Text="Cancelar" />
                </asp:Panel>--%>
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
                    OnSorted="GVSolicitudes_Sorted" OnSelectedIndexChanged="GVSolicitudes_SelectedIndexChanged">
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
                        <%--    <asp:TemplateField HeaderText="Tipo de Destino" SortExpression="delegaciones.tipo_delegacion.tipo" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="lbltdEdit" runat="server" Text='<%# Eval("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltd" runat="server" Text='<%# Bind("delegaciones.tipo_delegacion.tipo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>--%>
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

                        <%-- Se comenta--%>
               <%--         <asp:TemplateField HeaderText="Destino" SortExpression="delegaciones.delegacion" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <div class="tooltip">
                                    <asp:Label ID="Label15" runat="server" Text='<%# Eval("delegaciones.delegacion") %>'></asp:Label>
                                    <span class="tooltiptext"><%# Eval("observaciones") %></span>
                                </div>--%>
                                <%--<br />
                            <span class="glyphicon glyphicon-comment" title='<%# Eval("observaciones") %>'></span>--%>
                           <%-- </EditItemTemplate>--%>
                           <%-- <ItemTemplate>
                                <div class="tooltip">
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                                    <span class="tooltiptext"><%# Eval("observaciones") %></span>
                                </div>--%>
                                <%--<br />
                            <span class="glyphicon glyphicon-comment" title='<%# Eval("observaciones") %>'></span>--%>
              <%--              </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>--%>
                      <%--  Termina comentario--%>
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

                        <%--<asp:TemplateField HeaderText="Solicita" SortExpression="solicita" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label18" runat="server" Text='<%# Eval("solicita") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6" runat="server" Text='<%# Bind("solicita") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Revisó" SortExpression="reviso" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label19" runat="server" Text='<%# Eval("reviso") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label7" runat="server" Text='<%# Bind("reviso") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Creado Por" SortExpression="userName" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label20" runat="server" Text='<%# Eval("userName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label8" runat="server" Text='<%# Bind("userName") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Fecha y Hora de Creación" SortExpression="fechaCreacion" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="LabelFCEdit" runat="server" Text='<%# Eval("fechaCreacion") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LabelFCItem" runat="server" Text='<%# Bind("fechaCreacion") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>--%>
                        <%--          <asp:TemplateField HeaderText="Fecha y Hora de Guardado" SortExpression="fechaGuardado" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label21" runat="server" Text='<%# Eval("fechaGuardado") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label9" runat="server" Text='<%# Bind("fechaGuardado") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>--%>
                        <%--<asp:TemplateField HeaderText="Observaciones de la Solicitud" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="Label12" runat="server" Text='<%# Bind("observaciones") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="Label22" runat="server" Text='<%# Eval("observaciones") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Observaciones de Validador" SortExpression="observaciones" ItemStyle-Width="130px" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="Label10" runat="server" Text='<%# Bind("observacionesValidador") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtObserVal" runat="server" Text='<%# Bind("observacionesValidador") %>' TextMode="MultiLine" Width="100px"></asp:TextBox>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="txtWE_observVal" runat="server" TargetControlID="txtObserVal" WatermarkText="Observaciones" WatermarkCssClass="marcaAgua"></ajaxToolkit:TextBoxWatermarkExtender>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado" SortExpression="tipoStatus.descipcion">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Font-Bold="true" Text='<%# Bind("tipoStatus.descipcion") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <%--<asp:DropDownList ID="GVDDLStatus" runat="server" DataSourceID="edsStatus" DataTextField="descipcion" DataValueField="id" SelectedValue='<%# Bind("status") %>'></asp:DropDownList>--%>
                                <asp:DropDownList ID="GVDDLStatus" runat="server" DataTextField="descipcion" DataValueField="id" AutoPostBack="true" OnSelectedIndexChanged="GVDDLStatus_SelectedIndexChanged"></asp:DropDownList>
                            </EditItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                        <%--                        <asp:TemplateField HeaderText="PROVEEDOR" ItemStyle-CssClass="ClassPunteado" SortExpression="cat_proveedores.nombre">
                            <ItemTemplate>
                                <asp:Label ID="lblProveedor" runat="server" Font-Bold="true" Text='<%# Bind("cat_proveedores.nombre") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                            </EditItemTemplate>
                        </asp:TemplateField>--%>
                        <%--   <asp:TemplateField HeaderText="ACUERDO" SortExpression="cat_acuerdo.descripcion" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="lblGVAcuerdo" runat="server" Text='<%# Bind("cat_acuerdo.descripcion") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblGVAcuerdoEdit" runat="server" Text='<%# Eval("cat_acuerdo.descripcion") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="MENÚ UTILIZADO" SortExpression="cat_acuerdo.descripcion" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:Label ID="lblgvMenuUtilizado" runat="server" Text='<%#Eval("cat_menu") != null ? Eval("cat_menu.descripcion").ToString().ToUpper() : " ---- "%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblgvMenuUtilizado" runat="server" Text='<%#Eval("cat_menu") != null ? Eval("cat_menu.descripcion").ToString().ToUpper() : " ---- "%>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnReporte" Width="30px" runat="server" CausesValidation="false" CommandName="ReporteSolicitud" ImageUrl="~/Images/Iconos/VerDetalle.png" Text="Ver Solicitud" ToolTip="Ver Solicitud" CommandArgument='<%# Container.DataItemIndex %>' />
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnEditar" Width="30px" runat="server" CausesValidation="false" CommandName="EditarSolicitud" ImageUrl="~/Images/Iconos/Editar.png" Text="Editar" ToolTip="Editar" CommandArgument='<%# Container.DataItemIndex %>' />
                                <%--<asp:ImageButton ID="imgBtnRevisar" Width="30px" runat="server" CausesValidation="false" CommandName="RevisarSolicitud" ImageUrl="~/Images/Iconos/Solicitud2.png" Text="Revisar" ToolTip="Revisar" CommandArgument='<%# Container.DataItemIndex %>' Visible="false" />--%>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado" />
                        </asp:TemplateField>
                        <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgBtnReutilizar" Width="30px" runat="server" CausesValidation="false" CommandName="ReutilizarSolicitud" ImageUrl="~/Images/Iconos/Solicitud.png" Text="Reutilizar" ToolTip="Reutilizar" CommandArgument='<%# Container.DataItemIndex %>' />
                                <%--<ajaxToolkit:ConfirmButtonExtender ID="cbe_reutilizar" runat="server"
                                    TargetControlID="imgBtnReutilizar"
                                    DisplayModalPopupID="mpe_msjConfirmReutilizar" />
                                <ajaxToolkit:ModalPopupExtender ID="mpe_msjConfirmReutilizar" runat="server" PopupControlID="pnl_msjConfirm" OkControlID="btn_OkConfirm" CancelControlID="btn_CancelarConfirm" TargetControlID="imgBtnReutilizar" BackgroundCssClass="modalBackground">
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
                                </ajaxToolkit:ModalPopupExtender>--%>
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
