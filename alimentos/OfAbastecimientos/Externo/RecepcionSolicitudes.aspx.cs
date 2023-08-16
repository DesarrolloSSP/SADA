using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Data.Objects;
using alimentos.Reportes;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Configuration;

namespace alimentos.OfAbastecimientos
{
    public partial class RecepcionSolicitudes : System.Web.UI.Page
    {
        //Prueba 
        //Prueab2
        alimentacionEntities ctx = new alimentacionEntities();
        //alsssffddd
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
        private int numColVerReporte = 16;
        private int numColRevisar = 17;
        private int numColCambiarEstatus = 18;
        private int numColAceptarCancelar = 19;
        //kkkk
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mostrarDefault();
                LlenarUsuarios();
                string sUsuarioActual = System.Web.Security.Membership.GetUser().UserName;
                if (sUsuarioActual == "esolano")
                {
                    chkMispedidos.Checked = true;
                    chkMispedidos.Enabled = false;
                    filtradoGridView();
                }
            }
        }

        protected void mostrarDefault()
        {
            int idAcuerdoActual = AdministrarAcuerdos.GetIdAcuerdoActual();
            hfIdAcuerdoActual.Value = idAcuerdoActual.ToString();
            Session["NombreUsuario"] = null;
            Session["idUsuario"] = null;
            //Session["cargoUsuario"] = AdministrarPersonas.CargoValidadorAbast;
            Session["cargoUsuario"] = User.IsInRole(AdministrarPersonas.CargoValidadorAbast) ? AdministrarPersonas.CargoValidadorAbast : AdministrarPersonas.CargoAdmonAbast;            
            DDLStatus.SelectedIndex = 0;
            //edsSolicitud.Where = "it.tipoStatus.id==10 OR it.tipoStatus.id==12 OR it.tipoStatus.id==5 OR it.tipoStatus.id==7 OR it.tipoStatus.id==8 OR it.tipoStatus.id==6";
            edsSolicitud.DataBind();
            GVSolicitudes.DataBind();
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
        protected bool solicitudCreadaEnGuardia(int idSolicitud)
        {
            if (idSolicitud != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitud != null && solicitud.realizadoEnGuardia != null)
                {
                    return (bool)solicitud.realizadoEnGuardia;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        protected void comportamientoBotones(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            solicitud_articulos solicitud = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem);
            ImageButton boton = (ImageButton)fila.FindControl("imgBtnModificarStatus");
            AdministrarEstatus addorStatus = new AdministrarEstatus();
            if (boton != null)
            {
                boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, Session["cargoUsuario"].ToString(), true, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1);     //CAPTURADA Y VALIDADA

            }
            boton = (ImageButton)fila.FindControl("imgBtnRevisar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeValidarse(idStatus, Session["cargoUsuario"].ToString());
            }
            boton = (ImageButton)fila.FindControl("imgBtnReporte");
            if (boton != null)
            {
                boton.Visible = !administrador.PuedeValidarse(idStatus, Session["cargoUsuario"].ToString());
            }
            boton = (ImageButton)fila.FindControl("btnEspecificarEntrega");
            if (boton != null)
            {
                boton.Visible = idStatus == (int)AdministrarEstatus.Estatus.Entregada_Incompleta;
            }
            boton = (ImageButton)fila.FindControl("btnCambiarAcuerdo");
            if (boton != null)
            {
                int idAcuerdoActual = int.Parse(hfIdAcuerdoActual.Value);
                boton.Visible = solicitud.idAcuerdo != idAcuerdoActual;
            }
        }
        protected void comportamientoColores(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            int rojo; int verde; int azul;
            administrador.getColorDeEstatus(idStatus, out rojo, out verde, out azul);
            Label lblStatus = (Label)fila.FindControl("lblStatus");
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
        }
        protected void GVSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                if (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex)
                {
                    AdministrarEstatus addor = new AdministrarEstatus();

                    DropDownList ddlCambiaStatus = (DropDownList)e.Row.FindControl("GVDDLStatus");
                    int idStatus = (int)solicitudActual.status;
                    ddlCambiaStatus.Items.Clear();
                    AdministrarEstatus addorStatus = new AdministrarEstatus();
                    ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, Session["cargoUsuario"].ToString(), true, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                    ddlCambiaStatus.DataBind();
                    ddlCambiaStatus.Items.FindByValue(idStatus.ToString()).Selected = true;

                }
                else
                    if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    AdministrarEstatus addor = new AdministrarEstatus();
                    //solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    comportamientoBotones((int)solicitudActual.status, addor, e.Row);
                    comportamientoColores((int)solicitudActual.status, addor, e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow || (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex))
                {
                    HashSet<int> ids = new HashSet<int>();
                    Label lblProveedoresSolicitud = (Label)e.Row.FindControl("lblProveedoresSolicitud");
                    if (lblProveedoresSolicitud != null)
                    {

                        var catsSol = solicitudActual.solicitud_art_details.Select(d => d.cat_licitacion.tipo_cat).OrderBy(c => c.tipocategoria).GroupBy(d => d.idtipocategoria, (k, c) => new
                        {
                            id = k,
                            categoria = c.Select(cat => cat.tipocategoria)
                        }).ToList();

                        //if (solicitudActual.solicitud_proveedores.Count == 0)
                        //{
                        //    lblProveedoresSolicitud.Text = "-SIN ASIGNAR-";
                        //}
                        //else
                        {
                            string[] Nomenclatura = new string[] { "", "A", "C", "D", "F", "P", "", "", "", "Ag", "T" };
                            List<string> Provs = new List<string>();
                            lblProveedoresSolicitud.Text = "<ul>";
                            string texto = "";
                            foreach (solicitud_proveedores solProv in solicitudActual.solicitud_proveedores.OrderBy(s => s.idProveedor).ToList())
                            {
                                if (!ids.Contains(solProv.idProveedor.Value))
                                {
                                    if (string.IsNullOrEmpty(texto))
                                    {
                                        texto = $"<li>{solProv.cat_proveedores.nombre}</li> [{(solProv.idCategoriaArticulo.HasValue ? Nomenclatura[solProv.idCategoriaArticulo.Value] : "")}";
                                        var cs = catsSol.Where(a => a.id == solProv.idCategoriaArticulo).FirstOrDefault();
                                        if (cs != null)
                                            catsSol.Remove(cs);
                                    }
                                    else
                                    {
                                        lblProveedoresSolicitud.Text += texto + "]";
                                        texto = $"<li>{solProv.cat_proveedores.nombre}</li> [{(solProv.idCategoriaArticulo.HasValue ? Nomenclatura[solProv.idCategoriaArticulo.Value] : "")}";
                                        var cs = catsSol.Where(a => a.id == solProv.idCategoriaArticulo).FirstOrDefault();
                                        if (cs != null)
                                            catsSol.Remove(cs);
                                    }
                                    ids.Add(solProv.idProveedor.Value);
                                }
                                else
                                {
                                    texto += $";{(solProv.idCategoriaArticulo.HasValue ? Nomenclatura[solProv.idCategoriaArticulo.Value] : "")}";
                                    var cs = catsSol.Where(a => a.id == solProv.idCategoriaArticulo).FirstOrDefault();
                                    if (cs != null)
                                        catsSol.Remove(cs);
                                }
                            }
                            if (!string.IsNullOrEmpty(texto))
                            {
                                lblProveedoresSolicitud.Text += texto + "]";
                                texto = "";
                            }
                            //Verificar si existen algunas categorías sin asignar
                            foreach (var c in catsSol)
                            {
                                texto += $"{Nomenclatura[c.id]};";
                            }
                            if (!string.IsNullOrEmpty(texto))
                                texto = $"<li><i><b>SIN ASIGNAR:</b></i>[{texto}]</li>";
                            texto = Regex.Replace(texto, @";\]", "]");
                            lblProveedoresSolicitud.Text += texto + "</ul>";
                        }
                    }
                    //ESPECIFICAR
                    Label lblDetalleEstatus = (Label)e.Row.FindControl("lblDetalleEstatus");
                    if (lblDetalleEstatus != null)
                    {
                        //REVISAR SI LA SOLICITUD TIENE EL ESTATUS DE ENTREGADA PARCIAL
                        if (solicitudActual.status == (int)AdministrarEstatus.Estatus.Entregada_Incompleta)
                        {
                            //COLOCAR SI LA ENTREGA TUVO ANOMALÍAS Y CUÁLES CONCEPTOS TIENEN 
                            List<solicitud_proveedores> solProvs = solicitudActual.solicitud_proveedores.ToList();
                            if (solProvs.Count > 0)
                            {
                                lblDetalleEstatus.Text = $"<b>ENTREGA PARCIAL:</b>";
                                string detalle = "";
                                var lista = solProvs.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE && s.fueEntregadoTotalmente == false).Count();
                                if (lista > 0)
                                    detalle += $"ABARROTES| ";
                                lista = solProvs.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES && s.fueEntregadoTotalmente == false).Count();
                                if (lista > 0)
                                    detalle += $"CARNES| ";
                                lista = solProvs.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES && s.fueEntregadoTotalmente == false).Count();
                                if (lista > 0)
                                    detalle += $"DESECHABLES| ";
                                lista = solProvs.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS && s.fueEntregadoTotalmente == false).Count();
                                if (lista > 0)
                                    detalle += $"FRUTAS Y VERDURAS| ";
                                lista = solProvs.Where(s => s.fueEntregadoTotalmente == true).Count();
                                if (string.IsNullOrEmpty(detalle) && lista == 0)
                                {
                                    detalle = "<i>INFO. NO CAPTURADA</i>";
                                }
                                else if (string.IsNullOrEmpty(detalle) && lista > 0)
                                {
                                    detalle = "<i>CAMBIAR ESTATUS (ENTREGADA)</i>";
                                }
                                lblDetalleEstatus.Text += detalle;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ReporteSolicitud")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('~/Reportes/ReporteSolicitud.aspx');", true);
                    Response.Redirect("~/Reportes/ReporteSolicitud.aspx");
                }
            }
            else if (e.CommandName == "RevisarSolicitud")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    int idSolicitud = (int)GVSolicitudes.DataKeys[nrow].Value;
                    if (ctx.solicitud_articulos.Find(idSolicitud).status == (int)AdministrarEstatus.Estatus.Revisada_Por_Almacen)
                    {
                        //Mandar a VISUALIZARLA
                        Session["idSolicitud"] = idSolicitud;
                        Session["TipoVisualizacion"] = VisualizarSolicitud.TipoVisualizacion.RevisionAbastecimientos;
                        Response.Redirect("~/Reportes/VisualizarSolicitud.aspx");
                    }
                    else
                    {
                        //Mandar a REVISARLA
                        //Session["idSolicitud"] = idSolicitud;
                        //Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Revision;
                        //Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitud.aspx");
                        int idSol = (int)GVSolicitudes.DataKeys[nrow].Value;
                        int idAcuerdo = ctx.solicitud_articulos.Where(s => s.id == idSol && s.idAcuerdo.HasValue).Select(s => s.idAcuerdo.Value).FirstOrDefault();
                        Session["idSolicitud"] = idSol;
                        Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Revision;
                        if (idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
                            Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitudesPlatillos.aspx");
                        else
                            Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitud.aspx");
                    }
                }
            }
            else if (e.CommandName == "ModificarStatus")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {

                    GVSolicitudes.EditIndex = nrow;
                    //GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 120;
                    Session["idSolicitudEstatus"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    filtradoGridView();
                    GVvisibilidadcolumnas(false);
                }
            }
            else if (e.CommandName == "CambiarAcuerdo")
            {
                //Mostrar mensaje de que no hay vuelta atrás (ya no figurará en costeos)
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    int idSolicitud = (int)GVSolicitudes.DataKeys[nrow].Value;
                    alimentacionEntities ctx = new alimentacionEntities();
                    var datosSolicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).Select(s => new { idSol = s.id, s.folio, s.idAcuerdo, acuerdo = s.cat_acuerdo.descripcion }).FirstOrDefault();
                    lblMsjAcuerdo.Text = $"La solicitud con folio <b>{datosSolicitud.folio}</b> cuenta actualmente con el acuerdo <b>{datosSolicitud.acuerdo}</b>, al cambiarla al acuerdo más reciente dejará de estar disponible en los costeos e informes del acuerdo previo. ¿Desea continuar?";
                    hfIDSolicitudCA.Value = datosSolicitud.idSol.ToString();
                    mpeCambiarAcuerdo.Show();
                }


            }
            else if (e.CommandName == "EspecificarEntrega")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {

                    //Obtener el ID de la solicitud
                    int idSolicitud = (int)GVSolicitudes.DataKeys[nrow].Value;

                    alimentacionEntities ctx = new alimentacionEntities();
                    //Obtener los registros de relación de prov con categoria y sus estatus
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == idSolicitud).FirstOrDefault();
                    if (solicitud != null)
                    {
                        idSol.Value = idSolicitud.ToString();
                        //Llenar el mpeEspecif con ellos
                        bool mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).Count() > 0;
                        var proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).FirstOrDefault();
                        lbl_EE_Categoria1.Text = "<b>ABARROTES</b>";
                        lbl_EE_Proveedor1.Text = mostrarListaProv ? proveedor_categoria != null && proveedor_categoria.cat_proveedores != null ? proveedor_categoria.cat_proveedores.nombre : "-SIN PROVEEDOR-" : "<b>SIN ARTÍCULOS</b>";
                        rblEE1.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        if (proveedor_categoria != null)
                        {
                            if (proveedor_categoria.fueEntregadoTotalmente.HasValue)
                                rblEE1.SelectedValue = proveedor_categoria.fueEntregadoTotalmente == true ? "1" : "0";
                            else
                                rblEE1.ClearSelection();
                        }
                        //chbxEntregadoCompleto1.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        //chbxEntregadoCompleto1.Checked = proveedor_categoria != null && proveedor_categoria.fueEntregadoTotalmente == true;
                        //Llenar el mpeEspecif con ellos
                        mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Count() > 0;
                        proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                        lbl_EE_Categoria2.Text = "<b>FRUTAS Y VERDURAS</b>";
                        lbl_EE_Proveedor2.Text = mostrarListaProv ? proveedor_categoria != null && proveedor_categoria.cat_proveedores != null ? proveedor_categoria.cat_proveedores.nombre : "-SIN PROVEEDOR-" : "<b>SIN ARTÍCULOS</b>";
                        rblEE2.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        if (proveedor_categoria != null)
                        {
                            if (proveedor_categoria.fueEntregadoTotalmente.HasValue)
                                rblEE2.SelectedValue = proveedor_categoria.fueEntregadoTotalmente == true ? "1" : "0";
                            else
                                rblEE2.ClearSelection();
                        }//chbxEntregadoCompleto2.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        //chbxEntregadoCompleto2.Checked = proveedor_categoria != null && proveedor_categoria.fueEntregadoTotalmente == true;
                        //Llenar el mpeEspecif con ellos
                        mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Count() > 0;
                        proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                        lbl_EE_Categoria3.Text = "<b>DESECHABLES</b>";
                        lbl_EE_Proveedor3.Text = mostrarListaProv ? proveedor_categoria != null && proveedor_categoria.cat_proveedores != null ? proveedor_categoria.cat_proveedores.nombre : "-SIN PROVEEDOR-" : "<b>SIN ARTÍCULOS</b>";
                        rblEE3.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        if (proveedor_categoria != null)
                        {
                            if (proveedor_categoria.fueEntregadoTotalmente.HasValue)
                                rblEE3.SelectedValue = proveedor_categoria.fueEntregadoTotalmente == true ? "1" : "0";
                            else
                                rblEE3.ClearSelection();
                        }//chbxEntregadoCompleto3.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        //chbxEntregadoCompleto3.Checked = proveedor_categoria != null && proveedor_categoria.fueEntregadoTotalmente == true;
                        //Llenar el mpeEspecif con ellos
                        mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Count() > 0;
                        proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                        lbl_EE_Categoria4.Text = "<b>CARNES</b>";
                        lbl_EE_Proveedor4.Text = mostrarListaProv ? proveedor_categoria != null && proveedor_categoria.cat_proveedores != null ? proveedor_categoria.cat_proveedores.nombre : "-SIN PROVEEDOR-" : "<b>SIN ARTÍCULOS</b>";
                        rblEE4.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        if (proveedor_categoria != null)
                        {
                            if (proveedor_categoria.fueEntregadoTotalmente.HasValue)
                                rblEE4.SelectedValue = proveedor_categoria.fueEntregadoTotalmente == true ? "1" : "0";
                            else
                                rblEE4.ClearSelection();
                        }//chbxEntregadoCompleto4.Visible = mostrarListaProv && proveedor_categoria != null && proveedor_categoria.cat_proveedores != null;
                        //chbxEntregadoCompleto4.Checked = proveedor_categoria != null && proveedor_categoria.fueEntregadoTotalmente == true;
                        //Mostrarlos
                        lblEEAdvertencia.Text = "";
                        mpeEspecifEntrega.Show();
                    }
                }
            }
        }
        protected void lnkbtnActualizar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.UpdateRow(GVSolicitudes.EditIndex, false);
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            //GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }

        protected void lnkbtnCancelar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            //GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }
        protected void filtradoGridView()
        {
            string missolicitudes="";
            if (chkMispedidos.Checked)
            {
                missolicitudes = " AND (it.userName=='" + Context.User.Identity.Name + "')";
            }
            else
            {
                if (ddlusuarios.SelectedValue == "0")
                {
                    missolicitudes = " AND (it.userName like '%%')";
                }
                else
                { 
                missolicitudes = " AND (it.userName=='" + ddlusuarios.SelectedValue + "')";
                }
            }
            if (DDLStatus.SelectedIndex != 0)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                int idStatus = (int.Parse(DDLStatus.SelectedValue));
                //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, Session["cargoUsuario"].ToString(), true, false).Count > 1);     //CAPTURADA Y VALIDADA
                edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE '" + txtFiltroDestino.Text + "%')" + missolicitudes;
            }
            else
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                //GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
                //edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.tipoStatus.id==10 OR it.tipoStatus.id==12 OR it.tipoStatus.id==5 OR it.tipoStatus.id==7 OR it.tipoStatus.id==8 OR it.tipoStatus.id==6) "+
                //    "AND (it.delegaciones.delegacion LIKE '%"+txtFiltroDestino.Text+"%')";
                edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') " + "AND (it.delegaciones.delegacion LIKE '%" + txtFiltroDestino.Text + "%')" + missolicitudes;
            }
            //GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }
        protected void GVvisibilidadcolumnas(bool x)
        {
            GVSolicitudes.Columns[numColVerReporte].Visible = x;
            GVSolicitudes.Columns[numColRevisar].Visible = x;
            //GVSolicitudes.Columns[numColCambiarEstatus].Visible = x;
        }

        protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }
        protected void GVSolicitudes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = GVSolicitudes.Rows[e.RowIndex];
            //solicitud_articulos solSeleccionada = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_articulos>(fila.DataItem);
            int idSolicitud = Convert.ToInt32(e.Keys["id"]);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitudActual = ctx.solicitud_articulos.Find(idSolicitud);
            DropDownList ddlCambioStatus = (DropDownList)fila.FindControl("GVDDLStatus");
            int idEstatusNuevo = Convert.ToInt32(ddlCambioStatus.SelectedValue);
            int idEstatusActual = Convert.ToInt32(solicitudActual.status);
            e.NewValues["status"] = idEstatusNuevo;
            if (idEstatusActual == (int)AdministrarEstatus.Estatus.Enviada_A_Provedor)
            {
                /*Verificar:
                 1.- Que si tiene al menos una remisión creada, no sea posible cambiar el estatus
                 */

                if (solicitudActual != null)
                {
                    //Verificar que no tenga alguna remisión creada
                    if (solicitudActual.solicitud_proveedores != null && solicitudActual.solicitud_proveedores.Count > 0)
                    {
                        //Ya existe algo relacionado, hay que ver sólo que tenga al menos una remisión creada
                        var listaRelSolProv = from listaRelSol in solicitudActual.solicitud_proveedores
                                              where listaRelSol.idRemision.HasValue
                                              select listaRelSol;
                        if (listaRelSolProv != null && listaRelSolProv.Count() > 0)
                        {
                            //Existe, por lo que no podrá cambiarse el estatus
                            e.NewValues["status"] = idEstatusActual;
                            lbl_msj.Text = "No se implementó el cambio puesto que la solicitud ya se encuentra siendo remisionada actualmente, el cambio de estatus lo determinará de forma automática el sistema.";
                            mpe_msj.Show();
                        }
                    }
                }

            }
            if (idEstatusNuevo == (int)AdministrarEstatus.Estatus.Enviada_A_Provedor || idEstatusNuevo == (int)AdministrarEstatus.Estatus.Entregada_Incompleta)
            {
                //Colocarlos en NULL, ya que se debe especificar de forma obligatoria
                if (solicitudActual != null)
                {
                    List<solicitud_proveedores> rels = solicitudActual.solicitud_proveedores.ToList();
                    foreach (solicitud_proveedores rel in rels)
                    {
                        rel.fueEntregadoTotalmente = null;
                    }
                    ctx.SaveChanges();
                }
            }
            else if (idEstatusNuevo == (int)AdministrarEstatus.Estatus.Entregada)
            {
                //Actualizar los registros de Prov-Sol-Estatus
                if (solicitudActual != null)
                {
                    List<solicitud_proveedores> rels = solicitudActual.solicitud_proveedores.ToList();
                    foreach (solicitud_proveedores rel in rels)
                    {
                        rel.fueEntregadoTotalmente = true;
                    }
                    ctx.SaveChanges();
                }

            }
            //e.NewValues["status"] = ddlCambioStatus.SelectedValue;
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                e.NewValues["enuso"] = false;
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
        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            GVSolicitudes.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void GVSolicitudes_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVSolicitudes, e.Row, this, "ddlSelector");
            }
        }

        protected void txtFiltroFolio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void GVSolicitudes_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            int idSolicitud = (int)Session["idSolicitudEstatus"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
                addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitud, User.Identity.Name, null);
            if (GVSolicitudes.Rows.Count == 0 && GVSolicitudes.PageIndex != 0)
            {
                GVSolicitudes.PageIndex--;
            }
        }

        protected void txtFiltroCreadoPor_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_PageIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }
        protected void GVDDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.Cancelada).ToString())
            {
                lbl_msj.Text = "Advertencia: Al cancelar la solicitud el folio también será cancelado y no podrá reutilizar la solicitud. (Favor de especificar la razón en el recuadro de 'Observaciones').";
                mpe_msj.Show();
            }
        }
        protected void GVSolicitudes_Sorted(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaInicio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaFin_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }
        protected void ddlFiltroFechas_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void btnActualizarLista_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            //GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void btn_EE_Guardar_Click(object sender, EventArgs e)
        {
            //validar
            if (((rblEE1.Visible && GetValue(rblEE1) == true) || !rblEE2.Visible) && ((rblEE2.Visible && GetValue(rblEE2) == true) || !rblEE2.Visible) &&
                ((rblEE3.Visible && GetValue(rblEE3) == true) || !rblEE3.Visible) && ((rblEE4.Visible && GetValue(rblEE4) == true) || !rblEE4.Visible))
            {
                lblEEAdvertencia.Text = $"SI TODOS SON MARCADOS COMO ENTREGADOS, DEBE CAMBIAR EL ESTATUS DE LA SOLICITUD COMO 'ENTREGADA'";
                mpeEspecifEntrega.Show();
            }
            else
            {
                int idSolicitud = 0;
                int.TryParse(idSol.Value, out idSolicitud);
                if (idSolicitud > 0)
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos sol = ctx.solicitud_articulos.Find(idSolicitud);
                    if (sol != null)
                    {
                        //Actualizar los registros de entrega
                        solicitud_proveedores rel1 = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).FirstOrDefault();
                        if (rel1 != null)
                            rel1.fueEntregadoTotalmente = GetValue(rblEE1); // chbxEntregadoCompleto1.Checked;
                        solicitud_proveedores rel2 = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                        if (rel2 != null)
                            rel2.fueEntregadoTotalmente = GetValue(rblEE2); //  chbxEntregadoCompleto1.Checked;
                        solicitud_proveedores rel3 = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                        if (rel3 != null)
                            rel3.fueEntregadoTotalmente = GetValue(rblEE3); //  chbxEntregadoCompleto1.Checked;
                        solicitud_proveedores rel4 = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                        if (rel4 != null)
                            rel4.fueEntregadoTotalmente = GetValue(rblEE4); //  chbxEntregadoCompleto1.Checked;
                        ctx.SaveChanges();
                        filtradoGridView();
                        mpeEspecifEntrega.Hide();
                    }
                }
            }
        }
        private bool? GetValue(RadioButtonList rbl)
        {
            if (rbl.SelectedValue == "1")
                return true;
            if (rbl.SelectedValue == "0")
                return false;
            else return null;
        }

        protected void btn_EE_Cancelar_Click(object sender, EventArgs e)
        {
            mpeEspecifEntrega.Hide();
        }

        protected void btnGuardarCA_Click(object sender, EventArgs e)
        {
            int idSolicitud = int.Parse(hfIDSolicitudCA.Value);
            mpeCambiarAcuerdo.Hide();
            PasarSolicitudAlNuevoAcuerdo(idSolicitud);
            GVSolicitudes.DataBind();
        }
        /// <summary>
        /// VERSIÓN MEJORADA PUES PASA TODOS LOS ARTÍCULOS Y LOS MENÚS
        /// </summary>
        protected void PasarSolicitudAlNuevoAcuerdo(int idSolicitud)
        {
            int idAcuerdoActual = AdministrarAcuerdos.GetIdAcuerdoActual();
            alimentacionEntities ctx = new alimentacionEntities();
            //Por cada una de las solicitudes, pasar todos los artículos del acuerdo previo con nuevos artículos del acuerdo actual
            List<cat_licitacion> articulosAcuerdoActual = ctx.cat_licitacion.Where(a => a.idAcuerdo == idAcuerdoActual).ToList();
            List<cat_menu> menusAcuerdoActual = ctx.cat_menu.Where(a => a.idAcuerdo == idAcuerdoActual).ToList();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
            {
                string msjProceso = "";
                try
                {
                    //ctx = new alimentacionEntities();
                    if (solicitud != null)
                    {
                        bool anomalia = false;
                        if (solicitud.idAcuerdo != idAcuerdoActual)
                        {
                            foreach (solicitud_art_detail solArt in solicitud.solicitud_art_details.ToList())
                            {
                                //Revisar si hay una equivalencia de artículos y actualizarla
                                //cat_licitacion articuloEquivalente = ctx.cat_licitacion.Where(a => a.descripcion.Trim().Equals(solArt.cat_licitacion.descripcion.Trim())
                                //&& a.idAcuerdo == AdministrarAcuerdos.idAcuerdoActual).FirstOrDefault();
                                cat_licitacion articuloEquivalente = articulosAcuerdoActual.Where(a => Regex.Replace(Regex.Replace(a.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " ").Trim().ToLower().Equals(Regex.Replace(Regex.Replace(solArt.cat_licitacion.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " ").Trim().ToLower())
                                    || Regex.Replace(Regex.Replace(Regex.Replace(a.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " "), " ?(ECO|ECON)$", "").Trim().ToLower().Equals(Regex.Replace(Regex.Replace(solArt.cat_licitacion.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " ").Trim().ToLower())
                                    || Regex.Replace(Regex.Replace(a.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " ").Trim().ToLower().Equals(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(solArt.cat_licitacion.descripcion, @"((\s)*\.(\s)*)$", ""), @"\s{2,}", " "), " ?(ECO|ECON)$", ""), ",", ", ").Trim().ToLower())).FirstOrDefault();
                                if (articuloEquivalente != null)
                                {
                                    solArt.id_art_lic = articuloEquivalente.idarticulo;
                                    solArt.obserRequisicion = "Ant. gram.: " + solArt.articuloGramajeEnBruto;
                                    solArt.articuloGramajeEnBruto = articuloEquivalente.gramajeEnBruto;
                                    ctx.SaveChanges();
                                }
                                //En caso de que no, listarla y eliminar la relación
                                else
                                {
                                    msjProceso += $"ARTÍCULO NO ENCONTRADO: {solArt.id_art_lic};{solArt.cat_licitacion.descripcion};{solArt.articuloGramajeEnBruto};{solArt.uv};{solArt.cantidad};{solArt.observacion}<br/>";
                                    ctx.solicitud_art_details.Remove(solArt);
                                    ctx.SaveChanges();
                                    anomalia = true;
                                }
                            }
                            //Asignarle a la solicitud el nuevo acuerdo
                            if (solicitud.idMenuUtilizado.HasValue && solicitud.cat_menu.idAcuerdo != idAcuerdoActual)
                            {
                                //Pasar el menú a su equivalente del catálogo de menús del acuerdo 2020
                                cat_menu menu = menusAcuerdoActual.Where(m => Regex.Replace(m.descripcion, @"\s{2,}", " ").Trim().ToLower().Equals(Regex.Replace(solicitud.cat_menu.descripcion, @"\s{2,}", " ").Trim().ToLower()) &&
                                m.idAcuerdo == idAcuerdoActual).FirstOrDefault();
                                if (menu != null)
                                {
                                    solicitud.idMenuUtilizado = menu.idMenu;
                                    ctx.SaveChanges();
                                }
                                else
                                {
                                    msjProceso += $"MENÚ: {menu.descripcion} - NO ENCONTRADO<br/>";
                                    anomalia = true;
                                }
                            }
                            solicitud.status = (int)AdministrarEstatus.Estatus.Enviada_A_Provedor;
                            solicitud.idAcuerdo = idAcuerdoActual;
                            ctx.SaveChanges();
                            if (!anomalia)
                                msjProceso += $"PROCESO REALIZADO EXITOSAMENTE";
                        }
                        else
                        {
                            msjProceso += $"TIENE UN NUM DE ACUERDO DE ESTE AÑO<br/>";
                        }
                    }
                    else
                    {
                        msjProceso += $"SOLICITUD NO ENCONTRADA<br/>";
                    }
                }
                catch (Exception ex)
                {
                    msjProceso += $"ERROR EN EL PROCESO: {ex}<br/>";
                }
                lbl_msj.Text = msjProceso;
                mpe_msj.Show();
            }
        }
        protected void btnCancelarCA_Click(object sender, EventArgs e)
        {
            mpeCambiarAcuerdo.Hide();
        }

        protected void chkMispedidos_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMispedidos.Checked)
            {
                ddlusuarios.Enabled = false; 
            }
            else
            {
                ddlusuarios.Enabled = true;
            }
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void ddlusuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlusuarios.SelectedValue != "0")
            { 
               chkMispedidos.Enabled = false;
            }
            else
            {
               chkMispedidos.Enabled = true;
            }
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void LlenarUsuarios()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["AdmonUsers"].ConnectionString;
            SqlConnection conexion = new SqlConnection(connectionString);
            conexion.Open();
            SqlCommand cmd = new SqlCommand("sel_usuarios_solicitudes", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            ddlusuarios.DataSource = cmd.ExecuteReader();
            ddlusuarios.DataTextField = "userName";
            ddlusuarios.DataValueField = "userName";
            ddlusuarios.DataBind();
            conexion.Close();

        }

        protected void ddlusuarios_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }

        protected void chkMispedidos_CheckedChanged1(object sender, EventArgs e)
        {

        }
    }
}