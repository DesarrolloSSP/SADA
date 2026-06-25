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
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAbastecimientos
{
    public partial class RevisarSolicitud : System.Web.UI.Page
    {
        public enum TipoSolicitud
        {
            Solicitud_Normal = 1,
            Complemento_Incompleta = 2,
            Complemento_Operativo = 3,
            Complemento_Evento = 4,
            Reposicion = 5,
            Complemento = 19
        }
        //public enum Categorias
        //{
        //    ID_ABARROTE = 1, ID_CARNES = 2, ID_DESECHABLES = 3, ID_FRUTASYVERDURAS = 4
        //}
        public string[] categorias = { "", "ABARROTES", "CARNES, EMBUTIDOS Y LÁCTEOS", "DESECHABLE", "FRUTAS Y VERDURAS" };
        public static int numColEditElim = 9;
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;

        private AdministrarMenus adminMenu = new AdministrarMenus();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
            defaultListadosRevision();
        }
        protected void inicializarDefault()
        {
            //pnl_ObservacionesRevision.Visible = false;
            //pnl_ObservacionesAlimentos.Visible = false;
            pnlControlesRevision.Visible = false;
            Session["ImporteTotal"] = 0.0;
            Session["idDelegacion"] = null;
            Session["idUltimaSolicitud"] = null;
            Session["idArticuloRepetido"] = null;
            Session["idProveedorSolicitud"] = null;
            Session["RevisionSolicitud"] = null;
            Session["ProdActivo"] = true;
            Session["listaArticulosExtra"] = null;
            Session["listaArticulosRevisados"] = null;
            Session["listaArticulosEliminados"] = null;
            if (Session["idSolicitud"] != null)
            {
                Session["idSolicitudAModificar"] = Session["idSolicitud"];
                Session["idSolicitud"] = null;
                solicitudRevisar();
            }
            else
            {
                Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx");
                hfId.Value = "0";
                Session["idSolicitudAModificar"] = null;
            }
        }
        protected void defaultListadosRevision()
        {
            int idCategoria = 0;
            if (Session["listaArticulosExtra"] != null)
            {
                ULlistaArticulosAdicionales.Controls.Clear();
                List<datosArticulos> listaArticulosExtra = Session["listaArticulosExtra"] as List<datosArticulos>;
                foreach (datosArticulos artExtra in listaArticulosExtra)
                {
                    if (artExtra.rojo != idCategoria)
                    {
                        idCategoria = artExtra.rojo;
                        ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 10px;background-color: #005E8A;color: white;'>" + categorias[idCategoria] + "</li>"));
                    }
                    ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 10px;'>" + artExtra.mensaje + "</li>"));
                }
                if (listaArticulosExtra.ToList().Count <= 0)
                {
                    ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 12px;'>" + "No se ingresaron artículos fuera del menú" + "</li>"));
                }
            }
            idCategoria = 0;
            if (Session["listaArticulosEliminados"] != null)
            {
                ULlistaArticulosEliminados.Controls.Clear();
                List<datosArticulos> eliminados = Session["listaArticulosEliminados"] as List<datosArticulos>;
                foreach (datosArticulos artEliminado in eliminados)
                {
                    if (artEliminado.rojo != idCategoria)
                    {
                        //Fue un "salto" de categoría, por lo que hay que mostrarlo
                        idCategoria = artEliminado.rojo;
                        ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 10px;background-color: #005E8A;color: white;'>" + categorias[idCategoria] + "</li>"));
                    }
                    ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 10px;'>" + artEliminado.mensaje + "</li>"));
                }
                if (eliminados.Where(la => la.tipoArticulo == datosArticulos.PresenciaArticulo.Menu_Quitado).ToList().Count <= 0)
                {
                    ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 12px;'>" + "No se ingresaron artículos fuera del menú" + "</li>"));
                }
            }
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
            bool esRevision = false;
            esRevision = true;
            pnlControlesRevision.Visible = true;
            //pnl_ObservacionesRevision.Visible = true;
            //pnl_ObservacionesAlmacen.Visible = true;
            txtObservRev.Text = solicitud.observacionesAbastecimientos;
            txtObservAlim.Text = solicitud.observacionesCapturista;
            txtObservAlmacen.Text = solicitud.observacionesAlmacen == null ? "" : solicitud.observacionesAlmacen;
            txtObservAlmacen.Enabled = false;
            txtObservAlim.Enabled = false;
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            tablaVisualizarCantidades_Menu.Visible = solicitud.idMenuUtilizado != null;
            chbxArtSinAlteracion.Checked = solicitud.idMenuUtilizado != null;
            chbxArtAlterados.Checked = solicitud.idMenuUtilizado != null;
            chbxArtAltVU.Checked = solicitud.idMenuUtilizado != null;
            chbxArtAltCantidadesDeMas.Checked = solicitud.idMenuUtilizado != null;
            chbxArtAltCantidadesDeMenos.Checked = solicitud.idMenuUtilizado != null;
            chbxArtRepetidos.Checked = solicitud.idMenuUtilizado != null;
            chbxArtAdicionales.Checked = solicitud.idMenuUtilizado != null;

            tablaVisualizarCantidades_SinMenu.Visible = solicitud.idMenuUtilizado == null;
            chbxArtSinAlteracion_SM.Checked = solicitud.idMenuUtilizado == null;
            chbxArtAlterados_SM.Checked = solicitud.idMenuUtilizado == null;
            chbxArtAltCantMas_SM.Checked = solicitud.idMenuUtilizado == null;
            chbxArtAltCantMenos_SM.Checked = solicitud.idMenuUtilizado == null;
            chbxArtRepetidos_SM.Checked = solicitud.idMenuUtilizado == null;

            btnMaxVisualCantidades.Visible = false;
            btnMinVisualCantidades.Visible = true;
            //asignacionProveedores_inicizalizar(solicitud);
            #endregion
            /********************************************************************************************************************************************/
            btnGuardarYRegresar.Visible = esRevision;
            btnGuardarYRegresar.Enabled = esRevision;
            btnFinalizarYValidar.Visible = esRevision;
            btnFinalizarYValidar.Enabled = esRevision;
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
            lbl_AsigProv_NombreDestino.Text = solicitud.delegaciones.tipo_delegacion.tipo.ToUpper() + " | <b>" + solicitud.delegaciones.delegacion.ToUpper() + "</b> | FOLIO:<b>" + solicitud.folio + "</b>";
            if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
            {
                bool mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).Count() > 0;
                var proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).FirstOrDefault();
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor1.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor1.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor3.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor3.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor4.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor4.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor2.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor2.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                //----------------------

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_AGUA).FirstOrDefault();
                lbl_AsigProv_Categoria5.Text = "<b>AGUA</b>";
                lbl_AsigProv_NoProveedor5.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor5.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor5.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).FirstOrDefault();
                lbl_AsigProv_Categoria6.Text = "<b>TORTILLA</b>";
                lbl_AsigProv_NoProveedor6.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor6.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor6.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                //var proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_ABARROTE).FirstOrDefault();
                //lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                //lbl_AsigProv_NoProveedor1.Visible = !(proveedor_categoria != null);
                //ddl_AsigProv_Proveedor1.Visible = (proveedor_categoria != null);
                //ddl_AsigProv_Proveedor1.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                //proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_CARNES).FirstOrDefault();
                //lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                //lbl_AsigProv_NoProveedor2.Visible = !(proveedor_categoria != null);
                //ddl_AsigProv_Proveedor2.Visible = (proveedor_categoria != null);
                //ddl_AsigProv_Proveedor2.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                //proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_FRUTASYVERDURAS).FirstOrDefault();
                //lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                //lbl_AsigProv_NoProveedor3.Visible = !(proveedor_categoria != null);
                //ddl_AsigProv_Proveedor3.Visible = (proveedor_categoria != null);
                //ddl_AsigProv_Proveedor3.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                //proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_DESECHABLES).FirstOrDefault();
                //lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                //lbl_AsigProv_NoProveedor4.Visible = !(proveedor_categoria != null);
                //ddl_AsigProv_Proveedor4.Visible = (proveedor_categoria != null);
                //ddl_AsigProv_Proveedor4.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";


                //CAMBIO----YA NO ES RELEVANTE LA CATEGORÍA DEL PRODUCTO EN LA RELACIÓN 10/02/15
                //var ListaProveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_ABARROTE).ToList();
                //int numArtMayor = 0;
                //int numArtActual = 0;
                //int idProveedorMayoritario = 0;
                //if (ListaProveedor_categoria != null)
                //{
                //    foreach (solicitud_proveedores reg in ListaProveedor_categoria)
                //    {
                //        numArtActual = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == reg.idCategoriaArticulo && art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                //lbl_AsigProv_NoProveedor1.Visible = !(ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor1.Visible = (ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor1.SelectedValue = ListaProveedor_categoria != null ? idProveedorMayoritario.ToString() : "0";

                //ListaProveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_CARNES).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (ListaProveedor_categoria != null)
                //{
                //    foreach (solicitud_proveedores reg in ListaProveedor_categoria)
                //    {
                //        numArtActual = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == reg.idCategoriaArticulo && art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                //lbl_AsigProv_NoProveedor2.Visible = !(ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor2.Visible = (ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor2.SelectedValue = ListaProveedor_categoria != null ? idProveedorMayoritario.ToString() : "0";

                //ListaProveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_FRUTASYVERDURAS).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (ListaProveedor_categoria != null)
                //{
                //    foreach (solicitud_proveedores reg in ListaProveedor_categoria)
                //    {
                //        numArtActual = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == reg.idCategoriaArticulo && art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                //lbl_AsigProv_NoProveedor3.Visible = !(ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor3.Visible = (ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor3.SelectedValue = ListaProveedor_categoria != null ? idProveedorMayoritario.ToString() : "0";

                //ListaProveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == ID_DESECHABLES).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (ListaProveedor_categoria != null)
                //{
                //    foreach (solicitud_proveedores reg in ListaProveedor_categoria)
                //    {
                //        numArtActual = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == reg.idCategoriaArticulo && art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                //lbl_AsigProv_NoProveedor4.Visible = !(ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor4.Visible = (ListaProveedor_categoria != null);
                //ddl_AsigProv_Proveedor4.SelectedValue = ListaProveedor_categoria != null ? idProveedorMayoritario.ToString() : "0";

                //COMO SE VENÍA TRABAJANDO DESDE 2015 HASTA EL 23 DE ABRIL DE 2019
                //var listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == ID_ABARROTE).ToList();
                //int numArtMayor = 0;
                //int numArtActual = 0;
                //int idProveedorMayoritario = 0;
                //if (listaArticulos != null)
                //{
                //    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                //    {
                //        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                //lbl_AsigProv_NoProveedor1.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor1.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor1.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                //listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == ID_CARNES).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (listaArticulos != null)
                //{
                //    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                //    {
                //        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                //lbl_AsigProv_NoProveedor2.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor2.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor2.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                //listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == ID_FRUTASYVERDURAS).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (listaArticulos != null)
                //{
                //    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                //    {
                //        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                //lbl_AsigProv_NoProveedor3.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor3.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor3.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

                //listaArticulos = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == ID_DESECHABLES).ToList();
                //numArtMayor = 0;
                //numArtActual = 0;
                //idProveedorMayoritario = 0;
                //if (listaArticulos != null)
                //{
                //    foreach (solicitud_proveedores reg in solicitud.solicitud_proveedores)
                //    {
                //        numArtActual = listaArticulos.Where(art => art.idProveedorAsignado == reg.idProveedor).Count();
                //        if (numArtMayor < numArtActual)
                //        {
                //            numArtMayor = numArtActual;
                //            idProveedorMayoritario = (int)reg.idProveedor;
                //        }
                //    }
                //}
                //lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                //lbl_AsigProv_NoProveedor4.Visible = !(listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor4.Visible = (listaArticulos != null && listaArticulos.Count > 0);
                //ddl_AsigProv_Proveedor4.SelectedValue = listaArticulos != null ? idProveedorMayoritario.ToString() : "0";

            }
            else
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

                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).ToList();
                lbl_AsigProv_Categoria5.Text = "<b>AGUA</b>";
                lbl_AsigProv_NoProveedor5.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor5.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).ToList();
                lbl_AsigProv_Categoria6.Text = "<b>TORTILLA</b>";
                lbl_AsigProv_NoProveedor6.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor6.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
            }
        }
        protected void btn_AsigProv_Guardar_Click(object sender, EventArgs e)
        {
            solicitud_articulos solicitud = asignacionProveedores_guardar();
            mpe_AsigProv.Hide();
            GVArticulos.DataBind();
            lbl_msj.Text = "<b>Proveedores agregados con éxito</b>";
            mpe_msj.Show();
        }

        protected void btn_AsigProv_Cancelar_Click(object sender, EventArgs e)
        {
            mpe_AsigProv.Hide();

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
            }
            ctx.SaveChanges();
            solicitud_proveedores proveedor_catAlim;
            if (!ddl_AsigProv_Proveedor1.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor1.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_ABARROTE; //proveedor_catAlim.idCategoriaArticulo = ID_ABARROTE;
                    proveedor_catAlim.idProveedor = idProveedorAsg;
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            if (!ddl_AsigProv_Proveedor2.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor2.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_CARNES; //proveedor_catAlim.idCategoriaArticulo = ID_CARNES;
                    proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor2.SelectedValue);
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            if (!ddl_AsigProv_Proveedor3.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor3.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS; //proveedor_catAlim.idCategoriaArticulo = ID_FRUTASYVERDURAS;
                    proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor3.SelectedValue);
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            if (!ddl_AsigProv_Proveedor4.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor4.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES; //proveedor_catAlim.idCategoriaArticulo = ID_DESECHABLES;
                    proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor4.SelectedValue);
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            //----
            if (!ddl_AsigProv_Proveedor5.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor5.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_AGUA).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_AGUA; //proveedor_catAlim.idCategoriaArticulo = ID_FRUTASYVERDURAS;
                    proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor5.SelectedValue);
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            if (!ddl_AsigProv_Proveedor6.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor6.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_TORTILLA; //proveedor_catAlim.idCategoriaArticulo = ID_FRUTASYVERDURAS;
                    proveedor_catAlim.idProveedor = Convert.ToInt32(ddl_AsigProv_Proveedor6.SelectedValue);
                    proveedor_catAlim.fechaRegistro = DateTime.Now;
                    proveedor_catAlim.relacionadoDAntemano = true;
                    proveedor_catAlim.finalizado = false;
                    ctx.solicitud_proveedores.Add(proveedor_catAlim);
                    ctx.SaveChanges();
                }
                var ListaDeArticulos = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).ToList();
                foreach (solicitud_art_detail articulo in ListaDeArticulos)
                {
                    solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
                    if (articuloBD != null)
                    {
                        articuloBD.idProveedorAsignado = idProveedorAsg;
                    }
                    ctx.SaveChanges();
                }
            }
            return solicitud;
        }
        protected void ddlProveedorCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            mpe_ConfirmaCambioProv.Show();
        }
        protected void btn_ConfirmarCambioProv_Click(object sender, EventArgs e)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //int idSolicitud = Convert.ToInt32(hfId.Value);
            //int idCategoriaSelec = Convert.ToInt32(ddlTipoCat.SelectedValue);
            //int idProveedorSelec = Convert.ToInt32(ddlProveedorCategoria.SelectedValue);
            //solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            //if (solicitud != null && idCategoriaSelec != 0)
            //{
            //    //Crear una nueva relación categoría-proveedor
            //    solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
            //    nuevaRelSolProv.idSolicitud = idSolicitud;
            //    nuevaRelSolProv.idProveedor = idProveedorSelec;
            //    nuevaRelSolProv.idCategoriaArticulo = idCategoriaSelec; //nuevaRelSolProv.idCategoriaArticulo = idCategoriaSelec;
            //    nuevaRelSolProv.fechaRegistro = DateTime.Now;
            //    nuevaRelSolProv.relacionadoDAntemano = true;
            //    nuevaRelSolProv.finalizado = false;
            //    ctx.solicitud_proveedores.Add(nuevaRelSolProv);
            //    ctx.SaveChanges();
            //    var listaArticulosSolicitud = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == idCategoriaSelec).ToList();
            //    foreach (solicitud_art_detail articulo in listaArticulosSolicitud)
            //    {
            //        solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
            //        articuloBD.idProveedorAsignado = idProveedorSelec;
            //    }
            //    ctx.SaveChanges();
            //    //var listaRelSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idCategoriaArticulo == idCategoriaSelec).ToList();
            //    //if (listaRelSolProvs != null)
            //    //{
            //    //    //Borrar las relaciones existentes de esa categoría (pues puede estar compartida con varios proveedores)
            //    //    foreach (solicitud_proveedores relSolProv in listaRelSolProvs)
            //    //    {
            //    //        ctx.solicitud_proveedores.Remove(relSolProv);
            //    //    }
            //    //    ctx.SaveChanges();
            //    //    //Crear una nueva relación categoría-proveedor
            //    //    solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
            //    //    nuevaRelSolProv.idSolicitud = idSolicitud;
            //    //    nuevaRelSolProv.idProveedor = idProveedorSelec;
            //    //    nuevaRelSolProv.idCategoriaArticulo = idCategoriaSelec;
            //    //    nuevaRelSolProv.fechaRegistro = DateTime.Now;
            //    //    ctx.solicitud_proveedores.Add(nuevaRelSolProv);
            //    //    ctx.SaveChanges();
            //    //    var listaArticulosSolicitud = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == idCategoriaSelec).ToList();
            //    //    foreach (solicitud_art_detail articulo in listaArticulosSolicitud)
            //    //    {
            //    //        solicitud_art_detail articuloBD = ctx.solicitud_art_details.Find(articulo.id);
            //    //        articuloBD.idProveedorAsignado = idProveedorSelec;
            //    //    }
            //    //    ctx.SaveChanges();
            //    //}
            //}
            //GVArticulos.DataBind();
        }

        protected void btn_CancelarCcambioProv_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaCambioProv.Hide();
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
            return nuevaSolicitud;
        }
        protected void actualizaDDLs(string ddlControl)
        {
            DropDownList ddl = (DropDownList)fvAgregarArticulo.Row.FindControl(ddlControl);
            int i = Convert.ToInt32(ddl.SelectedValue.ToString());
            //muestraclave(i);
            //muestraconcepto(i);
            //muestramedida(i);
            muestraexistencia(i);
            //muestracategoria(i); Se comentó debido a la simplificación para complacer a Abastecimientos
            //muestragramaje(i);
        }
        protected void muestraconcepto(int id)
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
        }
        protected void muestraclave(int id)
        {
            //DropDownList ddlClave = null;
            //ddlClave = fvAgregarArticulo.FindControl("ddl_Clave") as DropDownList;
            //if (ddlClave != null)
            //{
            //    if (id != 0)        //Si no dio clic en -SELECCIONE-
            //    {
            //        alimentacionEntities ctx = new alimentacionEntities();
            //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
            //        ddlClave.SelectedValue = ielemento.idarticulo.ToString();

            //    }
            //    else
            //    {
            //        ddlClave.SelectedValue = id.ToString();
            //    }
            //}
        }
        protected void muestramedida(int id)
        {
            //DropDownList ddlmedida = null;
            //ddlmedida = fvAgregarArticulo.FindControl("ddlmedida") as DropDownList;
            //if (ddlmedida != null)
            //{
            //    if (id != 0)        //Si no dio clic en -SELECCIONE-
            //    {
            //        alimentacionEntities ctx = new alimentacionEntities();
            //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
            //        if (ielemento.medida != null)
            //        {
            //            ddlmedida.SelectedValue = ielemento.medida.id.ToString();
            //            ddlmedida.Enabled = false;
            //        }
            //        else
            //        {
            //            ddlmedida.Enabled = true;
            //        }
            //    }
            //    else
            //    {
            //        ddlmedida.SelectedValue = id.ToString();
            //    }
            //}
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
            //DropDownList ddlgramajes = null;
            //ddlgramajes = fvAgregarArticulo.FindControl("ddlGramajes") as DropDownList;
            //if (ddlgramajes != null)
            //{
            //    if (id != 0)        //Si no dio clic en -SELECCIONE-
            //    {
            //        alimentacionEntities ctx = new alimentacionEntities();
            //        cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
            //        if (ielemento.cat_gramaje != null)
            //        {
            //            ddlgramajes.SelectedValue = ielemento.cat_gramaje.idgramaje.ToString();
            //            ddlgramajes.Enabled = false;
            //        }
            //        else
            //        {
            //            ddlgramajes.SelectedIndex = 0;
            //        }
            //    }
            //    else
            //    {
            //        ddlgramajes.SelectedValue = id.ToString();
            //    }
            //}
        }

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
        //        int idProveedorGeneral = Convert.ToInt32(ddlProveedorCategoria.SelectedValue);
        //        e.Values["idProveedorAsignado"] = idProveedorGeneral;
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

        protected void fvAgregarArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            ////alimentacionEntities ctx = new alimentacionEntities();
            ////int idArticuloNuevo = (int)Session["idArticuloNuevo"];
            ////solicitud_articulos solicitud = ctx.solicitud_art_details.Where(a => a.id == idArticuloNuevo).FirstOrDefault().solicitud_articulos;
            ////if (solicitud.solicitud_art_details.Count != 0)
            ////{
            //ImageButton btnActualizarTabla = (ImageButton)fvAgregarArticulo.FindControl("imgbtnActualizarTabla");
            //btnActualizarTabla.Visible = true;
            ////Label lblRecalcular = (Label)fvAgregarArticulo.FindControl("lblRecReg");
            ////lblRecalcular.Visible = true;
            ////}
            Session["idArticuloRepetido"] = null;
            //actualizarCantidades();
            GVArticulos.DataBind();
            if (Session["idProveedorSeleccionado"] != null)
            {
                int idProveedor = (int)Session["idProveedorSeleccionado"];
                ////DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");

                //(18/11/14) - N PROVEEDORES POR SOLICITUD - Implementación del cambio de estructura para permitir varios proveedores por solicitud
                //ddlProveedor.SelectedValue = idProveedor.ToString();
            }
            //comportamientoSeleccionArticulo();
            hidArtf.Value = "";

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
        //CHECAR QUE NO HAYAN RELACIONES SOL-PROV REPETIDAS Y/O CON NINGÚN ARTÍCULO RELACIONADO
        private void verificarRelSolProv(int idSolicitud)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                List<solicitud_proveedores> listaSolProvOrdenada = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud).OrderBy(sp => sp.idProveedor).ToList();
                List<solicitud_proveedores> listaSolProvUnificada = new List<solicitud_proveedores>();
                List<solicitud_proveedores> listaSolProvABorrar = new List<solicitud_proveedores>();
                foreach (solicitud_proveedores sp in listaSolProvOrdenada)
                {
                    if (listaSolProvUnificada.Find(rsp => rsp.idProveedor == sp.idProveedor) == null)
                    {
                        listaSolProvUnificada.Add(sp);
                    }
                }
                foreach (solicitud_proveedores sp in listaSolProvUnificada)
                {
                    var listaArticulosProveedor = ctx.solicitud_art_details.Where(art => art.id_solicitud == idSolicitud && art.idProveedorAsignado == sp.idProveedor).ToList();
                    if (listaArticulosProveedor == null || listaArticulosProveedor.Count == 0)
                    {
                        listaSolProvABorrar.Add(sp);
                    }
                }
                foreach (solicitud_proveedores sp in listaSolProvABorrar)
                {
                    ctx.solicitud_proveedores.Remove(sp);
                }
                ctx.SaveChanges();
            }
            catch (Exception excep) { }
        }

        private void solicitudGuardar(bool validar)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = int.Parse(hfId.Value);
                solicitud_articulos solicitudAGuardar = ctx.solicitud_articulos.Where(x => x.id == idSolicitud).FirstOrDefault();

                if (validar)
                {
                    //Verifricar que todo haya sido relacionado.
                    var ListaArticulosSinAsignacion = from listaArticulos in ctx.solicitud_art_details
                                                      where !listaArticulos.idProveedorAsignado.HasValue && listaArticulos.id_solicitud == idSolicitud
                                                      select listaArticulos;

                    if (ListaArticulosSinAsignacion != null && ListaArticulosSinAsignacion.Count() > 0)
                    {
                        lbl_msj.Text = "Aún quedan artículos sin un proveedor asignado, favor de asignarlos.";
                        mpe_msj.Show();
                    }
                    else
                    {
                        //VERIFICACIÓN DE RELACIÓN SOLICITUD-PROVEEDOR
                        //verificarRelSolProv(idSolicitud); //YA NO ES NECESARIO, PUES SE VALIDA DESDE QUE SE ASIGNA, ADEMÁS DE QUE PUEDEN EXISTIR REPETIDOS
                        solicitudAGuardar.enuso = false;
                        solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Revisada;
                        //Nuevo cambio 
                        //
                        //solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.Enviada_A_Provedor; 
                        solicitudAGuardar.revisoDabastecimientos = User.Identity.Name;

                        ctx.SaveChanges();
                        Session["idSolicitud"] = idSolicitud;
                        //Response.Redirect("~/Reportes/ReporteSolicitud.aspx", true);

                        //Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    }
                }
                else
                {
                    solicitudAGuardar.enuso = false;
                    solicitudAGuardar.revisoDabastecimientos = User.Identity.Name;
                    solicitudAGuardar.status = (int)AdministrarEstatus.Estatus.A_Modificación;

                    //Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    ctx.SaveChanges();
                }

                //Redirigir a la página de recepción de solicitudes
                string[] roles = Roles.GetRolesForUser();
                RedirectBandeja(roles[0]);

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

        protected void GVArticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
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
                ////Verficar que si está eliminando el último artículo de la solicitud de esa categoría y proveedor, borrar el registro de la BD
                //int numArticulosCatProv = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == articulo.cat_licitacion.idtipocategoria && art.idProveedorAsignado == art.idProveedorAsignado).Count();
                //if (numArticulosCatProv == 1)
                //{
                //    //Era el último, así que a borrar
                //    solicitud_proveedores relSolProv = solicitud.solicitud_proveedores.Where(sp => sp.idCategoriaArticulo == articulo.cat_licitacion.idtipocategoria && sp.idProveedor == articulo.idProveedorAsignado).FirstOrDefault();
                //    if (relSolProv != null)
                //    {
                //        context.solicitud_proveedores.Remove(relSolProv);
                //        context.SaveChanges();
                //    }

                //}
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
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = Convert.ToInt32(hfId.Value);
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitud != null)
                {
                    solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    //DropDownList ddlProveedorSeleccionado = (DropDownList)e.Row.FindControl("ddlProveedorArticulo");
                    //ddlProveedorSeleccionado.SelectedValue = Convert.ToInt32(detalleSolicitud.idProveedorAsignado).ToString();
                }
            }
            else
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    if (Session["RevisionSolicitud"] != null && Convert.ToBoolean(Session["RevisionSolicitud"]))
                    {
                        List<datosArticulos> articulosRevisados = (List<datosArticulos>)Session["listaDeArticulosRevisados"];
                        if (articulosRevisados != null)
                        {
                            bool seUsoMenu = Session["idMenu"] != null;
                            List<datosArticulos> listaObservacionesDelArticulo = articulosRevisados.Where(ar => ar.idRegistroSolicitudDetalle == detalleSolicitud.id).ToList();
                            Label lbl_uv_Item = e.Row.FindControl("lbl_uv_Item") as Label;
                            Label lblCantidad = e.Row.FindControl("lblCantidad") as Label;

                            Label lblInfoDescripcion = e.Row.FindControl("lblInfoDescripcion") as Label;
                            Label lblInfoVU = e.Row.FindControl("lblInfoVU") as Label;
                            Label lblInfoCantidad = e.Row.FindControl("lblInfoCantidad") as Label;

                            lblInfoDescripcion.Visible = false;
                            lblInfoVU.Visible = false;
                            lblInfoCantidad.Visible = false;

                            foreach (datosArticulos datoObservacionArt in listaObservacionesDelArticulo)
                            {
                                switch (datoObservacionArt.tipoArticulo)
                                {
                                    case datosArticulos.PresenciaArticulo.Repetido:
                                        {
                                            //El artículo es repetido, por lo que se "notificará" si es que se tiene seleccionado su checkBox
                                            if (seUsoMenu)
                                            {
                                                if (chbxArtRepetidos.Checked)
                                                {
                                                    lblInfoDescripcion.Attributes.CssStyle.Add("font-weight", "bold");
                                                    lblInfoDescripcion.Text = datoObservacionArt.mensaje;
                                                    lblInfoDescripcion.Visible = true;
                                                    e.Row.BackColor = Color.FromArgb(255, 255, 255);
                                                }
                                                else
                                                {
                                                    e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                    lbl_uv_Item.Attributes.CssStyle.Remove("font-weight");
                                                }
                                            }
                                            else
                                            {
                                                if (chbxArtRepetidos_SM.Checked)
                                                {
                                                    lblInfoDescripcion.Attributes.CssStyle.Add("font-weight", "bold");
                                                    lblInfoDescripcion.Text = datoObservacionArt.mensaje;
                                                    lblInfoDescripcion.Visible = true;
                                                    e.Row.BackColor = Color.FromArgb(255, 255, 255);
                                                }
                                                else
                                                {
                                                    e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                    lbl_uv_Item.Attributes.CssStyle.Remove("font-weight");
                                                }
                                            }
                                        }
                                        break;
                                    case datosArticulos.PresenciaArticulo.Menu_Presente:
                                        {
                                            //El artículo está contenido en el menú, por lo que se buscará su posible error
                                            switch (datoObservacionArt.error)
                                            {
                                                case (datosArticulos.TipoError.VU):
                                                    {
                                                        if (chbxArtAlterados.Checked)
                                                        {
                                                            if (chbxArtAltVU.Checked)
                                                            {
                                                                e.Row.BackColor = Color.FromArgb(255, 160, 122);
                                                                lbl_uv_Item.Attributes.CssStyle.Add("font-weight", "bold");
                                                                lblInfoVU.Text = datoObservacionArt.mensaje;
                                                                lblInfoVU.Visible = true;
                                                            }
                                                            else
                                                            {
                                                                lbl_uv_Item.Attributes.CssStyle.Remove("font-weight");
                                                                //Verificar si está chequeado con anterioridad alguno de Cantidades (+ o -) pues si se "normaliza" el color, corre el peligro de quedarse con el último registro de error
                                                                if (chbxArtAltCantidadesDeMas.Checked == false && chbxArtAltCantidadesDeMenos.Checked == false)
                                                                {
                                                                    e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lbl_uv_Item.Attributes.CssStyle.Remove("font-weight");
                                                        }
                                                    }
                                                    break;
                                                case (datosArticulos.TipoError.CantidadDeMas):
                                                    {
                                                        if (chbxArtAlterados.Checked)
                                                        {
                                                            if (chbxArtAltCantidadesDeMas.Checked)
                                                            {
                                                                e.Row.BackColor = Color.FromArgb(255, 160, 122);
                                                                lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                                lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                                lblInfoCantidad.Visible = true;
                                                            }
                                                            else
                                                            {
                                                                //Verificar que el check de menos y que el check de UV no estén checkeados para no volverlos "normales"
                                                                lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                                if (chbxArtAltCantidadesDeMenos.Checked == false && chbxArtAltVU.Checked == false)
                                                                {
                                                                    e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                        }
                                                    }
                                                    break;
                                                case (datosArticulos.TipoError.CantidadDeMenos):
                                                    {

                                                        if (chbxArtAlterados.Checked)
                                                        {

                                                            if (chbxArtAltCantidadesDeMenos.Checked)
                                                            {
                                                                e.Row.BackColor = Color.FromArgb(255, 160, 122);
                                                                lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                                lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                                lblInfoCantidad.Visible = true;
                                                            }
                                                            else
                                                            {
                                                                //Verificar que el check de mas y que el check de UV no estén checkeados para no volverlos "normales"
                                                                lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                                if (chbxArtAltCantidadesDeMas.Checked == false && chbxArtAltVU.Checked == false)
                                                                {
                                                                    e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                        }
                                                    }
                                                    break;
                                                case (datosArticulos.TipoError.Correcto):
                                                    {

                                                        if (chbxArtSinAlteracion.Checked)
                                                        {
                                                            lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                            lblInfoCantidad.Visible = true;
                                                            e.Row.BackColor = Color.FromArgb(0, 147, 73);
                                                            lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                        }
                                                    }
                                                    break;
                                            }
                                        }
                                        break;
                                    case datosArticulos.PresenciaArticulo.Menu_Agregado:
                                        {
                                            if (chbxArtAdicionales.Checked)
                                            {
                                                lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                lblInfoCantidad.Visible = true;
                                                lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                e.Row.BackColor = Color.FromArgb(255, 169, 64);
                                            }
                                            else
                                            {
                                                e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                            }
                                        }
                                        break;
                                    case datosArticulos.PresenciaArticulo.SolicitudSinMenu:
                                        {
                                            switch (datoObservacionArt.error)
                                            {
                                                case (datosArticulos.TipoError.CantidadDeMas):
                                                    {
                                                        if (chbxArtAlterados_SM.Checked)
                                                        {
                                                            if (chbxArtAltCantMas_SM.Checked)
                                                            {
                                                                lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                                lblInfoCantidad.Visible = true;
                                                                lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                                e.Row.BackColor = Color.FromArgb(255, 160, 122);
                                                            }
                                                            else
                                                            {
                                                                e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                                lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");

                                                        }
                                                    }
                                                    break;
                                                case (datosArticulos.TipoError.CantidadDeMenos):
                                                    {
                                                        if (chbxArtAlterados_SM.Checked)
                                                        {
                                                            if (chbxArtAltCantMenos_SM.Checked)
                                                            {
                                                                lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                                lblInfoCantidad.Visible = true;
                                                                lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                                e.Row.BackColor = Color.FromArgb(255, 160, 122);
                                                            }
                                                            else
                                                            {
                                                                e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                                lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");

                                                        }
                                                    }
                                                    break;
                                                case (datosArticulos.TipoError.Correcto):
                                                    {
                                                        if (chbxArtSinAlteracion_SM.Checked)
                                                        {
                                                            lblInfoCantidad.Text = datoObservacionArt.mensaje;
                                                            lblInfoCantidad.Visible = true;
                                                            lblCantidad.Attributes.CssStyle.Add("font-weight", "bold");
                                                            e.Row.BackColor = Color.FromArgb(0, 147, 73);
                                                        }
                                                        else
                                                        {
                                                            e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                                            lblCantidad.Attributes.CssStyle.Remove("font-weight");
                                                        }
                                                    }
                                                    break;
                                            }
                                        }
                                        break;
                                }
                            }


                        }
                    }




                    //solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    //if (Session["idArticuloRepetido"] != null)
                    //{
                    //    int id = (int)detalleSolicitud.id_art_lic;
                    //    int idRpetido = (int)Session["idArticuloRepetido"];
                    //    if (id == idRpetido)
                    //    {
                    //        e.Row.BackColor = Color.LightSalmon;
                    //    }
                    //}
                    //if (Session["RevisionSolicitud"] != null && Convert.ToBoolean(Session["RevisionSolicitud"]))
                    //{
                    //    if (Session["idMenu"] != null)       //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
                    //    {
                    //        List<datosArticulos> articulosRevisados = (List<datosArticulos>)Session["listaDeArticulosRevisados"];
                    //        if (articulosRevisados != null)
                    //        {
                    //            datosArticulos articuloRevisado = articulosRevisados.Where(ar => ar.clave == detalleSolicitud.id_art_lic && ar.gramajeEnBruto == detalleSolicitud.articuloGramajeEnBruto).FirstOrDefault();
                    //            //El artículo que se está analizando de la solicitud es de un menú
                    //            if (articuloRevisado != null)
                    //            {
                    //                Label info = e.Row.FindControl("lblInfoVU") as Label;
                    //                info.Text = articuloRevisado.mensaje;
                    //                e.Row.BackColor = Color.FromArgb(articuloRevisado.rojo, articuloRevisado.verde, articuloRevisado.azul);
                    //            }
                    //            else //El artículo que se está analizando de la solicitud NO es de un menú
                    //            {
                    //                decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
                    //                decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                    //                decimal elementos = cantidadElementos();
                    //                decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                    //                if (Session["idMenuSeleccionado"] != null)
                    //                {
                    //                    cantidadSolicitud = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], detalleSolicitud.cat_licitacion, cantidadSolicitud);
                    //                }
                    //                cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);

                    //                if (detalleSolicitud.cantidad != cantidadSolicitud)
                    //                {
                    //                    Label info = e.Row.FindControl("lblInfoVU") as Label;
                    //                    info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                    //                        " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                    //                    e.Row.BackColor = Color.FromArgb(255, 214, 198);
                    //                }
                    //                else
                    //                {
                    //                    Label info = e.Row.FindControl("lblInfoVU") as Label;
                    //                    info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                    //                        " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                    //                    e.Row.BackColor = Color.FromArgb(136, 216, 159);
                    //                }
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
                    //        decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
                    //        decimal elementos = cantidadElementos();
                    //        decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                    //        cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
                    //        if (detalleSolicitud.cantidad != cantidadSolicitud)
                    //        {
                    //            Label info = e.Row.FindControl("lblInfoVU") as Label;
                    //            info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                    //                " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                    //            e.Row.BackColor = Color.FromArgb(255, 214, 198);
                    //        }
                    //        else
                    //        {
                    //            Label info = e.Row.FindControl("lblInfoVU") as Label;
                    //            info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
                    //                " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
                    //            e.Row.BackColor = Color.FromArgb(136, 216, 159);
                    //        }
                    //    }
                    //}
                }
            }
        }
        //protected void GVArticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (GVArticulos.EditIndex != -1 && GVArticulos.EditIndex == e.Row.RowIndex)
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        int idSolicitud = Convert.ToInt32(hfId.Value);
        //        solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
        //        if (solicitud != null)
        //        {
        //            solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
        //            DropDownList ddlProveedorSeleccionado = (DropDownList)e.Row.FindControl("ddlProveedorArticulo");
        //            ddlProveedorSeleccionado.SelectedValue = Convert.ToInt32(detalleSolicitud.idProveedorAsignado).ToString();
        //        }
        //    }
        //    else
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
        //            if (Session["idArticuloRepetido"] != null)
        //            {
        //                int id = (int)detalleSolicitud.id_art_lic;
        //                int idRpetido = (int)Session["idArticuloRepetido"];
        //                if (id == idRpetido)
        //                {
        //                    e.Row.BackColor = Color.LightSalmon;
        //                }
        //            }
        //            if (Session["RevisionSolicitud"] != null && Convert.ToBoolean(Session["RevisionSolicitud"]))
        //            {
        //                if (Session["idMenu"] != null)       //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
        //                {
        //                    List<datosArticulos> articulosRevisados = (List<datosArticulos>)Session["listaDeArticulosRevisados"];
        //                    if (articulosRevisados != null)
        //                    {
        //                        datosArticulos articuloRevisado = articulosRevisados.Where(ar => ar.clave == detalleSolicitud.id_art_lic && ar.gramajeEnBruto == detalleSolicitud.articuloGramajeEnBruto).FirstOrDefault();
        //                        //El artículo que se está analizando de la solicitud es de un menú
        //                        if (articuloRevisado != null)
        //                        {
        //                            Label info = e.Row.FindControl("lblInfoVU") as Label;
        //                            info.Text = articuloRevisado.mensaje;
        //                            e.Row.BackColor = Color.FromArgb(articuloRevisado.rojo, articuloRevisado.verde, articuloRevisado.azul);
        //                        }
        //                        else //El artículo que se está analizando de la solicitud NO es de un menú
        //                        {
        //                            //decimal uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
        //                            //decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                            //decimal elementos = cantidadTotalObtener(1);
        //                            //decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                            decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
        //                            decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                            decimal elementos = cantidadElementos();
        //                            decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                            if (Session["idMenuSeleccionado"] != null)
        //                            {
        //                                cantidadSolicitud = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], detalleSolicitud.cat_licitacion, cantidadSolicitud);
        //                            }
        //                            cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);

        //                            if (detalleSolicitud.cantidad != cantidadSolicitud)
        //                            {
        //                                Label info = e.Row.FindControl("lblInfoVU") as Label;
        //                                info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
        //                                    " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
        //                                e.Row.BackColor = Color.FromArgb(255, 214, 198);
        //                            }
        //                            else
        //                            {
        //                                Label info = e.Row.FindControl("lblInfoVU") as Label;
        //                                info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
        //                                    " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
        //                                e.Row.BackColor = Color.FromArgb(136, 216, 159);
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    //decimal uv = detalleSolicitud.uv == null ? 1 : (decimal)detalleSolicitud.uv == 0 ? 1 : (decimal)detalleSolicitud.uv;
        //                    //decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 1 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                    //decimal elementos = cantidadTotalObtener(1);
        //                    decimal uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
        //                    decimal gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                    decimal elementos = cantidadElementos();
        //                    decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                    cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
        //                    if (detalleSolicitud.cantidad != cantidadSolicitud)
        //                    {
        //                        Label info = e.Row.FindControl("lblInfoVU") as Label;
        //                        info.Text = "Cantidad de artículo solicitado NO corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
        //                            " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
        //                        e.Row.BackColor = Color.FromArgb(255, 214, 198);
        //                    }
        //                    else
        //                    {
        //                        Label info = e.Row.FindControl("lblInfoVU") as Label;
        //                        info.Text = "Cantidad de artículo solicitado SÍ corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleSolicitud.articuloGramajeEnBruto + ")" +
        //                            " * (" + detalleSolicitud.uv + " ) * (" + elementos + ") = " + cantidadSolicitud;
        //                        e.Row.BackColor = Color.FromArgb(136, 216, 159);
        //                    }
        //                }
        //            }
        //            else /*** LA SOLICITUD NO SE ESTÁ REVISANDO ***/
        //            {
        //                if (Session["idMenu"] != null)       //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
        //                {

        //                }
        //                else
        //                {

        //                }
        //            }

        //        }
        //    }
        //}
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            //lbl_msj.Text = "Espere por favor...";
            //btn_Ok.Visible = false;
            //mpe_msj.Show();

            //Cambios por separacion de dependencias
            //Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
            string[] roles = Roles.GetRolesForUser();
            RedirectBandeja(roles[0]);
        }

        private void RedirectBandeja(string roleUsuario)
        {
            switch (roleUsuario)
            {
                case "Capturista de Solicitudes - DGPRS":
                    Response.Redirect("~/OfAlimentos/BandejaSolicitudes.aspx", false);
                    break;
                case "Capturista de Solicitudes - TRANSITO":
                    Response.Redirect("~/OfAlimentosTransito/BandejaSolicitudesTransito.aspx", false);
                    break;
                case "Capturista de Solicitudes - C.E.I.S.":
                    Response.Redirect("~/OfAlimentosCEIS/BandejaSolicitudesCEIS.aspx", false);
                    break;
                case "Capturista de Solicitudes - CIEPA":
                    Response.Redirect("~/OfAlimentosCIEPA/BandejaCIEPA.aspx", false);
                    break;
                default:
                    Response.Redirect("~/OfAbastecimientos/Externo/RecepcionSolicitudes.aspx", false);
                    break;
            }
        }

        protected void txtNoElementosValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = (args.Value.Length >= 0);
        }

        protected void fvAgregarArticulo_Limpiar(bool limpiarConcepto)
        {
            //ListItem item = null;
            //DropDownList ddlACambiar = null;
            Label lblACambiar = null;
            TextBox txtACambiar = null;
            if (limpiarConcepto)
            {
                //item = new ListItem();
                //item.Text = "-SELECCIONE-";
                //item.Value = "0";
                //ddlACambiar = fvAgregarArticulo.FindControl("ddlConcepto") as DropDownList;
                //ddlACambiar.Items.Clear();
                //ddlACambiar.Items.Add(item);
                txtACambiar = fvAgregarArticulo.FindControl("txtDescripcionArticulo") as TextBox;
                txtACambiar.Text = "";
                txtACambiar = fvAgregarArticulo.FindControl("txtClaveArticulo") as TextBox;
                txtACambiar.Text = "";
            }
            //string[] idDDLs = new string[] { "ddlmedida", "ddlGramajes" };
            //for (int i = 0; i < idDDLs.Length; i++)
            //{
            //    ddlACambiar = fvAgregarArticulo.FindControl(idDDLs[i]) as DropDownList;
            //    ddlACambiar.ClearSelection();
            //}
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
            //hfdidTipoCat.Value = ((DropDownList)sender).SelectedValue;
            edsMasterDetails.DataBind();
            //GVArticulos.DataBind();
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
            int idCategoriaSeleccionada = Convert.ToInt32(ddlTipoCat.SelectedValue);
            //reaccionDDLProveedor(idCategoriaSeleccionada);
        }
        protected void reaccionDDLProveedor(int idCategoriaSeleccionada)
        {
            //if (idCategoriaSeleccionada == 0)
            //{
            //    ddlProveedorCategoria.SelectedIndex = 0;
            //}
            //else
            //{
            //    int idProvMayoritario = 0;
            //    int cantidadArticulosMayor = 0;
            //    int cantidadArticulosActual = 0;
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idSolicitud = Convert.ToInt32(hfId.Value);
            //    var listaRelsSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud).ToList();
            //    solicitud_articulos solicitudActual = ctx.solicitud_articulos.Find(idSolicitud);
            //    if (listaRelsSolProvs != null && solicitudActual != null)
            //    {
            //        foreach (solicitud_proveedores relSolProvs in listaRelsSolProvs)
            //        {
            //            cantidadArticulosActual = solicitudActual.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == idCategoriaSeleccionada && art.idProveedorAsignado == relSolProvs.idProveedor).ToList().Count;
            //            if (cantidadArticulosActual > cantidadArticulosMayor)
            //            {
            //                cantidadArticulosMayor = cantidadArticulosActual;
            //                idProvMayoritario = (int)relSolProvs.idProveedor;
            //            }
            //        }
            //    }
            //    ddlProveedorCategoria.SelectedValue = idProvMayoritario.ToString();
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
                    //cantidad = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo, cantidad);
                    decimal porcentajeReduccionElMenu = 0;
                    decimal.TryParse(Session["porcentajeReduccionElMenu"].ToString(), out porcentajeReduccionElMenu);
                    cantidad = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], porcentajeReduccionElMenu, articulo, cantidad);
                }
                cantidad = AdministrarSolicitud.CantidadRedondeada(cantidad, articulo.medida.id, articulo.idtipocategoria);
                TextBox txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantAPedir");
                txtCantidades.Text = cantidad.ToString();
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
                case (int)TipoSolicitud.Complemento:               // Solicitud Normal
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
            /*Requerimiento de Alimentos y Abastecimientos (pfff al fin uno de las cosas que acordaron)....Iluso, dio algunos problemas, pero bueno, otro requerimiento más*/
            /*Si la unidad de medida del producto es KILO (Kilogramo) entonces se aplica el criterio => 3.433 sube a 3.500 || 3.423 baja a 3.400*/
            /*Si la unidad de medida del producto no es KILO (Kilogramo) entonces se aplica el criterio => 4.333 sube a 5 || 4.299 baja a 4*/
            // <> Kilo => FRASCO, LITRO, GARRAFA, PIEZA, PAQUETE, BULTO, BOLSA, ROLLO, BALON, CAJA (Hasta el momento - 13/10/14 02:26pm)
            //if (resultadoMult >= (decimal)0.26 && resultadoMult < (decimal)0.27)
            //{
            //    string entro = "si";
            //}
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
        //protected decimal cantidadRedondeada(decimal resultadoMult, int unidadMedida)
        //{
        //    /*Requerimiento de Alimentos y Abastecimientos (pfff al fin uno de las cosas que acordaron)*/
        //    /*Si la unidad de medida del producto es KILO (Kilogramo) entonces se aplica el criterio => 3.433 sube a 3.500 || 3.423 baja a 3.400*/
        //    /*Si la unidad de medida del producto no es KILO (Kilogramo) entonces se aplica el criterio => 4.333 sube a 5 || 4.299 baja a 4*/
        //    // <> Kilo => FRASCO, LITRO, GARRAFA, PIEZA, PAQUETE, BULTO, BOLSA, ROLLO, BALON, CAJA (Hasta el momento - 13/10/14 02:26pm)

        //    decimal parteEntera = Math.Truncate(resultadoMult);
        //    decimal decimas = resultadoMult - parteEntera;
        //    if (unidadMedida != 0)
        //    {
        //        if (unidadMedida == ID_TIPO_UNIDADMEDIDA_KILO)
        //        {
        //            if (parteEntera == 0)
        //            {
        //                return resultadoMult;
        //            }
        //            else
        //            {
        //                decimal cantidad = decimas * 10;
        //                decimal decima = Math.Truncate(cantidad);
        //                if (decima == 0)
        //                {
        //                    if (cantidad >= (decimal)0.3)
        //                        decima++;
        //                    decimas = decima / 10;
        //                }
        //                else
        //                {
        //                    decimal centecimas = cantidad - decima;
        //                    if (centecimas >= (decimal)0.3)
        //                        decima++;
        //                    decimas = decima / 10;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            //if (parteEntera == 0)
        //            //{
        //            //    return 1;
        //            //}
        //            //else
        //            //{
        //            //    if (decimas < (decimal)0.01)
        //            //    {
        //            //        return 0;
        //            //    }
        //            //    else
        //            //    { 
        //            //    }
        //            //    if (decimas >= (decimal)0.3)
        //            //        parteEntera++;
        //            //    decimas = 0;
        //            //}
        //            if (parteEntera == 0)
        //            {
        //                if (decimas >= (decimal)0.3)
        //                {
        //                    return 1;
        //                }
        //                else
        //                {
        //                    return 0;
        //                }
        //            }
        //            else
        //            {
        //                if (decimas >= (decimal)0.3)
        //                    parteEntera++;
        //                decimas = 0;
        //            }
        //        }
        //    }
        //    return (parteEntera + decimas);
        //}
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
            GridViewRow fila = GVArticulos.Rows[e.RowIndex];
            solicitud_art_detail articuloEditado = new solicitud_art_detail();
            articuloEditado.id = (int)e.Keys["id"];
            articuloEditado.cantidad = string.IsNullOrEmpty((string)e.OldValues["cantidad"]) ? 0 : decimal.Parse(e.OldValues["cantidad"].ToString());
            articuloEditado.uv = string.IsNullOrEmpty((string)e.OldValues["uv"]) ? 0 : decimal.Parse(e.OldValues["uv"].ToString());
            //articuloEditado.observacion = (string)e.OldValues["observacion"];
            articuloEditado.observacion = e.OldValues["observacion"] == null ? null : e.OldValues["observacion"].ToString();
            Session["articuloEditado"] = articuloEditado;

            //DropDownList ddlProveedorSeleccionado = (DropDownList)fila.FindControl("ddlProveedorArticulo");
            //int idProveedorNuevo = Convert.ToInt32(ddlProveedorSeleccionado.SelectedValue);
            //int idProveedorActual = Convert.ToInt32(e.OldValues["idProveedorAsignado"]);
            //if (idProveedorNuevo == 0)
            //    e.NewValues["idProveedorAsignado"] = null;
            //else if (idProveedorNuevo != idProveedorActual)
            //{
            //    //Si no existe una relación Solicitud-Proveedor, crearla. Al final, cuando se guarde, se corregirán todas las relaciones creadas
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idSolicitud = Convert.ToInt32(hfId.Value);
            //    int idCategoriaArticulo = Convert.ToInt32(e.OldValues["cat_licitacion.idtipocategoria"]);
            //    solicitud_proveedores relSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idProveedor == idProveedorNuevo).FirstOrDefault();
            //    if (relSolProvs == null)
            //    {
            //        //No existe, por lo que hay que creearla
            //        solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
            //        nuevaRelSolProv.idSolicitud = idSolicitud;
            //        nuevaRelSolProv.idProveedor = idProveedorNuevo;
            //        //nuevaRelSolProv.idCategoriaArticulo = idCategoriaArticulo;
            //        nuevaRelSolProv.fechaRegistro = DateTime.Now;
            //        nuevaRelSolProv.relacionadoDAntemano = true;
            //        nuevaRelSolProv.finalizado = false;
            //        ctx.solicitud_proveedores.Add(nuevaRelSolProv);
            //    }
            //    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            //    e.NewValues["idProveedorAsignado"] = idProveedorNuevo;
            //    ctx.SaveChanges();

            //    ////Verificar que si no existe aún una relación idSolicitud-ProveedorNuevo-Categoría, entonces crear una nueva
            //    ////Ahora bien, ya existe y se desea cambiar, buscar si hay más artículos con el actual proveedor y esa categoría, si no los hay, borrar, si los hay no borrar
            //    //alimentacionEntities ctx = new alimentacionEntities();
            //    //int idSolicitud = Convert.ToInt32(hfId.Value);
            //    //int idCategoriaArticulo = Convert.ToInt32(e.OldValues["cat_licitacion.idtipocategoria"]);
            //    //solicitud_proveedores relSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idCategoriaArticulo == idCategoriaArticulo && sp.idProveedor == idProveedorNuevo).FirstOrDefault();
            //    //if (relSolProvs == null)
            //    //{
            //    //    //No existe, por lo que hay que creearla
            //    //    solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
            //    //    nuevaRelSolProv.idSolicitud = idSolicitud;
            //    //    nuevaRelSolProv.idProveedor = idProveedorNuevo;
            //    //    nuevaRelSolProv.idCategoriaArticulo = idCategoriaArticulo;
            //    //    nuevaRelSolProv.fechaRegistro = DateTime.Now;
            //    //    ctx.solicitud_proveedores.Add(nuevaRelSolProv);
            //    //}
            //    //solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            //    //var listaArtsCatProv = solicitud.solicitud_art_details.Where(sa => sa.cat_licitacion.idtipocategoria == idCategoriaArticulo && sa.idProveedorAsignado == idProveedorActual).ToList();
            //    //if (listaArtsCatProv != null && listaArtsCatProv.Count == 1)
            //    //{
            //    //    //Sólo existía ese artículo de esa categoría con ese proveedor, por lo que hay que borrar
            //    //    solicitud_proveedores relSolProvsBorrar = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idCategoriaArticulo == idCategoriaArticulo && sp.idProveedor == idProveedorActual).FirstOrDefault();
            //    //    ctx.solicitud_proveedores.Remove(relSolProvsBorrar);
            //    //}
            //    //e.NewValues["idProveedorAsignado"] = idProveedorNuevo;
            //    //ctx.SaveChanges();
            //}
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
                case (int)TipoSolicitud.Complemento:               // Solicitud Normal
                    lblNElem.Visible = true;
                    lblNElemCompl.Visible = true;
                    txtNoElementos.Visible = true;
                    txtComplementoElem.Visible = true;

                    lbIdSolAnterior.Text = "";
                    lbIdSolAnterior.Visible = false;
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
            //NOTA: Abastecimientos expresó que por el momento los objetos no tendrían relación con los proveedores
            //if (fvAgregarArticulo.CurrentMode == FormViewMode.Insert)
            //{
            //    if (!String.IsNullOrEmpty(hfId.Value))
            //    {
            //        alimentacionEntities ctx = new alimentacionEntities();
            //        int idSolicitud = int.Parse(hfId.Value);
            //        if (idSolicitud != 0)
            //        {
            //            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            //            DropDownList ddlProveedor = (DropDownList)fvAgregarArticulo.FindControl("ddlProveedor");
            //            Session["idProveedorSolicitud"] = solicitud.idProveedor;
            //            if (solicitud.idProveedor != null)
            //            {
            //                ddlProveedor.SelectedValue = solicitud.idProveedor.ToString();
            //            }
            //            else
            //            {
            //                ddlProveedor.ClearSelection();
            //            }
            //        }
            //    }
            //}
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
                        resultado = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], (bool)Session["puedeReducirseArtEdit"], resultado, (int)Session["idArticuloEditado"]);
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
            solicitudGuardar(false);
        }

        protected void btnFinalizarYValidar_Click(object sender, EventArgs e)
        {
            solicitudGuardar(true);
        }

        protected void btnGuardarObservRev_Click(object sender, EventArgs e)
        {
            try
            {
                int idSolicitud = Convert.ToInt32(hfId.Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                solicitud.observacionesAbastecimientos = txtObservRev.Text;
                ctx.SaveChanges();
                //lblMsjObservRev.Text = "Observaciones guardadas exitosamente";
                btnGuardarObservRev.Enabled = false;
            }
            catch (Exception exc)
            {
                lblMsjObservRev.Text = "Error:" + exc.Message;
                btnGuardarObservRev.Enabled = false;
            }
        }

        protected void txtObservRev_TextChanged(object sender, EventArgs e)
        {
            btnGuardarObservRev.Enabled = true;
            lblMsjObservRev.Text = "";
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
                            //producto.cantidad = adminMenu.aplicarReduccion(menu, detalle.cat_licitacion, cantidadTotalRedondeada);

                            decimal cantidadTotalRedondeada = adminMenu.aplicarReduccion(menu, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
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
                            //producto.cantidad = adminMenu.aplicarReduccion(menuNuevo,detalle.cat_licitacion,cantidadTotalRedondeada);

                            decimal cantidadTotalRedondeada = adminMenu.aplicarReduccion(menuNuevo, detalle.cat_licitacion, (uv * gramajeEnBruto * elementos));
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
                    Session["idMenuAnterior"] = Session["idMenuSeleccionado"];
                }

            }
        }
        class datosArticulos
        {
            public int idRegistroSolicitudDetalle;
            public int rojo;
            public int verde;
            public int azul;
            public string mensaje;
            public decimal gramajeEnBruto;
            public enum PresenciaArticulo { Menu_Presente = 1, Menu_Agregado = 2, Repetido = 3, Menu_Quitado = 4, SolicitudSinMenu = 5 };
            public enum TipoError { VU = 1, CantidadDeMas = 2, CantidadDeMenos = 3, Correcto = 4 };
            public PresenciaArticulo tipoArticulo;
            public TipoError error;
            public datosArticulos()
            {
            }
            public datosArticulos(int clave, int rojo, int verde, int azul, string mensaje, decimal gramaje, TipoError error, PresenciaArticulo tipoArticulo)
            {
                this.idRegistroSolicitudDetalle = clave;
                this.rojo = rojo;
                this.verde = verde;
                this.azul = azul;
                this.mensaje = mensaje;
                this.gramajeEnBruto = gramaje;
                this.tipoArticulo = tipoArticulo;
                this.error = error;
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
        //                                //cantidadMenu = adminMenu.aplicarReduccion(menu,detalleMenu.cat_licitacion,cantidadMenu);

        //                                cantidadMenu = adminMenu.aplicarReduccion(menu, detalleMenu.cat_licitacion, cantidadMenu);
        //                                cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleMenu.cat_licitacion.idunidadmedida);
        //                                uv = detalleSolicitud.uv == null ? 0 : (decimal)detalleSolicitud.uv == 0 ? 0 : (decimal)detalleSolicitud.uv;
        //                                gramajeEnBruto = detalleSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleSolicitud.articuloGramajeEnBruto;
        //                                decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
        //                                //cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
        //                                //cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleSolicitud.cat_licitacion.idunidadmedida, detalleSolicitud.cat_licitacion.idtipocategoria);
        //                                //cantidadSolicitud = adminMenu.aplicarReduccion (solicitud.cat_menu,detalleSolicitud.cat_licitacion,cantidadSolicitud);

        //                                cantidadSolicitud = adminMenu.aplicarReduccion(solicitud.cat_menu, detalleSolicitud.cat_licitacion, cantidadSolicitud);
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
        private void solicitudRevision()
        {
            Session["RevisionSolicitud"] = true;
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            List<solicitud_art_detail> listaArticulosEnSolicitudProcesados = new List<solicitud_art_detail>();
            List<datosArticulos> listaArticulosRevisados = new List<datosArticulos>();
            List<menu_articulos> listaArticulosDelMenu = new List<menu_articulos>();
            int totalArticulos = solicitud.solicitud_art_details.Count;
            int totalArticulosMenu = -1;
            int totalA_Ab = 0;
            int totalA_Ca = 0;
            int totalA_FrVer = 0;
            int totalA_De = 0;
            int totalA_Plat = 0;
            int totalA_Agua = 0;
            int totalA_Tort = 0;
            int totalA_SinAlteracion = 0;
            int totalA_Alterados = 0;
            int totalArtSMErrCantidadMas = 0;
            int totalArtSMErrCantidadMenos = 0;
            int totalA_Repetidos = 0;

            int totalAM_Ab = 0;
            int totalAM_Ca = 0;
            int totalAM_FrVer = 0;
            int totalAM_De = 0;
            int totalAM_Plat = 0;
            int totalAM_Agua = 0;
            int totalAM_Tort = 0;
            int totalArtMenuErrVU = 0;
            int totalArtMenuErrCantidadMas = 0;
            int totalArtMenuErrCantidadMenos = 0;
            int totalAM_SinAlteracion = 0;
            int totalAM_Adicionales = 0;

            int totalRepetidos = 0;
            int totalExtras = 0;
            bool sinModificaciones = true;
            List<datosArticulos> listaArticulosExtra = new List<datosArticulos>();
            AdministrarMenus adminMenus = new AdministrarMenus();
            //Si es acuerdo 2017 en adelante es true, en otro caso false
            bool usarGramajeDelMenu = adminMenu.puedeEditarGramajes(solicitud.idAcuerdo);
            if (solicitud != null)
            {
                //Si acaso tiene seleccionado un menú, revisar artículos conforme al menú
                if (solicitud.idMenuUtilizado != null)
                {
                    int idMenu = Convert.ToInt32(solicitud.idMenuUtilizado);
                    if (idMenu != 0)
                    {
                        cat_menu menu = ctx.cat_menu.Find(idMenu);
                        if (menu != null)
                        {
                            lblMenuUtilizado.Text = menu.descripcion;
                            totalArticulosMenu = menu.menu_articulos.Count;
                            listaArticulosDelMenu = menu.menu_articulos.ToList();
                            foreach (solicitud_art_detail detalleArticuloEnSolicitud in solicitud.solicitud_art_details)
                            {
                                sinModificaciones = true;
                                //if (detalleArticuloEnSolicitud.cat_licitacion.descripcion.Equals("PAPA"))
                                //{
                                //    string punto = "A";
                                //}
                                solicitud_art_detail artRepetido = listaArticulosEnSolicitudProcesados.Find(ap => ap.id == detalleArticuloEnSolicitud.id);
                                if (artRepetido != null)
                                {
                                    //El registro del artículo pedido en la solicitud ha sido procesado con anteriodidad, por lo que está repetido
                                    totalRepetidos++;
                                    datosArticulos datoRepetido = new datosArticulos
                                    {
                                        idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                        rojo = 0,
                                        verde = 0,
                                        azul = 0,
                                        mensaje = "Artículo repetido",
                                        gramajeEnBruto = 0,
                                        tipoArticulo = datosArticulos.PresenciaArticulo.Repetido
                                    };
                                    listaArticulosRevisados.Add(datoRepetido);
                                    totalA_Repetidos++;
                                }
                                else
                                {
                                    //El registro del artículo pedido en la solicitud no ha sido procesado, por lo que se procederá a verificar TODO lo demás
                                    switch (detalleArticuloEnSolicitud.cat_licitacion.idtipocategoria)
                                    {
                                        case (int)AdminConstantes.TipoCategoria.ID_ABARROTE: totalA_Ab++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_CARNES: totalA_Ca++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_DESECHABLES: totalA_De++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS: totalA_FrVer++; break;
                                        case (int)AdminConstantes.TipoCategoria.PLATILLOS: totalA_Plat++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_AGUA: totalA_Agua++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_TORTILLA: totalA_Tort++; break;
                                    }
                                    menu_articulos detalleArticuloEnMenu = listaArticulosDelMenu.Where(am => am.idArticulo == detalleArticuloEnSolicitud.id_art_lic).FirstOrDefault();
                                    if (detalleArticuloEnMenu != null)
                                    {
                                        switch (detalleArticuloEnMenu.cat_licitacion.idtipocategoria)
                                        {
                                            case (int)AdminConstantes.TipoCategoria.ID_ABARROTE: totalAM_Ab++; break;
                                            case (int)AdminConstantes.TipoCategoria.ID_CARNES: totalAM_Ca++; break;
                                            case (int)AdminConstantes.TipoCategoria.ID_DESECHABLES: totalAM_De++; break;
                                            case (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS: totalAM_FrVer++; break;
                                            case (int)AdminConstantes.TipoCategoria.PLATILLOS: totalAM_Plat++; break;
                                            case (int)AdminConstantes.TipoCategoria.ID_AGUA: totalAM_Agua++; break;
                                            case (int)AdminConstantes.TipoCategoria.ID_TORTILLA: totalAM_Tort++; break;
                                        }
                                        //El artículo de la solicitud ESTÁ presente también en el menú, por lo que se procederá a verificar cantidades y veces a utilizar
                                        if (detalleArticuloEnSolicitud.uv != detalleArticuloEnMenu.uv)
                                        {
                                            datosArticulos datoEquivoco = new datosArticulos
                                            {
                                                idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                rojo = 255,
                                                verde = 160,
                                                azul = 122,
                                                mensaje = "V.U. <b>NO</b> corresponde al del menú '" + menu.descripcion + "':" + (detalleArticuloEnMenu.uv == null ? " S/D" : detalleArticuloEnMenu.uv.ToString()),
                                                gramajeEnBruto = usarGramajeDelMenu ? (detalleArticuloEnMenu.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto) : (detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto),
                                                tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Presente,
                                                error = datosArticulos.TipoError.VU
                                            };
                                            listaArticulosRevisados.Add(datoEquivoco);
                                            totalArtMenuErrVU++;
                                            sinModificaciones = false;
                                        }
                                        //Calcular la cantidad acorde al menú
                                        decimal uv = detalleArticuloEnMenu.uv == null ? 0 : (decimal)detalleArticuloEnMenu.uv == 0 ? 0 : (decimal)detalleArticuloEnMenu.uv;
                                        decimal gramajeEnBruto = usarGramajeDelMenu ? (detalleArticuloEnMenu.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto == 0 ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto) : (detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto);
                                        decimal elementos = cantidadElementos();
                                        decimal cantidadMenu = uv * gramajeEnBruto * elementos;
                                        cantidadMenu = adminMenu.aplicarReduccion(menu, detalleArticuloEnMenu.cat_licitacion, cantidadMenu);
                                        cantidadMenu = AdministrarSolicitud.CantidadRedondeada(cantidadMenu, (int)detalleArticuloEnMenu.cat_licitacion.idunidadmedida, detalleArticuloEnMenu.cat_licitacion.idtipocategoria);
                                        cantidadMenu = Math.Truncate(cantidadMenu * 100) / 100;
                                        //Calcular la cantidad acorde a lo obtenido en el artículo de la solicitud
                                        //uv = detalleArticuloEnSolicitud.uv == null ? 0 : (decimal)detalleArticuloEnSolicitud.uv == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.uv;
                                        //gramajeEnBruto = detalleArticuloEnSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.articuloGramajeEnBruto;
                                        //decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                                        //cantidadSolicitud = adminMenu.aplicarReduccion(solicitud.cat_menu, detalleArticuloEnSolicitud.cat_licitacion, cantidadSolicitud);
                                        //cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleArticuloEnSolicitud.cat_licitacion.idunidadmedida);
                                        decimal cantidadSolicitud = (decimal)detalleArticuloEnSolicitud.cantidad; //No es necesario volver a calcular, ya lo trae
                                        //Comparar si hubo cambios en sus cantidades y de cuánto fue
                                        if (cantidadSolicitud != cantidadMenu)
                                        {
                                            if (cantidadSolicitud > cantidadMenu)
                                            {
                                                //Le subieron a la cantidad (o les hacía más falta por alguna razón justificada [en los comentarios del capturista] o se pasaron de v)
                                                datosArticulos datoEquivoco = new datosArticulos
                                                {
                                                    idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                    rojo = 255,
                                                    verde = 160,
                                                    azul = 122,
                                                    mensaje = "La cantidad solicitada <b>ES MAYOR</b> a la obtenida con el menú: VU (" + uv + ") * Gramaje (" + gramajeEnBruto + ") * Elementos (" + elementos + "): <b>" + cantidadMenu + "</b>",
                                                    gramajeEnBruto = usarGramajeDelMenu ? (detalleArticuloEnMenu.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto) : (detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto),
                                                    tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Presente,
                                                    error = datosArticulos.TipoError.CantidadDeMas
                                                };
                                                listaArticulosRevisados.Add(datoEquivoco);
                                                totalArtMenuErrCantidadMas++;
                                            }
                                            else
                                            {
                                                //Le bajaron a la cantidad (quizá tenían aún en stock)
                                                datosArticulos datoEquivoco = new datosArticulos
                                                {
                                                    idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                    rojo = 255,
                                                    verde = 160,
                                                    azul = 122,
                                                    mensaje = "La cantidad solicitada <b>ES MENOR</b> a la obtenida con el menú: VU (" + uv + ") * Gramaje (" + gramajeEnBruto + ") * Elementos (" + elementos + "): <b>" + cantidadMenu + "</b>",
                                                    gramajeEnBruto = usarGramajeDelMenu ? (detalleArticuloEnMenu.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto) : (detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto),
                                                    tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Presente,
                                                    error = datosArticulos.TipoError.CantidadDeMenos
                                                };
                                                listaArticulosRevisados.Add(datoEquivoco);
                                                totalArtMenuErrCantidadMenos++;
                                            }

                                            sinModificaciones = false;
                                        }
                                        if (sinModificaciones)
                                        {
                                            datosArticulos datoValido = new datosArticulos
                                            {
                                                idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                rojo = 0,
                                                verde = 147,
                                                azul = 73,
                                                mensaje = "V.U. y cantidad resultante <b>son conformes al menú: " + cantidadMenu + "</b>",
                                                gramajeEnBruto = usarGramajeDelMenu ? (detalleArticuloEnMenu.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.gramajeEnBruto) : (detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnMenu.cat_licitacion.gramajeEnBruto),
                                                tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Presente,
                                                error = datosArticulos.TipoError.Correcto
                                            };
                                            listaArticulosRevisados.Add(datoValido);
                                            totalAM_SinAlteracion++;
                                        }
                                        listaArticulosDelMenu.Remove(detalleArticuloEnMenu);

                                    }
                                    else
                                    {
                                        listaArticulosExtra.Add(new datosArticulos
                                        {
                                            idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                            rojo = (int)detalleArticuloEnSolicitud.cat_licitacion.idtipocategoria,
                                            mensaje = detalleArticuloEnSolicitud.cat_licitacion.descripcion
                                        });
                                        totalAM_Adicionales++;
                                        //El artículo NO está en el menú utilizado, por lo que fue agregado de forma externa
                                        decimal uv = detalleArticuloEnSolicitud.uv == null ? 0 : (decimal)detalleArticuloEnSolicitud.uv == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.uv;
                                        decimal gramajeEnBruto = detalleArticuloEnSolicitud.articuloGramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.articuloGramajeEnBruto == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.articuloGramajeEnBruto;
                                        decimal elementos = cantidadElementos();
                                        decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                                        cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleArticuloEnSolicitud.cat_licitacion.idunidadmedida, detalleArticuloEnSolicitud.cat_licitacion.idtipocategoria);
                                        cantidadSolicitud = Math.Truncate(cantidadSolicitud * 100) / 100;
                                        if (detalleArticuloEnSolicitud.cantidad != cantidadSolicitud)
                                        {
                                            if (detalleArticuloEnSolicitud.cantidad > cantidadSolicitud)
                                            {
                                                datosArticulos datoEquivoco = new datosArticulos
                                                {
                                                    idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                    rojo = 255,
                                                    verde = 160,
                                                    azul = 122,
                                                    mensaje = "La cantidad solicitada <b>ES MAYOR</b> a la obtenida en la multiplicación del gramaje * v.u * elementos : (" + (detalleArticuloEnSolicitud.articuloGramajeEnBruto != null ? detalleArticuloEnSolicitud.articuloGramajeEnBruto : 0) + ")" +
                                                " * (" + detalleArticuloEnSolicitud.uv + " ) * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                                    gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                                    tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Agregado,
                                                    error = datosArticulos.TipoError.CantidadDeMas
                                                };
                                                listaArticulosRevisados.Add(datoEquivoco);
                                            }
                                            else
                                            {
                                                datosArticulos datoEquivoco = new datosArticulos
                                                {
                                                    idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                    rojo = 255,
                                                    verde = 160,
                                                    azul = 122,
                                                    mensaje = "La cantidad solicitada <b>ES MENOR</b> a la obtenida en la multiplicación del gramaje * v.u * elementos : (" + (detalleArticuloEnSolicitud.articuloGramajeEnBruto != null ? detalleArticuloEnSolicitud.articuloGramajeEnBruto : 0) + ")" +
                                                " * (" + detalleArticuloEnSolicitud.uv + " ) * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                                    gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                                    tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Agregado,
                                                    error = datosArticulos.TipoError.CantidadDeMenos
                                                };
                                                listaArticulosRevisados.Add(datoEquivoco);
                                            }

                                        }
                                        else
                                        {
                                            datosArticulos datoCorrecto = new datosArticulos
                                            {
                                                idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                                rojo = 255,
                                                verde = 160,
                                                azul = 122,
                                                mensaje = "La cantidad solicitada <b>SÍ</b> corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + (detalleArticuloEnSolicitud.articuloGramajeEnBruto != null ? detalleArticuloEnSolicitud.articuloGramajeEnBruto : 0) + ")" +
                                                " * (" + detalleArticuloEnSolicitud.uv + " ) * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                                gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                                tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Agregado,
                                                error = datosArticulos.TipoError.Correcto
                                            };
                                            listaArticulosRevisados.Add(datoCorrecto);
                                        }
                                    }
                                }
                                listaArticulosEnSolicitudProcesados.Add(detalleArticuloEnSolicitud);
                            }
                            if (listaArticulosDelMenu.Count > 0)
                            {
                                //Quedaron artículos del menú sin comprobar, indicando que fueron quitados a propósito
                                totalExtras = listaArticulosDelMenu.Count;
                                foreach (menu_articulos articuloEliminado in listaArticulosDelMenu)
                                {
                                    switch (articuloEliminado.cat_licitacion.idtipocategoria)
                                    {
                                        case (int)AdminConstantes.TipoCategoria.ID_ABARROTE: totalAM_Ab++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_CARNES: totalAM_Ca++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_DESECHABLES: totalAM_De++; break;
                                        case (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS: totalAM_FrVer++; break;
                                    }
                                    datosArticulos datoEliminado = new datosArticulos
                                    {
                                        idRegistroSolicitudDetalle = articuloEliminado.idMenu_Articulos,
                                        rojo = (int)articuloEliminado.cat_licitacion.idtipocategoria,
                                        verde = 0,
                                        azul = 0,
                                        mensaje = articuloEliminado.cat_licitacion.descripcion,
                                        gramajeEnBruto = 0,
                                        tipoArticulo = datosArticulos.PresenciaArticulo.Menu_Quitado
                                    };
                                    listaArticulosRevisados.Add(datoEliminado);
                                }
                            }
                        }
                    }
                }
                else
                {
                    //No cuenta con un menú, por lo que se procederá a revisar los artículos
                    foreach (solicitud_art_detail detalleArticuloEnSolicitud in solicitud.solicitud_art_details)
                    {
                        solicitud_art_detail artRepetido = listaArticulosEnSolicitudProcesados.Find(ap => ap.id == detalleArticuloEnSolicitud.id);
                        if (artRepetido != null)
                        {
                            //El registro del artículo pedido en la solicitud ha sido procesado con anteriodidad, por lo que está repetido
                            totalRepetidos++;
                            datosArticulos datoRepetido = new datosArticulos
                            {
                                idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                rojo = 0,
                                verde = 0,
                                azul = 0,
                                mensaje = "Artículo repetido",
                                gramajeEnBruto = 0,
                                tipoArticulo = datosArticulos.PresenciaArticulo.Repetido
                            };
                            listaArticulosRevisados.Add(datoRepetido);
                            totalA_Repetidos++;
                        }
                        else
                        {
                            //El registro del artículo pedido en la solicitud no ha sido procesado, por lo que se procederá a verificar TODO lo demás
                            switch (detalleArticuloEnSolicitud.cat_licitacion.idtipocategoria)
                            {
                                case (int)AdminConstantes.TipoCategoria.ID_ABARROTE: totalA_Ab++; break;
                                case (int)AdminConstantes.TipoCategoria.ID_CARNES: totalA_Ca++; break;
                                case (int)AdminConstantes.TipoCategoria.ID_DESECHABLES: totalA_De++; break;
                                case (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS: totalA_FrVer++; break;
                                case (int)AdminConstantes.TipoCategoria.PLATILLOS: totalA_Plat++; break;
                                case (int)AdminConstantes.TipoCategoria.ID_AGUA: totalA_Agua++; break;
                                case (int)AdminConstantes.TipoCategoria.ID_TORTILLA: totalA_Tort++; break;
                            }
                            decimal uv = detalleArticuloEnSolicitud.uv == null ? 0 : (decimal)detalleArticuloEnSolicitud.uv == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.uv;
                            decimal gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == 0 ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto;
                            decimal elementos = cantidadElementos();
                            decimal cantidadSolicitud = uv * gramajeEnBruto * elementos;
                            cantidadSolicitud = AdministrarSolicitud.CantidadRedondeada(cantidadSolicitud, (int)detalleArticuloEnSolicitud.cat_licitacion.idunidadmedida, detalleArticuloEnSolicitud.cat_licitacion.idtipocategoria);
                            cantidadSolicitud = Math.Truncate(cantidadSolicitud * 100) / 100;
                            if (detalleArticuloEnSolicitud.cantidad != cantidadSolicitud)
                            {
                                if (detalleArticuloEnSolicitud.cantidad > cantidadSolicitud)
                                {
                                    datosArticulos datoEquivoco = new datosArticulos
                                    {
                                        idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                        rojo = 255,
                                        verde = 160,
                                        azul = 122,
                                        //La cantidad solicitada <b>ES MENOR</b> a la obtenida en la multiplicación del gramaje * v.u * elementos
                                        mensaje = "La cantidad solicitada <b>ES MAYOR</b> a la obtenida en la multiplicación del gramaje * v.u * elementos : (" + detalleArticuloEnSolicitud.articuloGramajeEnBruto + ")" +
                                    " * (" + detalleArticuloEnSolicitud.uv + " ) * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                        gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                        tipoArticulo = datosArticulos.PresenciaArticulo.SolicitudSinMenu,
                                        error = datosArticulos.TipoError.CantidadDeMas
                                    };
                                    listaArticulosRevisados.Add(datoEquivoco);
                                    totalArtSMErrCantidadMas++;
                                }
                                else
                                {
                                    datosArticulos datoEquivoco = new datosArticulos
                                    {
                                        idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                        rojo = 255,
                                        verde = 160,
                                        azul = 122,
                                        mensaje = "La cantidad solicitada <b>ES MENOR</b> a la obtenida en la multiplicación del gramaje * v.u * elementos : (" + detalleArticuloEnSolicitud.articuloGramajeEnBruto + ")" +
                                    " * (" + detalleArticuloEnSolicitud.uv + " ) * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                        gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                        tipoArticulo = datosArticulos.PresenciaArticulo.SolicitudSinMenu,
                                        error = datosArticulos.TipoError.CantidadDeMenos
                                    };
                                    listaArticulosRevisados.Add(datoEquivoco);
                                    totalArtSMErrCantidadMenos++;
                                }

                                //totalA_Alterados++;
                            }
                            else
                            {
                                datosArticulos datoCorrecto = new datosArticulos
                                {
                                    idRegistroSolicitudDetalle = detalleArticuloEnSolicitud.id,
                                    rojo = 255,
                                    verde = 160,
                                    azul = 122,
                                    mensaje = "La cantidad solicitada <b>SÍ</b> corresponde de acuerdo a la multiplicación del gramaje * v.u * elementos : (" + detalleArticuloEnSolicitud.articuloGramajeEnBruto + ")" +
                                    " * (" + detalleArticuloEnSolicitud.uv + ") * (" + elementos + ") = <b>" + cantidadSolicitud + "</b>",
                                    gramajeEnBruto = detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto == null ? 0 : (decimal)detalleArticuloEnSolicitud.cat_licitacion.gramajeEnBruto,
                                    tipoArticulo = datosArticulos.PresenciaArticulo.SolicitudSinMenu,
                                    error = datosArticulos.TipoError.Correcto
                                };
                                listaArticulosRevisados.Add(datoCorrecto);
                                totalA_SinAlteracion++;
                            }
                        }
                    }
                }
            }

            //Lenado de datos
            if (totalArticulosMenu < 0)
            {
                //No se usó menú
                lblTotalArt_SM.Text = totalArticulos.ToString();
                lblTotalArt_Abarrotes_SM.Text = totalA_Ab.ToString();
                lblTotalArt_Carnes_SM.Text = totalA_Ca.ToString();
                lblTotalArt_Frutas_SM.Text = totalA_FrVer.ToString();
                lblTotalArt_Desech_SM.Text = totalA_De.ToString();
                string textOtros = "";
                if (totalA_Plat > 0)
                    textOtros += $"Plat({totalA_Plat})|";
                if (totalA_Agua > 0)
                    textOtros += $"Agua({totalA_Agua})|";
                if (totalA_Tort > 0)
                    textOtros += $"Tort({totalA_Tort})|";
                lblTotalArt_Otros_SM.Text = string.IsNullOrEmpty(textOtros) ? $"S/D" : textOtros;
                lblArtSinAlteracion_SM.Text = totalA_SinAlteracion.ToString();
                lblArtAlterados_SM.Text = (totalArtSMErrCantidadMenos + totalArtSMErrCantidadMas).ToString();
                lblArtAltCantidadesDeMas_SM.Text = totalArtSMErrCantidadMas.ToString();
                lblArtAltCantidadesDeMenos_SM.Text = totalArtSMErrCantidadMenos.ToString();
                lblArtRepetidos_SM.Text = totalA_Repetidos.ToString();
            }
            else
            {
                //Se usó menú
                //-Totales de la solicitud
                lblTotalArt.Text = totalArticulos.ToString();
                lblTotalArt_Abarrotes.Text = totalA_Ab.ToString();
                lblTotalArt_Carnes.Text = totalA_Ca.ToString();
                lblTotalArt_FV.Text = totalA_FrVer.ToString();
                lblTotalArt_Desech.Text = totalA_De.ToString();
                string textOtroMen = "";
                if (totalA_Plat > 0)
                    textOtroMen += $"Plat({totalA_Plat})|";
                if (totalA_Agua > 0)
                    textOtroMen += $"Agua({totalA_Agua})|";
                if (totalA_Tort > 0)
                    textOtroMen += $"Tort({totalA_Tort})|";
                lblTotalArt_Otros.Text = string.IsNullOrEmpty(textOtroMen) ? $"S/D" : textOtroMen;
                //-Totales del menú
                lblTotalArtMenu.Text = totalArticulosMenu.ToString();
                lblTotalArtMenu_Abarrotes.Text = totalAM_Ab.ToString();
                lblTotalArtMenu_Carnes.Text = totalAM_Ca.ToString();
                lblTotalArtMenu_FV.Text = totalAM_FrVer.ToString();
                lblTotalArtMenu_Desech.Text = totalAM_De.ToString();
                //-Análisis de artículos
                lblArtSinAlteracion.Text = totalAM_SinAlteracion.ToString();
                lblArtAlterados.Text = (totalArtMenuErrVU + totalArtMenuErrCantidadMas + totalArtMenuErrCantidadMenos).ToString();
                lblArtAltVU.Text = totalArtMenuErrVU.ToString();
                lblArtAltCantidadesDeMas.Text = totalArtMenuErrCantidadMas.ToString();
                lblArtAltCantidadesDeMenos.Text = totalArtMenuErrCantidadMenos.ToString();
                lblArtAdicionales.Text = totalAM_Adicionales.ToString();
                lblArtRepetidos.Text = totalA_Repetidos.ToString();
                //-Artículos eliminados
                int idCategoria = 0;
                ULlistaArticulosAdicionales.Controls.Clear();
                foreach (datosArticulos artExtra in listaArticulosExtra.OrderBy(a => a.rojo).ThenBy(a => a.mensaje).ToList())
                {
                    if (artExtra.rojo != idCategoria)
                    {
                        idCategoria = artExtra.rojo;
                        ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 10px;background-color: #005E8A;color: white;'>" + categorias[idCategoria] + "</li>"));
                    }
                    ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 10px;'>" + artExtra.mensaje + "</li>"));
                }
                if (listaArticulosExtra.ToList().Count <= 0)
                {
                    ULlistaArticulosAdicionales.Controls.Add(new LiteralControl("<li style='font-size: 12px;'>" + "No se ingresaron artículos fuera del menú" + "</li>"));
                }
                Session["listaArticulosExtra"] = listaArticulosExtra.OrderBy(a => a.rojo).ThenBy(a => a.mensaje).ToList();
                idCategoria = 0;
                ULlistaArticulosEliminados.Controls.Clear();
                foreach (datosArticulos artEliminado in listaArticulosRevisados.Where(la => la.tipoArticulo == datosArticulos.PresenciaArticulo.Menu_Quitado).OrderBy(la => la.rojo).ThenBy(la => la.mensaje).ToList())
                {
                    if (artEliminado.rojo != idCategoria)
                    {
                        //Fue un "salto" de categoría, por lo que hay que mostrarlo
                        idCategoria = artEliminado.rojo;
                        ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 10px;background-color: #005E8A;color: white;'>" + categorias[idCategoria] + "</li>"));
                    }
                    ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 10px;'>" + artEliminado.mensaje + "</li>"));
                }
                if (listaArticulosRevisados.Where(la => la.tipoArticulo == datosArticulos.PresenciaArticulo.Menu_Quitado).ToList().Count <= 0)
                {
                    ULlistaArticulosEliminados.Controls.Add(new LiteralControl("<li style='font-size: 12px;'>" + "No se ingresaron artículos fuera del menú" + "</li>"));
                }
                Session["listaArticulosEliminados"] = listaArticulosRevisados.Where(la => la.tipoArticulo == datosArticulos.PresenciaArticulo.Menu_Quitado).OrderBy(la => la.rojo).ThenBy(la => la.mensaje).ToList();
            }
            Session["listaDeArticulosRevisados"] = listaArticulosRevisados;
            GVArticulos.DataBind();
        }
        protected void imgbtn_RevisarSolicitud_Click(object sender, ImageClickEventArgs e)
        {
            solicitudRevision();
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
                //lblMsjObservRev.Text = "Observaciones guardadas exitosamente";
                btnGuardarObservRev.Enabled = false;
            }
            catch (Exception exc)
            {
                lblMsjObservRev.Text = "Error:" + exc.Message;
                btnGuardarObservRev.Enabled = false;
            }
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
        protected void btnSonido_Click(object sender, EventArgs e)
        {
            //Response.Write(@"<script type='text/javascript'>EvalSound('audio1');</script>");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "reproducirSonido", "EvalSound('audio1')", true);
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
            pnlControlesRevision.Width = 530;
            pnlControlesRevision.Height = 105;
        }
        protected void chbxArtSinAlteracion_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtAlterados_CheckedChanged(object sender, EventArgs e)
        {
            chbxArtAltVU.Checked = chbxArtAlterados.Checked;
            chbxArtAltCantidadesDeMas.Checked = chbxArtAlterados.Checked;
            chbxArtAltCantidadesDeMenos.Checked = chbxArtAlterados.Checked;
        }

        protected void chbxArtAltVU_CheckedChanged(object sender, EventArgs e)
        {
            if (chbxArtAltVU.Checked)
            {
                chbxArtAlterados.Checked = true;
            }
            else
            {
                if (chbxArtAltCantidadesDeMas.Checked == false && chbxArtAltCantidadesDeMenos.Checked == false)
                {
                    chbxArtAlterados.Checked = false;
                }
            }
        }

        protected void chbxArtAltCantidades_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtAdicionales_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtRepetidos_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void btnMinVisualCantidades_Click(object sender, ImageClickEventArgs e)
        {
            divTitulo.Visible = false;
            tablaVisualizarCantidades_Menu.Visible = false;
            tablaVisualizarCantidades_SinMenu.Visible = false;
            btnMinVisualCantidades.Visible = false;
            btnMaxVisualCantidades.Visible = true;
            pnl_VisualizarCantidades.Height = 25;
            pnl_VisualizarCantidades.Width = 50;
        }

        protected void btnMaxVisualCantidades_Click(object sender, ImageClickEventArgs e)
        {
            divTitulo.Visible = true;
            bool tieneMenu = Session["idMenu"] != null;
            tablaVisualizarCantidades_Menu.Visible = tieneMenu;
            tablaVisualizarCantidades_SinMenu.Visible = !tieneMenu;
            btnMinVisualCantidades.Visible = true;
            btnMaxVisualCantidades.Visible = false;
            pnl_VisualizarCantidades.Height = 440;
            pnl_VisualizarCantidades.Width = 350;
        }


        protected void chbxArtSinAlteracion_SM_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtAlterados_SM_CheckedChanged(object sender, EventArgs e)
        {
            chbxArtAltCantMas_SM.Checked = chbxArtAlterados_SM.Checked;
            chbxArtAltCantMenos_SM.Checked = chbxArtAlterados_SM.Checked;
        }

        protected void chbxArtAltVU_SM_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtAltCantidades_SM_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtRepetidos_SM_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void chbxArtAltCantidadesDeMas_CheckedChanged(object sender, EventArgs e)
        {
            if (chbxArtAltCantidadesDeMas.Checked)
            {
                chbxArtAlterados.Checked = true;
            }
            else
            {
                if (chbxArtAltVU.Checked == false && chbxArtAltCantidadesDeMenos.Checked == false)
                {
                    chbxArtAlterados.Checked = false;
                }
            }
        }

        protected void chbxArtAltCantidadesDeMenos_CheckedChanged(object sender, EventArgs e)
        {
            if (chbxArtAltCantidadesDeMenos.Checked)
            {
                chbxArtAlterados.Checked = true;
            }
            else
            {
                if (chbxArtAltVU.Checked == false && chbxArtAltCantidadesDeMas.Checked == false)
                {
                    chbxArtAlterados.Checked = false;
                }
            }
        }


        protected void chbxArtAltCantMas_SM_CheckedChanged(object sender, EventArgs e)
        {
            if (chbxArtAltCantMas_SM.Checked)
            {
                chbxArtAlterados_SM.Checked = true;
            }
            else
            {
                if (chbxArtAltCantMenos_SM.Checked == false)
                    chbxArtAlterados_SM.Checked = false;
            }
        }

        protected void chbxArtAltCantMenos_SM_CheckedChanged(object sender, EventArgs e)
        {
            if (chbxArtAltCantMenos_SM.Checked)
            {
                chbxArtAlterados_SM.Checked = true;
            }
            else
            {
                if (chbxArtAltCantMas_SM.Checked == false)
                    chbxArtAlterados_SM.Checked = false;
            }
        }
    }
}