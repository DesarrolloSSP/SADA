<%@ Page Title="Administrar Gramaje" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatGramajes.aspx.cs" Inherits="alimentos.gramajes" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server"></asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_AdminCatGramajes" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />
            <fieldset>
                <legend>Agregar Nuevo Gramaje</legend>
                <asp:FormView ID="fv_NuevoGramaje" runat="server" DataKeyNames="idgramaje" DataSourceID="edsGramajes" DefaultMode="Insert" OnItemInserted="fv_NuevoGramaje_ItemInserted" OnItemInserting="fv_NuevoGramaje_ItemInserting">
                    <InsertItemTemplate>
                        <table style="width: 100%;">
                            <tr>
                                <td style="width: 25%;">Producto:
                                    <asp:RequiredFieldValidator ID="rfv_NomProd" runat="server" Text="*" ForeColor="Red" ErrorMessage="Producto" ControlToValidate="productoTextBox" ValidationGroup="AgregarNuevoGrameje" InitialValue=""></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="productoTextBox" runat="server" Text='<%# Bind("producto") %>' AutoPostBack="true" /></td>
                                <td style="width: 25%;">Gramajes:
                                    <asp:RequiredFieldValidator ID="rfv_NuevoGramaje" runat="server" Text="*" ForeColor="Red" ErrorMessage="Gramaje" ControlToValidate="gramajesTextBox" ValidationGroup="AgregarNuevoGrameje" InitialValue=""></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="gramajesTextBox" runat="server" Text='<%# Bind("gramajes") %>' AutoPostBack="true" /></td>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftxtbexCantidad" runat="server" TargetControlID="gramajesTextBox" ValidChars="1234567890."></ajaxToolkit:FilteredTextBoxExtender>

                                <td style="width: 25%;">Medida:
                                    <asp:RequiredFieldValidator ID="rfv_NuevaMedida" runat="server" Text="*" ForeColor="Red" ErrorMessage="Medida" ControlToValidate="medidaTextBox" ValidationGroup="AgregarNuevoGrameje" InitialValue=""></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="medidaTextBox" runat="server" Text='<%# Bind("medida") %>' AutoPostBack="true" /></td>
                                <td style="width: 25%;">Observaciones:
                                    <asp:TextBox ID="observacionesTextBox" runat="server" Text='<%# Bind("observaciones") %>' /></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnInsertar" runat="server" CausesValidation="True" CommandName="Insert" Text="Agregar" ValidationGroup="AgregarNuevoGrameje" /></td>
                                <td colspan="3">
                                    <asp:ValidationSummary EnableClientScript="true" ID="valSumObservaciones" runat="server" ValidationGroup="AgregarNuevoGrameje"
                                        DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                </td>
                            </tr>
                        </table>
                        <div class="ClassAlto10"></div>
                        <asp:Button ID="InsertCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancelar" Visible=" false" />
                    </InsertItemTemplate>
                </asp:FormView>
            </fieldset>
            <fieldset>
                <legend>Lista de Gramajes</legend>
                <asp:EntityDataSource ID="edsGramajes" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="cat_gramaje" AutoGenerateWhereClause="True">
                    <WhereParameters>
                        <asp:ControlParameter ControlID="rbl_Activo" DefaultValue="1" Name="activo" Type="Boolean" />
                    </WhereParameters>
                </asp:EntityDataSource>
                <asp:QueryExtender ID="qe_Busqueda" runat="server" TargetControlID="edsGramajes">
                    <asp:SearchExpression SearchType="Contains" DataFields="producto">
                        <asp:ControlParameter ControlID="txtFiltroProducto" />
                    </asp:SearchExpression>
                    <asp:SearchExpression SearchType="Contains" DataFields="medida">
                        <asp:ControlParameter ControlID="txtFiltroMedida" />
                    </asp:SearchExpression>
                </asp:QueryExtender>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 25%;">Filtrar por Producto:
                            <asp:TextBox ID="txtFiltroProducto" runat="server" AutoPostBack="true" ToolTip="Filtrar por Producto (Presione 'Enter' para buscar)"></asp:TextBox>
                        </td>
                        <td style="width: 25%;">Filtrar por Medida:
                            <asp:TextBox ID="txtFiltroMedida" runat="server" AutoPostBack="true" ToolTip="Filtrar por Unidad de Medida (Presione 'Enter' para buscar)"></asp:TextBox>
                        </td>
                        <td style="width: 50%;">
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
                            <asp:GridView ID="gv_Gramajes" runat="server" AutoGenerateColumns="False" DataKeyNames="idgramaje" DataSourceID="edsGramajes"
                                CellPadding="4" GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                                AllowPaging="true"
                                PageSize="10"
                                OnRowCreated="gv_Gramajes_RowCreated"
                                OnRowUpdated="gv_Gramajes_RowUpdated">
                                <Columns>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (gv_Gramajes.PageSize * gv_Gramajes.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="producto" HeaderText="Producto" SortExpression="producto" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:BoundField DataField="gramajes" HeaderText="Gramaje" SortExpression="gramajes" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:BoundField DataField="medida" HeaderText="Medida" SortExpression="medida" ItemStyle-CssClass="ClassPunteado" />
                                    <%--<asp:BoundField DataField="id_gramaje" HeaderText="id_gramaje" SortExpression="id_gramaje" />--%>
                                    <asp:BoundField DataField="observaciones" HeaderText="Observaciones" SortExpression="observaciones" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:CheckBoxField DataField="activo" HeaderText="ACTIVO" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:TemplateField ShowHeader="False" ItemStyle-CssClass="ClassPunteado">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="True" CommandName="Update" Text="Update" ImageUrl="~/Images/Iconos/Actualizar.png" ToolTip="Actualizar" />
                                            &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" ImageUrl="~/Images/Iconos/Cancelar.png" ToolTip="Cancel" />
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Edit" ImageUrl="~/Images/Iconos/Editar.png" Text="Edit" ToolTip="Editar" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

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
