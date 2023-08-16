<%@ Page Title="Crear Remisión" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CrearRemision.aspx.cs" Inherits="alimentos.Remisiones.CrearRemision" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">   
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lblFoliotxt" runat="server" Text="Folio de Solicitud:"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblFolio" runat="server" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="lblDelegaciontxt" runat="server" Text="Delegación:"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblDelegacion" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPeriodoConsumotxt" runat="server" Text="Periodo de Consumo:"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblPeriodoConsumo" runat="server" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="lblDiaSurtirtxt" runat="server" Text="Día a Surtir:"></asp:Label></td>
                        <td>
                            <asp:Label ID="lblDiaSurtir" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblFolioRequis" runat="server" Text="Folio de la Remisión:"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="txtFolioRequ" runat="server" ValidationGroup="Remision"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FTBEFolio" runat="server" TargetControlID="txtFolioRequ" InvalidChars="&quot;#$%&/()=?¡*¨[]_:;:,{}+¿'!.@<>" FilterType="Custom, UppercaseLetters, LowercaseLetters" FilterMode="ValidChars" ValidChars="aáAÁbBcCdDeéEÉfFgGhHiíIÍjJkKlLmMnNñÑoóOÓpPqQrRsStTuúUÚvVwWxXyYzZ. 1234567890´"></ajaxToolkit:FilteredTextBoxExtender>
                        </td>
                    </tr>
                </table>

                <asp:GridView ID="GVArticulos" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsArticulos" OnRowDataBound="GVArticulos_RowDataBound"
                    GridLines="None" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon" AllowSorting="true"> 
                    <Columns>
                        <%--<asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" SortExpression="id" Visible="false" />
                        <asp:BoundField DataField="id_0'solicitud" HeaderText="id_solicitud" SortExpression="id_solicitud" Visible="false" />
                        <asp:BoundField DataField="id_art_lic" HeaderText="id_art_lic" SortExpression="id_art_lic" Visible="false" />--%>
                         <asp:TemplateField HeaderText="NO.">
                            <ItemTemplate>
                                <%# (GVArticulos.PageSize * GVArticulos.PageIndex) + (Container.DisplayIndex + 1) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="cat_licitacion.descripcion" HeaderText="Concepto" SortExpression="cat_licitacion.descripcion" ItemStyle-CssClass="ClassPunteado" />
                        <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad" ItemStyle-CssClass="ClassPunteado" />
                        <asp:BoundField DataField="cat_licitacion.medida.unidad_medida" HeaderText="Medida" SortExpression="id_art_lic.medida.unidad_medida" ItemStyle-CssClass="ClassPunteado" />
                        <asp:BoundField DataField="observacion" HeaderText="Observaciones Previas" SortExpression="observacion" ItemStyle-CssClass="ClassPunteado" />                        
                        <asp:TemplateField HeaderText="Observaciones de la Remisión" SortExpression="obserRequisicion">
                            <ItemTemplate>
                                <asp:TextBox ID="ObservacionesReq" runat="server" Text='<%# Bind("obserRequisicion") %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Entregado en Remisión">
                            <ItemTemplate>
                                <asp:CheckBox ID="CBRemision" runat="server" Checked='<%# Eval("checkRequisicion") != null ? Eval("checkRequisicion") : false %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="titulotabla" />
                </asp:GridView>
                <asp:EntityDataSource ID="edsArticulos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                    EnableFlattening="False" EntitySetName="solicitud_art_details" Include="cat_licitacion, cat_licitacion.medida" EnableUpdate="True"
                    Where="it.id_solicitud == @idSolRem" OrderBy="it.cat_licitacion.descripcion">
                    <WhereParameters>
                        <asp:Parameter Name="idSolRem" Type="Int32" DefaultValue="" />
                    </WhereParameters>
                </asp:EntityDataSource>

                <asp:Button ID="btnRemision" runat="server" Text="Guardar Remisión" OnClick="btnRemision_Click" ValidationGroup="Remision" />
           
</asp:Content>
