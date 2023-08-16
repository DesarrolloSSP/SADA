using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
namespace alimentos.form
{
    public partial class licitacion1 : System.Web.UI.Page
    {
        //string parametroProveedor = "idProveedor";
        string parametroCategoria = "idtipocategoria";
        int numColEdit = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["parametroCategoria"] = eds_LicitacionGridView.WhereParameters[parametroCategoria];
                eds_LicitacionGridView.WhereParameters.Remove(eds_LicitacionGridView.WhereParameters[parametroCategoria]);
                if (Session["idProvVerArticulos"] != null)      //Indica que si la página viene desde una liga del catálogo de proveedores
                {
                    //Actualización por abastecimientos (No hay artículos propios del proveedor)
                    //int idProveedor = (int)Session["idProvVerArticulos"];
                    //ddlProveedorMaster.SelectedValue = idProveedor.ToString();
                    //ddlProveedorMaster.DataBind();
                    //gv_Aticulos.DataBind();
                    //Session["idProvVerArticulos"] = null;
                }
                else
                {
                    //Actualización de abastecimientos (No hay artículos propios del proveedor)
                    //Session["parametroProveedor"] = eds_LicitacionGridView.WhereParameters[parametroProveedor];
                    //eds_LicitacionGridView.WhereParameters.Remove(eds_LicitacionGridView.WhereParameters[parametroProveedor]);
                }
                field_agregaNuevo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                gv_Aticulos.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            }
            
        }


        protected void gv_Aticulos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            //DropDownList ddlClasificacion = (DropDownList)gv_Aticulos.FindControl("ddCatalogo");
        }

        protected void fv_NuevoArticulo_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            //e.Values["idtipocategoria"] = ddlCatalogo.SelectedValue;
            //e.Values["esLicitado"] = Boolean.Parse(rbl_Licitado.SelectedValue);
            //e.Values["fechaRegistro"] = DateTime.Now;
            //e.Values["activo"] = true;
            //string nombreArticulo = ((TextBox)fv_NuevoArticulo.FindControl("descripcionTextBox")).Text;
            //nombreArticulo = nombreArticulo.Replace("*", "");
            //if (!Boolean.Parse(rbl_Licitado.SelectedValue))
            //{
            //    nombreArticulo += "*";
            //}
            //e.Values["descripcion"] = nombreArticulo;
            ////Actualización por abastecimientos (No hay artículos propios del proveedor)
            ////int idProveedor = int.Parse(ddlProveedorMaster.SelectedValue);
            ////if (idProveedor == 0)
            ////{
            ////    e.Values["idProveedor"] = null;
            ////}
            ////else
            ////{
            ////    e.Values["idProveedor"] = idProveedor;
            ////}
            //e.Values["idProveedor"] = null;
        }

        protected void fv_NuevoArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            //gv_Aticulos.DataBind();
            //int idArticuloNuevo = (int)Session["idArticuloNuevoCat"];
            //alimentacionEntities ctx = new alimentacionEntities();
            //cat_licitacion articulo = ctx.cat_licitacion.Find(idArticuloNuevo);
            //AdministrarSeguimiento segCatalogoArticulo = new AdministrarSeguimiento();
            //segCatalogoArticulo.regSeguimientoCatalogos(AdministrarSeguimiento.TipoSeguimiento.Creación_Registro_Catálogo,AdministrarSeguimiento.TipoCatalogo.Articulos, User.Identity.Name, articulo);
            //lbl_msj.Text = "Artículo agregado con éxito";
            //mpe_msj.Show();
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

        protected void gv_Aticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (gv_Aticulos.EditIndex != -1 && gv_Aticulos.EditIndex == e.Row.RowIndex)
            {
                //DropDownList ddlProveedor = (DropDownList)e.Row.FindControl("ddlGV_Proveedor");
                //cat_licitacion articulo = EntityDataSourceExtensions.GetItemObject<cat_licitacion>(e.Row.DataItem);
                //if (articulo.idProveedor != null)
                //{
                //    ddlProveedor.SelectedValue = articulo.idProveedor.ToString();
                //}
                //else
                //{
                //    ddlProveedor.ClearSelection();
                //}
            }
            
        }

        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            gv_Aticulos.PageIndex = ((DropDownList)sender).SelectedIndex;
        }

        protected void gv_Aticulos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gv_Aticulos, e.Row, this, "ddlSelector");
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

        protected void gv_Aticulos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_Aticulos.PageIndex = e.NewPageIndex;
        }

        protected void gv_Aticulos_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gv_Aticulos.Rows.Count == 0 && gv_Aticulos.PageIndex != 0)
            {
                gv_Aticulos.PageIndex--;
            }
        }

        protected void gv_Aticulos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            bool esLicitado = (bool)e.NewValues["esLicitado"];
            string nombreArticulo = (string)e.NewValues["descripcion"];
            nombreArticulo = nombreArticulo.Replace("*", "");
            if (!esLicitado)
            {
                nombreArticulo += "*";
            }
            e.NewValues["descripcion"] = nombreArticulo;
        }

        protected void gv_Aticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Update")
                {

                    GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                    TextBox descripcion = row.FindControl("gvtxtDescripcion") as TextBox;
                    TextBox precio = row.FindControl("txtPrecio") as TextBox;
                    int index = int.Parse(e.CommandArgument.ToString());
                    gv_Aticulos.EditIndex = index;
                    alimentacionEntities ctx = new alimentacionEntities();
                    var tabla = ctx.cat_licitacion.Where(a => a.idarticulo == index).FirstOrDefault();
                    if (tabla != null)
                    {
                        tabla.descripcion = descripcion.Text;
                        tabla.precio = Convert.ToDecimal(precio.Text);
                        ctx.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                _ = ex.Message;                 
            }            
        }

        protected void ddlProveedorMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Actualización por abastecimientos (No hay artículos propios del proveedor)
            //if (ddlProveedorMaster.SelectedIndex == 0)
            //{
            //    Session["parametroProveedor"] = eds_LicitacionGridView.WhereParameters[parametroProveedor];
            //    eds_LicitacionGridView.WhereParameters.Remove(eds_LicitacionGridView.WhereParameters[parametroProveedor]);
            //}
            //else
            //{
            //    if (Session["parametroProveedor"] != null)
            //    {
            //        ControlParameter parametro = (ControlParameter)Session["parametroProveedor"];
            //        eds_LicitacionGridView.WhereParameters.Insert(1,parametro);
            //        Session["parametroProveedor"] = null;
            //    }
            //}
            //gv_Aticulos.DataBind();
            //gv_Aticulos.PageIndex = 0;
            ////msjSinRegistros.Visible = (gv_Aticulos.Rows.Count == 0);
            ////gv_Aticulos.Visible = (gv_Aticulos.Rows.Count != 0);
            
        }
        protected void ddlCatalogo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlCatalogo.SelectedIndex == 0)
            //{
            //    Session["parametroCategoria"] = eds_LicitacionGridView.WhereParameters[parametroCategoria];
            //    eds_LicitacionGridView.WhereParameters.Remove(eds_LicitacionGridView.WhereParameters[parametroCategoria]);
            //}
            //else
            //{
            //    if (Session["parametroCategoria"] != null)
            //    {
            //        ControlParameter parametro = (ControlParameter)Session["parametroCategoria"];
            //        eds_LicitacionGridView.WhereParameters.Insert(0, parametro);
            //        Session["parametroCategoria"] = null;
            //    }
            //}
            //gv_Aticulos.DataBind();
            //gv_Aticulos.PageIndex = 0;
            ////msjSinRegistros.Visible = (gv_Aticulos.Rows.Count == 0);
            ////gv_Aticulos.Visible = (gv_Aticulos.Rows.Count != 0);
            
        }

        //protected void eds_licitacion_Inserted(object sender, EntityDataSourceChangedEventArgs e)
        //{
        //    Session["idArticuloNuevoCat"] = ((cat_licitacion)e.Entity).idarticulo;
        //}
        protected void limpiarNuevoArticulo()
        {
            txtNADescripcion.Text = "";
            txtNAGramajeCalculado.Text = "";
            ddlNAUnidadMedida.ClearSelection();
            txtNAPrecio.Text = "";
        }
        protected void InsertButton_Click(object sender, EventArgs e)
        {
            try
            {
                cat_licitacion nuevoArticulo = new cat_licitacion();
                nuevoArticulo.descripcion = txtNADescripcion.Text;
                nuevoArticulo.gramajeEnBruto = Decimal.Parse(txtNAGramajeCalculado.Text);
                nuevoArticulo.precio = string.IsNullOrEmpty(txtNAPrecio.Text) ? 0 : Decimal.Parse(txtNAPrecio.Text);
                nuevoArticulo.idunidadmedida = int.Parse(ddlNAUnidadMedida.SelectedValue);
                nuevoArticulo.idtipocategoria = int.Parse(ddlCategoria.SelectedValue);
                nuevoArticulo.idAcuerdo = int.Parse(ddlAcuerdoSeleccionado.SelectedValue);
                nuevoArticulo.activo = true;
                nuevoArticulo.esLicitado = Convert.ToBoolean(rbl_Licitado.SelectedValue);
                nuevoArticulo.fechaRegistro = DateTime.Now;
                alimentacionEntities ctx = new alimentacionEntities();
                ctx.cat_licitacion.Add(nuevoArticulo);
                ctx.SaveChanges();

                AdministrarSeguimiento segCatalogoArticulo = new AdministrarSeguimiento();
                segCatalogoArticulo.regSeguimientoCatalogos(AdministrarSeguimiento.TipoSeguimiento.Creación_Registro_Catálogo, AdministrarSeguimiento.TipoCatalogo.Articulos, User.Identity.Name, nuevoArticulo);
                limpiarNuevoArticulo();
                lbl_msj.Text = "Artículo agregado con éxito.";
                mpe_msj.Show();
            }
            catch (Exception ex)
            {
                lbl_msj.Text = "No se pudo crear el artículo. Favor de ingresar los datos de forma correcta.";
                mpe_msj.Show();
            }
            
        }
    }
}