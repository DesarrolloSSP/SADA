<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CrearUsuario.aspx.cs" Inherits="alimentos.Account.CrearUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress ID="updPanProg_CrearUsuario" runat="server" AssociatedUpdatePanelID="updPanel_Usuarios">
        <ProgressTemplate>
            <table style="width: 100%; height: 100%;">
                <tr>
                    <td style="align-content: center; align-items: center; align-self: center; text-align: center;">
                        <h1>Espere por favor...</h1>
                        <asp:Image ID="imgCargando" runat="server" ImageUrl="~/Images/Iconos/imgCargando.gif" Width="80px" />
                    </td>
                </tr>
            </table>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="upae_CrearUsuario" runat="server" TargetControlID="updPanel_Usuarios">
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
    <asp:UpdatePanel ID="updPanel_Usuarios" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopupGrande" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" CssClass="btn btn-primary" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />

            <fieldset>
                <legend>Formulario de Registro</legend>
                <ol>
                    <li>
                        <asp:Label runat="server" class="small" Font-Bold="True" AssociatedControlID="txtnombre">Nombre</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtnombre"
                            CssClass="field-validation-error" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtnombre" class="form-control" Width="300px" />
                    </li>
                    <li>
                        <asp:Label runat="server" class="small" Font-Bold="True" AssociatedControlID="txtUsuario">Usuario</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsuario"
                            CssClass="field-validation-error" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtUsuario" class="form-control" Width="300px" />
                    </li>
                    <li>
                        <asp:Label runat="server" class="small" Font-Bold="True" AssociatedControlID="txtPassword">Password</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                            CssClass="field-validation-error" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" class="form-control" Width="300px" />

                    </li>
                    <li>
                        <asp:Label runat="server" class="small" Font-Bold="True" AssociatedControlID="txtConfirmaPassword">Confirme password</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirmaPassword"
                            CssClass="field-validation-error" Display="Dynamic" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtConfirmaPassword" TextMode="Password" class="form-control" Width="300px" />
                        <br />
                        <asp:CompareValidator runat="server" ControlToCompare="txtPassword" ControlToValidate="txtConfirmaPassword"
                            CssClass="field-validation-error" Display="Dynamic" ErrorMessage="La contraseña no coincide" />
                    </li>
                    <%--<li>
                        <asp:Label runat="server" AssociatedControlID="txtUsuario">Nombre completo de la Persona</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombreCompleto"
                            CssClass="field-validation-error" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtNombreCompleto" />
                    </li>--%>
                    <li>
                        <asp:Label runat="server" class="small" Font-Bold="True" AssociatedControlID="txtemail">email</asp:Label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtemail"
                            CssClass="field-validation-error" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                        <br />
                        <asp:TextBox runat="server" ID="txtEmail" class="form-control" Width="300px" />
                    </li>
                    <li>
                        <asp:Label ID="lbrole" runat="server" Text="Role" class="small" Font-Bold="True"></asp:Label>
                        <asp:DropDownList ID="ddlrole" runat="server" CssClass="form-control" Width="300px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlrole"
                            CssClass="field-validation-error" Display="Dynamic" ErrorMessage="*" ValidationGroup="CrearNuevoUsuario" ForeColor="Red" />
                    </li>
                    <%--<li>
                        <asp:Label runat="server" AssociatedControlID="txtUsuario">Cargo organizacional de la Persona (en caso de que aplique su cargo en la sección de firmas)</asp:Label>
                        <br />
                        <asp:TextBox runat="server" ID="txtCargoOrganizacional" />
                    </li>--%>
                </ol>
                <asp:Button ID="btnCrearUsuario" runat="server" Text="REGISTRAR" CausesValidation="true" ValidationGroup="CrearNuevoUsuario" OnClick="btnCrearUsuario_Click" />
            </fieldset>
            <%--<fieldset>
                <legend>Control Interno de Personas</legend>
                <h4>Seleccione una persona de la lista a la que se le creará el usuario:</h4>
                <table style="width: 100%;">
                    <tr>
                        <td colspan="2">
                            <table style="width: 100%;">
                                <tr>
                                    <td style="width: 30%;">BÚSQUEDA GENERAL:
                                        <br />
                                        <asp:TextBox ID="txtFiltroTexto" runat="server" AutoPostBack="true" Width="100%" />
                                    </td>
                                    <td style="width: 15%;">
                                    </td>
                                    <td style="width: 15%;"></td>
                                    <td style="width: 20%;"></td>
                                    <td style="width: 20%; text-align: center;">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" rowspan="2">
                            <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="False" DataKeyNames="idpersona" DataSourceID="edsPersonas"
                                OnRowCommand="gvPersonas_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="NombrePersona" HeaderText="Nombre" SortExpression="NombrePersona"></asp:BoundField>
                                    <asp:BoundField DataField="CargoPersona" HeaderText="Cargo (ROL)" SortExpression="CargoPersona"></asp:BoundField>
                                    <asp:BoundField DataField="CargoOrganizacional" HeaderText="Cargo Organizacional" SortExpression="CargoOrganizacional"></asp:BoundField>
                                    <asp:BoundField DataField="usuario" HeaderText="Usuario Membership" SortExpression="usuario"></asp:BoundField>
                                     <asp:TemplateField HeaderText="" SortExpression="">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgBtnSeleccionar" runat="server" AlternateText="Seleccionar" ToolTip="Editar"
                                                CommandArgument='<%# Eval("id") %>'  CommandName="EditarPersona"
                                                ImageUrl="~/Images/Iconos/Editar.png" Style="width: 20px; height: 20px;" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <asp:Label ID="lblGVNoData" runat="server" Text="-SIN REGISTROS-" Font-Bold="true" Font-Size="X-Large"></asp:Label>
                                </EmptyDataTemplate>
                            </asp:GridView>
                            <asp:EntityDataSource runat="server" ID="edsPersonas" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableFlattening="False" EntitySetName="cat_personas" EntityTypeFilter="cat_personas">
                            </asp:EntityDataSource>
                            <asp:QueryExtender runat="server" ID="qePersonas" TargetControlID="edsPersonas">
                                <asp:SearchExpression SearchType="Contains" DataFields="NombrePersona, CargoPersona, CargoOrganizacional">
                                    <asp:ControlParameter ControlID="txtFiltroTexto" DefaultValue="" Type="String" />
                                </asp:SearchExpression>
                            </asp:QueryExtender>
                        </td>
                    </tr>
                </table>
            </fieldset>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
