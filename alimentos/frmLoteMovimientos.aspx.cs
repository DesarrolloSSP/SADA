using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos
{
    public partial class frmLoteMovimientos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ddlTipoMotivo.SelectedValue = "2";    
            }
        }
        protected void llenargridinventario(int idDelegacion)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //var xInventario = from a in ctx.inventario
            //                  where a.iddelegacion == idDelegacion
            //                  select new { a.cantidadexistir , cantidadmaxima = a.cat_licitacion.Maximo ,cantidadminima = a.cat_licitacion.Minimo  ,
            //                      a.fechainventarioinicial , 
            //                      a.fechainventariomovil , a.idarticulo , a.iddelegacion , a.idinventario , 
            //                      a.idtipocategoria , a.inventarioinicial , a.inventariomovil ,  
            //                      Concepto = a.cat_licitacion.descripcion , Gramaje = a.cat_licitacion.cat_gramaje.gramajes , 
            //                      UMedida = a.cat_licitacion.medida.unidad_medida ,  Categoria = a.cat_licitacion.tipo_cat.tipocategoria   };
            //gvInventario.DataSource = xInventario.ToList();
            //gvInventario.DataBind();

            //DateTime quioraes =  ctx.sp_prueba(true).FirstOrDefault ().Value;
        }

        

        protected void ddlDelegacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            int iddelegacion;
            if (ddlDelegacion.SelectedIndex > 0)
            {
                iddelegacion = int.Parse(ddlDelegacion.SelectedValue.ToString ());
                llenargridinventario(iddelegacion);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //LotedeMovimientos iLote = GuardarEncabezado(ctx);

            //foreach (GridViewRow r in gvInventario.Rows)
            //{
            //    if (r.RowType == DataControlRowType.DataRow)
            //    {
            //        TextBox txtCantidadSalida = r.FindControl("txtSalida") as TextBox;
            //        if (txtCantidadSalida != null)
            //        {

            //            if (txtCantidadSalida.Text.Length > 0 )
            //            {
            //                int y = int.Parse(gvInventario.DataKeys[r.DataItemIndex].Value.ToString());
            //                decimal x = decimal.Parse(txtCantidadSalida.Text);

            //                inventario iInventario = ctx.inventario.FirstOrDefault(b => b.idinventario == y);

            //                iInventario.inventariomovil = iInventario.inventariomovil - x ;                                

            //                movimientos iNuevoMovimiento =  new movimientos () 
            //                { cantidad = x, fechamovimiento = DateTime.Now , fecharegistro = DateTime.Now ,  idarticulo = y, observacion ="" } ;
            //                iLote.movimientos.Add(iNuevoMovimiento );

            //                //ctx.movimientos.Add (new movimientos () { cantidad = x, fechamovimiento = DateTime.Now , fecharegistro = } 

            //            }
            //        }
            //    }
            //}
            //ctx.LotedeMovimientos.Add(iLote);
            ////Método de sacar de inventario
            //ctx.SaveChanges();
            //gvInventario.DataBind();
        }

        protected void gvInventario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblCantidadMaxima = e.Row.FindControl("lblcantidadmaxima") as Label ;
                    Label lblCantidadMinima = e.Row.FindControl("lblcantidadminima") as Label;
                    Label lblInventarioMovil = e.Row.FindControl("lblinventariomovil") as Label;
                    
                    
                    TextBox txtCantidadSalida = e.Row.FindControl("txtSalida") as TextBox;
                    RangeValidator rv = e.Row.FindControl ("RangeValidator6") as RangeValidator ;
                    if (rv != null)
                    {
                        rv.MaximumValue = lblInventarioMovil.Text;
                    }
                }
            

        }

        //protected  LotedeMovimientos GuardarEncabezado(alimentacionEntities ctx  )
        //{
        //    int iddlAutoriza, iddlDelegacion, iddlEntrega, iddlRecibe, iddlTipoMotivo, iddlTipoProposito;

        //    int.TryParse (ddlAutoriza.SelectedValue , out iddlAutoriza );
        //    int.TryParse(ddlDelegacion.SelectedValue, out  iddlDelegacion);
        //    int.TryParse(ddlEntrega.SelectedValue, out iddlEntrega);
        //    int.TryParse(ddlRecibe.SelectedValue, out iddlRecibe);
        //    int.TryParse(ddlTipoMotivo.SelectedValue, out iddlTipoMotivo);
        //    int.TryParse(ddlTipoProposito.SelectedValue, out iddlTipoProposito);




        //    return new LotedeMovimientos() { idautorizo = iddlAutoriza, iddelegacion = iddlDelegacion, 
        //        identrego = iddlEntrega, idmotivomovimiento = iddlTipoMotivo, idrecibio = iddlRecibe, 
        //        idtipomovimiento = iddlTipoProposito , factura = "", fechapago = null, fecha = DateTime.Now ,  
        //        proposito = txtProposito.Text , username = User.Identity.Name };


        //}
    }
}