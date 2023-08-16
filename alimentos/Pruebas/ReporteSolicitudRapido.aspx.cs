using DLLalimentos;
using Microsoft.Reporting.WebForms;
using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace alimentos.Pruebas
{
    public partial class ReporteSolicitudRapido : System.Web.UI.Page
    {
        private static int ID_TIPO_DESTINO_CERESO = 7;
        private static int ID_TIPO_OPERATIVO_EMERGENTE = 23;

        private static int ID_TIPODESTINO_MARITIMO = 4;
        private static int ID_TIPODESTINO_MODULO = 13;
        private static int ID_TIPODESTINO_CABALLERIA = 2;
        private static int ID_TIPODESTINO_AGRUPAMIENTO = 1;
        private static int ID_TIPODESTINO_CABALGATAS = 6;
        private static int ID_TIPODESTINO_FESSP = 12;
        private static int ID_TIPODESTINO_FUERZACIVIL = 22;
        private static int ID_TIPODESTINO_PEC = 17;

        private static int ID_TIPODESTINO_INTERMUNICIPAL = 26;

        private static int ID_TIPODESTINO_CEIS = 27;

        private static int ID_DESTINO_SUBLOGISTICA = 25;

        ServerReport serverReport;

        public enum Categorias
        {
            ID_ABARROTE = 1, ID_CARNES = 2, ID_DESECHABLES = 3, ID_FRUTASYVERDURAS = 4
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idSolicitud"] != null)
                {
                    Session["idSolReporte"] = Session["idSolicitud"];
                    inicializarReportViewer();
                    determinarExportacion();
                }
                else
                {
                    Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx");
                }
            }
        }
        protected void inicializarReportViewer()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idactual = (int)Session["idSolicitud"];
            //int idactual = 13;
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            RVSolicitud.AsyncRendering = true;
            RVSolicitud.ProcessingMode = ProcessingMode.Remote;
            serverReport = RVSolicitud.ServerReport;

            serverReport.ReportServerUrl =
                new Uri("http://10.8.3.113/reportserver");

            //PARA PRUEBAS
            serverReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCompletaPrueba";

            ReportParameter prmId = new ReportParameter();
            prmId.Name = "folio";
            prmId.Values.Add(idactual.ToString());

            ReportParameter prmMostrarHojaDesechables = new ReportParameter();
            prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
            prmMostrarHojaDesechables.Values.Add(solicitud.seLeRetiraronDesechables == null ? "false" : solicitud.seLeRetiraronDesechables.ToString());

            if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CEIS)
            {
                ReportParameter prmCargoOrgCreador = new ReportParameter();
                prmCargoOrgCreador.Name = "CargoOrganizacionalCreador";
                ReportParameter prmNombreCreador = new ReportParameter();
                prmNombreCreador.Name = "NombreCreador";
                cat_personas usuarioCreador = ctx.cat_personas.Where(u => u.usuario.Equals(solicitud.userName)).FirstOrDefault();
                if (usuarioCreador != null)
                {
                    prmCargoOrgCreador.Values.Add(usuarioCreador.CargoOrganizacional);
                    prmNombreCreador.Values.Add(usuarioCreador.NombrePersona);
                }
                else
                {
                    prmCargoOrgCreador.Values.Add("S/R");
                    prmNombreCreador.Values.Add("S/R");
                }
                RVSolicitud.ServerReport.SetParameters(new ReportParameter[] { prmId, prmCargoOrgCreador, prmNombreCreador, prmMostrarHojaDesechables });
            }
            else
            {
                RVSolicitud.ServerReport.SetParameters(new ReportParameter[] { prmId, prmMostrarHojaDesechables });
            }
            RVSolicitud.ShowExportControls = false;
            RVSolicitud.ServerReport.DisplayName = "Solicitud_" + SinGuion(solicitud.folio);
            //RVSolicitud.ServerReport.Refresh();
            Session["NombreSolicitud"] = "Solicitud_" + SinGuion(solicitud.folio);
            Session["idSolReporte"] = idactual;
            Session["idSolicitud"] = null;
            lblFolio.Text = solicitud.folio;
            lblStatus.Text = solicitud.tipoStatus.descipcion;
            AdministrarEstatus addor = new AdministrarEstatus();
            int rojo; int verde; int azul;
            addor.getColorDeEstatus((int)solicitud.status, out rojo, out verde, out azul);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            //puedeExportarse = addor.PuedeExportarse((int)solicitud.status);
            cat_personas persona = ctx.cat_personas.Where(p => p.usuario.Equals(User.Identity.Name)).FirstOrDefault();
            Session["cargoPersona"] = persona != null ? persona.CargoPersona : "";

        }
        

        private static string SinGuion(string input)
        {
            if (input.Split('/')[1].Equals(null))
            {
                return input.Split('/')[0] + input.Split('/')[1];
            }
            else
            {
                return input.Split('/')[0] + input.Split('/')[1];
            }

        }
        public void DesabilitarFormatosMenos(ReportViewer ReportViewerID, string strFormato)
        {
            FieldInfo info;
            foreach (RenderingExtension extension in ReportViewerID.ServerReport.ListRenderingExtensions())
            {
                if (extension.Name != strFormato)
                {
                    info = extension.GetType().GetField("m_isVisible", BindingFlags.Instance | BindingFlags.NonPublic);
                    info.SetValue(extension, false);
                }
            }
        }

        protected void btnExportar_Click(object sender, EventArgs e)
        {
            int idSol = (int)Session["idSolReporte"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSol);
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Exportado_A_PDF, solicitud, User.Identity.Name, null);

            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;
            string nombreSolicitud = (string)Session["NombreSolicitud"];
            byte[] bytes = RVSolicitud.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = mimeType;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }

        private void determinarExportacion()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idactual = (int)Session["idSolReporte"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            AdministrarEstatus addor = new AdministrarEstatus();
            string cargo = Session["cargoPersona"] != null ? (string)Session["cargoPersona"] : "";
            bool puedeExportarse = addor.PuedeExportarse((int)solicitud.status, (solicitud.delegaciones.cat_almacen != null), cargo);
            if (puedeExportarse)
            {
                lblExportarToda.Visible = true;
                btnExportarToda.Visible = true;
                
            }
            else
            {
                lblExportarToda.Visible = false;
                btnExportarToda.Visible = false;
              
            }
        }
        
    }
}