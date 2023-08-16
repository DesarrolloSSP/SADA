<%@ Page Title="Administrar Medida" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminCatMedidas.aspx.cs" Inherits="alimentos.form.Agregar.medida" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="updPanel_AdminCatMedidas" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />

            <fieldset id="field_agregaNuevo" runat="server">
                <legend>Agregar Nueva Unidad de Medida</legend>
                <asp:FormView ID="fv_NuevaMedida" runat="server" DataKeyNames="id" DataSourceID="edsMedida" DefaultMode="Insert"
                    OnItemInserted="fv_NuevaMedida_ItemInserted"
                    OnItemInserting="fv_NuevaMedida_ItemInserting">
                    <InsertItemTemplate>
                        <table>
                            <tr>
                                <td>Unidad de Media
                                    <asp:RequiredFieldValidator ID="rfv_NuevaMedida" runat="server" Text="*" ForeColor="Red" ErrorMessage="Unidad de Medida" ControlToValidate="unidad_medidaTextBox" ValidationGroup="AgregarNuevaUM" InitialValue=""></asp:RequiredFieldValidator>
                                </td>
                                <td>
                                    <asp:TextBox ID="unidad_medidaTextBox" runat="server" Text='<%# Bind("unidad_medida") %>' ValidationGroup="AgregarNuevaUM" /></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnInsertar" runat="server" CausesValidation="True" CommandName="Insert" Text="Agregar" ValidationGroup="AgregarNuevaUM" /></td>
                                <td>
                                    <asp:ValidationSummary ID="valSumObservaciones" runat="server" ValidationGroup="AgregarNuevaUM" DisplayMode="BulletList" HeaderText="Los siguientes campos son requeridos:" ForeColor="DarkRed" BorderColor="DarkRed" BorderWidth="1" />
                                </td>
                            </tr>
                        </table>
                    </InsertItemTemplate>
                </asp:FormView>
            </fieldset>
            <fieldset>
                <legend>Lista de Medidas</legend>
                <asp:EntityDataSource ID="edsMedida" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableDelete="True" EnableFlattening="False" EnableInsert="True" EnableUpdate="True" EntitySetName="medida" AutoGenerateWhereClause="True">
                    <WhereParameters>
                        <asp:ControlParameter ControlID="rbl_Activo" DefaultValue="1" Name="activo" Type="Boolean" />
                    </WhereParameters>
                </asp:EntityDataSource>
                <asp:QueryExtender ID="qe_Busqueda" runat="server" TargetControlID="edsMedida">
                    <asp:SearchExpression SearchType="Contains" DataFields="unidad_medida">
                        <asp:ControlParameter ControlID="txtFiltro" />
                    </asp:SearchExpression>
                </asp:QueryExtender>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 30%;">Filtrar por Unidad de Medida:
                            <asp:TextBox ID="txtFiltro" runat="server" AutoPostBack="true" ToolTip="Filtrar por Unidad de Medida (Presione 'Enter' para buscar)"></asp:TextBox>
                        </td>
                        <td style="width: 70%;">
                            <asp:RadioButtonList ID="rbl_Activo" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbl_Activo_SelectedIndexChanged">
                                <asp:ListItem Value="True" Selected="True">Activos</asp:ListItem>
                                <asp:ListItem Value="False">Inactivos</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:GridView ID="gv_Medidas" runat="server" DataSourceID="edsMedida" AutoGenerateColumns="False"
                                DataKeyNames="id" CellPadding="4" ForeColor="#333333" GridLines="None" RowStyle-CssClass="ClassRenglonResultados"
                                BorderStyle="None" CssClass="ClassRenglon" AllowPaging="True"
                                OnRowCreated="gv_Medidas_RowCreated"
                                OnRowUpdated="gv_Medidas_RowUpdated"
                                OnPageIndexChanging="gv_Medidas_PageIndexChanging">
                                <Columns>
                                    <%--<asp:BoundField DataField="id" HeaderText="Número" ReadOnly="True" SortExpression="id" />--%>
                                    <asp:TemplateField HeaderText="NO.">
                                        <ItemTemplate>
                                            <%# (gv_Medidas.PageSize * gv_Medidas.PageIndex) + (Container.DisplayIndex + 1) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="unidad_medida" HeaderText="Unidad de Medida" SortExpression="unidad_medida" />
                                    <asp:CheckBoxField DataField="activo" HeaderText="ACTIVO" SortExpression="activo" Visible="TRUE" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="ClassPunteado" />
                                    <asp:TemplateField ShowHeader="False">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="True" CommandName="Update" ImageUrl="~/Images/Iconos/Actualizar.png" Text="Update" ToolTip="Actualizar" />
                                            &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Cancel" ImageUrl="~/Images/Iconos/Cancelar.png" Text="Cancel" ToolTip="Cancel" ValidationGroup="Eliminar" />
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgBtn_Editar" runat="server" CausesValidation="False" CommandName="Edit" ImageUrl="~/Images/Iconos/Editar.png" Text="Edit" />
                                            <%-- &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="False" CommandName="Delete" ImageUrl="~/Images/Iconos/Eliminar.png" Text="Delete" />--%>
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
