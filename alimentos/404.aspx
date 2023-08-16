<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="404.aspx.cs" Inherits="Intranet3._0.Error._404" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%--    <div>
        <asp:Image ID="ImagenError" ImageUrl="~/img/Error404.jpg" runat="server" Style="position: relative; left: 150px;" Width="73%" />
    </div>--%>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <div class="row">
                    <div class="col-md-6" style="font-family: Arial, Helvetica, sans-serif; font-size: 187px; font-weight: bold; text-align: center;">
                        <asp:Label ID="lblcoderr" runat="server" Text="404" ForeColor="#796F44"></asp:Label>
                    </div>
                    <div class="col-md-6 d-flex justify-content-center">
                        <img runat="server" src="~/Images/LogoVeracruzVertical.png" width="200"/>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-md-12">
                <div class="row">
                    <div class="col-md-6" style="font-family: Arial, Helvetica, sans-serif; font-size: 23px; font-weight: bold; text-align: center;">
                        <asp:Label ID="lblmsg" runat="server" Text="" ForeColor="#796F44"></asp:Label>
                    </div>
                    <div class="col-md-6 d-flex justify-content-center">
                        <asp:Button ID="btnregresar" runat="server" Text="IR AL INICIO" CssClass="btn btn-dark btn-sm" OnClick="btnregresar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

