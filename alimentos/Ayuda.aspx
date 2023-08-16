<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ayuda.aspx.cs" Inherits="alimentos.Ayuda" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <h3>Sección de ayuda del sistema. Para acceder de un clic en el encabezado de cada sección para abrirlo como cerrarlo.</h3>
    <ajaxToolkit:Accordion
        ID="Secciones_Ayuda"
        SelectedIndex="-1"
        runat="Server"
        HeaderCssClass="accordionHeader"
        HeaderSelectedCssClass="accordionHeaderSelected"
        ContentCssClass="accordionContent"
        AutoSize="None"
        FadeTransitions="true"
        TransitionDuration="250"
        FramesPerSecond="40"
        RequireOpenedPane="false"
        SuppressHeaderPostbacks="true">
        <Panes>
            <ajaxToolkit:AccordionPane
                ID="acordPane_Manual_Capturista"
                HeaderCssClass="accordionHeader"
                HeaderSelectedCssClass="accordionHeaderSelected"
                ContentCssClass="accordionContent"
                runat="server"
                >
                <Header>Manual General del Sistema</Header>
                <Content>
                    <asp:Button ID="btnManualCapturista" runat="server" OnClick="descargarManual" Text="Descargar Manual" />
                    <br />
                    <iframe src="Reportes/Manual_SADA_Capturista.pdf" style="width: 80%; height:600px">
                        <p>Tu navegador no soporta 'iframes', favor de abrir el programa en otro navegador o utilizar el botón de descarga</p>
                    </iframe>
                </Content>
            </ajaxToolkit:AccordionPane>
            <ajaxToolkit:AccordionPane
                ID="acordPane_Manual_Revisor"
                HeaderCssClass="accordionHeader"
                HeaderSelectedCssClass="accordionHeaderSelected"
                ContentCssClass="accordionContent"
                runat="server">
                <Header>Manual General del Sistema</Header>
                <Content>
                    <asp:Button ID="btnManualRevisor" runat="server" OnClick="descargarManual" Text="Descargar Manual" />
                    <br />
                    <iframe src="Reportes/Manual_SADA_RevisorSolicitudes.pdf" style="width: 80%;height:600px">
                        <p>Tu navegador no soporta 'iframes', favor de abrir el programa en otro navegador o utilizar el botón de descarga</p>
                    </iframe>
                </Content>
            </ajaxToolkit:AccordionPane>
            <ajaxToolkit:AccordionPane
                ID="acordPane_Manual_CrearSolicitud"
                HeaderCssClass="accordionHeader"
                HeaderSelectedCssClass="accordionHeaderSelected"
                ContentCssClass="accordionContent"
                runat="server">
                <Header>Manual - Creación de nueva solicitud</Header>
                <Content>
                    <asp:Button ID="btnManualCreacion" runat="server" OnClick="btnManualCreacion_Click" Text="Descargar Manual" />
                    <br />
                    <iframe src="Reportes/Manual_SADA_v2_8_LlenadoSolicitud.pdf" style="width: 80%;height:600px">
                        <p>Tu navegador no soporta 'iframes', favor de abrir la página en otro navegador o utilizar el botón de descarga</p>
                    </iframe>
                </Content>
            </ajaxToolkit:AccordionPane>
            <ajaxToolkit:AccordionPane
                ID="acordPane_Estatus"
                HeaderCssClass="accordionHeader"
                HeaderSelectedCssClass="accordionHeaderSelected"
                ContentCssClass="accordionContent"
                runat="server">
                <Header>Estatus</Header>
                <Content>
                    <asp:Image ID="imgEstatus" runat="server" ToolTip="Estatus de la Solicitud" AlternateText="Estatus de la Solicitud" />
                </Content>
            </ajaxToolkit:AccordionPane>
        </Panes>
    </ajaxToolkit:Accordion>





    <%--EJEMPLO  
      <ajaxToolkit:Accordion
    ID="Accordion1"
    runat="Server"
    SelectedIndex="0"
    HeaderCssClass="accordionHeader"
    HeaderSelectedCssClass="accordionHeaderSelected"
    ContentCssClass="accordionContent"
    AutoSize="None"
    FadeTransitions="true"
    TransitionDuration="250"
    FramesPerSecond="40"
    RequireOpenedPane="false"
    SuppressHeaderPostbacks="true">
        <Panes>
            <ajaxToolkit:AccordionPane
            ID="AccordionPane2"
            HeaderCssClass="accordionHeader"
            HeaderSelectedCssClass="accordionHeaderSelected"
            ContentCssClass="accordionContent"
            runat="server">
            <Header> HOLA </Header>
            <Content> <iframe src="Reportes/Manual_SADA_v1.6_Capturista.pdf" >
  <p>Your browser does not support iframes.</p>
</iframe> </Content>
        </ajaxToolkit:AccordionPane> 
            <ajaxToolkit:AccordionPane 
            ID="AccordionPane3"
            HeaderCssClass="accordionHeader"
            HeaderSelectedCssClass="accordionHeaderSelected"
            ContentCssClass="accordionContent"
            runat="server">
            <Header> . . . </Header>
            <Content> . . . </Content>
        </ajaxToolkit:AccordionPane> 
        </Panes>        
    <HeaderTemplate>...</HeaderTemplate>
    <ContentTemplate>...</ContentTemplate>
</ajaxToolkit:Accordion>--%>
</asp:Content>
