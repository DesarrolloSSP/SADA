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

namespace alimentos.Pruebas
{
    public partial class ReporteSolicitudRapido_Bandeja : System.Web.UI.Page
    {
        private int numColVerReporte = 15;
        private int numColRevisar = 16;
        private int numColCambiarEstatus = 17;
        private int numColAceptarCancelar = 18;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mostrarDefault();
            }
        }
        protected void mostrarDefault()
        {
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
                if (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex)
                {
                    AdministrarEstatus addor = new AdministrarEstatus();
                    solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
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
                    solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    comportamientoBotones((int)solicitudActual.status, addor, e.Row);
                    comportamientoColores((int)solicitudActual.status, addor, e.Row);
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
                    Response.Redirect("~/Pruebas/ReporteSolicitudRapido.aspx");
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
                        //Session["idSolicitud"] = idSolicitud;
                        //Session["TipoVisualizacion"] = ReporteSolicitudRapido.TipoVisualizacion.RevisionAbastecimientos;
                        //Response.Redirect("~/Pruebas/ReporteSolicitudRapido.aspx");
                    }
                    else
                    {
                        ////Mandar a REVISARLA
                        //Session["idSolicitud"] = idSolicitud;
                        //Session["Accion_Solicitud"] = ElaboracionSolicitud.Accion.Revision;
                        //Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitud.aspx");
                    }
                }
            }
            else
                if (e.CommandName == "ModificarStatus")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    GVSolicitudes.EditIndex = nrow;
                    GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 120;
                    Session["idSolicitudEstatus"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    filtradoGridView();
                    GVvisibilidadcolumnas(false);
                }
            }
        }
        protected void lnkbtnActualizar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.UpdateRow(GVSolicitudes.EditIndex, false);
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }

        protected void lnkbtnCancelar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }
        protected void filtradoGridView()
        {
            if (DDLStatus.SelectedIndex != 0)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                int idStatus = (int.Parse(DDLStatus.SelectedValue));
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, Session["cargoUsuario"].ToString(), true, false).Count > 1);     //CAPTURADA Y VALIDADA
                edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE '" + txtFiltroDestino.Text + "%')";
            }
            else
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
                //edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.tipoStatus.id==10 OR it.tipoStatus.id==12 OR it.tipoStatus.id==5 OR it.tipoStatus.id==7 OR it.tipoStatus.id==8 OR it.tipoStatus.id==6) "+
                //    "AND (it.delegaciones.delegacion LIKE '%"+txtFiltroDestino.Text+"%')";
                edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') " + "AND (it.delegaciones.delegacion LIKE '%" + txtFiltroDestino.Text + "%')";
            }
            //GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }
        protected void GVvisibilidadcolumnas(bool x)
        {
            GVSolicitudes.Columns[numColVerReporte].Visible = x;
            GVSolicitudes.Columns[numColRevisar].Visible = x;
            GVSolicitudes.Columns[numColCambiarEstatus].Visible = x;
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
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
            GVSolicitudes.PageIndex = 0;
            GVSolicitudes.DataBind();
        }
    }
}