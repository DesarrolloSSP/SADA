<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Manage.aspx.cs" Inherits="alimentos.Account.Manage" %>

<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    
    <asp:UpdatePanel ID="updPanel_CambioContra" runat="server">

        <ContentTemplate>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />

             <hgroup class="title">
        <%--<h1><%: Title %>.</h1>--%>
    </hgroup>

    <section id="passwordForm">
             <h2>Cambio de contraseña</h2>
        <asp:PlaceHolder runat="server" ID="successMessage" Visible="false" ViewStateMode="Disabled">
            <p class="message-success"><%: SuccessMessage %></p>
        </asp:PlaceHolder>
        <p>Estás logueado como: <strong><%: User.Identity.Name %></strong>.</p>
        <fieldset>
          <%--  <legend>Cambio de Contraseña</legend>--%>
            <ol>
                <li>
                    <asp:Label runat="server" ID="CurrentPasswordLabel" AssociatedControlID="CurrentPassword">Contraseña Actual</asp:Label>
                    <asp:TextBox runat="server" ID="CurrentPassword" CssClass="form-control" TextMode="Password" Width="300px" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="CurrentPassword"
                        CssClass="field-validation-error" ErrorMessage="El campo 'Contraseña Actual' es requerido."
                        ValidationGroup="ChangePassword" />
                </li>
                <li>
                    <asp:Label runat="server" ID="NewPasswordLabel" AssociatedControlID="NewPassword">Nueva Contraseña</asp:Label>
                    <asp:TextBox runat="server" ID="NewPassword" CssClass="form-control" TextMode="Password"  Width="300px" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="NewPassword"
                        CssClass="field-validation-error" ErrorMessage="El campo 'Nueva Contraseña' es requerido."
                        ValidationGroup="ChangePassword" />
                </li>
                <li>
                    <asp:Label runat="server" ID="ConfirmNewPasswordLabel" AssociatedControlID="ConfirmNewPassword">Confirmar Nueva Contraseña</asp:Label>
                    <asp:TextBox runat="server" ID="ConfirmNewPassword" CssClass="form-control" TextMode="Password"  Width="300px"/>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ConfirmNewPassword"
                        CssClass="field-validation-error" Display="Dynamic" ErrorMessage="El campo 'Confirmar Nueva Contraseña' es requerido."
                        ValidationGroup="ChangePassword" />
                    <br />

                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="NewPassword" ControlToValidate="ConfirmNewPassword"
                        CssClass="field-validation-error" Display="Dynamic" ErrorMessage="La nueva contraseña y la confirmación de la nueva contraseña no son iguales"
                        ValidationGroup="ChangePassword"  ForeColor="Red"/>
                </li>
            </ol>
            <asp:Button ID="btn_CambiaPassword" CssClass="btn btn-primary" runat="server" Text="Guardar" ValidationGroup="ChangePassword" OnClick="btn_CambiaPassword_Click" />
        </fieldset>
    </section>

        </ContentTemplate>

    </asp:UpdatePanel>

   
</asp:Content>
