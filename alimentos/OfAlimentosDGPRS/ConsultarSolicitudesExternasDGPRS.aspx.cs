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

namespace alimentos.OfAlimentosDGPRS
{
    public partial class ConsultarSolicitudesExternasDGPRS : System.Web.UI.Page
    {
        private int numColVerReporte = 14;

        private static int ID_PENALITO_PLAYALINDA_NO_MMS = 76;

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
            Session["cargoUsuario"] = "";
            Session["cargoUsuario"] = AdministrarPersonas.CargoValidador;
            Session["NombreUsuario"] = null;
            solicitud_articulos s = new solicitud_articulos();
            edsSolicitud.Where =
                "(it.delegaciones.iddelegacion ==" + ID_PENALITO_PLAYALINDA_NO_MMS + ") AND (it.status == 5 || it.status == 7 || it.status == 8 )";
            edsSolicitud.DataBind();
            GVSolicitudes.DataBind();
        }
        private void llenarSemana(out string diaInico, out string diaFinal)
        {
            DateTime hoy = DateTime.Now;
            int diaDelAñoInicio = hoy.DayOfYear;
            int diaDelAñoFinal = hoy.DayOfYear;
            switch (hoy.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    diaDelAñoInicio -= 7;
                    diaDelAñoFinal += 6;

                    break;
                case DayOfWeek.Tuesday:
                    diaDelAñoInicio -= 8;
                    diaDelAñoFinal += 5;
                    break;
                case DayOfWeek.Wednesday:
                    diaDelAñoInicio -= 9;
                    diaDelAñoFinal += 4;
                    break;
                case DayOfWeek.Thursday:
                    diaDelAñoInicio -= 10;
                    diaDelAñoFinal += 3;
                    break;
                case DayOfWeek.Friday:
                    diaDelAñoInicio -= 11;
                    diaDelAñoFinal += 2;
                    break;
                case DayOfWeek.Saturday:
                    diaDelAñoInicio -= 12;
                    diaDelAñoFinal += 1;
                    break;
                case DayOfWeek.Sunday:
                    diaDelAñoInicio -= 13;
                    break;
            }
            DateTime fechaInicial = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoInicio - 1);
            DateTime fechaFinal = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoFinal - 1);
            diaInico = fechaInicial.ToShortDateString();
            diaFinal = fechaFinal.ToShortDateString();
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
                    AdministrarEstatus addor = new AdministrarEstatus();
                    solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    DropDownList ddlCambiaStatus = (DropDownList)e.Row.FindControl("GVDDLStatus");
                    int idStatus = (int)solicitudActual.status;
                    ddlCambiaStatus.Items.Clear();
                    AdministrarEstatus addorStatus = new AdministrarEstatus();
                    ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                    ddlCambiaStatus.DataBind();
                    ddlCambiaStatus.Items.FindByValue(idStatus.ToString()).Selected = true;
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
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ReporteSolicitud")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Response.Redirect("~/Reportes/ReporteSolicitud.aspx");
                }
            }
        }

        protected void lnkbtnActualizar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.UpdateRow(GVSolicitudes.EditIndex, false);
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }

        protected void lnkbtnCancelar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }
        protected void filtradoGridView()
        {
            AdministrarEstatus addor = new AdministrarEstatus();
            edsSolicitud.Where =
                "(it.delegaciones.iddelegacion ==" + ID_PENALITO_PLAYALINDA_NO_MMS + ") AND (it.status == 5 || it.status == 7 || it.status == 8 )";
            GVSolicitudes.DataBind();

        }
        protected void GVvisibilidadcolumnas(bool x)
        {
            GVSolicitudes.Columns[numColVerReporte].Visible = x;
        }

        protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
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
            filtradoGridView();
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
        }
        protected void GVSolicitudes_PageIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }
        protected void GVSolicitudes_Sorted(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }
        protected void btnActualizarLista_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }
    }
}