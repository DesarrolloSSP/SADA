<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Modificacion_Solicitudes_FuerzaCivil.aspx.cs" Inherits="alimentos.Pruebas.Modificacion_Solicitudes_FuerzaCivil" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
  <asp:UpdatePanel ID="updPanel_BandejaSolicitudes" runat="server">
        <ContentTemplate>
            <asp:EntityDataSource ID="edsSolicitud" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                EnableFlattening="False" EntitySetName="solicitud_articulos" Include="tipoStatus, tipoDePedido, delegaciones, delegaciones.tipo_delegacion, cat_proveedores" 
                OrderBy="it.fechaGuardado DESC"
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
                            <asp:EntityDataSource ID="edsStatus" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="status">
                            </asp:EntityDataSource>
                        </td>
                        <td style="width:15%;"><asp:Label ID="lblFiltroCreadoPor" runat="server">Creado por:</asp:Label><br />
                            <asp:TextBox ID="txtFiltroCreadoPor" runat="server" Width="140px" OnTextChanged="txtFiltroCreadoPor_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td style="width:15%;">Folio:<br />
                            <asp:TextBox ID="txtFiltroFolio" runat="server" Width="140px" OnTextChanged="txtFiltroFolio_TextChanged" AutoPostBack="true"></asp:TextBox>

                        </td>
                        <td style="width:20%;">Destino:<br />
                            <asp:TextBox ID="txtFiltroDestino" runat="server" Width="140px" OnTextChanged="txtFiltroDestino_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </td>
                        <td style="width:15%;">
                            
                        </td>
                        <td style="width:15%;">
                            <asp:Button ID="btnActualizarLista" runat="server" Text="Actualizar Lista" OnClick="btnActualizarLista_Click" />
                            <asp:Button ID="btnModificacion" runat="server" Text="REALIZAR MODIFICACIÓN" OnClick="btnModificacion_Click" />
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset>
                <asp:Panel ID="pnl_msjConfirm" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                    <asp:Label ID="lbl_msjConfirm" runat="server" Text="¿Está seguro de re-utilizar la solicitud? Reutilizarla generará un nuevo folio para ese destino"></asp:Label>
                    <hr />
                    <asp:Button ID="btn_OkConfirm" runat="server" Text="Reutilizar" />
                    <asp:Button ID="btn_CancelarConfirm" runat="server" Text="Cancelar" />
                </asp:Panel>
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

                        <asp:TemplateField HeaderText="Destino" SortExpression="delegaciones.delegacion" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label15" runat="server" Text='<%# Eval("delegaciones.delegacion") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%# Bind("delegaciones.delegacion") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="SOLICITA" SortExpression="solicita" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label15S" runat="server" Text='<%# Eval("cargoOrgSolicita") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="LabelS1" runat="server" Text='<%# Eval("solicita") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1S5" runat="server" Text='<%# Eval("cargoOrgSolicita") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="LabelS1" runat="server" Text='<%# Eval("solicita") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                       
                        
                        <asp:TemplateField HeaderText="REVISA" SortExpression="reviso" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="LabeR" runat="server" Text='<%# Eval("cargoOrgRevisa") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label3R" runat="server" Text='<%# Eval("reviso") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                 <asp:Label ID="Label15R" runat="server" Text='<%# Eval("cargoOrgRevisa") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label3R" runat="server" Text='<%# Eval("reviso") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                        </asp:TemplateField>
                       


                        <asp:TemplateField HeaderText="AUTORIZA" SortExpression="autorizo" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label15AU" runat="server" Text='<%# Eval("cargoOrgAutoriza") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label5AU" runat="server" Text='<%# Eval("autorizo") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label15AUU" runat="server" Text='<%# Eval("cargoOrgAutoriza") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label5AUU" runat="server" Text='<%# Eval("autorizo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="VoBo" SortExpression="vobo" ItemStyle-CssClass="ClassPunteado">
                            <EditItemTemplate>
                                <asp:Label ID="Label15vb" runat="server" Text='<%# Eval("cargoOrgVoBo") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label5vb" runat="server" Text='<%# Eval("vobo") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6vb" runat="server" Text='<%# Eval("cargoOrgVoBo") %>'></asp:Label>
                                <hr />
                                <br />
                                <asp:Label ID="Label7vb" runat="server" Text='<%# Eval("vobo") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="ClassPunteado"></ItemStyle>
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
