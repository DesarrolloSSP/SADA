using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
namespace alimentos.Catalogos
{
    public partial class AdminCatDependencias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                iniciarDefault();
            }
        }
        protected void iniciarDefault()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<cat_Funcion> listadoFuncion = ctx.cat_Funcion.ToList();
            ListItem item = new ListItem("- SELECCIONE -", "0");
            ddlFuncion.Items.Add(item);
            foreach (cat_Funcion funcion in listadoFuncion)
            {
                item = new ListItem(funcion.clave + " - " + funcion.descripcion, funcion.id.ToString());
                ddlFuncion.Items.Add(item);
            }
            ddlFuncion.DataBind();

            List<cat_Programa> listadoPrograma = ctx.cat_Programa.ToList();
            item = new ListItem("- SELECCIONE -", "0");
            ddlPrograma.Items.Add(item);
            foreach (cat_Programa programa in listadoPrograma)
            {
                item = new ListItem(programa.clave + " - " + programa.descripcion, programa.id.ToString());
                ddlPrograma.Items.Add(item);
            }
            ddlPrograma.DataBind();

            List<cat_Organizacion> listadoOrganizacion = ctx.cat_Organizacion.ToList();
            item = new ListItem("- SELECCIONE -", "0");
            ddlOrganizacion.Items.Add(item);
            foreach (cat_Organizacion org in listadoOrganizacion)
            {
                item = new ListItem(org.clave + " - " + org.descripcion, org.id.ToString());
                ddlOrganizacion.Items.Add(item);
            }
            ddlOrganizacion.DataBind();

        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDependencias.PageIndex = ((DropDownList)sender).SelectedIndex;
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
        protected void gvDependencias_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gvDependencias, e.Row, this, "ddlSelector");
            }
        }

        protected void txtDepNombre_TextChanged(object sender, EventArgs e)
        {
            gvDependencias.PageIndex = 0;
        }

        protected void ddlFuncion_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDependencias.PageIndex = 0;
        }

        protected void ddlPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDependencias.PageIndex = 0;
        }

        protected void ddlOrganizacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDependencias.PageIndex = 0;
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDepNombre.Text = "";
            ddlFuncion.ClearSelection();
            ddlPrograma.ClearSelection();
            ddlOrganizacion.ClearSelection();
            gvDependencias.DataBind();
        }
    }
}