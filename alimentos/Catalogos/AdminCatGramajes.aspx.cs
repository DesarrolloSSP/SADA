using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos
{
    public partial class gramajes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
 
            }            
        }

        protected void fv_NuevoGramaje_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            gv_Gramajes.DataBind();
            lbl_msj.Text = "Gramaje agregado con éxito";
            mpe_msj.Show();
        }
        protected void fv_NuevoGramaje_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            e.Values["fechaRegistro"] = DateTime.Now;
            e.Values["activo"] = true;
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
            gv_Gramajes.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void rbl_Activo_SelectedIndexChanged(object sender, EventArgs e)
        {
            gv_Gramajes.PageIndex = 0;
        }

        protected void gv_Gramajes_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gv_Gramajes, e.Row, this, "ddlSelector");
            }
        }

        protected void gv_Gramajes_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gv_Gramajes.Rows.Count == 0 && gv_Gramajes.PageIndex != 0)
            {
                gv_Gramajes.PageIndex--;
            }
        }
    }
}