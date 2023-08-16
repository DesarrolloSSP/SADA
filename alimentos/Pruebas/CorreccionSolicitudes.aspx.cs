using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using System.ComponentModel;
using System.Drawing;

namespace alimentos.Pruebas
{
    public partial class CorreccionSolicitudes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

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
            gvCorreccion.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gvCorreccion_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gvCorreccion, e.Row, this, "ddlSelector");
            }
        }
        protected void ddlProveedorFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridview();
        }
        protected void filtradoGridview()
        {
            if (ddlProveedorFiltro.SelectedValue.Equals("-1"))
            {
                edes_Solicitud.Where = "";
                edes_Solicitud.DataBind();
                gvCorreccion.DataBind();
            }
            else if (ddlProveedorFiltro.SelectedValue.Equals("0"))
            {
                edes_Solicitud.Where = "it.idProveedor IS NULL";
                edes_Solicitud.DataBind();
                gvCorreccion.DataBind();
            }
            else
            {
                int idProveedorSeleccionado = int.Parse(ddlProveedorFiltro.SelectedValue);
                if (idProveedorSeleccionado > 0)
                {
                    edes_Solicitud.Where = "it.idProveedor = " + idProveedorSeleccionado.ToString();
                    edes_Solicitud.DataBind();
                    gvCorreccion.DataBind();
                }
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
        protected void gvCorreccion_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (gvCorreccion.EditIndex != -1 && gvCorreccion.EditIndex == e.Row.RowIndex)
                {
                    solicitud_articulos solicitud = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    DropDownList ddlProveedor = (DropDownList)e.Row.FindControl("ddlProveedor");
                    if (solicitud != null && solicitud.idProveedor != null)
                    {
                        ddlProveedor.SelectedValue = solicitud.idProveedor.ToString();
                    }
                    else
                    {
                        ddlProveedor.SelectedIndex = 0;
                    }
                }
                else
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        solicitud_articulos solicitud = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                        if (solicitud != null && solicitud.solicitud_art_details.Count > 0)
                        {
                            Label lblSINP = (Label)e.Row.FindControl("lblSINP");
                            Label lblAVI = (Label)e.Row.FindControl("lblAVI");
                            Label lblJAROCHO = (Label)e.Row.FindControl("lblJAROCHO");
                            Label lblPOLLO = (Label)e.Row.FindControl("lblPOLLO");
                            int TotalNulos = 0;
                            int TotalAVI = 0;
                            int TotalJAROCHO = 0;
                            int TotalPOLLO = 0;
                            foreach (solicitud_art_detail articulo in solicitud.solicitud_art_details)
                            {
                                if (articulo.cat_licitacion.idProveedor == 1)
                                    TotalAVI++;
                                else if (articulo.cat_licitacion.idProveedor == 2)
                                    TotalJAROCHO++;
                                else if (articulo.cat_licitacion.idProveedor == 3)
                                    TotalPOLLO++;
                                else TotalNulos++;
                            }
                            lblSINP.Text = TotalNulos.ToString();
                            lblAVI.Text = TotalAVI.ToString();
                            lblJAROCHO.Text = TotalJAROCHO.ToString();
                            lblPOLLO.Text = TotalPOLLO.ToString();
                            int TOTALES = TotalAVI + TotalJAROCHO + TotalPOLLO + TotalNulos;
                            if ((TotalAVI > 0 && TotalAVI < TOTALES) || (TotalJAROCHO > 0 && TotalJAROCHO < TOTALES) || 
                                (TotalPOLLO > 0 && TotalPOLLO < TOTALES) || (TotalNulos > 0 && TotalNulos < TOTALES))
                                e.Row.BackColor = Color.LightSalmon;
                        }
                    }
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }

        protected void gvCorreccion_PageIndexChanged(object sender, EventArgs e)
        {
            filtradoGridview();
        }
    }
}