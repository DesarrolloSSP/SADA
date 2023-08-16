using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using System.Web.UI.WebControls.Expressions;

namespace alimentos.Remisiones
{
    public partial class ControlRemisiones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            var z = ctx.solicitud_articulos.Where(x => !x.solicitud_art_details.All(y => y.checkRequisicion == true) && x.status == 5).ToList();
            //var z = ctx.solicitud_articulos.Where(x => x.status == 2).ToList();
            GVSolicitudes.DataSource = z;
            GVSolicitudes.DataBind();
        }
       
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CrearRem")
            {
                GridView xGrid = ((System.Web.UI.WebControls.GridView)(e.CommandSource));
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitudRem"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Response.Redirect("~/Remisiones/CrearRemision",false);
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
        protected void GVSolicitudes_RowCreated1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVSolicitudes, e.Row, this, "ddlSelector");
            }
        }
    }
}