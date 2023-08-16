<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReseteaPassword.aspx.cs" Inherits="alimentos.Account.ReseteaPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanelControlUsuario" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopupGrande" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" CssClass="btn btn-primary" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />
            <section id="passwordForm">
                <h2>Modificar Contraseña</h2>
                <fieldset class="changePassword">
                    <ol>
                        <li>Usuario:
                            <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ValidationGroup="vgCambioContrasena" Text="*" Font-Size="X-Large" ForeColor="Red"
                                Font-Bold="true" ControlToValidate="txtUsuario" InitialValue=""></asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                        </li>
                        <li>Nueva contraseña:
                            <asp:RequiredFieldValidator ID="rfvContrasena" runat="server" ValidationGroup="vgCambioContrasena" Text="*" Font-Size="X-Large" ForeColor="Red"
                                Font-Bold="true" ControlToValidate="txtNuevaContrasena" InitialValue=""></asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtNuevaContrasena" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
                            <br />
                            <asp:Button ID="btnCambiarContrasena" CssClass="btn btn-primary" runat="server" Text="Guardar" OnClick="btnCambiarContrasena_Click" CausesValidation="true" ValidationGroup="vgCambioContrasena" />
                        </li>
                    </ol>
                </fieldset>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
