<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminAcuerdo.aspx.cs" Inherits="alimentos.Catalogos.AdminAcuerdo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
       <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous">
    <div class="container">
         <div class="col-xl">
            <asp:Label ID="lbrecibo" runat="server" Text="Acuerdo" class="small" Font-Bold="True"></asp:Label>
            <asp:CheckBox ID="chkacuerdo" runat="server" CssClass="form-control" Checked="True" AutoPostBack="true" CausesValidation="true" Text="" />
        </div>
    </div>
</asp:Content>
