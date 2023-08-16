using DLLalimentos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAbastecimientos.Retroactivo
{
    public partial class AsignacionProveedores : System.Web.UI.Page
    {
        int numColEditElimArticulos = 9;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Guid idp = Guid.NewGuid();
                hfidPagina.Value = idp.ToString();
                FSASIGNACION_PROVEEDORES.Visible = false;
            }
        }
        #region ################### SECCIÓN - FILTROS #########################
        #endregion
        #region ################### SECCIÓN - SOLICITUDES #########################
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int nrow;
            if (int.TryParse(e.CommandArgument.ToString(), out nrow))
            {
                if (e.CommandName == "RelacionarProveedores")
                {
                    //LLENAR LA PARTE DERECHA
                    int idSolicitud = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Session["idSolicitudSeleccionada" + hfidPagina.Value] = idSolicitud;
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                    asignacionProveedores_inicizalizar(solicitud);
                    FSASIGNACION_PROVEEDORES.Visible = true;
                    edsMasterDetails.WhereParameters[0].DefaultValue = idSolicitud.ToString();
                    //edsMasterDetails.DataBind();
                    GVArticulos.DataBind();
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
        protected void GVSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex)
                {
                }
                else
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        AdministrarEstatus addor = new AdministrarEstatus();
                        solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                        comportamientoColores((int)solicitudActual.status, addor, e.Row);
                    }
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }
        protected void comportamientoColores(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            int rojo; int verde; int azul;
            administrador.getColorDeEstatus(idStatus, out rojo, out verde, out azul);
            Label lblStatus = (Label)fila.FindControl("lblStatus");
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            var enGuardia = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem).realizadoEnGuardia;
            if (enGuardia != null && (bool)enGuardia)
            {
                lblStatus.Text += "*";
                lblStatus.ToolTip += "Realizada en Guardia";
            }
        }
        #endregion
        #region ################### SECCIÓN - ARTÍCULOS #########################
        #region -> ASIGNACIÓN GENERAL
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
                ddl_AsigProv_Proveedor1.DataBind();
                ddl_AsigProv_Proveedor1.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor1.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).FirstOrDefault();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor3.DataBind();
                ddl_AsigProv_Proveedor3.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor3.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor4.DataBind();
                ddl_AsigProv_Proveedor4.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor4.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_CARNES).FirstOrDefault();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor2.DataBind();
                ddl_AsigProv_Proveedor2.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor2.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
                //--
                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_AGUA).FirstOrDefault();
                lbl_AsigProv_Categoria5.Text = "<b>AGUA</b>";
                lbl_AsigProv_NoProveedor5.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor5.DataBind();
                ddl_AsigProv_Proveedor5.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor5.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";

                mostrarListaProv = solicitud.solicitud_art_details.Where(det => det.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).Count() > 0;
                proveedor_categoria = solicitud.solicitud_proveedores.Where(pc => pc.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).FirstOrDefault();
                lbl_AsigProv_Categoria6.Text = "<b>TORTILLA</b>";
                lbl_AsigProv_NoProveedor6.Visible = !mostrarListaProv;
                ddl_AsigProv_Proveedor6.DataBind();
                ddl_AsigProv_Proveedor6.Visible = mostrarListaProv;
                ddl_AsigProv_Proveedor6.SelectedValue = proveedor_categoria != null ? proveedor_categoria.idProveedor.ToString() : "0";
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
                //--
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
        private void asignacionProveedores_inicizalizar_PREVIO(solicitud_articulos solicitud)
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            lbl_AsigProv_NombreDestino.Text = solicitud.delegaciones.tipo_delegacion.tipo.ToUpper() + " | <b>" + solicitud.delegaciones.delegacion.ToUpper() + "</b> | FOLIO:<b>" + solicitud.folio + "</b>";
            if (solicitud.solicitud_proveedores != null && solicitud.solicitud_proveedores.Count > 0)
            {
                ddl_AsigProv_Proveedor1.DataBind();
                ddl_AsigProv_Proveedor2.DataBind();
                ddl_AsigProv_Proveedor3.DataBind();
                ddl_AsigProv_Proveedor4.DataBind();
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
            else
            {
                var ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList();
                lbl_AsigProv_Categoria1.Text = "<b>ABARROTES</b>";
                lbl_AsigProv_NoProveedor1.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor1.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor1.SelectedIndex = 0;
                ddl_AsigProv_Proveedor1.DataBind();
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                lbl_AsigProv_Categoria2.Text = "<b>CARNES</b>";
                lbl_AsigProv_NoProveedor2.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor2.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor2.SelectedIndex = 0;
                ddl_AsigProv_Proveedor2.DataBind();
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList();
                lbl_AsigProv_Categoria3.Text = "<b>FRUTAS Y VERDURAS</b>";
                lbl_AsigProv_NoProveedor3.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor3.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor3.SelectedIndex = 0;
                ddl_AsigProv_Proveedor3.DataBind();
                ListaArticulos = solicitud.solicitud_art_details.Where(arts => arts.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                lbl_AsigProv_Categoria4.Text = "<b>DESECHABLES</b>";
                lbl_AsigProv_NoProveedor4.Visible = !(ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor4.Visible = (ListaArticulos != null && ListaArticulos.Count > 0);
                ddl_AsigProv_Proveedor4.SelectedIndex = 0;
                ddl_AsigProv_Proveedor4.DataBind();
            }
        }
        protected void btn_AsigProv_Guardar_Click(object sender, EventArgs e)
        {
            solicitud_articulos solicitud = asignacionProveedores_guardar();
            //verificarRelSolProv(solicitud.id);
            GVArticulos.DataBind();
        }
        private solicitud_articulos asignacionProveedores_guardar()
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            int idSolicitud = Convert.ToInt32(Session["idSolicitudSeleccionada" + hfidPagina.Value]);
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
            //--
            if (!ddl_AsigProv_Proveedor5.SelectedValue.Equals("0"))
            {
                int idProveedorAsg = Convert.ToInt32(ddl_AsigProv_Proveedor5.SelectedValue);
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg && rsp.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_AGUA).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_AGUA; //proveedor_catAlim.idCategoriaArticulo = ID_DESECHABLES;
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
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_TORTILLA; //proveedor_catAlim.idCategoriaArticulo = ID_DESECHABLES;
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
        private solicitud_articulos asignacionProveedores_guardar_PREVIO()
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            int idSolicitud = Convert.ToInt32(Session["idSolicitudSeleccionada" + hfidPagina.Value]);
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
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_ABARROTE;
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
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_CARNES;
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
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS;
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
                solicitud_proveedores relSolProvPreExistente = solicitud.solicitud_proveedores.Where(rsp => rsp.idProveedor == idProveedorAsg).FirstOrDefault();
                if (relSolProvPreExistente == null)
                {
                    proveedor_catAlim = new solicitud_proveedores();
                    proveedor_catAlim.idSolicitud = idSolicitud;
                    proveedor_catAlim.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES;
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
            return solicitud;
        }
        //CHECAR QUE NO HAYAN RELACIONES SOL-PROV REPETIDAS Y/O CON NINGÚN ARTÍCULO RELACIONADO
        //private void verificarRelSolProv(int idSolicitud)
        //{
        //    try
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        List<solicitud_proveedores> listaSolProvOrdenada = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud).OrderBy(sp => sp.idProveedor).ToList();
        //        List<solicitud_proveedores> listaSolProvUnificada = new List<solicitud_proveedores>();
        //        List<solicitud_proveedores> listaSolProvABorrar = new List<solicitud_proveedores>();
        //        foreach (solicitud_proveedores sp in listaSolProvOrdenada)
        //        {
        //            if (listaSolProvUnificada.Find(rsp => rsp.idProveedor == sp.idProveedor) == null)
        //            {
        //                listaSolProvUnificada.Add(sp);
        //            }
        //        }
        //        foreach (solicitud_proveedores sp in listaSolProvUnificada)
        //        {
        //            var listaArticulosProveedor = ctx.solicitud_art_details.Where(art => art.id_solicitud == idSolicitud && art.idProveedorAsignado == sp.idProveedor).ToList();
        //            if (listaArticulosProveedor == null || listaArticulosProveedor.Count == 0)
        //            {
        //                listaSolProvABorrar.Add(sp);
        //            }
        //        }
        //        foreach (solicitud_proveedores sp in listaSolProvABorrar)
        //        {
        //            ctx.solicitud_proveedores.Remove(sp);
        //        }
        //        ctx.SaveChanges();
        //    }
        //    catch (Exception excep) { }

        //}

        #endregion
        #region -> ASIGNACIÓN ESPECÍFICA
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
        protected void GVArticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (GVArticulos.EditIndex != -1 && GVArticulos.EditIndex == e.Row.RowIndex)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                int idSolicitud = Convert.ToInt32(Session["idSolicitudSeleccionada" + hfidPagina.Value]);
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitud != null)
                {
                    solicitud_art_detail detalleSolicitud = EntityDataSourceExtensions.GetItemObject<DLLalimentos.solicitud_art_detail>(e.Row.DataItem);
                    DropDownList ddlProveedorSeleccionado = (DropDownList)e.Row.FindControl("ddlProveedorArticulo");
                    ddlProveedorSeleccionado.SelectedValue = Convert.ToInt32(detalleSolicitud.idProveedorAsignado).ToString();
                }
            }
        }
        protected void GVArticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GVArticulos.EditIndex = index;
                GVArticulos.Columns[numColEditElimArticulos].Visible = false;
                GridViewRow selectedRow = GVArticulos.Rows[index];
                int idSolArtDetail = Convert.ToInt32(GVArticulos.DataKeys[selectedRow.RowIndex].Value);
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_art_detail articulo = ctx.solicitud_art_details.Find(idSolArtDetail);
                Session["gramajeArtEdit" + hfidPagina.Value] = articulo.articuloGramajeEnBruto == null ? 0 : articulo.articuloGramajeEnBruto;
                Session["idUnidadMedidaArtEdit" + hfidPagina.Value] = articulo.cat_licitacion.idunidadmedida == null ? 0 : articulo.cat_licitacion.idunidadmedida;
                Session["puedeReducirseArtEdit" + hfidPagina.Value] = articulo.cat_licitacion.puedeReducirse == null ? false : articulo.cat_licitacion.puedeReducirse;
            }
        }
        protected void GVArticulos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int idArticuloDetalle = Convert.ToInt32(e.Keys["id"]);
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_art_detail artDetalle = ctx.solicitud_art_details.Find(idArticuloDetalle);
            GridViewRow fila = GVArticulos.Rows[e.RowIndex];
            DropDownList ddlProveedorSeleccionado = (DropDownList)fila.FindControl("ddlProveedorArticulo");
            int idProveedorNuevo = Convert.ToInt32(ddlProveedorSeleccionado.SelectedValue);
            int idProveedorAnterior = Convert.ToInt32(artDetalle.idProveedorAsignado);
            if (idProveedorNuevo == 0)
            {
                if (idProveedorAnterior != 0)
                    e.NewValues["idProveedorAsignado"] = idProveedorAnterior;
                else
                    e.NewValues["idProveedorAsignado"] = null;
            }
            else if (idProveedorNuevo != idProveedorAnterior)
            {
                //Si no existe una relación Solicitud-Proveedor, crearla. Al final, cuando se guarde, se corregirán todas las relaciones creadas
                
                int idSolicitud = Convert.ToInt32(Session["idSolicitudSeleccionada" + hfidPagina.Value]);
                int idCategoriaArticulo = Convert.ToInt32(e.OldValues["cat_licitacion.idtipocategoria" + hfidPagina.Value]);
                solicitud_proveedores relSolProvs = ctx.solicitud_proveedores.Where(sp => sp.idSolicitud == idSolicitud && sp.idProveedor == idProveedorNuevo).FirstOrDefault();
                if (relSolProvs == null)
                {
                    //No existe, por lo que hay que creearla
                    solicitud_proveedores nuevaRelSolProv = new solicitud_proveedores();
                    nuevaRelSolProv.idSolicitud = idSolicitud;
                    nuevaRelSolProv.idProveedor = idProveedorNuevo;
                    //nuevaRelSolProv.idCategoriaArticulo = idCategoriaArticulo;
                    nuevaRelSolProv.fechaRegistro = DateTime.Now;
                    nuevaRelSolProv.relacionadoDAntemano = true;
                    nuevaRelSolProv.finalizado = false;
                    ctx.solicitud_proveedores.Add(nuevaRelSolProv);
                }
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                e.NewValues["idProveedorAsignado"] = idProveedorNuevo;
                ctx.SaveChanges();
            }
        }
        protected void GVArticulos_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            int idSolicitud = Convert.ToInt32(Session["idSolicitudSeleccionada" + hfidPagina.Value]);
            //verificarRelSolProv(idSolicitud);
            //GVArticulos.DataBind();
        }
            
        public void InicializarPagerArticulos(GridView gridView, GridViewRow gvFilaPager, Page pager, string ddlPaginador)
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
        protected void ddlSelector_SelectedIndexChangedArticulos(object sender, EventArgs e)
        {
            GVArticulos.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void GVArticulos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPagerArticulos(GVArticulos, e.Row, this, "ddlSelector");
            }
        }
        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.UpdateRow(GVArticulos.EditIndex, false);
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElimArticulos].Visible = true;
        }
        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElimArticulos].Visible = true;
        }
        #endregion

        

       
        #endregion
        protected void txtFolio_TextChanged(object sender, EventArgs e)
        {
            FSASIGNACION_PROVEEDORES.Visible = false;
        }
        protected void ddlTipoDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            FSASIGNACION_PROVEEDORES.Visible = false;
        }

        protected void ddlDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            FSASIGNACION_PROVEEDORES.Visible = false;
        }
    }
}