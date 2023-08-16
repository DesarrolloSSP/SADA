using DLLalimentos;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Reportes
{
    public partial class ReporteSolicitud : System.Web.UI.Page
    {
        private static int ID_TIPO_DESTINO_CERESO = 7;
        private static int ID_TIPO_DESTINO_CIEPA = 28;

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

        //id	tipo
        //28	DIRECCIÓN DE EJECUCIÓN DE MEDIDAS SANCIONADORAS
        //private static int ID_TIPODESTINO_CIEPA = 28;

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
                    InicializarReportViewer(-1);
                    determinarExportacion();
                    Session["idSolicitud"] = null;         
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }
        protected override void Render(HtmlTextWriter output)
        {
            //Obtenido de https://social.msdn.microsoft.com/Forums/en-US/95672f99-a480-4cae-a583-50422a596f94/how-does-gettotalpages-work-?forum=vsreportcontrols
            base.Render(output);
            Session["numPagsTotales"] = RVSolicitud.ServerReport.GetTotalPages();
        }
        protected void InicializarReportViewer(int idProveedor)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idactual = (int)Session["idSolReporte"];
            //int idactual = 13;
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            RVSolicitud.AsyncRendering = true;
            RVSolicitud.ProcessingMode = ProcessingMode.Remote;
            serverReport = RVSolicitud.ServerReport;

            serverReport.ReportServerUrl =
                new Uri("http://10.8.3.199/reportserver");


            //Inicialización de parámetros
            string textoCabecera = "";
            string textoPie = "";
            string textoExtraFolio = "";
            string textoTitulo = "SOLICITUD DE ARTÍCULOS CONSUMIBLES";
            string firmaCreador = "";
            int numeroFirmantes = 2;
            //bool mostrarHojaDesechables = true;
            bool esDeAbastecimientos = false;
            //string rutaDefault = "/Abastecimientos/Solicitud";
            string rutaDefault = "/Abastecimientos/Solicitud";
            //SI ES UNA SOLICITUD CANCELADA
            if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                rutaDefault = "/Abastecimientos/SolicitudCancelada";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO)
            {
                textoCabecera = $"DIRECCIÓN GENERAL DE PREVENCIÓN Y REINSERCIÓN SOCIAL\nDELEGACION ADMINISTRATIVA\nOFICINA DE RECURSOS MATERIALES";
                textoPie = "Nicolás Bravo #34, Zona Centro, C.P. 91000, Xalapa, Veracruz\nTel.: (228) 8189072 - 8188656 / ext. 3807\nwww.veracruz.gob.mx/seguridad";
                numeroFirmantes = 2;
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
                textoCabecera = $"\nOFICINA DE ABASTECIMIENTO - FUERZA CIVIL";
                textoPie = $"Carretera Federal Xalapa-Veracruz Km. 11.5\nEl Lencero, Mpio. De Emiliano Zapata, Ver.\nC.P. 91634 tel 01 (228) 8 20 08 88\nfuerzacivil.ver@gmail.com";
                numeroFirmantes = 4;
            }
            //Verificar que sea de Penalito Playa Linda...las creará abastecimientos, pero debe tener el mismo formato que las de ceresos y eso a partir del folio 076/0037....es neta x_x (02/06/15)
            //076/0014....chingadamadre, por qué no se ponen serios. (08/07/2015)
            else if (solicitud.delegacion == 76)
            {
                string[] folioPPLAnterior = "076/0014".Split('/');
                string consecutivoAnterior = folioPPLAnterior[1];
                int consecAnterior = int.Parse(consecutivoAnterior);

                string[] folioPPLActual = solicitud.folio.Split('/');
                string consecutivoActual = folioPPLActual[1];
                int consecActual = int.Parse(consecutivoActual);

                if (consecActual > consecAnterior)
                {
                    textoCabecera = $"DIRECCIÓN GENERAL DE PREVENCIÓN Y REINSERCIÓN SOCIAL\nDELEGACION ADMINISTRATIVA\nOFICINA DE RECURSOS MATERIALES";
                    textoPie = "Nicolás Bravo #34, Zona Centro, C.P. 91000, Xalapa, Veracruz\nTel.: (228) 8189072 - 8188656 / ext. 3807\nwww.veracruz.gob.mx/seguridad";
                    numeroFirmantes = 2;
                }
                else
                {
                    textoCabecera = $"DELEGACION ADMINISTRATIVA\nSUBDELEGACIÓN DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                    textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                    numeroFirmantes = 3;
                    esDeAbastecimientos = true;
                }
            }
            //SI LA SOLICITUD ES DE LA C.E.I.S. 04/06/2015
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CEIS)
            {
                textoCabecera = $"\nCENTRO DE ESTUDIOS E INVESTIGACIÓN EN SEGURIDAD";
                textoPie = "Carretera Federal Xalapa-Veracruz Km. 11.5\nEl Lencero, Mpio. De Emiliano Zapata, Ver.\nC.P. 91634";
                numeroFirmantes = 3;
                //Buscar al usuario creador
                cat_personas usuarioCreador = ctx.cat_personas.Where(u => u.usuario.Equals(solicitud.userName)).FirstOrDefault();
                if (usuarioCreador != null)
                {
                    firmaCreador = $"{usuarioCreador.CargoOrganizacional}|{usuarioCreador.NombrePersona}";
                }
            }
            ////SI LA SOLICITUD ES DE LA SUBSECRETARÍA DE LOGÍSTICA 26/02/2016
            else if (solicitud.delegaciones.iddelegacion == ID_DESTINO_SUBLOGISTICA)
            {
                string[] folioPPLAnterior = "025/0061".Split('/');
                string consecutivoAnterior = folioPPLAnterior[1];
                int consecAnterior = int.Parse(consecutivoAnterior);

                string[] folioPPLActual = solicitud.folio.Split('/');
                string consecutivoActual = folioPPLActual[1];
                int consecActual = int.Parse(consecutivoActual);

                if (consecActual > consecAnterior)
                {
                    textoCabecera = $"\nSUBSECRETARÍA DE LOGÍSTICA";
                    textoPie = "Subsecretaría de Logística\nC.P. 91000 Xalapa, Veracruz.";
                    numeroFirmantes = 3;
                }
                else
                {
                    textoCabecera = $"DELEGACION ADMINISTRATIVA\nSUBDELEGACIÓN DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                    textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                    numeroFirmantes = 3;
                    esDeAbastecimientos = true;
                }
            }
            //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
            else
            {
                textoCabecera = $"DELEGACION ADMINISTRATIVA\nSUBDELEGACIÓN DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                numeroFirmantes = 3;
                esDeAbastecimientos = true;
            }
            var catsSol = solicitud.solicitud_art_details.Select(d => d.cat_licitacion.tipo_cat).OrderBy(c => c.tipocategoria).GroupBy(d => d.idtipocategoria, (k, c) => new
            {
                id = k,
                categoria = c.Select(cat => cat.tipocategoria)
            }).ToList();
            if (catsSol.Where(c => c.id == (int)AdminConstantes.TipoCategoria.ID_AGUA).Select(c => c.id).FirstOrDefault() > 0)
                textoExtraFolio += "A";
            if (catsSol.Where(c => c.id == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).Select(c => c.id).FirstOrDefault() > 0)
                textoExtraFolio += "T";


            ReportParameter prmidSolicitud = new ReportParameter("idSolicitud", solicitud.id.ToString());
            ReportParameter prmMostrarHojaDesechables = new ReportParameter();
            prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
            prmMostrarHojaDesechables.Values.Add(solicitud.seLeRetiraronDesechables == null ? "false" : solicitud.seLeRetiraronDesechables.ToString());
            ReportParameter prmEsDeAbast = new ReportParameter("esDeAbastecimientos", esDeAbastecimientos.ToString());
            ReportParameter prmTextoCab = new ReportParameter("textoCabecera", textoCabecera);
            ReportParameter prmTextoPie = new ReportParameter("textoPie", textoPie);
            ReportParameter prmTextoExtraFolio = new ReportParameter("textoExtraFolio", textoExtraFolio);
            ReportParameter prmNumFirm = new ReportParameter("numeroFirmantes", numeroFirmantes.ToString());
            ReportParameter prmidProveedor = new ReportParameter("idProveedor", idProveedor.ToString());
            ReportParameter prmTextoTitulo = new ReportParameter("textoTitulo", textoTitulo);
            ReportParameter prmFirmaCreador = new ReportParameter("firmaCreador");
            prmFirmaCreador.Values.Add(firmaCreador);
            serverReport.ReportPath = rutaDefault;
            RVSolicitud.ServerReport.SetParameters(new ReportParameter[] { prmidSolicitud, prmMostrarHojaDesechables, prmEsDeAbast, prmTextoCab,
            prmTextoPie, prmTextoExtraFolio, prmNumFirm, prmTextoTitulo, prmFirmaCreador,prmidProveedor});

            RVSolicitud.ShowExportControls = false;
            RVSolicitud.ServerReport.DisplayName = "Solicitud_" + SinGuion(solicitud.folio);
            //RVSolicitud.ServerReport.Refresh();
            Session["NombreSolicitud"] = "Solicitud_" + SinGuion(solicitud.folio);
            Session["idSolReporte"] = idactual;
            //Session["idSolicitud"] = null;
            lblFolio.Text = solicitud.folio;
            lblStatus.Text = solicitud.tipoStatus.descipcion;
            AdministrarEstatus addor = new AdministrarEstatus();
            int rojo; int verde; int azul;
            addor.getColorDeEstatus((int)solicitud.status, out rojo, out verde, out azul);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            //puedeExportarse = addor.PuedeExportarse((int)solicitud.status);
            cat_personas persona = ctx.cat_personas.Where(p => p.usuario.Equals(User.Identity.Name)).FirstOrDefault();
            Session["cargoPersona"] = persona != null ? persona.CargoPersona : "";


            int num = serverReport.GetTotalPages();
            num = RVSolicitud.LocalReport.GetTotalPages();
        }

        protected void inicializarReportViewer_ANTERIOR()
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
            //serverReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCancelada";

            //SI ES UNA SOLICITUD CANCELADA
            if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCancelada";
                serverReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCancelada";
            }
            else if ((solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO || solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CIEPA) &&
                solicitud.idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                serverReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudPlatillos";
            }
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CIEPA)
            {
                serverReport.ReportPath = "/Abastecimientos/OfAlimentosCIEPA/SolicitudCIEPACompleta";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - CUARTEL
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_OPERATIVO_EMERGENTE)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCompleta";
                //serverReport.ReportPath = "/Abastecimientos/OfAlimentosCuartel/SolicitudCompleta";
                //Para el 19/06/17 - Solicitado
                serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta";
            }
            //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO)
            {
                //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                serverReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCereso";
            }
            //SI LA SOLICITUD ES DE ARENALES, SE IMPRIMIRÁ POR PARTE DE LA OFICINA DE ABASTECIMIENTOS DE TORRE //05/09/16
            else if (solicitud.delegacion == 25)
            {
                serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta";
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
                serverReport.ReportPath = "/Abastecimientos/OfFuerzaCivilAbast/SolicitudFuerzaCivilCompleta";
            }
            //SI LA SOLICITUD ES DE LA INTERMUNICIPAL (AUNQUE LA REALICE ABASTECIMIENTOS A ESTE MOMENTO) 26/05/15
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_INTERMUNICIPAL && solicitud.delegacion != 238)
            {
                serverReport.ReportPath = "/Abastecimientos/Intermunicipal/SolicitudIntermunicipalCompleta";
            }
            //Verificar que sea de Penalito Playa Linda...las creará abastecimientos, pero debe tener el mismo formato que las de ceresos y eso a partir del folio 076/0037....es neta x_x (02/06/15)
            //076/0014....chingadamadre, por qué no se ponen serios. (08/07/2015)
            else if (solicitud.delegacion == 76)
            {
                string[] folioPPLAnterior = "076/0014".Split('/');
                string consecutivoAnterior = folioPPLAnterior[1];
                int consecAnterior = int.Parse(consecutivoAnterior);

                string[] folioPPLActual = solicitud.folio.Split('/');
                string consecutivoActual = folioPPLActual[1];
                int consecActual = int.Parse(consecutivoActual);

                if (consecActual > consecAnterior)
                {
                    serverReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCereso";
                }
                else
                {
                    serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta";
                }
            }
            //SI LA SOLICITUD ES DE LA C.E.I.S. 04/06/2015
            else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CEIS)
            {
                serverReport.ReportPath = "/Abastecimientos/OfAlimentosCEIS/SolicitudCEISCompleta";
            }
            ////SI LA SOLICITUD ES DE LA SUBSECRETARÍA DE LOGÍSTICA 26/02/2016
            else if (solicitud.delegaciones.iddelegacion == ID_DESTINO_SUBLOGISTICA)
            {
                string[] folioPPLAnterior = "025/0061".Split('/');
                string consecutivoAnterior = folioPPLAnterior[1];
                int consecAnterior = int.Parse(consecutivoAnterior);

                string[] folioPPLActual = solicitud.folio.Split('/');
                string consecutivoActual = folioPPLActual[1];
                int consecActual = int.Parse(consecutivoActual);

                if (consecActual > consecAnterior)
                {
                    //Nuevo formato
                    serverReport.ReportPath = "/Abastecimientos/OfSubLogistica/SolicitudLogisticaCompleta";
                }
                else
                {
                    //Conservar el anterior
                    serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta";
                }
            }
            //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
            else
            {
                serverReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosCompleta";
            }

            #region RutasAnteriores
            /*PARA PRUEBAS DE ABASTECIMIENTOS - NO BORRAR                           112*/
            //if (solicitud.delegaciones.id_tipo_delegacion == TIPO_DESTINO_CERESO)
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCereso";
            //}
            //else if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCompletaCancelada";
            //}
            //else
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCompleta";
            //}



            ///*EL MERO MERO - PARA ALIMENTOS - NO BORRAR                             114*/
            //if (solicitud.delegaciones.id_tipo_delegacion == TIPO_DESTINO_CERESO)
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
            //}
            //else if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/Abastecimientos/SolicitudCompletaCancelada";
            //}
            //else
            //{
            //    serverReport.ReportServerUrl =
            //    new Uri("http://10.8.3.113/reportserver");
            //    serverReport.ReportPath = "/Abastecimientos/SolicitudCompleta";
            //}

            ///*PARA PRUEBAS DE ABASTECIMIENTOS - NO BORRAR                           112*/
            ////if (solicitud.delegaciones.id_tipo_delegacion == TIPO_DESTINO_CERESO)
            ////{
            ////    serverReport.ReportServerUrl =
            ////    new Uri("http://10.8.3.113/reportserver");
            ////    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCereso";
            ////}
            ////else if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
            ////{
            ////    serverReport.ReportServerUrl =
            ////    new Uri("http://10.8.3.113/reportserver");
            ////    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCompletaCancelada";
            ////}
            ////else
            ////{
            ////    serverReport.ReportServerUrl =
            ////    new Uri("http://10.8.3.113/reportserver");
            ////    serverReport.ReportPath = "/AbastecimientosLocal/SolicitudCompleta";
            ////}


            /*PARA F#&%/# CONSULTORES*/
            //serverReport.ReportServerUrl =
            //   new Uri("http://10.8.3.113/reportserver");
            //serverReport.ReportPath = "/AbastecimientosConsultores/Principal";
            #endregion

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


            int num = serverReport.GetTotalPages();
            num = RVSolicitud.LocalReport.GetTotalPages();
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
            var parametros = RVSolicitud.ServerReport.GetParameters().ToList();
            ReportParameter[] paramss = new ReportParameter[parametros.Count];
            for (int i = 0; i < parametros.Count; i++)
            {
                if (parametros[i].Name.Equals("idProveedor"))
                    paramss[i] = new ReportParameter(parametros[i].Name, (-1).ToString());
                else
                    paramss[i] = new ReportParameter(parametros[i].Name, parametros[i].Values[0]);
            }
            RVSolicitud.ServerReport.SetParameters(paramss);
            byte[] bytes = RVSolicitud.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = mimeType;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.Close();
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
                rvPrueba.AsyncRendering = false;
                rvPrueba.ProcessingMode = ProcessingMode.Remote;
                rvPrueba.ServerReport.ReportServerUrl =
                new Uri("http://10.8.3.199/reportserver");
                //Inicialización de parámetros
                string textoCabecera = "";
                string textoPie = "";
                string textoExtraFolio = "";
                string textoTitulo = "SOLICITUD DE ARTÍCULOS CONSUMIBLES";
                string firmaCreador = "";
                int numeroFirmantes = 2;
                //int? idProveedor = null;
                //bool mostrarHojaDesechables = true;
                bool esDeAbastecimientos = false;
                string rutaDefault = "/Abastecimientos/Solicitud";
                //SI ES UNA SOLICITUD CANCELADA
                if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
                {
                    rutaDefault = "/Abastecimientos/SolicitudCancelada";
                }
                //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO)
                {
                    textoCabecera = $"DIRECCIÓN GENERAL DE PREVENCIÓN Y REINSERCIÓN SOCIAL\nDELEGACION ADMINISTRATIVA\nOFICINA DE RECURSOS MATERIALES";
                    textoPie = "Nicolás Bravo #34, Zona Centro, C.P. 91000, Xalapa, Veracruz\nTel.: (228) 8189072 - 8188656 / ext. 3807\nwww.veracruz.gob.mx/seguridad";
                    numeroFirmantes = 2;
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
                    textoCabecera = $"\nOFICINA DE ABASTECIMIENTO - FUERZA CIVIL";
                    textoPie = $"Carretera Federal Xalapa-Veracruz Km. 11.5\nEl Lencero, Mpio. De Emiliano Zapata, Ver.\nC.P. 91634 tel 01 (228) 8 20 08 88\nfuerzacivil.ver@gmail.com";
                    numeroFirmantes = 4;
                }
                //Verificar que sea de Penalito Playa Linda...las creará abastecimientos, pero debe tener el mismo formato que las de ceresos y eso a partir del folio 076/0037....es neta x_x (02/06/15)
                //076/0014....chingadamadre, por qué no se ponen serios. (08/07/2015)
                else if (solicitud.delegacion == 76)
                {
                    string[] folioPPLAnterior = "076/0014".Split('/');
                    string consecutivoAnterior = folioPPLAnterior[1];
                    int consecAnterior = int.Parse(consecutivoAnterior);

                    string[] folioPPLActual = solicitud.folio.Split('/');
                    string consecutivoActual = folioPPLActual[1];
                    int consecActual = int.Parse(consecutivoActual);

                    if (consecActual > consecAnterior)
                    {
                        textoCabecera = $"DIRECCIÓN GENERAL DE PREVENCIÓN Y REINSERCIÓN SOCIAL\nDELEGACION ADMINISTRATIVA\nOFICINA DE RECURSOS MATERIALES";
                        textoPie = "Nicolás Bravo #34, Zona Centro, C.P. 91000, Xalapa, Veracruz\nTel.: (228) 8189072 - 8188656 / ext. 3807\nwww.veracruz.gob.mx/seguridad";
                        numeroFirmantes = 2;
                    }
                    else
                    {
                        textoCabecera = $"DELEGACION ADMINISTRATIVA\nSUBDELEGACIÓN DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                        textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                        numeroFirmantes = 3;
                        esDeAbastecimientos = true;
                    }
                }
                //SI LA SOLICITUD ES DE LA C.E.I.S. 04/06/2015
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CEIS)
                {
                    textoCabecera = $"\nCENTRO DE ESTUDIOS E INVESTIGACIÓN EN SEGURIDAD";
                    textoPie = "Carretera Federal Xalapa-Veracruz Km. 11.5\nEl Lencero, Mpio. De Emiliano Zapata, Ver.\nC.P. 91634";
                    numeroFirmantes = 3;
                    //Buscar al usuario creador
                    cat_personas usuarioCreador = ctx.cat_personas.Where(u => u.usuario.Equals(solicitud.userName)).FirstOrDefault();
                    if (usuarioCreador != null)
                    {
                        firmaCreador = $"{usuarioCreador.CargoOrganizacional}|{usuarioCreador.NombrePersona}";
                    }
                }
                ////SI LA SOLICITUD ES DE LA SUBSECRETARÍA DE LOGÍSTICA 26/02/2016
                else if (solicitud.delegaciones.iddelegacion == ID_DESTINO_SUBLOGISTICA)
                {
                    string[] folioPPLAnterior = "025/0061".Split('/');
                    string consecutivoAnterior = folioPPLAnterior[1];
                    int consecAnterior = int.Parse(consecutivoAnterior);

                    string[] folioPPLActual = solicitud.folio.Split('/');
                    string consecutivoActual = folioPPLActual[1];
                    int consecActual = int.Parse(consecutivoActual);

                    if (consecActual > consecAnterior)
                    {
                        textoCabecera = $"\nSUBSECRETARÍA DE LOGÍSTICA";
                        textoPie = "Subsecretaría de Logística\nC.P. 91000 Xalapa, Veracruz.";
                        numeroFirmantes = 3;
                    }
                    else
                    {
                        textoCabecera = $"DELEGACION ADMINISTRATIVA\nDEPARTAMENTO DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                        textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                        numeroFirmantes = 3;
                        esDeAbastecimientos = true;
                    }
                }
                //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
                else
                {
                    textoCabecera = $"DELEGACION ADMINISTRATIVA\nDEPARTAMENTO DE RECURSOS MATERIALES\nSECCIÓN DE ABASTECIMIENTO";
                    textoPie = "Leandro Valle s/n. esq. Ignacio Zaragoza,  Col. Centro\nC.P. 91000 Xalapa, Veracruz.\nConmutador (228) 141 38 00 /ext. 3115";
                    numeroFirmantes = 3;
                    esDeAbastecimientos = true;
                }
                var catsSol = solicitud.solicitud_art_details.Select(d => d.cat_licitacion.tipo_cat).OrderBy(c => c.tipocategoria).GroupBy(d => d.idtipocategoria, (k, c) => new
                {
                    id = k,
                    categoria = c.Select(cat => cat.tipocategoria)
                }).ToList();
                if (catsSol.Where(c => c.id == (int)AdminConstantes.TipoCategoria.ID_AGUA).Select(c => c.id).FirstOrDefault() > 0)
                    textoExtraFolio += "A";
                if (catsSol.Where(c => c.id == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).Select(c => c.id).FirstOrDefault() > 0)
                    textoExtraFolio += "T";


                ReportParameter prmidSolicitud = new ReportParameter("idSolicitud", solicitud.id.ToString());
                ReportParameter prmMostrarHojaDesechables = new ReportParameter();
                prmMostrarHojaDesechables.Name = "mostrarHojaDesechables";
                prmMostrarHojaDesechables.Values.Add(solicitud.seLeRetiraronDesechables == null ? "false" : solicitud.seLeRetiraronDesechables.ToString());
                ReportParameter prmEsDeAbast = new ReportParameter("esDeAbastecimientos", esDeAbastecimientos.ToString());
                ReportParameter prmTextoCab = new ReportParameter("textoCabecera", textoCabecera);
                ReportParameter prmTextoPie = new ReportParameter("textoPie", textoPie);
                ReportParameter prmTextoExtraFolio = new ReportParameter("textoExtraFolio", textoExtraFolio);
                ReportParameter prmNumFirm = new ReportParameter("numeroFirmantes", numeroFirmantes.ToString());
                ReportParameter prmidProveedor = new ReportParameter("idProveedor", idProveedorSeleccionado.ToString());
                ReportParameter prmTextoTitulo = new ReportParameter("textoTitulo", textoTitulo);
                ReportParameter prmFirmaCreador = new ReportParameter("firmaCreador");
                prmFirmaCreador.Values.Add(firmaCreador);
                rvPrueba.ServerReport.ReportPath = rutaDefault;
                rvPrueba.ServerReport.SetParameters(new ReportParameter[] { prmidSolicitud, prmMostrarHojaDesechables, prmEsDeAbast, prmTextoCab,
                    prmTextoPie, prmTextoExtraFolio, prmNumFirm, prmTextoTitulo, prmFirmaCreador,prmidProveedor});

                string mimeType;
                string encoding;
                string fileNameExtension;
                string[] streams;
                Warning[] warnings;
                string nombreSolicitud = ((string)Session["NombreSolicitud"]) + "_" + ddlExportarProveedor.SelectedItem.Text.ToUpper();
                nombreSolicitud = Regex.Replace(nombreSolicitud, @"(\s|,)+", "_");
                byte[] bytes = rvPrueba.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                HttpContext.Current.Response.Buffer = true;
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ContentType = mimeType;
                HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
                HttpContext.Current.Response.BinaryWrite(bytes);
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.Close();
                HttpContext.Current.Response.End();
            }
        }
        protected void btnExportarProveedor_Click_ANTERIOR(object sender, EventArgs e)
        {
            int idSol = (int)Session["idSolReporte"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSol);
            int idProveedorSeleccionado = Convert.ToInt32(ddlExportarProveedor.SelectedValue);
            cat_proveedores proveedorSeleccionado = ctx.cat_proveedores.Find(idProveedorSeleccionado);
            if (proveedorSeleccionado != null)
            {
                ReportViewer rvPrueba = new ReportViewer();
                //rvPrueba.AsyncRendering = true;
                rvPrueba.AsyncRendering = false;
                rvPrueba.ProcessingMode = ProcessingMode.Remote;
                rvPrueba.ServerReport.ReportServerUrl = new Uri("http://10.8.3.113/reportserver");

                //PARA PRUEBAS
                //rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCancelada";

                //SI ES UNA SOLICITUD CANCELADA
                if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Cancelada)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCancelada";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Formatos/SolicitudCancelada";
                }
                else if ((solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO || solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CIEPA) &&
               solicitud.idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudPlatillos";
                }
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CIEPA)
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosCIEPA/SolicitudCIEPAEspecifica";
                }
                //SI LA SOLICITUD ES DE ALIMENTOS - CUARTEL
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_OPERATIVO_EMERGENTE)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCompleta";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosCuartel/SolicitudEspecifica";
                }
                //SI LA SOLICITUD ES DE ALIMENTOS - DGPRS o de Tortillería Penalito Playa Linda
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPO_DESTINO_CERESO || solicitud.delegacion == 279)
                {
                    //serverReport.ReportPath = "/Abastecimientos/SolicitudCereso";
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCeresoEspecifica";
                }
                //SI LA SOLICITUD ES DE ARENALES, SE IMPRIMIRÁ POR PARTE DE LA OFICINA DE ABASTECIMIENTOS DE TORRE //05/09/16
                else if (solicitud.delegacion == 25)
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosEspecifica";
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
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfFuerzaCivilAbast/SolicitudFuerzaCivilEspecifica";
                }
                //SI LA SOLICITUD ES DE LA INTERMUNICIPAL (AUNQUE LA REALICE ABASTECIMIENTOS A ESTE MOMENTO) 26/05/15
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_INTERMUNICIPAL && solicitud.delegacion != 238)
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/Intermunicipal/SolicitudIntermunicipalEspecifica";
                }
                //Verificar que sea de Penalito Playa Linda...las creará abastecimientos, pero debe tener el mismo formato que las de ceresos y eso a partir del folio 076/0037....es neta x_x (02/06/15)
                else if (solicitud.delegacion == 76)
                {
                    string[] folioPPLAnterior = "076/0037".Split('/');
                    string consecutivoAnterior = folioPPLAnterior[1];
                    int consecAnterior = int.Parse(consecutivoAnterior);

                    string[] folioPPLActual = solicitud.folio.Split('/');
                    string consecutivoActual = folioPPLActual[1];
                    int consecActual = int.Parse(consecutivoActual);

                    if (consecActual > consecAnterior)
                    {
                        rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosDGPRS/SolicitudCeresoEspecifica";
                    }
                    else
                    {
                        rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosEspecifica";
                    }
                }
                //SI LA SOLICITUD ES DE LA C.E.I.S. 04/06/2015
                else if (solicitud.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CEIS)
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAlimentosCEIS/SolicitudCEISEspecifica";
                }
                //SI LA SOLICITUD ES DE LA SUBSECRETARÍA DE LOGÍSTICA 26/02/2016
                else if (solicitud.delegaciones.iddelegacion == ID_DESTINO_SUBLOGISTICA)
                {
                    string[] folioPPLAnterior = "025/0061".Split('/');
                    string consecutivoAnterior = folioPPLAnterior[1];
                    int consecAnterior = int.Parse(consecutivoAnterior);

                    string[] folioPPLActual = solicitud.folio.Split('/');
                    string consecutivoActual = folioPPLActual[1];
                    int consecActual = int.Parse(consecutivoActual);

                    if (consecActual > consecAnterior)
                    {
                        //Nuevo formato
                        rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfSubLogistica/SolicitudLogisticaEspecifica";
                    }
                    else
                    {
                        //Conservar el anterior
                        rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosEspecifica";
                    }
                }
                //SI LA SOLICITUD ES DE ABASTECIMIENTOS - TORRE CENTRAL (POR ELIMINACIÓN LAS SOLICITUD QUE NO HAYAN ENTRADO A ALGÚN FILTRO)
                else
                {
                    rvPrueba.ServerReport.ReportPath = "/Abastecimientos/OfAbastecimientos/SolicitudAbastecimientosEspecifica";
                }

                //rvPrueba.ServerReport.ReportPath = "/Abastecimientos/SolicitudEspecifica";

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
                    rvPrueba.ServerReport.SetParameters(new ReportParameter[] { prmIdSol, prmIdProv, prmNombreProv, prmCargoOrgCreador, prmNombreCreador, prmMostrarHojaDesechables });
                }
                else
                {
                    rvPrueba.ServerReport.SetParameters(new ReportParameter[] { prmIdSol, prmIdProv, prmNombreProv, prmMostrarHojaDesechables });
                }

                string mimeType;
                string encoding;
                string fileNameExtension;
                string[] streams;
                Warning[] warnings;
                string nombreSolicitud = ((string)Session["NombreSolicitud"]) + "_" + ddlExportarProveedor.SelectedItem.Text.ToUpper();
                nombreSolicitud = Regex.Replace(nombreSolicitud, @"(\s|,)+", "_");
                byte[] bytes = rvPrueba.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                //int num = rvPrueba.ServerReport.GetTotalPages();
                //num = rvPrueba.LocalReport.GetTotalPages();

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
                if ((proveedoresAsociados && (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast)) && ((int)solicitud.status != (int)AdministrarEstatus.Estatus.Cancelada))
                    && (solicitud.idAcuerdo != (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS))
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
                    //if ((int)solicitud.status == (int)AdministrarEstatus.Estatus.Revisada && (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast)))
                    //{
                    //    lblNoHayProveedores.Visible = true;
                    //    imgBtn_asignarProveedores.Visible = true;
                    //}
                    //else
                    //{
                    //    lblNoHayProveedores.Visible = false;
                    //    imgBtn_asignarProveedores.Visible = false;
                    //}
                }
            }
            else
            {
                lblExportarToda.Visible = false;
                btnExportarToda.Visible = false;
                lblExportarProveedor.Visible = false;
                ddlExportarProveedor.Visible = false;
                btnExportarProveedor.Visible = false;
                //lblNoHayProveedores.Visible = false;
                //imgBtn_asignarProveedores.Visible = false;
            }
            ddlExportarProveedor.DataBind();
        }

        protected void imgBtn_asignarProveedores_Click(object sender, ImageClickEventArgs e)
        {
            int idactual = (int)Session["idSolReporte"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idactual);
            asignacionProveedores_inicizalizar(solicitud);
            mpe_AsigProv.Show();
        }
        protected void btn_AsigProv_Cancelar_Click(object sender, EventArgs e)
        {
            mpe_AsigProv.Hide();
        }
        protected void btn_AsigProv_Guardar_Click(object sender, EventArgs e)
        {
            asignacionProveedores_guardar();
            mpe_AsigProv.Hide();
            determinarExportacion();
        }
        private void asignacionProveedores_inicizalizar(solicitud_articulos solicitud)
        {
            lbl_AsigProv_NombreDestino.Text = solicitud.delegaciones.tipo_delegacion.tipo.ToUpper() + " | <b>" + solicitud.delegaciones.delegacion.ToUpper() + "</b> | FOLIO:<b>" + solicitud.folio + "</b>";
            if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
            {
                var proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).FirstOrDefault();
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !(proveedor_categoria != null);
                ddl_AsigProv_Proveedor1.Visible = (proveedor_categoria != null);
                ddl_AsigProv_Proveedor1.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !(proveedor_categoria != null);
                ddl_AsigProv_Proveedor2.Visible = (proveedor_categoria != null);
                ddl_AsigProv_Proveedor2.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !(proveedor_categoria != null);
                ddl_AsigProv_Proveedor3.Visible = (proveedor_categoria != null);
                ddl_AsigProv_Proveedor3.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !(proveedor_categoria != null);
                ddl_AsigProv_Proveedor4.Visible = (proveedor_categoria != null);
                ddl_AsigProv_Proveedor4.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
            }
            else
            {
                var ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList();
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !(ListaArticulos != null);
                ddl_AsigProv_Proveedor1.Visible = (ListaArticulos != null);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !(ListaArticulos != null);
                ddl_AsigProv_Proveedor2.Visible = (ListaArticulos != null);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !(ListaArticulos != null);
                ddl_AsigProv_Proveedor3.Visible = (ListaArticulos != null);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !(ListaArticulos != null);
                ddl_AsigProv_Proveedor4.Visible = (ListaArticulos != null);
            }
        }

        private solicitud_articulos asignacionProveedores_guardar()
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            int idSolicitud = (int)Session["idSolReporte"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            foreach (solicitud_proveedores p in solicitud.solicitud_proveedores.ToList())
            {
                ctx.solicitud_proveedores.Remove(p);
                ctx.SaveChanges();
            }
            solicitud_proveedores proveedor_catAlim;
            if (!ddl_AsigProv_Proveedor1.SelectedValue.Equals("0"))
            {
                proveedor_catAlim = new solicitud_proveedores();
                proveedor_catAlim.idSolicitud = idSolicitud;
                proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_ABARROTE;
                proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor1.SelectedValue);
                proveedor_catAlim.fechaRegistro = DateTime.Now;
                ctx.solicitud_proveedores.Add(proveedor_catAlim);
                ctx.SaveChanges();
            }
            if (!ddl_AsigProv_Proveedor2.SelectedValue.Equals("0"))
            {
                proveedor_catAlim = new solicitud_proveedores();
                proveedor_catAlim.idSolicitud = idSolicitud;
                proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_CARNES;
                proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor2.SelectedValue);
                proveedor_catAlim.fechaRegistro = DateTime.Now;
                ctx.solicitud_proveedores.Add(proveedor_catAlim);
                ctx.SaveChanges();
            }
            if (!ddl_AsigProv_Proveedor3.SelectedValue.Equals("0"))
            {
                proveedor_catAlim = new solicitud_proveedores();
                proveedor_catAlim.idSolicitud = idSolicitud;
                proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS;
                proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor3.SelectedValue);
                proveedor_catAlim.fechaRegistro = DateTime.Now;
                ctx.solicitud_proveedores.Add(proveedor_catAlim);
                ctx.SaveChanges();
            }
            if (!ddl_AsigProv_Proveedor4.SelectedValue.Equals("0"))
            {
                proveedor_catAlim = new solicitud_proveedores();
                proveedor_catAlim.idSolicitud = idSolicitud;
                proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES;
                proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor4.SelectedValue);
                proveedor_catAlim.fechaRegistro = DateTime.Now;
                ctx.solicitud_proveedores.Add(proveedor_catAlim);
                ctx.SaveChanges();
            }
            return solicitud;
        }

        protected void ddlExportarProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idProveedorSeleccionado = Convert.ToInt32(ddlExportarProveedor.SelectedValue);
            InicializarReportViewer(idProveedorSeleccionado == 0 ? -1 : idProveedorSeleccionado);
            //alimentacionEntities ctx = new alimentacionEntities();
            //int idactual = (int)Session["idSolReporte"];
            //int idProveedorSeleccionado = Convert.ToInt32(ddlExportarProveedor.SelectedValue);
            //string categorias = "";
            //if (ddlExportarProveedor.SelectedIndex != 0)
            //{
            //    List<solicitud_proveedores> ListaproveedorSolicitud = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idactual && sp.idProveedor == idProveedorSeleccionado).ToList();
            //    foreach (solicitud_proveedores sp in ListaproveedorSolicitud)
            //    {
            //        switch ((int)sp.idCategoriaArticulo)
            //        {
            //            case (int)Categorias.ID_ABARROTE: categorias += " ABARROTES |"; break;
            //            case (int)Categorias.ID_CARNES: categorias += " CARNES |"; break;
            //            case (int)Categorias.ID_DESECHABLES: categorias += " DESECHABLES |"; break;
            //            case (int)Categorias.ID_FRUTASYVERDURAS: categorias += " FRUTAS Y VERDURAS |"; break;
            //            default: break;
            //        }
            //    }
            //    lbl_categoriasXproveedor.Text = "<b>" + categorias.Substring(0,categorias.Length-2) + "</b>";
            //}
            //else 
            //{
            //    lbl_categoriasXproveedor.Text = "";
            //}

        }

        //protected void RVSolicitud_DataBinding(object sender, EventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}

        //protected void RVSolicitud_Load(object sender, EventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}

        //protected void RVSolicitud_SubmittingParameterValues(object sender, ReportParametersEventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}

        //protected void RVSolicitud_PreRender(object sender, EventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}

        //protected void RVSolicitud_Init(object sender, EventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}

        //protected void RVSolicitud_ReportRefresh(object sender, System.ComponentModel.CancelEventArgs e)
        //{
        //    int nPages = RVSolicitud.ServerReport.GetTotalPages();
        //    nPages = RVSolicitud.LocalReport.GetTotalPages();
        //}
        public void prueba(string nombre)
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
            string nombreSolicitud = (string)Session["NombreSolicitud"] + nombre;
            var parametros = RVSolicitud.ServerReport.GetParameters().ToList();
            ReportParameter[] paramss = new ReportParameter[parametros.Count];
            for (int i = 0; i < parametros.Count; i++)
            {
                if (parametros[i].Name.Equals("idProveedor"))
                    paramss[i] = new ReportParameter(parametros[i].Name, (-1).ToString());
                else
                    paramss[i] = new ReportParameter(parametros[i].Name, parametros[i].Values[0]);
            }
            RVSolicitud.ServerReport.SetParameters(paramss);
            byte[] bytes = RVSolicitud.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = mimeType;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreSolicitud + "." + fileNameExtension);
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.Close();
            HttpContext.Current.Response.End();
            Server.Transfer("ReporteSolicitud.aspx", true);
        }
    }
}

