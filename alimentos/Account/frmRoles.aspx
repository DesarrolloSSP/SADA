<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmRoles.aspx.cs" Inherits="alimentos.Account.frmRoles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Administración de usuarios y roles</h2>
    <p align="center">
        <asp:Label ID="ActionStatus" runat="server" CssClass="Important"></asp:Label>
    </p>
    <b>Agregar Rol</b>
    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
    <br />
    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Agregar Rol" CssClass="btn btn-primary" />
    <br />
    <contenttemplate>
        <p>
            <b>Seleccione el Usuario :</b>
            <br />
            <asp:DropDownList ID="UserList" runat="server" AutoPostBack="True" DataTextField="UserName"
                DataValueField="UserName" OnSelectedIndexChanged="UserList_SelectedIndexChanged" CssClass="form-control" Width="300px">
            </asp:DropDownList>
        </p>
        <p>
            <asp:Repeater ID="UsersRoleList" runat="server">
                <ItemTemplate>
                    <asp:CheckBox runat="server" ID="RoleCheckBox" AutoPostBack="true" Text='<%# Container.DataItem %>'
                        OnCheckedChanged="RoleCheckBox_CheckChanged" />
                    <br />
                </ItemTemplate>
            </asp:Repeater>
        </p>
    </contenttemplate>
    <contenttemplate>
        <p>
            <b>Seleccione un Rol:</b>
            <asp:DropDownList ID="RoleList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="RoleList_SelectedIndexChanged" CssClass="form-control" Width="300px">
            </asp:DropDownList>
        </p>
        <p>
            <asp:GridView ID="RolesUserList" runat="server" AutoGenerateColumns="False" EmptyDataText="No users belong to this role."
                OnRowDeleting="RolesUserList_RowDeleting">
                <Columns>
                    <asp:CommandField DeleteText="Quitar" ShowDeleteButton="True" />
                    <asp:TemplateField HeaderText="Usuarios">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="UserNameLabel" Text='<%# Container.DataItem %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </p>
        <p>
            <b>Buscar Usuario:</b>
            <asp:TextBox ID="UserNameToAddToRole" runat="server" CssClass="form-control" Width="300px"></asp:TextBox>
            <br />
            <asp:Button ID="AddUserToRoleButton" runat="server" Text="Agregar al rol" OnClick="AddUserToRoleButton_Click" CssClass="btn btn-primary" />
        </p>
    </contenttemplate>
</asp:Content>
