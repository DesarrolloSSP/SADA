using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.form.Agregar
{
    public partial class medida : System.Web.UI.Page
    {
        int numColEdit = 3;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                field_agregaNuevo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                gv_Medidas.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            }
        }

        protected void fv_NuevaMedida_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            gv_Medidas.DataBind();
            lbl_msj.Text = "Unidad de Medida agregada con éxito";
            mpe_msj.Show();
        }

        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            gv_Medidas.PageIndex = ((DropDownList)sender).SelectedIndex;
        }

        protected void fv_NuevaMedida_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            e.Values["fechaRegistro"] = DateTime.Now;
            e.Values["activo"] = true;
        }

        protected void gv_Medidas_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gv_Medidas, e.Row, this, "ddlSelector");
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

        protected void gv_Medidas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_Medidas.PageIndex = e.NewPageIndex;
        }

        protected void rbl_Activo_SelectedIndexChanged(object sender, EventArgs e)
        {
            gv_Medidas.PageIndex = 0;
        }

        protected void gv_Medidas_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gv_Medidas.Rows.Count == 0 && gv_Medidas.PageIndex != 0)
            {
                gv_Medidas.PageIndex--;
            }
        }
    }
}