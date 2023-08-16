<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminGuardias.aspx.cs" Inherits="alimentos.Administracion.Guardias" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updGuardias" runat="server">
        <ContentTemplate>

            <ajaxToolkit:ModalPopupExtender ID="mpe_msj" runat="server" PopupControlID="pnl_msj" OkControlID="btn_Ok" TargetControlID="btn_dummy" BackgroundCssClass="modalBackground">
                <Animations>
            <OnShowing>
                <FadeIn Duration=".8" Fps="20" />
            </OnShowing>
            <OnShown>
                <FadeIn Duration="1.2" Fps="20" />
            </OnShown>
            <OnHiding>
                <FadeOut Duration=".8" Fps="20" />
            </OnHiding>
            <OnHidden>
                <FadeOut Duration=".8" Fps="20" />
            </OnHidden>
                </Animations>
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnl_msj" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                <asp:Label ID="lbl_msj" runat="server"></asp:Label>
                <hr />
                <asp:Button ID="btn_Ok" runat="server" Text="Ok" />
            </asp:Panel>
            <asp:Button ID="btn_dummy" runat="server" Style="display: none" />



            <table style="width: 100%;">
                <tr>
                    <td colspan="2">
                        <fieldset>
                            <legend>Fecha</legend>
                            <asp:Label ID="lblFechaGuardia" runat="server" Text="Fecha:"></asp:Label>
                            <asp:TextBox ID="txtFechaGuardia" runat="server" Width="200px" OnTextChanged="txtFechaGuardia_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="calExtFechaGuardia" runat="server" TargetControlID="txtFechaGuardia" PopupButtonID="txtFechaGuardia">
                            </ajaxToolkit:CalendarExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="txtbxWM_FechaGuardia" runat="server" WatermarkText="Ingresar una fecha..."
                                TargetControlID="txtFechaGuardia" WatermarkCssClass="marcaAgua">
                            </ajaxToolkit:TextBoxWatermarkExtender>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <fieldset id="fs_CreacionNuevaGuardia" runat="server">
                            <legend>Crear nueva guardia</legend>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblPersona" runat="server" Text="Persona"></asp:Label>
                                        <asp:DropDownList ID="ddlPersonas" runat="server" DataSourceID="edsPersonas" DataTextField="NombrePersona" DataValueField="idpersona" OnSelectedIndexChanged="ddlPersonas_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:EntityDataSource ID="edsPersonas" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="cat_personas" Where="it.CargoPersona='Capturista de Solicitudes'">
                                        </asp:EntityDataSource>
                                    </td>
                                    <td>
                                        <asp:CheckBox ID="chbxHorario" runat="server" Text="Delimitar Tiempo" AutoPostBack="true" OnCheckedChanged="chbxHorario_CheckedChanged" ToolTip="Limita el tiempo en que podrá validar sus propias solicitudes en ese día" />
                                    </td>
                                    <td>
                                        <div id="divParteHorario" runat="server">
                                            <asp:Label ID="lblHoraInicio" runat="server" Text="Hora Inicio:"></asp:Label><br />

                                            <%--<cc1:TimeSelector runat="server" ID="HoraInicio" SelectedTimeFormat="TwentyFour"></cc1:TimeSelector>--%>
                                            <asp:DropDownList ID="ddlHoraInicio_Hora" runat="server" Width="50px">
                                            </asp:DropDownList>:<asp:DropDownList ID="ddlHoraInicio_Minuto" runat="server" Width="50px"></asp:DropDownList>
                                            <hr />
                                            <br />
                                            <asp:Label ID="lblHoraFinal" runat="server" Text="Hora Final:"></asp:Label><br />
                                            <asp:DropDownList ID="ddlHoraFinal_Hora" runat="server" Width="50px"></asp:DropDownList>:<asp:DropDownList ID="ddlHoraFinal_Minuto" runat="server" Width="50px"></asp:DropDownList>
                                            <%--<cc1:TimeSelector runat="server" ID="HoraFinal" SelectedTimeFormat="TwentyFour"></cc1:TimeSelector>--%>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <%--<asp:CheckBox ID="chbxPuedeCrearTodas" runat="server" Text="Puede Crear Todas" />--%>
                                    </td>
                                    <td>
                                        <%--<asp:CheckBox ID="chbxPuedeCrearOperativos" runat="server" Text="Puede Crear Operativos" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Button ID="btnAgregar" runat="server" Text="Crear" OnClick="btnAgregar_Click" /></td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td>
                        <fieldset id="fs_GuardiasDelDia" runat="server">
                            <legend>Guardias del día</legend>
                            <asp:EntityDataSource ID="edsGuardias" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities"
                                EnableFlattening="False" EntitySetName="guardias" Include="cat_personas" EnableDelete="True">
                            </asp:EntityDataSource>
                            <h2 id="msj_GV" runat="server">No hay registros</h2>
                            <asp:GridView ID="gv_PersonasGuardia" runat="server" AutoGenerateColumns="False" DataKeyNames="id" DataSourceID="edsGuardias"
                                CellPadding="4" RowStyle-CssClass="ClassRenglonResultados" BorderStyle="None" CssClass="ClassRenglon"
                                OnRowCommand="gv_PersonasGuardia_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Persona">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl1" runat="server" Text='<%# Bind("cat_personas.NombrePersona") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cargo">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl2" runat="server" Text='<%# Bind("cat_personas.cargoPersona") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="fechaGuardia" HeaderText="Fecha de la Guardia" SortExpression="fechaGuardia" DataFormatString="{0:d}" />
                                    <asp:CheckBoxField DataField="considerarHoras" HeaderText="Limitar Tiempo" SortExpression="considerarHoras" />
                                    <asp:BoundField DataField="horaInicial" HeaderText="Hora Inicial" SortExpression="horaInicial" />
                                    <asp:BoundField DataField="horaFinal" HeaderText="Hora Final" SortExpression="horaFinal" />
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="EliminarFila" Text="Eliminar" ToolTip="Eliminar Guardia Seleccionada" ImageUrl="~/Images/Iconos/Eliminar.png" CommandArgument='<%# Container.DataItemIndex %>'></asp:ImageButton>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="ClassPunteado" />
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="ClassRenglonResultados" />
                            </asp:GridView>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <%--<fieldset>
                            <legend>Guardias de la Semana</legend>
                            //PARA DESPUÉS
                        </fieldset>--%>
                    </td>
                </tr>
            </table>


        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
