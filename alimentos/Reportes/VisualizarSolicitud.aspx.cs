using DLLalimentos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Objects.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Reportes
{
    public partial class VisualizarSolicitud : System.Web.UI.Page
    {
        public enum TipoVisualizacion { RevisionAbastecimientos = 1, Visualizacion = 2 }
        public enum TipoSolicitud { Solicitud_Normal = 1, Complemento_Incompleta = 2, Complemento_Operativo = 3, Complemento_Evento = 4, Reposicion = 5 }
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
        }
        protected void inicializarDefault()
        {
            Session["RevisionSolicitud"] = null;
            Session["ProdActivo"] = true;
            if (Session["idSolicitud"] != null && Session["TipoVisualizacion"] != null)
            {
                Session["idSolicitudAModificar"] = Session["idSolicitud"];
                Session["idSolicitud"] = null;
                solicitudVisualizar();
            }
            else
            {
                Response.Redirect("~/Default.aspx");
                hfId.Value = "0";
                Session["idSolicitudAModificar"] = null;
            }
        }
        protected void solicitudVisualizar()
        {
            int idSolicitudAModificar = (int)Session["idSolicitudAModificar"];
            solicitudLlenar(idSolicitudAModificar, "REVISIÓN DE LA SOLICITUD");
        }
        protected void solicitudLlenar(int idSolicitud, string mensaje)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
            int idDestino = solicitud.delegacion != null ? (int)solicitud.delegacion : 0;
            delegaciones destino = ctx.delegaciones.Where(x => x.iddelegacion == idDestino).FirstOrDefault();
            Session["idAcuerdoSol"] = solicitud.idAcuerdo != null ? solicitud.idAcuerdo : AdministrarAcuerdos.GetIdAcuerdoActual();
            /********************************************************************************************************************************************/
            #region Sección - Datos Principales
            txtMensaje.Text = mensaje;
            DDLTiposEntidadCocina.DataSource = ctx.tipo_delegacion.ToList();
            DDLTiposEntidadCocina.SelectedIndex = DDLTiposEntidadCocina.Items.IndexOf(DDLTiposEntidadCocina.Items.FindByValue(destino.tipo_delegacion.id.ToString()));
            ddlDelegaciones.DataSource = ctx.delegaciones.Where(x => x.iddelegacion == idDestino).ToList();
            ddlDelegaciones.DataBind();
            ddlDelegaciones.SelectedValue = ddlDelegaciones.Items.FindByText(destino.delegacion).Value;
            if (solicitud.tipo_pedido == null)
            {
                ddlTipoPedido.SelectedValue = ((int)TipoSolicitud.Solicitud_Normal).ToString();
            }
            else
            {
                ddlTipoPedido.SelectedValue = solicitud.tipo_pedido.ToString();
            }
            txtFolio.Text = solicitud.folio;
            txtFecha.Text = solicitud.fechaCreacion == null ? DateTime.Now.ToString() : solicitud.fechaCreacion.ToString();
            txtNoElementos.Text = (solicitud.no_elementos != null ? (int)solicitud.no_elementos : destino.elementos != null ? (int)destino.elementos : 0).ToString();
            txtComplementoElem.Text = (solicitud.elementos_comp != null ? (int)solicitud.elementos_comp : 0).ToString();
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Agregar Artículos
            if (solicitud.idMenuUtilizado != null)
            {
                ddl_Menu.Visible = true;
                ddl_Menu.DataBind();
                ddl_Menu.SelectedValue = solicitud.idMenuUtilizado.ToString();
                ddl_Menu.DataBind();
                Session["idMenuAnterior"] = solicitud.idMenuUtilizado;
                Session["idMenuSeleccionado"] = solicitud.idMenuUtilizado;
                Session["puedeReducirseElMenu"] = (bool)solicitud.cat_menu.puedeReducirse;
                Session["porcentajeReduccionElMenu"] = (decimal)solicitud.cat_menu.porcentajeReduccion;
                Session["idMenu"] = solicitud.idMenuUtilizado;
            }
            else
            {
                ddl_Menu.SelectedIndex = 0;
                ddl_Menu.Visible = false;
                ddl_Menu.Enabled = false;
                Session["idMenuAnterior"] = null;
                Session["idMenuSeleccionado"] = null;
                Session["puedeReducirseElMenu"] = false;
                Session["porcentajeReduccionElMenu"] = 0;
            }
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Datos Complementarios
            txtBoxJustificacionPedido.Text = solicitud.observaciones;
            txtDiaInicio.Text = solicitud.fechaInicioPeriodo != null ? solicitud.fechaInicioPeriodo.Value.ToShortDateString() : "";
            txtDiaFin.Text = solicitud.fechaFinPeriodo != null ? solicitud.fechaFinPeriodo.Value.ToShortDateString() : "";
            txtDiaSurtir.Text = solicitud.dia_surtir != null ? solicitud.dia_surtir.Value.ToShortDateString() : "";
            txtDomicilio.Text = string.IsNullOrEmpty(solicitud.domicilio_surtir) ? destino.direccion : solicitud.domicilio_surtir;
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Firmas

            txtSolicita.Text = solicitud.solicita != null ? solicitud.solicita.ToUpper() : "";
            txtPuestoSolicita.Text = solicitud.cargoOrgSolicita != null ? solicitud.cargoOrgSolicita.ToUpper() : "";

            txtValida.Text = solicitud.reviso != null ? solicitud.reviso.ToUpper() : "";
            txtPuestoValida.Text = solicitud.cargoOrgRevisa != null ? solicitud.cargoOrgRevisa.ToUpper() : "";

            txtAutoriza.Text = solicitud.autorizo != null ? solicitud.autorizo.ToUpper() : "";
            txtPuestoAutoriza.Text = solicitud.cargoOrgAutoriza != null ? solicitud.cargoOrgAutoriza.ToUpper() : "";

            txtVoBo.Text = solicitud.vobo != null ? solicitud.vobo.ToUpper() : "";
            txtPuestoVoBo.Text = solicitud.cargoOrgVoBo != null ? solicitud.cargoOrgVoBo.ToUpper() : "";
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Datos Internos
            txtDI_Elaboro.Text = solicitud.userName.ToUpper();
            lblDI_RevisadoInterno.Visible = !String.IsNullOrEmpty(solicitud.revisoDalimentos);
            txtDI_RevisadoInterno.Visible = !String.IsNullOrEmpty(solicitud.revisoDalimentos);
            txtDI_RevisadoInterno.Text = !String.IsNullOrEmpty(solicitud.revisoDalimentos) ? solicitud.revisoDalimentos.ToUpper() : "";
            lblDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Text = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos) ? solicitud.revisoDabastecimientos.ToUpper() : "";
            lblDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Text = !String.IsNullOrEmpty(solicitud.revisoDalmacen) ? solicitud.revisoDalmacen.ToUpper() : "";
            #endregion
            /********************************************************************************************************************************************/
            #region Sección Flotante - Revisión de Solicitud
            pnl_ObservacionesAlimentos.Visible = true;
            if (!string.IsNullOrEmpty(solicitud.observacionesCapturista))
            {
                txtObservAlim.Text = solicitud.observacionesCapturista;
            }
            else
            {
                txtObservAlim.Text = "";
            }
            pnlControlesRevision.Visible = true;
            pnl_ObservacionesRevision.Visible = true;
            pnl_ObservacionesAlmacen.Visible = true;
            txtObservRev.Text = solicitud.observacionesAbastecimientos;
            txtObservAlim.Text = solicitud.observacionesCapturista;
            txtObservAlmacen.Text = solicitud.observacionesAlmacen == null ? "" : solicitud.observacionesAlmacen;
            //if (!String.Equals(txtObservAlmacen.Text, "") && (int)Session["TipoVisualizacion"] == (int)TipoVisualizacion.RevisionAbastecimientos) 
            if ((int)Session["TipoVisualizacion"] == (int)TipoVisualizacion.RevisionAbastecimientos)
            {
                txtObservAlmacen.BackColor = Color.LightSteelBlue;
            }
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            asignacionProveedores_inicizalizar(solicitud);
            #endregion
            /********************************************************************************************************************************************/
            switch ((int)Session["TipoVisualizacion"])
            {
                case ((int)TipoVisualizacion.RevisionAbastecimientos):
                    {
                        btnAtrasProceso.Visible = true;
                        btnAdelanteProceso.Visible = true;
                        btnAtrasProceso.Text = "Mandarla a 'Modificacion'";
                        btnAdelanteProceso.Text = "Marcarla para 'Enviar a Proveedor'";
                    }
                    break;
                case ((int)TipoVisualizacion.Visualizacion):
                    {
                        btnAtrasProceso.Visible = false;
                        btnAdelanteProceso.Visible = false;
                    }
                    break;
                default: break;
            }
            hfId.Value = solicitud.id.ToString();
            
            fvAgregarArticulo.DataBind();
        }

        protected void imgbtn_AsignarProveedores_Click(object sender, ImageClickEventArgs e)
        {
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            asignacionProveedores_inicizalizar(solicitud);
            mpe_AsigProv.Show();
        }
        private void asignacionProveedores_inicizalizar(solicitud_articulos solicitud)
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            lbl_AsigProv_NombreDestino.Text = solicitud.delegaciones.tipo_delegacion.tipo.ToUpper() + " | <b>" + 
                                                solicitud.delegaciones.delegacion.ToUpper() + "</b> | FOLIO:<b>" + solicitud.folio + "</b>";

            if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
            {
                var listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList();
                int numArtMayor = 0;
                int numArtActual = 0;
                int idProveedorMayoritario = 0;
                if (listaArticulos != null)
                {
                    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                    {
                        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                        if (numArtMayor < numArtActual)
                        {
                            numArtMayor = numArtActual;
                            idProveedorMayoritario = (int)reg.idProveedor;
                        }
                    }
                }
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor1.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor1.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                numArtMayor = 0;
                numArtActual = 0;
                idProveedorMayoritario = 0;
                if (listaArticulos != null)
                {
                    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                    {
                        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                        if (numArtMayor < numArtActual)
                        {
                            numArtMayor = numArtActual;
                            idProveedorMayoritario = (int)reg.idProveedor;
                        }
                    }
                }
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor2.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor2.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList();
                numArtMayor = 0;
                numArtActual = 0;
                idProveedorMayoritario = 0;
                if (listaArticulos != null)
                {
                    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                    {
                        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                        if (numArtMayor < numArtActual)
                        {
                            numArtMayor = numArtActual;
                            idProveedorMayoritario = (int)reg.idProveedor;
                        }
                    }
                }
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor3.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor3.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                numArtMayor = 0;
                numArtActual = 0;
                idProveedorMayoritario = 0;
                if (listaArticulos != null)
                {
                    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                    {
                        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                        if (numArtMayor < numArtActual)
                        {
                            numArtMayor = numArtActual;
                            idProveedorMayoritario = (int)reg.idProveedor;
                        }
                    }
                }
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor4.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                ddl_AsigProv_Proveedor4.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

            }
            else //Sin proveedores asignados
            {
                var ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList();
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor1.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor2.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor3.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor4.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
            }
        }
        protected void btn_AsigProv_Cancelar_Click(object sender, EventArgs e)
        {
            mpe_AsigProv.Hide();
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
        protected void fvAgregarArticulo_Limpiar(bool limpiarConcepto)
        {
            Label lblACambiar = null;
            TextBox txtACambiar = null;
            if (limpiarConcepto)
            {
                txtACambiar = fvAgregarArticulo.FindControl("txtDescripcionArticulo") as TextBox;
                txtACambiar.Text = "";
                txtACambiar = fvAgregarArticulo.FindControl("txtClaveArticulo") as TextBox;
                txtACambiar.Text = "";
            }
            txtACambiar = null;
            string[] idDDLs = new string[] { "txt_UMArticulo", "txt_GramajeArticulo" };
            for (int i = 0; i < idDDLs.Length; i++)
            {
                txtACambiar = fvAgregarArticulo.FindControl(idDDLs[i]) as TextBox;
                txtACambiar.Text = "";
            }
            string[] idTxts = new string[3] { "txtVU", "txtCantAPedir", "txtObservacion" };
            txtACambiar = null;
            for (int i = 0; i < idTxts.Length; i++)
            {
                txtACambiar = fvAgregarArticulo.FindControl(idTxts[i]) as TextBox;
                txtACambiar.Text = "";
            }
        }
        protected void ddlTipoCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            fvAgregarArticulo_Limpiar(true);
            edsMasterDetails.DataBind();
            //GVArticulos.DataBind();
            GVArticulos.PageIndex = 0;
            GVArticulos.DataBind();
            int idCategoriaSeleccionada = Convert.ToInt32(ddlTipoCat.SelectedValue);
            reaccionDDLProveedor(idCategoriaSeleccionada);
        }
        protected void reaccionDDLProveedor(int idCategoriaSeleccionada)
        {
            if (idCategoriaSeleccionada == 0)
            {
                ddlProveedorCategoria.SelectedIndex = 0;
            }
            else
            {
                int idProvMayoritario = 0;
                int cantidadArticulosMayor = 0;
                int cantidadArticulosActual = 0;
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = Convert.ToInt32(hfId.Value);
                var listaRelsSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud).ToList();
                solicitud_articulos solicitudActual = ctx.solicitud_articulos.Find(idSolicitud);
                if (listaRelsSolProvs != null && solicitudActual != null)
                {
                    foreach (solicitud_proveedores relSolProvs in listaRelsSolProvs)
                    {
                        cantidadArticulosActual = solicitudActual.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == idCategoriaSeleccionada && art.idProveedorAsignado == relSolProvs.idProveedor).ToList().Count;
                        if (cantidadArticulosActual > cantidadArticulosMayor)
                        {
                            cantidadArticulosMayor = cantidadArticulosActual;
                            idProvMayoritario = (int)relSolProvs.idProveedor;
                        }
                    }
                }
                ddlProveedorCategoria.SelectedValue = idProvMayoritario.ToString();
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
            TextBox lblGram = fvAgregarArticulo.FindControl("txt_GramajeArticulo") as TextBox;
            if (!String.IsNullOrEmpty(lblGram.Text) && decimal.TryParse(lblGram.Text, out gramaje))
            {
                gramaje = decimal.Parse(lblGram.Text);
            }
            else
            {
                //gramaje = 1;
                gramaje = 0;
            }
            //CONSEGUIR EL VALOR DE VECES A USAR
            vu = 1;
            TextBox txtVU = (TextBox)fvAgregarArticulo.Row.FindControl("txtVU");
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
        protected decimal aplicarReduccion(cat_menu menu, cat_licitacion articulo, decimal cantidadAReducir)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menu != null && menu.puedeReducirse != null && (bool)menu.puedeReducirse && menu.porcentajeReduccion != null)
            {
                if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
                {
                    decimal reduccion = cantidadAReducir * (decimal)menu.porcentajeReduccion;
                    return cantidadAReducir - reduccion;
                }
            }
            return cantidadAReducir;
        }
        protected decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, cat_licitacion articulo, decimal cantidadAReducir)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menuPuedeReducirse)
            {
                if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
                {
                    decimal reducción = cantidadAReducir * porcentajeReduccion;
                    return cantidadAReducir - reducción;
                }
            }
            return cantidadAReducir;
        }
        protected decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, bool articuloPuedeReducirse, decimal cantidadAReducir)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menuPuedeReducirse)
            {
                if (articuloPuedeReducirse)
                {
                    decimal reducción = cantidadAReducir * porcentajeReduccion;
                    return cantidadAReducir - reducción;
                }
            }
            return cantidadAReducir;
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
        protected void txtVU_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cantidadTotalMostrar();
            }
            catch (Exception ex) { ex.GetBaseException(); }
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
                AdministrarMenus adminMenu = new AdministrarMenus();
                if (Session["idMenuSeleccionado"] != null)
                {
                    //cantidad = aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo, cantidad);
                    decimal porcentajeReduccionElMenu = 0;
                    decimal.TryParse(Session["porcentajeReduccionElMenu"].ToString(), out porcentajeReduccionElMenu);
                    cantidad = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], porcentajeReduccionElMenu, articulo, cantidad);
                }
                cantidad = AdministrarSolicitud.CantidadRedondeada(cantidad, articulo.medida.id, articulo.idtipocategoria);
                TextBox txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantAPedir");
                txtCantidades.Text = cantidad.ToString();
            }
        }

        protected void btn_CancelarCambioProveedor_Click(object sender, EventArgs e)
        {
            if (Session["idProveedorSeleccionado"] != null)
            {
                fvAgregarArticulo.DataBind();
            }
        }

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
        {
            if (!string.IsNullOrEmpty(idCat))
            {
                int idCategoria = 0;
                if (int.TryParse(idCat, out idCategoria) && idCategoria != 0)
                {
                    try
                    {
                        alimentacionEntities ctx = new alimentacionEntities();
                        var resultado = (from articulo in ctx.cat_licitacion
                                         where articulo.descripcion.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria
                                         select new datosJson { id = articulo.idarticulo, des = articulo.descripcion });
                        return resultado.ToList();

                    }
                    catch (Exception e) { return null; }
                }
                else
                    return null;
            }
            else
                return null;

        }
        protected void imgBtn_CancelarObservRev_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = false;
        }

        protected void imfBtn_VerObservRev_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = true;
        }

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
            pnlControlesRevision.Height = 25;
            pnlControlesRevision.Width = 50;
        }

        protected void imgBtn_Maximizar_Click(object sender, ImageClickEventArgs e)
        {
            tablaControles.Visible = true;
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            pnlControlesRevision.Width = 400;
            pnlControlesRevision.Height = 105;
        }

        protected void btnAtrasProceso_Click(object sender, EventArgs e)
        {
            //int idSolicitud = Convert.ToInt32(Session["idSolicitudAModificar"]);
            //alimentacionEntities ctx = new alimentacionEntities();
            //solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);

            switch ((int)Session["TipoVisualizacion"])
            {
                case ((int)TipoVisualizacion.RevisionAbastecimientos):
                    {
                        //Mandarlo a Modificación
                        lbl_ConfirmarAccion.Text = "El estatus de la solicitud cambiará <b>'A Modificación'</b>, lo que significa que la solicitud la regresará a la persona que la creó para su modificación. ¿Está seguro?";
                        mpe_ConfirmaAccion.Show();
                        Session["Adelante"] = false;
                        //solicitud.status = Convert.ToInt32(AdministrarEstatus.Estatus.A_Modificación);
                        //solicitud.fechaUltModificacion = DateTime.Now;
                        //Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    }
                    break;
                case ((int)TipoVisualizacion.Visualizacion):
                    {
                        //Nada
                    }
                    break;
                default: break;
            }
        }

        protected void btnAdelanteProceso_Click(object sender, EventArgs e)
        {
            //int idSolicitud = Convert.ToInt32(Session["idSolicitudAModificar"]);
            //alimentacionEntities ctx = new alimentacionEntities();
            //solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            switch ((int)Session["TipoVisualizacion"])
            {
                case ((int)TipoVisualizacion.RevisionAbastecimientos):
                    {
                        //Marcarla como preparada para Enviar a Proveedor
                        lbl_ConfirmarAccion.Text = "El estatus de la solicitud cambiará a <b>'Enviada a Proveedor'</b>, lo que significa que la solicitud podrá ser exportada a <b>PDF</b> para ser <b>enviada de forma manual</b> al proveedor por correo. ¿Está seguro?";
                        mpe_ConfirmaAccion.Show();
                        Session["Adelante"] = true;
                        //solicitud.status = Convert.ToInt32(AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //solicitud.fechaUltModificacion = DateTime.Now;
                        //Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    }
                    break;
                case ((int)TipoVisualizacion.Visualizacion):
                    {
                        //Nada
                    }
                    break;
                default: break;
            }
        }
        protected void btn_ConfirmarAccion_Click(object sender, EventArgs e)
        {
            solicitudFinalizarVisualizacion();
            mpe_ConfirmaAccion.Hide();
        }

        protected void btn_CancelarAccion_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaAccion.Hide();
        }
        private void solicitudFinalizarVisualizacion()
        {
            if (Session["Adelante"] != null)
            {
                int idSolicitud = Convert.ToInt32(Session["idSolicitudAModificar"]);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (Convert.ToBoolean(Session["Adelante"]))
                {
                    //Marcarla como preparada para Enviar a Proveedor
                    solicitud.status = Convert.ToInt32(AdministrarEstatus.Estatus.Enviada_A_Provedor);
                    solicitud.fechaUltModificacion = DateTime.Now;
                }
                else
                {
                    //Mandarlo a Modificación
                    solicitud.status = Convert.ToInt32(AdministrarEstatus.Estatus.A_Modificación);
                    solicitud.fechaUltModificacion = DateTime.Now;
                }
                ctx.SaveChanges();
                Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
            }
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            switch ((int)Session["TipoVisualizacion"])
            {
                case ((int)TipoVisualizacion.RevisionAbastecimientos):
                    {
                        Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    }
                    break;
                case ((int)TipoVisualizacion.Visualizacion):
                    {
                        Response.Redirect("~/Default.aspx", false);
                    }
                    break;
                default: break;
            }
        }

    }
}