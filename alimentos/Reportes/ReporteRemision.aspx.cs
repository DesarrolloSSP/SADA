using DLLalimentos;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Reportes
{
    public partial class ReporteRemision : System.Web.UI.Page
    {
        ServerReport serverReport;
public enum Categorias
        {
            ID_ABARROTE = 1, ID_CARNES =2, ID_DESECHABLES = 3, ID_FRUTASYVERDURAS = 4
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idRemision"] != null)
                {
                    Session["idRemisionReporte"] = Session["idRemision"];
                    Session["idRemision"] = null;
                    inicializarReportViewer();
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
            int idactual = (int)Session["idRemisionReporte"];
            //int idactual = 13;
            remision remision = ctx.remision.Find(idactual);
            rvRemision.ProcessingMode = ProcessingMode.Remote;
            serverReport = rvRemision.ServerReport;

            /*PRODUCCIÓN                                                            114*/
            //serverReport.ReportServerUrl =
            new Uri("http://10.8.3.113/reportserver");
            serverReport.ReportPath = "/Abastecimientos/Formatos/RemisionCategorizado";

            /*PRUEBAS                                                               112*/
            //serverReport.ReportServerUrl =
            //new Uri("http://10.8.3.113/reportserver");
            //serverReport.ReportPath = "/AbastecimientosLocal/RemisionCategorizado";

            ReportParameter prmId = new ReportParameter();
            prmId.Name = "idRemision";
            prmId.Values.Add(idactual.ToString());

            rvRemision.ServerReport.SetParameters(
                new ReportParameter[] { prmId });
            rvRemision.ShowExportControls = false;
            rvRemision.ServerReport.DisplayName = "Remision_";// +(remision.solicitud_proveedores.FirstOrDefault().cat_proveedores.nombre);
            Session["NombreRemision"] = "Remision_";// + (remision.solicitud_proveedores.FirstOrDefault().cat_proveedores.nombre);
            lblFolio.Text = remision.solicitud_proveedores.FirstOrDefault().solicitud_articulos.folio;
            lblStatus.Text = remision.solicitud_proveedores.FirstOrDefault().solicitud_articulos.tipoStatus.descipcion;
            lblFechaRecep.Text = remision.fecha_recepcion.Value.ToString("dd/MM/yyyy");
            lblHoraRecep.Text = remision.hora_recepcion.Value.ToString(); //remision.hora_recepcion.Value.Hours.ToString() + remision.hora_recepcion.Value.Minutes.ToString(); 
            AdministrarEstatus addor = new AdministrarEstatus();
            int rojo; int verde; int azul;
            addor.getColorDeEstatus((int)remision.solicitud_proveedores.FirstOrDefault().solicitud_articulos.status, out rojo, out verde, out azul);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            cat_personas persona = ctx.cat_personas.Where(p => p.usuario.Equals(User.Identity.Name)).FirstOrDefault();
        }
        protected void btnTodasSolicitudes_Click(object sender, EventArgs e)
        {
            if (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast))
            {
                Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx");
            }
            else
            {
                Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx");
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
        protected void btnExportarRemision_Click(object sender, EventArgs e)
        {
            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;
            string nombreRemision = (string)Session["NombreRemision"];
            byte[] bytes = rvRemision.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = mimeType;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreRemision + "." + fileNameExtension);
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
    }
}