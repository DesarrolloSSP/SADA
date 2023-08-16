using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using DLLalimentos;
using System.Drawing;
using System.ComponentModel;
using System.Web.Services;
using System.Web.Script.Services;
using System.Data.Objects.SqlClient;
using System.Globalization;

namespace alimentos.Catalogos
{
    [System.Web.Script.Services.ScriptService]
    public partial class AdminCatMenus : System.Web.UI.Page
    {
        int numColEditElim = 7;
        int numColEditElimMenu = 3;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                implementarDefault();
            }
            {
                lblNuevoMenu.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                txtNuevoMenu.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                txtNuevoMenu.Enabled = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                imbtn_AgregarMenu.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                imbtn_AgregarMenu.Enabled = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                fvAgregarArticulo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                GVMenus.Columns[numColEditElimMenu].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            }
        }

        protected void implementarDefault()
        {
            hfId.Value = "0";
            Session["ProdActivo"] = true;
            Session["idMenuSeleccionado"] = 0;
            Session["idMenuSelecc2"] = 0;
            Session["seleccionado"] = false;
            Session["puedeEditarMenus"] = null;
            ImageButton imgBtnAgregar = fvAgregarArticulo.FindControl("imbtn_Agregar") as ImageButton;
            imgBtnAgregar.Visible = false;
            imgBtnAgregar.Enabled = false;
            idHrMenu.Visible = false;
            Session["idAcuerdoSeleccionado"] = 0;
            rblReduccion.SelectedValue = "0";
            txtCantReduccion.Visible = false;

        }
        #region MENU
        protected void imbtn_AgregarMenu_Click(object sender, ImageClickEventArgs e)
        {
            bool puede = true;
            decimal cantidad = new decimal();
            bool seReduce = false;
            int idAcuerdo = int.Parse(ddlAcuerdo.SelectedValue);
            string msj = "Favor de llenar lo siguiente:";
            if (idAcuerdo == 0)
            {
                lblMsjNM.Text += "<br />*Seleccione el acuerdo";
                puede = false;
            }
            if (rblReduccion.SelectedValue.Equals("1"))
            {
                seReduce = true;
                if (!decimal.TryParse(txtCantReduccion.Text, out cantidad) || (cantidad < 0 || cantidad > 99))
                {
                    msj += "<br />*Ingrese un porcentaje válido (De 0 a 99)";
                    puede = false;
                }
            }
            if (puede)
            {
                try
                {
                    cat_menu menu = new cat_menu();
                    menu.descripcion = txtNuevoMenu.Text.ToUpper();
                    menu.idAcuerdo = int.Parse(ddlAcuerdo.SelectedValue);
                    menu.fechaRegistro = DateTime.Now;
                    menu.puedeReducirse = seReduce;
                    menu.porcentajeReduccion = cantidad / 100;
                    alimentacionEntities ctx = new alimentacionEntities();
                    ctx.cat_menu.Add(menu);
                    ctx.SaveChanges();
                    txtNuevoMenu.Text = "";
                    txtCantReduccion.Text = "";
                    rblReduccion.SelectedValue = "0";
                    GVMenus.DataBind();
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                lblMsjNM.Text = msj;
            }
        }

        protected void GVMenus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EliminarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = GVMenus.Rows[index];
                int idMenu = Convert.ToInt32(GVMenus.DataKeys[selectedRow.RowIndex].Value);
                using (alimentacionEntities context = new alimentacionEntities())
                {
                    cat_menu menu = context.cat_menu.First(x => x.idMenu == idMenu);
                    foreach (menu_articulos detalle in menu.menu_articulos)
                    {
                        context.menu_articulos.Remove(detalle);
                    }
                    context.SaveChanges();
                    context.cat_menu.Remove(menu);
                    context.SaveChanges();
                    GVArticulos.DataBind();
                    GVMenus.DataBind();
                }
                GVArticulos.DataBind();
            }
            if (e.CommandName == "EditarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GVMenus.EditIndex = index;
                GVMenus.Columns[numColEditElimMenu].Visible = false;
                GridViewRow selectedRow = GVMenus.Rows[index];
            }
            if (e.CommandName == "VisualizarArticulos")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = GVMenus.Rows[index];
                int idMenu = Convert.ToInt32(GVMenus.DataKeys[selectedRow.RowIndex].Value);
                alimentacionEntities ctx = new alimentacionEntities();
                cat_menu menu = ctx.cat_menu.Find(idMenu);
                lblNombreDelMenu.Text = menu.descripcion;
                idHrMenu.Visible = true;
                Session["idMenuSeleccionado"] = menu.idMenu;
                GVMenus.DataBind();
                GVArticulos.DataBind();
            }
        }
        protected void GVMenus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                cat_menu menu = EntityDataSourceExtensions.GetItemObject<DLLalimentos.cat_menu>(e.Row.DataItem);
                if (Session["idMenuSeleccionado"] != null)
                {
                    int id = (int)menu.idMenu;
                    int idMenu = (int)Session["idMenuSeleccionado"];
                    if (id == idMenu)
                    {
                        int idMenuAnterior = (int)Session["idMenuSelecc2"];
                        if (idMenuAnterior != 0)
                        {
                            if (idMenu == idMenuAnterior)
                            {
                                e.Row.BackColor = Color.FromArgb(230, 230, 230);
                                Session["idMenuSeleccionado"] = null;
                                Session["idMenuSelecc2"] = 0;
                                Session["seleccionado"] = false;
                                fvAgregarArticulo.DataBind();
                                lblNombreDelMenu.Text = "";
                                idHrMenu.Visible = false;
                                GVArticulos.EditIndex = -1;
                                GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                                GVArticulos.DataBind();
                            }
                            else
                            {
                                e.Row.BackColor = Color.LightSalmon;
                                Session["seleccionado"] = true;
                                Session["idMenuSeleccionado"] = idMenu;
                                Session["idMenuSelecc2"] = idMenu;
                                GVArticulos.EditIndex = -1;
                                GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                                GVArticulos.DataBind();
                                fvAgregarArticulo.DataBind();
                            }

                        }
                        else
                        {
                            e.Row.BackColor = Color.LightSalmon;
                            Session["seleccionado"] = true;
                            Session["idMenuSeleccionado"] = idMenu;
                            Session["idMenuSelecc2"] = idMenu;
                            GVArticulos.EditIndex = -1;
                            GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                            GVArticulos.DataBind();
                            fvAgregarArticulo.DataBind();
                        }
                        //if (!Convert.ToBoolean(Session["seleccionado"]))
                        //{
                        //    e.Row.BackColor = Color.LightSalmon;
                        //    Session["seleccionado"] = true;
                        //    Session["idMenuSelecc2"] = idMenu;
                        //    fvAgregarArticulo.DataBind();
                        //}
                        //else
                        //{
                        //    e.Row.BackColor = Color.FromArgb(230,230,230);
                        //    Session["idMenuSeleccionado"] = null;
                        //    Session["seleccionado"] = false;
                        //    fvAgregarArticulo.DataBind();
                        //    lblNombreDelMenu.Text = "";
                        //}

                    }
                }
            }
        }
        #endregion

        #region ARTICULOS
        protected void fvAgregarArticulo_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            if (Session["idMenuSeleccionado"] != null || Convert.ToInt32(Session["idMenuSeleccionado"]) != 0)
            {
                HiddenField hfidArtSelecc = hidArtf;
                int idArt = 0;
                if (int.TryParse(hfidArtSelecc.Value, out idArt))
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    cat_licitacion articulo = ctx.cat_licitacion.Find(idArt);
                    e.Values["idArticulo"] = idArt;
                    //if (articulo.gramajeEnBruto == null)        //EN CASO DE QUE NO SE SELECCIONE EL GRAMAJE POR SER UN DESECHABLE O QUE NO TENGA ALGO ASIGNADO
                    //    e.Values["gramajeEnBruto"] = null;
                    //else
                    //e.Values["gramajeEnBruto"] = articulo.gramajeEnBruto;
                    //e.Values["gramajeEnBruto"] = null;
                    {
                        decimal gramtemp;
                        e.Values["gramajeEnBruto"] = decimal.TryParse((string)((TextBox)fvAgregarArticulo.Row.FindControl("txt_GramajeArticulo")).Text, out gramtemp) ?
                                          gramtemp : (decimal?)null;  //PARA ERRORES COMO "'Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.'."
                    }
                    decimal tmpvalue;
                    e.Values["uv"] = decimal.TryParse((string)((TextBox)fvAgregarArticulo.Row.FindControl("txtVU")).Text, out tmpvalue) ?
                                      tmpvalue : (decimal?)null;  //PARA ERRORES COMO "'Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.'."
                    e.Values["fechaRegistro"] = DateTime.Now;
                    e.Values["idMenu"] = Convert.ToInt32(Session["idMenuSeleccionado"]);
                }
            }
            else
            {
                e.Cancel = true;
            }
        }
        protected void fvAgregarArticulo_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            Session["idArticuloRepetido"] = null;
            GVArticulos.DataBind();
            hidArtf.Value = "";
        }
        protected void imgbtnActualizarMenu_Click(object sender, ImageClickEventArgs e)
        {
            GVMenus.UpdateRow(GVMenus.EditIndex, false);
            GVMenus.EditIndex = -1;
            GVMenus.Columns[numColEditElimMenu].Visible = true;
        }

        protected void imgbtnCancelarMenu_Click(object sender, ImageClickEventArgs e)
        {
            GVMenus.EditIndex = -1;
            GVMenus.Columns[numColEditElimMenu].Visible = true;
        }
        //*******************************************************************************************

        protected void GVArticulos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idArt = Convert.ToInt32(GVArticulos.DataKeys[e.RowIndex].Value);
            using (alimentacionEntities context = new alimentacionEntities())
            {
                AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                menu_articulos detalle = context.menu_articulos.First(x => x.idMenu_Articulos == idArt);
                context.menu_articulos.Remove(detalle);
                context.SaveChanges();
                GVArticulos.DataBind();
            }
        }
        protected void GVArticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                menu_articulos detalle = EntityDataSourceExtensions.GetItemObject<DLLalimentos.menu_articulos>(e.Row.DataItem);
                if (Session["idArticuloRepetido"] != null)
                {
                    int id = (int)detalle.idArticulo;
                    int idRpetido = (int)Session["idArticuloRepetido"];
                    if (id == idRpetido)
                    {
                        e.Row.BackColor = Color.LightSalmon;
                    }
                }
                if (Session["idAcuerdoSeleccionado"] != null)
                {
                    AdministrarMenus adminMenus = new AdministrarMenus();
                    int idAcuerdo = 0;
                    int.TryParse(Session["idAcuerdoSeleccionado"].ToString(), out idAcuerdo);
                    //VERDADERO SI ES ACUERDO 2017 EN ADELANTE, FALSO EN CASO CONTRARIO
                    bool separacionGramajes = adminMenus.puedeEditarGramajes(idAcuerdo);

                    Label lblGramaje = e.Row.FindControl("lblGramajeCatalogo") as Label;
                    if (lblGramaje != null)
                    {
                        lblGramaje.Visible = !separacionGramajes;
                    }
                    lblGramaje = e.Row.FindControl("lblGramajeMenu") as Label;
                    if (lblGramaje != null)
                    {
                        lblGramaje.Visible = separacionGramajes;
                    }
                    TextBox txtEditGramaje = e.Row.FindControl("txtGramajeEditMenu") as TextBox;
                    if (txtEditGramaje != null)
                    {
                        txtEditGramaje.Visible = separacionGramajes;
                    }


                }
            }
            else if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == GVArticulos.EditIndex)
            {
                if (Session["puedeEditarMenus"] != null)
                {

                }
            }
        }
        protected void GVArticulos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            if (e.CommandName == "EliminarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = GVArticulos.Rows[index];
                int idArticulo = Convert.ToInt32(GVArticulos.DataKeys[selectedRow.RowIndex].Value);
                using (alimentacionEntities context = new alimentacionEntities())
                {
                    menu_articulos detalle = context.menu_articulos.First(x => x.idMenu_Articulos == idArticulo);
                    context.menu_articulos.Remove(detalle);
                    context.SaveChanges();
                    GVArticulos.DataBind();
                }
                GVArticulos.DataBind();
            }
            if (e.CommandName == "EditarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GVArticulos.EditIndex = index;
                GVArticulos.Columns[numColEditElim].Visible = false;
                GridViewRow selectedRow = GVArticulos.Rows[index];
                int idSolArtDetail = Convert.ToInt32(GVArticulos.DataKeys[selectedRow.RowIndex].Value);
                alimentacionEntities ctx = new alimentacionEntities();
                menu_articulos detalle = ctx.menu_articulos.Find(idSolArtDetail);
                //AdministrarMenus adminMenus = new AdministrarMenus();
                //Session["puedeEditarMenus"] = adminMenus.puedeEditarGramajes(detalle.cat_menu.idAcuerdo);
                Session["gramajeArtEdit"] = detalle.gramajeEnBruto == null ? 0 : detalle.gramajeEnBruto;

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
        protected void GVArticulos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            menu_articulos detalleEditado = new menu_articulos();
            detalleEditado.idMenu_Articulos = (int)e.Keys["idMenu_Articulos"];
            detalleEditado.uv = string.IsNullOrEmpty((string)e.OldValues["uv"]) ? 0 : decimal.Parse(e.OldValues["uv"].ToString());
            //detalleEditado.observacion = (string)e.OldValues["observacion"];
            detalleEditado.observacion = e.OldValues["observacion"] == null ? null : e.OldValues["observacion"].ToString();
            Session["articuloEditado"] = detalleEditado;
        }
        protected void GVArticulos_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {

        }

        protected void imgbtnActualizarArticulo_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.UpdateRow(GVArticulos.EditIndex, false);
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        }

        protected void imgbtnCancelarArticulo_Click(object sender, ImageClickEventArgs e)
        {
            GVArticulos.EditIndex = -1;
            GVArticulos.Columns[numColEditElim].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        }
        protected void fvAgregarArticulo_Load(object sender, EventArgs e)
        {
            ImageButton imgBtnBotonAgregar = fvAgregarArticulo.FindControl("imbtn_Agregar") as ImageButton;
            imgBtnBotonAgregar.Visible = Convert.ToBoolean(Session["seleccionado"]);
            imgBtnBotonAgregar.Enabled = Convert.ToBoolean(Session["seleccionado"]);

        }
        public class datosJson
        {
            public int id;      //idArticulo
            public string clv;  //Clave
            public string des;  //Descripción
            public string txt; //Concatenación de la clave mas la descripción
            public string um;   //Unidad de Medida
            public string ninv; //En Inventario
            public decimal? gr;   //Gramaje en Bruto
            public decimal? grOrig; //Gramaje Original
            public decimal? precio;
            public datosJson(int id, string clv, string des, string txt, string um, string ninv, decimal? gr, decimal? grOrig, decimal? precio)
            {
                this.id = id;
                this.clv = clv;
                this.des = des;
                this.txt = txt;
                this.um = um;
                this.ninv = ninv;
                this.gr = gr;
                this.grOrig = grOrig;
                this.precio = precio;
            }
            public datosJson() { }
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<datosJson> buscarArticulo(string texto, string idCat, string proveniencia)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(idCat) || string.IsNullOrEmpty(proveniencia))
            {
                return null;
            }
            else
            {
                int idCategoria = 0;
                int idAcuerdoSol = (int)HttpContext.Current.Session["idAcuerdoSeleccionado"];
                if (int.TryParse(idCat, out idCategoria) && idCategoria != 0 && (idAcuerdoSol != 0))
                {
                    try
                    {
                        DateTime fechaClave = new DateTime(2014, 09, 17);     //Un día antes de que se añadieran los artículos (18/09/2014)
                        if (proveniencia.Equals("CLAVE"))
                        {
                            alimentacionEntities ctx = new alimentacionEntities();
                            var query = (from articulo in ctx.cat_licitacion
                                         where articulo.cve.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria && articulo.activo == true
                                         && articulo.fechaRegistro > fechaClave && articulo.idAcuerdo == idAcuerdoSol
                                         select new datosJson
                                         {
                                             //id = articulo.idarticulo,
                                             //clv = SqlFunctions.Equals(articulo.cve, null) ? "S/D" : articulo.cve,
                                             //des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             //txt = SqlFunctions.Equals(articulo.cve, null) ? articulo.descripcion : articulo.cve + " | " + articulo.descripcion,
                                             //um = SqlFunctions.Equals(articulo.medida, null) ? "S/D" : articulo.medida.unidad_medida,
                                             //ninv = "",
                                             ////gr = SqlFunctions.Equals(articulo.cat_gramaje, null) ? -1 : articulo.cat_gramaje.gramajes
                                             //gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto
                                             id = articulo.idarticulo,
                                             clv = SqlFunctions.Equals(articulo.cve, null) ? "S/C" : articulo.cve,
                                             des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto,
                                             grOrig = SqlFunctions.Equals(articulo.gramajeOriginal, null) ? -1 : articulo.gramajeOriginal,
                                             txt = "",
                                             um = SqlFunctions.Equals(articulo.medida, null) ? "S/UM" : articulo.medida.unidad_medida,
                                             ninv = "",
                                             precio = SqlFunctions.Equals(articulo.precio, null) ? -1 : articulo.precio
                                         });
                            List<datosJson> resultado = new List<datosJson>();
                            foreach (datosJson articulo in query)
                            {
                                articulo.txt = articulo.clv + " | " + articulo.des + " | " + articulo.um + " | " + articulo.precio.Value.ToString("C", CultureInfo.CurrentCulture) + " | " + (articulo.gr == -1 ? "S/G Calculado" : "Gr. Calculado:" + articulo.gr) + " | " + (articulo.grOrig == -1 ? "S/G" : "Gr. Original:" + articulo.grOrig);
                                resultado.Add(articulo);
                            }
                            return resultado.ToList();
                        }
                        else if (proveniencia.Equals("DESCRIPCION"))
                        {
                            alimentacionEntities ctx = new alimentacionEntities();
                            var query = (from articulo in ctx.cat_licitacion
                                         where articulo.descripcion.ToLower().Contains(texto.ToLower()) && articulo.idtipocategoria == idCategoria && articulo.activo == true
                                         && articulo.fechaRegistro > fechaClave && articulo.idAcuerdo == idAcuerdoSol
                                         select new datosJson
                                         {
                                             id = articulo.idarticulo,
                                             clv = SqlFunctions.Equals(articulo.cve, null) ? "S/C" : articulo.cve,
                                             des = SqlFunctions.Equals(articulo.descripcion, null) ? "S/D" : articulo.descripcion,
                                             gr = SqlFunctions.Equals(articulo.gramajeEnBruto, null) ? -1 : articulo.gramajeEnBruto,
                                             grOrig = SqlFunctions.Equals(articulo.gramajeOriginal, null) ? -1 : articulo.gramajeOriginal,
                                             txt = "",
                                             um = SqlFunctions.Equals(articulo.medida, null) ? "S/UM" : articulo.medida.unidad_medida,
                                             ninv = "",
                                             precio = SqlFunctions.Equals(articulo.precio, null) ? 0 : articulo.precio
                                         });
                            //foreach (datosJson articulo in resultado)
                            //{
                            //    articulo.txt = articulo.clv + " | " + articulo.des + " | " + (articulo.gr == -1? "S/G" : ""+articulo.gr);
                            //    resultado.Where(dj => dj.id == articulo.id).FirstOrDefault().txt = articulo.txt;
                            //}
                            //return resultado.ToList();
                            List<datosJson> resultado = new List<datosJson>();
                            foreach (datosJson articulo in query)
                            {
                                articulo.txt = articulo.clv + " | " + articulo.des + " | " + articulo.um + " | " + articulo.precio.Value.ToString("C", CultureInfo.CurrentCulture) + " | " + (articulo.gr == -1 ? "S/G Calculado" : "Gr. Calculado:" + articulo.gr) + " | " + (articulo.grOrig == -1 ? "S/G" : "Gr. Original:" + articulo.grOrig);
                                resultado.Add(articulo);
                            }
                            return resultado.ToList();
                        }
                        else return null;
                    }
                    catch (Exception e) { return null; }
                }
                else
                    return null;
            }
        }

        #endregion

        #region Pagers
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
        protected void ddlSelectorArticulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            GVArticulos.PageIndex = ((DropDownList)sender).SelectedIndex;
        }

        protected void GVMenus_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVMenus, e.Row, this, "ddlSelectorMenu");
            }
        }
        protected void GVArticulos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVArticulos, e.Row, this, "ddlSelectorArticulo");
            }
        }
        protected void ddlSelectorMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            GVMenus.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        #endregion

        protected void ddlTipoCat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void fvAgregarArticulo_DataBound(object sender, EventArgs e)
        {
            ImageButton imgBtnBotonAgregar = fvAgregarArticulo.FindControl("imbtn_Agregar") as ImageButton;
            imgBtnBotonAgregar.Visible = Convert.ToBoolean(Session["seleccionado"]);
            imgBtnBotonAgregar.Enabled = Convert.ToBoolean(Session["seleccionado"]);
        }

        protected void ddlAcuerdo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["idMenuSeleccionado"] = 0;
            Session["idMenuSelecc2"] = 0;
            GVMenus.DataBind();

            Session["idAcuerdoSeleccionado"] = int.Parse(ddlAcuerdo.SelectedValue);
        }

        protected void rblReduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCantReduccion.Visible = rblReduccion.SelectedValue.Equals("1");
        }
    }
}