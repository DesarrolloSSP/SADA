using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using Microsoft.Reporting.WebForms;

namespace alimentos.Reportes
{
    public partial class ReporteSolicitudExtraordinaria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DeterminarPermiso();
                btnExportarToda.Visible = false;
                btnExportarToda.Enabled = false;
            }
        }

        protected void DeterminarPermiso()
        {
            if (!User.IsInRole("Administrador del Sistema") && !User.IsInRole("Administrador Abastecimientos"))
            {
                Response.Redirect("~/Default.aspx");
            }
        }
        protected void btnBuscarFolio_Click(object sender, EventArgs e)
        {
            string folio = txtFolio.Text;
            if (!string.IsNullOrEmpty(folio))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio)).FirstOrDefault();
                if (solicitud != null)
                {
                    //ACTUALIZAR EL REPORT VIEWER
                    ProcesarReportViewer(solicitud.id, solicitud.folio, solicitud.seLeRetiraronDesechables);
                    btnExportarToda.Visible = true;
                    btnExportarToda.Enabled = true;
                }
            }
        }
        protected void ProcesarReportViewer(int idSolicitud, string folio, bool? seLeRetDes)
        {
            RVSolicitud.AsyncRendering = false;
            RVSolicitud.ProcessingMode = ProcessingMode.Remote;
            ServerReport serverReport = RVSolicitud.ServerReport;
            serverReport.ReportServerUrl = new Uri("http://10.8.3.113/reportserver");
            serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta_Extra_2020";
            ReportParameter prmId = new ReportParameter();
            prmId.Name = "folio";
            prmId.Values.Add(idSolicitud.ToString());
            ReportParameter prmMostrarHojaDesechables = new ReportParameter();
            prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
            prmMostrarHojaDesechables.Values.Add(seLeRetDes == null ? "false" : seLeRetDes.ToString());
            RVSolicitud.ServerReport.SetParameters(new ReportParameter[] { prmId, prmMostrarHojaDesechables });
            RVSolicitud.ShowExportControls = false;
            RVSolicitud.ServerReport.DisplayName = "Solicitud_" + SinGuion(folio);
            RVSolicitud.ServerReport.Refresh();
        }
        private static string SinGuion(string input)
        {
            if (input.Split('/')[1].Equals(null))
                return input.Split('/')[0] + input.Split('/')[1];
            else
                return input.Split('/')[0] + input.Split('/')[1];
        }
        protected void btnExportar_Click(object sender, EventArgs e)
        {
            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;
            string nombreSolicitud = RVSolicitud.ServerReport.DisplayName;
            byte[] bytes = RVSolicitud.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = mimeType;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
    }
}