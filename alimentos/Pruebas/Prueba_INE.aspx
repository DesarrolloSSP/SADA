<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Prueba_INE.aspx.cs" Inherits="alimentos.Pruebas.Prueba_INE" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
     <script src="<%= ResolveUrl("~/Scripts/jquery-1.8.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/jquery-ui-1.8.24.min.js") %>"></script>
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery.ui.autocomplete.css") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/themes/base/jquery-ui.css") %>" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upd" runat="server">
        <ContentTemplate>
            <asp:Button ID="btn" runat="server" Text="BUSCAR" />
            <asp:TextBox ID="txt" runat="server" TextMode="MultiLine" ></asp:TextBox>
            

            <script type="text/javascript">
                    $(document).ready(function () {
                        $("btn").click(function () {
                            $.ajax({
                                url: "http://ubicatucasilla.ine.mx/api/casillas/30/4815/casillas.json", success: function (result) {
                                    previo = $("#txt").val();
                                    previo += '\n' + '||NUEVO REGISTRO => ' + item.toString();
                                    $("#txt").val(previo);
                                }
                            });
                        });
                    });
            </script>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
