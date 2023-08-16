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
    public partial class OfServSolicitud : System.Web.UI.Page
    {
        public enum TipoSolicitud { Solicitud_Normal = 1, Complemento_Incompleta = 2, Complemento_Operativo = 3, Complemento_Evento = 4, Reposicion = 5, Complemento = 19 }
        public static int numColEditElim = 8;
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;

        private AdministrarMenus adminMenu = new AdministrarMenus();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
        }
        protected void inicializarDefault()
        {
            pnl_ObservacionesRevision.Visible = true;
            pnl_ObservacionesAlimentos.Visible = true;
            if (Session["idSolicitud"] != null)
            {
                Session["idSolicitudAValidar"] = Session["idSolicitud"];
                Session["idSolicitud"] = null;
                solicitudRevisar();
            }
            else
            {
                Response.Redirect("~/OfServiciosAlimentacion/OfServBandejaSolicitudes.aspx");
            }
        }
        protected void solicitudRevisar()
        {

            int idSolicitudAValidar = (int)Session["idSolicitudAValidar"];
            solicitudLlenar(idSolicitudAValidar, "REVISIÓN DE LA SOLICITUD");
            GVArticulos.Columns[numColEditElim].Visible = false;
            //fvAgregarArticulo.FindControl("imbtn_Agregar").Visible = false;
        }
        protected void solicitudLlenar(int idSolicitud, string mensaje)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
            int idDelegacion = solicitud.delegacion != null ? (int)solicitud.delegacion : 0;
            delegaciones delegacion = ctx.delegaciones.Where(x => x.iddelegacion == idDelegacion).FirstOrDefault();
            Session["idAcuerdoSol"] = solicitud.idAcuerdo != null ? solicitud.idAcuerdo : AdministrarAcuerdos.GetIdAcuerdoActual();
            /********************************************************************************************************************************************/
            #region Sección - Datos Principales
            txtMensaje.Text = mensaje;
            txtTipoDestino.Text = delegacion.tipo_delegacion.tipo;
            txtDestino.Text = delegacion.delegacion;
            txtFolio.Text = solicitud.folio;
            txtFecha.Text = solicitud.fechaCreacion == null ? DateTime.Now.ToString() : solicitud.fechaCreacion.ToString();
            txtNoElementos.Text = (solicitud.no_elementos != null ? (int)solicitud.no_elementos : delegacion.elementos != null ? (int)delegacion.elementos : 0).ToString();
            txtComplementoElem.Text = (solicitud.elementos_comp != null ? (int)solicitud.elementos_comp : 0).ToString();
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Agregar Artículos
            if (solicitud.idMenuUtilizado != null)
            {
                txtMenu.Text = solicitud.cat_menu.descripcion;
                if ((bool)solicitud.cat_menu.puedeReducirse)
                {
                    txtMenu.Text += " (Reducción del " + String.Format("{0:0.##}", (solicitud.cat_menu.porcentajeReduccion * 100)) + "%)";
                    Session["idMenuSeleccionado"] = solicitud.idMenuUtilizado;
                    Session["puedeReducirseElMenu"] = (bool)solicitud.cat_menu.puedeReducirse;
                    Session["porcentajeReduccionElMenu"] = (decimal)solicitud.cat_menu.porcentajeReduccion;
                }
            }
            else
            {
                txtMenu.Text = "-SIN MENÚ-";
            }
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Datos Complementarios
            txtBoxJustificacionPedido.Text = solicitud.observaciones;
            txtDiaInicio.Text = solicitud.fechaInicioPeriodo != null ? solicitud.fechaInicioPeriodo.Value.ToShortDateString() : "";
            txtDiaFin.Text = solicitud.fechaFinPeriodo != null ? solicitud.fechaFinPeriodo.Value.ToShortDateString() : "";
            txtDiaSurtir.Text = solicitud.dia_surtir != null ? solicitud.dia_surtir.Value.ToShortDateString() : "";
            txtDomicilio.Text = string.IsNullOrEmpty(solicitud.domicilio_surtir) ? delegacion.direccion : solicitud.domicilio_surtir;
            #endregion
            /********************************************************************************************************************************************/
            #region Sección - Firmas
            //------...ok, ya va el 5° cambio....-----Iluso, ya va el 4° cambio....*Terceros (y espero que últimos) cambios a la sección de firmas*/
            // Se requiere anexar el Vo.Bo.
            // Que siempre sean visibles los campos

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
            txtDI_RevisadoInterno.Text = !String.IsNullOrEmpty(solicitud.revisoDalimentos) ? solicitud.revisoDalimentos.ToUpper():"";
            lblDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Visible = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos);
            txtDI_RevisadoAbastecimientos.Text = !String.IsNullOrEmpty(solicitud.revisoDabastecimientos) ? solicitud.revisoDabastecimientos.ToUpper():"";
            lblDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Visible = !String.IsNullOrEmpty(solicitud.revisoDalmacen);
            txtDI_RevisadoAlmacen.Text = !String.IsNullOrEmpty(solicitud.revisoDalmacen) ?solicitud.revisoDalmacen.ToUpper():"";
            #endregion
            /********************************************************************************************************************************************/
            #region Sección Flotante - Revisión de Solicitud
            if (!string.IsNullOrEmpty(solicitud.observacionesCapturista))
            {
                txtObservAlim.Text = solicitud.observacionesCapturista;
            }
            else
            {
                txtObservAlim.Text = "";
            }
            if (!string.IsNullOrEmpty(solicitud.observacionesAbastecimientos))
            {
                txtObservRev.Text = solicitud.observacionesAbastecimientos;
            }
            else
            {
                txtObservRev.Text = "";
            }
            if (!string.IsNullOrEmpty(solicitud.observacionesAlmacen))
            {
                txtObservAlmacen.Text = solicitud.observacionesAlmacen;
            }
            else
            {
                txtObservAlmacen.Text = "";
            }
            pnl_ObservacionesAlimentos.Visible = true;
            pnl_ObservacionesRevision.Visible = true;
            pnl_ObservacionesAlmacen.Visible = true;
            imgBtn_Maximizar.Visible = false;
            imgBtn_Minimizar.Visible = true;
            #endregion
            /********************************************************************************************************************************************/

            hfId.Value = solicitud.id.ToString();
            
            //fvAgregarArticulo.DataBind();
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
        //    }
        //}

        protected void fvAgregarArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            Session["idArticuloRepetido"] = null;
            GVArticulos.DataBind();
            if (Session["idProveedorSeleccionado"] != null)
            {
                int idProveedor = (int)Session["idProveedorSeleccionado"];
            }
            hidArtf.Value = "";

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
                if (listaSolProvOrdenada != null && listaSolProvOrdenada.Count > 0)
                {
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
            }
            catch (Exception excep) { }

        }
        protected void GVArticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            if (e.CommandName == "EliminarFila")
            {
                int idSolicitud = Convert.ToInt32(Session["idSolicitudAValidar"]);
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
                }
                //if (GVArticulos.Rows.Count == 0 & GVArticulos.PageIndex != 0)
                //{
                //    GVArticulos.PageIndex--;
                //}
                GVArticulos.DataBind();
                //_rowIndex--;
                verificarRelSolProv(idSolicitud);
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
                }
            }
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
        //protected void txtVU_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        cantidadTotalMostrar();
        //    }
        //    catch (Exception ex) { ex.GetBaseException(); }
        //}
        //protected void cantidadTotalMostrar()
        //{

        //    HiddenField hfidArtSelecc = hidArtf;//fvAgregarArticulo.Row.FindControl("hidArtf") as HiddenField;
        //    int idArt = 0;
        //    if (int.TryParse(hfidArtSelecc.Value, out idArt))
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        cat_licitacion articulo = ctx.cat_licitacion.Find(idArt);
        //        decimal cantidad = cantidadTotalObtener(articulo.medida.id);
        //        if (Session["idMenuSeleccionado"] != null)
        //        {
        //            //cantidad = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo, cantidad);
        //            decimal porcentajeReduccionElMenu = 0;
        //            decimal.TryParse(Session["porcentajeReduccionElMenu"].ToString(), out porcentajeReduccionElMenu);
        //            cantidad = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], porcentajeReduccionElMenu, articulo, cantidad);
        //        }
        //        cantidad = AdministrarSolicitud.CantidadRedondeada(cantidad, articulo.medida.id, articulo.idtipocategoria);
        //        TextBox txtCantidades = (TextBox)fvAgregarArticulo.FindControl("txtCantAPedir");
        //        txtCantidades.Text = cantidad.ToString();
        //    }
        //}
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
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            int idTipoSolicitud = (int)ctx.solicitud_articulos.Find(idSolicitud).tipo_pedido;
            switch (idTipoSolicitud)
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
        //protected decimal cantidadTotalObtener(int unidadMedida)
        //{
        //    decimal resultado = 0;
        //    int totalNoElementos;
        //    decimal gramaje;
        //    decimal vu;
        //    //CONSEGUIR NÚMERO TOTAL DE ELEMENTOS
        //    totalNoElementos = cantidadElementos();
        //    //CONSEGUIR EL VALOR DE GRAMAJE
        //    gramaje = 1;
        //    TextBox lblGram = fvAgregarArticulo.FindControl("txt_GramajeArticulo") as TextBox;
        //    if (!String.IsNullOrEmpty(lblGram.Text) && decimal.TryParse(lblGram.Text, out gramaje))
        //    {
        //        gramaje = decimal.Parse(lblGram.Text);
        //    }
        //    else
        //    {
        //        //gramaje = 1;
        //        gramaje = 0;
        //    }
        //    //CONSEGUIR EL VALOR DE VECES A USAR
        //    vu = 1;
        //    TextBox txtVU = (TextBox)fvAgregarArticulo.Row.FindControl("txtVU");
        //    if (!txtVU.Text.Equals(""))
        //        vu = Convert.ToDecimal(txtVU.Text);
        //    else
        //        //vu = 1;
        //        vu = 0;
        //    resultado = totalNoElementos * gramaje * vu;
        //    //POLÍTICA DE REDONDEO
        //    //resultado = AdministrarSolicitud.CantidadRedondeada(resultado, unidadMedida);
        //    return resultado;
        //}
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

        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.UpdateRow(GVArticulos.EditIndex, false);
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = true;
            //fvAgregarArticulo.FindControl("imbtn_Agregar").Visible = true;
        }

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = true;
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
                            resultado = adminMenu.aplicarReduccion((bool)Session["puedeReducirseElMenu"], (decimal)Session["porcentajeReduccionElMenu"], articulo.cat_licitacion, resultado);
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

            //Que no puedan poner más de la cantidad
            //decimal cantidadAnterior = Convert.ToDecimal(e.OldValues["cantidad"]);
            //decimal cantidadNuevo = Convert.ToDecimal(e.NewValues["cantidad"]);
            //if (cantidadNuevo > cantidadAnterior)
            //{
            //    e.NewValues["cantidad"] = cantidadAnterior;
            //}
            int idArticuloEditado = (int)e.Keys["id"];
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_art_detail art = ctx.solicitud_art_details.Find(idArticuloEditado);
            decimal cantidadAnterior = Convert.ToDecimal(e.OldValues["cantidad"]);
            decimal cantidadNuevo = Convert.ToDecimal(e.NewValues["cantidad"]);
            //if (((int)art.cat_licitacion.idtipocategoria == (int)Reportes.ReporteSolicitud.Categorias.ID_CARNES) || ((int)art.cat_licitacion.idtipocategoria == (int)Reportes.ReporteSolicitud.Categorias.ID_DESECHABLES))
            //{
            //Ahora todo artíuclo no debe ser mayor en cantidad (07/04/16 - Solicitado por Abastecimientos)
                if (cantidadNuevo > cantidadAnterior)
                {
                    e.NewValues["cantidad"] = cantidadAnterior;
                }
            //}
        }
        protected void fvAgregarArticulo_DataBound(object sender, EventArgs e)
        {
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

        protected void imgBtn_CancelarObservRev_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = false;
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
        protected void imgbtn_CancelarObservAlim_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlimentos.Visible = false;
        }


        protected void btnSonido_Click(object sender, EventArgs e)
        {
            //Response.Write(@"<script type='text/javascript'>EvalSound('audio1');</script>");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "reproducirSonido", "EvalSound('audio1')", true);
        }

        protected void btnGuardarObservAlmacen_Click(object sender, EventArgs e)
        {
            try
            {
                int idSolicitud = Convert.ToInt32(hfId.Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                solicitud.observacionesAlmacen = txtObservAlmacen.Text;
                solicitud.revisoDalmacen = User.Identity.Name;
                ctx.SaveChanges();
            }
            catch (Exception exc)
            {
                lblMsjObservAlmacen.Text = "Error:" + exc.Message;
            }
        }

        protected void imgbtn_CerrarVentanaObservAlmacen_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlmacen.Visible = false;
        }


        protected void btn_FinalizarRevision_Click(object sender, EventArgs e)
        {
            int idSolicitud = Convert.ToInt32(hfId.Value);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
            {
                solicitud.status = (int)AdministrarEstatus.Estatus.Revisada_Por_Almacen;
                solicitud.revisoDalmacen = User.Identity.Name;
                ctx.SaveChanges();
                Response.Redirect("~/OfServiciosAlimentacion/OfServBandejaSolicitudes.aspx");
            }
        }

        protected void btn_SalirDeLaRevision_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/OfServiciosAlimentacion/OfServBandejaSolicitudes.aspx");
        }

        protected void btn_ConfirmarEdicion_Click(object sender, EventArgs e)
        {
            GVArticulos.Columns[numColEditElim].Visible = true;
            //fvAgregarArticulo.FindControl("imbtn_Agregar").Visible = true;
            btn_editarArticulos.Visible = false;
            mpe_ConfirmaEdicion.Hide();
        }

        protected void btn_CancelarEdicion_Click(object sender, EventArgs e)
        {
            GVArticulos.Columns[numColEditElim].Visible = false;
            //fvAgregarArticulo.FindControl("imbtn_Agregar").Visible = false;
            mpe_ConfirmaEdicion.Hide();
        }

        protected void btn_editarArticulos_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaEdicion.Show();
        }

        protected void imgbtn_MostrarObservAlmacen_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlmacen.Visible = !pnl_ObservacionesAlmacen.Visible;
        }

        protected void imgbtn_MostrarObservAbastecimientos_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesRevision.Visible = !pnl_ObservacionesRevision.Visible;
        }

        protected void imgbtn_MostrarObservCapturista_Click(object sender, ImageClickEventArgs e)
        {
            pnl_ObservacionesAlimentos.Visible = !pnl_ObservacionesAlimentos.Visible;
        }

        protected void GVArticulos_PageIndexChanged(object sender, EventArgs e)
        {
            GVArticulos.DataBind();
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
    }

}