using DLLalimentos;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAbastecimientos.Herramientas
{
    public partial class ExportarPDF : System.Web.UI.Page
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
        
            }
            
        }

        protected void btnDescargar_Click(object sender, EventArgs e)
        {
            //Consultar la solicitud
            if (!string.IsNullOrEmpty(txtFolio.Text) && !string.IsNullOrEmpty(txtFolio.Text.Trim()))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                string folio = txtFolio.Text.Trim().ToUpper();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio)).FirstOrDefault();
                if (solicitud != null)
                {
                  

                    RVSolicitud.AsyncRendering = true;
                    RVSolicitud.ProcessingMode = ProcessingMode.Remote;
                    ServerReport serverReport = RVSolicitud.ServerReport;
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
                    ReportParameter prmidProveedor = new ReportParameter("idProveedor", "-1");
                    ReportParameter prmTextoTitulo = new ReportParameter("textoTitulo", textoTitulo);
                    ReportParameter prmFirmaCreador = new ReportParameter("firmaCreador");
                    prmFirmaCreador.Values.Add(firmaCreador);
                    serverReport.ReportPath = rutaDefault;
                    RVSolicitud.ServerReport.SetParameters(new ReportParameter[] { prmidSolicitud, prmMostrarHojaDesechables, prmEsDeAbast, prmTextoCab,
                        prmTextoPie, prmTextoExtraFolio, prmNumFirm, prmTextoTitulo, prmFirmaCreador,prmidProveedor});
                    //RVSolicitud.ServerReport.DisplayName = "Solicitud_" + SinGuion(solicitud.folio);
                    string nombreArchivo = "Solicitud_" + SinGuion(solicitud.folio);

                    string mimeType;
                    string encoding;
                    string fileNameExtension;
                    string[] streams;
                    Warning[] warnings;
                    byte[] bytes = RVSolicitud.ServerReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                    HttpContext.Current.Response.Buffer = true;
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.ContentType = mimeType;
                    HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombreArchivo + "." + fileNameExtension);
                    HttpContext.Current.Response.BinaryWrite(bytes);
                    HttpContext.Current.Response.Flush();
                    HttpContext.Current.Response.End();

                }
                else
                {
                    lblError.Text = "SOLICITUD NO ENCONTRADA";
                }

            }
            else
            {
                lblError.Text = "FAVOR DE COLOCAR UN FOLIO EN EL CAMPO DE TEXTO";
            }
            //Llenar los parámetros

            //Exportar a PDF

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

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            txtFolio.Text = "";
        }
    }
}