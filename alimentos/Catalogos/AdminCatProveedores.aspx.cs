using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using System.ComponentModel;

namespace alimentos.Catalogos
{
    public partial class AdminCatProveedores : System.Web.UI.Page
    {
        //Comentado por lo de abastecimientos (Los artículos son independientes de los proveedores
        //private static int numColVisualizar = 8;
        //private static int numColEditar = 9;
        private static int numColEdit = 9;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                filtroGV_Proveedores();
                field_agregaNuevo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                gv_Proveedores.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            }
        }
        private void ddlsEnCascada(DropDownList ddlOrigen, DropDownList ddlAfectado)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idItemSeleccionado = Convert.ToInt32(ddlOrigen.SelectedValue.ToString());
            if (idItemSeleccionado != 0)
            {
                var valores = ctx.localidad.Where(l => l.CVE_MUN == idItemSeleccionado).ToList();
                ddlAfectado.Items.Clear();
                ddlAfectado.DataSource = valores;
                ddlAfectado.DataBind();
                ddlAfectado.Enabled = true;
            }
            else
            {
                ListItem itemNulo = new ListItem("-SELECCIONE-", "0");
                ddlAfectado.Items.Clear();
                ddlAfectado.Items.Add(itemNulo);
            }
        }
        protected void ddlMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlsEnCascada((DropDownList)sender, (DropDownList)fv_Proveedores.Row.FindControl("ddlLocalidad"));
        }
        protected void ddlGVMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlAAfectar = (DropDownList)((DropDownList)sender).Parent.FindControl("ddlGVLocalidad");
            ddlsEnCascada((DropDownList)sender, ddlAAfectar);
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
            gv_Proveedores.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gv_Proveedores_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gv_Proveedores, e.Row, this, "ddlSelector");
            }
        }

        protected void gv_Proveedores_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gv_Proveedores.Rows.Count == 0 && gv_Proveedores.PageIndex != 0)
            {
                gv_Proveedores.PageIndex--;
            }
        }

        protected void gv_Proveedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VisualizarArticulos")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idProvVerArticulos"] = (int)gv_Proveedores.DataKeys[nrow].Value;
                    Response.Redirect("~/Catalogos/AdminCatArticulos");
                }
            }
            else if (e.CommandName == "EditarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                gv_Proveedores.EditIndex = index;
                gv_Proveedores.Columns[numColEdit].Visible = false;
                //gv_Proveedores.Columns[numColVisualizar].Visible = false;
                filtroGV_Proveedores();
            }
        }

        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            gv_Proveedores.UpdateRow(gv_Proveedores.EditIndex, false);
            gv_Proveedores.EditIndex = -1;
            gv_Proveedores.Columns[numColEdit].Visible = true;
            //gv_Proveedores.Columns[numColVisualizar].Visible = true;
        }

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            gv_Proveedores.EditIndex = -1;
            gv_Proveedores.Columns[numColEdit].Visible = true;
            //gv_Proveedores.Columns[numColVisualizar].Visible = true;
        }

        protected void fv_Proveedores_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            int idPersonaAsociada = int.Parse(((DropDownList)fv_Proveedores.FindControl("ddlPersonaAsociada")).SelectedValue);
            int idLocalidad = int.Parse(((DropDownList)fv_Proveedores.FindControl("ddlLocalidad")).SelectedValue);
            if (idPersonaAsociada == 0)
                e.Values["idPersonaAsociada"] = null;
            else
                e.Values["idPersonaAsociada"] = idPersonaAsociada;
            if (idLocalidad == 0)
                e.Values["idLocalidad"] = null;
            else
                e.Values["idLocalidad"] = idLocalidad;
            e.Values["fechaRegistro"] = DateTime.Now;
            e.Values["registroActivo"] = true;
        }

        protected void txt_FiltroNombre_TextChanged(object sender, EventArgs e)
        {
            filtroGV_Proveedores();
        }

        protected void txt_FiltroTelefono_TextChanged(object sender, EventArgs e)
        {
            filtroGV_Proveedores();
        }

        protected void txt_FiltroAsociado_TextChanged(object sender, EventArgs e)
        {
            filtroGV_Proveedores();
        }
        protected void filtroGV_Proveedores()
        {
            if (string.IsNullOrEmpty(txt_FiltroAsociado.Text))
            {
                edsProveedores.Where = "(it.nombre LIKE '%" + txt_FiltroNombre.Text + "%')";
            }
            else
            {
                edsProveedores.Where = "(it.nombre LIKE '%" + txt_FiltroNombre.Text + "%')" +
                                                   " AND (it.cat_personas.NombrePersona LIKE '%" + txt_FiltroAsociado.Text + "%')";
            }
            edsProveedores.DataBind();
            gv_Proveedores.DataBind();
            msjSinRegistros.Visible = (gv_Proveedores.Rows.Count == 0);
            gv_Proveedores.Visible = (gv_Proveedores.Rows.Count != 0);
        }

        protected void gv_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (gv_Proveedores.EditIndex != -1 && gv_Proveedores.EditIndex == e.Row.RowIndex)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                cat_proveedores proveedor = EntityDataSourceExtensions.GetItemObject<cat_proveedores>(e.Row.DataItem);
                DropDownList ddlgv_PersonaAsociada = (DropDownList)e.Row.FindControl("ddlgv_PersonaAsociada");
                DropDownList ddlgv_Localidad = (DropDownList)e.Row.FindControl("ddlGVLocalidad");
                DropDownList ddlgv_Municipio = (DropDownList)e.Row.FindControl("ddlGVMunicipio");
                RadioButtonList rblgvActivo = (RadioButtonList)e.Row.FindControl("rblgvActivo");
                if (proveedor.idPersonaAsociada != null)
                {
                    ddlgv_PersonaAsociada.SelectedValue = proveedor.idPersonaAsociada.ToString();
                }
                else
                {
                    ddlgv_PersonaAsociada.ClearSelection();
                }
                //ddlgv_PersonaAsociada.DataBind();
                if (proveedor.idLocalidad != null)
                {
                    localidad loc = ctx.localidad.Find(proveedor.idLocalidad);
                    ddlgv_Municipio.SelectedValue = loc.CVE_MUN.ToString();
                    ddlgv_Municipio.DataBind();
                    ddlsEnCascada(ddlgv_Municipio, ddlgv_Localidad);
                    ddlgv_Localidad.SelectedValue = proveedor.idLocalidad.ToString();
                    ddlgv_Localidad.DataBind();
                }
                else
                {
                    ddlgv_Municipio.ClearSelection();
                    ddlgv_Localidad.ClearSelection();
                }
                if (rblgvActivo != null)
                {
                    if (proveedor.registroActivo == true)
                    {
                        rblgvActivo.SelectedValue = "1";
                    }
                    else 
                    {
                        rblgvActivo.SelectedValue = "0";
                    }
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

        protected void gv_Proveedores_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = gv_Proveedores.Rows[e.RowIndex];
            DropDownList ddlgv_PersonaAsociada = (DropDownList)fila.FindControl("ddlgv_PersonaAsociada");
            DropDownList ddlgv_Localidad = (DropDownList)fila.FindControl("ddlGVLocalidad");
            DropDownList ddlgv_Municipio = (DropDownList)fila.FindControl("ddlGVMunicipio");
            RadioButtonList rblgvActivo = (RadioButtonList)fila.FindControl("rblgvActivo");
            if (ddlgv_PersonaAsociada.SelectedValue != "0")
            {
                e.NewValues["idPersonaAsociada"] = int.Parse(ddlgv_PersonaAsociada.SelectedValue);
            }
            else
            {
                e.NewValues["idPersonaAsociada"] = null;
            }
            if (ddlgv_Localidad.SelectedValue != "0")
            {
                e.NewValues["idLocalidad"] = ddlgv_Localidad.SelectedValue;
            }
            else
            {
                e.NewValues["idPersonaAsociada"] = null;
            }
            if (rblgvActivo != null)
            {
                string seleccion = rblgvActivo.SelectedValue;
                if (seleccion.Equals("1"))
                {
                    e.NewValues["registroActivo"] = true;
                }
                else
                {
                    e.NewValues["registroActivo"] = false;
                }
            }
        }

        protected void fv_Proveedores_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            gv_Proveedores.DataBind();
        }

        
    }
}