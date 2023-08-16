using DLLalimentos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAlmacen
{
    public partial class Remision : System.Web.UI.Page
    {
        int numColCrearRemision = 3;
        int numColControlesGVRemisiones = 4;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idSolicitudRemision"] != null)
                {
                    Session["idSolARemisionar"] = Session["idSolicitudRemision"];
                    Session["idSolicitudRemision"] = null;
                    Session["idRemisionSeleccionada"] = null;
                    Session["ListaDeRemisiones"] = null;
                    Session["CambiosGuardados"] = true;
                    Session["EsVisualizacion"] = null;
                    remisionLlenarDefault();
                }
                else
                {
                    Response.Redirect("~/OfAlmacen/BandejaRemisiones.aspx");
                }
            }
        }
        //SE ACTUALIZARÁ POR CAMBIOS AL MODELO (QUIZÁ POR MEJORA)
        //public class DatosRemisiones
        //{
        //    public int id { get; set; }
        //    public int idProveedor { get; set; }
        //    public string NombreProveedor { get; set; }
        //    public string NombreCategorias { get; set; }
        //    public List<int> listaIdCategorias {get;set;}
        //    public bool Remisionado { get; set; }
        //    public int? idRemision { get; set; }

        //    public DatosRemisiones() { }
        //    public DatosRemisiones(int id, int idProveedor, string NombreProveedor, string NombreCategorias, bool Remisionado, int idRemision)
        //    {
        //        this.id = id;
        //        this.idProveedor = idProveedor;
        //        this.NombreProveedor = NombreProveedor;
        //        this.NombreCategorias = NombreCategorias;
        //        this.Remisionado = Remisionado;
        //        this.idRemision = idRemision;
        //        listaIdCategorias = new List<int>();
        //    }
        //    public void addIdCategoria(int id)
        //    {
        //        listaIdCategorias.Add(id);
        //    }
        //    public void copiarListaIdCategoria(List<int> listaIdNueva)
        //    {
        //        listaIdCategorias = new List<int>();
        //        foreach (int id in listaIdNueva)
        //        {
        //            listaIdCategorias.Add(id);
        //        }
        //        this.listaIdCategorias = listaIdCategorias;
        //    }
        //}
        public class DatoRemision
        {
            public int id { get; set; }
            public int? idProveedor { get; set; }
            public string NombreProveedor { get; set; }
            public string RazonSocial { get; set; }
            public bool? Remisionado { get; set; }
            public int? idRemision { get; set; }
            public bool? Finalizado { get; set; }
            public bool? RelacionadoDAntemano { get; set; }
            public DatoRemision() { }
            public DatoRemision(int id, int idProveedor, string NombreProveedor, string RazonSocial, bool Remisionado, int idRemision, bool terminado, bool relAntemano)
            {
                this.id = id;
                this.idProveedor = idProveedor;
                this.NombreProveedor = NombreProveedor;
                this.Remisionado = Remisionado;
                this.idRemision = idRemision;
                this.Finalizado = terminado;
                this.RelacionadoDAntemano = relAntemano;
            }
        }
        private void remisionLlenarDefault()
        {
            int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarEstatus addorEstatus = new AdministrarEstatus();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            //if (solicitud != null && (addorEstatus.PuedeRemisionarse((int)solicitud.status)))
            if (solicitud != null)
            {
                /*CAMPOS - DETALLES SOLICITUD*************************************************************************************************************/
                txtDestino.Text = solicitud.delegaciones.delegacion;
                txtFolioSolicitud.Text = solicitud.folio;
                txtNumPersonas.Text = (solicitud.no_elementos + solicitud.elementos_comp) + " = " + solicitud.no_elementos + " + " + solicitud.elementos_comp;
                txtPeriodo.Text = solicitud.periodo_consumo;
                txtDiaSurtir.Text = solicitud.dia_surtir != null ? solicitud.dia_surtir.Value.Date.ToString("dd/MM/yyyy") : "";
                txtObservSolicitud.Text = solicitud.observaciones;
                /*CAMPOS - LISTA DE REMISIONES*************************************************************************************************************/
                //Con los nuevos cambios, quizá sea más fácil de lo que era:
                //PARTIENDO DE LA IDEA DE QUE HAY UNA SOLA REMISIÓN POR PROVEEDOR

                //1.- Buscar todos los posibles proveedores.
                List<DatoRemision> ListaRemisionesEnLaTabla = new List<DatoRemision>();
                bool relacionadoDeAntemano = false;
                if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
                {
                    var listaProveedoresSolicitud = solicitud.solicitud_proveedores.ToList();
                    foreach (solicitud_proveedores relSolProvActual in listaProveedoresSolicitud)
                    {
                        //Crear registros de remisión
                        DatoRemision datoRem = new DatoRemision();
                        datoRem.id = relSolProvActual.id;
                        datoRem.idProveedor = relSolProvActual.idProveedor;
                        datoRem.NombreProveedor = relSolProvActual.cat_proveedores.nombre;
                        datoRem.RazonSocial = relSolProvActual.cat_proveedores.razonSocial;
                        datoRem.idRemision = relSolProvActual.idRemision;
                        datoRem.Remisionado = relSolProvActual.idRemision != null;
                        datoRem.Finalizado = relSolProvActual.finalizado;
                        datoRem.RelacionadoDAntemano = relSolProvActual.relacionadoDAntemano;
                        ListaRemisionesEnLaTabla.Add(datoRem);
                        relacionadoDeAntemano = relSolProvActual.relacionadoDAntemano == null ? false : (bool)relSolProvActual.relacionadoDAntemano;
                    }
                }
                //Buscar si aún quedan artículos que no han sido remisionados (Que no tengan relación con algún artículo de la remisión y ni siquiera marcado como no entregado)
                var listaArticulosSinRemisionar = from listax in ctx.solicitud_art_details
                                                  where (listax.id_solicitud == solicitud.id &&
                                                         !listax.checkRequisicion.HasValue)
                                                  select listax;
                if (listaArticulosSinRemisionar != null && listaArticulosSinRemisionar.ToList().Count > 0 && !relacionadoDeAntemano)
                {
                    //Aún existen artículos sin remisionar de esa solicitud, por lo que se debe tener un apartado para agregar una nueva remisión
                    DatoRemision datoRemision = new DatoRemision();
                    datoRemision.id = -1;
                    datoRemision.idProveedor = null;
                    datoRemision.NombreProveedor = "-> CREAR NUEVA REMISIÓN <-";
                    datoRemision.Remisionado = false;
                    datoRemision.idRemision = null;
                    datoRemision.Finalizado = null;
                    datoRemision.RelacionadoDAntemano = null;
                    ListaRemisionesEnLaTabla.Add(datoRemision);
                }
                gvRemisiones.DataSource = ListaRemisionesEnLaTabla;
                gvRemisiones.DataBind();
                Session["ListaDeRemisiones"] = ListaRemisionesEnLaTabla;
                /*CAMPOS - DETALLES REMISIÓN*************************************************************************************************************/
                fieldSet_DetallesRemision.Visible = false;
                btnGuardar.Enabled = false;
                btnGuardar.Visible = false;
                btnGuardarYFinalizar.Enabled = false;
                btnGuardarYFinalizar.Visible = false;
                #region Anterior Esquema
                //Con la anterior complicación....queda como histórico de lo que puede convertirse algo mas o menos simple con cambios y loqueras de los usuarios
                //    //Buscar si ya existen proveedores relacionados
                //    List<DatosRemisiones> ListaRemisionesEnLaTabla = new List<DatosRemisiones>();
                //    if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
                //    {
                //        //Ordernar la hipotética lista, primero por proveedor y luego por remisión
                //        var listaSolicitudActualProvCatsRem = solicitud.solicitud_proveedores.OrderBy(sp => sp.idProveedor).OrderBy(sp=>sp.idRemision).ToList();
                //        foreach (solicitud_proveedores relSolProveedores in listaSolicitudActualProvCatsRem)
                //        {
                //            //Buscar si de antemano ya existe en la lista de remisiones un idDeProveedor
                //            List<DatosRemisiones> ListaDatoRemisionABuscar = ListaRemisionesEnLaTabla.Where(lr => lr.idProveedor == relSolProveedores.idProveedor).ToList();
                //            if (ListaDatoRemisionABuscar == null)
                //            {
                //                //Crear una nueva estructura para visualizar la remisión y el proveedor
                //                DatosRemisiones datoRemision = new DatosRemisiones();
                //                datoRemision.idProveedor = relSolProveedores.cat_proveedores.id;
                //                datoRemision.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                datoRemision.NombreCategorias += "" + relSolProveedores.tipo_cat.tipocategoria;
                //                datoRemision.addIdCategoria((int)relSolProveedores.idCategoriaArticulo);
                //                datoRemision.Remisionado = relSolProveedores.idRemision != null;
                //                datoRemision.idRemision = relSolProveedores.idRemision;
                //                datoRemision.id = id++;
                //                ListaRemisionesEnLaTabla.Add(datoRemision);
                //            }
                //            else
                //            {
                //                //Ya existe un proveedor pre-existente, consta verificar si el nuevo contiene alguna remisión
                //                if (relSolProveedores.idRemision == null)
                //                {
                //                    DatosRemisiones datoRemActual = ListaDatoRemisionABuscar.Where(dr => dr.idRemision == null).FirstOrDefault();
                //                    if (datoRemActual != null)
                //                    {
                //                        //Añadirla a otro dato que no haya sido remisionado
                //                        DatosRemisiones datoRemisionReemplazador = new DatosRemisiones();
                //                        datoRemisionReemplazador.idProveedor = relSolProveedores.cat_proveedores.id;
                //                        datoRemisionReemplazador.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                        datoRemisionReemplazador.NombreCategorias += datoRemActual.NombreCategorias + "," + relSolProveedores.tipo_cat.tipocategoria + ",";
                //                        datoRemisionReemplazador.copiarListaIdCategoria(datoRemActual.listaIdCategorias);
                //                        datoRemisionReemplazador.addIdCategoria((int)relSolProveedores.idCategoriaArticulo);
                //                        datoRemisionReemplazador.Remisionado = relSolProveedores.idRemision != null;
                //                        datoRemisionReemplazador.idRemision = relSolProveedores.idRemision;
                //                        datoRemisionReemplazador.id = datoRemActual.id;
                //                        ListaRemisionesEnLaTabla.Add(datoRemisionReemplazador);
                //                        ListaRemisionesEnLaTabla.Remove(datoRemActual);
                //                    }
                //                    else
                //                    {
                //                        //Crear una nueva estructura para visualizar la remisión y el proveedor (ya que aún no ha sido remisionada esa categoría en específico)
                //                        DatosRemisiones datoRemision = new DatosRemisiones();
                //                        datoRemision.idProveedor = relSolProveedores.cat_proveedores.id;
                //                        datoRemision.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                        datoRemision.NombreCategorias += "" + relSolProveedores.tipo_cat.tipocategoria;
                //                        datoRemision.addIdCategoria((int)relSolProveedores.idCategoriaArticulo);
                //                        datoRemision.Remisionado = relSolProveedores.idRemision != null;
                //                        datoRemision.idRemision = relSolProveedores.idRemision;
                //                        datoRemision.id = id++;
                //                        ListaRemisionesEnLaTabla.Add(datoRemision);
                //                    }
                //                }
                //                else
                //                {
                //                    //Ya fue remisionado, por lo que debe 'reunirse' con otro registro de la remisión
                //                    bool agregado = false;

                //                    DatosRemisiones datoRemActual = ListaDatoRemisionABuscar.Where(dr => dr.idRemision == relSolProveedores.idRemision).FirstOrDefault();
                //                    if (datoRemActual != null)
                //                    {
                //                        //Añadirla a otro dato que haya sido remisionado
                //                        DatosRemisiones datoRemisionReemplazador = new DatosRemisiones();
                //                        datoRemisionReemplazador.idProveedor = relSolProveedores.cat_proveedores.id;
                //                        datoRemisionReemplazador.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                        datoRemisionReemplazador.NombreCategorias += datoRemActual.NombreCategorias + "," + relSolProveedores.tipo_cat.tipocategoria + ",";
                //                        datoRemisionReemplazador.copiarListaIdCategoria(datoRemActual.listaIdCategorias);
                //                        datoRemisionReemplazador.Remisionado = relSolProveedores.idRemision != null;
                //                        datoRemisionReemplazador.idRemision = relSolProveedores.idRemision;
                //                        datoRemisionReemplazador.id = datoRemActual.id;
                //                        ListaRemisionesEnLaTabla.Add(datoRemisionReemplazador);
                //                        ListaRemisionesEnLaTabla.Remove(datoRemActual);
                //                    }
                //                    else
                //                    {
                //                        //Crear una nueva estructura para visualizar la remisión y el proveedor
                //                        DatosRemisiones datoRemision = new DatosRemisiones();
                //                        datoRemision.idProveedor = relSolProveedores.cat_proveedores.id;
                //                        datoRemision.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                        datoRemision.NombreCategorias += "" + relSolProveedores.tipo_cat.tipocategoria;
                //                        datoRemision.addIdCategoria((int)relSolProveedores.idCategoriaArticulo);
                //                        datoRemision.Remisionado = relSolProveedores.idRemision != null;
                //                        datoRemision.idRemision = relSolProveedores.idRemision;
                //                        datoRemision.id = id++;
                //                        ListaRemisionesEnLaTabla.Add(datoRemision);
                //                    }
                //                    //foreach (DatosRemisiones datoRemision in ListaDatoRemisionABuscar.ToList())
                //                    //{
                //                    //    if (relSolProveedores.idRemision == datoRemision.idRemision)
                //                    //    {
                //                    //        DatosRemisiones datoRemisionReemplazador = new DatosRemisiones();
                //                    //        datoRemisionReemplazador.idProveedor = relSolProveedores.cat_proveedores.id;
                //                    //        datoRemisionReemplazador.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                    //        datoRemisionReemplazador.NombreCategorias += datoRemision.NombreCategorias + "," + relSolProveedores.tipo_cat.tipocategoria + ",";
                //                    //        datoRemisionReemplazador.copiarListaIdCategoria(datoRemision.listaIdCategorias);
                //                    //        datoRemisionReemplazador.Remisionado = relSolProveedores.idRemision != null;
                //                    //        datoRemisionReemplazador.idRemision = relSolProveedores.idRemision;
                //                    //        datoRemisionReemplazador.id = datoRemision.id;
                //                    //        ListaRemisionesEnLaTabla.Add(datoRemisionReemplazador);
                //                    //        ListaRemisionesEnLaTabla.Remove(datoRemision);
                //                    //        agregado = true;
                //                    //    }
                //                    //}
                //                    //if (!agregado)
                //                    //{
                //                    //    DatosRemisiones datoRemision = new DatosRemisiones();
                //                    //    datoRemision.idProveedor = relSolProveedores.cat_proveedores.id;
                //                    //    datoRemision.NombreProveedor = relSolProveedores.cat_proveedores.nombre;
                //                    //    datoRemision.NombreCategorias += "" + relSolProveedores.tipo_cat.tipocategoria;
                //                    //    datoRemision.Remisionado = relSolProveedores.idRemision != null;
                //                    //    datoRemision.idRemision = relSolProveedores.idRemision;
                //                    //    datoRemision.id = id++;
                //                    //    ListaRemisionesEnLaTabla.Add(datoRemision);
                //                    //}
                //                }
                //            }
                //        }
                //    }
                //    //Buscar si aún quedan artículos que no han sido remisionados (Que no tengan relación con algún artículo de la remisión y ni siquiera marcado como no entregado)
                //    var listaArticulosSinRemisionar = from listax in ctx.solicitud_art_details
                //                                      where (listax.id_solicitud == solicitud.id &&
                //                                             !listax.checkRequisicion.HasValue)
                //                                      select listax;
                //    if (listaArticulosSinRemisionar != null && listaArticulosSinRemisionar.ToList().Count > 0)
                //    {
                //        //Aún existen artículos sin remisionar de esa solicitud, por lo que se debe tener un apartado para agregar una nueva remisión
                //        DatosRemisiones datoRemision = new DatosRemisiones();
                //        datoRemision.id = -1;
                //        datoRemision.idProveedor = -1;
                //        datoRemision.NombreProveedor = "-> CREAR NUEVA REMISIÓN <-";
                //        datoRemision.NombreCategorias += "-> CREAR NUEVA REMISIÓN <-";
                //        datoRemision.Remisionado = false;
                //        datoRemision.idRemision = null;
                //        ListaRemisionesEnLaTabla.Add(datoRemision);
                //    }
                //    gvRemisiones.DataSource = ListaRemisionesEnLaTabla.ToList();
                //    gvRemisiones.DataBind();
                //    Session["ListaDeRemisiones"] = ListaRemisionesEnLaTabla;
                //    /*CAMPOS - DETALLES REMISIÓN*************************************************************************************************************/
                //    fieldSet_DetallesRemision.Visible = false;
                //
                #endregion
            }
        }
        protected void gvRemisiones_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (gvRemisiones.EditIndex != -1 && gvRemisiones.EditIndex == e.Row.RowIndex)
            {

            }
            else
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DatoRemision remision = EntityDataSourceExtensions.GetItemObject<DatoRemision>(e.Row.DataItem);
                    if (remision.id != -1)
                    {
                        Label lblRemisionado = e.Row.FindControl("lblRemisionado") as Label;
                        Label lblFinalizado = e.Row.FindControl("lblFinalizado") as Label;
                        if (remision.Remisionado != null && (bool)remision.Remisionado)
                        {
                            lblRemisionado.ForeColor = Color.Green;
                            lblRemisionado.Font.Bold = true;
                            lblRemisionado.Text = "SÍ";
                        }
                        else
                        {
                            lblRemisionado.ForeColor = Color.DarkRed;
                            lblRemisionado.Font.Bold = true;
                            lblRemisionado.Text = "NO";
                        }
                        if (remision.Finalizado != null && (bool)remision.Finalizado)
                        {
                            lblFinalizado.ForeColor = Color.Green;
                            lblFinalizado.Font.Bold = true;
                            lblFinalizado.Text = "SÍ";
                        }
                        else
                        {
                            lblFinalizado.ForeColor = Color.DarkRed;
                            lblFinalizado.Font.Bold = true;
                            lblFinalizado.Text = "NO";
                        }
                    }
                    //VERIFICAR COMPORTAMIENTO DE BOTONES (si puede editar, visualizar, exportar a PDF, crear nueva, etc)
                    comportamientoBotonesRemision(remision, e.Row);

                }
            }
        }
        private void comportamientoBotonesRemision(DatoRemision remision, GridViewRow fila)
        {
            ImageButton boton = fila.FindControl("imgBtnCrearRemision") as ImageButton;
            boton.Visible = (remision.idRemision == null);
            boton = fila.FindControl("imgBtnEditarRemision") as ImageButton;
            boton.Visible = (remision.idRemision != null) && !((bool)remision.Finalizado);
            boton = fila.FindControl("imgBtnVisualizar") as ImageButton;
            boton.Visible = (remision.Finalizado != null ? (bool)remision.Finalizado : false);
            boton = fila.FindControl("imgBtnReporte") as ImageButton;
            boton.Visible = (remision.Finalizado != null ? (bool)remision.Finalizado : false);
        }
        protected void gvRemisiones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int nrow;
            if (int.TryParse(e.CommandArgument.ToString(), out nrow))
            {
                List<DatoRemision> ListaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
                if (ListaRemisiones != null)
                {
                    DatoRemision datoRemisionSeleccionado = ListaRemisiones.Where(lr => lr.id == (int)gvRemisiones.DataKeys[nrow].Value).FirstOrDefault();

                    if (e.CommandName == "CrearRemision")
                    {
                        //if (fieldSet_DetallesRemision.Visible)
                        //{

                        //}
                        //else
                        //{
                        Session["numFilaSeleccionada"] = nrow;
                            remisionCrear(datoRemisionSeleccionado);
                            //foreach (GridViewRow fila in gvRemisiones.Rows)
                            //{
                            //    if (fila.RowIndex == nrow)
                            //    {
                            //        fila.BackColor = Color.LightGoldenrodYellow;
                            //    }
                            //    else
                            //    {
                            //        fila.BackColor = Color.FromArgb(230, 230, 230);
                            //    }
                            //}
                        //}
                    }
                    else if (e.CommandName == "EditarRemision")
                    {
                        //Llenar todos los campos y cersiorarse de preguntar si fue relacionada de antemano, para así mostrar todos los artículos o si no, sólo los que tengan x proveedor en la relación
                        //if (fieldSet_DetallesRemision.Visible)
                        //{

                        //}
                        //else
                        //{
                        Session["EsVisualizacion"] = false;
                        remisionEditar(datoRemisionSeleccionado);
                        foreach (GridViewRow fila in gvRemisiones.Rows)
                        {
                            if (fila.RowIndex == nrow)
                            {
                                fila.BackColor = Color.LightGoldenrodYellow;
                            }
                            else
                            {
                                fila.BackColor = Color.FromArgb(230, 230, 230);
                            }
                        }
                        //}
                    }
                    else if (e.CommandName == "VisualizarRemision")
                    {
                        //Para este entonces, ya está finalizada la solicitud, sólo se llenarán los campos...quizá sólo se visualice el GridView de remisiones.
                        Session["EsVisualizacion"] = true;
                        remisionVisualizar(datoRemisionSeleccionado);
                        gvArticulosSolicitados.Columns[8].HeaderText = "VER CAMBIOS";
                        foreach (GridViewRow fila in gvRemisiones.Rows)
                        {
                            if (fila.RowIndex == nrow)
                            {
                                fila.BackColor = Color.LightGoldenrodYellow;
                            }
                            else
                            {
                                fila.BackColor = Color.FromArgb(230, 230, 230);
                            }
                        }
                    }
                    else if (e.CommandName == "ReporteRemision")
                    {
                        //Generar el PDF
                        Session["idRemision"] = datoRemisionSeleccionado.idRemision;
                        Response.Redirect("~/Reportes/ReporteRemision.aspx");
                    }
                }
            }


        }
        private void remisionVisualizar(DatoRemision remisionSeleccionada)
        {
            if (remisionSeleccionada != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //Llenar campos de la remisión
                remision remisionActual = ctx.remision.Find(remisionSeleccionada.idRemision);
                if (remisionActual != null)
                {
                    txtFolioRemision.Text = remisionActual.folio_remision;
                    txtFolioRemision.Enabled = false;
                    txtNombreRecepcion.Text = remisionActual.nombrePersona_recepcion;
                    txtNombreRecepcion.Enabled = false;
                    txtObservRecepcion.Text = remisionActual.observaciones_recepcion;
                    txtObservRecepcion.Enabled = false;
                    txtFechaEmision.Text = remisionActual.fecha_De_Emision == null ? "" : remisionActual.fecha_De_Emision.Value.ToString("dd/MM/yyyy");
                    txtFechaEmision.Enabled = false;
                    txtFechaRecep.Text = remisionActual.fecha_recepcion == null ? "" : remisionActual.fecha_recepcion.Value.ToString("dd/MM/yyyy");
                    txtFechaRecep.Enabled = false;
                    TimeSpan horaRecepcion = remisionActual.hora_recepcion != null ? (TimeSpan)remisionActual.hora_recepcion : new TimeSpan();
                    string HoraRecep = horaRecepcion == null ? "00" : horaRecepcion.Hours.ToString();
                    string MinutoRecep = horaRecepcion == null ? "00" : horaRecepcion.Minutes.ToString();
                    setearHoras();
                    if (HoraRecep.Length < 2)
                        HoraRecep = "0" + HoraRecep;
                    ddlHoraRecep.SelectedValue = HoraRecep;
                    ddlHoraRecep.DataBind();
                    ddlHoraRecep.Enabled = false;
                    if (MinutoRecep.Length < 2)
                        MinutoRecep = "0" + MinutoRecep;
                    ddlMinRecep.SelectedValue = MinutoRecep;
                    ddlMinRecep.DataBind();
                    ddlMinRecep.Enabled = false;

                    //Actualizar el control de proveedores
                    fieldSet_DetallesRemision.Visible = true;
                    ddlProveedor.DataBind();
                    ddlProveedor.SelectedValue = remisionSeleccionada.idProveedor.ToString();
                    ddlProveedor.Enabled = false;

                    //Llenar campos de los artículos
                    gvArticulosSolicitados.DataBind();
                    gvArticulosSolicitados.Visible = true;

                    //Llenar el control de categorías
                    ddlCategoria.Items.Clear();
                    ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                    ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
                    ddlCategoria.SelectedIndex = 0;
                    ddlCategoria.DataBind();
                    ddlCategoria.Enabled = true;

                    //Botones y demás
                    btnGuardar.Enabled = false;
                    btnGuardar.Visible = false;
                    btnGuardarYFinalizar.Enabled = false;
                    btnGuardarYFinalizar.Visible = false;
                    Session["CambiosGuardados"] = true;
                    gvArticulosSolicitados.Columns[numColControlesGVRemisiones].Visible = false;
                    Session["idRemisionSeleccionada"] = remisionActual.id;

                    bool relacionadaDeAntemano = remisionSeleccionada.RelacionadoDAntemano != null ? (bool)remisionSeleccionada.RelacionadoDAntemano : false;
                    if (relacionadaDeAntemano)
                    {
                        Session["idProveedorAsignado"] = remisionSeleccionada.idProveedor;
                    }
                    else
                    {
                        bool finalizada = remisionSeleccionada.Finalizado != null ? (bool)remisionSeleccionada.Finalizado : false;
                        if (finalizada)
                            Session["idProveedorAsignado"] = remisionSeleccionada.idProveedor;
                        else
                            Session["idProveedorAsignado"] = 0;
                    }
                    gvArticulosSolicitados.DataBind();
                    Session["relacionadaDeAntemano"] = relacionadaDeAntemano;
                }
            }
        }
        private void remisionLimpiar()
        {
            txtFolioRemision.Text = "";
            txtNombreRecepcion.Text = "";
            txtObservRecepcion.Text = "";
            txtFechaEmision.Text = "";
            txtFechaRecep.Text = "";
            setearHoras();
            ddlHoraRecep.SelectedValue = "00";
            ddlHoraRecep.DataBind();
            ddlMinRecep.SelectedValue = "00";
            ddlMinRecep.DataBind();
            gvArticulosSolicitados.Columns[numColControlesGVRemisiones].Visible = true;
            fieldSet_DetallesRemision.Visible = false;
            btnGuardar.Enabled = false;
            btnGuardar.Visible = false;
            btnGuardarYFinalizar.Enabled = false;
            btnGuardarYFinalizar.Visible = false;
            txtFolioRemision.Enabled = true;
            txtFechaEmision.Enabled = true;
            txtFechaRecep.Enabled = true;
            ddlHoraRecep.Enabled = true;
            ddlMinRecep.Enabled = true;
            txtObservRecepcion.Enabled = true;
            ddlCategoria.Enabled = true;

            //Comprobar si aún quedan más artículos
            alimentacionEntities ctx = new alimentacionEntities();
            int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
            var listaArticulosSinRemisionar = from listax in ctx.solicitud_art_details
                                              where (listax.id_solicitud == idSolicitud &&
                                                     !listax.checkRequisicion.HasValue)
                                              select listax;
            List<DatoRemision> ListaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
            DatoRemision datoCreador = ListaRemisiones.Find(dr => dr.id == -1);
            if (datoCreador != null)
            {
                ListaRemisiones.Remove(datoCreador);
                if (listaArticulosSinRemisionar != null && listaArticulosSinRemisionar.ToList().Count > 0)
                {
                    ListaRemisiones.Add(datoCreador);
                }
            }
            gvRemisiones.DataSource = ListaRemisiones;
            gvRemisiones.DataBind();
            Session["ListaDeRemisiones"] = ListaRemisiones.ToList();
        }
        private void remisionEditar(DatoRemision remisionSeleccionada)
        {
            if (remisionSeleccionada != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //Llenar campos de la remisión
                remision remisionActual = ctx.remision.Find(remisionSeleccionada.idRemision);
                if (remisionActual != null)
                {
                    txtFolioRemision.Text = remisionActual.folio_remision;
                    txtNombreRecepcion.Text = remisionActual.nombrePersona_recepcion;
                    txtObservRecepcion.Text = remisionActual.observaciones_recepcion;
                    txtFechaEmision.Text = remisionActual.fecha_De_Emision == null ? "" : remisionActual.fecha_De_Emision.Value.ToString("dd/MM/yyyy");
                    txtFechaRecep.Text = remisionActual.fecha_recepcion == null ? "" : remisionActual.fecha_recepcion.Value.ToString("dd/MM/yyyy");
                    TimeSpan horaRecepcion = remisionActual.hora_recepcion != null? (TimeSpan)remisionActual.hora_recepcion : new TimeSpan();
                    string HoraRecep = horaRecepcion == null ? "00" : horaRecepcion.Hours.ToString();
                    string MinutoRecep = horaRecepcion == null ? "00" : horaRecepcion.Minutes.ToString();
                    setearHoras();
                    if (HoraRecep.Length < 2)
                        HoraRecep = "0" + HoraRecep;
                    ddlHoraRecep.SelectedValue = HoraRecep;
                    ddlHoraRecep.DataBind();
                    if (MinutoRecep.Length < 2)
                        MinutoRecep = "0" + MinutoRecep;
                    ddlMinRecep.SelectedValue = MinutoRecep;
                    ddlMinRecep.DataBind();

                    //Liberar el control de proveedores
                    fieldSet_DetallesRemision.Visible = true;
                    ddlProveedor.DataBind();
                    ddlProveedor.SelectedValue = remisionSeleccionada.idProveedor.ToString();
                    ddlProveedor.Enabled = false;

                    //Llenar campos de los artículos
                    gvArticulosSolicitados.DataBind();
                    gvArticulosSolicitados.Visible = true;

                    //Llenar el control de categorías
                    ddlCategoria.Items.Clear();
                    ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                    ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
                    ddlCategoria.SelectedIndex = 0;
                    ddlCategoria.DataBind();
                    ddlCategoria.Enabled = true;

                    //Botones y demás
                    btnGuardar.Enabled = true;
                    btnGuardar.Visible = true;
                    btnGuardarYFinalizar.Enabled = true;
                    btnGuardarYFinalizar.Visible = true;
                    Session["CambiosGuardados"] = false;
                    gvArticulosSolicitados.Columns[numColControlesGVRemisiones].Visible = false;
                    Session["idRemisionSeleccionada"] = remisionActual.id;


                    bool relacionadaDeAntemano = remisionSeleccionada.RelacionadoDAntemano != null ? (bool)remisionSeleccionada.RelacionadoDAntemano : false;
                    //if (relacionadaDeAntemano)
                    //{
                    //    Session["idProveedorAsignado"] = remisionSeleccionada.idProveedor;
                    //}
                    //else
                    //{
                    //    Session["idProveedorAsignado"] = 0;
                    //}
                    Session["idProveedorAsignado"] = remisionSeleccionada.idProveedor;
                    gvArticulosSolicitados.DataBind();
                    Session["relacionadaDeAntemano"] = relacionadaDeAntemano;
                }
            }
        }
        private void remisionCrear(DatoRemision remisionSeleccionada)
        {
            if (remisionSeleccionada != null)
            {
                int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
                alimentacionEntities ctx = new alimentacionEntities();
                AdministrarEstatus addorEstatus = new AdministrarEstatus();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                Session["idProveedorAsignado"] = 0;
                if (solicitud != null && (addorEstatus.PuedeRemisionarse((int)solicitud.status)))
                {
                    //Determinar si lo que se seleccionó es una remisión creada
                    if (remisionSeleccionada.idRemision != null)
                    {
                        //CHECAR SI YA SE FINALIZÓ
                        //Llenar todos los campos de la remisión y la interacción con el usuario
                    }
                    else
                    {
                        //Es una remisión nueva, así que se debe determinar si ya tiene a algún proveedor relacionado con su o sus respectivas categorías a surtir
                        if (remisionSeleccionada.idProveedor != null)
                        {
                            //Ya existe algún proveedor relacionado, así que debe reaccionar la creación de la remisión conforme a ello
                            //Como es una remisión nueva, pero ya se tenía relacionado su proveedor se copiarán los artículos de la solicitud a la remisión que cumplan con estos id's.
                            remision nuevaRemision = new remision();
                            nuevaRemision.fechaRegistro = DateTime.Now;
                            nuevaRemision.usuarioCreador = User.Identity.Name;
                            ctx.remision.Add(nuevaRemision);
                            ctx.SaveChanges();

                            var ListaArticulosSolicitudProveedor = ctx.solicitud_art_details.Where(art => art.id_solicitud == idSolicitud && art.idProveedorAsignado == remisionSeleccionada.idProveedor).ToList();
                            if (ListaArticulosSolicitudProveedor != null && ListaArticulosSolicitudProveedor.Count > 0)
                            {
                                //foreach (var articulo in ListaArticulosSolicitudProveedor.ToList())
                                //{
                                //    if (articulo.checkRequisicion == null)
                                //    {
                                //        remision_art_details articuloRemision = new remision_art_details();
                                //        articuloRemision.id_remision = nuevaRemision.id;
                                //        articuloRemision.id_art_lic_recibido = articulo.id_art_lic;
                                //        articuloRemision.idArtSolRelacionado = articulo.id;
                                //        articuloRemision.fechaRegistro = DateTime.Now;
                                //        ctx.remision_art_details.Add(articuloRemision);
                                //        //Marcar como falsa la recepción del artículo (como defecto) al fin de que si se vuelve a cargar la tabla, ya no se duplique la información
                                //        articulo.checkRequisicion = false;
                                //    }
                                //}
                                //ctx.SaveChanges();
                                //Guardar en la relación, el id de la remisión
                                //solicitud_proveedores relSolProvsAAfectar = ctx.solicitud_proveedores.Find(remisionSeleccionada.id);
                                solicitud_proveedores relSolProvsAAfectar = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idProveedor == remisionSeleccionada.idProveedor).FirstOrDefault();
                                if (relSolProvsAAfectar != null)
                                {
                                    relSolProvsAAfectar.idRemision = nuevaRemision.id;
                                    relSolProvsAAfectar.finalizado = false;
                                    relSolProvsAAfectar.fechaRegistro = DateTime.Now;
                                    ctx.SaveChanges();

                                    List<DatoRemision> listaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
                                    relSolProvsAAfectar = ctx.solicitud_proveedores.Find(relSolProvsAAfectar.id);

                                    DatoRemision datoEliminar = listaRemisiones.Find(dr => dr.id == relSolProvsAAfectar.id);
                                    listaRemisiones.Remove(datoEliminar);
                                    DatoRemision nuevoDatoRem = new DatoRemision();
                                    nuevoDatoRem.id = relSolProvsAAfectar.id;
                                    nuevoDatoRem.idProveedor = relSolProvsAAfectar.idProveedor;
                                    nuevoDatoRem.NombreProveedor = relSolProvsAAfectar.cat_proveedores.nombre;
                                    nuevoDatoRem.RazonSocial = relSolProvsAAfectar.cat_proveedores.razonSocial;
                                    nuevoDatoRem.idRemision = relSolProvsAAfectar.idRemision;
                                    nuevoDatoRem.Remisionado = relSolProvsAAfectar.idRemision != null;
                                    nuevoDatoRem.Finalizado = relSolProvsAAfectar.finalizado;
                                    nuevoDatoRem.RelacionadoDAntemano = relSolProvsAAfectar.relacionadoDAntemano;
                                    listaRemisiones.Add(nuevoDatoRem);
                                    DatoRemision datoCreador = listaRemisiones.Find(dr => dr.id == -1);
                                    if (datoCreador != null)
                                    {
                                        listaRemisiones.Remove(datoCreador);
                                        listaRemisiones.Add(datoCreador);
                                    }
                                    gvRemisiones.DataSource = listaRemisiones;
                                    gvRemisiones.DataBind();
                                    int numFila = 0;
                                    foreach (GridViewRow fila in gvRemisiones.Rows)
                                    {
                                        //if (fila.RowIndex == (int)Session["numFilaSeleccionada"])
                                        //{
                                            //fila.BackColor = Color.LightGoldenrodYellow;
                                        fila.BackColor = Color.FromArgb(230, 230, 230);
                                        //}
                                        //else
                                        //{
                                        //    fila.BackColor = Color.FromArgb(230, 230, 230);
                                        //}
                                        numFila++;
                                    }
                                    gvRemisiones.Rows[numFila-1].BackColor = Color.LightGoldenrodYellow;
                                    Session["ListaDeRemisiones"] = listaRemisiones.ToList();
                                }
                                Session["idProveedorAsignado"] = remisionSeleccionada.idProveedor;
                                Session["relacionadaDeAntemano"] = relSolProvsAAfectar.relacionadoDAntemano;

                            }
                            //Como ya tiene proveedor asignado, se selecciona y bloquea.
                            ddlProveedor.DataBind();
                            ddlProveedor.SelectedValue = remisionSeleccionada.idProveedor.ToString();
                            ddlProveedor.Enabled = false;
                            //Aunque tenga asignadas las categorías, se permite seleccionar cual mostrar en ese momento.
                            ddlCategoria.Items.Clear();
                            ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                            ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
                            ddlCategoria.SelectedIndex = 0;
                            ddlCategoria.DataBind();
                            ddlCategoria.Enabled = true;

                            //Actualizaciones de rigor
                            gvArticulosSolicitados.DataBind();
                            gvArticulosSolicitados.Visible = true;
                            Session["idRemisionSeleccionada"] = nuevaRemision.id;
                            //gvArticulosRemision.DataBind();
                            //gvArticulosRemision.Visible = true;
                            fieldSet_DetallesRemision.Visible = true;

                        }
                        else
                        {
                            //Es una remisión nueva, pero no existe ninguna relación Solicitud-Proveedores, por lo que ésta debe ser seleccionada
                            Session["idRemisionSeleccionada"] = null;
                            mpe_AsigProv.Show();
                            eliminarProveedoresExistentes();
                            Session["relacionadaDeAntemano"] = false;
                        }
                        setearHoras();

                        #region Anterior Modelo
                        //Con la anterior complicación....queda como histórico de lo que puede convertirse algo mas o menos simple con cambios y loqueras de los usuarios

                        ////Es una remisión nueva, así que se debe determinar si ya tiene a algún proveedor relacionado con su o sus respectivas categorías a surtir
                        //if (remisionSeleccionada.idProveedor != -1)
                        //{
                        //    //Ya existe algún proveedor relacionado, con sus correspondientes categorías, así que debe reaccionar la creación de la remisión conforme a ello
                        //    //Como es una remisión nueva, pero ya se tenía relacionado su proveedor y sus categorías a surtir, se copiarán los artículos de la solicitud a la remisiónque cumplan con estos id's.
                        //    remision nuevaRemision = new remision();
                        //    nuevaRemision.fechaRegistro = DateTime.Now;
                        //    ctx.remision.Add(nuevaRemision);
                        //    ctx.SaveChanges();
                        //    int[] idCats = new int[] { 0, 0, 0, 0 };
                        //    int i = 0;
                        //    foreach (int idCategoria in remisionSeleccionada.listaIdCategorias)
                        //    {
                        //        var ListaArticulosSolicitud = solicitud.solicitud_art_details.Where(art => art.cat_licitacion.idtipocategoria == idCategoria && art.idProveedorAsignado == remisionSeleccionada.idProveedor).ToList();
                        //        if (ListaArticulosSolicitud != null)
                        //        {
                        //            foreach (var articulo in ListaArticulosSolicitud.ToList())
                        //            {
                        //                if (articulo.checkRequisicion == null)
                        //                {
                        //                    remision_art_details articuloRemision = new remision_art_details();
                        //                    articuloRemision.id_remision = nuevaRemision.id;
                        //                    articuloRemision.id_art_lic_recibido = articulo.id_art_lic;
                        //                    articuloRemision.idArtSolRelacionado = articulo.id;
                        //                    articuloRemision.fechaRegistro = DateTime.Now;
                        //                    ctx.remision_art_details.Add(articuloRemision);
                        //                    ctx.SaveChanges();
                        //                }
                        //            }
                        //            idCats[i] = idCategoria;
                        //            i++;

                        //            //Guardar en la relación, el id de la remisión
                        //            solicitud_proveedores relSolProvsAAfectar = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idProveedor == remisionSeleccionada.idProveedor && sp.idCategoriaArticulo == idCategoria).FirstOrDefault();
                        //            if (relSolProvsAAfectar != null)
                        //            {
                        //                relSolProvsAAfectar.idRemision = nuevaRemision.id;
                        //                ctx.SaveChanges();
                        //            }
                        //        }
                        //    }
                        //    ddlCategoria.Items.Clear();
                        //    var listaCategorias = ctx.tipo_cat.Where(c => c.idtipocategoria == idCats[0] ||
                        //                                                c.idtipocategoria == idCats[1] ||
                        //                                                c.idtipocategoria == idCats[2] ||
                        //                                                c.idtipocategoria == idCats[3]).ToList();
                        //    if (listaCategorias != null)
                        //    {
                        //        ddlCategoria.DataSource = listaCategorias.ToList();
                        //    }
                        //    else
                        //    {
                        //        ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                        //    }
                        //    //List<solicitud_proveedores> listaRelSolProveedores = solicitud.solicitud_proveedores.Where(sp => sp.idProveedor == remisionSeleccionada.idProveedor).ToList();
                        //    //if (listaRelSolProveedores != null)                 
                        //    //{
                        //    //    int[] idCats = new int[] { 0, 0, 0, 0 };
                        //    //    int i = 0;
                        //    //    foreach (solicitud_proveedores relSolProveedores in listaRelSolProveedores.ToList())
                        //    //    {
                        //    //        idCats[i] = (int)relSolProveedores.idCategoriaArticulo;
                        //    //        i++;
                        //    //        //Guardar en la relación, el id de la remisión
                        //    //        solicitud_proveedores relSolProvsAAfectar = ctx.solicitud_proveedores.Find(relSolProveedores.id);
                        //    //        relSolProvsAAfectar.idRemision = nuevaRemision.id;
                        //    //        ctx.SaveChanges();
                        //    //    }
                        //    //    var listaCategorias = ctx.tipo_cat.Where(c => c.idtipocategoria == idCats[0] ||
                        //    //                                                c.idtipocategoria == idCats[1] ||
                        //    //                                                c.idtipocategoria == idCats[2] ||
                        //    //                                                c.idtipocategoria == idCats[3]).ToList();
                        //    //    if (listaCategorias != null)
                        //    //    {
                        //    //        ddlCategoria.DataSource = listaCategorias.ToList();
                        //    //    }
                        //    //}
                        //    //else
                        //    //{
                        //    //    //No debería pasar NUNCA (pues ya se verificó antes), pero es mejor ser precavidos
                        //    //    ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                        //    //}
                        //    //Como ya tiene proveedor asignado, se selecciona y bloquea.
                        //    ddlProveedor.SelectedValue = remisionSeleccionada.idProveedor.ToString();
                        //    ddlProveedor.DataBind();
                        //    ddlProveedor.Enabled = false;
                        //    //Aunque tenga asignadas las categorías, se permite seleccionar cual mostrar en ese momento.
                        //    ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
                        //    ddlCategoria.SelectedIndex = 0;
                        //    ddlCategoria.DataBind();
                        //    ddlCategoria.Enabled = true;

                        //    //Actualizaciones de rigor
                        //    gvArticulosSolicitados.DataBind();
                        //    gvArticulosSolicitados.Visible = false;
                        //    Session["idRemisionSeleccionada"] = nuevaRemision.id;
                        //    gvArticulosRemision.DataBind();
                        //    gvArticulosRemision.Visible = true;
                        //    fieldSet_DetallesRemision.Visible = true;
                        //}
                        //else
                        //{
                        //    //Es una remisión nueva, pero no existe ninguna relación Solicitud-Proveedores, por lo que ésta debe ser seleccionada
                        //    mpe_AsigProv.Show();

                        //    //Llenar el control de categorías
                        //    ddlCategoria.DataSource = ctx.tipo_cat.ToList();
                        //    ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
                        //    ddlCategoria.SelectedIndex = 0;
                        //    ddlCategoria.DataBind();
                        //    ddlCategoria.Enabled = true;
                        //}
                        //setearHoras();
                        #endregion
                    }
                    btnGuardar.Enabled = true;
                    btnGuardar.Visible = true;
                    btnGuardarYFinalizar.Enabled = true;
                    btnGuardarYFinalizar.Visible = true;
                    Session["CambiosGuardados"] = false;
                    gvArticulosSolicitados.Columns[numColControlesGVRemisiones].Visible = false;
                }
            }
        }
        private void eliminarProveedoresExistentes()
        {
            List<DatoRemision> listaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
            alimentacionEntities ctx = new alimentacionEntities();
            var listaProveedores = ctx.cat_proveedores.ToList();
            foreach (DatoRemision remision in listaRemisiones)
            {
                var itemProveedor = listaProveedores.Find(ip => ip.id == remision.idProveedor);
                if (itemProveedor != null)
                {
                    listaProveedores.Remove(itemProveedor);
                }
            }
            ddl_AsigProv.DataSource = listaProveedores.ToList();
            ddl_AsigProv.DataBind();
        }
        protected void btn_AsigProv_Guardar_Click(object sender, EventArgs e)
        {
            //Liberar el control de proveedores
            fieldSet_DetallesRemision.Visible = true;
            ddlProveedor.DataBind();
            ddlProveedor.SelectedValue = ddl_AsigProv.SelectedValue;
            ddlProveedor.Enabled = false;

            //Mostrar los gridViews
            //gvArticulosRemision.Visible = false;
            gvArticulosSolicitados.Visible = true;

            //Llenar el control de categorías
            alimentacionEntities ctx = new alimentacionEntities();
            ddlCategoria.Items.Clear();
            ddlCategoria.DataSource = ctx.tipo_cat.ToList();
            ddlCategoria.Items.Add(new ListItem("-SELECCIONE-", "0"));
            ddlCategoria.SelectedIndex = 0;
            ddlCategoria.DataBind();
            ddlCategoria.Enabled = true;

            //Crear la remisión (al fin)
            remision nuevaRemision = new remision();
            nuevaRemision.fechaRegistro = DateTime.Now;
            nuevaRemision.usuarioCreador = User.Identity.Name;
            ctx.remision.Add(nuevaRemision);
            ctx.SaveChanges();
            Session["idRemisionSeleccionada"] = nuevaRemision.id;

            int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
            solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
            nuevaRelSolProv.idSolicitud = idSolicitud;
            nuevaRelSolProv.cat_proveedores = ctx.cat_proveedores.Find(Convert.ToInt32(ddl_AsigProv.SelectedValue));
            nuevaRelSolProv.idProveedor = Convert.ToInt32(ddl_AsigProv.SelectedValue);
            nuevaRelSolProv.idRemision = nuevaRemision.id;
            nuevaRelSolProv.relacionadoDAntemano = false;
            nuevaRelSolProv.finalizado = false;
            nuevaRelSolProv.fechaRegistro = DateTime.Now;
            ctx.solicitud_proveedores.Add(nuevaRelSolProv);
            ctx.SaveChanges();

            List<DatoRemision> listaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
            nuevaRelSolProv = ctx.solicitud_proveedores.Find(nuevaRelSolProv.id);
            DatoRemision nuevoDatoRem = new DatoRemision();
            nuevoDatoRem.id = nuevaRelSolProv.id;
            nuevoDatoRem.idProveedor = nuevaRelSolProv.idProveedor;
            nuevoDatoRem.NombreProveedor = nuevaRelSolProv.cat_proveedores.nombre;
            nuevoDatoRem.RazonSocial = nuevaRelSolProv.cat_proveedores.razonSocial;
            nuevoDatoRem.idRemision = nuevaRelSolProv.idRemision;
            nuevoDatoRem.Remisionado = nuevaRelSolProv.idRemision != null;
            nuevoDatoRem.Finalizado = nuevaRelSolProv.finalizado;
            nuevoDatoRem.RelacionadoDAntemano = nuevaRelSolProv.relacionadoDAntemano;
            listaRemisiones.Add(nuevoDatoRem);
            DatoRemision datoCreador = listaRemisiones.Find(dr => dr.id == -1);
            if (datoCreador != null)
            {
                listaRemisiones.Remove(datoCreador);
                listaRemisiones.Add(datoCreador);
            }
            gvRemisiones.DataSource = listaRemisiones;
            gvRemisiones.DataBind();
            Session["ListaDeRemisiones"] = listaRemisiones.ToList();
            Session["idProveedorAsignado"] = 0;
            gvArticulosSolicitados.DataBind();
            foreach (GridViewRow fila in gvRemisiones.Rows)
            {
                if (fila.RowIndex == (int)Session["numFilaSeleccionada"])
                {
                    fila.BackColor = Color.LightGoldenrodYellow;
                }
                else
                {
                    fila.BackColor = Color.FromArgb(230, 230, 230);
                }
            }
            mpe_AsigProv.Hide();
        }
        protected void btn_AsigProv_Cancelar_Click(object sender, EventArgs e)
        {
            mpe_AsigProv.Hide();
        }

        protected void gvArticulosSolicitados_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (gvArticulosSolicitados.EditIndex != -1 && gvArticulosSolicitados.EditIndex == e.Row.RowIndex)
            {
            }
            else
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    int idArticuloSolicitud = EntityDataSourceExtensions.GetItemObject<solicitud_art_detail>(e.Row.DataItem).id;
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_art_detail articuloSolicitud = ctx.solicitud_art_details.Find(idArticuloSolicitud);
                    RadioButtonList rblEntregaSolicitud = (RadioButtonList)e.Row.FindControl("rblSiNoEntregadoSolicitud");
                    TextBox txtCantidadRecibida = (TextBox)e.Row.FindControl("txtCantidadRecibida");
                    TextBox txtObservRecep = (TextBox)e.Row.FindControl("txtObservRecep");
                    //NO SE PODRÁN CAMBIAR LOS ARTÍCULOS - ESTABLECIDO EL 05-02-15 - IMPLEMENTACIÓN 09-02-15 - IMPLEMENTACIÓN ANTES DE LA PRODUCCIÓN
                    //ImageButton imgBtnCambio = e.Row.FindControl("imgBtnCambiar") as ImageButton;


                    var ListaArticulosRelacionados = articuloSolicitud.remision_art_details.ToList();
                    if (ListaArticulosRelacionados != null && ListaArticulosRelacionados.Count > 0)
                    {
                        if (ListaArticulosRelacionados.Count == 1)
                        {
                            if (ListaArticulosRelacionados.FirstOrDefault().id_art_lic_recibido == articuloSolicitud.id_art_lic)
                            {
                                txtCantidadRecibida.Text = ListaArticulosRelacionados.FirstOrDefault().cantidad_recibida.ToString();
                                txtObservRecep.Text = ListaArticulosRelacionados.FirstOrDefault().observacion_recepcion.ToString();
                                rblEntregaSolicitud.SelectedIndex = 0;
                                //imgBtnCambio.Visible = false;
                            }
                        }
                        //NO SE PODRÁN CAMBIAR LOS ARTÍCULOS - ESTABLECIDO EL 05-02-15 - IMPLEMENTACIÓN 09-02-15 - IMPLEMENTACIÓN ANTES DE LA PRODUCCIÓN
                        //else
                        //{
                        //    txtCantidadRecibida.Text = "";
                        //    txtObservRecep.Text = ListaArticulosRelacionados.FirstOrDefault().observacion_recepcion.ToString();
                        //    rblEntregaSolicitud.SelectedIndex = 2;
                        //    imgBtnCambio.Visible = true;
                        //}
                    }
                    //bool requisitado = articuloSolicitud.checkRequisicion != null ? (bool)articuloSolicitud.checkRequisicion : false;
                    //if (!requisitado)
                    //bool requisitado = articuloSolicitud.checkRequisicion != null ? (bool)articuloSolicitud.checkRequisicion : false;
                    if (articuloSolicitud.checkRequisicion != null && !(bool)articuloSolicitud.checkRequisicion)
                    {
                        txtCantidadRecibida.Text = "";
                        txtCantidadRecibida.Enabled = false;
                        txtObservRecep.Text = ListaArticulosRelacionados.FirstOrDefault() != null ? ListaArticulosRelacionados.FirstOrDefault().observacion_recepcion.ToString() : articuloSolicitud.obserRequisicion;
                        rblEntregaSolicitud.SelectedIndex = 1;
                        //imgBtnCambio.Visible = false;
                    }
                    if (articuloSolicitud.checkRequisicion == null && articuloSolicitud.idProveedorAsignado == null)
                    {
                        txtCantidadRecibida.Text = "";
                        txtObservRecep.Text = "";
                        //imgBtnCambio.Visible = false;
                    }
                    int numItems = rblEntregaSolicitud.Items.Count;
                    for (int i = 0; i < numItems; i++)
                    {
                        rblEntregaSolicitud.Items[i].Value = rblEntregaSolicitud.Items[i].Value + "-" + e.Row.RowIndex.ToString();
                    }
                    if (articuloCambiado(idArticuloSolicitud))
                    {
                        e.Row.BackColor = Color.Salmon;
                    }
                    bool relacionadaDeAntemano = Session["relacionadaDeAntemano"] != null ? (bool)Session["relacionadaDeAntemano"] : false;
                    if (relacionadaDeAntemano)
                    {
                        try { rblEntregaSolicitud.Items.RemoveAt(2); }
                        catch (Exception excep) { }
                    }

                    //VERIRFICAR SI ES VISUALIZACIÓN
                    bool esVisualizacion = Session["EsVisualizacion"] != null ? (bool)Session["EsVisualizacion"] : false;
                    if (esVisualizacion)
                    {
                        rblEntregaSolicitud.Enabled = false;
                        txtCantidadRecibida.Enabled = false;
                        txtObservRecep.Enabled = false;
                    }
                }
            }
        }

        protected void ddlCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedIndex != 0)
            {
                //ADEMÁS, QUE CADA VEZ QUE CAMBIES UN ARTÍCULO, SE GUARDE, EVIDENTEMENTE, EL CAMBIO
                remisionGuardar(false);
            }
        }

        private void remisionGuardar(bool clickEnGuardar)
        {
            if (Session["idSolARemisionar"] != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
                int idRemision = Convert.ToInt32(Session["idRemisionSeleccionada"]);
                int idProveedor = Convert.ToInt32(ddlProveedor.SelectedValue);
                try
                {
                    //GUARDAR DATOS DE LA REMISIÓN
                    remision remisionActual = ctx.remision.Find(idRemision);
                    if (remisionActual != null)
                    {
                        remisionActual.folio_remision = txtFolioRemision.Text;
                        remisionActual.nombrePersona_recepcion = txtNombreRecepcion.Text;
                        remisionActual.observaciones_recepcion = txtObservRecepcion.Text;
                        //nuevaGuardia.horaInicial = new TimeSpan(ddlHoraInicio_Hora.SelectedIndex, ddlHoraInicio_Minuto.SelectedIndex, 0);
                        DateTime fechaEmision = new DateTime();
                        if (DateTime.TryParse(txtFechaEmision.Text, out fechaEmision))
                        {
                            remisionActual.fecha_De_Emision = fechaEmision;
                        }
                        DateTime fecha = new DateTime();
                        if (DateTime.TryParse(txtFechaRecep.Text, out fecha))
                        {
                            int Hora = Convert.ToInt32(ddlHoraRecep.SelectedValue);
                            int Minuto = Convert.ToInt32(ddlMinRecep.SelectedValue);
                            DateTime fechaRecepcion = new DateTime(fecha.Year, fecha.Month, fecha.Day, Hora, Minuto, 0);
                            remisionActual.fecha_recepcion = fechaRecepcion;
                            TimeSpan horaEntrega = new TimeSpan(Hora,Minuto, 0);
                            remisionActual.hora_recepcion = horaEntrega;
                        }

                        //GUARDAR DATOS DE LOS ARTÍCULOS
                        foreach (GridViewRow fila in gvArticulosSolicitados.Rows)
                        {
                            if (fila.RowType == DataControlRowType.DataRow)
                            {
                                int idArticuloSolicitud = Convert.ToInt32(gvArticulosSolicitados.DataKeys[fila.DataItemIndex].Value);

                                RadioButtonList entregado = (RadioButtonList)fila.FindControl("rblSiNoEntregadoSolicitud");
                                TextBox txtCantidadRecibida = (TextBox)fila.FindControl("txtCantidadRecibida");
                                TextBox txtObservRecep = (TextBox)fila.FindControl("txtObservRecep");
                                if (entregado != null)
                                {
                                    solicitud_art_detail articuloSolicitud = ctx.solicitud_art_details.Find(idArticuloSolicitud);

                                    ListItem itemSeleccionado = entregado.SelectedItem;
                                    if (itemSeleccionado != null)
                                    {
                                        string identificador = itemSeleccionado.Value;
                                        string opcion = identificador.Substring(0, 1);
                                        int numOpc = Convert.ToInt32(opcion);

                                        string nFila = identificador.Substring(2);
                                        int numFila = Convert.ToInt32(nFila);
                                        switch (numOpc)
                                        {
                                            case 1://SI
                                                {
                                                    //CHECAR SI YA TENÍA ARTÍCULOS RELACIONADOS EN LA REMISIÓN DE ANTEMANO
                                                    if (articuloSolicitud.remision_art_details != null && articuloSolicitud.remision_art_details.Count > 0)
                                                    {
                                                        //CHECAR SI ES UN SÓLO ARTÍCULO RELACIONADO
                                                        if (articuloSolicitud.remision_art_details.Count == 1)
                                                        {
                                                            remision_art_details articuloRemision = ctx.remision_art_details.Find(articuloSolicitud.remision_art_details.FirstOrDefault().id);
                                                            if (articuloRemision != null && articuloSolicitud.id_art_lic == articuloRemision.id_art_lic_recibido)
                                                            {
                                                                //ES EL MISMO ARTÍCULO, POR LO QUE SE PUEDE ACTUALIZAR DIRECTAMENTE
                                                                decimal cantidadRecibida = 0;
                                                                try
                                                                {
                                                                    cantidadRecibida = Convert.ToDecimal(txtCantidadRecibida.Text);
                                                                }
                                                                catch (Exception excep)
                                                                {
                                                                }
                                                                articuloRemision.cantidad_recibida = cantidadRecibida;
                                                                articuloRemision.observacion_recepcion = txtObservRecep.Text;
                                                                articuloRemision.id_remision = idRemision;
                                                                articuloRemision.fechaRegistro = DateTime.Now;
                                                            }
                                                            else
                                                            {
                                                                //SÓLO TIENE UN ARTÍCULO RELACIONADO, PERO NO ES EL MISMO (PUEDE SER OTRA PRESENTACIÓN, ASÍ QUE NO SE CAMBIARÁ AQUÍ)
                                                            }
                                                        }
                                                        else
                                                        {
                                                            //NO PASA NADA, PUESTO QUE SI HAY MÁS DE UNO O NO ES EL MISMO ARTÍCULO, DENTRO DEL PROPIO CONTROL DE INTERCAMBIO SE GUARDA LA INFORMACIÓN
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //NO TENÍA ALGÚN ARTÍCULO RELACIONADO, ASÍ QUE SE CREA PARA LA REMISIÓN
                                                        remision_art_details nuevoArticuloRemision = new remision_art_details();
                                                        decimal cantidadRecibida = 0;
                                                        try
                                                        {
                                                            cantidadRecibida = Convert.ToDecimal(txtCantidadRecibida.Text);
                                                        }
                                                        catch (Exception excep)
                                                        {
                                                        }
                                                        nuevoArticuloRemision.cantidad_recibida = cantidadRecibida;
                                                        nuevoArticuloRemision.observacion_recepcion = txtObservRecep.Text;
                                                        nuevoArticuloRemision.id_remision = idRemision;
                                                        nuevoArticuloRemision.fechaRegistro = DateTime.Now;
                                                        nuevoArticuloRemision.idArtSolRelacionado = articuloSolicitud.id;
                                                        nuevoArticuloRemision.solicitud_art_details = articuloSolicitud;
                                                        nuevoArticuloRemision.id_art_lic_recibido = articuloSolicitud.id_art_lic;
                                                        //ctx.SaveChanges();
                                                        articuloSolicitud.remision_art_details.Add(nuevoArticuloRemision);
                                                        ctx.SaveChanges();
                                                    }
                                                    articuloSolicitud.checkRequisicion = true;
                                                    articuloSolicitud.idProveedorAsignado = idProveedor;
                                                    ctx.SaveChanges();
                                                }
                                                break;
                                            case 2://NO FUE ENTREGADO
                                                {
                                                    //BORRAR ARTÍCULOS ANTES REMISIONADOS
                                                    if (articuloSolicitud.remision_art_details != null && articuloSolicitud.remision_art_details.Count > 0)
                                                    {
                                                        var listaArticuloRelacionadosEnRemision = articuloSolicitud.remision_art_details.ToList();
                                                        foreach (remision_art_details articuloRemision in listaArticuloRelacionadosEnRemision)
                                                        {
                                                            ctx.remision_art_details.Remove(articuloRemision);
                                                        }
                                                    }
                                                    articuloSolicitud.checkRequisicion = false;
                                                    articuloSolicitud.obserRequisicion = txtObservRecep.Text;
                                                    articuloSolicitud.idProveedorAsignado = idProveedor;
                                                    ctx.SaveChanges();
                                                }
                                                break;
                                            case 3://OTRO ARTÍCULO
                                                {
                                                    //'SI FUE ENTREGADO', PERO CON OTRO ARTÍCULO
                                                    articuloSolicitud.checkRequisicion = true;
                                                    articuloSolicitud.idProveedorAsignado = idProveedor;
                                                    ctx.SaveChanges();
                                                }
                                                break;
                                            case 4://PARA OTRO PROVEEDOR
                                                {
                                                    //BORRAR ARTÍCULOS ANTES REMISIONADOS
                                                    if (articuloSolicitud.remision_art_details != null && articuloSolicitud.remision_art_details.Count > 0)
                                                    {
                                                        var listaArticuloRelacionadosEnRemision = articuloSolicitud.remision_art_details.ToList();
                                                        foreach (remision_art_details articuloRemision in listaArticuloRelacionadosEnRemision)
                                                        {
                                                            ctx.remision_art_details.Remove(articuloRemision);
                                                        }
                                                    }
                                                    articuloSolicitud.checkRequisicion = null;
                                                    articuloSolicitud.idProveedorAsignado = null;
                                                    ctx.SaveChanges();
                                                }
                                                break;
                                            default:
                                                {
                                                    //BORRAR ARTÍCULOS ANTES REMISIONADOS
                                                    if (articuloSolicitud.remision_art_details != null && articuloSolicitud.remision_art_details.Count > 0)
                                                    {
                                                        var listaArticuloRelacionadosEnRemision = articuloSolicitud.remision_art_details.ToList();
                                                        foreach (remision_art_details articuloRemision in listaArticuloRelacionadosEnRemision)
                                                        {
                                                            ctx.remision_art_details.Remove(articuloRemision);
                                                        }
                                                    }
                                                    articuloSolicitud.checkRequisicion = null;
                                                    articuloSolicitud.idProveedorAsignado = null;
                                                    ctx.SaveChanges();
                                                }
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                        ctx.SaveChanges();
                        if (clickEnGuardar)
                        {
                            Session["CambiosGuardados"] = true;
                            lbl_msj.Text = "Cambios guardados satisfactoriamente";
                            mpe_msj.Show();
                            remisionLimpiar();
                        }
                    }

                }
                catch (Exception ex)
                {
                    lbl_msj.Text = "Error. Problema al guardar la remisión, favor de comunciarse a la oficina de Desarrollo de Aplicaciones de la SSP a la ext. 8000. Disculpe las molestias";
                    mpe_msj.Show();
                }
            }
        }
        private bool articuloCambiado(int idArticuloSolicitud)
        {
            bool esArticuloCambiado = false;
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_art_detail articuloSolicitud = ctx.solicitud_art_details.Find(idArticuloSolicitud);
            if (articuloSolicitud != null)
            {
                //Verificar si es un artículo cambiado
                if (articuloSolicitud.remision_art_details != null)
                {
                    var listaArticulosRelacionados = articuloSolicitud.remision_art_details.ToList();
                    if (listaArticulosRelacionados.Count > 0)
                    {
                        if (listaArticulosRelacionados.Count == 1)
                        {
                            //Si tiene un artículo relacionado, verificar si es el mismo artículo (quiere decir que es el mismo artículo per-se, sólo reflejado en la remisión)
                            if (listaArticulosRelacionados.FirstOrDefault().id_art_lic_recibido != articuloSolicitud.id_art_lic)
                            {
                                //El artículo fue cambiado (aunque sea de presentación) así que se marca como cambiado
                                esArticuloCambiado = true;
                            }
                        }
                        else
                        {
                            //Tiene al menos 2 artículos relacionados...así que estrictamente fue cambiado
                            esArticuloCambiado = true;
                        }
                    }
                }
            }
            return esArticuloCambiado;
        }
        protected void rblSiNoEntregadoSolicitud_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Como corresponde a una solicitud que no ha sido relacionada con algún proveedor y sus categorías a surtir de antemano, cuando seleccione que "No" ha sido entregado el artículo
            //simplemente dejar el campo como nulo, ya que 'pueden' ser entregados por otros proveedores o por otro proveedor.

            ListItem itemSeleccionado = ((RadioButtonList)sender).SelectedItem;
            string identificador = itemSeleccionado.Value;
            string opcion = identificador.Substring(0, 1);
            int numOpc = Convert.ToInt32(opcion);

            string nFila = identificador.Substring(2);
            int numFila = Convert.ToInt32(nFila);
            GridViewRow fila = gvArticulosSolicitados.Rows[numFila];
            TextBox txtCantRecibida = fila.FindControl("txtCantidadRecibida") as TextBox;
            TextBox txtObservRecep = fila.FindControl("txtObservRecep") as TextBox;
            //NO SE PODRÁN CAMBIAR LOS ARTÍCULOS - ESTABLECIDO EL 05-02-15 - IMPLEMENTACIÓN 09-02-15 - IMPLEMENTACIÓN ANTES DE LA PRODUCCIÓN
            //ImageButton imgBtnCambio = fila.FindControl("imgBtnCambiar") as ImageButton;
            switch (numOpc)
            {
                case 1: //SÍ
                    {
                        txtCantRecibida.Enabled = true;
                        txtCantRecibida.Text = "";
                        txtObservRecep.Enabled = true;
                        txtObservRecep.Text = "";
                        //imgBtnCambio.Visible = false;
                    }
                    break;
                case 2:// NO
                    {
                        txtCantRecibida.Enabled = false;
                        txtCantRecibida.Text = "";
                        txtObservRecep.Enabled = true;
                        txtObservRecep.Text = "";
                        //imgBtnCambio.Visible = false;
                    }
                    break;
                case 3://OTRO ARTÍCULO
                    {
                        txtCantRecibida.Enabled = false;
                        txtCantRecibida.Text = "";
                        txtObservRecep.Enabled = false;
                        txtObservRecep.Text = "";
                        //imgBtnCambio.Visible = true;
                    }
                    break;
                case 4://OTRO PROVEEDOR
                    {
                        txtCantRecibida.Enabled = false;
                        txtCantRecibida.Text = "";
                        txtObservRecep.Enabled = false;
                        txtObservRecep.Text = "";
                        //imgBtnCambio.Visible = false;
                    }
                    break;
                default: break;
            }
        }
        protected void gvArticulosSolicitados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CambiarArticulo")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    lanzarVentanaReemplazo((int)gvArticulosSolicitados.DataKeys[nrow].Value);
                }
            }
        }
        private void lanzarVentanaReemplazo(int idArticulo)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_art_detail articulo = ctx.solicitud_art_details.Find(idArticulo);
            lblReem_Descripcion.Text = articulo.cat_licitacion.descripcion;
            lblReem_Cantidad.Text = articulo.cantidad.ToString();
            lblReem_UM.Text = articulo.cat_licitacion.medida.unidad_medida;
            lblReem_Observ.Text = articulo.observacion;
            mpe_ReemplazoArticulo.Show();
        }

        #region COMPORTAMIENTO - BOTONES
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            remisionGuardar(true);
        }
        protected void btnGuardarYFinalizar_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaFinalizacion.Show();
        }
        protected void btn_ConfirmarFinalizacion_Click(object sender, EventArgs e)
        {
            //Guardar la finalización de la remisión (marcarla como finalizada)
            int idSolicitud = Convert.ToInt32(Session["idSolARemisionar"]);
            int idRemision = Convert.ToInt32(Session["idRemisionSeleccionada"]);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_proveedores relSolProvActual = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idRemision == idRemision).FirstOrDefault();
            if (relSolProvActual != null)
            {
                relSolProvActual.finalizado = true;
                ctx.SaveChanges();
            }
            mpe_ConfirmaFinalizacion.Hide();
            remisionGuardar(true);
            List<DatoRemision> ListaRemisiones = (List<DatoRemision>)Session["ListaDeRemisiones"];
            DatoRemision remision = ListaRemisiones.Where(r => r.idRemision == relSolProvActual.idRemision).FirstOrDefault();
            if (remision != null)
            {
                DatoRemision nuevoDatoRem = new DatoRemision();
                nuevoDatoRem.id = relSolProvActual.id;
                nuevoDatoRem.idProveedor = relSolProvActual.idProveedor;
                nuevoDatoRem.NombreProveedor = relSolProvActual.cat_proveedores.nombre;
                nuevoDatoRem.RazonSocial = relSolProvActual.cat_proveedores.razonSocial;
                nuevoDatoRem.idRemision = relSolProvActual.idRemision;
                nuevoDatoRem.Remisionado = relSolProvActual.idRemision != null;
                nuevoDatoRem.Finalizado = relSolProvActual.finalizado;
                nuevoDatoRem.RelacionadoDAntemano = relSolProvActual.relacionadoDAntemano;
                ListaRemisiones.Remove(remision);
                ListaRemisiones.Add(nuevoDatoRem);
                DatoRemision datoCreador = ListaRemisiones.Find(dr => dr.id == -1);
                if (datoCreador != null)
                {
                    ListaRemisiones.Remove(datoCreador);
                    ListaRemisiones.Add(datoCreador);
                }
                gvRemisiones.DataSource = ListaRemisiones;
                gvRemisiones.DataBind();
                Session["ListaDeRemisiones"] = ListaRemisiones.ToList();
            }
        }
        protected void btn_CancelarFinalizacion_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaFinalizacion.Hide();
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            if (Session["CambiosGuardados"] != null && (bool)Session["CambiosGuardados"])
            {
                Response.Redirect("~/OfAlmacen/BandejaRemisiones.aspx");
            }
            else
            {
                mpe_ConfirmaFinalizacion.Show();
            }
        }
        protected void btn_ConfirmarSalida_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/OfAlmacen/BandejaRemisiones.aspx");
        }

        protected void btn_CancelarSalida_Click(object sender, EventArgs e)
        {
            mpe_ConfirmaSalida.Hide();
        }
        #endregion

        #region MÉTODOS - COMPLEMENTARIOS
        protected void setearHoras()
        {
            string pre;
            ListItem item;
            for (int i = 0; i <= 23; i++)
            {
                pre = "";
                if (i < 10)
                    pre = "0";
                item = new ListItem(pre + i.ToString());
                ddlHoraRecep.Items.Add(item);

            }
            for (int i = 0; i <= 59; i++)
            {
                pre = "";
                if (i < 10)
                    pre = "0";
                item = new ListItem(pre + i.ToString());
                ddlMinRecep.Items.Add(item);
            }
            ddlHoraRecep.DataBind();
            ddlMinRecep.DataBind();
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
        #endregion

        
    }
}