<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProgressBar.aspx.cs" Inherits="alimentos.Pruebas.ProgressBar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upProgressBar" runat="server">
        <ContentTemplate>

            <script>

                $(document).ready(function () {
                    // TODO: revert the line below in your actual code
                    //$("#progressbar").progressbar();
                    setTimeout(updateProgress, 100);
                });

                function updateProgress() {
                    $.ajax({
                        type: "POST",
                        url: "Default.aspx/GetData",
                        data: "{}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        async: true,
                        success: function (msg) {
                            // TODO: revert the line below in your actual code
                            //$("#progressbar").progressbar("option", "value", msg.d);
                            $("#percentage").text(msg.d);
                            if (msg.d < 100) {
                                setTimeout(updateProgress, 100);
                            }
                        }
                    });
                }
            </script>

            <asp:Button ID="Button1" runat="server" Text="Button1" OnClick="Button1_Click" />
            Percentage:<asp:Label ID="percentage" runat="server"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
