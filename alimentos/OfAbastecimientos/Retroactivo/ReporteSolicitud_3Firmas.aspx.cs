using DLLalimentos;
using Microsoft.Reporting.WebForms;
using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAbastecimientos.Retroactivo
{
    public partial class ReporteSolicitud_3Firmas : System.Web.UI.Page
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

        ServerReport serverReport;

        //public enum Categorias
        //{
        //    ID_ABARROTE = 1, ID_CARNES = 2, ID_DESECHABLES = 3, ID_FRUTASYVERDURAS = 4
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idSolicitud"] != null)
                {
                    Session["idSolReporte"] = Session["idSolicitud"];
                    inicializarReportViewer();
                    determinarExportacion();
                    determinarBorradoDelVoBo();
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
            
            //SI ES UNA SOLICITUD CANCELADA
            if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCancelada";
                serverReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCancelada";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - CUARTEL
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_OPERATIVO_EMERGENTE)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCompleta";
                serverReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudCompletaCuartel";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                serverReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCereso";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - FUERZA CIVIL
            //Lamento esta chorrada...en cuanto tenga tiempo analizaré una forma mejor para lidiar con este requerimiento de los usuarios
            else if ((solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MODULO && (solicitud.delegacion == 70 || solicitud.delegacion == 68)) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_AGRUPAMIENTO && (solicitud.delegacion == 147 || solicitud.delegacion == 27 || solicitud.delegacion == 26)) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FUERZACIVIL) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALGATAS) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALLERIA) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FESSP) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MARITIMO) ||
                (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_PEC))
            {
                serverReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudFuerzaCivilCompleta";
            }
            //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
            else
            {
                serverReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudAbastecimientosCompleta";
            }
            ReportParameter prmId = new ReportParameter();
            prmId.Name = "folio";
            prmId.Values.Add(idactual.ToString());

            ReportParameter prmMostrarHojaDesechables = new ReportParameter();
            prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
            prmMostrarHojaDesechables.Values.Add(solicitud.seLeRetiraronDesechables == null ? "false" : solicitud.seLeRetiraronDesechables.ToString());

            RVSolicitud.ServerReport.SetParameters(
                new ReportParameter[] { prmId, prmMostrarHojaDesechables });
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

        protected void btnExportarProveedor_Click(object sender, EventArgs e)
        {
            int idSol = (int)Session["idSolReporte"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSol);
            int idProveedorSeleccionado = Convert.ToInt32(ddlExportarProveedor.SelectedValue);
            cat_proveedores proveedorSeleccionado = ctx.cat_proveedores.Find(idProveedorSeleccionado);
            if (proveedorSeleccionado != null)
            {
                ReportViewer rvPrueba = new ReportViewer();
                rvPrueba.AsyncRendering = true;
                rvPrueba.ProcessingMode = ProcessingMode.Remote;
                rvPrueba.ServerReport.ReportServerUrl = new Uri("http://10.8.3.113/reportserver");
                
                //SI LA SOLICITUD ES DE ALIMENTOS - CUARTEL
                if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_OPERATIVO_EMERGENTE)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCompleta";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudEspecificaCuartel";
                }
                //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCeresoEspecifica";
                }
                //SI LA SOLICITUD ES DE ALIMENTOS - FUERZA CIVIL
                //Lamento esta chorrada...en cuanto tenga tiempo analizaré una forma mejor para lidiar con este requerimiento de los usuarios
                else if ((solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MODULO && (solicitud.delegacion == 70 || solicitud.delegacion == 68)) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_AGRUPAMIENTO && (solicitud.delegacion == 147 || solicitud.delegacion == 27 || solicitud.delegacion == 26)) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FUERZACIVIL) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALGATAS) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALLERIA) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FESSP) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MARITIMO) ||
                    (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_PEC))
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudFuerzaCivilEspecifica";
                }
                //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
                else
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Formatos/3Firmas/SolicitudAbastecimientosEspecifica";
                }

                //Parámetro de IDSolicitud
                ReportParameter prmIdSol = new ReportParameter();
                prmIdSol.Name = "idSolicitud";
                prmIdSol.Values.Add(idSol.ToString());
                //Parámetro de IDProveedor
                ReportParameter prmIdProv = new ReportParameter();
                prmIdProv.Name = "idProveedor";
                prmIdProv.Values.Add(idProveedorSeleccionado.ToString());
                //Parámetro de IDProveedor
                ReportParameter prmNombreProv = new ReportParameter();
                prmNombreProv.Name = "NombreProveedor";
                prmNombreProv.Values.Add(proveedorSeleccionado.nombre.ToString());

                ReportParameter prmMostrarHojaDesechables = new ReportParameter();
                prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
                prmMostrarHojaDesechables.Values.Add(solicitud.seLeRetiraronDesechables == null ? "false" : solicitud.seLeRetiraronDesechables.ToString());

                rvPrueba.ServerReport.SetParameters(new ReportParameter[] { prmIdSol, prmIdProv, prmNombreProv, prmMostrarHojaDesechables });

                string mimeType;
                string encoding;
                string fileNameExtension;
                string[] streams;
                Warning[] warnings;
                string nombreSolicitud = ((string)Session["NombreSolicitud"]) + "_" + ddlExportarProveedor.SelectedItem.Text.ToUpper();
                byte[] bytes = rvPrueba.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                HttpContext.Current.Response.Buffer = true;
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ContentType = mimeType;
                HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
                HttpContext.Current.Response.BinaryWrite(bytes);
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.End();
            }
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
                bool proveedoresAsociados = solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0;
                if (proveedoresAsociados && (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast)) && ((int)solicitud.status != (int)AdministrarEstatus.Estatus.Cancelada))
                {
                    lblExportarProveedor.Visible = true;
                    ddlExportarProveedor.Visible = true;
                    btnExportarProveedor.Visible = true;
                    req_Proveedor.Visible = true;
                    //lblNoHayProveedores.Visible = false;
                    //imgBtn_asignarProveedores.Visible = false;
                    List<cat_proveedores> listaProveedores = new List<cat_proveedores>();
                    List<cat_proveedores> listaExportable = new List<cat_proveedores>();
                    foreach (solicitud_proveedores proveedorDeSolicitud in solicitud.solicitud_proveedores.ToList())
                    {
                        if (!listaProveedores.Contains(proveedorDeSolicitud.cat_proveedores))
                        {
                            listaProveedores.Add(proveedorDeSolicitud.cat_proveedores);
                        }
                    }
                    ddlExportarProveedor.DataSource = listaProveedores.ToList();
                }
                else
                {
                    lblExportarProveedor.Visible = false;
                    ddlExportarProveedor.Visible = false;
                    btnExportarProveedor.Visible = false;
                }
            }
            else
            {
                lblExportarToda.Visible = false;
                btnExportarToda.Visible = false;
                lblExportarProveedor.Visible = false;
                ddlExportarProveedor.Visible = false;
                btnExportarProveedor.Visible = false;
            }
            ddlExportarProveedor.DataBind();
        }
        protected void determinarBorradoDelVoBo()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idactual = (int)Session["idSolReporte"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            if (!string.IsNullOrEmpty(solicitud.cargoOrgVoBo) || !string.IsNullOrEmpty(solicitud.vobo))
            {
                btnBorrarVoBo.Visible = true;
                lblBorradoMensaje.Text = "Aunque la solicitud se exporte en PDF con 3 Firmas, en los registros del sistema aún se conseva el cargo y el nombre del VoBo. De clic en el botón para borrarlo";
                lblBorradoMensaje.ForeColor = Color.OrangeRed;
            }
            else
            {
                btnBorrarVoBo.Visible = false;
                lblBorradoMensaje.Text = "Sin registros del VoBo en el sistema";
                lblBorradoMensaje.ForeColor = Color.ForestGreen;
            }
        }
        protected void btnBorrarVoBo_Click(object sender, EventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idactual = (int)Session["idSolReporte"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            //solicitud.vobo = "";
            //solicitud.cargoOrgVoBo = "";
            solicitud.vobo = null;
            solicitud.cargoOrgVoBo = null;
            ctx.SaveChanges();

            btnBorrarVoBo.Visible = false;
            lblBorradoMensaje.Text = "Sin registros del VoBo en el sistema";
            lblBorradoMensaje.ForeColor = Color.ForestGreen;
        }
    }
}