<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CambioDeFechas.aspx.cs" Inherits="alimentos.OfAbastecimientos.Retroactivo.CambioDeFechas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_CambioFecha" runat="server">
        <ContentTemplate>
            <div class="Contenido">
                <div>
                    <div style="text-align: center;">
                        <asp:Label ID="Label1" runat="server" Text="BUSCAR POR FOLIO:" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtFolio" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" />
                    </div>
                    <div style="width:100%;">
                        <asp:GridView ID="gvSolicitudes" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsSolicitudes" Width="100%"
                            RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowPaging="true" PageSize="15"
                            OnRowCommand="gvSolicitudes_RowCommand"
                            OnRowUpdating="gvSolicitudes_RowUpdating">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:TemplateField HeaderText="NO." ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <%# (gvSolicitudes.PageSize * gvSolicitudes.PageIndex) + (Container.DisplayIndex + 1) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FOLIO" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFolio" runat="server" Text='<%#Eval("folio") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="lblFolio" runat="server" Text='<%#Eval("folio") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DESTINO" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("delegaciones.delegacion") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("delegaciones.delegacion") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PERIODO DE CONSUMO" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%#Eval("periodo_consumo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%#Eval("periodo_consumo") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DÍA A SURTIR" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%#Eval("dia_surtir") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%#Eval("dia_surtir") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ESTATUS" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label7" runat="server" Text='<%#Eval("tipoStatus.descipcion") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label7" runat="server" Text='<%#Eval("tipoStatus.descipcion") %>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FECHA DE CREACIÓN" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label8" runat="server" Text='<%# Convert.ToDateTime(Eval("fechaCreacion")).ToString("dd/MM/yyyy hh:ss tt")%>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label8" runat="server" Text='<%# Convert.ToDateTime(Eval("fechaCreacion")).ToString("dd/MM/yyyy hh:ss tt")%>'></asp:Label>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="folio" HeaderText="FOLIO" SortExpression="folio" ItemStyle-CssClass="ClassPunteado" ReadOnly="true"></asp:BoundField>
                                <asp:BoundField DataField="delegaciones.delegacion" HeaderText="DESTINO" SortExpression="delegaciones.delegacion" ItemStyle-CssClass="ClassPunteado" ReadOnly="true" ></asp:BoundField>
                                <asp:BoundField DataField="periodo_consumo" HeaderText="PERIODO DE CONSUMO" SortExpression="periodo_consumo" ItemStyle-CssClass="ClassPunteado" ReadOnly="true"></asp:BoundField>
                                <asp:BoundField DataField="dia_surtir" HeaderText="DÍA A SURTIR" SortExpression="dia_surtir" ItemStyle-CssClass="ClassPunteado" ReadOnly="true"></asp:BoundField>
                                <asp:BoundField DataField="elaboro" HeaderText="ELABORÓ" SortExpression="elaboro" ItemStyle-CssClass="ClassPunteado" ReadOnly="true"></asp:BoundField>
                                <asp:BoundField DataField="tipoStatus.descipcion" HeaderText="ESTATUS" SortExpression="tipoStatus.descipcion" ItemStyle-CssClass="ClassPunteado" ReadOnly="true"></asp:BoundField>
                                <asp:BoundField DataField="fechaCreacion" HeaderText="FECHA DE CREACIÓN" SortExpression="fechaCreacion" DataFormatString="{0:dd/MM/yyyy hh:ss tt}" ReadOnly="true"></asp:BoundField>--%>
                                <asp:TemplateField HeaderText="FECHA DE GUARDADO (SOLICITUD)" SortExpression="fechaGuardado" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:Label ID="Label17" runat="server" Text='<%#Eval("fechaGuardado") != null ? Convert.ToDateTime(Eval("fechaGuardado")).ToString("dd/MM/yyyy hh:ss tt") : "" %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%#Eval("fechaGuardado") != null ? Convert.ToDateTime(Eval("fechaGuardado")).ToString("dd/MM/yyyy hh:ss tt") : "" %>'></asp:Label>
                                        <asp:TextBox ID="txtFechaGuardado" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="reqFecha" runat="server" ControlToValidate="txtFechaGuardado" ValidationGroup="vgActualizar" Text="*" Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        *La hora será automática
                                        <ajaxToolkit:CalendarExtender ID="ceFechaGuardado" runat="server" TargetControlID="txtFechaGuardado"></ajaxToolkit:CalendarExtender>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgBtnEditar" Width="30px" runat="server" CommandName="Editar" ImageUrl="~/Images/Iconos/Editar.png" Text="Editar" ToolTip="Editar" CommandArgument='<%# Container.DataItemIndex %>' />
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnActualizar" runat="server" CausesValidation="true" ValidationGroup="vgActualizar" Text="Actualizar" ToolTip="Actualizar Artículo Seleccionado" OnClick="imgbtnActualizar_Click" ImageUrl="~/Images/Iconos/Actualizar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        <asp:ImageButton ID="imgbtnCancelar" runat="server" CausesValidation="false" Text="Cancelar" ToolTip="Cancelar Edición" OnClick="imgbtnCancelar_Click" ImageUrl="~/Images/Iconos/Cancelar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                    </EditItemTemplate>
                                    <ItemStyle CssClass="ClassPunteado" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:EntityDataSource runat="server" ID="edsSolicitudes" DefaultContainerName="alimentacionEntities" ConnectionString="name=alimentacionEntities" EnableFlattening="False" EnableUpdate="True"
                            EntitySetName="solicitud_articulos" EntityTypeFilter="solicitud_articulos" Include="delegaciones, tipoStatus"
                            Where="it.fechaCreacion >= DATETIME '2017-12-11 00:00' AND it.fechaCreacion < DATETIME '2017-12-23 00:00' AND it.status NOT IN {1, 9}">
                        </asp:EntityDataSource>
                        <asp:QueryExtender ID="qeSolicitudes" runat="server" TargetControlID="edsSolicitudes">
                            <asp:SearchExpression DataFields="folio" SearchType="Contains">
                                <asp:ControlParameter ControlID="txtFolio" DbType="String" />
                            </asp:SearchExpression>
                        </asp:QueryExtender>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
