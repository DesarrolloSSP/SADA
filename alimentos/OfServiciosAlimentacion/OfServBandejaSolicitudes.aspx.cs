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

namespace alimentos
{
    public partial class OfServBandejaSolicitudes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mostrarDefault();
            }
        }
        protected void mostrarDefault()
        {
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
                        ImageButton imgBtn_Cotejar = e.Row.FindControl("imgBtnRevisar") as ImageButton;
                        imgBtn_Cotejar.Visible = (int)solicitudActual.status == (int)AdministrarEstatus.Estatus.En_Almacen;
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
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../Reportes/ReporteSolicitud.aspx');", true);
                }
            }
            else
            if (e.CommandName == "RevisarSolicitud")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Response.Redirect("~/OfServiciosAlimentacion/OfServSolicitud.aspx");
                }
            }
        }
        protected void GVSolicitudes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = GVSolicitudes.Rows[e.RowIndex];
            DropDownList ddlCambioStatus = (DropDownList)fila.FindControl("GVDDLStatus");
            e.NewValues["status"] = ddlCambioStatus.SelectedValue;
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                e.NewValues["enuso"] = false;
            }
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Validada)
            {
                e.NewValues["revisoDalimentos"] = User.Identity.Name;
                e.NewValues["status"] = (int)AdministrarEstatus.Estatus.En_Abastecimientos;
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
        protected void GVSolicitudes_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            int idSolicitud = (int)Session["idSolicitud"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
                addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitud, User.Identity.Name, null);
            if (GVSolicitudes.Rows.Count == 0 && GVSolicitudes.PageIndex != 0)
            {
                GVSolicitudes.PageIndex--;
            }
        }
        protected void GVSolicitudes_PageIndexChanged(object sender, EventArgs e)
        {
        }
        protected void GVDDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.Cancelada).ToString())
            {
                lbl_msj.Text = "Advertencia: Al cancelar la solicitud el folio también será cancelado y no podrá reutilizar la solicitud. (Favor de especificar la razón en el recuadro de 'Observaciones').";
                mpe_msj.Show();
            }
            else
            {
                if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.En_Abastecimientos).ToString())
                {
                    lbl_msj.Text = "Observación: Al marcarla como 'En Abastecimientos', el sistema no permitirá exportar la solicitud a PDF, si requiere exportarlo antes no cambie el estatus.";
                    mpe_msj.Show();
                }
            }
        }

        protected void btnActualizarLista_Click(object sender, EventArgs e)
        {
            //GVSolicitudes.DataBind();
            GVSolicitudes.SelectedIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void txtFiltroCreadoPor_TextChanged(object sender, EventArgs e)
        {
            GVSolicitudes.SelectedIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void txtFiltroFolio_TextChanged(object sender, EventArgs e)
        {
            GVSolicitudes.SelectedIndex = 0;
            GVSolicitudes.DataBind();
        }

        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            GVSolicitudes.SelectedIndex = 0;
            GVSolicitudes.DataBind();
        }
    }
}