<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VisualizarSolicitud.aspx.cs" Inherits="alimentos.Reportes.VisualizarSolicitud" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/jquery-1.8.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/jquery-ui-1.8.24.min.js") %>"></script>
    <link rel="stylesheet" href="Content/themes/base/jquery.ui.autocomplete.css" />
    <link rel="stylesheet" href="Content/themes/base/jquery-ui.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    
    <asp:UpdatePanel ID="updPanel_ElaboracionSolicitud" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnDummy_ConfirmaAccion" runat="server" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpe_ConfirmaAccion" runat="server" TargetControlID="btnDummy_ConfirmaAccion"
        PopupControlID="pnl_ConfirmaAccion" BackgroundCssClass="modalBackground" DropShadow="true"
        OkControlID="btnOkCC" CancelControlID="btnNoCC">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" ID="pnl_ConfirmaAccion" CssClass="modalPopup" align="center" Style="display: none">
        <asp:Label ID="lbl_ConfirmarAccion" runat="server"></asp:Label>
        <hr />
        <asp:Button ID="btn_ConfirmarAccion" runat="server" Text="Aceptar" OnClick="btn_ConfirmarAccion_Click" />
        <asp:Button ID="btn_CancelarAccion" runat="server" Text="Cancelar" OnClick="btn_CancelarAccion_Click" />
        <asp:Button ID="btnOkCC" runat="server" Text="Y" Style="display: none" />
        <asp:Button ID="btnNoCC" runat="server" Text="N" Style="display: none" />
    </asp:Panel>

            <script type="text/javascript">
                // if you use jQuery, you can load them when dom is read.
                $(document).ready(function () {
                    var prm = Sys.WebForms.PageRequestManager.getInstance();
                    prm.add_initializeRequest(InitializeRequest);
                    prm.add_endRequest(EndRequest);

                    // Place here the first init of the autocomplete

                    IniciarAutocomplete_NA_Clave();
                    IniciarAutocomplete_NA_Descripcion();
                });

                function InitializeRequest(sender, args) {
                }

                function EndRequest(sender, args) {
                    // after update occur on UpdatePanel re-init the Autocomplete

                    IniciarAutocomplete_NA_Clave();
                    IniciarAutocomplete_NA_Descripcion();
                }
            </script>
            <asp:Button ID="btn_AsigProv_Dummy" runat="server" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpe_AsigProv" runat="server" TargetControlID="btn_AsigProv_Dummy"
                PopupControlID="pnl_AsignacionProveedores" BackgroundCssClass="modalBackground" DropShadow="true"
                OkControlID="btn_AsigProv_Ok" CancelControlID="btn_AsigProv_No">
            </ajaxToolkit:ModalPopupExtender>

            <asp:Panel ID="pnl_AsignacionProveedores" runat="server" CssClass="modalPopupAsigProv" align="center" Style="display: none">
                <asp:EntityDataSource ID="edsProveedor" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                    EnableFlattening="False" EntitySetName="cat_proveedores" EntityTypeFilter="cat_proveedores">
                </asp:EntityDataSource>
                <h3>ASIGNACIÓN DE PROVEEDORES</h3>
                <asp:Label ID="lbl_AsigProv_NombreDestino" runat="server" Text=""></asp:Label>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria1" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor1" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov1" runat="server" ControlToValidate="ddl_AsigProv_Proveedor1" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor1" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color: darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria2" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor2" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov2" runat="server" ControlToValidate="ddl_AsigProv_Proveedor2" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor2" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color: darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria3" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor3" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov3" runat="server" ControlToValidate="ddl_AsigProv_Proveedor3" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor3" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr style="border-color: darkblue; border-width: 1px;" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbl_AsigProv_Categoria4" runat="server" />
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_AsigProv_Proveedor4" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" Enabled="false">
                                <asp:ListItem Text="-SELECCIONE-" Value="0" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_AsigProv_Prov4" runat="server" ControlToValidate="ddl_AsigProv_Proveedor4" ErrorMessage="*" ForeColor="Red" InitialValue="0" ValidationGroup="AsignacionProveedor" />
                            <asp:Label ID="lbl_AsigProv_NoProveedor4" runat="server" Text="<b>SIN ARTÍCULOS</b>" />
                        </td>
                    </tr>
                </table>
                <hr style="border-color: darkblue; border-width: 1px;" />
                <asp:Button ID="btn_AsigProv_Cancelar" runat="server" Text="Cerrar" OnClick="btn_AsigProv_Cancelar_Click" CausesValidation="false" />
                <asp:Button ID="btn_AsigProv_Ok" runat="server" Text="Y" Style="display: none" />
                <asp:Button ID="btn_AsigProv_No" runat="server" Text="N" Style="display: none" />
            </asp:Panel>

           
            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                <Animations>
            <OnShowing>
                <FadeIn Duration=".8" Fps="20" />
            </OnShowing>
            <OnShown>
                <FadeIn Duration="1.2" Fps="20" />
            </OnShown>
            <OnHiding>
                <FadeOut Duration=".8" Fps="20" />
            </OnHiding>
            <OnHidden>
                <FadeOut Duration=".8" Fps="20" />
            </OnHidden>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />


            <asp:EntityDataSource ID="edsMasterDetails" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True"
                EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="solicitud_art_details"
                Include="cat_licitacion,cat_licitacion.cat_gramaje,cat_gramaje,cat_licitacion.tipo_cat,cat_licitacion.medida,cat_licitacion.cat_proveedores,cat_proveedores"
                Where="it.id_solicitud == @id_solicitud AND (it.cat_licitacion.idtipocategoria== @idtipocategoria OR @idtipocategoria== 0) " OrderBy="it.cat_licitacion.descripcion ASC">
                <WhereParameters>
                    <asp:ControlParameter ControlID="hfId" DefaultValue="0" Name="id_solicitud" PropertyName="Value" Type="Int32" />
                    <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                </WhereParameters>
            </asp:EntityDataSource>


            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <asp:HiddenField ID="hfdidTipoCat" runat="server" Value="0" />
            <table style="width: 100%;">
                <tr>
                    <td>
                        <span style="font-family: Flama; font-size: 22px; color: #003457;">
                            <asp:Label ID="txtMensaje" runat="server" Text=""></asp:Label>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Datos Principales
                            </legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 40%; vertical-align: top">
                                        <table style="width: 100%; height: auto">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label91" runat="server" Text="SELECCIONE EL TIPO DE DESTINO"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="DDLTiposEntidadCocina" runat="server" DataTextField="tipo" DataValueField="id" Enabled="false">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label20" runat="server" Text="DESTINO"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="ddlDelegaciones" runat="server" AppendDataBoundItems="True" DataTextField="delegacion" DataValueField="iddelegacion" Enabled="false">
                                                        <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label16" runat="server" Text="TIPO DE SOLICITUD"></asp:Label><br />
                                                    <asp:DropDownList ID="ddlTipoPedido" AppendDataBoundItems="True" runat="server"
                                                        DataSourceID="edsTipoPedido" DataTextField="pedido" DataValueField="id" ValidationGroup="Maestro"
                                                        Enabled="false">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Label ID="lbIdSolAnterior" runat="server" Text="Folio a complementar" Visible="False"></asp:Label>
                                                    <br />
                                                    <asp:EntityDataSource ID="edsTipoPedido" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_pedido">
                                                    </asp:EntityDataSource>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 20%"></td>
                                    <td style="width: 40%">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label7" runat="server" Text="FOLIO"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:TextBox ID="txtFolio" runat="server" ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label8" runat="server" Text="FECHA CREACIÓN"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFecha" runat="server" Width="180px" ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="right">
                                                        <asp:Label ID="lblNElem" runat="server" Text="NO. ELEMENTOS"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtNoElementos" runat="server" Width="51px" Height="22px" Enabled="false"></asp:TextBox>
                                                        <br />
                                                        <asp:Label ID="lblNElemCompl" runat="server" Text="NO. ELEMENTOS EXTRA"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtComplementoElem" runat="server" Width="51px" Height="22px" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Agregar Artículos
                            </legend>
                            <%--<script type="text/javascript">
                                $(document).ready(
                                function () {
                                    $(".tb").autocomplete(
                                    {
                                        source:
                                        function (request, response) {
                                            $.ajax(
                                            {
                                                url: "ServicioConsulta.asmx/busquedaArticulo",
                                                type: "POST",
                                                contentType: "application/json; charset=utf-8",
                                                dataType: "json",
                                                data: { texto: request.term },
                                                success:
                                                function (data) {
                                                    response($.map(data,
                                                    function (item) {
                                                        return { label: item.descripcion, value: item.descripcion };
                                                    }))
                                                },
                                                error: function (XMLHttpRequest, textStatus, errorThrown) {
                                                    alert(textStatus + " : " + errorThrown);
                                                }
                                            })
                                        },
                                        messages:
                                        {
                                            noResults: "No hay resultados disponibles", results: ""
                                        }
                                    });
                                })
                            </script>--%>


                            <%-- <asp:Label ID="lblResult" runat="server" Text="Prueba Resultado json-jQuery" CssClass="tb"></asp:Label>--%>
                            <%--<label id="Label1" runat="server" cssclass="tb"></label>--%>
                            <%--<div id="Div1"></div>
                            <input type="text" value="" id="tbListOfCountries" />
                            <asp:TextBox ID="txtPRUEBA" name="txtPRUEBA" runat="server" class="auto"></asp:TextBox>
                            <textbox id="txtPRUEBAx" name="txtPRUEBA" runat="server"></textbox>
                            <div id="Result">Click here for the time.</div>--%>

                            <script type="text/javascript">

                                //$(document).ready(function () {
                                //    // Add the page method call as an onclick handler for the div.
                                //    $("#Result").click(function () {
                                //        $.ajax({
                                //            type: "POST",
                                //            url: "Solicitud.aspx/GetDate",
                                //            data: "{}",
                                //            contentType: "application/json; charset=utf-8",
                                //            dataType: "json",
                                //            success: function (msg) {
                                //                // Replace the div's content with the page method's return.
                                //                $("#Result").text(msg.d);
                                //            }
                                //        });
                                //    });
                                //});


                                //function InitAutoCompl() {
                                //    $(document).ready(function () {
                                //        //var index = document.getElementById("ddlTipoCat").selectedIndex;
                                //        //var $ddl = $("select[name$=ddlDepartment]");
                                //        //var index = $("#ddlTipoCat option:selected").text();
                                //        //var index = $("select[name$=ddlDepartment] option:selected").text();
                                //        //var index = $("[id*='ddlTipoCat'] :selected").text() + " | Con ID=" + $("[id*='ddlTipoCat'] :selected").val(); EL MERO MERO
                                //        //var index = $("select[name$=ddlDepartment] option:selected").val();
                                //        //var index = $("#ddlTipoCat").children("option").is("selected").text()
                                //        //var index = $ddl.val();
                                //        //var index = 0;

                                //        $(".auto").autocomplete({
                                //            source: function (request, response) {
                                //                //var e = document.getElementById("ddlTipoCat");
                                //                //var strSel = "The Value is: " + e.options[e.selectedIndex].value + " and text is: " + e.options[e.selectedIndex].text;
                                //                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                //                $.ajax({
                                //                    url: "Solicitud.aspx/buscarArticulo",
                                //                    type: "POST",
                                //                    dataType: "json",
                                //                    data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "DESCRIPCION" + "'}",
                                //                    dataFilter: function (data) { return data; },
                                //                    contentType: "application/json; charset=utf-8",
                                //                    success: function (data) {
                                //                        response($.map(data.d,
                                //                        function (item) {
                                //                            //var dato = item;
                                //                            //var dato1 = item.d;
                                //                            //var dato2 = item.data;
                                //                            //var dato3 = item.dataType;
                                //                            //var dato4 = item.descripcion;
                                //                            //alert(dato + " | " +dato1+ " | " +dato2+ " | " +dato3+ " | "+dato4);
                                //                            $('#lblResult').text(item.id);
                                //                            $('#lblResult').val(item.id);
                                //                            return { label: item.des, value: item.id };
                                //                            //alert("Funca");
                                //                        }))
                                //                    },
                                //                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                                //                        alert("Alerta:" + textStatus + " : " + errorThrown);
                                //                    }
                                //                });
                                //            },
                                //            select: function (e, i) {
                                //                //.val(i.item.val);
                                //                $('#lblResult').text(i.item.label);
                                //                $('#lblResult').val(i.item.label);
                                //                $('#Div1').text(i.item.label);
                                //                $('#Div1').val(i.item.label);

                                //                //alert("Valor seleccionado:" + i.item.value+ " | " +i.item.label);
                                //            },
                                //            minLength: 2
                                //        });
                                //    });
                                //}




                                function IniciarAutocomplete_NA_Clave() {
                                    $(document).ready(function () {
                                        $("[id*='txtClaveArticulo']").autocomplete({
                                            source: function (request, response) {
                                                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                                //var idAcuerdo = '< %=HttpContext.Current.Session["idAcuerdoSol"].ToString()%>';
                                                $.ajax({
                                                    url: "Solicitud.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
                                                    //data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "CLAVE" + "','idAcuerdo':'" + idAcuerdo + "'}",
                                                    data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "CLAVE" + "'}",
                                                    dataFilter: function (data) { return data; },
                                                    contentType: "application/json; charset=utf-8",
                                                    success: function (data) {
                                                        response($.map(data.d,
                                                        function (item) {
                                                            return { label: item.txt, value: item.clv, clave: item.clv, id: item.id, descrip: item.des, conctext: item.txt, um: item.um, inv: item.ninv, gramaje: item.gr };
                                                        }))
                                                    },
                                                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                                                        alert("Alerta:" + textStatus + " : " + errorThrown);
                                                    }
                                                });
                                            },
                                            select: function (e, i) {
                                                $("[id*='txtDescripcionArticulo']:text").val(i.item.descrip);
                                                $("[id*='txt_UMArticulo']:text").val(i.item.um);
                                                //$("[id*='lblEnInventario']").text(i.item.inv);
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
                                                $("[id*='txtCantAPedir']:text").val("");
                                                $("[id*='txtObservacion']:text").val("");
                                            },
                                            minLength: 2
                                        });
                                    });
                                }

                                function IniciarAutocomplete_NA_Descripcion() {
                                    $(document).ready(function () {
                                        $("[id*='txtDescripcionArticulo']").autocomplete({
                                            source: function (request, response) {
                                                var idCategoria = $("[id*='ddlTipoCat'] :selected").val();
                                                //var idAcuerdo = '< %=HttpContext.Current.Session["idAcuerdoSol"].ToString()%>';
                                                $.ajax({
                                                    url: "Solicitud.aspx/buscarArticulo",
                                                    type: "POST",
                                                    dataType: "json",
                                                    //data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "DESCRIPCION" + "','idAcuerdo':'" + idAcuerdo + "'}",
                                                    data: "{'texto':'" + request.term + "','idCat':'" + idCategoria + "','proveniencia':'" + "DESCRIPCION" + "'}",
                                                    dataFilter: function (data) { return data; },
                                                    contentType: "application/json; charset=utf-8",
                                                    success: function (data) {
                                                        response($.map(data.d,
                                                        function (item) {
                                                            return { label: item.txt, value: item.des, clave: item.clv, id: item.id, descrip: item.des, um: item.um, inv: item.ninv, gramaje: item.gr };
                                                        }))
                                                    },
                                                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                                                        alert("Alerta:" + textStatus + " : " + errorThrown);
                                                    }
                                                });
                                            },
                                            select: function (e, i) {
                                                $("[id*='txtClaveArticulo']:text").val(i.item.clave);
                                                $("[id*='txt_UMArticulo']:text").val(i.item.um);
                                                //$("[id*='lblEnInventario']").text(i.item.inv);
                                                if (i.item.gramaje != "-1")
                                                    $("[id*='txt_GramajeArticulo']:text").val(i.item.gramaje);
                                                else
                                                    $("[id*='txt_GramajeArticulo']:text").val("S/G");
                                                $("[id*='hidArtf']").val(i.item.id);
                                                $("[id*='txtVU']:text").val("");
                                                $("[id*='txtCantAPedir']:text").val("");
                                                $("[id*='txtObservacion']:text").val("");
                                            },
                                            minLength: 2
                                        });
                                    });
                                }
                            </script>
                            <table style="width: 100%; text-align: center;">
                                <tr>
                                    <td>MENÚ UTILIZADO:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddl_Menu" runat="server" DataSourceID="eds_Menu" DataTextField="descripcion" DataValueField="idMenu" Enabled="false">
                                            <asp:ListItem Text="-NINGUNO-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <%--<asp:EntityDataSource ID="eds_Menu" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_menu" OrderBy="it.descripcion">
                                        </asp:EntityDataSource>--%>
                                          <asp:EntityDataSource ID="eds_Menu" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                            EnableFlattening="False" EntitySetName="cat_menu" OrderBy="it.descripcion" Where="it.idAcuerdo = @idAcuerdo">
                                            <WhereParameters>
                                                <asp:SessionParameter SessionField="idAcuerdoSol" DefaultValue="0" Type="Int32" Name="idAcuerdo" Direction="InputOutput" />
                                            </WhereParameters>
                                        </asp:EntityDataSource>
                                    </td>
                                    <td></td>
                                    <td>PROVEEDOR(ES) GENERAL(ES) ASIGNADOS:
                                    </td>
                                    <td>
                                        <asp:ImageButton ID="imgbtn_AsignarProveedores" runat="server" CausesValidation="false" Text="[Asignación de Proveedores]" ToolTip="Asignación de Proveedores"
                                            OnClick="imgbtn_AsignarProveedores_Click" ImageUrl="~/Images/Iconos/Asignar_Proveedores.png" Height="50" Width="50"></asp:ImageButton>
                                    </td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td style="text-align: center; width: 10%;">CONCEPTO</td>
                                    <td style="text-align: center; width: 20%;">
                                        <asp:DropDownList ID="ddlTipoCat" runat="server" AppendDataBoundItems="True" AutoPostBack="True" DataSourceID="edsTipoCat2"
                                            DataTextField="tipocategoria" DataValueField="idtipocategoria"
                                            OnSelectedIndexChanged="ddlTipoCat_SelectedIndexChanged">
                                            <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:EntityDataSource ID="edsTipoCat2"  Where="it.idtipocategoria != 5" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="tipo_cat">
                                        </asp:EntityDataSource>
                                    </td>
                                    <td style="width: 5%;"></td>
                                    <td style="width: 20%;">PROVEDOR GENERAL ASIGNADO AL CONCEPTO:
                                    </td>
                                    <td style="width: 25%;">
                                        <asp:DropDownList ID="ddlProveedorCategoria" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id"
                                            AppendDataBoundItems="true" Enabled="false">
                                            <asp:ListItem Text="-NINGUNO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td></td>
                                </tr>
                            </table>
                            <asp:HiddenField ID="hidArtf" runat="server" />
                            <asp:FormView Width="100%" ID="fvAgregarArticulo" runat="server" DataKeyNames="idarticulo" DataSourceID="edsMasterDetails" DefaultMode="Insert">
                                <InsertItemTemplate>

                                    <asp:EntityDataSource ID="edsLicitacion" runat="server" AutoGenerateWhereClause="True" ConnectionString="name=alimentacionEntities"
                                        DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_licitacion" EntityTypeFilter="" Include="medida,tipo_cat" Select="" Where="" OrderBy="it.descripcion ASC">
                                        <WhereParameters>
                                            <asp:SessionParameter SessionField="ProdActivo" DefaultValue="True" Type="Boolean" Name="activo" Direction="InputOutput" />
                                            <asp:ControlParameter ControlID="ddlTipoCat" DefaultValue="0" Name="idtipocategoria" PropertyName="SelectedValue" Type="Int32" />
                                        </WhereParameters>
                                    </asp:EntityDataSource>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td colspan="8"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 10%; text-align: center;">CLAVE
                                            </td>
                                            <td style="width: 25%; text-align: center;">DESCRIPCIÓN
                                            </td>
                                            <td style="width: 10%; text-align: center;">U.M.</td>
                                            <td style="width: 10%; text-align: center;">GRAMAJE</td>
                                            <td style="width: 10%; text-align: center;">V.U.
                                            </td>
                                            <td style="width: 10%; text-align: center;">CANTIDAD
                                            </td>
                                            <td style="width: 20%; text-align: center;">OBSERVACIONES</td>
                                            <td style="width: 5%; text-align: center;" rowspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: center;">

                                                <asp:TextBox ID="txtClaveArticulo" runat="server"></asp:TextBox>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtDescripcionArticulo" runat="server"></asp:TextBox>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txt_UMArticulo" runat="server" Enabled="false"></asp:TextBox>
                                            </td>

                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txt_GramajeArticulo" runat="server" Enabled="false"></asp:TextBox>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtVU" runat="server" OnTextChanged="txtVU_TextChanged" Text='<%# Bind("uv") %>' Width="50" AutoPostBack="True" />
                                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtVU" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>

                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtCantAPedir" runat="server" Text='<%# Bind("cantidad") %>' Width="100" Enabled="true" />
                                                <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexCantidad" runat="server" TargetControlID="txtCantAPedir" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                            </td>
                                            <td style="text-align: center;">
                                                <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("observacion") %>' />
                                            </td>
                                        </tr>
                                    </table>

                                </InsertItemTemplate>
                            </asp:FormView>

                            <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                PageSize="15"
                                OnRowCreated="GVArticulos_RowCreated">
                                <EmptyDataTemplate>
                                    <table id="tNoRegistros" runat="server" style="width: 100%;">
                                        <tr>
                                            <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay artículos o datos para este concepto, favor de seleccionar otro</td>
                                        </tr>
                                    </table>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (GVArticulos.PageSize * GVArticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CLAVE" SortExpression="cat_licitacion.CLAVE">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" : Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" :Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unidad de Medida" SortExpression="cat_licitacion.medida.unidad_medida">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GRAMAJE" SortExpression="cat_gramaje.gramajes">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="V.U." SortExpression="uv">
                                        <EditItemTemplate>
                                            <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                            <script type="text/javascript">
                                                function hidePopup() {
                                                    var idLocal = $("[id*='lblInfo']").id;
                                                    var popupObject = document.getElementById(idLocal);
                                                    popupObject.BalloonPopupControlBehavior.hidePopup();
                                                }
                                            </script>
                                            <ajaxToolkit:BalloonPopupExtender ID="Panel1_BalloonPopupExtender" runat="server"
                                                CustomCssUrl="" DisplayOnClick="False" DisplayOnMouseOver="True"
                                                DynamicServicePath="" Enabled="True" ExtenderControlID=""
                                                TargetControlID="lbl_uv_Item" BalloonPopupControlID="lblInfo" />
                                            <asp:Label ID="lblInfo" runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                            <script type="text/javascript">
                                                function hidePopup() {
                                                    var idLocal = $("[id*='lblInfo']").id;
                                                    var popupObject = document.getElementById(idLocal);
                                                    popupObject.BalloonPopupControlBehavior.hidePopup();
                                                }
                                            </script>
                                            <ajaxToolkit:BalloonPopupExtender ID="Panel1_BalloonPopupExtender" runat="server"
                                                CustomCssUrl="" DisplayOnClick="False" DisplayOnMouseOver="True"
                                                DynamicServicePath="" Enabled="True" ExtenderControlID=""
                                                TargetControlID="lbl_uv_Item" BalloonPopupControlID="lblInfo" />
                                            <asp:Label ID="lblInfo" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observación" SortExpression="observacion">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PROVEEDOR" SortExpression="cat_proveedores.nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedorArticulo" runat="server" Text='<%# Eval("cat_proveedores")!=null?Eval("cat_proveedores.nombre"):"" %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlProveedorArticulo" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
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

                            <%--<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsMasterDetails"
                                GridLines="None" CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True" AllowSorting="True"
                                PageSize="15"
                                OnRowDeleting="GVArticulos_RowDeleting"
                                OnRowDataBound="GVArticulos_RowDataBound"
                                OnRowCommand="GVArticulos_RowCommand"
                                OnRowCreated="GVArticulos_RowCreated"
                                OnRowUpdating="GVArticulos_RowUpdating"
                                OnRowUpdated="GVArticulos_RowUpdated"
                                OnPageIndexChanged="GVArticulos_PageIndexChanged">
                                <EmptyDataTemplate>
                                    <table id="tNoRegistros" runat="server" style="width: 100%;">
                                        <tr>
                                            <td style="text-align: center; font-size: x-large; font-weight: bolder;">No hay artículos o datos para este concepto, favor de seleccionar otro</td>
                                        </tr>
                                    </table>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (GVArticulos.PageSize * GVArticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CLAVE" SortExpression="cat_licitacion.CLAVE">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" : Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblClave" runat="server" Text='<%# Eval("cat_licitacion.cve") == null ? "S/D" :Eval("cat_licitacion.cve").ToString().Equals("")? "S/D" : Eval("cat_licitacion.cve")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DESCRIPCIÓN" SortExpression="cat_licitacion.DESCRIPCION">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("cat_licitacion.DESCRIPCION") == null ? "S/D" :Eval("cat_licitacion.DESCRIPCION").ToString().Equals("")? "S/D" : Eval("cat_licitacion.DESCRIPCION")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unidad de Medida" SortExpression="cat_licitacion.medida.unidad_medida">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUMedInsert" runat="server" Text='<%# Eval("cat_licitacion.medida")==null? "S/D" : 
                                                Eval("cat_licitacion.medida.unidad_medida").ToString().Equals("")? "S/D" : Eval("cat_licitacion.medida.unidad_medida")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GRAMAJE" SortExpression="cat_gramaje.gramajes">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGramaje" runat="server" Text='<%# Eval("articuloGramajeEnBruto")==null? "S/G" : Eval("articuloGramajeEnBruto")  %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="V.U." SortExpression="uv">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtUVEdit" runat="server" Text='<%# Bind("uv") %>' OnTextChanged="txtUVEdit_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtUVEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_uv_Item" runat="server" Text='<%# Bind("uv") %>'></asp:Label>
                                            <script type="text/javascript">
                                                function hidePopup() {
                                                    var idLocal = $("[id*='lblInfo']").id;
                                                    var popupObject = document.getElementById(idLocal);
                                                    popupObject.BalloonPopupControlBehavior.hidePopup();
                                                }
                                            </script>
                                            <ajaxToolkit:BalloonPopupExtender ID="Panel1_BalloonPopupExtender" runat="server"
                                                CustomCssUrl="" DisplayOnClick="False" DisplayOnMouseOver="True"
                                                DynamicServicePath="" Enabled="True" ExtenderControlID=""
                                                TargetControlID="lbl_uv_Item" BalloonPopupControlID="lblInfo" />
                                            <asp:Label ID="lblInfo" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad" SortExpression="cantidad">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtCantidadEdit" runat="server" Text='<%# Bind("cantidad") %>'></asp:TextBox>
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbe_cantEdit_gv" runat="server" TargetControlID="txtCantidadEdit" FilterMode="ValidChars" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("cantidad")!=null? (Math.Truncate(Double.Parse(Eval("cantidad").ToString()))==0 ? Eval("cantidad","{0:F3}") : Eval("cantidad","{0:F2}")): "$0.00" %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observación" SortExpression="observacion">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtObservEdit" runat="server" Text='<%# Bind("observacion") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblObserv" runat="server" Text='<%# Bind("observacion") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PROVEEDOR" SortExpression="cat_proveedor.nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProveedorArticulo" runat="server" Text='<%# Eval("cat_proveedor")!=null?Eval("cat_proveedor.nombre"):"" %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlProveedorArticulo" runat="server" DataSourceID="edsProveedor" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                                                <asp:ListItem Text="-SELECCIONE-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="LinkButton2" runat="server" CausesValidation="false" CommandName="EditarFila" Text="Editar" ToolTip="Editar Artículo Seleccionado" ImageUrl="~/Images/Iconos/Editar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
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
                            </asp:GridView>--%>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Datos Complementarios
                            </legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="3" style="text-align: center;"></td>
                                    <td colspan="2" style="text-align: center;"></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:Label ID="Label15" runat="server" Text="JUSTIFICACIÓN"></asp:Label></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:TextBox ID="txtBoxJustificacionPedido" runat="server" Height="85px" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td style="width: 15%;">
                                        <asp:Label ID="Label5" runat="server" Text="PERIODO DE CONSUMO"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblDiaInicio" runat="server" Text="DEL"></asp:Label>
                                        <asp:TextBox ID="txtDiaInicio" runat="server" Width="126px" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblDiaFin" runat="server" Text="AL"></asp:Label>
                                        <asp:TextBox ID="txtDiaFin" runat="server" Width="126px" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td style="width: 15%;">DÍA A SURTIR
                                    </td>
                                    <td style="width: 20%;">
                                        <asp:TextBox ID="txtDiaSurtir" runat="server" Width="126px" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5"></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:Label ID="Label2" runat="server" Text="DOMICILIO PARA SURTIR"></asp:Label></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                                <tr>
                                    <td style="width: 5%;"></td>
                                    <td colspan="5" style="text-align: center;">
                                        <asp:TextBox ID="txtDomicilio" runat="server" Height="85px" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
                                    <td style="width: 5%;"></td>
                                </tr>
                            </table>
                        </fieldset>
                        <hr style="border-color: darkorange; border-width: 3px;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend style="font-size: large; font-weight: bold;">Firmas
                            </legend>
                            <table style="width: 100%;">
                                <tr style="text-align: center;">
                                    <td id="celdaSolicita" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">SOLICITA
                                <br />
                                        <asp:TextBox ID="txtPuestoSolicita" runat="server" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtPuestoSolicita" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Solicitante-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaRevisa" runat="server" style="width: 34%; text-align: center; padding-left: 2%; padding-right: 2%;">VALIDA
                                <br />
                                        <asp:TextBox ID="txtPuestoValida" runat="server" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtPuestoValida" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Validador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr style="text-align: center;">
                                    <td id="celdaSolicitaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtSolicita" runat="server" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="txtWM_nomSol" runat="server" TargetControlID="txtSolicita" WatermarkCssClass="marcaAgua" WatermarkText="-Nombre del Solicitante-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaRevisaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtValida" runat="server" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtValida" WatermarkCssClass="marcaAgua" WatermarkText="-Nombre del Validador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>

                                </tr>
                                <tr>
                                    <td id="celdaVoBo" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">VO.BO.
                                <br />
                                        <asp:TextBox ID="txtPuestoVoBo" runat="server" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtPuestoVoBo" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Vo.Bo.-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaAutoriza" runat="server" style="width: 33%; text-align: center; padding-left: 2%; padding-right: 2%;">AUTORIZA
                                <br />
                                        <asp:TextBox ID="txtPuestoAutoriza" runat="server" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtPuestoAutoriza" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Puesto del Autorizador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>

                                </tr>
                                <tr>
                                    <td id="celdaVoBoTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtVoBo" runat="server" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtVoBo" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre de la persona con el Vo.Bo.-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                    <td id="celdaAutorizaTxt" runat="server" style="text-align: center; padding-left: 4%; padding-right: 4%;">
                                        <asp:TextBox ID="txtAutoriza" runat="server" ValidationGroup="Maestro" Enabled="false"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtAutoriza" WatermarkCssClass="marcaAgua"
                                            WatermarkText="-Nombre del Autorizador-">
                                        </ajaxToolkit:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset>
                            <legend>Datos Internos</legend>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDI_Elaboro" runat="server" Text="Elaboró:"/>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_Elaboro" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDI_RevisadoInterno" runat="server" Text="Revisado Interno:"/>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoInterno" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDI_RevisadoAbastecimientos" runat="server" Text="Revisó Abastecimientos:"/>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoAbastecimientos" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDI_RevisadoAlmacen" runat="server" Text="Revisó Almacén:"/>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDI_RevisadoAlmacen" runat="server" Enabled="false"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div style="align-content: center">
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 40%;"></td>
                                    <td style="width: 10%; text-align: center;">
                                        <asp:Button ID="btnAtrasProceso" runat="server" OnClick="btnAtrasProceso_Click" />
                                    </td>
                                    <td style="width: 10%; text-align: center;">
                                        <asp:Button ID="btnAdelanteProceso" runat="server" OnClick="btnAdelanteProceso_Click" />
                                    </td>
                                    <td style="width: 40%;"></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td colspan="2" style="text-align: center;">
                                        <asp:Button ID="btnLimpiar" runat="server" Text="SALIR" OnClick="btnLimpiar_Click" CausesValidation="False" />
                                    </td>
                                    <td style="text-align: center;"></td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>

            <!-- Panel de control para la revisión de Abastecimientos -->
            <asp:Panel runat="server" ID="pnlControlesRevision" CssClass="controlesRevisionHorizontalMediano" aling="center">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 95%;">
                            <table style="text-align: center; width: 100%;" id="tablaControles" runat="server">
                                <tr>
                                    <td>
                                        <fieldset>
                                            <legend>OBSERVACIONES</legend>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAlim" runat="server" CausesValidation="false" Text="[Observaciones Alimentos]" ToolTip="Observaciones de Alimentos"
                                                            OnClick="imgbtn_MostrarObservAlim_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        CAPTURISTA
                                                        
                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAbast" runat="server" CausesValidation="false" Text="[Observaciones Abastecimientos]" ToolTip="Observaciones de Abastecimientos"
                                                            OnClick="imgbtn_MostrarObservAbast_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        ABASTECIMIENTOS
                                                        
                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="imgbtn_MostrarObservAlmacen" runat="server" CausesValidation="false" Text="[Observaciones Almacen]" ToolTip="Mostrar cuadro de observaciones del Almacén"
                                                            OnClick="imgbtn_MostrarObservAlmacen_Click" ImageUrl="~/Images/Iconos/Solicitud2.png" Height="50" Width="50"></asp:ImageButton>
                                                        <br />
                                                        ALMACÉN
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="vertical-align: top; width: 5%;">
                            <asp:ImageButton ID="imgBtn_Minimizar" runat="server" CausesValidation="false" AlternateText="[Minimizar]" ToolTip="Minimizar ventana de control"
                                OnClick="imgbtn_Minimizar_Click" ImageUrl="~/Images/Iconos/menos.png" Height="20" Width="20" />
                            <asp:ImageButton ID="imgBtn_Maximizar" runat="server" CausesValidation="false" AlternateText="[Maximizar]" ToolTip="Maximizar ventana de control"
                                OnClick="imgBtn_Maximizar_Click" ImageUrl="~/Images/Iconos/agregar.png" Height="20" Width="20" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_RevisarSolicitud" runat="server" TargetControlID="pnlControlesRevision"
                HorizontalSide="Center" VerticalSide="Top" HorizontalOffset="0" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>

            <!-- Panel de explicación de Capturista -->
            <asp:Panel runat="server" ID="pnl_ObservacionesAlimentos" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservAlim" runat="server" Text="Observaciones del Capturista"></asp:Label>
                <asp:TextBox ID="txtObservAlim" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;"></td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgbtn_CancelarObservAlim" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de observaciones"
                                OnClick="imgbtn_CancelarObservAlim_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservAlim" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_ObservAlim" runat="server" TargetControlID="pnl_ObservacionesAlimentos"
                HorizontalSide="Left" VerticalSide="Bottom" HorizontalOffset="200" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>


            <!-- Panel de observación de Abastecimientos -->
            <asp:Panel runat="server" ID="pnl_ObservacionesRevision" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservRev" runat="server" Text="Observaciones del Revisor de Abastecimientos"></asp:Label>
                <asp:TextBox ID="txtObservRev" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;">
                        </td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgBtn_CancelarObservRev" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de revisión"
                                OnClick="imgBtn_CancelarObservRev_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservRev" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="av_ObservRev" runat="server" TargetControlID="pnl_ObservacionesRevision"
                HorizontalSide="Center" VerticalSide="Bottom" HorizontalOffset="0" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>

            <!-- Panel de verificación de Almacén -->
            <asp:Panel runat="server" ID="pnl_ObservacionesAlmacen" CssClass="observRevision" align="center">
                <asp:Label ID="lblObservAlmacen" runat="server" Text="Observaciones del Revisor de Almacén"></asp:Label>
                <asp:TextBox ID="txtObservAlmacen" runat="server" Height="110px" Width="300px" TextMode="MultiLine" Enabled="false" ></asp:TextBox>
                <hr style="border-color: darkorange; border-width: 3px;" />
                <table>
                    <tr>
                        <td style="width: 10%; text-align: center;"></td>
                        <td style="width: 90%; text-align: center;"></td>
                        <td style="width: 10%; text-align: center;">
                            <asp:ImageButton ID="imgbtn_CerrarVentanaObservAlmacen" runat="server" CausesValidation="false" Text="[ X ]" ToolTip="Cerrar ventana de observaciones"
                                OnClick="imgbtn_CerrarVentanaObservAlmacen_Click" ImageUrl="~/Images/Iconos/Cancelar.png" Height="20" Width="20"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMsjObservAlmacen" runat="server"></asp:Label>
            </asp:Panel>
            <ajaxToolkit:AlwaysVisibleControlExtender ID="avce_ObservAlmacen" runat="server" TargetControlID="pnl_ObservacionesAlmacen"
                HorizontalSide="Right" VerticalSide="Bottom" HorizontalOffset="200" VerticalOffset="10" ScrollEffectDuration=".1">
            </ajaxToolkit:AlwaysVisibleControlExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
