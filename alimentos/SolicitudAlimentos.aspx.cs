using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using DLLalimentos;
namespace alimentos
{
    public partial class SolicitudAlimentos : System.Web.UI.Page
    {
        public enum Accion { Edicion, Clonacion }
        public enum TipoSolicitud { Solicitud_Normal = 1, Complemento_Incompleta = 2, Complemento_Operativo = 3, Complemento_Evento = 4, Reposicion = 5 }
        public static int numColEditElim = 11;
        private int idTipoDestino_Operativo = 11;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
        }
        protected void inicializarDefault()
        {
            Session["ImporteTotal"] = 0.0;
            Session["idDelegacion"] = null;
            Session["idUltimaSolicitud"] = null;
            Session["idArticuloRepetido"] = null;
            Session["idProveedorSolicitud"] = null;
            DDLTiposEntidadCocina.DataSource = tiposDeDestinosPorPersona();
            DDLTiposEntidadCocina.DataBind();
            DDLTiposEntidadCocina.Items.Insert(0, new ListItem("-SELECCIONE-", "0"));
            DDLTiposEntidadCocina.ClearSelection();
            Session["ProdActivo"] = true;
            if (Session["idSolicitud"] != null)
            {
                Session["idSolicitudAModificar"] = Session["idSolicitud"];
                Session["idSolicitud"] = null;
                if (Session["Accion_Solicitud"] != null)
                {
                    Accion accion = (Accion)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case Accion.Edicion:
                            solicitudEditar();
                            break;
                        case Accion.Clonacion:
                            solicitudClonar();
                            break;
                        default:
                            break;
                    }
                }
                //btnFinalizar.Enabled = true;
            }
            else
            {
                Session["idSolicitudAModificar"] = null;
                EntityDataSource edsLicitacionConceptos = (EntityDataSource)fvAgregarArticulo.FindControl("edsLicitacion");
                edsLicitacionConceptos.WhereParameters.RemoveAt(0);
                btnFinalizar.Visible = false;
                btnFinalizar.Enabled = false;
                btnGuardarEditado.Visible = false;
                btnGuardarEditado.Enabled = false;
            }
            //ImageButton btnActualizarTabla = fvAgregarArticulo.FindControl("imgbtnActualizarTabla") as ImageButton;
            //btnActualizarTabla.Visible = false;
            //Label lblRecalcular = fvAgregarArticulo.FindControl("lblRecReg") as Label;
            //lblRecalcular.Visible = false;
            //fvAgregarArticulo.DataBind();
            //lblRecalcular.DataBind();
            btnAddOperativo.Visible = false;
        }
        private List<tipo_delegacion> tiposDeDestinosPorPersona()
        {
            AdministrarPersonas admon = new AdministrarPersonas();
            alimentacionEntities ctx = new alimentacionEntities();
            List<tipo_delegacion> tiposDestinos = new List<tipo_delegacion>();
            cat_personas usuario = ctx.cat_personas.Where(u => u.usuario == User.Identity.Name).FirstOrDefault();
            if (usuario != null)
            {
                if (admon.estaEnGuardia(DateTime.Now, usuario.idpersona))
                {
                    tiposDestinos = ctx.tipo_delegacion.ToList();
                }
                else
                {
                    List<delegaciones> listaDelegs = admon.getListaDelegsActivasXPersona(usuario.idpersona);
                    foreach (delegaciones deleg in listaDelegs)
                        if (!tiposDestinos.Contains(deleg.tipo_delegacion))
                            tiposDestinos.Add(deleg.tipo_delegacion);
                }
            }
            else
            {
                tiposDestinos = ctx.tipo_delegacion.ToList();
            }
            return tiposDestinos;
        }
        protected void solicitudEditar()
        {
            int idSolicitudAModificar = (int)Session["idSolicitudAModificar"];
            solicitudLlenar(idSolicitudAModificar, "EDICIÓN DE LA SOLICITUD");
            actualizarCantidades();
        }
        protected void solicitudLlenar(int idSolicitud, string mensaje)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
            int idDelegacion = solicitud.delegacion != null ? (int)solicitud.delegacion : 0;
            delegaciones delegacion = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).FirstOrDefault();
            tipo_delegacion tipoDel = delegacion.tipo_delegacion;

            ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).ToList();
            ddlDelegaciones.DataBind();
            ddlDelegaciones.SelectedValue = ddlDelegaciones.Items.FindByText(delegacion.delegacion).Value;
            ddlDelegaciones.Enabled = false;
            DDLTiposEntidadCocina.SelectedIndex = DDLTiposEntidadCocina.Items.IndexOf(DDLTiposEntidadCocina.Items.FindByValue(tipoDel.id.ToString()));
            DDLTiposEntidadCocina.Enabled = false;

            txtMensaje.Text = mensaje;
            txtFolio.Text = solicitud.folio;
            txtFecha.Text = solicitud.fechaCreacion == null ? DateTime.Now.ToString() : solicitud.fechaCreacion.ToString();
            //txtFechaGuardado.Text = solicitud.fechaGuardado == null ? DateTime.Now.ToString() : solicitud.fechaGuardado.ToString();
            txtNoElementos.Text = (solicitud.no_elementos != null ? (int)solicitud.no_elementos : delegacion.elementos != null ? (int)delegacion.elementos : 0).ToString();
            txtComplementoElem.Text = (solicitud.elementos_comp != null ? (int)solicitud.elementos_comp : 0).ToString();

            txtBoxObservPedido.Text = solicitud.observaciones;
            //ddlTipoPedido.SelectedValue = solicitud.tipo_pedido != null ? solicitud.tipo_pedido.ToString() : ((int)TipoSolicitud.Solicitud_Normal).ToString();
            if (solicitud.tipo_pedido == null)
            {
                ddlTipoPedido.SelectedValue = ((int)TipoSolicitud.Solicitud_Normal).ToString();
            }
            else
            {
                if (Session["Accion_Solicitud"] != null)
                {
                    Accion accion = (Accion)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case Accion.Edicion:
                            ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();
                            break;
                        case Accion.Clonacion:
                            ddlTipoPedido.SelectedValue = ((int)TipoSolicitud.Solicitud_Normal).ToString();
                            break;
                        default:
                            break;
                    }
                }
            }
            //ddlTipoPedido.SelectedIndex = 0;
            txtLugar.Text = solicitud.lugar;
            txtDiaInicio.Text = solicitud.fechaInicioPeriodo != null ? solicitud.fechaInicioPeriodo.Value.ToShortDateString() : "";
            txtDiaFin.Text = solicitud.fechaFinPeriodo != null ? solicitud.fechaFinPeriodo.Value.ToShortDateString() : "";
            txtDiaSurtir.Text = solicitud.dia_surtir != null ? solicitud.dia_surtir.Value.ToShortDateString() : "";
            txtDomicilio.Text = string.IsNullOrEmpty(solicitud.domicilio_surtir) ? delegacion.direccion : solicitud.domicilio_surtir;

            #region Primeros cambios a la sección de firmas
            //EL MERO MERO
            //persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.RESPONSABLE);
            //txtSolicita.Text = persona != null ? persona.NombrePersona : "";
            //txtPuestoSolicita.Text=persona!=null? persona.CargoOrganizacional:"";
            //persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA);
            //txtValida.Text = persona != null ? persona.NombrePersona : "";
            //txtPuestoValida.Text = persona!=null? persona.CargoOrganizacional : "";
            //persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA);
            //txtAutoriza.Text = persona != null ? persona.NombrePersona : "";
            //txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional : "";
            #endregion
            #region Segundos Cambios a la sección de firmas
            //cat_personas persona = null;
            //if (string.IsNullOrEmpty(solicitud.solicita))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.RESPONSABLE);
            //    txtSolicita.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
            //    txtPuestoSolicita.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            //}
            //else
            //{
            //    txtSolicita.Text = solicitud.solicita.ToUpper();
            //    txtPuestoSolicita.Text = solicitud.cargoOrgSolicita.ToUpper();
            //}
            //if (string.IsNullOrEmpty(solicitud.reviso))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA);
            //    txtValida.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
            //    txtPuestoValida.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            //}
            //else
            //{
            //    txtValida.Text = solicitud.reviso.ToUpper();
            //    txtPuestoValida.Text = solicitud.cargoOrgRevisa.ToUpper();
            //}
            //if (string.IsNullOrEmpty(solicitud.autorizo))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA);
            //    txtAutoriza.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
            //    txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            //}
            //else
            //{
            //    txtAutoriza.Text = solicitud.autorizo.ToUpper();
            //    txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza.ToUpper();
            //}

            //bool esOperativo = (DDLTiposEntidadCocina.SelectedItem.Text.Equals("OPERATIVO"));
            //celdaAutoriza.Visible = !esOperativo;
            //celdaRevisa.Visible = !esOperativo;
            //celdaAutorizaTxt.Visible = !esOperativo;
            //celdaRevisaTxt.Visible = !esOperativo;
            #endregion

            /*Terceros (y espero que últimos) cambios a la sección de firmas*/
            cat_personas persona = null;
            if (string.IsNullOrEmpty(solicitud.solicita))
            {
                persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                if (persona != null)
                {
                    txtSolicita.Text = persona.NombrePersona.ToUpper();
                    txtPuestoSolicita.Text = persona.CargoOrganizacional.ToUpper();
                }
                else
                {
                    txtSolicita.Text = "";
                    txtPuestoSolicita.Text = "";
                }
                celdaSolicita.Visible = (persona != null);
                celdaSolicitaTxt.Visible = (persona != null);
            }
            else
            {
                txtSolicita.Text = solicitud.solicita.ToUpper();
                txtPuestoSolicita.Text = solicitud.cargoOrgSolicita.ToUpper();
                celdaSolicita.Visible = true;
                celdaSolicitaTxt.Visible = true;
            }
            if (string.IsNullOrEmpty(solicitud.reviso))
            {
                persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                if (persona != null)
                {
                    txtValida.Text = persona.NombrePersona.ToUpper();
                    txtPuestoValida.Text = persona.CargoOrganizacional.ToUpper();
                }
                else
                {
                    txtValida.Text = "";
                    txtPuestoValida.Text = "";
                }
                celdaRevisa.Visible = (persona != null);
                celdaRevisaTxt.Visible = (persona != null);
            }
            else
            {
                txtValida.Text = solicitud.reviso.ToUpper();
                txtPuestoValida.Text = solicitud.cargoOrgRevisa.ToUpper();
                celdaRevisa.Visible = true;
                celdaRevisaTxt.Visible = true;
            }
            if (string.IsNullOrEmpty(solicitud.autorizo))
            {
                persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                txtAutoriza.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
                txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            }
            else
            {
                txtAutoriza.Text = solicitud.autorizo.ToUpper();
                txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza.ToUpper();
            }
            hfId.Value = solicitud.id.ToString();
            btnFinalizar.Visible = true;
            btnFinalizar.Enabled = true;
            btnGuardarEditado.Visible = true;
            btnGuardarEditado.Enabled = true;
            fvAgregarArticulo.DataBind();
        }


        //protected string solicitudCrearNuevoFolio(solicitud_articulos solicitudBase)
        protected solicitud_articulos solicitudAComplementar(int idSolicitud)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitudActual = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitudActual != null)
                {
                    List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(x => x.delegacion == solicitudActual.delegacion).ToList();
                    solicitud_articulos SolAComplementar = listaSolicitudes.ElementAt(listaSolicitudes.Count - 2);
                    return SolAComplementar;
                }
                return null;
            }
            catch
            {
                return null;
            }

            //string folioAnterior;
            //string[] partesFolio = folio.Split('/');
            //string consec = "";
            //int consecutivo = int.Parse(partesFolio[1]);
            //consecutivo--;
            //if (consecutivo < 10)
            //{
            //    consec = Convert.ToString("000" + consecutivo);
            //}
            //else if (consecutivo >= 10 & consecutivo < 100)
            //{
            //    consec = Convert.ToString("00" + consecutivo);
            //}
            //else if (consecutivo >= 100 & consecutivo < 1000)
            //{
            //    consec = Convert.ToString("0" + consecutivo);
            //}
            //else if (consecutivo >= 1000 & consecutivo < 10000)
            //{
            //    consec = Convert.ToString(consecutivo);
            //}
            //folioAnterior = partesFolio[0] + "/" + consec + "/" + partesFolio[2];
            //return folioAnterior;
        }
        //protected string solicitudCrearNuevoFolio(int idDestino)
        //{
        //    string folio = "";
        //    string inicioFolio = "";
        //    string medioFolio = "";
        //    string finFolio = "";
        //    if (idDestino < 10)
        //        inicioFolio = Convert.ToString("00" + idDestino);
        //    else if (idDestino >= 10 && idDestino < 100)
        //        inicioFolio = Convert.ToString("0" + idDestino);
        //    else if (idDestino >= 100 && idDestino < 1000)
        //        inicioFolio = Convert.ToString(idDestino);
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == idDestino).AsEnumerable().LastOrDefault();
        //    if (ultimaSolicitud != null)
        //    {
        //        if (ultimaSolicitud.enuso == false)
        //        {
        //            string[] primerSegmentado = ultimaSolicitud.folio.Split('-');
        //            string[] words = primerSegmentado[0].Split('/');
        //            int numero = Convert.ToInt32(words[1]);
        //            int counstruir = 0;
        //            counstruir = numero + 1;
        //            if (counstruir < 10)
        //            {
        //                medioFolio = Convert.ToString("000" + counstruir);
        //            }
        //            else if (counstruir >= 10 & counstruir < 100)
        //            {
        //                medioFolio = Convert.ToString("00" + counstruir);
        //            }
        //            else if (counstruir >= 100 & counstruir < 1000)
        //            {
        //                medioFolio = Convert.ToString("0" + counstruir);
        //            }
        //            else if (counstruir >= 1000 & counstruir < 10000)
        //            {
        //                medioFolio = Convert.ToString(counstruir);
        //            }
        //        }
        //    }
        //    else
        //        medioFolio = "0001";
        //    DateTime fecha = DateTime.Now;
        //    string[] fechaString = fecha.ToString().Split('/');
        //    string mes = fechaString[1];
        //    finFolio = mes + fecha.Year.ToString().Substring(2);
        //    folio = inicioFolio + "/" + medioFolio + "/" + finFolio;
        //    return folio;
        //}
        protected string solicitudCrearNuevoFolio(int idDestino)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<solicitud_articulos> listaSolicitudesOrdenadas = ctx.solicitud_articulos.Where(s => s.delegacion == idDestino).OrderBy(s => s.id).ToList();
            int consecutivo = 0;
            string nuevoFolio = "";
            foreach (solicitud_articulos solicitud in listaSolicitudesOrdenadas)
            {
                string folio = solicitud.folio;
                string[] primerSegmentado = folio.Split('-'); //Para dividir el folio en primer lugar por la '-D', en caso de que no la tenga, no pasa nada
                string[] segundoSegmentado = primerSegmentado[0].Split('/'); //Para dividir el folio restante entre el divisorio del idDestino/Consecutivo
                int consecutivoActual = Convert.ToInt32(segundoSegmentado[1]);
                if (consecutivoActual > consecutivo)
                    consecutivo = consecutivoActual;
                else
                {
                    if (folio.IndexOf("-D") >= 0)        //Si es un fragmentado,no hacer nada y continuar
                    {

                    }
                }
            }
            consecutivo++;
            string inicioFolio = "";
            if (idDestino < 10)
                inicioFolio = Convert.ToString("00" + idDestino);
            else if (idDestino >= 10 && idDestino < 100)
                inicioFolio = Convert.ToString("0" + idDestino);
            else if (idDestino >= 100)
                inicioFolio = Convert.ToString(idDestino);

            string consecFolio = "";
            if (consecutivo < 10)
            {
                consecFolio = Convert.ToString("000" + consecutivo);
            }
            else if (consecutivo >= 10 & consecutivo < 100)
            {
                consecFolio = Convert.ToString("00" + consecutivo);
            }
            else if (consecutivo >= 100 & consecutivo < 1000)
            {
                consecFolio = Convert.ToString("0" + consecutivo);
            }
            else if (consecutivo >= 1000)
            {
                consecFolio = Convert.ToString(consecutivo);
            }

            nuevoFolio = inicioFolio + "/" + consecFolio;
            return nuevoFolio;
        }
        protected solicitud_articulos solicitudCopiar(solicitud_articulos solicitudBase)
        {
            solicitud_articulos nuevaSolicitud = new solicitud_articulos();
            //nuevaSolicitud.folio = solicitudCrearNuevoFolio((int)solicitudBase.delegacion);
            if (Session["Accion_Solicitud"] != null)
            {
                AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                if (accion == AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion)
                { nuevaSolicitud.folio = solicitudBase.folio + "-R"; }
                else
                    nuevaSolicitud.folio = solicitudCrearNuevoFolio((int)solicitudBase.delegacion);
            }
            else
            {
                nuevaSolicitud.folio = solicitudCrearNuevoFolio((int)solicitudBase.delegacion);
            }
            nuevaSolicitud.observaciones = solicitudBase.observaciones;
            nuevaSolicitud.tipo_pedido = solicitudBase.tipo_pedido;
            nuevaSolicitud.delegacion = solicitudBase.delegacion;
            nuevaSolicitud.periodo_consumo = solicitudBase.periodo_consumo;
            nuevaSolicitud.dia_surtir = solicitudBase.dia_surtir;
            nuevaSolicitud.domicilio_surtir = solicitudBase.domicilio_surtir;

            nuevaSolicitud.no_elementos = solicitudBase.no_elementos;
            nuevaSolicitud.elementos_comp = solicitudBase.elementos_comp;

            /*Comentado debido a que se implementó la lógica de las firmas 14/05/14*/
            //nuevaSolicitud.solicita = solicitudBase.solicita;
            //nuevaSolicitud.cargoOrgSolicita = solicitudBase.cargoOrgSolicita;
            //nuevaSolicitud.reviso = solicitudBase.reviso;
            //nuevaSolicitud.cargoOrgRevisa = solicitudBase.cargoOrgRevisa;
            //nuevaSolicitud.autorizo = solicitudBase.autorizo;
            //nuevaSolicitud.cargoOrgAutoriza = solicitudBase.cargoOrgAutoriza;

            nuevaSolicitud.solicita = "";
            nuevaSolicitud.cargoOrgSolicita = "";
            nuevaSolicitud.reviso = "";
            nuevaSolicitud.cargoOrgRevisa = "";
            nuevaSolicitud.autorizo = "";
            nuevaSolicitud.cargoOrgAutoriza = "";


            nuevaSolicitud.lugar = solicitudBase.lugar;
            //nuevaSolicitud.observacionesValidador = solicitudBase.observacionesValidador;
            //nuevaSolicitud.elaboro = solicitudBase.elaboro;
            //nuevaSolicitud.folioRequisicion = solicitudBase.folioRequisicion;
            //nuevaSolicitud.fechaGuardado = solicitudBase.fechaGuardado;
            nuevaSolicitud.enuso = true;
            //nuevaSolicitud.status = solicitudBase.status;
            //nuevaSolicitud.statusfecha = solicitudBase.statusfecha;
            nuevaSolicitud.userName = User.Identity.Name;
            //nuevaSolicitud.idSolicitudPadre = solicitudBase.idSolicitudPadre;
            nuevaSolicitud.fechaInicioPeriodo = solicitudBase.fechaInicioPeriodo;
            nuevaSolicitud.fechaFinPeriodo = solicitudBase.fechaFinPeriodo;
            nuevaSolicitud.status = (int)AdministrarEstatus.Estatus.Borrador;
            nuevaSolicitud.fechaCreacion = DateTime.Now;
            alimentacionEntities ctx = new alimentacionEntities();
            cat_personas persona = ctx.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
            if (persona != null)
            {
                AdministrarPersonas addorPers = new AdministrarPersonas();
                if (addorPers.estaEnGuardia(DateTime.Now, persona.idpersona))
                {
                    nuevaSolicitud.realizadoEnGuardia = true;
                }
                else
                {
                    nuevaSolicitud.realizadoEnGuardia = false;
                }
            }
            else
            {
                nuevaSolicitud.realizadoEnGuardia = false;
            }
            //(13/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
            nuevaSolicitud.idProveedor = solicitudBase.idProveedor;
            return nuevaSolicitud;
        }
        protected void solicitudClonar()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idSolicitudAModificar = (int)Session["idSolicitudAModificar"];
            solicitud_articulos solicitudBase = ctx.solicitud_articulos.Where(s => s.id == idSolicitudAModificar).FirstOrDefault();
            solicitud_articulos nuevaSolicitud = solicitudCopiar(solicitudBase);
            ctx.solicitud_articulos.Add(nuevaSolicitud);
            ctx.SaveChanges();
            if (solicitudBase.solicitud_art_details.Count != 0)
            {
                decimal importeTotal = Convert.ToDecimal(Session["ImporteTotal"]);
                decimal parcial;

                if (solicitudBase.solicitud_art_details.Count == 0)
                {
                    importeTotal = 0;
                }
                else
                {
                    foreach (var item in solicitudBase.solicitud_art_details)                  //Para 'copiar' los artículos elegidos en la anterior solicitud
                    {
                        solicitud_art_detail producto = new solicitud_art_detail();
                        producto.id_solicitud = nuevaSolicitud.id;
                        producto.id_art_lic = item.id_art_lic;
                        producto.gramaje = item.gramaje;
                        producto.uv = item.uv;
                        producto.cantidad = item.cantidad;
                        producto.observacion = item.observacion;
                        producto.checkRequisicion = null;
                        producto.obserRequisicion = null;
                        producto.medida = item.medida;
                        producto.fechaRegistro = DateTime.Now;
                        ctx.solicitud_art_details.Add(producto);
                        ctx.SaveChanges();

                        parcial = Convert.ToDecimal(item.cantidad) * Convert.ToDecimal(item.cat_licitacion.precio);
                        importeTotal += parcial;
                    }
                    if (solicitudBase.seLeRetiraronDesechables.HasValue ? solicitudBase.seLeRetiraronDesechables.Value : false)
                    {
                        solicitud_articulos solicitudSegmentada = ctx.solicitud_articulos.Where(s => s.folio.Equals(solicitudBase.folio + "-D")).FirstOrDefault();
                        if (solicitudSegmentada != null)
                        {
                            foreach (var art in solicitudSegmentada.solicitud_art_details)
                            {
                                solicitud_art_detail producto = new solicitud_art_detail();
                                producto.id_solicitud = nuevaSolicitud.id;
                                producto.id_art_lic = art.id_art_lic;
                                producto.gramaje = art.gramaje;
                                producto.articuloGramajeEnBruto = art.articuloGramajeEnBruto;
                                producto.uv = art.uv;
                                producto.cantidad = art.cantidad;
                                producto.observacion = art.observacion;
                                producto.checkRequisicion = null;
                                producto.obserRequisicion = null;
                                producto.medida = art.medida;
                                producto.fechaRegistro = DateTime.Now;
                                ctx.solicitud_art_details.Add(producto);
                                ctx.SaveChanges();
                            }
                        }
                    }
                }
                ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
                btnActualizarTabla.Visible = true;
                Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
                lblRecalcular.Visible = true;

                Session["ImporteTotal"] = importeTotal;
                actualizarCantidadesEnPagers();

            }
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Clonación_de_Solicitud, solicitudBase, User.Identity.Name, nuevaSolicitud.folio);
            solicitudLlenar(nuevaSolicitud.id, "CREACIÓN DE NUEVA SOLICITUD A PARTIR DE OTRA CON FOLIO: " + solicitudBase.folio);
        }
        //private cat_personas getRecientePersonaXCargo(delegaciones delegacion, string puesto)
        //{
        //    cat_personas persona = new cat_personas();
        //    List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
        //    IOrderedEnumerable<delegaciones_personas> listaPersonas = (listaRelacionDelPers.Where(rdp => rdp.cat_personas.CargoPersona == puesto).OrderByDescending(lrdp => lrdp.fechaRegistro));
        //    if (listaPersonas.ToList().Count != 0)
        //        persona = listaPersonas.FirstOrDefault().cat_personas;
        //    return persona;
        //}
        protected void solicitudLimpiar()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            ddlTipoPedido.ClearSelection();
            ddlTipoPedido.Enabled = false;
            //ddlComplemento.ClearSelection();
            //ddlComplemento.Enabled = false;
            txtMensaje.Text = "";
            txtFolio.Text = "";
            txtFecha.Text = "";
            txtNoElementos.Text = "0";
            txtComplementoElem.Text = "0";
            lblNElem.Visible = true;
            lblNElemCompl.Visible = true;
            txtNoElementos.Visible = true;
            txtComplementoElem.Visible = true;
            txtBoxObservPedido.Text = "";
            ddlTipoPedido.SelectedIndex = 0;
            txtLugar.Text = "";
            txtDiaInicio.Text = "";
            txtDiaFin.Text = "";
            txtDiaSurtir.Text = "";
            txtDomicilio.Text = "";
            txtSolicita.Text = "";
            txtPuestoSolicita.Text = "";
            txtValida.Text = "";
            txtPuestoValida.Text = "";
            txtAutoriza.Text = "";
            txtPuestoAutoriza.Text = "";
            //txtReviso.Text = "";
            //txtAutorizo.Text = "";
            //txtSolicita.Text = "";
            //lblPuestoReviso.Text = "";
            //lblPuestoAutorizo.Text = "";
            //lblPuestoSolicita.Text = "";
            hfId.Value = null;
            btnFinalizar.Visible = false;
            btnFinalizar.Enabled = false;
            btnGuardarEditado.Visible = false;
            btnGuardarEditado.Enabled = false;
        }

        protected void ddlNoControl_SelectedIndexChanged(object sender, EventArgs e)
        {
        }



        protected void actualizaDDLs(string nomDDLOrigen)
        {
            DropDownList ddl = (DropDownList)fvAgregarArticulo.Row.FindControl(nomDDLOrigen);
            int i = Convert.ToInt32(ddl.SelectedValue.ToString());
            muestramedida(i);
            muestraexistencia(i);
            muestracategoria(i);
            muestragramaje(i);
        }

        protected void muestramedida(int id)
        {
            DropDownList ddlmedida = null;
            ddlmedida = fvAgregarArticulo.FindControl("ddlmedida") as DropDownList;
            if (ddlmedida != null)
            {
                if (id != 0)        //Si no dio clic en -SELECCIONE-
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
                    if (ielemento.medida != null)
                    {
                        ddlmedida.SelectedValue = ielemento.medida.id.ToString();
                        ddlmedida.Enabled = false;
                    }
                    else
                    {
                        ddlmedida.Enabled = true;
                    }
                }
                else
                {
                    ddlmedida.SelectedValue = id.ToString();
                }
            }
        }

        protected void muestraexistencia(int id)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idDelegacion = Convert.ToInt32(ddlDelegaciones.SelectedValue);
            inventario inv = ctx.inventario.Where(i => i.iddelegacion == idDelegacion && i.idarticulo == id).FirstOrDefault();
            Label lblExistencia = (Label)fvAgregarArticulo.Row.FindControl("lblEnInventario");
            if (inv != null)
                lblExistencia.Text = inv.inventariomovil.ToString();
            else
                lblExistencia.Text = "Sin Registro";
        }

        protected void muestracategoria(int id)
        {
            DropDownList ddltipoclas = null;
            ddltipoclas = fvAgregarArticulo.FindControl("ddlClasificacion") as DropDownList;
            if (ddltipoclas != null)
            {
                if (id != 0)        //Si no dio clic en -SELECCIONE-
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
                    if (ielemento.cat_gramaje != null)
                    {
                        ddltipoclas.SelectedValue = ielemento.cat_gramaje.idgramaje.ToString();
                        ddltipoclas.Enabled = false;
                        //Session["idGramaje"] = ielemento.cat_gramaje.idgramaje.ToString();
                    }
                    else
                    {
                        ddltipoclas.SelectedIndex = 0;
                        ddltipoclas.Enabled = true;
                    }
                }
                else
                {
                    ddltipoclas.SelectedValue = id.ToString();
                }
            }
        }

        protected void muestragramaje(int id)
        {
            DropDownList ddlgramajes = null;
            ddlgramajes = fvAgregarArticulo.FindControl("ddlGramajes") as DropDownList;
            if (ddlgramajes != null)
            {
                if (id != 0)        //Si no dio clic en -SELECCIONE-
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
                    if (ielemento.cat_gramaje != null)
                    {
                        ddlgramajes.SelectedValue = ielemento.cat_gramaje.idgramaje.ToString();
                        ddlgramajes.Enabled = false;
                    }
                    else
                    {
                        ddlgramajes.SelectedIndex = 0;
                    }
                }
                else
                {
                    ddlgramajes.SelectedValue = id.ToString();
                }
            }
        }

        protected void fvAgregarArticulo_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            DropDownList dll = null;
            if (fvAgregarArticulo.Row != null)
                dll = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlConcepto");
            DropDownList ddlGramaje = null;
            if (fvAgregarArticulo.Row != null)
                ddlGramaje = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlGramajes");

            DropDownList ddlClasificacion;
            ddlClasificacion = (DropDownList)fvAgregarArticulo.FindControl("ddlClasificacion");
            e.Values["id_solicitud"] = int.Parse(hfId.Value); //ielemento.id;
            e.Values["id_art_lic"] = dll.SelectedValue;
            if (int.Parse(ddlClasificacion.SelectedValue) == 0)        //EN CASO DE QUE NO SE SELECCIONE EL GRAMAJE POR SER UN DESECHABLE O QUE NO TENGA ALGO ASIGNADO
                e.Values["gramaje"] = null;
            else
                e.Values["gramaje"] = int.Parse(ddlClasificacion.SelectedValue);
            decimal tmpvalue;
            e.Values["uv"] = decimal.TryParse((string)((TextBox)fvAgregarArticulo.Row.FindControl("txtVU")).Text, out tmpvalue) ?
                              tmpvalue : (decimal?)null;  //PARA ERRORES COMO "'Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.'."
            e.Values["cantidad"] = decimal.Parse(e.Values["cantidad"].ToString());
            e.Values["checkRequisicion"] = null;
            e.Values["fechaRegistro"] = DateTime.Now;
        }

        protected void fvAgregarArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //int idArticuloNuevo = (int)Session["idArticuloNuevo"];
            //solicitud_articulos solicitud = ctx.solicitud_art_details.Where(a => a.id == idArticuloNuevo).FirstOrDefault().solicitud_articulos;
            //if (solicitud.solicitud_art_details.Count != 0)
            //{
            ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
            btnActualizarTabla.Visible = true;
            Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
            lblRecalcular.Visible = true;
            //}
            Session["idArticuloRepetido"] = null;
            actualizarCantidades();
            GVArticulos.DataBind();
            if (Session["idProveedorSeleccionado"] != null)
            {
                int idProveedor = (int)Session["idProveedorSeleccionado"];
                DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
                ddlProveedor.SelectedValue = idProveedor.ToString();
            }

        }
        protected void actualizarCantidades()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idSolicitud = int.Parse(hfId.Value);
            solicitud_articulos solicitudActual = ctx.solicitud_articulos.Find(idSolicitud);
            decimal importeTotal = 0;
            decimal parcial;
            if (solicitudActual.solicitud_art_details.Count != 0)
            {
                foreach (solicitud_art_detail articuloSeleccionado in solicitudActual.solicitud_art_details)
                {
                    parcial = Convert.ToDecimal(articuloSeleccionado.cantidad) * Convert.ToDecimal(articuloSeleccionado.cat_licitacion.precio);
                    importeTotal += parcial;
                }
            }
            Session["ImporteTotal"] = importeTotal;
            actualizarCantidadesEnPagers();
        }
        protected void actualizarCantidadesEnPagers()
        {
            decimal importeTotal = Convert.ToDecimal(Session["ImporteTotal"]);
            string cantidad = String.Format("{0:c}", importeTotal);
            //Label lblImporteTotalSup = (Label)GVArticulos.TopPagerRow.FindControl("lblImporteTotal");
            //Label lblImporteTotalInf = (Label)GVArticulos.BottomPagerRow.FindControl("lblImporteTotal");
            //lblImporteTotalSup.Text = "Importe Total: " + cantidad;
            //lblImporteTotalInf.Text = "Importe Total: " + cantidad;
            lblImporteTotal.Text = "Importe Total: " + cantidad;
        }
        private string crearPeriodo(DateTime fechaInicio, DateTime fechaFinal)
        {
            string[] meses = new string[12] { "ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO", "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE" };
            string[] fInicio = fechaInicio.ToString().Split('/');
            string[] fFinal = fechaFinal.ToString().Split('/');
            if (fechaInicio == fechaFinal)                                                              //SI SON IGUALES = 'EL 11 DE FEBRERO DE 2014'
                return "EL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year;
            if (fechaInicio.Month == fechaFinal.Month && fechaInicio.Year == fechaFinal.Year)           //SI ES EL MISMO MES Y AÑO = 'DEL 11 AL 15 DE FEBRERO DE 2014'
                return "DEL " + fInicio[0] + " AL " + fFinal[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year;
            if (fechaInicio.Year == fechaFinal.Year)                                                    //SI ES EL MISMO AÑO = 'DEL 11 DE FEBRERO AL 15 DE MARZO DE 2014'
                return "DEL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " AL " + fFinal[0] + " DE " + meses[fechaFinal.Month - 1] + " DE " + fechaFinal.Year;
            //SI ES TODO DIFERENTE = 'DEL 11 DE FEBRERO DE 2014 AL 15 DE MARZO DE 2015'
            return "DEL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year + " AL " + fFinal[0] + " DE " + meses[fechaFinal.Month - 1] + " DE " + fechaFinal.Year;
        }
        private void solicitudGuardar(bool finalizar)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int var = int.Parse(hfId.Value);
                solicitud_articulos solicitudAGuardar = ctx.solicitud_articulos.Where(x => x.id == var).FirstOrDefault();
                solicitud_articulos solicitudBase = solicitudCopiar(solicitudAGuardar);
                solicitudAGuardar.folio = txtFolio.Text;

                switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
                {
                    case (int)TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.no_elementos = Convert.ToInt32(txtNoElementos.Text) + Convert.ToInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.elementos_comp = Convert.ToInt32(txtComplementoElem.Text);
                        break;
                    case (int)TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = 0;
                        //solicitudAGuardar.no_elementos = Convert.ToInt32(txtNoElementos.Text);
                        //solicitudAGuardar.elementos_comp = 0;
                        break;
                    case (int)TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                        solicitudAGuardar.no_elementos = 0;
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.no_elementos =  Convert.ToInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.elementos_comp = Convert.ToInt32(txtComplementoElem.Text);
                        break;
                    case (int)TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                        solicitudAGuardar.no_elementos = 0;
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);

                        //solicitudAGuardar.no_elementos = Convert.ToInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.elementos_comp = Convert.ToInt32(txtComplementoElem.Text);
                        break;
                    case (int)TipoSolicitud.Reposicion:
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.no_elementos = Convert.ToInt32(txtNoElementos.Text) + Convert.ToInt32(txtComplementoElem.Text);
                        //solicitudAGuardar.elementos_comp = Convert.ToInt32(txtComplementoElem.Text);
                        break;
                    default:
                        break;
                }
                //solicitudAGuardar.no_elementos = Convert.ToInt32(txtNoElementos.Text);
                //solicitudAGuardar.elementos_comp = Convert.ToInt32(txtComplementoElem.Text);
                solicitudAGuardar.observaciones = txtBoxObservPedido.Text.ToUpper();
                solicitudAGuardar.tipo_pedido = Convert.ToInt32(ddlTipoPedido.SelectedValue);
                solicitudAGuardar.lugar = txtLugar.Text.ToUpper();
                if (!string.IsNullOrEmpty(txtDiaInicio.Text))
                    solicitudAGuardar.fechaInicioPeriodo = DateTime.Parse(txtDiaInicio.Text);
                if (!string.IsNullOrEmpty(txtDiaFin.Text))
                    solicitudAGuardar.fechaFinPeriodo = DateTime.Parse(txtDiaFin.Text);
                if (!string.IsNullOrEmpty(txtDiaInicio.Text) && !string.IsNullOrEmpty(txtDiaFin.Text))
                    solicitudAGuardar.periodo_consumo = crearPeriodo(DateTime.Parse(txtDiaInicio.Text), DateTime.Parse(txtDiaFin.Text)).ToUpper();
                if (!string.IsNullOrEmpty(txtDiaSurtir.Text))
                    solicitudAGuardar.dia_surtir = Convert.ToDateTime(txtDiaSurtir.Text);
                solicitudAGuardar.domicilio_surtir = txtDomicilio.Text.ToUpper();
                solicitudAGuardar.solicita = txtSolicita.Text.ToUpper();
                solicitudAGuardar.cargoOrgSolicita = txtPuestoSolicita.Text.ToUpper();
                solicitudAGuardar.reviso = txtValida.Text.ToUpper();
                solicitudAGuardar.cargoOrgRevisa = txtPuestoValida.Text.ToUpper();
                solicitudAGuardar.autorizo = txtAutoriza.Text.ToUpper();
                solicitudAGuardar.cargoOrgAutoriza = txtPuestoAutoriza.Text.ToUpper();
                if (finalizar && solicitudAGuardar.solicitud_art_details.Count > 0)
                {
                    solicitudAGuardar.enuso = false;
                    if (solicitudAGuardar.fechaGuardado == null)
                        solicitudAGuardar.fechaGuardado = DateTime.Now;
                    if (solicitudAGuardar.status != (int)AdministrarEstatus.Estatus.A_Modificación)
                        solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Capturada;
                }
                else if (solicitudAGuardar.status != (int)AdministrarEstatus.Estatus.A_Modificación)
                {
                    solicitudAGuardar.enuso = true;
                }
                if (Convert.ToInt32(ddlTipoPedido.SelectedValue) == (int)TipoSolicitud.Complemento_Incompleta)
                {
                    solicitudAGuardar.idSolicitudPadre = Session["idSolicitudAnterior"] != null ? Convert.ToInt32(Session["idSolicitudAnterior"]) : -1;
                }
                else
                {
                    solicitudAGuardar.idSolicitudPadre = -1;
                }
                //switch (Convert.ToInt32(ddlComplemento.SelectedValue))
                //{
                //    case 0:         // Solicitud Normal
                //        solicitudAGuardar.idSolicitudPadre = null;
                //        break;
                //    case 1:         //Complemento de Folio (Por Solicitud Incompleta)
                //        solicitudAGuardar.idSolicitudPadre = Convert.ToInt32(Session["idSolicitudAnterior"]);
                //        break;
                //    case 2:         //Complemento de Folio (Por Operativo)
                //        solicitudAGuardar.idSolicitudPadre = 0;
                //        break;
                //    case 3:         //Complemento de Folio (Por Evento)          //Si, redundante...
                //        solicitudAGuardar.idSolicitudPadre = 0;
                //        break;
                //}
                AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                if (Session["Accion_Solicitud"] != null)
                {
                    Accion accion = (Accion)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case Accion.Edicion:
                            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Edición_de_Solicitud, solicitudAGuardar, User.Identity.Name, solicitudBase);
                            break;
                        case Accion.Clonacion:
                            break;
                        default:
                            break;
                    }
                }





                //DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
                //int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
                //solicitudAGuardar.idProveedor = idProveedorSeleccionado;



                //if (Session["idProveedorSolicitud"] != null)
                //{
                //    int idProveedorSolicitud = (int)Session["idProveedorSolicitud"];
                //    if (solicitudAGuardar.idProveedor)
                //    {
 
                //    }
                //}
                //else
                //{
                //    solicitudAGuardar.idProveedor = null;
                //}


                //(13/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                solicitudAGuardar.idProveedor = null;



                ctx.SaveChanges();
                if (finalizar)
                {
                    if (solicitudAGuardar.solicitud_art_details.Count > 0)
                    {
                        addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitudAGuardar, User.Identity.Name, null);
                        int idsolicitud = solicitudAGuardar.id;
                        Session["idSolicitud"] = idsolicitud;
                        Response.Redirect("~/Reportes/ReporteSolicitud.aspx", false);
                    }
                    else
                    {
                        lbl_msj.Text = "No ha ingresado ningún artículo a la solicitud, por lo que sólo se guardaron cambios mas no se finalizará. Favor de ingresar artículos.";
                        mpe_msj.Show();
                    }
                }
                else
                {
                    lbl_msj.Text = "Cambios a la solicitud guardados con éxito";
                    mpe_msj.Show();
                }
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
                lbl_msj.Text = "Problema al guardar: " + ex.Message;
                mpe_msj.Show();
            }
            //}
            //else {
            //    Response.Write(@"<script type='text/javascript'>alert('Revise la fecha de inicio y fin del periodo actual');</script>");
            //}
        }
        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            solicitudGuardar(true);
        }

        protected void GVArticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            if (e.CommandName == "EliminarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = GVArticulos.Rows[index];
                int idArticulo = Convert.ToInt32(GVArticulos.DataKeys[selectedRow.RowIndex].Value);
                using (alimentacionEntities context = new alimentacionEntities())
                {
                    solicitud_art_detail articulo = context.solicitud_art_details.First(x => x.id == idArticulo);
                    solicitud_articulos solicitud = context.solicitud_articulos.Find(articulo.solicitud_articulos.id);
                    //if (solicitud.status == (int)AdministrarEstatus.Estatus.A_Modificación)
                    addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Eliminación_Artículo_Solcitud, solicitud, User.Identity.Name, articulo);
                    context.solicitud_art_details.Remove(articulo);
                    context.SaveChanges();
                    GVArticulos.DataBind();
                    if (solicitud.solicitud_art_details.Count == 0)
                    {
                        ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
                        btnActualizarTabla.Visible = false;
                        Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
                        lblRecalcular.Visible = false;
                    }
                }
                //if (GVArticulos.Rows.Count == 0 & GVArticulos.PageIndex != 0)
                //{
                //    GVArticulos.PageIndex--;
                //}
                GVArticulos.DataBind();
                //_rowIndex--;
                actualizarCantidades();
            }
            if (e.CommandName == "EditarFila")
            {
                ////PROXIMAMENTE Sólo en cines madafacas  jajajaja xD
                int index = Convert.ToInt32(e.CommandArgument);
                GVArticulos.EditIndex = index;
                GVArticulos.Columns[numColEditElim].Visible = false;
                GridViewRow selectedRow = GVArticulos.Rows[index];
            }
        }
        static class EntityDataSourceExtensions
        {
            public static TEntity GetItemObject<TEntity>(object dataItem) where TEntity : class
            {
                var entity = dataItem as TEntity;
                if (entity != null)
                {
                    return entity;
                }
                var td = dataItem as ICustomTypeDescriptor;
                if (td != null)
                {
                    return (TEntity)td.GetPropertyOwner(null);
                }
                return null;
            }
        }
        protected void GVArticulos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int customerID = Convert.ToInt32(GVArticulos.DataKeys[e.RowIndex].Value);
            using (alimentacionEntities context = new alimentacionEntities())
            {
                AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                solicitud_art_detail articulo = context.solicitud_art_details.First(x => x.id == customerID);
                solicitud_articulos solicitud = context.solicitud_articulos.Find(articulo.solicitud_articulos.id);
                //if (solicitud.status == (int)AdministrarEstatus.Estatus.A_Modificación)
                addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Eliminación_Artículo_Solcitud, solicitud, User.Identity.Name, articulo);
                context.solicitud_art_details.Remove(articulo);
                context.SaveChanges();
                GVArticulos.DataBind();
            }
            //_rowIndex--;
        }
        protected void ddlConcepto_SelectedIndexChanged(object sender, EventArgs e)
        {
            fvAgregarArticulo_Limpiar(false);
            actualizaDDLs("ddlConcepto");
            DropDownList dll = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlConcepto");
            int idSol = int.Parse(hfId.Value);
            int idArt = int.Parse(dll.SelectedValue);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_art_detail registro = ctx.solicitud_art_details.Where(r => r.id_art_lic == idArt && r.id_solicitud == idSol).FirstOrDefault();
            if (registro != null)
            {
                lbl_msj.Text = "ADVERTENCIA: El artículo seleccionado ya existe en la lista";
                mpe_msj.Show();
                Session["idArticuloRepetido"] = idArt;
            }
            else
            {
                Session["idArticuloRepetido"] = null;
            }
            GVArticulos.DataBind();
        }
        protected void GVArticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (GVArticulos.EditIndex != -1 && GVArticulos.EditIndex == e.Row.RowIndex)
            {

            }
            else
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    solicitud_art_detail detalle = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    if (Session["idArticuloRepetido"] != null)
                    {
                        int id = (int)detalle.id_art_lic;
                        int idRpetido = (int)Session["idArticuloRepetido"];
                        if (id == idRpetido)
                        {
                            e.Row.BackColor = Color.LightSalmon;
                        }
                    }
                    Label lblGVImporte = (Label)e.Row.FindControl("lblImporte");
                    decimal importe = Convert.ToDecimal(detalle.cat_licitacion.precio) * Convert.ToDecimal(detalle.cantidad);
                    lblGVImporte.Text = String.Format("{0:c}", importe);
                }
            }
        }
        protected solicitud_articulos solicitudCrear(int idDestino, int idUltSolicitud, out string mensaje)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones destino = ctx.delegaciones.Find(idDestino);
            string justificacion = "";
            try
            {
                justificacion = ctx.solicitud_articulos.Where(s => s.delegacion == idDestino).OrderBy(s => s.id).ToList().LastOrDefault().observaciones;
            }
            catch (Exception ex)
            {
                justificacion = "";
            }
            solicitud_articulos newSolicitud = new solicitud_articulos()
            {
                autorizo = "",
                folio = solicitudCrearNuevoFolio(idDestino),
                solicita = "",
                reviso = "",
                observaciones = justificacion,
                periodo_consumo = "",
                lugar = "",
                domicilio_surtir = "",
                enuso = true,
                delegacion = idDestino,
                status = (int)AdministrarEstatus.Estatus.Borrador,
                userName = User.Identity.Name,
                fechaCreacion = DateTime.Now
            };
            cat_personas persona = ctx.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
            if (persona != null)
            {
                AdministrarPersonas addorPers = new AdministrarPersonas();
                if (addorPers.estaEnGuardia(DateTime.Now, persona.idpersona))
                {
                    newSolicitud.realizadoEnGuardia = true;
                }
                else
                {
                    newSolicitud.realizadoEnGuardia = false;
                }
            }
            else
            {
                newSolicitud.realizadoEnGuardia = false;
            }
            ctx.solicitud_articulos.Add(newSolicitud);
            ctx.SaveChanges();
            solicitud_articulos solAnterior = ctx.solicitud_articulos.Find(idUltSolicitud);
            if (solAnterior != null && solAnterior.solicitud_art_details.Count != 0)
            {
                foreach (var item in solAnterior.solicitud_art_details)                  //Para 'copiar' los artículos elegidos en la anterior solicitud
                {
                    solicitud_art_detail producto = new solicitud_art_detail();
                    producto.id_solicitud = newSolicitud.id;
                    producto.id_art_lic = item.id_art_lic;
                    producto.gramaje = item.gramaje;
                    producto.uv = item.uv;
                    producto.cantidad = item.cantidad;
                    producto.observacion = item.observacion;
                    producto.checkRequisicion =  null;
                    producto.obserRequisicion = null;
                    producto.medida = item.medida;
                    producto.fechaRegistro = DateTime.Now;
                    ctx.solicitud_art_details.Add(producto);
                    ctx.SaveChanges();
                }
            }
            mensaje = "CREACIÓN DE NUEVA SOLICITUD CON FOLIO: " + newSolicitud.folio;
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, newSolicitud, User.Identity.Name, null);
            return newSolicitud;
        }
        protected void ddlDelegaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlTipoPedido.Enabled = true;
            int seleccion = Convert.ToInt32(ddlDelegaciones.SelectedValue.ToString());
            if (seleccion == 0)
            {
                solicitudLimpiar();
            }
            else
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == seleccion).AsEnumerable().LastOrDefault();
                if (ultimaSolicitud != null && ultimaSolicitud.enuso == true)
                {
                    solicitudLlenar(ultimaSolicitud.id, "CONTINUACIÓN DE LA CAPTURA DE LA SOLICITUD");
                    Session["idUltimaSolicitud"] = ultimaSolicitud.id;
                    actualizarCantidades();
                }
                else
                {
                    Session["idDelegacion"] = seleccion;
                    if (ultimaSolicitud != null)
                    {
                        Session["idUltimaSolicitud"] = ultimaSolicitud.id;
                    }
                    else
                    {
                        Session["idUltimaSolicitud"] = -1;
                    }
                    mpe_ConfirmaCreacion.Show();
                    //solicitud_articulos solicitudCreada = solicitudCrear(seleccion, ultimaSolicitud.id, out mensaje);
                    //solicitudLlenar(solicitudCreada.id, mensaje);
                }

                //if (ultimaSolicitud != null)
                //{
                //    if (ultimaSolicitud.enuso == false)
                //    {
                //        solicitud_articulos solicitudCreada = solicitudCrear(seleccion, ultimaSolicitud.id, out mensaje);
                //        solicitudLlenar(solicitudCreada.id, mensaje);
                //    }
                //    else
                //    {
                //        solicitudLlenar(ultimaSolicitud.id, "CONTINUACIÓN DE LA CAPTURA DE LA SOLICITUD");
                //    }
                //}
                //else
                //{
                //    solicitud_articulos solicitudCreada = solicitudCrear(seleccion, ultimaSolicitud.id, out mensaje);
                //    solicitudLlenar(solicitudCreada.id, mensaje);
                //}
            }

            /**********************************************************************************************************************************/



            //string construido = "";
            //string armadoSeleccion = "";
            ////ddlComplemento.Enabled = true;
            //ddlTipoPedido.Enabled = true;
            //int seleccion = Convert.ToInt32(ddlDelegaciones.SelectedValue.ToString());
            //if (seleccion == 0)
            //{
            //    solicitudLimpiar();
            //    btnFinalizar.Enabled = false;
            //}
            //else
            //{
            //    string mensaje = "";
            //    if (seleccion < 10)
            //        armadoSeleccion = Convert.ToString("00" + seleccion);
            //    else if (seleccion >= 10 && seleccion < 100)
            //        armadoSeleccion = Convert.ToString("0" + seleccion);
            //    string obtenerfolio = armadoSeleccion + "/";
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == seleccion).AsEnumerable().LastOrDefault();
            //    if (ultimaSolicitud != null)
            //    {
            //        if (ultimaSolicitud.enuso == false)
            //        {
            //            string[] words = ultimaSolicitud.folio.Split('/');
            //            int numero = Convert.ToInt32(words[1]);
            //            int counstruir = 0;
            //            counstruir = numero + 1;
            //            if (counstruir < 10)
            //            {
            //                construido = Convert.ToString("000" + counstruir);
            //            }
            //            else if (counstruir >= 10 & counstruir < 100)
            //            {
            //                construido = Convert.ToString("00" + counstruir);
            //            }
            //            else if (counstruir >= 100 & counstruir < 1000)
            //            {
            //                construido = Convert.ToString("0" + counstruir);
            //            }
            //            else if (counstruir >= 1000 & counstruir < 10000)
            //            {
            //                construido = Convert.ToString(counstruir);
            //            }
            //            DateTime fecha = DateTime.Now;
            //            string[] fechaString = fecha.ToString().Split('/');
            //            string mes = fechaString[1];
            //            txtFolio.Text = (armadoSeleccion + "/" + construido + "/" + mes + fecha.Year.ToString().Substring(2)).ToString();
            //            solicitud_articulos solicitudCreada = solicitudCrear(txtFolio.Text, seleccion, ultimaSolicitud.id, out mensaje);
            //            hfId.Value = solicitudCreada.id.ToString();
            //            txtFecha.Text = solicitudCreada.fechaCreacion.ToString();
            //        }
            //        else
            //        {
            //            txtFolio.Text = ultimaSolicitud.folio;
            //            hfId.Value = ultimaSolicitud.id.ToString();
            //            mensaje = "CONTINUACIÓN DE LA CAPTURA DE LA SOLICITUD";
            //        }
            //    }
            //    else
            //    {
            //        DateTime fecha = DateTime.Now;
            //        string[] fechaString = fecha.ToString().Split('/');
            //        string mes = fechaString[1];
            //        txtFolio.Text = (armadoSeleccion + "/" + "0001" + "/" + mes + fecha.Year.ToString().Substring(2)).ToString();
            //        solicitud_articulos solicitudCreada = solicitudCrear(txtFolio.Text, seleccion, 0, out mensaje);
            //        hfId.Value = solicitudCreada.id.ToString();
            //        txtFecha.Text = solicitudCreada.fechaCreacion.ToString();
            //    }
            //    AdministrarPersonas admon = new AdministrarPersonas();
            //    int idDelegacion = Convert.ToInt32(ddlDelegaciones.SelectedValue);
            //    delegaciones delegacion = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).FirstOrDefault();
            //    txtDomicilio.Text = delegacion.direccion;

            //    cat_personas persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.RESPONSABLE);
            //    txtSolicita.Text = persona != null ? persona.NombrePersona : "";
            //    txtPuestoSolicita.Text = persona != null ? persona.CargoOrganizacional : "";
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA);
            //    txtValida.Text = persona != null ? persona.NombrePersona : "";
            //    txtPuestoValida.Text = persona != null ? persona.CargoOrganizacional : "";
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA);
            //    txtAutoriza.Text = persona != null ? persona.NombrePersona : "";
            //    txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional : "";

            //    //txtReviso.Text = ctx.cat_personas.Where(p => p.CargoPersona == "Jefe de la Oficina de Servicios de Alimentación").FirstOrDefault().NombrePersona; //TEMPORALMENTE ESTÁTICO
            //    //txtAutorizo.Text = ctx.cat_personas.Where(p => p.CargoPersona == "Delegado Administrativo").FirstOrDefault().NombrePersona; //TEMPORALMENTE ESTÁTICO
            //    //txtLugar.Text = delegacion.localidad != null ? delegacion.localidad.NOM_LOC.ToUpper() + " , " + delegacion.localidad.municipio.nombre_mpio.ToUpper() : "";
            //    //cat_personas persona = admon.getRecientePersonaXCargoEnUnaDeleg(idDelegacion, AdministrarPersonas.CargoEnlace);
            //    //txtSolicita.Text = persona != null ? persona.NombrePersona : "";
            //    //lblPuestoReviso.Text = "Jefe de la Oficina de Servicios de Alimentación".ToUpper();
            //    //lblPuestoAutorizo.Text = "Delegado Administrativo".ToUpper();
            //    //lblPuestoSolicita.Text = "Enlace Administrativo".ToUpper();

            //    if (delegacion.elementos == null)
            //        txtNoElementos.Text = "0";
            //    else
            //        txtNoElementos.Text = delegacion.elementos.ToString();
            //    txtMensaje.Text = mensaje;
            //    if (ultimaSolicitud == null || txtFolio.Text.Contains("/0001"))
            //    {
            //        //ddlComplemento.ClearSelection();
            //        //ddlComplemento.Enabled = false;
            //        ddlTipoPedido.ClearSelection();
            //        ddlTipoPedido.Enabled = false;
            //    }
            //    else
            //    {
            //        //ddlComplemento.Enabled = true;
            //        ddlTipoPedido.Enabled = true;
            //    }
            //    btnFinalizar.Enabled = true;
            //    solicitud_articulos SolAComplementar = ctx.solicitud_articulos.Where(x => x.folio.Contains(obtenerfolio) && (bool)!x.enuso).AsEnumerable().LastOrDefault();
            //    if (SolAComplementar != null)
            //        Session["idSolicitudAnterior"] = SolAComplementar.id;
            //    else
            //        Session["idSolicitudAnterior"] = 0;
            //}
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            //lbl_msj.Text = "Espere por favor...";
            //btn_Ok.Visible = false;
            //mpe_msj.Show();
            Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
        }

        protected void txtNoElementosValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = (args.Value.Length >= 0);
        }

        protected void fvAgregarArticulo_Limpiar(bool limpiarConcepto)
        {
            ListItem item = null;
            DropDownList ddlACambiar = null;
            if (limpiarConcepto)
            {
                item = new ListItem();
                item.Text = "-SELECCIONE-";
                item.Value = "0";
                ddlACambiar = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
                ddlACambiar.Items.Clear();
                ddlACambiar.Items.Add(item);
            }
            string[] idDDLs = new string[3] { "ddlmedida", "ddlClasificacion", "ddlGramajes" };
            for (int i = 0; i < idDDLs.Length; i++)
            {
                ddlACambiar = fvAgregarArticulo.FindControl(idDDLs[i]) as DropDownList;
                ddlACambiar.ClearSelection();
            }
            string[] idTxts = new string[4] { "txtVU", "txtCantUnidades", "txtCantAPedir", "txtObservacion" };
            TextBox txtACambiar = null;
            for (int i = 0; i < idTxts.Length; i++)
            {
                txtACambiar = fvAgregarArticulo.FindControl(idTxts[i]) as TextBox;
                txtACambiar.Text = "";
            }
        }
        protected void ddlTipoCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            fvAgregarArticulo_Limpiar(true);
        }
        protected void txtVU_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cantidadTotalMostrar();
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }

        protected void ddlGramajes_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void ddlClasificacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlGramajes = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlGramajes");
            DropDownList ddlClasificacion = (DropDownList)sender;
            if (ddlClasificacion != null && ddlGramajes != null)
            {
                ddlGramajes.SelectedValue = ddlClasificacion.SelectedValue;
                ddlGramajes.Enabled = false;
                cantidadTotalMostrar();

            }
        }

        protected void checkBoxRedondeo_CheckedChanged(object sender, EventArgs e)
        {
            cantidadTotalMostrar();
        }
        protected void cantidadTotalMostrar()
        {

            string resultado = cantidadTotalObtener().ToString();
            TextBox txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantAPedir");
            txtCantidades.Text = resultado;
            txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantUnidades");
            txtCantidades.Text = resultado;
        }
        private int convertirAInt32(string numero)
        {
            string valor = numero.ToString();
            if (string.IsNullOrEmpty(valor))
                return 0;
            else
                return Convert.ToInt32(valor);
        }
        protected double cantidadTotalObtener()
        {
            double resultado;
            int totalNoElementos;
            double gramaje;
            double vu;
            //CONSEGUIR NÚMERO TOTAL DE ELEMENTOS
            switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
            {
                case (int)TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                    totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                    totalNoElementos = convertirAInt32(txtNoElementos.Text);
                    break;
                case (int)TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                    totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                    totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)TipoSolicitud.Reposicion:
                    totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                    break;
                default:
                    totalNoElementos = 1;
                    break;
            }
            //switch (Convert.ToInt32(ddlComplemento.SelectedValue))
            //{
            //    case 0:         // Solicitud Normal
            //        totalNoElementos = Convert.ToInt32(txtNoElementos.Text) + Convert.ToInt32(txtComplementoElem.Text);
            //        break;
            //    case 1:         //Complemento de Folio (Por Solicitud Incompleta)
            //        totalNoElementos = Convert.ToInt32(txtNoElementos.Text);
            //        break;
            //    case 2:         //Complemento de Folio (Por Operativo)
            //        totalNoElementos = Convert.ToInt32(txtComplementoElem.Text);
            //        break;
            //    case 3:         //Complemento de Folio (Por Evento)
            //        totalNoElementos = Convert.ToInt32(txtComplementoElem.Text);
            //        break;
            //    default:
            //        totalNoElementos = 1;
            //        break;
            //}
            //CONSEGUIR EL VALOR DE GRAMAJE
            DropDownList ddlGramajesValor = fvAgregarArticulo.FindControl("ddlGramajes") as DropDownList;
            DropDownList ddlConcepto = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
            gramaje = 1;
            if (ddlConcepto.SelectedIndex <= 0)
                gramaje = 0;
            else
            {
                if (ddlGramajesValor.SelectedValue != "0")
                    if (ddlGramajesValor.SelectedItem.Text != "")
                        gramaje = double.Parse(ddlGramajesValor.SelectedItem.Text);
            }
            //CONSEGUIR EL VALOR DE VECES A USAR
            TextBox txtVU = (TextBox)fvAgregarArticulo.Row.FindControl("txtVU");
            if (!txtVU.Text.Equals(""))
                vu = Convert.ToDouble(txtVU.Text);
            else
                vu = 0;
            resultado = totalNoElementos * gramaje * vu;
            CheckBox cbRedondeo = (CheckBox)fvAgregarArticulo.FindControl("checkBoxRedondeo");
            if (cbRedondeo.Checked)
            {
                //Redondear hacia arriba, hacia abajo o dejarlo en 0.5 (según requerimiento de usuario)
                double residuo = resultado - Math.Truncate(resultado);
                if (residuo > 0 && residuo < 0.5)
                    resultado = Math.Floor(resultado);
                else if (residuo > 0.5 && residuo < 1)
                    resultado = Math.Ceiling(resultado);
                if (resultado == 0)
                    resultado = 1;
            }
            if (txtNoElementos.Equals(""))
                txtNoElementos.Text = "0";
            if (txtComplementoElem.Equals(""))
                txtComplementoElem.Text = "0";
            return resultado;
        }

        protected void ddlComplemento_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlComplemento.SelectedItem.Text.Equals("Complemento de Folio (Por Solicitud Incompleta)"))
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int id = Convert.ToInt32(Session["idSolicitudAnterior"]);
            //    solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == id).FirstOrDefault();
            //    if (solicitud != null)
            //        lbIdSolAnterior.Text = "COMPLEMENTO AL FOLIO: " + solicitud.folio;
            //    else
            //        lbIdSolAnterior.Text = "COMPLEMENTO AL FOLIO: " + "NO DISPONIBLE";
            //    lbIdSolAnterior.Visible = true;
            //}
            //else
            //{
            //    lbIdSolAnterior.Text = "";
            //    lbIdSolAnterior.Visible = false;
            //}

            //switch (Convert.ToInt32(ddlComplemento.SelectedValue))
            //{
            //    case 0:         // Solicitud Normal
            //        lblNElem.Visible = true;
            //        lblNElemCompl.Visible = true;
            //        txtNoElementos.Visible = true;
            //        txtComplementoElem.Visible = true;
            //        break;
            //    case 1:         //Complemento de Folio (Por Solicitud Incompleta)
            //        lblNElem.Visible = true;
            //        lblNElemCompl.Visible = false;
            //        txtNoElementos.Visible = true;
            //        txtComplementoElem.Visible = false;
            //        break;
            //    case 2:         //Complemento de Folio (Por Operativo)
            //        lblNElem.Visible = false;
            //        lblNElemCompl.Visible = true;
            //        txtNoElementos.Visible = false;
            //        txtComplementoElem.Visible = true;
            //        break;
            //    case 3:         //Complemento de Folio (Por Evento)
            //        lblNElem.Visible = false;
            //        lblNElemCompl.Visible = true;
            //        txtNoElementos.Visible = false;
            //        txtComplementoElem.Visible = true;
            //        break;
            //}

        }

        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.UpdateRow(GVArticulos.EditIndex, false);
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = true;
        }

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = true;
        }

        protected void DDLTiposEntidadCocina_SelectedIndexChanged(object sender, EventArgs e)
        {
            alimentacionEntities cxt = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            cat_personas persona = cxt.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
            solicitudLimpiar();
            int tipodelegacion;
            int.TryParse(DDLTiposEntidadCocina.SelectedValue, out tipodelegacion);
            ddlDelegaciones.Items.Clear();
            ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
            if (persona != null)
            {
                if (admon.estaEnGuardia(DateTime.Now, persona.idpersona))
                {
                    ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
                    if (tipodelegacion == idTipoDestino_Operativo)
                    {
                        btnAddOperativo.Visible = true;
                        Session["idOperativoCreado"] = null;
                    }
                    else
                    {
                        Session["idOperativoCreado"] = -1;
                    }
                }
                else
                {
                    ddlDelegaciones.DataSource = admon.getListaDelegsActivasXPersona(persona.idpersona).Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
                }
            }
            else
                ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
            ddlDelegaciones.DataBind();
            //bool esOperativo = (DDLTiposEntidadCocina.SelectedItem.Text.Equals("OPERATIVO"));
            //celdaAutoriza.Visible = !esOperativo;
            //celdaRevisa.Visible = !esOperativo;
            //celdaAutorizaTxt.Visible = !esOperativo;
            //celdaRevisaTxt.Visible = !esOperativo;
        }

        protected void imgbtnActualizarTabla_Click(object sender, ImageClickEventArgs e)
        {
            if (hfId.Value != "0" && !string.IsNullOrEmpty(hfId.Value))
            {
                int idSolicitud = int.Parse(hfId.Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
                if (solicitud.solicitud_art_details.Count > 0)
                {
                    //CONSEGUIR NÚMERO TOTAL DE ELEMENTOS
                    int totalNoElementos;
                    switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
                    {
                        case (int)TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                            totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                            break;
                        case (int)TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                            totalNoElementos = convertirAInt32(txtNoElementos.Text);
                            break;
                        case (int)TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                            totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                            break;
                        case (int)TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                            totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                            break;
                        case (int)TipoSolicitud.Reposicion:
                            totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                            break;
                        default:
                            totalNoElementos = 1;
                            break;
                    }
                    //switch (Convert.ToInt32(ddlComplemento.SelectedValue))
                    //{
                    //    case 0:         // Solicitud Normal
                    //        totalNoElementos = Convert.ToInt32(txtNoElementos.Text) + Convert.ToInt32(txtComplementoElem.Text);
                    //        break;
                    //    case 1:         //Complemento de Folio (Por Solicitud Incompleta)
                    //        totalNoElementos = Convert.ToInt32(txtNoElementos.Text);
                    //        break;
                    //    case 2:         //Complemento de Folio (Por Operativo)
                    //        totalNoElementos = Convert.ToInt32(txtComplementoElem.Text);
                    //        break;
                    //    case 3:         //Complemento de Folio (Por Evento)
                    //        totalNoElementos = Convert.ToInt32(txtComplementoElem.Text);
                    //        break;
                    //    default:
                    //        totalNoElementos = 1;
                    //        break;
                    //}
                    foreach (solicitud_art_detail articuloContenido in solicitud.solicitud_art_details)
                    {
                        double resultado;
                        double gramaje;
                        double vu;
                        solicitud_art_detail articulo = ctx.solicitud_art_details.Where(a => a.id == articuloContenido.id).FirstOrDefault();
                        //CONSEGUIR EL VALOR DE GRAMAJE
                        cat_gramaje gramajeSeleccionado = articulo.cat_licitacion.cat_gramaje;
                        gramaje = gramajeSeleccionado != null ? (double)gramajeSeleccionado.gramajes : 1;
                        //CONSEGUIR EL VALOR DE VECES A USAR
                        vu = articulo.uv != null ? (double)articulo.uv : 0;
                        resultado = totalNoElementos * gramaje * vu;
                        articulo.cantidad = decimal.Parse(resultado.ToString());
                        ctx.SaveChanges();
                    }
                    GVArticulos.DataBind();
                    //Label lblmsjActualizadaTabla = (Label)fvAgregarArticulo.FindControl("lblmsjActualizadaTabla");
                    //lblmsjActualizadaTabla.Text = "Cantidades actualizadas con éxito, favor de verificarlas";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Cantidades actualizadas con éxito, favor de verificarlas')", true);
                }
            }
        }

        protected void txtNoElementos_TextChanged(object sender, EventArgs e)
        {
            cantidadTotalMostrar();
            if (txtNoElementos.Equals(""))
                txtNoElementos.Text = "0";
        }

        protected void txtComplementoElem_TextChanged(object sender, EventArgs e)
        {
            cantidadTotalMostrar();
            if (txtComplementoElem.Equals(""))
                txtComplementoElem.Text = "0";
        }
        public void InicializarPager(GridView gridView, GridViewRow gvFilaPager, Page pager, string ddlPaginador)
        {
            int pagActual = gridView.PageIndex;
            int pagTotales = gridView.PageCount;
            ImageButton btnFirst = (ImageButton)gvFilaPager.FindControl("imgBtnPrimera");
            ImageButton btnPrevious = (ImageButton)gvFilaPager.FindControl("imgBtnAnterior");
            ImageButton btnNext = (ImageButton)gvFilaPager.FindControl("imgBtnSiguiente");
            ImageButton btnLast = (ImageButton)gvFilaPager.FindControl("imgBtnUltima");
            btnFirst.Enabled = btnPrevious.Enabled = (pagActual != 0);
            btnNext.Enabled = btnLast.Enabled = (pagActual < (pagTotales - 1));
            DropDownList ddlSelectPag = (DropDownList)gvFilaPager.FindControl(ddlPaginador);
            ddlSelectPag.Items.Clear();
            for (int i = 1; i <= gridView.PageCount; i++)
            {
                ddlSelectPag.Items.Add(i.ToString());
            }
            ddlSelectPag.SelectedIndex = pagActual;
            string strPgeIndx = "Página " + Convert.ToString(gridView.PageIndex + 1) + " de " + gridView.PageCount.ToString();
            Label lblpageindx = (Label)gvFilaPager.FindControl("lblPagActual");
            lblpageindx.Text = strPgeIndx;
            //decimal importeTotal = Convert.ToDecimal(Session["ImporteTotal"]);
            //string cantidad = String.Format("{0:c}", importeTotal);
            //Label lblImporteTotalSup = (Label)gvFilaPager.FindControl("lblImporteTotal");
            //Label lblImporteTotalInf = (Label)gvFilaPager.FindControl("lblImporteTotal");
            //lblImporteTotalSup.Text = "Importe Total: " + cantidad;
            //lblImporteTotalInf.Text = "Importe Total: " + cantidad;
        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            GVArticulos.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void GVArticulos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVArticulos, e.Row, this, "ddlSelector");
            }
        }

        protected void GVArticulos_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            using (alimentacionEntities context = new alimentacionEntities())
            {
                int idArticuloEditado = (int)e.Keys["id"];
                solicitud_art_detail articulo = context.solicitud_art_details.First(x => x.id == idArticuloEditado);
                solicitud_articulos solicitud = context.solicitud_articulos.Find(articulo.solicitud_articulos.id);
                if (solicitud.status != (int)AdministrarEstatus.Estatus.Borrador)
                    addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Edición_Artículo_Solcitud, solicitud, User.Identity.Name, Session["articuloEditado"]);
            }
            actualizarCantidades();
        }

        protected void GVArticulos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            solicitud_art_detail articuloEditado = new solicitud_art_detail();
            articuloEditado.id = (int)e.Keys["id"];
            articuloEditado.cantidad = string.IsNullOrEmpty((string)e.OldValues["cantidad"]) ? 0 : decimal.Parse(e.OldValues["cantidad"].ToString());
            articuloEditado.uv = string.IsNullOrEmpty((string)e.OldValues["uv"]) ? 0 : decimal.Parse(e.OldValues["uv"].ToString());
            //articuloEditado.observacion = (string)e.OldValues["observacion"];
            articuloEditado.observacion = e.OldValues["observacion"] == null ? null : e.OldValues["observacion"].ToString();
            Session["articuloEditado"] = articuloEditado;
        }

        protected void btnGuardarEditado_Click(object sender, EventArgs e)
        {
            solicitudGuardar(false);
        }
        protected void ddlTipoPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
            {
                case (int)TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = false;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = false;

                    alimentacionEntities ctx = new alimentacionEntities();
                    int idSolAct = int.Parse(hfId.Value);
                    solicitud_articulos solicitud = solicitudAComplementar(idSolAct);
                    if (solicitud != null)
                    {
                        lbIdSolAnterior.Text = "COMPLEMENTO AL FOLIO: " + solicitud.folio;
                        Session["idSolicitudAnterior"] = solicitud.id;
                    }

                    else
                    {
                        lbIdSolAnterior.Text = "COMPLEMENTO AL FOLIO: " + "NO DISPONIBLE";
                        Session["idSolicitudAnterior"] = null;
                    }
                    lbIdSolAnterior.Visible = true;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                    lblNElem.Visible = false;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = false;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                    lblNElem.Visible = false;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = false;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)TipoSolicitud.Reposicion:
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = false;
                    ////cv_diaSurtir.Validate();

                    break;
                default:
                    break;
            }
        }

        protected void ddlConcepto_DataBound(object sender, EventArgs e)
        {
            /*LO HACE MUY LENTO*/
            //DropDownList dll = (DropDownList)fvAgregarArticulo.FindControl("ddlConcepto");
            //alimentacionEntities ctx = new alimentacionEntities();
            //foreach (ListItem itemArticulo in dll.Items)
            //{
            //    int idArticulo = int.Parse(itemArticulo.Value);
            //    if (idArticulo != 0 && (bool)!ctx.cat_licitacion.Find(idArticulo).esLicitado)
            //    {
            //        //itemArticulo.Attributes.Add("style", "background-color:#afafaf  ");
            //        itemArticulo.Text += "  (*)";
            //        //background-color:#7c7c7c      color:#7c7c7c    font-weight: bold
            //    }
            //}
        }

        protected void btn_ConfirmarCreacion_Click(object sender, EventArgs e)
        {
            if (Session["idDelegacion"] != null && Session["idUltimaSolicitud"] != null)
            {
                int seleccion = (int)Session["idDelegacion"];
                int idUltSol = (int)Session["idUltimaSolicitud"];
                string mensaje = "";
                Session["idDelegacion"] = null;
                Session["idUltimaSolicitud"] = null;
                solicitud_articulos solicitudCreada = solicitudCrear(seleccion, idUltSol, out mensaje);
                solicitudLlenar(solicitudCreada.id, mensaje);
                mpe_ConfirmaCreacion.Hide();
                btnAddOperativo.Visible = false;
                actualizarCantidades();
            }
        }

        protected void btn_CancelarCreacion_Click(object sender, EventArgs e)
        {
            if (Session["idDelegacion"] != null && Session["idUltimaSolicitud"] != null)
            {
                Session["idDelegacion"] = null;
                Session["idUltimaSolicitud"] = null;
                solicitudLimpiar();
                ddlDelegaciones.SelectedIndex = 0;
                ddlDelegaciones.Items.Clear();
                ddlDelegaciones.Items.Insert(0, new ListItem("-SELECCIONE-", "0"));
                ddlDelegaciones.Enabled = true;
                DDLTiposEntidadCocina.SelectedIndex = 0;
                DDLTiposEntidadCocina.Enabled = true;
                mpe_ConfirmaCreacion.Hide();
            }
        }

        protected void btnAddOperativo_Click(object sender, EventArgs e)
        {

        }

        protected void btn_CrearOP_Click(object sender, EventArgs e)
        {
            if (Session["idOperativoCreado"] == null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                delegaciones nuevoOperativo = new delegaciones();
                nuevoOperativo.delegacion = txtOPNombre.Text;
                nuevoOperativo.elementos = int.Parse(txtOPElementos.Text);
                nuevoOperativo.id_tipo_delegacion = idTipoDestino_Operativo;
                nuevoOperativo.activo = true;
                ctx.delegaciones.Add(nuevoOperativo);
                ctx.SaveChanges();
                Session["idOperativoCreado"] = nuevoOperativo.iddelegacion;
                ddlDelegaciones.Items.Clear();
                ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
                ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.tipo_delegacion.id.Equals(idTipoDestino_Operativo)).ToList();
                ddlDelegaciones.DataBind();
                mpe_msjConfirmCreaOP.Hide();
                lbl_msj.Text = "Operativo con nombre '" + nuevoOperativo.delegacion + "' y con: '" + nuevoOperativo.elementos + "' elementos creado con éxito. Favor de seleccionarlo de la lista de Destinos.";
                mpe_msj.Show();
            }
        }

        protected void btn_CancelaCrearOP_Click(object sender, EventArgs e)
        {

        }

        protected void GVArticulos_PageIndexChanged(object sender, EventArgs e)
        {
            //actualizarCantidadesEnPagers();
        }

        protected void ddlProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["idProveedorSolicitud"] != null)
            {
                int idProveedorSolicitud = (int)Session["idProveedorSolicitud"];
                DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
                int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
                if (idProveedorSeleccionado != idProveedorSolicitud)
                {
                    Session["idProveedorSeleccionado"] = idProveedorSeleccionado;
                    mpe_ConfirmaCambioProveedor.Show();
                }
                else
                {
                    Session["idProveedorSeleccionado"] = null;
                }
            }
            else
            {
                int idSolicitud = int.Parse(hfId.Value);
                if (idSolicitud > 0)
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    if (ctx.solicitud_articulos.Find(idSolicitud).solicitud_art_details.Count == 0)
                    {
                        DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
                        int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
                        Session["idProveedorSeleccionado"] = idProveedorSeleccionado;
                    }
                }
            }
        }

        protected void btn_ConfirmarCambioProveedor_Click(object sender, EventArgs e)
        {
            if (Session["idProveedorSeleccionado"] != null)
            {
                //(13/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = int.Parse(hfId.Value);
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                int idProveedorSeleccionado = (int)Session["idProveedorSeleccionado"];
                if (idProveedorSeleccionado == 0)
                    solicitud.idProveedor = null;
                else
                    solicitud.idProveedor = idProveedorSeleccionado;
                solicitud.solicitud_art_details.Clear();
                ctx.SaveChanges();
                Session["idProveedorSolicitud"] = solicitud.idProveedor;
                Session["idProveedorSeleccionado"] = null;
                GVArticulos.DataBind();
                DropDownList ddlTipoCategoria = (DropDownList)fvAgregarArticulo.FindControl("ddlTipoCat");
                ddlTipoCategoria.ClearSelection();
                fvAgregarArticulo_Limpiar(true);
                actualizarCantidades();
            }
        }
        protected void btn_CancelarCambioProveedor_Click(object sender, EventArgs e)
        {
            if (Session["idProveedorSeleccionado"] != null)
            {
                fvAgregarArticulo.DataBind();
            }
        }

        protected void fvAgregarArticulo_DataBound(object sender, EventArgs e)
        {
            if (fvAgregarArticulo.CurrentMode == FormViewMode.Insert)
            {
                if (!String.IsNullOrEmpty(hfId.Value))
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    int idSolicitud = int.Parse(hfId.Value);
                    if (idSolicitud != 0)
                    {
                        //(13/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                        solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                        DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
                        Session["idProveedorSolicitud"] = solicitud.idProveedor;
                        if (solicitud.idProveedor != null)
                        {
                            ddlProveedor.SelectedValue = solicitud.idProveedor.ToString();
                        }
                        else
                        {
                            ddlProveedor.ClearSelection();
                        }
                    }
                }
            }

        }
    }
}