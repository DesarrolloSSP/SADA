<%@ Page Title="SADA | Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="alimentos._Default" %>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
   <%-- <script>
        function capLock(e) {
            kc = e.keyCode ? e.keyCode : e.which;
            sk = e.shiftKey ? e.shiftKey : ((kc == 16) ? true : false);
            if (((kc >= 65 && kc <= 90) && !sk) || ((kc >= 97 && kc <= 122) && sk))
                //if (kc == 20)
                document.getElementById('divMayus').style.visibility = 'visible';
            else
                document.getElementById('divMayus').style.visibility = 'hidden';
            //alert(e.keyCode +" = " + e.which);
        }
        //document.onkeypress = function (e) {
        //    e = e || window.event;
        //    kc = e.keyCode ? e.keyCode : e.which;
        //    sk = e.shiftKey ? e.shiftKey : ((kc == 16) ? true : false);
        //    //if (((kc >= 65 && kc <= 90) && !sk) || ((kc >= 97 && kc <= 122) && sk))
        //    if (kc == 20)
        //        document.getElementById('divMayus').style.visibility = 'visible';
        //    else
        //        document.getElementById('divMayus').style.visibility = 'hidden';
        //};
    </script>--%>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content runat="server" ID="Content1" ContentPlaceHolderID="MainContent">
    <asp:LoginView ID="LoginView2" runat="server">
        <AnonymousTemplate>
            <div class="ClassAlto10"></div>
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Login ID="LoginPrincipal" runat="server" LoginButtonText="Entrar" BorderStyle="Solid" RememberMeText="" TitleText="" DisplayRememberMe="False" BackColor="#B7B7B7" FailureText="Error de usuario y/o contraseña." PasswordRequiredErrorMessage="El password es requerido " UserNameLabelText="Usuario:" UserNameRequiredErrorMessage="Escriba el nombre del usuario" BorderColor="#666666" BorderWidth="1">
                            <LayoutTemplate>
                                <div class="ClassAlto10"></div>
                                <table class="ClassLogin" cellpadding="0" cellspacing="10">
                                    <tr>
                                        <td width="2%"></td>
                                        <td width="47%" align="right"><b>
                                            <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName">Usuario:</asp:Label></b></td>
                                        <td width="2%"></td>
                                        <td width="47%" align="left">
                                            <asp:TextBox ID="UserName" runat="server" ForeColor="#333333" BackColor="#D9DADC" CssClass="ClassNombreUsuario"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName" ErrorMessage="Escriba el nombre del usuario" ToolTip="Escriba el nombre del usuario" ValidationGroup="ctl00$LoginPrincipal" Display="None">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="2%"></td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td align="right"><b>
                                            <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password">Password:</asp:Label></b></td>
                                        <td></td>
                                        <td align="left">
                                            <asp:TextBox ID="Password" runat="server" TextMode="Password" ForeColor="#333333" BackColor="#D9DADC"></asp:TextBox>
                                            <%--onkeypress="capLock(event)"--%>
                                            <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="Password" ErrorMessage="El password es requerido " ToolTip="El password es requerido " ValidationGroup="ctl00$LoginPrincipal" Display="None">*</asp:RequiredFieldValidator>
                                            <%--<div id="divMayus" style="visibility:hidden">Mayúsculas activadas</div>--%>
                                        </td>
                                        <td></td>
                                    </tr>
                                </table>
                                <div align="center" style="color: Red; font-family: Flama, Arial;">
                                    <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal></div>
                                <div align="center">
                                    <asp:Button ID="LoginButton" runat="server" CommandName="Login" Text="Entrar" ValidationGroup="ctl00$LoginPrincipal" /></div>
                                <div class="ClassAlto10"></div>
                            </LayoutTemplate>
                        </asp:Login>
                    </td>
                </tr>
            </table>
            <div class="ClassAlto10"></div>
        </AnonymousTemplate>
        <LoggedInTemplate>
            <div style="width: 100%; height:71vh; /*background-image: url(~/Images/texturaBG.png); background-position: top; background-repeat: repeat;*/"></div>
            <%--<div style="text-align: center; height:71vh">
                <asp:Image ID="img1" runat="server" ImageUrl="~/Images/SSP-02.jpg" Width="500px" />
            </div>--%>
        </LoggedInTemplate>
    </asp:LoginView>
</asp:Content>
