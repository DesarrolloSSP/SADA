<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AcuerdosFechas.aspx.cs" Inherits="alimentos.Account.AcuerdosFechas" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-xl">
                <asp:Label ID="lbfcreacion" runat="server" Text="Fecha de Creación" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbfc" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-xl">
                <asp:Label ID="lbfiniciop" runat="server" Text="Inicio de Periodo" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbfi" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-xl">
                <asp:Label ID="lbffinp" runat="server" Text="Fin de Periodo" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbff" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-xl">
                <asp:Label ID="lbfguardado" runat="server" Text="Día surtir" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbdia" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-xl">
                <asp:Label ID="lbpc" runat="server" Text="Fecha Guardado" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbfg" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
        </div>
        <div class="row">
            <div class="col-xl">
                <asp:Label ID="lbfconsumo" runat="server" Text="Fecha de consumo" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbfconsumo" runat="server" CssClass="form-control" MaxLength="300" CharacterCasing="Upper"></asp:TextBox>
            </div>            
            <div class="col-xl">
               <asp:Label ID="Label1" runat="server" Text="Menu" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbmenu" runat="server" CssClass="form-control" MaxLength="300" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-xl">
                <asp:Label ID="lbfolio" runat="server" Text="Folio" class="small" Font-Bold="True"></asp:Label>
                <asp:TextBox ID="tbfolio" runat="server" CssClass="form-control" MaxLength="300" CharacterCasing="Upper"></asp:TextBox>
            </div>
        </div>
        <br />
        <asp:Button ID="btnGuarda" runat="server" Text="Actualizar" CssClass="btn btn-warning" OnClick="btnGuarda_Click"/>
    </div>
</asp:Content>
