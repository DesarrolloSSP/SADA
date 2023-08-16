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
using System.Web.Services;
using System.Web.Script.Services;
using System.Data.Objects.SqlClient;
using System.Globalization;

namespace alimentos
{
    [System.Web.Script.Services.ScriptService]
    public partial class ElaboracionSolicitud : System.Web.UI.Page
    {
        //public enum Accion { Edicion, Clonacion, Revision, Clonacion_Reposicion }

        public static int numColEditElim = 8;
        private static int ID_TIPO_DESTINO_CERESO = 7;
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;
        private static int ID_OPERATIVO_EMERGENTE = 23;

        private AdministrarMenus adminMenus = new AdministrarMenus();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
        }
        protected int ObtenerIDAcuerdoPagina()
        {
            int idAcuerdo = int.Parse(hfIdAcuerdoActual.Value);
            idAcuerdo = idAcuerdo != 0 ? idAcuerdo : AdministrarAcuerdos.GetIdAcuerdoActual();
            return idAcuerdo;
        }
        protected void inicializarDefault()
        {
            int idAcuerdoActual = AdministrarAcuerdos.GetIdAcuerdoActual();
            hfIdAcuerdoActual.Value = idAcuerdoActual.ToString();
            lblMenuMostrar.Visible = false;
            imgBtnAsignarMenu.Visible = false;
            check_Menu.Visible = false;
            check_Menu.Enabled = false;
            pnl_ObservacionesRevision.Visible = false;
            pnl_ObservacionesAlimentos.Visible = false;
            imgBtnBorrarArticulos.Visible = false;
            lblBorrarArticulos.Visible = false;
            imgBtn_Maximizar.Visible = false;
            Session["ImporteTotal"] = 0.0;
            Session["idDelegacion"] = null;
            Session["idUltimaSolicitud"] = null;
            Session["idArticuloRepetido"] = null;
            Session["idProveedorSolicitud"] = null;
            Session["RevisionSolicitud"] = null;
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
                    AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case AdministrarSolicitud.AccionSolicitud.Edicion:
                            solicitudEditar();
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion:
                            solicitudClonar();
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                            solicitudClonar();
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                //Para creación
                if (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast))
                {
                    Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx");
                }
                //Por defecto, ocultar lo del agua y tortilla
                edsTipoPedido.WhereParameters[0].DefaultValue = "0";
                edsTipoPedido.DataBind();
                ddlTipoPedido.Enabled = false;
                divArticulos.Visible = false;
                divTortillaYAgua.Visible = false;

                hfId.Value = "0";
                Session["idSolicitudAModificar"] = null;
                Session["Accion_Solicitud"] = null;
                edsLicitacion.WhereParameters.RemoveAt(0);
                //edsLicitacion.WhereParameters.RemoveAt(0);
                btnFinalizar.Visible = false;
                btnFinalizar.Enabled = false;
                btnGuardarEditado.Visible = false;
                btnGuardarEditado.Enabled = false;
                imgBtnBorrarArticulos.Visible = false;
                lblBorrarArticulos.Visible = false;
                lblActualizarRegistros.Visible = false;
                imgbtnActualizarTabla.Visible = false;
                pnlControlesObservaciones.Visible = false;
                pnl_ObservacionesAlimentos.Visible = false;
                pnl_ObservacionesAlmacen.Visible = false;
                pnl_ObservacionesRevision.Visible = false;
                //(18/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                //ddlProveedor.Enabled = (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast));
                ddl_Menu.Visible = check_Menu.Checked;
                ddl_Menu.Enabled = check_Menu.Checked;
                imgBtnAsignarMenu.Visible = check_Menu.Checked;
                imgBtnAsignarMenu.Enabled = check_Menu.Checked;
                Session["idAcuerdoSol"] = ObtenerIDAcuerdoPagina();
            }
            btnAddOperativo.Visible = false;
            //edsMasterDetails.Where = "it.id_solicitud == " + hfId.Value;
            //edsMasterDetails.DataBind();
            //GVArticulos.DataBind();

        }
        private List<tipo_delegacion> tiposDeDestinosPorPersona()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<tipo_delegacion> tiposDestinos = new List<tipo_delegacion>();
            cat_personas usuario = ctx.cat_personas.Where(u => u.usuario == User.Identity.Name).FirstOrDefault();
            if (usuario != null)
            {
                if (usuario.CargoPersona.Equals(AdministrarPersonas.CargoCapturistaDGPRS))
                {
                    tiposDestinos = ctx.tipo_delegacion.Where(tipoDel => tipoDel.id == ID_TIPO_DESTINO_CERESO).ToList();
                }
                else if (usuario.CargoPersona.Equals(AdministrarPersonas.CargoCapturista) || usuario.CargoPersona.Equals(AdministrarPersonas.CargoValidador))
                {
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //tiposDestinos = ctx.tipo_delegacion.Where(tipoDel => tipoDel.id == 15 || tipoDel.id == 1 || tipoDel.id == 9 || tipoDel.id == 16 || tipoDel.id == 23).ToList();
                    tiposDestinos = ctx.tipo_delegacion.Where(tipoDel => tipoDel.id == 23).ToList();
                }
                else
                {
                    tiposDestinos = ctx.tipo_delegacion.Where(tipoDel => tipoDel.id != ID_TIPO_DESTINO_CERESO).ToList();
                }
            }
            else
            {
                tiposDestinos = ctx.tipo_delegacion.Where(tipoDel => tipoDel.id == ID_TIPO_DESTINO_CERESO).ToList();
            }
            return tiposDestinos;
        }
        protected void solicitudEditar()
        {
            int idSolicitudAModificar = (int)Session["idSolicitudAModificar"];
            solicitudLlenar(idSolicitudAModificar, "EDICIÓN DE LA SOLICITUD");
            actualizarCantidades();
        }
        protected void solicitudRevisar()
        {

            int idSolicitudAModificar = (int)Session["idSolicitudAModificar"];
            solicitudLlenar(idSolicitudAModificar, "REVISIÓN DE LA SOLICITUD");
            actualizarCantidades();
        }
        protected void solicitudLlenar(int idSolicitud, string mensaje)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
            int idDelegacion = solicitud.delegacion != null ? (int)solicitud.delegacion : 0;
            delegaciones delegacion = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).FirstOrDefault();
            Session["idAcuerdoSol"] = solicitud.idAcuerdo != null ? solicitud.idAcuerdo : ObtenerIDAcuerdoPagina();
            /********************************************************************************************************************************************/
            #region Sección - Datos Principales
            txtMensaje.Text = mensaje;
            DDLTiposEntidadCocina.SelectedIndex = DDLTiposEntidadCocina.Items.IndexOf(DDLTiposEntidadCocina.Items.FindByValue(delegacion.tipo_delegacion.id.ToString()));
            DDLTiposEntidadCocina.Enabled = false;
            ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).ToList();
            ddlDelegaciones.DataBind();
            ddlDelegaciones.SelectedValue = ddlDelegaciones.Items.FindByText(delegacion.delegacion).Value;
            ddlDelegaciones.Enabled = false;
            //Si el destino no cuenta con posibilidad de agua y tortilla pero es una solicitud de agua y tortilla, aún así mostrar
            //El destino tiene posibilidad de agua y tortilla
            if ((solicitud.delegaciones != null && solicitud.delegaciones.delegaciones_opciones != null && solicitud.delegaciones.delegaciones_opciones.PedidosAguaYTortilla)
                || (solicitud.tipo_pedido.HasValue && solicitud.tipo_pedido == (int)AdminConstantes.TipoSolicitud.AGUA_TORTILLA))
            {
                //Mostrar la opción agua y tortila en el tipo de destino
                edsTipoPedido.WhereParameters[0].DefaultValue = "1";
                edsTipoPedido.DataBind();
            }
            else
            {
                //Ocultarlo
                edsTipoPedido.WhereParameters[0].DefaultValue = "0";
                edsTipoPedido.DataBind();
            }
            if (solicitud.tipo_pedido == null)
            {
                ddlTipoPedido.SelectedValue = ((int)AdminConstantes.TipoSolicitud.Solicitud_Normal).ToString();
            }
            else
            {
                if (Session["Accion_Solicitud"] != null)
                {
                    bool ArtsVisible = solicitud.tipo_pedido != (int)AdminConstantes.TipoSolicitud.AGUA_TORTILLA;
                    divArticulos.Visible = ArtsVisible;
                    divTortillaYAgua.Visible = !ArtsVisible;
                    if (!ArtsVisible)
                    {
                        int idAcuerdo = solicitud.idAcuerdo.Value;
                        //Obtener el agua y tortilla de este año
                        var vals = ctx.cat_licitacion.Where(l => l.idAcuerdo == idAcuerdo && (l.descripcion.Equals(AdminConstantes.AGUA) || l.descripcion.Equals(AdminConstantes.TORTILLA))).
                                Select(l => new
                                {
                                    idAgua = l.descripcion.Equals(AdminConstantes.AGUA) ? l.idarticulo : 0,
                                    idTortilla = l.descripcion.Equals(AdminConstantes.TORTILLA) ? l.idarticulo : 0
                                }).ToList();
                        edsArticulosTA.WhereParameters[0].DefaultValue = vals.FirstOrDefault().idAgua.ToString();
                        edsArticulosTA.WhereParameters[1].DefaultValue = vals.LastOrDefault().idTortilla.ToString();
                        edsArticulosTA.DataBind();
                    }
                    AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case AdministrarSolicitud.AccionSolicitud.Edicion:
                            ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion:
                            ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();//= ((int)TipoSolicitud.Solicitud_Normal).ToString();
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                            ddlTipoPedido.SelectedValue = ((int)AdminConstantes.TipoSolicitud.Reposicion).ToString();
                            break;
                        //case Accion.Revision:
                        //    ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();
                        //    break;
                        default:
                            ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();
                            break;
                    }
                }
            }
            ddlTipoPedido.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //(18/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
            //if (solicitud.cat_proveedores != null)
            //{
            //    ddlProveedor.SelectedValue = solicitud.idProveedor.ToString();
            //    ddlProveedor.DataBind();
            //}
            //else
            //{
            //    ddlProveedor.ClearSelection();
            //}
            //ddlProveedor.Enabled = (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast));
            if (solicitud.solicitud_art_details != null && solicitud.solicitud_art_details.Count != 0)
            {
                lblActualizarRegistros.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                imgbtnActualizarTabla.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                imgBtnBorrarArticulos.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                lblBorrarArticulos.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            }
            else
            {
                lblActualizarRegistros.Visible = false;
                imgbtnActualizarTabla.Visible = false;
                imgBtnBorrarArticulos.Visible = false;
                lblBorrarArticulos.Visible = false;
            }
            txtFolio.Text = solicitud.folio;
            txtFecha.Text = solicitud.fechaCreacion == null ? DateTime.Now.ToString() : solicitud.fechaCreacion.ToString();
            txtNoElementos.Text = (solicitud.no_elementos != null ? (int)solicitud.no_elementos : delegacion.elementos != null ? (int)delegacion.elementos : 0).ToString();
            txtNoElementos.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            txtComplementoElem.Text = (solicitud.elementos_comp != null ? (int)solicitud.elementos_comp : 0).ToString();
            txtComplementoElem.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Agregar Artículos
            check_Menu.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS)); ;
            if (solicitud.idMenuUtilizado != null)
            {
                check_Menu.Checked = true;
                check_Menu.Visible = true;
                lblMenuMostrar.Visible = true;
                ddl_Menu.Visible = check_Menu.Checked;
                ddl_Menu.Enabled = check_Menu.Checked && (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                ddl_Menu.DataBind();
                ddl_Menu.SelectedValue = solicitud.idMenuUtilizado.ToString();
                ddl_Menu.DataBind();
                imgBtnAsignarMenu.Visible = check_Menu.Checked;
                imgBtnAsignarMenu.Enabled = check_Menu.Checked && (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                rfv_Menu.Visible = check_Menu.Checked;
                Session["idMenuAnterior"] = solicitud.idMenuUtilizado;
                Session["idMenuSeleccionado"] = solicitud.idMenuUtilizado;
                Session["puedeReducirseElMenu"] = (bool)solicitud.cat_menu.puedeReducirse;
                Session["porcentajeReduccionElMenu"] = (decimal)solicitud.cat_menu.porcentajeReduccion;
                if (Session["Accion_Solicitud"] != null)
                {
                    AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case AdministrarSolicitud.AccionSolicitud.Edicion:
                            Session["idMenu"] = null;
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion:
                            Session["idMenu"] = null;
                            break;
                        case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                            Session["idMenu"] = null;
                            break;
                        //case Accion.Revision:
                        //    imgBtnAsignarMenu.Visible = false;
                        //    imgBtnAsignarMenu.Enabled = false;
                        //    Session["idMenu"] = solicitud.idMenuUtilizado;
                        //    break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                check_Menu.Checked = false;
                check_Menu.Enabled = true;
                check_Menu.Visible = true;
                ddl_Menu.Visible = false;
                ddl_Menu.Enabled = false;
                lblMenuMostrar.Visible = true;
                //imgBtnAsignarMenu.Visible = true;
                Session["idMenuAnterior"] = null;
                Session["idMenuSeleccionado"] = null;
                Session["puedeReducirseElMenu"] = false;
                Session["porcentajeReduccionElMenu"] = 0;
            }
            //imgBtnBorrarArticulos.Visible = true;
            //lblBorrarArticulos.Visible = true;
            imbtn_Agregar.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            GVArticulos.Columns[numColEditElim].Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Datos Complementarios
            txtBoxJustificacionPedido.Text = solicitud.observaciones;
            txtBoxJustificacionPedido.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            txtDiaInicio.Text = solicitud.fechaInicioPeriodo != null ? solicitud.fechaInicioPeriodo.Value.ToShortDateString() : "";
            txtDiaInicio.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            txtDiaFin.Text = solicitud.fechaFinPeriodo != null ? solicitud.fechaFinPeriodo.Value.ToShortDateString() : "";
            txtDiaFin.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            txtDiaSurtir.Text = solicitud.dia_surtir != null ? solicitud.dia_surtir.Value.ToShortDateString() : "";
            txtDiaSurtir.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            txtDomicilio.Text = string.IsNullOrEmpty(solicitud.domicilio_surtir) ? delegacion.direccion : solicitud.domicilio_surtir;
            txtDomicilio.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Firmas
            ////------...ok, ya va el 5° cambio....-----Iluso, ya va el 4° cambio....*Terceros (y espero que últimos) cambios a la sección de firmas*/
            //// Se requiere anexar el Vo.Bo.
            //// Que siempre sean visibles los campos
            //cat_personas persona = null;
            //if (string.IsNullOrEmpty(solicitud.solicita))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
            //    if (persona != null)
            //    {
            //        txtSolicita.Text = persona.NombrePersona.ToUpper();
            //        txtPuestoSolicita.Text = persona.CargoOrganizacional.ToUpper();
            //    }
            //    else
            //    {
            //        txtSolicita.Text = "";
            //        txtPuestoSolicita.Text = "";
            //    }
            //    //celdaSolicita.Visible = (persona != null);
            //    //celdaSolicitaTxt.Visible = (persona != null);
            //}
            //else
            //{
            //    txtSolicita.Text = solicitud.solicita.ToUpper();
            //    txtPuestoSolicita.Text = solicitud.cargoOrgSolicita.ToUpper();
            //    //celdaSolicita.Visible = true;
            //    //celdaSolicitaTxt.Visible = true;
            //}
            //txtPuestoSolicita.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //txtSolicita.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //if (string.IsNullOrEmpty(solicitud.reviso))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
            //    if (persona != null)
            //    {
            //        txtValida.Text = persona.NombrePersona.ToUpper();
            //        txtPuestoValida.Text = persona.CargoOrganizacional.ToUpper();
            //    }
            //    else
            //    {
            //        txtValida.Text = "";
            //        txtPuestoValida.Text = "";
            //    }
            //    //celdaRevisa.Visible = (persona != null);
            //    //celdaRevisaTxt.Visible = (persona != null);
            //}
            //else
            //{
            //    txtValida.Text = solicitud.reviso.ToUpper();
            //    txtPuestoValida.Text = solicitud.cargoOrgRevisa.ToUpper();
            //    //celdaRevisa.Visible = true;
            //    //celdaRevisaTxt.Visible = true;
            //}
            //txtPuestoValida.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //txtValida.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //if (string.IsNullOrEmpty(solicitud.autorizo))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
            //    txtAutoriza.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
            //    txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            //}
            //else
            //{
            //    txtAutoriza.Text = solicitud.autorizo.ToUpper();
            //    txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza.ToUpper();
            //}
            //txtPuestoAutoriza.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //txtAutoriza.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //if (string.IsNullOrEmpty(solicitud.vobo))
            //{
            //    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
            //    txtVoBo.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
            //    txtPuestoVoBo.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
            //}
            //else
            //{
            //    txtVoBo.Text = solicitud.vobo.ToUpper();
            //    txtPuestoVoBo.Text = solicitud.cargoOrgVoBo.ToUpper();
            //}
            //txtPuestoVoBo.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            //txtVoBo.Enabled = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
            if (Session["Accion_Solicitud"] != null)
            {
                AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                switch (accion)
                {
                    case AdministrarSolicitud.AccionSolicitud.Edicion:
                        txtSolicita.Text = solicitud.solicita != null ? solicitud.solicita.ToUpper() : "";
                        txtPuestoSolicita.Text = solicitud.cargoOrgSolicita != null ? solicitud.cargoOrgSolicita.ToUpper() : "";

                        txtValida.Text = solicitud.reviso != null ? solicitud.reviso.ToUpper() : "";
                        txtPuestoValida.Text = solicitud.cargoOrgRevisa != null ? solicitud.cargoOrgRevisa.ToUpper() : "";

                        txtAutoriza.Text = solicitud.autorizo != null ? solicitud.autorizo.ToUpper() : "";
                        txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza != null ? solicitud.cargoOrgAutoriza.ToUpper() : "";

                        txtVoBo.Text = solicitud.vobo != null ? solicitud.vobo.ToUpper() : "";
                        txtPuestoVoBo.Text = solicitud.cargoOrgVoBo != null ? solicitud.cargoOrgVoBo.ToUpper() : "";
                        break;
                    case AdministrarSolicitud.AccionSolicitud.Clonacion:
                        txtSolicita.Text = solicitud.solicita != null ? solicitud.solicita.ToUpper() : "";
                        txtPuestoSolicita.Text = solicitud.cargoOrgSolicita != null ? solicitud.cargoOrgSolicita.ToUpper() : "";

                        txtValida.Text = solicitud.reviso != null ? solicitud.reviso.ToUpper() : "";
                        txtPuestoValida.Text = solicitud.cargoOrgRevisa != null ? solicitud.cargoOrgRevisa.ToUpper() : "";

                        txtAutoriza.Text = solicitud.autorizo != null ? solicitud.autorizo.ToUpper() : "";
                        txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza != null ? solicitud.cargoOrgAutoriza.ToUpper() : "";

                        txtVoBo.Text = solicitud.vobo != null ? solicitud.vobo.ToUpper() : "";
                        txtPuestoVoBo.Text = solicitud.cargoOrgVoBo != null ? solicitud.cargoOrgVoBo.ToUpper() : "";
                        break;
                    case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                        txtSolicita.Text = solicitud.solicita != null ? solicitud.solicita.ToUpper() : "";
                        txtPuestoSolicita.Text = solicitud.cargoOrgSolicita != null ? solicitud.cargoOrgSolicita.ToUpper() : "";

                        txtValida.Text = solicitud.reviso != null ? solicitud.reviso.ToUpper() : "";
                        txtPuestoValida.Text = solicitud.cargoOrgRevisa != null ? solicitud.cargoOrgRevisa.ToUpper() : "";

                        txtAutoriza.Text = solicitud.autorizo != null ? solicitud.autorizo.ToUpper() : "";
                        txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza != null ? solicitud.cargoOrgAutoriza.ToUpper() : "";

                        txtVoBo.Text = solicitud.vobo != null ? solicitud.vobo.ToUpper() : "";
                        txtPuestoVoBo.Text = solicitud.cargoOrgVoBo != null ? solicitud.cargoOrgVoBo.ToUpper() : "";
                        break;
                    default:
                        cat_personas persona = null;
                        if (string.IsNullOrEmpty(solicitud.solicita))
                        {
                            persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                            if (persona != null)
                            {
                                txtSolicita.Text = persona.NombrePersona.ToUpper();
                                solicitud.solicita = persona.NombrePersona.ToUpper();
                                txtPuestoSolicita.Text = persona.CargoOrganizacional.ToUpper();
                                solicitud.cargoOrgSolicita = persona.CargoOrganizacional.ToUpper();
                            }
                            else
                            {
                                txtSolicita.Text = "";
                                txtPuestoSolicita.Text = "";
                            }
                        }
                        //else
                        //{
                        //    txtSolicita.Text = solicitud.solicita.ToUpper();
                        //    txtPuestoSolicita.Text = solicitud.cargoOrgSolicita.ToUpper();
                        //}
                        if (string.IsNullOrEmpty(solicitud.reviso))
                        {
                            persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                            if (persona != null)
                            {
                                txtValida.Text = persona.NombrePersona.ToUpper();
                                solicitud.reviso = persona.NombrePersona.ToUpper();
                                txtPuestoValida.Text = persona.CargoOrganizacional.ToUpper();
                                solicitud.cargoOrgRevisa = persona.CargoOrganizacional.ToUpper();
                            }
                            else
                            {
                                txtValida.Text = "";
                                txtPuestoValida.Text = "";
                            }
                        }
                        //else
                        //{
                        //    txtValida.Text = solicitud.reviso.ToUpper();
                        //    txtPuestoValida.Text = solicitud.cargoOrgRevisa.ToUpper();
                        //}
                        if (string.IsNullOrEmpty(solicitud.autorizo))
                        {
                            persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                            txtAutoriza.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
                            solicitud.autorizo = persona != null ? persona.NombrePersona.ToUpper() : "";
                            txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                            solicitud.cargoOrgAutoriza = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                        }
                        //else
                        //{
                        //    txtAutoriza.Text = solicitud.autorizo.ToUpper();
                        //    txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza.ToUpper();
                        //}
                        if (string.IsNullOrEmpty(solicitud.vobo))
                        {
                            persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
                            txtVoBo.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
                            solicitud.vobo = persona != null ? persona.NombrePersona.ToUpper() : "";
                            txtPuestoVoBo.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                            solicitud.cargoOrgVoBo = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                        }
                        //else
                        //{
                        //    txtVoBo.Text = solicitud.vobo.ToUpper();
                        //    txtPuestoVoBo.Text = solicitud.cargoOrgVoBo.ToUpper();
                        //}
                        ctx.SaveChanges();
                        break;
                }
            }
            else
            {
                cat_personas persona = null;
                if (string.IsNullOrEmpty(solicitud.solicita))
                {
                    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                    if (persona != null)
                    {
                        txtSolicita.Text = persona.NombrePersona.ToUpper();
                        solicitud.solicita = persona.NombrePersona.ToUpper();
                        txtPuestoSolicita.Text = persona.CargoOrganizacional.ToUpper();
                        solicitud.cargoOrgSolicita = persona.CargoOrganizacional.ToUpper();
                    }
                    else
                    {
                        txtSolicita.Text = "";
                        txtPuestoSolicita.Text = "";
                    }
                }
                //else
                //{
                //    txtSolicita.Text = solicitud.solicita.ToUpper();
                //    txtPuestoSolicita.Text = solicitud.cargoOrgSolicita.ToUpper();
                //}
                if (string.IsNullOrEmpty(solicitud.reviso))
                {
                    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                    if (persona != null)
                    {
                        txtValida.Text = persona.NombrePersona.ToUpper();
                        solicitud.reviso = persona.NombrePersona.ToUpper();
                        txtPuestoValida.Text = persona.CargoOrganizacional.ToUpper();
                        solicitud.cargoOrgRevisa = persona.CargoOrganizacional.ToUpper();
                    }
                    else
                    {
                        txtValida.Text = "";
                        txtPuestoValida.Text = "";
                    }
                }
                //else
                //{
                //    txtValida.Text = solicitud.reviso.ToUpper();
                //    txtPuestoValida.Text = solicitud.cargoOrgRevisa.ToUpper();
                //}
                if (string.IsNullOrEmpty(solicitud.autorizo))
                {
                    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                    txtAutoriza.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
                    solicitud.autorizo = persona != null ? persona.NombrePersona.ToUpper() : "";
                    txtPuestoAutoriza.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                    solicitud.cargoOrgAutoriza = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                }
                //else
                //{
                //    txtAutoriza.Text = solicitud.autorizo.ToUpper();
                //    txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza.ToUpper();
                //}
                if (string.IsNullOrEmpty(solicitud.vobo))
                {
                    persona = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(idDelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
                    txtVoBo.Text = persona != null ? persona.NombrePersona.ToUpper() : "";
                    solicitud.vobo = persona != null ? persona.NombrePersona.ToUpper() : "";
                    txtPuestoVoBo.Text = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                    solicitud.cargoOrgVoBo = persona != null ? persona.CargoOrganizacional.ToUpper() : "";
                }
                //else
                //{
                //    txtVoBo.Text = solicitud.vobo.ToUpper();
                //    txtPuestoVoBo.Text = solicitud.cargoOrgVoBo.ToUpper();
                //}
                ctx.SaveChanges();
            }
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Datos Internos
            txtDI_Elaboro.Text = solicitud.userName.ToUpper();
            lblDI_RevisadoInterno.Visible = !String.IsNullOrEmpty(solicitud.revisoDalimentos);
            txtDI_RevisadoInterno.Visible = !String.IsNullOrEmpty(solicitud.revisoDalimentos);
            txtDI_RevisadoInterno.Text = !String.IsNullOrEmpty(solicitud.revisoDalimentos) ? solicitud.revisoDalimentos.ToUpper() : "";
            lblDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Text = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos) ? solicitud.revisoDabastecimientos : "";
            lblDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Text = !String.IsNullOrEmpty(solicitud.revisoDalmacen) ? solicitud.revisoDalmacen : "";
            #endregion
            /********************************************************************************************************************************************/
            #region Sección Flotante - Revisión de Solicitud
            pnlControlesObservaciones.Visible = true;
            //QUE SEA VISIBLE EL PANEL DE OBSERVACIONES DE CAPTURISTA
            pnl_ObservacionesAlimentos.Visible = true;
            if (!string.IsNullOrEmpty(solicitud.observacionesCapturista))
            {
                txtObservAlim.Text = solicitud.observacionesCapturista;
            }
            else
            {
                txtObservAlim.Text = "";
            }
            bool esRevision = false;
            if (Session["Accion_Solicitud"] != null)
            {
                AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                switch (accion)
                {
                    case AdministrarSolicitud.AccionSolicitud.Edicion:
                        esRevision = false;
                        //MOSTRAR BOTONES Y PÁNELES ACORDE A SI TIENEN DATOS DE OBSERVACIONES O NO
                        if (!string.IsNullOrEmpty(solicitud.observacionesAbastecimientos))
                        {
                            imgbtn_MostrarObservAbast.Visible = true;
                            pnl_ObservacionesRevision.Visible = true;
                            txtObservRev.Text = solicitud.observacionesAbastecimientos;
                            lblABASTECIMIENTOS.Visible = true;
                        }
                        else
                        {
                            imgbtn_MostrarObservAbast.Visible = false;
                            lblABASTECIMIENTOS.Visible = false;
                            pnl_ObservacionesRevision.Visible = false;
                        }
                        if (!string.IsNullOrEmpty(solicitud.observacionesAlmacen))
                        {
                            imgbtn_MostrarObservAlmacen.Visible = true;
                            pnl_ObservacionesAlmacen.Visible = true;
                            txtObservAlmacen.Text = solicitud.observacionesAlmacen;
                            lblALMACEN.Visible = true;
                        }
                        else
                        {
                            imgbtn_MostrarObservAlmacen.Visible = false;
                            pnl_ObservacionesAlmacen.Visible = false;
                            lblALMACEN.Visible = false;
                        }
                        break;
                    case AdministrarSolicitud.AccionSolicitud.Clonacion:
                        esRevision = false;
                        break;
                    case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                        esRevision = false;
                        break;
                    //case AdministrarSolicitud.AccionSolicitud.Revision:
                    //esRevision = true;
                    //imgBtnBorrarArticulos.Visible = false;
                    //lblBorrarArticulos.Visible = false;
                    //pnlControlesRevision.Visible = true;
                    //pnl_ObservacionesRevision.Visible = true;
                    //txtObservRev.Text = solicitud.observacionesAbastecimientos;
                    //txtObservAlim.Text = solicitud.observacionesCapturista;
                    //txtObservAlim.Enabled = false;
                    //btnGuardarObservAlim.Visible = false;
                    //btnGuardarObservAlim.Enabled = false;
                    //asignacionProveedores_inicizalizar(solicitud);
                    //break;
                    default:
                        break;
                }
            }
            else
            {
                imgbtn_MostrarObservAbast.Visible = false;
                lblABASTECIMIENTOS.Visible = false;
                imgbtn_MostrarObservAlmacen.Visible = false;
                lblALMACEN.Visible = false;
            }
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            #endregion
            /********************************************************************************************************************************************/
            btnFinalizar.Visible = !esRevision;
            btnFinalizar.Enabled = !esRevision;
            btnGuardarEditado.Visible = !esRevision;
            btnGuardarEditado.Enabled = !esRevision;
            //imfBtn_VerObservRev.Visible = false;
            //imfBtn_VerObservRev.Enabled = false;
            hfId.Value = solicitud.id.ToString();

            //if ((int)Session["idAcuerdoSol"] == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2014)
            //{
            //    lblBorrarArticulos.Text = "BORRAR ARTÍCULOS, QUITAR EL MENÚ Y ACTUALIZAR CATÁLOGOS AL ACUERDO 2015";
            //}
            if ((int)Session["idAcuerdoSol"] != ObtenerIDAcuerdoPagina())
            {
                lblBorrarArticulos.Text = "BORRAR ARTÍCULOS, QUITAR EL MENÚ Y ACTUALIZAR CATÁLOGOS AL NUEVO ACUERDO";
            }
            else
            {
                lblBorrarArticulos.Text = "BORRAR ARTÍCULOS Y QUITAR EL MENÚ";
            }

            //fvAgregarArticulo.DataBind();
            LimpiarArticulosForm();
        }
        private void asignacionProveedores_inicizalizar(solicitud_articulos solicitud)
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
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
            int idSolicitud = Convert.ToInt32(hfId.Value);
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
        //Método modificado para la versión 2.0 (La sección de Mes y Año se eliminan del folio, a sulicitud de Abastecimientos)
        //protected string solicitudCrearNuevoFolio(int idDestino)
        //{
        //    //003/0012
        //    //003/0012-D
        //    string folio = "";
        //    string inicioFolio = "";
        //    string medioFolio = "";
        //    //string finFolio = "";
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
        //    //finFolio = mes + fecha.Year.ToString().Substring(2);
        //    folio = inicioFolio + "/" + medioFolio;// +"/" + finFolio;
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
                    if (folio.IndexOf("-R") >= 0)        //Si es una reposición,no hacer nada y continuar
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
            try
            {
                divArticulos.Visible = true;
            }
            catch (Exception ex) { }
            nuevoFolio = inicioFolio + "/" + consecFolio;
            return nuevoFolio;
        }
        protected solicitud_articulos solicitudCopiar(solicitud_articulos solicitudBase)
        {
            solicitud_articulos nuevaSolicitud = new solicitud_articulos();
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
            nuevaSolicitud.domicilio_surtir = solicitudBase.domicilio_surtir;

            nuevaSolicitud.no_elementos = solicitudBase.no_elementos;
            nuevaSolicitud.elementos_comp = solicitudBase.elementos_comp;

            /*Comentado debido a que se implementó la lógica de las firmas 14/05/14*/
            nuevaSolicitud.solicita = solicitudBase.solicita;
            nuevaSolicitud.cargoOrgSolicita = solicitudBase.cargoOrgSolicita;
            nuevaSolicitud.reviso = solicitudBase.reviso;
            nuevaSolicitud.cargoOrgRevisa = solicitudBase.cargoOrgRevisa;
            nuevaSolicitud.autorizo = solicitudBase.autorizo;
            nuevaSolicitud.cargoOrgAutoriza = solicitudBase.cargoOrgAutoriza;
            nuevaSolicitud.vobo = solicitudBase.vobo;
            nuevaSolicitud.cargoOrgVoBo = solicitudBase.cargoOrgVoBo;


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
            //nuevaSolicitud.fechaInicioPeriodo = solicitudBase.fechaInicioPeriodo;
            //nuevaSolicitud.fechaFinPeriodo = solicitudBase.fechaFinPeriodo;
            //nuevaSolicitud.periodo_consumo = solicitudBase.periodo_consumo;
            //nuevaSolicitud.dia_surtir = solicitudBase.dia_surtir;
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

            nuevaSolicitud.idAcuerdo = ObtenerIDAcuerdoPagina();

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
            //if (solicitudBase.solicitud_art_details.Count != 0 && (solicitudBase.idAcuerdo == ObtenerIDAcuerdoPagina()))
            //{
            //    decimal importeTotal = Convert.ToDecimal(Session["ImporteTotal"]);
            //    decimal parcial;

            //    if (solicitudBase.solicitud_art_details.Count == 0)
            //    {
            //        importeTotal = 0;
            //    }
            //    else
            //    {
            //        foreach (var item in solicitudBase.solicitud_art_details)                  //Para 'copiar' los artículos elegidos en la anterior solicitud
            //        {
            //            solicitud_art_detail producto = new solicitud_art_detail();
            //            producto.id_solicitud = nuevaSolicitud.id;
            //            producto.id_art_lic = item.id_art_lic;
            //            producto.gramaje = item.gramaje;
            //            producto.articuloGramajeEnBruto = item.articuloGramajeEnBruto;
            //            producto.uv = item.uv;
            //            producto.cantidad = item.cantidad;
            //            producto.observacion = item.observacion;
            //            producto.checkRequisicion = null;
            //            producto.obserRequisicion = null;
            //            producto.medida = item.medida;
            //            producto.fechaRegistro = DateTime.Now;
            //            ctx.solicitud_art_details.Add(producto);
            //            ctx.SaveChanges();

            //            parcial = Convert.ToDecimal(item.cantidad) * Convert.ToDecimal(item.cat_licitacion.precio);
            //            importeTotal += parcial;
            //        }
            //        if (solicitudBase.seLeRetiraronDesechables.HasValue? solicitudBase.seLeRetiraronDesechables.Value:false)
            //        {
            //            solicitud_articulos solicitudSegmentada = ctx.solicitud_articulos.Where(s => s.folio.Equals(solicitudBase.folio + "-D")).FirstOrDefault();
            //            if (solicitudSegmentada != null)
            //            {
            //                foreach (var art in solicitudSegmentada.solicitud_art_details)
            //                {
            //                    solicitud_art_detail producto = new solicitud_art_detail();
            //                    producto.id_solicitud = nuevaSolicitud.id;
            //                    producto.id_art_lic = art.id_art_lic;
            //                    producto.gramaje = art.gramaje;
            //                    producto.articuloGramajeEnBruto = art.articuloGramajeEnBruto;
            //                    producto.uv = art.uv;
            //                    producto.cantidad = art.cantidad;
            //                    producto.observacion = art.observacion;
            //                    producto.checkRequisicion = null;
            //                    producto.obserRequisicion = null;
            //                    producto.medida = art.medida;
            //                    producto.fechaRegistro = DateTime.Now;
            //                    ctx.solicitud_art_details.Add(producto);
            //                    ctx.SaveChanges();
            //                }
            //            }
            //        }
            //    }
            //    //ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
            //    imgbtnActualizarTabla.Visible = true;
            //    lblActualizarRegistros.Visible = true;
            //    imgBtnBorrarArticulos.Visible = true;
            //    lblBorrarArticulos.Visible = true;
            //    //btnActualizarTabla.Visible = true;
            //    //Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
            //    //lblRecalcular.Visible = true;

            //    Session["ImporteTotal"] = importeTotal;
            //    actualizarCantidadesEnPagers();
            //    nuevaSolicitud.idMenuUtilizado = solicitudBase.idMenuUtilizado;
            //    nuevaSolicitud.idAcuerdo = solicitudBase.idAcuerdo;
            //}
            if (solicitudBase.solicitud_art_details.Count != 0)
            {
                if (solicitudBase.idAcuerdo == ObtenerIDAcuerdoPagina())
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
                            producto.articuloGramajeEnBruto = item.articuloGramajeEnBruto;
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
                    Session["ImporteTotal"] = importeTotal;
                    actualizarCantidadesEnPagers();
                    nuevaSolicitud.idMenuUtilizado = solicitudBase.idMenuUtilizado;
                    nuevaSolicitud.idAcuerdo = solicitudBase.idAcuerdo;
                }
                else
                {
                    if (solicitudBase.idMenuUtilizado == null)
                    {
                        solicitud_ClonarArticulosNuevoAcuerdo(solicitudBase, nuevaSolicitud.id);
                        nuevaSolicitud.idMenuUtilizado = null;
                    }
                    nuevaSolicitud.idAcuerdo = ObtenerIDAcuerdoPagina();
                }
                imgbtnActualizarTabla.Visible = true;
                lblActualizarRegistros.Visible = true;
                imgBtnBorrarArticulos.Visible = true;
                lblBorrarArticulos.Visible = true;
            }
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Clonación_de_Solicitud, solicitudBase, User.Identity.Name, nuevaSolicitud.folio);
            solicitudLlenar(nuevaSolicitud.id, "CREACIÓN DE NUEVA SOLICITUD A PARTIR DE OTRA CON FOLIO: " + solicitudBase.folio);
        }
        protected void solicitud_ClonarArticulosNuevoAcuerdo(solicitud_articulos solicitudOrigen, int idSolicitudDestino)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<solicitud_art_detail> listaArticulos = ctx.solicitud_art_details.Where(art => art.id_solicitud == solicitudOrigen.id).ToList();
            foreach (var item in listaArticulos)                  //Para 'copiar' los artículos elegidos en la anterior solicitud
            {
                cat_licitacion articuloEquivalente = ctx.cat_licitacion.Where(a => a.descripcion.Trim().Equals(item.cat_licitacion.descripcion.Trim()) && a.idAcuerdo == ObtenerIDAcuerdoPagina()).FirstOrDefault();
                if (articuloEquivalente != null)
                {
                    solicitud_art_detail nuevoArticulo = new solicitud_art_detail();
                    nuevoArticulo.id_solicitud = idSolicitudDestino;
                    nuevoArticulo.id_art_lic = articuloEquivalente.idarticulo;
                    nuevoArticulo.gramaje = null;
                    nuevoArticulo.articuloGramajeEnBruto = articuloEquivalente.gramajeEnBruto;
                    nuevoArticulo.uv = item.uv;
                    nuevoArticulo.cantidad = item.cantidad;
                    nuevoArticulo.observacion = item.observacion;
                    nuevoArticulo.checkRequisicion = null;
                    nuevoArticulo.obserRequisicion = null;
                    nuevoArticulo.medida = item.medida;
                    nuevoArticulo.fechaRegistro = DateTime.Now;
                    ctx.solicitud_art_details.Add(nuevoArticulo);
                    ctx.SaveChanges();
                }
            }
            if (solicitudOrigen.seLeRetiraronDesechables.HasValue ? solicitudOrigen.seLeRetiraronDesechables.Value : false)
            {
                solicitud_articulos solicitudSegmentada = ctx.solicitud_articulos.Where(s => s.folio.Equals(solicitudOrigen.folio + "-D")).FirstOrDefault();
                if (solicitudSegmentada != null)
                {

                    List<solicitud_art_detail> listaArticulosSegmentada = ctx.solicitud_art_details.Where(art => art.id_solicitud == solicitudSegmentada.id).ToList();
                    foreach (var item in listaArticulosSegmentada)                  //Para 'copiar' los artículos elegidos en la anterior solicitud
                    {
                        cat_licitacion articuloEquivalente = ctx.cat_licitacion.Where(a => a.descripcion.Trim().Equals(item.cat_licitacion.descripcion.Trim()) && a.idAcuerdo == ObtenerIDAcuerdoPagina()).FirstOrDefault();
                        if (articuloEquivalente != null)
                        {
                            solicitud_art_detail nuevoArticulo = new solicitud_art_detail();
                            nuevoArticulo.id_solicitud = idSolicitudDestino;
                            nuevoArticulo.id_art_lic = articuloEquivalente.idarticulo;
                            nuevoArticulo.gramaje = null;
                            nuevoArticulo.articuloGramajeEnBruto = articuloEquivalente.gramajeEnBruto;
                            nuevoArticulo.uv = item.uv;
                            nuevoArticulo.cantidad = item.cantidad;
                            nuevoArticulo.observacion = item.observacion;
                            nuevoArticulo.checkRequisicion = null;
                            nuevoArticulo.obserRequisicion = null;
                            nuevoArticulo.medida = item.medida;
                            nuevoArticulo.fechaRegistro = DateTime.Now;
                            ctx.solicitud_art_details.Add(nuevoArticulo);
                            ctx.SaveChanges();
                        }
                    }
                }
            }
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
        protected void solicitudLimpiar(bool limpiarTipoDelegacion)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            ddlTipoPedido.ClearSelection();
            if (limpiarTipoDelegacion)
                DDLTiposEntidadCocina.ClearSelection();
            btnAddOperativo.Visible = false;
            ddlDelegaciones.Items.Clear();
            ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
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
            txtBoxJustificacionPedido.Text = "";
            ddlTipoPedido.SelectedIndex = 0;
            ddlTipoCat.SelectedIndex = 0;
            //txtLugar.Text = "";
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
            txtVoBo.Text = "";
            txtPuestoVoBo.Text = "";
            //txtReviso.Text = "";
            //txtAutorizo.Text = "";
            //txtSolicita.Text = "";
            //lblPuestoReviso.Text = "";
            //lblPuestoAutorizo.Text = "";
            //lblPuestoSolicita.Text = "";
            hfId.Value = null;
            hidArtf.Value = null;
            btnFinalizar.Visible = false;
            btnFinalizar.Enabled = false;
            btnGuardarEditado.Visible = false;
            btnGuardarEditado.Enabled = false;
            pnlControlesObservaciones.Visible = false;
            pnl_ObservacionesAlimentos.Visible = false;
            pnl_ObservacionesRevision.Visible = false;
            pnl_ObservacionesAlmacen.Visible = false;
        }

        //protected void ddlNoControl_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //}



        //protected void actualizaDDLs(string ddlControl)
        //{
        //    DropDownList ddl = (DropDownList)fvAgregarArticulo.Row.FindControl(ddlControl);
        //    int i = Convert.ToInt32(ddl.SelectedValue.ToString());
        //    //muestraclave(i);
        //    //muestraconcepto(i);
        //    //muestramedida(i);
        //    muestraexistencia(i);
        //    //muestracategoria(i); Se comentó debido a la simplificación para complacer a Abastecimientos
        //    //muestragramaje(i);
        //}
        //protected void muestraconcepto(int id)
        //{
        //    //DropDownList ddlConcepto = null;
        //    //ddlConcepto = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
        //    //if (ddlConcepto != null)
        //    //{
        //    //    if (id != 0)        //Si no dio clic en -SELECCIONE-
        //    //    {
        //    //        alimentacionEntities ctx = new alimentacionEntities();
        //    //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
        //    //        ddlConcepto.SelectedValue = ielemento.idarticulo.ToString();

        //    //    }
        //    //    else
        //    //    {
        //    //        ddlConcepto.SelectedValue = id.ToString();
        //    //    }
        //    //}
        //}
        //protected void muestraclave(int id)
        //{
        //    //DropDownList ddlClave = null;
        //    //ddlClave = fvAgregarArticulo.FindControl("ddl_Clave") as DropDownList;
        //    //if (ddlClave != null)
        //    //{
        //    //    if (id != 0)        //Si no dio clic en -SELECCIONE-
        //    //    {
        //    //        alimentacionEntities ctx = new alimentacionEntities();
        //    //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
        //    //        ddlClave.SelectedValue = ielemento.idarticulo.ToString();

        //    //    }
        //    //    else
        //    //    {
        //    //        ddlClave.SelectedValue = id.ToString();
        //    //    }
        //    //}
        //}
        //protected void muestramedida(int id)
        //{
        //    //DropDownList ddlmedida = null;
        //    //ddlmedida = fvAgregarArticulo.FindControl("ddlmedida") as DropDownList;
        //    //if (ddlmedida != null)
        //    //{
        //    //    if (id != 0)        //Si no dio clic en -SELECCIONE-
        //    //    {
        //    //        alimentacionEntities ctx = new alimentacionEntities();
        //    //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
        //    //        if (ielemento.medida != null)
        //    //        {
        //    //            ddlmedida.SelectedValue = ielemento.medida.id.ToString();
        //    //            ddlmedida.Enabled = false;
        //    //        }
        //    //        else
        //    //        {
        //    //            ddlmedida.Enabled = true;
        //    //        }
        //    //    }
        //    //    else
        //    //    {
        //    //        ddlmedida.SelectedValue = id.ToString();
        //    //    }
        //    //}
        //}
        //protected void muestraexistencia(int id)
        //{
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    int idDelegacion = Convert.ToInt32(ddlDelegaciones.SelectedValue);
        //    inventario inv = ctx.inventario.Where(i => i.iddelegacion == idDelegacion && i.idarticulo == id).FirstOrDefault();
        //    Label lblExistencia = (Label)fvAgregarArticulo.Row.FindControl("lblEnInventario");
        //    if (inv != null)
        //        lblExistencia.Text = inv.inventariomovil.ToString();
        //    else
        //        lblExistencia.Text = "Sin Registro";
        //}
        //protected void muestracategoria(int id)
        //{
        //    DropDownList ddltipoclas = null;
        //    ddltipoclas = fvAgregarArticulo.FindControl("ddlClasificacion") as DropDownList;
        //    if (ddltipoclas != null)
        //    {
        //        if (id != 0)        //Si no dio clic en -SELECCIONE-
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
        //            if (ielemento.cat_gramaje != null)
        //            {
        //                ddltipoclas.SelectedValue = ielemento.cat_gramaje.idgramaje.ToString();
        //                ddltipoclas.Enabled = false;
        //                //Session["idGramaje"] = ielemento.cat_gramaje.idgramaje.ToString();
        //            }
        //            else
        //            {
        //                ddltipoclas.SelectedIndex = 0;
        //                ddltipoclas.Enabled = true;
        //            }
        //        }
        //        else
        //        {
        //            ddltipoclas.SelectedValue = id.ToString();
        //        }
        //    }
        //}
        //protected void muestragramaje(int id)
        //{
        //    //DropDownList ddlgramajes = null;
        //    //ddlgramajes = fvAgregarArticulo.FindControl("ddlGramajes") as DropDownList;
        //    //if (ddlgramajes != null)
        //    //{
        //    //    if (id != 0)        //Si no dio clic en -SELECCIONE-
        //    //    {
        //    //        alimentacionEntities ctx = new alimentacionEntities();
        //    //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
        //    //        if (ielemento.cat_gramaje != null)
        //    //        {
        //    //            ddlgramajes.SelectedValue = ielemento.cat_gramaje.idgramaje.ToString();
        //    //            ddlgramajes.Enabled = false;
        //    //        }
        //    //        else
        //    //        {
        //    //            ddlgramajes.SelectedIndex = 0;
        //    //        }
        //    //    }
        //    //    else
        //    //    {
        //    //        ddlgramajes.SelectedValue = id.ToString();
        //    //    }
        //    //}
        //}

        //protected void fvAgregarArticulo_ItemInserting(object sender, FormViewInsertEventArgs e)
        //{

        //    HiddenField hfidArtSelecc = hidArtf;//fvAgregarArticulo.Row.FindControl("hidArtf") as HiddenField;
        //    int idArt = 0;
        //    if (int.TryParse(hfidArtSelecc.Value, out idArt))
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        cat_licitacion articulo = ctx.cat_licitacion.Find(idArt);
        //        e.Values["id_solicitud"] = int.Parse(hfId.Value); //ielemento.id;
        //        e.Values["id_art_lic"] = idArt;
        //        //if (articulo.cat_gramaje == null)        //EN CASO DE QUE NO SE SELECCIONE EL GRAMAJE POR SER UN DESECHABLE O QUE NO TENGA ALGO ASIGNADO
        //        //    e.Values["gramaje"] = null;
        //        //else
        //        //    e.Values["gramaje"] = articulo.cat_gramaje.idgramaje;
        //        if (articulo.gramajeEnBruto == null)        //EN CASO DE QUE NO SE SELECCIONE EL GRAMAJE POR SER UN DESECHABLE O QUE NO TENGA ALGO ASIGNADO
        //            e.Values["articuloGramajeEnBruto"] = null;
        //        else
        //            e.Values["articuloGramajeEnBruto"] = articulo.gramajeEnBruto;
        //        decimal tmpvalue;
        //        e.Values["uv"] = decimal.TryParse((string)((TextBox)fvAgregarArticulo.Row.FindControl("txtVU")).Text, out tmpvalue) ?
        //                          tmpvalue : (decimal?)null;  //PARA ERRORES COMO "'Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.'."
        //        e.Values["cantidad"] = decimal.Parse(e.Values["cantidad"].ToString());
        //        e.Values["checkRequisicion"] = null;
        //        e.Values["fechaRegistro"] = DateTime.Now;
        //    }
        //    //DropDownList dll = null;
        //    //dll = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlConcepto");
        //    //DropDownList ddlGramaje = null;
        //    //ddlGramaje = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlGramajes");
        //    //e.Values["id_solicitud"] = int.Parse(hfId.Value); //ielemento.id;
        //    //e.Values["id_art_lic"] = dll.SelectedValue;
        //    //if (int.Parse(ddlGramaje.SelectedValue) == 0)        //EN CASO DE QUE NO SE SELECCIONE EL GRAMAJE POR SER UN DESECHABLE O QUE NO TENGA ALGO ASIGNADO
        //    //    e.Values["gramaje"] = null;
        //    //else
        //    //    e.Values["gramaje"] = int.Parse(ddlGramaje.SelectedValue);
        //    //decimal tmpvalue;
        //    //e.Values["uv"] = decimal.TryParse((string)((TextBox)fvAgregarArticulo.Row.FindControl("txtVU")).Text, out tmpvalue) ?
        //    //                  tmpvalue : (decimal?)null;  //PARA ERRORES COMO "'Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.'."
        //    //e.Values["cantidad"] = decimal.Parse(e.Values["cantidad"].ToString());
        //    //e.Values["checkRequisicion"] = false;
        //    //e.Values["fechaRegistro"] = DateTime.Now;
        //}

        //protected void fvAgregarArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        //{
        //    ////alimentacionEntities ctx = new alimentacionEntities();
        //    ////int idArticuloNuevo = (int)Session["idArticuloNuevo"];
        //    ////solicitud_articulos solicitud = ctx.solicitud_art_details.Where(a => a.id == idArticuloNuevo).FirstOrDefault().solicitud_articulos;
        //    ////if (solicitud.solicitud_art_details.Count != 0)
        //    ////{
        //    //ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
        //    imgbtnActualizarTabla.Visible = true;
        //    lblActualizarRegistros.Visible = true;
        //    imgBtnBorrarArticulos.Visible = true;
        //    lblBorrarArticulos.Visible = true;
        //    //btnActualizarTabla.Visible = true;
        //    ////Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
        //    ////lblRecalcular.Visible = true;
        //    ////}
        //    Session["idArticuloRepetido"] = null;
        //    //actualizarCantidades();
        //    GVArticulos.DataBind();
        //    if (Session["idProveedorSeleccionado"] != null)
        //    {
        //        int idProveedor = (int)Session["idProveedorSeleccionado"];
        //        ////DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");

        //        //(18/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
        //        //ddlProveedor.SelectedValue = idProveedor.ToString();
        //    }
        //    //comportamientoSeleccionArticulo();
        //    hidArtf.Value = "";

        //}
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
            //lblImporteTotal.Text = "Importe Total: " + cantidad;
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
        private void solicitudGuardar(bool finalizar, bool validar)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int var = int.Parse(hfId.Value);
                solicitud_articulos solicitudAGuardar = ctx.solicitud_articulos.Where(x => x.id == var).FirstOrDefault();
                solicitud_articulos solicitudBase = solicitudCopiar(solicitudAGuardar);     //Para el seguimiento, se consigue la solicitud tal cual
                solicitudBase.folio = solicitudAGuardar.folio;
                /********************************************************************************************************************************************/
                #region Sección - Datos Principales
                solicitudAGuardar.tipo_pedido = Convert.ToInt32(ddlTipoPedido.SelectedValue);
                //int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
                ////(18/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                //if (idProveedorSeleccionado != 0)
                //    solicitudAGuardar.idProveedor = idProveedorSeleccionado;
                //else
                //    solicitudAGuardar.cat_proveedores = null;
                switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
                {
                    case (int)AdminConstantes.TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                    case (int)AdminConstantes.TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = 0;
                        break;
                    case (int)AdminConstantes.TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                        solicitudAGuardar.no_elementos = 0;
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                    case (int)AdminConstantes.TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                        solicitudAGuardar.no_elementos = 0;
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                    case (int)AdminConstantes.TipoSolicitud.Reposicion:
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                    case (int)AdminConstantes.TipoSolicitud.Complemento:               // Solicitud Normal
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                    default:
                        solicitudAGuardar.no_elementos = convertirAInt32(txtNoElementos.Text);
                        solicitudAGuardar.elementos_comp = convertirAInt32(txtComplementoElem.Text);
                        break;
                }
                #endregion
                /********************************************************************************************************************************************/
                #region Sección - Agregar Artículos
                //No requiere por el hecho de que son almacenados al momento
                #endregion
                /********************************************************************************************************************************************/
                #region Sección - Datos Complementarios
                solicitudAGuardar.observaciones = txtBoxJustificacionPedido.Text.ToUpper();
                if (!string.IsNullOrEmpty(txtDiaInicio.Text))
                    solicitudAGuardar.fechaInicioPeriodo = DateTime.Parse(txtDiaInicio.Text);
                if (!string.IsNullOrEmpty(txtDiaFin.Text))
                    solicitudAGuardar.fechaFinPeriodo = DateTime.Parse(txtDiaFin.Text);
                if (!string.IsNullOrEmpty(txtDiaInicio.Text) && !string.IsNullOrEmpty(txtDiaFin.Text))
                    solicitudAGuardar.periodo_consumo = crearPeriodo(DateTime.Parse(txtDiaInicio.Text), DateTime.Parse(txtDiaFin.Text)).ToUpper();
                if (!string.IsNullOrEmpty(txtDiaSurtir.Text))
                    solicitudAGuardar.dia_surtir = Convert.ToDateTime(txtDiaSurtir.Text);
                solicitudAGuardar.domicilio_surtir = txtDomicilio.Text.ToUpper();
                #endregion
                /********************************************************************************************************************************************/
                #region Sección - Firmas
                solicitudAGuardar.solicita = txtSolicita.Text.ToUpper();
                solicitudAGuardar.cargoOrgSolicita = txtPuestoSolicita.Text.ToUpper();
                solicitudAGuardar.reviso = txtValida.Text.ToUpper();
                solicitudAGuardar.cargoOrgRevisa = txtPuestoValida.Text.ToUpper();
                solicitudAGuardar.autorizo = txtAutoriza.Text.ToUpper();
                solicitudAGuardar.cargoOrgAutoriza = txtPuestoAutoriza.Text.ToUpper();
                solicitudAGuardar.vobo = txtVoBo.Text.ToString().ToUpper();
                solicitudAGuardar.cargoOrgVoBo = txtPuestoVoBo.Text.ToUpper();
                #endregion
                /********************************************************************************************************************************************/
                #region Sección - Datos Internos
                //Se llenan de forma dinámica, así que no es necesario guardar
                #endregion
                /********************************************************************************************************************************************/
                #region Sección Flotante - Revisión de Solicitud
                //Se almacenan de otra forma, así que no es necesario guardar
                #endregion
                /********************************************************************************************************************************************/
                if (finalizar && solicitudAGuardar.solicitud_art_details.Count > 0)
                {
                    solicitudAGuardar.enuso = false;
                    if (solicitudAGuardar.fechaGuardado == null)
                        solicitudAGuardar.fechaGuardado = DateTime.Now;
                    if (Session["Accion_Solicitud"] != null)
                    {
                        AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                        switch (accion)
                        {
                            case AdministrarSolicitud.AccionSolicitud.Edicion:
                                if (solicitudAGuardar.status == ((int)AdministrarEstatus.Estatus.A_Modificación))
                                {
                                    solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Modificada;
                                }
                                else
                                {
                                    solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Capturada;
                                }
                                break;
                            case AdministrarSolicitud.AccionSolicitud.Clonacion:
                                solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Capturada;
                                break;
                            case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                                solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Capturada;
                                break;
                            //case Accion.Revision:
                            //    //if (validar)
                            //    //    solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Revisada;
                            //    //else
                            //    //    solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.A_Modificación;
                            //    //solicitudAGuardar.revisoDabastecimientos = User.Identity.Name;
                            //    break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Capturada;
                    }
                }
                else if (solicitudAGuardar.status != (int)AdministrarEstatus.Estatus.A_Modificación)
                {
                    solicitudAGuardar.enuso = true;
                }
                if (Convert.ToInt32(ddlTipoPedido.SelectedValue) == (int)AdminConstantes.TipoSolicitud.Complemento_Incompleta)
                {
                    solicitudAGuardar.idSolicitudPadre = Session["idSolicitudAnterior"] != null ? Convert.ToInt32(Session["idSolicitudAnterior"]) : -1;
                }
                else
                {
                    solicitudAGuardar.idSolicitudPadre = -1;
                }
                AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                if (Session["Accion_Solicitud"] != null)
                {
                    AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                    switch (accion)
                    {
                        case AdministrarSolicitud.AccionSolicitud.Edicion:
                            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Edición_de_Solicitud, solicitudAGuardar, User.Identity.Name, solicitudBase);
                            break;
                        //case AdministrarSolicitud.AccionSolicitud.Clonacion:
                        //    break;
                        //case Accion.Revision:
                        //    addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Revisión_de_Solicitud, solicitudAGuardar, User.Identity.Name, solicitudBase);
                        //    break;
                        default:
                            break;
                    }
                }
                ctx.SaveChanges();
                if (finalizar)
                {
                    if (solicitudAGuardar.solicitud_art_details.Count > 0)
                    {
                        //VERIFICAR QUE NO EXISTE NINGÚN ARTÍCULO CON CANTIDAD CERO
                        int total = solicitudAGuardar.solicitud_art_details.Where(s => s.cantidad <= 0).Count();
                        if (total > 0)
                        {
                            lbl_msj.Text = "Existe(n) artículos con cantidad cero (0). Favor de actualizarlos antes de finalizar.";
                            mpe_msj.Show();
                        }
                        else
                        {

                            addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitudAGuardar, User.Identity.Name, null);
                            int idsolicitud = solicitudAGuardar.id;
                            Session["idSolicitud"] = idsolicitud;
                            //Response.Redirect("~/Reportes/ReporteSolicitud.aspx", false);


                            if (Session["Accion_Solicitud"] != null)
                            {
                                AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
                                switch (accion)
                                {
                                    case AdministrarSolicitud.AccionSolicitud.Edicion:
                                        Session["Accion_Solicitud"] = null;
                                        Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
                                        break;
                                    case AdministrarSolicitud.AccionSolicitud.Clonacion:
                                        Session["Accion_Solicitud"] = null;
                                        Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
                                        break;
                                    case AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion:
                                        Session["Accion_Solicitud"] = null;
                                        Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
                                        break;
                                    //case AdministrarSolicitud.AccionSolicitud.Revision:
                                    //    Session["Accion_Solicitud"] = null;
                                    //    Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                                    //    break;
                                    default:
                                        break;
                                }
                            }
                            else
                            {
                                Session["Accion_Solicitud"] = null;
                                Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
                            }
                        }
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
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                var outputLines = new List<string>();
                foreach (var eve in e.EntityValidationErrors)
                {
                    outputLines.Add(string.Format(
                        "{0}: Entity of type \"{1}\" in state \"{2}\" has the following validation errors:",
                        DateTime.Now, eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        outputLines.Add(string.Format(
                            "- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage));
                    }
                }
                //Write to file
                //System.IO.File.AppendAllLines(@"c:\temp\errors.txt", outputLines);
                //throw;

                // Showing it on screen
                throw new Exception(string.Join(",", outputLines.ToArray()));

            }

            //}
            //else {
            //    Response.Write(@"<script type='text/javascript'>alert('Revise la fecha de inicio y fin del periodo actual');</script>");
            //}
        }
        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            solicitudGuardar(true, false);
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
                        //ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
                        imgbtnActualizarTabla.Visible = false;
                        lblActualizarRegistros.Visible = false;
                        imgBtnBorrarArticulos.Visible = false;
                        lblBorrarArticulos.Visible = false;
                        //btnActualizarTabla.Visible = false;
                        //Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
                        //lblRecalcular.Visible = false;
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
                int idSolArtDetail = Convert.ToInt32(GVArticulos.DataKeys[selectedRow.RowIndex].Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_art_detail articulo = ctx.solicitud_art_details.Find(idSolArtDetail);
                //Session["gramajeArtEdit"] = articulo.cat_gramaje == null ? 1 : articulo.cat_gramaje.gramajes;
                Session["gramajeArtEdit"] = articulo.articuloGramajeEnBruto == null ? 0 : articulo.articuloGramajeEnBruto;
                Session["idCategoriaArtEdit"] = articulo.cat_licitacion.idtipocategoria;
                Session["idUnidadMedidaArtEdit"] = articulo.cat_licitacion.idunidadmedida == null ? 0 : articulo.cat_licitacion.idunidadmedida;
                Session["puedeReducirseArtEdit"] = articulo.cat_licitacion.puedeReducirse == null ? false : articulo.cat_licitacion.puedeReducirse;
                Session["idArticuloEditado"] = articulo.id_art_lic;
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
            int idArticulo = Convert.ToInt32(GVArticulos.DataKeys[e.RowIndex].Value);
            using (alimentacionEntities context = new alimentacionEntities())
            {
                AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                solicitud_art_detail articulo = context.solicitud_art_details.First(x => x.id == idArticulo);
                solicitud_articulos solicitud = context.solicitud_articulos.Find(articulo.solicitud_articulos.id);
                //Verficar que si está eliminando el último artículo de la solicitud de esa categoría y proveedor, borrar el registro de la BD
                int numArticulosCatProv = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == articulo.cat_licitacion.idtipocategoria && art.idProveedorAsignado == art.idProveedorAsignado).Count();
                if (numArticulosCatProv == 1)
                {
                    //Era el último, así que a borrar
                    solicitud_proveedores relSolProv = solicitud.solicitud_proveedores.Where(sp => sp.idCategoriaArticulo == articulo.cat_licitacion.idtipocategoria && sp.idProveedor == articulo.idProveedorAsignado).FirstOrDefault();
                    if (relSolProv != null)
                    {
                        context.solicitud_proveedores.Remove(relSolProv);
                        context.SaveChanges();
                    }

                }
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
            //comportamientoSeleccionArticulo("ddlConcepto");
        }
        protected void ddl_Clave_SelectedIndexChanged(object sender, EventArgs e)
        {
            //comportamientoSeleccionArticulo("ddl_Clave");
        }
        //protected void comportamientoSeleccionArticulo(string ddlSeleccionado)
        public void comportamientoSeleccionArticulo()
        {
            //fvAgregarArticulo_Limpiar(false);
            //actualizaDDLs(ddlSeleccionado);
            //DropDownList dll = (DropDownList)fvAgregarArticulo.Row.FindControl(ddlSeleccionado);
            //int idSol = int.Parse(hfId.Value);
            //int idArt = int.Parse(dll.SelectedValue);
            //HiddenField hfidArtSelecc = fvAgregarArticulo.Row.FindControl("hidArtf") as HiddenField;
            int idSol = int.Parse(hfId.Value);
            int idArt = Convert.ToInt32(hidArtf.Value);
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
                    solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    if (Session["idArticuloRepetido"] != null)
                    {
                        int id = (int)detalleSolicitud.id_art_lic;
                        int idRpetido = (int)Session["idArticuloRepetido"];
                        if (id == idRpetido)
                        {
                            e.Row.BackColor = Color.LightSalmon;
                        }
                    }
                    if (Session["RevisionSolicitud"] != null && Convert.ToBoolean(Session["RevisionSolicitud"]))
                    {
                        if (Session["idMenu"] != null)       //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
                        {
                            List<datosArticulos> articulosRevisados = (List<datosArticulos>)Session["listaDeArticulosRevisados"];
                            if (articulosRevisados != null)
                            {
                                datosArticulos articuloRevisado = articulosRevisados.Where(ar => ar.clave == detalleSolicitud.id_art_lic && ar.gramajeEnBruto == detalleSolicitud.articuloGramajeEnBruto).FirstOrDefault();
                                //El artículo que se está analizando de la solicitud es de un menú
                                if (articuloRevisado != null)
                                {
                                    Label info = e.Row.FindControl("lblInfo") as Label;
                                    info.Text = articuloRevisado.mensaje;
                                    e.Row.BackColor = Color.FromArgb(articuloRevisado.rojo, articuloRevisado.verde, articuloRevisado.azul);
                                }
                                else //El artículo que se está analizando de la solicitud NO es de un menú
                                {
                                    //decimal uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
                                    //decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                                    //decimal elementos = cantidadTotalObtener(1);
                                    //decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                                    decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
                                    decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                                    decimal elementos = cantidadElementos();
                                    decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                                    if (Session["idMenuSeleccionado"] != null)
                                    {
                                        //cantidadSolicitud = aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], detalleSolicitud.cat_licitacion, cantidadSolicitud);
                                        cantidadSolicitud = adminMenus.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], detalleSolicitud.cat_licitacion, cantidadSolicitud);
                                    }
                                    cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);

                                    if (detalleSolicitud.cantidad != cantidadSolicitud)
                                    {
                                        Label info = e.Row.FindControl("lblInfo") as Label;
                                        info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                                            " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                                        e.Row.BackColor = Color.FromArgb(255, 214, 198);
                                    }
                                    else
                                    {
                                        Label info = e.Row.FindControl("lblInfo") as Label;
                                        info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                                            " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                                        e.Row.BackColor = Color.FromArgb(136, 216, 159);
                                    }
                                }
                            }
                        }
                        else
                        {
                            //decimal uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
                            //decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                            //decimal elementos = cantidadTotalObtener(1);
                            decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
                            decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                            decimal elementos = cantidadElementos();
                            decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                            cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
                            if (detalleSolicitud.cantidad != cantidadSolicitud)
                            {
                                Label info = e.Row.FindControl("lblInfo") as Label;
                                info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                                    " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                                e.Row.BackColor = Color.FromArgb(255, 214, 198);
                            }
                            else
                            {
                                Label info = e.Row.FindControl("lblInfo") as Label;
                                info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                                    " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                                e.Row.BackColor = Color.FromArgb(136, 216, 159);
                            }
                        }
                    }
                    else /*** LA SOLICITUD NO SE ESTÁ REVISANDO ***/
                    {
                        if (Session["idMenu"] != null)       //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
                        {

                        }
                        else
                        {

                        }
                    }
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
                domicilio_surtir = destino != null ? (string.IsNullOrEmpty(destino.direccion) ? "" : destino.direccion) : "",
                enuso = true,
                delegacion = idDestino,
                status = (int)AdministrarEstatus.Estatus.Borrador,
                idAcuerdo = ObtenerIDAcuerdoPagina(),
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
            //solicitud_articulos solAnterior = ctx.solicitud_articulos.Find(idUltSolicitud); //Para 'copiar' los artículos elegidos en la anterior solicitud-Abastecimientos no lo quiso
            //if (solAnterior != null && solAnterior.solicitud_art_details.Count != 0)       
            //{
            //    foreach (var item in solAnterior.solicitud_art_details)                  
            //    {
            //        solicitud_art_detail producto = new solicitud_art_detail();
            //        producto.id_solicitud = newSolicitud.id;
            //        producto.id_art_lic = item.id_art_lic;
            //        producto.gramaje = item.gramaje;
            //        producto.uv = item.uv;
            //        producto.cantidad = item.cantidad;
            //        producto.observacion = item.observacion;
            //        producto.checkRequisicion = item.checkRequisicion;
            //        producto.obserRequisicion = item.obserRequisicion;
            //        producto.medida = item.medida;
            //        producto.fechaRegistro = DateTime.Now;
            //        ctx.solicitud_art_details.Add(producto);
            //        ctx.SaveChanges();
            //    }
            //}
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
                solicitudLimpiar(true);
            }
            else
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == seleccion).AsEnumerable().LastOrDefault();
                if (ultimaSolicitud != null && ultimaSolicitud.enuso == true)
                {
                    if (ultimaSolicitud.userName.Equals(User.Identity.Name))
                    {
                        Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Edicion;
                        solicitudLlenar(ultimaSolicitud.id, "CONTINUACIÓN DE LA CAPTURA DE LA SOLICITUD");
                        Session["idUltimaSolicitud"] = ultimaSolicitud.id;
                        actualizarCantidades();
                    }
                    else
                    {
                        if (User.IsInRole(AdministrarPersonas.CargoCapturista) && ((int)ultimaSolicitud.status == (int)AdministrarEstatus.Estatus.Borrador))
                        {
                            lbl_msj.Text = "Existe una solicitud sin finalizar con folio: '" + ultimaSolicitud.folio + "' y comenzada por '" + ultimaSolicitud.userName + "'. Debe esperar a que finalice la solicitud para crear otra";
                            solicitudLimpiar(true);
                            mpe_msj.Show();
                        }

                    }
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

        //protected void fvAgregarArticulo_Limpiar(bool limpiarConcepto)
        //{
        //    //ListItem item = null;
        //    //DropDownList ddlACambiar = null;
        //    Label lblACambiar = null;
        //    TextBox txtACambiar = null;
        //    if (limpiarConcepto)
        //    {
        //        //item = new ListItem();
        //        //item.Text = "-SELECCIONE-";
        //        //item.Value = "0";
        //        //ddlACambiar = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
        //        //ddlACambiar.Items.Clear();
        //        //ddlACambiar.Items.Add(item);
        //        txtACambiar = fvAgregarArticulo.FindControl("txtDescripcionArticulo") as TextBox;
        //        txtACambiar.Text = "";
        //        txtACambiar = fvAgregarArticulo.FindControl("txtClaveArticulo") as TextBox;
        //        txtACambiar.Text = "";
        //    }
        //    //string[] idDDLs = new string[] { "ddlmedida", "ddlGramajes" };
        //    //for (int i = 0; i < idDDLs.Length; i++)
        //    //{
        //    //    ddlACambiar = fvAgregarArticulo.FindControl(idDDLs[i]) as DropDownList;
        //    //    ddlACambiar.ClearSelection();
        //    //}
        //    txtACambiar = null;
        //    string[] idDDLs = new string[] { "txt_UMArticulo", "txt_GramajeArticulo" };
        //    for (int i = 0; i < idDDLs.Length; i++)
        //    {
        //        txtACambiar = fvAgregarArticulo.FindControl(idDDLs[i]) as TextBox;
        //        txtACambiar.Text = "";
        //    }
        //    string[] idTxts = new string[3] { "txtVU", "txtCantAPedir", "txtObservacion" };
        //    txtACambiar = null;
        //    for (int i = 0; i < idTxts.Length; i++)
        //    {
        //        txtACambiar = fvAgregarArticulo.FindControl(idTxts[i]) as TextBox;
        //        txtACambiar.Text = "";
        //    }
        //}
        protected void ddlTipoCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            //fvAgregarArticulo_Limpiar(true);
            LimpiarArticulosForm();
            //hfdidTipoCat.Value = ((DropDownList)sender).SelectedValue;
            edsMasterDetails.DataBind();
            GVArticulos.PageIndex = 0;
            GVArticulos.DataBind();
            //string idTipoCat = ((DropDownList)sender).SelectedValue;
            //Session["Cat_Concepto_Art"] = idTipoCat;
            //if (!idTipoCat.Equals("0"))
            //{
            //    edsMasterDetails.Where = "it.cat_licitacion.idtipocategoria == " + ((DropDownList)sender).SelectedValue;
            //    edsMasterDetails.DataBind();
            //    GVArticulos.DataBind();
            //}            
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
            //DropDownList ddlGramajes = (DropDownList)fvAgregarArticulo.Row.FindControl("ddlGramajes");
            //DropDownList ddlClasificacion = (DropDownList)sender;
            //if (ddlClasificacion != null && ddlGramajes != null)
            //{
            //    ddlGramajes.SelectedValue = ddlClasificacion.SelectedValue;
            //    ddlGramajes.Enabled = false;
            //    cantidadTotalMostrar();

            //}
        }

        protected void checkBoxRedondeo_CheckedChanged(object sender, EventArgs e)
        {
            cantidadTotalMostrar();
        }
        protected void cantidadTotalMostrar()
        {

            HiddenField hfidArtSelecc = hidArtf;//fvAgregarArticulo.Row.FindControl("hidArtf") as HiddenField;
            int idArt = 0;
            if (int.TryParse(hfidArtSelecc.Value, out idArt))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                cat_licitacion articulo = ctx.cat_licitacion.Find(idArt);
                decimal cantidad = cantidadTotalObtener(articulo.medida.id);
                if (Session["idMenuSeleccionado"] != null)
                {
                    //cantidad = aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo, cantidad);
                    //cantidad = adminMenus.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo, cantidad);
                    decimal porcentajeReduccionElMenu = 0;
                    decimal.TryParse(Session["porcentajeReduccionElMenu"].ToString(), out porcentajeReduccionElMenu);
                    cantidad = adminMenus.aplicarReduccion((bool)Session["puedeReducirseElMenu"], porcentajeReduccionElMenu, articulo, cantidad);
                }
                cantidad = AdministrarSolicitud.CantidadRedondeada(cantidad, articulo.medida.id, articulo.idtipocategoria);
                //TextBox txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantAPedir");
                txtCantAPedir.Text = cantidad.ToString();
            }
        }
        private int convertirAInt32(string numero)
        {
            string valor = numero.ToString();
            if (string.IsNullOrEmpty(valor))
                return 0;
            else
                return Convert.ToInt32(valor);
        }
        protected int cantidadElementos()
        {
            int totalNoElementos = 0;
            switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
            {
                case (int)AdminConstantes.TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                    totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                    totalNoElementos = convertirAInt32(txtNoElementos.Text);
                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                    totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                    totalNoElementos = convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)AdminConstantes.TipoSolicitud.Reposicion:
                    totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento:               // Solicitud Normal
                    totalNoElementos = convertirAInt32(txtNoElementos.Text) + convertirAInt32(txtComplementoElem.Text);
                    break;
                default:
                    totalNoElementos = 0;
                    break;
            }
            return totalNoElementos;
        }
        protected decimal cantidadTotalObtener(int unidadMedida)
        {
            decimal resultado = 0;
            int totalNoElementos;
            decimal gramaje;
            decimal vu;
            //CONSEGUIR NÚMERO TOTAL DE ELEMENTOS
            totalNoElementos = cantidadElementos();
            //CONSEGUIR EL VALOR DE GRAMAJE
            gramaje = 1;
            //TextBox lblGram = fvAgregarArticulo.FindControl("txt_GramajeArticulo") as TextBox;
            if (!String.IsNullOrEmpty(txt_GramajeArticulo.Text) && decimal.TryParse(txt_GramajeArticulo.Text, out gramaje))
            {
                gramaje = decimal.Parse(txt_GramajeArticulo.Text);
            }
            else
            {
                //gramaje = 1;
                gramaje = 0;
            }
            //CONSEGUIR EL VALOR DE VECES A USAR
            vu = 1;
            //TextBox txtVU = (TextBox)fvAgregarArticulo.Row.FindControl("txtVU");
            if (!txtVU.Text.Equals(""))
                vu = Convert.ToDecimal(txtVU.Text);
            else
                //vu = 1;
                vu = 0;
            resultado = totalNoElementos * gramaje * vu;
            //POLÍTICA DE REDONDEO
            //resultado = AdministrarSolicitud.CantidadRedondeada(resultado, unidadMedida);
            return resultado;
        }
        protected decimal cantidadRedondeada(decimal resultadoMult, int unidadMedida)
        {
            /*Requerimiento de Alimentos y Abastecimientos (pfff al fin uno de las cosas que acordaron)*/
            /*Si la unidad de medida del producto es KILO (Kilogramo) entonces se aplica el criterio => 3.433 sube a 3.500 || 3.423 baja a 3.400*/
            /*Si la unidad de medida del producto no es KILO (Kilogramo) entonces se aplica el criterio => 4.333 sube a 5 || 4.299 baja a 4*/
            // <> Kilo => FRASCO, LITRO, GARRAFA, PIEZA, PAQUETE, BULTO, BOLSA, ROLLO, BALON, CAJA (Hasta el momento - 13/10/14 02:26pm)

            decimal parteEntera = Math.Truncate(resultadoMult);
            decimal decimas = resultadoMult - parteEntera;
            if (unidadMedida != 0)
            {
                if (unidadMedida == ID_TIPO_UNIDADMEDIDA_KILO)
                {
                    if (parteEntera == 0)
                    {
                        return resultadoMult;
                    }
                    else
                    {
                        decimal cantidad = decimas * 10;
                        decimal decima = Math.Truncate(cantidad);
                        if (decima == 0)
                        {
                            if (cantidad >= (decimal)0.3)
                                decima++;
                            decimas = decima / 10;
                        }
                        else
                        {
                            decimal centecimas = cantidad - decima;
                            if (centecimas >= (decimal)0.3)
                                decima++;
                            decimas = decima / 10;
                        }
                    }
                }
                else
                {
                    //if (parteEntera == 0)
                    //{
                    //    return 1;
                    //}
                    //else
                    //{
                    //    if (decimas < (decimal)0.01)
                    //    {
                    //        return 0;
                    //    }
                    //    else
                    //    { 
                    //    }
                    //    if (decimas >= (decimal)0.3)
                    //        parteEntera++;
                    //    decimas = 0;
                    //}
                    if (parteEntera == 0)
                    {
                        if (decimas >= (decimal)0.3)
                        {
                            return 1;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                    else
                    {
                        if (decimas >= (decimal)0.3)
                            parteEntera++;
                        decimas = 0;
                    }
                }
            }
            return (parteEntera + decimas);
        }
        //protected decimal aplicarReduccion(cat_menu menu, cat_licitacion articulo, decimal cantidadAReducir)
        //{
        //    // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
        //    if (menu != null && menu.puedeReducirse != null && (bool)menu.puedeReducirse && menu.porcentajeReduccion != null)
        //    {
        //        if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
        //        {
        //            decimal reduccion = cantidadAReducir * (decimal)menu.porcentajeReduccion;
        //            return cantidadAReducir - reduccion;
        //        }
        //    }
        //    return cantidadAReducir;
        //}
        //protected decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, cat_licitacion articulo, decimal cantidadAReducir)
        //{
        //    // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
        //    if (menuPuedeReducirse)
        //    {
        //        if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
        //        {
        //            decimal reducción = cantidadAReducir * porcentajeReduccion;
        //            return cantidadAReducir - reducción;
        //        }
        //    }
        //    return cantidadAReducir;
        //}
        //protected decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, bool articuloPuedeReducirse, decimal cantidadAReducir)
        //{
        //    // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
        //    if (menuPuedeReducirse)
        //    {
        //        if (articuloPuedeReducirse)
        //        {
        //            decimal reducción = cantidadAReducir * porcentajeReduccion;
        //            return cantidadAReducir - reducción;
        //        }
        //    }
        //    return cantidadAReducir;
        //}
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
            solicitudLimpiar(false);
            int tipodelegacion;
            int.TryParse(DDLTiposEntidadCocina.SelectedValue, out tipodelegacion);
            ddlDelegaciones.Items.Clear();
            ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
            if (persona != null)
            {
                if (persona.CargoPersona.Equals(AdministrarPersonas.CargoCapturistaDGPRS))
                {
                    ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
                }
                else if (persona.CargoPersona.Equals(AdministrarPersonas.CargoCapturista) || persona.CargoPersona.Equals(AdministrarPersonas.CargoValidador))
                {
                    //ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion) && (x.iddelegacion == 86 || x.iddelegacion == 27 || x.iddelegacion == 58 || x.iddelegacion == 60 || x.iddelegacion==88)).ToList();
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(ID_OPERATIVO_EMERGENTE) || (x.tipo_delegacion.id.Equals(tipodelegacion) && (x.iddelegacion == 86 || x.iddelegacion == 27 || x.iddelegacion == 58 || x.iddelegacion == 60 || x.iddelegacion == 88))).ToList();
                    ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(ID_OPERATIVO_EMERGENTE) || (x.tipo_delegacion.id.Equals(tipodelegacion))).ToList().OrderBy(d => d.delegacion);
                }
                else
                {
                    ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
                }
            }
            else
            {
                ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
            }
            //ddlDelegaciones.DataSource = cxt.delegaciones.Where(x => x.tipo_delegacion.id.Equals(tipodelegacion)).ToList();
            ddlDelegaciones.DataBind();
            btnAddOperativo.Visible = (Convert.ToInt32(DDLTiposEntidadCocina.SelectedItem.Value) == ID_OPERATIVO_EMERGENTE);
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
                    int totalNoElementos = cantidadElementos();
                    foreach (solicitud_art_detail articuloContenido in solicitud.solicitud_art_details)
                    {
                        decimal resultado;
                        decimal gramaje;
                        decimal vu;
                        solicitud_art_detail articulo = ctx.solicitud_art_details.Where(a => a.id == articuloContenido.id).FirstOrDefault();
                        //CONSEGUIR EL VALOR DE GRAMAJE
                        gramaje = articulo.articuloGramajeEnBruto != null ? (decimal)articulo.articuloGramajeEnBruto : 0;
                        //CONSEGUIR EL VALOR DE VECES A USAR
                        vu = articulo.uv != null ? (decimal)articulo.uv : 0;
                        resultado = totalNoElementos * gramaje * vu;
                        if (Session["idMenuSeleccionado"] != null)
                        {
                            //resultado = aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo.cat_licitacion, resultado);
                            resultado = adminMenus.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo.cat_licitacion, resultado);
                        }
                        resultado = AdministrarSolicitud.CantidadRedondeada(resultado, articulo.cat_licitacion.medida.id, articulo.cat_licitacion.idtipocategoria);

                        articulo.cantidad = decimal.Parse(resultado.ToString());
                        ctx.SaveChanges();
                    }
                    GVArticulos.DataBind();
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
            solicitudGuardar(false, false);
        }
        protected void ddlTipoPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idSol = int.Parse(hfId.Value);
            int? idTipoSolicitudActual = ctx.solicitud_articulos.Find(idSol).tipo_pedido;
            idTipoSolicitudActual = idTipoSolicitudActual.HasValue ? idTipoSolicitudActual.Value : 0;
            bool SeleccionAguaYTortilla = false;

            switch (Convert.ToInt32(ddlTipoPedido.SelectedValue))
            {
                case (int)AdminConstantes.TipoSolicitud.Solicitud_Normal:               // Solicitud Normal
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento_Incompleta:         //Complemento de Folio (Por Solicitud Incompleta)
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = false;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = false;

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
                case (int)AdminConstantes.TipoSolicitud.Complemento_Operativo:          //Complemento de Folio (Por Operativo)
                    lblNElem.Visible = false;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = false;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento_Evento:             //Complemento de Folio (Por Evento)          //Si, redundante...
                    lblNElem.Visible = false;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = false;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)AdminConstantes.TipoSolicitud.Reposicion:
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = false;
                    ////cv_diaSurtir.Validate();

                    break;
                case (int)AdminConstantes.TipoSolicitud.Complemento:               // Solicitud Normal
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    //cv_diaSurtir.Visible = true;
                    //cv_diaSurtir.Validate();

                    break;
                case (int)AdminConstantes.TipoSolicitud.AGUA_TORTILLA:
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;

                    SeleccionAguaYTortilla = true;
                    //AL SER UN PEDIDO DE AGUA Y TORTILLA, MANDAR MENSAJE DE CONFIRMACIÓN
                    //EN CASO DE ACEPTAR, ELIMINAR TODOS LOS ARTÍCULOS Y MENÚS, PONER EL DDL DE CATEGORÍA EN 'ABARROTES', INHABILITÁNDOLO.
                    //EL EDS DE ARTÍCULOS DE BÚSQUEDA COLOCARLE EL FILTRADO POR ID DE AGUA E ID DE TORTILLA (HACER LA BÚSQUEDA POR TEXTO, PARA MINIMIZAR CAMBIOS ANUALES)

                    //IMPORTANTE, EN CASO DE QUE SELECCIONEN OTRA COSA Y PREVIAMENTE HAYA UN IDTIPOSOLICITUD DE AGUA Y TORTILLA, MENSAJE DE CONF. ELIMINARÍA TODO LO PREVIO.
                    break;
                default:
                    break;
            }
            //Si seleccionó AGUA Y TORTILLA
            if (SeleccionAguaYTortilla)
            {
                lbl_AccionTortilla.Text = "AL CLASIFICAR ESTA SOLICITUD COMO 'AGUA Y TORTILLA' SE ELIMINARÁN DE LA SOLICITUD TODOS LOS ARTÍCULOS, MENÚS Y PROVEDORES PREVIOS QUE EXISTAN. ¿DESEA CONTINUAR?";
                hfAccionAT.Value = "1";
                mpeConfirmarAguaTortilla.Show();
            }
            //Si tenía AGUA Y TORTILLA y se pasó a OTRO DIFERENTE
            else if (idTipoSolicitudActual == (int)AdminConstantes.TipoSolicitud.AGUA_TORTILLA)
            {
                lbl_AccionTortilla.Text = "LA SOLICITUD ESTÁ ACTUALMENTE CLASIFICADA COMO 'AGUA Y TORTILLA' Y AL CAMBIARLA SE ELIMINARÁN DE LA SOLICITUD LOS ARTÍCULOS CORRESPONDIENTES, ASÍ COMO LAS RELACIONES DE PROVEEDORES QUE EXISTAN. ¿DESEA CONTINUAR?";
                hfAccionAT.Value = "0";
                mpeConfirmarAguaTortilla.Show();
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
                //actualizarCantidades(); A petición de Abastecimientos
            }
        }

        protected void btn_CancelarCreacion_Click(object sender, EventArgs e)
        {
            if (Session["idDelegacion"] != null && Session["idUltimaSolicitud"] != null)
            {
                Session["idDelegacion"] = null;
                Session["idUltimaSolicitud"] = null;
                solicitudLimpiar(true);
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
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones nuevoOperativoEmergente = new delegaciones();
            nuevoOperativoEmergente.delegacion = txtOPNombre.Text;
            nuevoOperativoEmergente.elementos = int.Parse(txtOPElementos.Text);
            nuevoOperativoEmergente.id_tipo_delegacion = ID_OPERATIVO_EMERGENTE;
            nuevoOperativoEmergente.activo = true;
            ctx.delegaciones.Add(nuevoOperativoEmergente);
            ctx.SaveChanges();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoCatalogos(AdministrarSeguimiento.TipoSeguimiento.Creación_Registro_Catálogo, AdministrarSeguimiento.TipoCatalogo.Destinos, User.Identity.Name, nuevoOperativoEmergente);
            //Session["idOperativoCreado"] = nuevoOperativoEmergente.iddelegacion;
            ddlDelegaciones.Items.Clear();
            ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
            ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.tipo_delegacion.id.Equals(ID_OPERATIVO_EMERGENTE)).ToList();
            ddlDelegaciones.DataBind();
            txtOPNombre.Text = "";
            txtOPElementos.Text = "";
            mpe_msjConfirmCreaOP.Hide();

            lbl_msj.Text = "Operativo Emergente con nombre <b>'" + nuevoOperativoEmergente.delegacion + "'</b> y con: <b>'" + nuevoOperativoEmergente.elementos + "'</b> personas creado con éxito. Favor de seleccionarlo de la lista de Destinos.";
            mpe_msj.Show();
        }
        protected void btn_CrearOPYSolicitud_Click(object sender, EventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones nuevoOperativoEmergente = new delegaciones();
            nuevoOperativoEmergente.delegacion = txtOPNombre.Text;
            nuevoOperativoEmergente.elementos = int.Parse(txtOPElementos.Text);
            nuevoOperativoEmergente.id_tipo_delegacion = ID_OPERATIVO_EMERGENTE;
            nuevoOperativoEmergente.activo = true;
            ctx.delegaciones.Add(nuevoOperativoEmergente);
            ctx.SaveChanges();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            addorSeg.regSeguimientoCatalogos(AdministrarSeguimiento.TipoSeguimiento.Creación_Registro_Catálogo, AdministrarSeguimiento.TipoCatalogo.Destinos, User.Identity.Name, nuevoOperativoEmergente);
            //Session["idOperativoCreado"] = nuevoOperativoEmergente.iddelegacion;
            ddlDelegaciones.Items.Clear();
            ddlDelegaciones.Items.Add(new ListItem("-SELECCIONE-", "0"));
            ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.tipo_delegacion.id.Equals(ID_OPERATIVO_EMERGENTE)).ToList();
            ddlDelegaciones.DataBind();
            txtOPNombre.Text = "";
            txtOPElementos.Text = "";
            mpe_msjConfirmCreaOP.Hide();

            string mensaje = "";
            Session["idDelegacion"] = null;
            Session["idUltimaSolicitud"] = null;
            solicitud_articulos solicitudCreada = solicitudCrear(nuevoOperativoEmergente.iddelegacion, 0, out mensaje);
            solicitudLlenar(solicitudCreada.id, mensaje);

            lbl_msj.Text = "Operativo Emergente con nombre <b>'" + nuevoOperativoEmergente.delegacion + "'</b> y con: <b>'" + nuevoOperativoEmergente.elementos + "'</b> personas creado con éxito. Favor de continuar con la creación de la solicitud con folio: <b>'" + solicitudCreada.folio + "'</b>.";
            mpe_msj.Show();
            btnAddOperativo.Visible = false;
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
            //NOTA: Adquisiciones indicó que por el momento la lista de productos no tiene relación con el proveedor, sin embargo posiblemente más adelante
            //if (Session["idProveedorSolicitud"] != null)
            //{
            //    int idProveedorSolicitud = (int)Session["idProveedorSolicitud"];
            //    DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
            //    int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
            //    if (idProveedorSeleccionado != idProveedorSolicitud)
            //    {
            //        Session["idProveedorSeleccionado"] = idProveedorSeleccionado;
            //        mpe_ConfirmaCambioProveedor.Show();
            //    }
            //    else
            //    {
            //        Session["idProveedorSeleccionado"] = null;
            //    }
            //}
            //else
            //{
            //    int idSolicitud = int.Parse(hfId.Value);
            //    if (idSolicitud > 0)
            //    {
            //        alimentacionEntities ctx = new alimentacionEntities();
            //        if (ctx.solicitud_articulos.Find(idSolicitud).solicitud_art_details.Count == 0)
            //        {
            //            DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
            //            int idProveedorSeleccionado = int.Parse(ddlProveedor.SelectedValue);
            //            Session["idProveedorSeleccionado"] = idProveedorSeleccionado;
            //        }
            //    }
            //}
        }

        protected void btn_ConfirmarCambioProveedor_Click(object sender, EventArgs e)
        {
            if (Session["idProveedorSeleccionado"] != null)
            {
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
                //DropDownList ddlTipoCategoria = (DropDownList)fvAgregarArticulo.FindControl("ddlTipoCat");
                //ddlTipoCategoria.ClearSelection();
                ddlTipoCat.ClearSelection();
                //fvAgregarArticulo_Limpiar(true);
                LimpiarArticulosForm();
                actualizarCantidades();
            }
        }
        protected void btn_CancelarCambioProveedor_Click(object sender, EventArgs e)
        {
            if (Session["idProveedorSeleccionado"] != null)
            {
                //fvAgregarArticulo.DataBind();
                LimpiarArticulosForm();
            }
        }

        //protected void fvAgregarArticulo_DataBound(object sender, EventArgs e)
        //{
        //    ////NOTA: Abastecimientos expresó que por el momento los objetos no tendrían relación con los proveedores
        //    ////if (fvAgregarArticulo.CurrentMode == FormViewMode.Insert)
        //    ////{
        //    ////    if (!String.IsNullOrEmpty(hfId.Value))
        //    ////    {
        //    ////        alimentacionEntities ctx = new alimentacionEntities();
        //    ////        int idSolicitud = int.Parse(hfId.Value);
        //    ////        if (idSolicitud != 0)
        //    ////        {
        //    ////            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
        //    ////            DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
        //    ////            Session["idProveedorSolicitud"] = solicitud.idProveedor;
        //    ////            if (solicitud.idProveedor != null)
        //    ////            {
        //    ////                ddlProveedor.SelectedValue = solicitud.idProveedor.ToString();
        //    ////            }
        //    ////            else
        //    ////            {
        //    ////                ddlProveedor.ClearSelection();
        //    ////            }
        //    ////        }
        //    ////    }
        //    ////}
        //    //if (Session["Accion_Solicitud"] != null)
        //    //{
        //    //    AdministrarSolicitud.AccionSolicitud accion = (AdministrarSolicitud.AccionSolicitud)Session["Accion_Solicitud"];
        //    //    switch (accion)
        //    //    {
        //    //        case AdministrarSolicitud.AccionSolicitud.Edicion:
        //    //            break;
        //    //        case AdministrarSolicitud.AccionSolicitud.Clonacion:
        //    //            break;
        //    //        case AdministrarSolicitud.AccionSolicitud.Revision:
        //    //            fvAgregarArticulo.FindControl("imbtn_Agregar").Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
        //    //            break;
        //    //        default:
        //    //            break;
        //    //    }
        //    //}
        //}


        #region Sección de WebMethods
        [WebMethod]
        public static string GetDate()
        {
            return DateTime.Now.ToString();
        }

        [WebMethod]
        public static string HelloWorld()
        {
            return "Hello World";
        }
        public class datosJson
        {
            public int id;      //idArticulo
            public string clv;  //Clave
            public string des;  //Descripción
            public string txt; //Concatenación de la clave mas la descripción
            public string um;   //Unidad de Medida
            public string ninv; //En Inventario
            public decimal? gr;   //Gramaje en Bruto
            public decimal? grOrig; //Gramaje Original
            public decimal? precio;
            public datosJson(int id, string clv, string des, string txt, string um, string ninv, decimal? gr, decimal? grOrig, decimal? precio)
            {
                this.id = id;
                this.clv = clv;
                this.des = des;
                this.txt = txt;
                this.um = um;
                this.ninv = ninv;
                this.gr = gr;
                this.grOrig = grOrig;
                this.precio = precio;
            }
            public datosJson() { }
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<datosJson> buscarArticulo(string texto, string idCat, string proveniencia)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(idCat) || string.IsNullOrEmpty(proveniencia))
            {
                return null;
            }
            else
            {
                int idCategoria = 0;
                int idAcuerdoSol = (int)HttpContext.Current.Session["idAcuerdoSol"];
                if (int.TryParse(idCat, out idCategoria) && idCategoria != 0 && (idAcuerdoSol != 0))
                {
                    try
                    {
                        DateTime fechaClave = new DateTime(2014, 09, 17);     //Un día antes de que se añadieran los artículos (18/09/2014)
                        if (proveniencia.Equals("CLAVE"))
                        {
                            alimentacionEntities ctx = new alimentacionEntities();
                            var query = (from articulo in ctx.cat_licitacion
                                         where articulo.cve.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria && articulo.activo == true
                                         && articulo.fechaRegistro > fechaClave && articulo.idAcuerdo == idAcuerdoSol
                                         select new datosJson
                                         {
                                             //id = articulo.idarticulo,
                                             //clv = SqlFunctions.Equals(articulo.cve, null) ? "S/D" : articulo.cve,
                                             //des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             //txt = SqlFunctions.Equals(articulo.cve, null) ? articulo.descripcion : articulo.cve + " | " + articulo.descripcion,
                                             //um = SqlFunctions.Equals(articulo.medida, null) ? "S/D" : articulo.medida.unidad_medida,
                                             //ninv = "",
                                             ////gr = SqlFunctions.Equals(articulo.cat_gramaje, null) ? -1 : articulo.cat_gramaje.gramajes
                                             //gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto
                                             id = articulo.idarticulo,
                                             clv = SqlFunctions.Equals(articulo.cve, null) ? "S/C" : articulo.cve,
                                             des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto,
                                             grOrig = SqlFunctions.Equals(articulo.gramajeOriginal, null) ? -1 : articulo.gramajeOriginal,
                                             txt = "",
                                             um = SqlFunctions.Equals(articulo.medida, null) ? "S/UM" : articulo.medida.unidad_medida,
                                             ninv = "",
                                             precio = SqlFunctions.Equals(articulo.precio, null) ? -1 : articulo.precio
                                         });
                            List<datosJson> resultado = new List<datosJson>();
                            foreach (datosJson articulo in query)
                            {
                                articulo.txt = articulo.clv + " | " + articulo.des + " | " + articulo.um + " | " + articulo.precio.Value.ToString("C", CultureInfo.CurrentCulture) + " | " + (articulo.gr == -1 ? "S/G Calculado" : "Gr. Calculado:" + articulo.gr) + " | " + (articulo.grOrig == -1 ? "S/G" : "Gr. Original:" + articulo.grOrig);
                                resultado.Add(articulo);
                            }
                            return resultado.ToList();
                        }
                        else if (proveniencia.Equals("DESCRIPCION"))
                        {
                            alimentacionEntities ctx = new alimentacionEntities();
                            var query = (from articulo in ctx.cat_licitacion
                                         where articulo.descripcion.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria && articulo.activo == true
                                         && articulo.fechaRegistro > fechaClave && articulo.idAcuerdo == idAcuerdoSol
                                         select new datosJson
                                         {
                                             id = articulo.idarticulo,
                                             clv = SqlFunctions.Equals(articulo.cve, null) ? "S/C" : articulo.cve,
                                             des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto,
                                             grOrig = SqlFunctions.Equals(articulo.gramajeOriginal, null) ? -1 : articulo.gramajeOriginal,
                                             txt = "",
                                             um = SqlFunctions.Equals(articulo.medida, null) ? "S/UM" : articulo.medida.unidad_medida,
                                             ninv = "",
                                             precio = SqlFunctions.Equals(articulo.precio, null) ? 0 : articulo.precio
                                         });
                            //foreach (datosJson articulo in resultado)
                            //{
                            //    articulo.txt = articulo.clv + " | " + articulo.des + " | " + (articulo.gr == -1? "S/G" : ""+articulo.gr);
                            //    resultado.Where(dj => dj.id == articulo.id).FirstOrDefault().txt = articulo.txt;
                            //}
                            //return resultado.ToList();
                            List<datosJson> resultado = new List<datosJson>();
                            foreach (datosJson articulo in query)
                            {
                                articulo.txt = articulo.clv + " | " + articulo.des + " | " + articulo.um + " | " + articulo.precio.Value.ToString("C", CultureInfo.CurrentCulture) + " | " + (articulo.gr == -1 ? "S/G Calculado" : "Gr. Calculado:" + articulo.gr) + " | " + (articulo.grOrig == -1 ? "S/G" : "Gr. Original:" + articulo.grOrig);
                                resultado.Add(articulo);
                            }
                            return resultado.ToList();
                        }
                        else return null;
                    }
                    catch (Exception e) { return null; }
                }
                else
                    return null;
            }
        }



        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<datosJson> busquedaArticulo(string texto, string idCat)
        //public static List<string> busquedaArticulo(string texto)
        //public static string busquedaArticulo(string texto)
        //public JsonResult busquedaArticulo(string texto)
        {
            if (!string.IsNullOrEmpty(idCat))
            {
                int idCategoria = 0;
                if (int.TryParse(idCat, out idCategoria) && idCategoria != 0)
                {
                    try
                    {
                        //DropDownList ddlConcepto = null;
                        //ddlConcepto = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
                        //if (ddlConcepto != null)
                        //{
                        //    if (id != 0)        //Si no dio clic en -SELECCIONE-
                        //    {
                        //        alimentacionEntities ctx = new alimentacionEntities();
                        //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
                        //        ddlConcepto.SelectedValue = ielemento.idarticulo.ToString();

                        //    }
                        //    else
                        //    {
                        //        ddlConcepto.SelectedValue = id.ToString();
                        //    }
                        //}
                        alimentacionEntities ctx = new alimentacionEntities();
                        var resultado = (from articulo in ctx.cat_licitacion
                                         where articulo.descripcion.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria
                                         //select articulo.descripcion);
                                         select new datosJson { id = articulo.idarticulo, des = articulo.descripcion });
                        return resultado.ToList();
                        //return texto;

                    }
                    catch (Exception e) { return null; }
                }
                else
                    return null;
            }
            else
                return null;

        }

        protected void Unnamed_Querying(object sender, System.Web.UI.WebControls.Expressions.CustomExpressionEventArgs e)
        {

            //DropDownList ddlTipoCat = (DropDownList)fvAgregarArticulo.FindControl("ddlTipoCat");
            //if (ddlTipoCat.SelectedItem.Text != "-SELECCIONE-")
            //{
            //    int idTipoArticulo = Int32.Parse(ddlTipoCat.SelectedValue);
            //    e.Query = from p in e.Query.Cast<solicitud_art_detail>()
            //              where p.cat_licitacion.idtipocategoria == idTipoArticulo
            //              select p;
            //    edsMasterDetails.DataBind();
            //    GVArticulos.DataBind();
            //}
            //int idtipocat = int.Parse(hfdidTipoCat.Value);
            //if (idtipocat != 0)
            //{
            //    e.Query = from p in e.Query.Cast<cat_licitacion>()
            //              where p.tipo_cat.idtipocategoria == idtipocat
            //              select p;
            //    edsMasterDetails.DataBind();
            //    GVArticulos.DataBind();
            //}
        }

        protected void txtUVEdit_TextChanged(object sender, EventArgs e)
        {
            //Calcular en base al ID del artículo que se está actualizando en el GridView
            if (Session["gramajeArtEdit"] != null && Session["idUnidadMedidaArtEdit"] != null)
            {
                decimal gramaje = Convert.ToDecimal(Session["gramajeArtEdit"]);
                int idUnidadMedida = Convert.ToInt32(Session["idUnidadMedidaArtEdit"]);
                int idCat = 0;
                if (Session["idCategoriaArtEdit"] != null)
                    int.TryParse(Session["idCategoriaArtEdit"].ToString(), out idCat);
                if (gramaje != 0)
                {
                    TextBox txtCantidad = (TextBox)((TextBox)sender).Parent.FindControl("txtCantidadEdit");
                    decimal resultado = Convert.ToDecimal(((TextBox)sender).Text) * cantidadElementos() * gramaje;
                    if (Session["idMenuSeleccionado"] != null)
                    {
                        //resultado = aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], (bool)Session["puedeReducirseArtEdit"], resultado);
                        resultado = adminMenus.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], (bool)Session["puedeReducirseArtEdit"], resultado, (int)Session["idArticuloEditado"]);
                    }
                    resultado = AdministrarSolicitud.CantidadRedondeada(resultado, idUnidadMedida, idCat);
                    txtCantidad.Text = resultado.ToString();
                }
            }
        }

        protected void txtDescripcionArticulo_TextChanged(object sender, EventArgs e)
        {
            //comportamientoSeleccionArticulo();
        }

        protected void btnGuardarYRegresar_Click(object sender, EventArgs e)
        {
            solicitudGuardar(true, false);
        }

        protected void btnFinalizarYValidar_Click(object sender, EventArgs e)
        {
            solicitudGuardar(true, true);
        }

        protected void imgBtn_CancelarObservRev_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = false;
            //imfBtn_VerObservRev.Visible = true;
            //imfBtn_VerObservRev.Enabled = true;
        }

        protected void imfBtn_VerObservRev_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = true;
            //imfBtn_VerObservRev.Visible = false;
            //imfBtn_VerObservRev.Enabled = false;
        }

        //Método para actualizar los registros de los gramajes para la versión 2.0. Es retroactivo y SÓLO SE REALIZARÁ UNA VEZ.
        protected void btn_ActualizaGramajes_Click(object sender, EventArgs e)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //foreach (cat_licitacion articulo in ctx.cat_licitacion)
            //{
            //    DateTime fechaClave = new DateTime(2014,09,17);     //Un día antes de que se añadieran los artículos (18/09/2014)
            //    if (articulo.fechaRegistro == null || articulo.fechaRegistro < fechaClave)
            //    {
            //        if (articulo.cat_gramaje != null)
            //        {
            //            articulo.gramajeEnBruto = articulo.cat_gramaje.gramajes;
            //        }
            //    }
            //}
            //ctx.SaveChanges();
            //foreach (solicitud_art_detail articuloSolicitado in ctx.solicitud_art_details)
            //{
            //    DateTime fechaClave = new DateTime(2014, 09, 17);   //Un día antes de que se añadieran los artículos (18/09/2014)
            //    if (articuloSolicitado.fechaRegistro == null || articuloSolicitado.fechaRegistro < fechaClave)
            //    {
            //        //articuloSolicitado.articuloGramajeEnBruto = articuloSolicitado.cat_gramaje == null ? null : articuloSolicitado.cat_gramaje.gramajes;
            //        if (articuloSolicitado.cat_gramaje != null)
            //        {
            //            articuloSolicitado.articuloGramajeEnBruto = articuloSolicitado.cat_gramaje.gramajes;
            //        }
            //    }
            //}
            //ctx.SaveChanges();
            //lbl_msj.Text = "Datos actualizados con éxito";
            //mpe_msj.Show();
        }
        //[WebMethod]
        //public List<cat_licitacion> busquedaArticulo(string texto)
        //{
        //    try
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        var resultado = (from articulo in ctx.cat_licitacion
        //                         where articulo.descripcion.ToLower().Contains(texto.ToLower())
        //                         select articulo);
        //        return resultado.ToList(); ;
        //    }
        //    catch (Exception e) { return null; }
        //}

        ////COMO USTED LO VIÓ EN MVC
        //[HttpPost]
        //public JsonResult AC_dependencia(string term)
        //{

        //    if (!char.IsDigit(term, 0))
        //    {
        //        var result = (from r in db.organizacion
        //                      where r.descripcion.ToLower().Contains(term.ToLower())
        //                      select
        //                            new
        //                            {
        //                                //id = r.id,
        //                                id = r.organizacion_tipo,
        //                                descripcion = r.organizacion_tipo + " - " + r.descripcion
        //                            });
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //    else
        //    {
        //        var result = (from r in db.organizacion
        //                      where r.organizacion_tipo.ToLower().Contains(term.ToLower())
        //                      select
        //                            new
        //                            {
        //                                //id = r.id,
        //                                id = r.organizacion_tipo,
        //                                descripcion = r.organizacion_tipo + " - " + r.descripcion
        //                            });
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //}
        ////VISTO EN UN EJEMPLO X DE ASP.NET
        //[WebMethod]
        //public static List<string> GetAutoCompleteData(string username)
        //{
        //    List<string> result = new List<string>();
        //    using (SqlConnection con = new SqlConnection("Data Source=SureshDasari;Integrated Security=true;Initial Catalog=MySampleDB"))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("select DISTINCT UserName from UserInformation where UserName LIKE '%'+@SearchText+'%'", con))
        //        {
        //            con.Open();
        //            cmd.Parameters.AddWithValue("@SearchText", username);
        //            SqlDataReader dr = cmd.ExecuteReader();
        //            while (dr.Read())
        //            {
        //                result.Add(dr["UserName"].ToString());
        //            }
        //            return result;
        //        }
        //    }
        //}
        #endregion
        private void filtradoGVArticulos()
        {
            string anexoidCategoria = ddlTipoCat.SelectedIndex == 0 ? "" : " AND it.cat_licitacion.idtipocategoria==" + ddlTipoCat.SelectedItem.Value;
            int idSol;
            string anexoidSolicitud = int.TryParse(hfId.Value, out idSol) ? "it.id_solicitud==" + hfId.Value : "";
            edsMasterDetails.Where = anexoidSolicitud + anexoidCategoria;
            edsMasterDetails.DataBind();
            GVArticulos.DataBind();
        }

        protected void imgBtnAsignarMenu_Click(object sender, ImageClickEventArgs e)
        {
            int idMenu = Convert.ToInt32(ddl_Menu.SelectedItem.Value);
            if (idMenu > 0)
            {
                Session["idMenuSeleccionado"] = idMenu;
                if (Session["idMenuAnterior"] == null)
                {
                    Session["idMenuAnterior"] = idMenu;
                    int idSolicitud = Convert.ToInt32(hfId.Value);
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                    cat_menu menu = ctx.cat_menu.Find(idMenu);
                    Session["puedeReducirseElMenu"] = (bool)menu.puedeReducirse;
                    Session["porcentajeReduccionElMenu"] = (decimal)menu.porcentajeReduccion;
                    if (solicitud != null && menu != null)
                    {
                        foreach (menu_articulos detalle in menu.menu_articulos)
                        {
                            solicitud_art_detail producto = new solicitud_art_detail();
                            producto.id_solicitud = solicitud.id;
                            producto.id_art_lic = detalle.idArticulo;
                            producto.gramaje = null;
                            //producto.articuloGramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto;
                            producto.uv = detalle.uv;
                            //TIENE MAS COHERENCIA QUE SEA 0 SI NO HAY NADA...PARA QUE VEAN Y MULTIPLIQUEN EN VEZ DE CONFIARSE Y PEDIR COSAS QUE NO
                            //decimal uv = detalle.uv == null ? 1 : (decimal)detalle.uv == 0 ? 1 : (decimal)detalle.uv;
                            //decimal gramajeEnBruto = detalle.gramajeEnBruto == null ? 1 : (decimal)detalle.gramajeEnBruto == 0 ? 1 : (decimal)detalle.gramajeEnBruto;

                            //decimal uv = detalle.uv == null ? 0 : (decimal)detalle.uv == 0 ? 0 : (decimal)detalle.uv;
                            //decimal gramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto;
                            decimal uv = detalle.uv == null ? 0 : (decimal)detalle.uv == 0 ? 0 : (decimal)detalle.uv;
                            //29 DE MARZO DE 2017 - DEBIDO A QUE ALGUNOS MENÚS TIENEN GRAMAJES ÚNICOS PARA ALGUNOS ARTÍCULOS, ES MEJOR QUE SE RETOME LO ANTERIOR DE QUE EL GRAMAJE SE TOME DEL REGISTRO DE MENU_ARTICULOS Y NO DEL CATÁLOGO DE LICITACIÓN
                            //decimal gramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto;
                            decimal gramajeEnBruto = detalle.gramajeEnBruto == null ? 0 : (decimal)detalle.gramajeEnBruto == 0 ? 0 : (decimal)detalle.gramajeEnBruto;
                            producto.articuloGramajeEnBruto = gramajeEnBruto;
                            decimal elementos = cantidadElementos();
                            //producto.cantidad = AdministrarSolicitud.CantidadRedondeada((uv * gramajeEnBruto * elementos), (int)detalle.cat_licitacion.idunidadmedida);
                            //decimal cantidadTotalRedondeada = AdministrarSolicitud.CantidadRedondeada((uv * gramajeEnBruto * elementos), (int)detalle.cat_licitacion.idunidadmedida);
                            //producto.cantidad = aplicarReduccion(menu, detalle.cat_licitacion, cantidadTotalRedondeada);

                            //decimal cantidadTotalRedondeada = aplicarReduccion(menu, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
                            decimal cantidadTotalRedondeada = adminMenus.aplicarReduccion(menu, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
                            producto.cantidad = AdministrarSolicitud.CantidadRedondeada(cantidadTotalRedondeada, (int)detalle.cat_licitacion.idunidadmedida, detalle.cat_licitacion.idtipocategoria);

                            producto.observacion = detalle.observacion;
                            producto.checkRequisicion = null;
                            producto.obserRequisicion = null;
                            producto.medida = null;
                            producto.fechaRegistro = DateTime.Now;
                            ctx.solicitud_art_details.Add(producto);
                            ctx.SaveChanges();
                        }
                        solicitud.idMenuUtilizado = idMenu;
                        ctx.SaveChanges();
                        GVArticulos.DataBind();
                    }
                }
                else if (Session["idMenuAnterior"] != Session["idMenuSeleccionado"])
                {
                    int idMenuAnterior = Convert.ToInt32(Session["idMenuAnterior"]);
                    int idSolicitud = Convert.ToInt32(hfId.Value);
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                    cat_menu menuNuevo = ctx.cat_menu.Find(idMenu);
                    Session["puedeReducirseElMenu"] = (bool)menuNuevo.puedeReducirse;
                    Session["porcentajeReduccionElMenu"] = (decimal)menuNuevo.porcentajeReduccion;
                    cat_menu menuAnterior = ctx.cat_menu.Find(idMenuAnterior);
                    if (solicitud != null && menuNuevo != null && menuAnterior != null)
                    {
                        //foreach (menu_articulos detalle in menuAnterior.menu_articulos)
                        //{
                        //    solicitud_art_detail detalleABorrar = solicitud.solicitud_art_details.Where(d => d.id_art_lic == detalle.idArticulo && d.articuloGramajeEnBruto == detalle.cat_licitacion.gramajeEnBruto).FirstOrDefault();
                        //    if (detalleABorrar != null)
                        //    {
                        //        ctx.solicitud_art_details.Remove(detalleABorrar);
                        //    }
                        //}
                        foreach (solicitud_art_detail detalleABorrar in solicitud.solicitud_art_details.ToList())
                        {
                            ctx.solicitud_art_details.Remove(detalleABorrar);
                        }
                        ctx.SaveChanges();
                        foreach (menu_articulos detalle in menuNuevo.menu_articulos)
                        {
                            solicitud_art_detail producto = new solicitud_art_detail();
                            producto.id_solicitud = solicitud.id;
                            producto.id_art_lic = detalle.idArticulo;
                            producto.gramaje = null;
                            //producto.articuloGramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto;
                            producto.uv = detalle.uv;
                            //TIENE MAS COHERENCIA QUE SEA 0 SI NO HAY NADA...PARA QUE VEAN Y MULTIPLIQUEN EN VEZ DE CONFIARSE Y PEDIR COSAS QUE NO
                            //decimal uv = detalle.uv == null ? 1 : (decimal)detalle.uv == 0 ? 1 : (decimal)detalle.uv;
                            //decimal gramajeEnBruto = detalle.gramajeEnBruto == null ? 1 : (decimal)detalle.gramajeEnBruto == 0 ? 1 : (decimal)detalle.gramajeEnBruto;

                            //decimal uv = detalle.uv == null ? 0 : (decimal)detalle.uv == 0 ? 0 : (decimal)detalle.uv;
                            //decimal gramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto;
                            decimal uv = detalle.uv == null ? 0 : (decimal)detalle.uv == 0 ? 0 : (decimal)detalle.uv;
                            //29 DE MARZO DE 2017 - DEBIDO A QUE ALGUNOS MENÚS TIENEN GRAMAJES ÚNICOS PARA ALGUNOS ARTÍCULOS, ES MEJOR QUE SE RETOME LO ANTERIOR DE QUE EL GRAMAJE SE TOME DEL REGISTRO DE MENU_ARTICULOS Y NO DEL CATÁLOGO DE LICITACIÓN
                            //decimal gramajeEnBruto = detalle.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalle.cat_licitacion.gramajeEnBruto;
                            decimal gramajeEnBruto = detalle.gramajeEnBruto == null ? 0 : (decimal)detalle.gramajeEnBruto == 0 ? 0 : (decimal)detalle.gramajeEnBruto;
                            producto.articuloGramajeEnBruto = gramajeEnBruto;
                            decimal elementos = cantidadElementos();
                            //producto.cantidad = AdministrarSolicitud.CantidadRedondeada((uv * gramajeEnBruto * elementos), (int)detalle.cat_licitacion.idunidadmedida);
                            //decimal cantidadTotalRedondeada = AdministrarSolicitud.CantidadRedondeada((uv * gramajeEnBruto * elementos), (int)detalle.cat_licitacion.idunidadmedida);
                            //producto.cantidad = aplicarReduccion(menuNuevo,detalle.cat_licitacion,cantidadTotalRedondeada);

                            //decimal cantidadTotalRedondeada = aplicarReduccion(menuNuevo, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
                            decimal cantidadTotalRedondeada = adminMenus.aplicarReduccion(menuNuevo, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
                            producto.cantidad = AdministrarSolicitud.CantidadRedondeada(cantidadTotalRedondeada, (int)detalle.cat_licitacion.idunidadmedida, detalle.cat_licitacion.idtipocategoria);
                            producto.observacion = detalle.observacion;
                            producto.checkRequisicion = null;
                            producto.obserRequisicion = null;
                            producto.medida = null;
                            producto.fechaRegistro = DateTime.Now;
                            ctx.solicitud_art_details.Add(producto);
                        }
                        ctx.SaveChanges();
                        //IDENTIFICAR SI AÚN EXISTEN ARTÍCULOS QUE TENGAN RELACIÓN CON ALGÚN PROVEEDOR (DEBIDO AL CAMBIO DE MENÚS)....BORRAR TODOS LOS REGISTROS Y CREAR NUEVOS.
                        var listaArticulosConProveedor = from listaArticulos in ctx.solicitud_art_details
                                                         where (listaArticulos.idProveedorAsignado != null)
                                                         select listaArticulos;

                        solicitud.idMenuUtilizado = idMenu;
                        ctx.SaveChanges();
                        GVArticulos.DataBind();
                    }
                    Session["idMenuAnterior"] = Session["idMenuSeleccionado"];
                }
                lblActualizarRegistros.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                imgbtnActualizarTabla.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                imgBtnBorrarArticulos.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));
                lblBorrarArticulos.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista) || User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS));

            }
        }

        protected void check_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (!check_Menu.Checked)
            {
            }
            ddl_Menu.Visible = check_Menu.Checked;
            ddl_Menu.Enabled = check_Menu.Checked;
            imgBtnAsignarMenu.Visible = check_Menu.Checked;
            imgBtnAsignarMenu.Enabled = check_Menu.Checked;
            rfv_Menu.Visible = check_Menu.Checked;
        }
        class datosArticulos
        {
            public int clave;
            public int rojo;
            public int verde;
            public int azul;
            public string mensaje;
            public decimal gramajeEnBruto;
            //public int opc; //1.- V.U., 2.- Cantidad   Ojo, más adelante que sea un enum
            public datosArticulos()
            {
            }
            public datosArticulos(int clave, int rojo, int verde, int azul, string mensaje, decimal gramaje)
            {
                this.clave = clave;
                this.rojo = rojo;
                this.verde = verde;
                this.azul = azul;
                this.mensaje = mensaje;
                this.gramajeEnBruto = gramaje;
            }
        }
        //private void solicitudDatosMenu()
        //{
        //    Session["RevisionSolicitud"] = true;
        //    int idSolicitud = Convert.ToInt32(hfId.Value);
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
        //    List<datosArticulos> listaArticulosRevisados = new List<datosArticulos>();
        //    if (solicitud != null)
        //    {
        //        //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
        //        if (Session["idMenu"] != null)
        //        {
        //            int idMenu = Convert.ToInt32(Session["idMenu"]);
        //            if (idMenu != 0)
        //            {
        //                cat_menu menu = ctx.cat_menu.Find(idMenu);
        //                if (menu != null)
        //                {
        //                    //Obtener y comparar cada elemento del menú con los elementos de la solicitud
        //                    foreach (menu_articulos detalleMenu in menu.menu_articulos)
        //                    {
        //                        solicitud_art_detail detalleSolicitud = solicitud.solicitud_art_details.Where(sd => sd.id_art_lic == detalleMenu.idArticulo).FirstOrDefault();
        //                        if (detalleSolicitud != null)
        //                        {
        //                            //Comparar si hubo cambios en sus VU (veces a utilizar) y de cuánto fue
        //                            if (detalleSolicitud.uv != detalleMenu.uv)
        //                            {
        //                                datosArticulos datoEquivoco = new datosArticulos
        //                                {
        //                                    clave = (int)detalleMenu.idArticulo,
        //                                    rojo = 255,
        //                                    verde = 160,
        //                                    azul = 122,
        //                                    mensaje = "V.U. no corresponde al del menú '" + menu.descripcion + "':" + detalleMenu.uv,
        //                                    gramajeEnBruto = (decimal)detalleMenu.gramajeEnBruto
        //                                };
        //                                listaArticulosRevisados.Add(datoEquivoco);
        //                            }
        //                            else
        //                            {
        //                                //decimal uv = detalleMenu.uv == null ? 1 : (decimal)detalleMenu.uv == 0 ? 1 : (decimal)detalleMenu.uv;
        //                                //decimal gramajeEnBruto = detalleMenu.gramajeEnBruto == null ? 1 : (decimal)detalleMenu.gramajeEnBruto == 0 ? 1 : (decimal)detalleMenu.gramajeEnBruto;
        //                                //decimal elementos = cantidadTotalObtener(1);
        //                                //decimal cantidadMenu = uv * gramajeEnBruto * elementos;
        //                                //uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
        //                                //gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                                //decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;

        //                                decimal uv = detalleMenu.uv == null ? 0 : (decimal)detalleMenu.uv == 0 ? 0 : (decimal)detalleMenu.uv;
        //                                decimal gramajeEnBruto = detalleMenu.gramajeEnBruto == null ? 0 : (decimal)detalleMenu.gramajeEnBruto == 0 ? 0 : (decimal)detalleMenu.gramajeEnBruto;
        //                                decimal elementos = cantidadElementos();
        //                                decimal cantidadMenu = uv * gramajeEnBruto * elementos;
        //                                cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleMenu.cat_licitacion.idunidadmedida);
        //                                uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
        //                                gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                                decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                                cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);

        //                                //Comparar si hubo cambios en sus cantidades y de cuánto fue
        //                                if (cantidadSolicitud != cantidadMenu)
        //                                {
        //                                    datosArticulos datoEquivoco = new datosArticulos
        //                                    {
        //                                        clave = (int)detalleMenu.idArticulo,
        //                                        rojo = 255,
        //                                        verde = 160,
        //                                        azul = 122,
        //                                        mensaje = "Cantidad de artículo solicitado no corresponde de acuerdo a las V.U. del menú '" + menu.descripcion + "':" + cantidadMenu,
        //                                        gramajeEnBruto = (decimal)detalleMenu.gramajeEnBruto
        //                                    };
        //                                    listaArticulosRevisados.Add(datoEquivoco);
        //                                }
        //                                else
        //                                {
        //                                    datosArticulos datoValido = new datosArticulos
        //                                    {
        //                                        clave = (int)detalleMenu.idArticulo,
        //                                        rojo = 0,
        //                                        verde = 147,
        //                                        azul = 73,
        //                                        mensaje = "V.U. conforme al menú, la cantidad corresponde a la multiplicación",
        //                                        gramajeEnBruto = (decimal)detalleMenu.gramajeEnBruto
        //                                    };
        //                                    listaArticulosRevisados.Add(datoValido);
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    Session["listaDeArticulosRevisados"] = listaArticulosRevisados;
        //    GVArticulos.DataBind();
        //}
        //private void solicitudRevision()
        //{
        //    Session["RevisionSolicitud"] = true;
        //    int idSolicitud = Convert.ToInt32(hfId.Value);
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
        //    List<datosArticulos> listaArticulosRevisados = new List<datosArticulos>();
        //    if (solicitud != null)
        //    {
        //        //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
        //        if (Session["idMenu"] != null)
        //        {
        //            int idMenu = Convert.ToInt32(Session["idMenu"]);
        //            if (idMenu != 0)
        //            {
        //                cat_menu menu = ctx.cat_menu.Find(idMenu);
        //                if (menu != null)
        //                {
        //                    //Obtener y comparar cada elemento del menú con los elementos de la solicitud
        //                    foreach (menu_articulos detalleMenu in menu.menu_articulos)
        //                    {
        //                        solicitud_art_detail detalleSolicitud = solicitud.solicitud_art_details.Where(sd => sd.id_art_lic == detalleMenu.idArticulo).FirstOrDefault();
        //                        if (detalleSolicitud != null)
        //                        {
        //                            //Comparar si hubo cambios en sus VU (veces a utilizar) y de cuánto fue
        //                            if (detalleSolicitud.uv != detalleMenu.uv)
        //                            {
        //                                datosArticulos datoEquivoco = new datosArticulos
        //                                {
        //                                    clave = (int)detalleMenu.idArticulo,
        //                                    rojo = 255,
        //                                    verde = 160,
        //                                    azul = 122,
        //                                    mensaje = "V.U. no corresponde al del menú '" + menu.descripcion + "':" + (detalleMenu.uv == null ? " S/D" : detalleMenu.uv.ToString()),
        //                                    //gramajeEnBruto = (decimal)detalleMenu.gramajeEnBruto
        //                                    //gramajeEnBruto = (decimal)detalleMenu.cat_licitacion.gramajeEnBruto
        //                                    gramajeEnBruto = detalleMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleMenu.cat_licitacion.gramajeEnBruto
        //                                };
        //                                listaArticulosRevisados.Add(datoEquivoco);
        //                            }
        //                            else
        //                            {
        //                                //decimal uv = detalleMenu.uv == null ? 1 : (decimal)detalleMenu.uv == 0 ? 1 : (decimal)detalleMenu.uv;
        //                                //decimal gramajeEnBruto = detalleMenu.gramajeEnBruto == null ? 1 : (decimal)detalleMenu.gramajeEnBruto == 0 ? 1 : (decimal)detalleMenu.gramajeEnBruto;
        //                                //decimal elementos = cantidadTotalObtener(1);
        //                                //decimal cantidadMenu = uv * gramajeEnBruto * elementos;
        //                                //uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
        //                                //gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                                //decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;

        //                                decimal uv = detalleMenu.uv == null ? 0 : (decimal)detalleMenu.uv == 0 ? 0 : (decimal)detalleMenu.uv;
        //                                decimal gramajeEnBruto = detalleMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleMenu.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalleMenu.cat_licitacion.gramajeEnBruto;
        //                                decimal elementos = cantidadElementos();
        //                                decimal cantidadMenu = uv * gramajeEnBruto * elementos;
        //                                //cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleMenu.cat_licitacion.idunidadmedida);
        //                                //cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleMenu.cat_licitacion.idunidadmedida);
        //                                //cantidadMenu = aplicarReduccion(menu,detalleMenu.cat_licitacion,cantidadMenu);

        //                                //cantidadMenu = aplicarReduccion(menu, detalleMenu.cat_licitacion, cantidadMenu);
        //                                cantidadMenu = adminMenus.aplicarReduccion(menu, detalleMenu.cat_licitacion, cantidadMenu);
        //                                cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleMenu.cat_licitacion.idunidadmedida);
        //                                uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
        //                                gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                                decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                                //cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
        //                                //cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
        //                                //cantidadSolicitud = aplicarReduccion (solicitud.cat_menu,detalleSolicitud.cat_licitacion,cantidadSolicitud);

        //                                //cantidadSolicitud = aplicarReduccion(solicitud.cat_menu, detalleSolicitud.cat_licitacion, cantidadSolicitud);
        //                                cantidadSolicitud = adminMenus.aplicarReduccion(solicitud.cat_menu, detalleSolicitud.cat_licitacion, cantidadSolicitud);
        //                                cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);

        //                                //Comparar si hubo cambios en sus cantidades y de cuánto fue
        //                                if (cantidadSolicitud != cantidadMenu)
        //                                {
        //                                    datosArticulos datoEquivoco = new datosArticulos
        //                                    {
        //                                        clave = (int)detalleMenu.idArticulo,
        //                                        rojo = 255,
        //                                        verde = 160,
        //                                        azul = 122,
        //                                        mensaje = "Cantidad de artículo solicitado no corresponde de acuerdo a las V.U. del menú '" + menu.descripcion + "':" + cantidadMenu,
        //                                        //gramajeEnBruto = (decimal)detalleMenu.cat_licitacion.gramajeEnBruto
        //                                        gramajeEnBruto = detalleMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleMenu.cat_licitacion.gramajeEnBruto
        //                                    };
        //                                    listaArticulosRevisados.Add(datoEquivoco);
        //                                }
        //                                else
        //                                {
        //                                    datosArticulos datoValido = new datosArticulos
        //                                    {
        //                                        clave = (int)detalleMenu.idArticulo,
        //                                        rojo = 0,
        //                                        verde = 147,
        //                                        azul = 73,
        //                                        mensaje = "V.U. conforme al menú, la cantidad corresponde a la multiplicación",
        //                                        gramajeEnBruto = detalleMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleMenu.cat_licitacion.gramajeEnBruto
        //                                    };
        //                                    listaArticulosRevisados.Add(datoValido);
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    Session["listaDeArticulosRevisados"] = listaArticulosRevisados;
        //    GVArticulos.DataBind();
        //}
        protected void imgbtn_RevisarSolicitud_Click(object sender, ImageClickEventArgs e)
        {
            //solicitudRevision();
        }
        protected void imgbtn_MostrarObservAbast_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = !pnl_ObservacionesRevision.Visible;
        }
        protected void imgbtn_MostrarObservAlim_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlimentos.Visible = !pnl_ObservacionesAlimentos.Visible;
        }
        protected void imgbtn_MostrarObservAlmacen_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlmacen.Visible = !pnl_ObservacionesAlmacen.Visible;
        }
        protected void imgbtn_CancelarObservAlim_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlimentos.Visible = false;
        }
        protected void imgBtn_VerObservAlimentos_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlimentos.Visible = true;
        }
        protected void imgbtn_CerrarVentanaObservAlmacen_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlmacen.Visible = false;
        }
        protected void imgbtn_Minimizar_Click(object sender, ImageClickEventArgs e)
        {
            tablaControles.Visible = false;
            imgBtn_Maximizar.Visible = true;
            imgBtn_Minimizar.Visible = false;
            pnlControlesObservaciones.Height = 25;
            pnlControlesObservaciones.Width = 50;
        }

        protected void imgBtn_Maximizar_Click(object sender, ImageClickEventArgs e)
        {
            tablaControles.Visible = true;
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            pnlControlesObservaciones.Width = 400;
            pnlControlesObservaciones.Height = 105;
        }
        protected void txtObservAlim_TextChanged(object sender, EventArgs e)
        {

        }
        protected void btnGuardarObservAlim_Click(object sender, EventArgs e)
        {
            try
            {
                int idSolicitud = Convert.ToInt32(hfId.Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                solicitud.observacionesCapturista = txtObservAlim.Text;
                ctx.SaveChanges();
            }
            catch (Exception exc)
            {
                lblMsjObservRev.Text = "Error:" + exc.Message;
            }
        }
        protected void btnSonido_Click(object sender, EventArgs e)
        {
            //Response.Write(@"<script type='text/javascript'>EvalSound('audio1');</script>");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "reproducirSonido", "EvalSound('audio1')", true);
        }

        protected void imgBtnBorrarArticulos_Click(object sender, ImageClickEventArgs e)
        {
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
            {
                foreach (solicitud_art_detail detalleSolicitud in solicitud.solicitud_art_details.ToList())
                {
                    ctx.solicitud_art_details.Remove(detalleSolicitud);
                }
                solicitud.idMenuUtilizado = null;
                var listaRelSolProv = solicitud.solicitud_proveedores.ToList();
                foreach (solicitud_proveedores relSolProv in listaRelSolProv)
                {
                    ctx.solicitud_proveedores.Remove(relSolProv);
                }
                check_Menu.Checked = false;
                check_Menu.Enabled = true;
                ddl_Menu.ClearSelection();
                ddl_Menu.DataBind();
                ddl_Menu.Visible = check_Menu.Checked;
                ddl_Menu.Enabled = check_Menu.Checked;
                imgBtnAsignarMenu.Visible = check_Menu.Checked;
                imgBtnAsignarMenu.Enabled = check_Menu.Checked;
                rfv_Menu.Visible = check_Menu.Checked;
                Session["idMenuAnterior"] = null;
                Session["idMenuSeleccionado"] = null;

                solicitud.idAcuerdo = ObtenerIDAcuerdoPagina();
                Session["idAcuerdoSol"] = ObtenerIDAcuerdoPagina();

                ctx.SaveChanges();
                GVArticulos.DataBind();
                eds_Menu.DataBind();
                ddl_Menu.DataBind();

                //if ((int)Session["idAcuerdoSol"] == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2014)
                //{
                //    lblBorrarArticulos.Text = "BORRAR ARTÍCULOS, QUITAR EL MENÚ Y ACTUALIZAR CATÁLOGOS AL ACUERDO 2015";
                //}
                if ((int)Session["idAcuerdoSol"] != ObtenerIDAcuerdoPagina())
                {
                    lblBorrarArticulos.Text = "BORRAR ARTÍCULOS, QUITAR EL MENÚ Y ACTUALIZAR CATÁLOGOS AL NUEVO ACUERDO";
                }
                else
                {
                    lblBorrarArticulos.Text = "BORRAR ARTÍCULOS Y QUITAR EL MENÚ";
                }

                //Page.ClientScript.RegisterStartupScript(this.GetType(), "Clave_Autocomplete", "IniciarAutocomplete_NA_Clave()", true);
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "Descripcion_Autocomplete", "IniciarAutocomplete_NA_Descripcion()", true);

                //ScriptManager.RegisterStartupScript(this, GetType(), "IniciarAutocomplete_NA_Clave", "IniciarAutocomplete_NA_Clave();", true);
                //ScriptManager.RegisterStartupScript(this, GetType(), "IniciarAutocomplete_NA_Descripcion", "IniciarAutocomplete_NA_Descripcion();", true);

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Cantidades actualizadas con éxito, favor de verificarlas')", true);
            }
        }
        protected void imgBtnBorrarMenu_Click(object sender, ImageClickEventArgs e)
        {

        }
        protected void btn_AsigProv_Guardar_Click(object sender, EventArgs e)
        {
            solicitud_articulos solicitud = asignacionProveedores_guardar();
            mpe_AsigProv.Hide();
            //string msj= "<b>Proveedores:</b>" + "\n";
            //foreach(solicitud_proveedores proveedor in solicitud.solicitud_proveedores)
            //{
            //    msj += proveedor.tipo_cat.tipocategoria + " -> " + proveedor.cat_proveedores.nombre + "\n";
            //}
            //msj += "<b>Agregados con éxito</b>";
            lbl_msj.Text = "<b>Proveedores agregados con éxito</b>";
            mpe_msj.Show();
        }

        protected void btn_AsigProv_Cancelar_Click(object sender, EventArgs e)
        {
            mpe_AsigProv.Hide();
        }

        protected void imgbtn_AsignarProveedores_Click(object sender, ImageClickEventArgs e)
        {
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            asignacionProveedores_inicizalizar(solicitud);
            mpe_AsigProv.Show();
        }
        protected void btnCancelarAccionAT_Click(object sender, EventArgs e)
        {
            mpeConfirmarAguaTortilla.Hide();
        }

        protected void btnConfirmarAccionAT_Click(object sender, EventArgs e)
        {
            AguaYTortilla(!string.IsNullOrEmpty(hfAccionAT.Value) && hfAccionAT.Value.Equals("1"));
        }
        //Sí, así es, otra ocurrencia de los de Abastecimientos, en particular de Erik.
        //En correspondencia al oficio 30/DA/3RM/ABAST/220/2019 ó 228 TI. (29/08/19)
        protected void AguaYTortilla(bool activar)
        {
            //BORRAR TODOS LOS ARTÍCULOS, RELACIONES DE PROVEEDORES Y MENÚS
            int idSolicitud = 0;
            if (int.TryParse(hfId.Value, out idSolicitud) && idSolicitud > 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos sol = ctx.solicitud_articulos.Find(idSolicitud);
                if (sol != null)
                {
                    //Eliminar los artículos
                    foreach (solicitud_art_detail art in sol.solicitud_art_details.ToList())
                    {
                        ctx.solicitud_art_details.Remove(art);
                    }
                    //Eliminar el menú usado
                    sol.idMenuUtilizado = null;
                    //Eliminar los proveedores
                    foreach (solicitud_proveedores solProv in sol.solicitud_proveedores.ToList())
                    {
                        ctx.solicitud_proveedores.Remove(solProv);
                    }
                    ctx.SaveChanges();
                    //SI SE ACTIVA, COLOCAR EL FILTRO DEL EDS DE ARTÍCULOS DISPONIBLES, BLOQUEAR EL DDL DE CATEGORÍAS EN UN SOLO ID (ABARROTES)
                    if (activar)
                    {
                        divArticulos.Visible = false;
                        divTortillaYAgua.Visible = true;
                        int idAcuerdo = sol.idAcuerdo.Value;
                        //Obtener el agua y tortilla de este año

                        var vals = ctx.cat_licitacion.Where(l => l.idAcuerdo == idAcuerdo && (l.descripcion.Equals(AdminConstantes.AGUA) || l.descripcion.Equals(AdminConstantes.TORTILLA))).
                                Select(l => new
                                {
                                    idAgua = l.descripcion.Equals(AdminConstantes.AGUA) ? l.idarticulo : 0,
                                    idTortilla = l.descripcion.Equals(AdminConstantes.TORTILLA) ? l.idarticulo : 0
                                }).ToList();
                        edsArticulosTA.WhereParameters[0].DefaultValue = vals.FirstOrDefault().idAgua.ToString();
                        edsArticulosTA.WhereParameters[1].DefaultValue = vals.LastOrDefault().idTortilla.ToString();
                        edsArticulosTA.DataBind();
                        sol.tipo_pedido = (int)AdminConstantes.TipoSolicitud.AGUA_TORTILLA;
                        ctx.SaveChanges();
                    }
                    //SI SE DESACTIVA, QUITAR EL FILTRO DEL EDS (EN CASO DE EXISTIR), DESBLOQUEAR EL DDL DE CATEGORÍAS (SU ID Y SU SELECCIÓN)
                    else
                    {
                        divArticulos.Visible = true;
                        divTortillaYAgua.Visible = false;
                        int id = 0;
                        if (int.TryParse(ddlTipoPedido.SelectedValue, out id) && id > 0)
                            sol.tipo_pedido = id;
                        else
                            sol.tipo_pedido = null;
                        ctx.SaveChanges();
                    }
                    GVArticulos.DataBind();
                }
            }
        }

        protected void imbtn_AgregarConceptoAT_Click(object sender, ImageClickEventArgs e)
        {
            int idArticulo = 0;
            if (int.TryParse(ddlArticuloTA.SelectedValue, out idArticulo) && idArticulo != 0 && !string.IsNullOrEmpty(txtCantidadTA.Text))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int idSol = int.Parse(hfId.Value);
                int cantidad = int.Parse(txtCantidadTA.Text);
                cat_licitacion articulo = ctx.cat_licitacion.Find(idArticulo);
                string observaciones = txtObservacionTA.Text;
                if (articulo != null && idSol != 0)
                {
                    solicitud_art_detail artPrevio = ctx.solicitud_art_details.Where(ar => ar.id_solicitud == idSol && ar.id_art_lic == idArticulo).FirstOrDefault();
                    if (artPrevio != null)
                    {
                        artPrevio.cantidad += cantidad;
                    }
                    else
                    {
                        solicitud_art_detail NuevoArticulo = new solicitud_art_detail();
                        NuevoArticulo.id_solicitud = idSol;
                        NuevoArticulo.id_art_lic = idArticulo;
                        NuevoArticulo.cantidad = cantidad;
                        NuevoArticulo.articuloGramajeEnBruto = articulo.gramajeEnBruto;
                        NuevoArticulo.uv = 1;
                        NuevoArticulo.observacion = observaciones;
                        NuevoArticulo.fechaRegistro = DateTime.Now;
                        ctx.solicitud_art_details.Add(NuevoArticulo);
                    }
                    ctx.SaveChanges();
                    GVArticulos.DataBind();
                }
            }
        }

        protected void ddlArticuloTA_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idArt = 0;
            string un = "";
            if (int.TryParse(ddlArticuloTA.SelectedValue, out idArt) && idArt > 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                un = ctx.cat_licitacion.Find(idArt).medida.unidad_medida;
            }
            lblArticuloUMTA.Text = un;
            txtCantidadTA.Text = "";
        }

        protected void ddlArticuloTA_DataBound(object sender, EventArgs e)
        {
            ddlArticuloTA.Items.Add(new ListItem("-SELECCIONE-", "0"));
            ddlArticuloTA.SelectedValue = "0";
        }
        protected void imbtn_Agregar_Click(object sender, ImageClickEventArgs e)
        {
            int idArt = 0;
            int idSol = 0;
            if (int.TryParse(hidArtf.Value, out idArt) && idArt > 0 && int.TryParse(hfId.Value, out idSol) && idSol > 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                cat_licitacion articulo = ctx.cat_licitacion.Find(idArt);
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSol);
                if (articulo != null && solicitud != null)
                {
                    solicitud_art_detail solArt = solicitud.solicitud_art_details.Where(d => d.id_art_lic == idArt).FirstOrDefault();
                    if (solArt != null)
                    {
                        solArt.cantidad += decimal.Parse(txtCantAPedir.Text);
                        if (!string.IsNullOrEmpty(txtObservacion.Text))
                        {
                            solArt.observacion = txtObservacion.Text;
                        }
                    }
                    else
                    {
                        decimal c = 0;
                        var uv = decimal.TryParse((string)txtVU.Text, out c) ?
                                  c : (decimal?)null;
                        solicitud.solicitud_art_details.Add(new solicitud_art_detail()
                        {
                            id_art_lic = idArt,
                            articuloGramajeEnBruto = articulo.gramajeEnBruto,
                            uv = uv,
                            cantidad = decimal.Parse(txtCantAPedir.Text),
                            fechaRegistro = DateTime.Now
                        });
                    }
                    ctx.SaveChanges();
                    GVArticulos.DataBind();
                    LimpiarArticulosForm();
                }
            }
        }
        protected void LimpiarArticulosForm()
        {
            hidArtf.Value = "";
            txtDescripcionArticulo.Text = "";
            txtClaveArticulo.Text = "";
            txt_UMArticulo.Text = "";
            txt_GramajeArticulo.Text = "";
            txtVU.Text = "";
            txtCantAPedir.Text = "";
            txtObservacion.Text = "";
        }
    }
}