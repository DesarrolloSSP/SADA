using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos
{
    public partial class InventarioControl : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            gdvInventario.DataBind();
            for (int i = 1; i <= gdvInventario.Rows.Count; i++)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //int idseleccionado = Convert.ToInt32(gdvInventario.SelectedValue.ToString());
                inventario ielemento = ctx.inventario.Where(x => x.idarticulo == i).FirstOrDefault();
               
                //int Cod = Convert.ToInt32(ielemento.cod);
                int a = Convert.ToInt32(ielemento.inventariomovil );
                int b = Convert.ToInt32(ielemento.cantidadminima);

                if (a <= b)
                {
                    gdvInventario.Rows[i-1].ForeColor = Color.Blue;
                }
                //if ( a == 0)
                //{
                //    gdvInventario.Rows[i].ForeColor = Color.Blue;
                //}
                //GridViewRow row = gdvInventario.Rows[i];
                //string str = gdvInventario.DataKeys[row.RowIndex]["SomeColumnName"];
            }

            //foreach (GridViewRow Fila in gdvInventario.Rows)
            //{
            //    GridViewRow row = gdvInventario.SelectedRow;

            //    if (row.Selected == true)
            //    {
            //        //Codigo blablabla
            //    }

            //    //operaciones  
                
            //    int fila = row.DataItemIndex;
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idseleccionado = Convert.ToInt32(gdvInventario.SelectedValue.ToString());
            //    //int i = Convert.ToInt32(row.Cells[2].Text);
            //    //inventario ielemento = ctx.inventarios.Where(x => x.cod == i).FirstOrDefault();
            //    inventario ielemento = ctx.inventarios.Where(x => x.id == idseleccionado).FirstOrDefault();
            //    int Cod = Convert.ToInt32(ielemento.cod);
            //    //TextBox cantidadTextBox = null;
            //    //cantidadTextBox = FormView1.FindControl("cantidadTextBox") as TextBox;

            //    //int a = Convert.ToInt32(cantidadTextBox.Text);
            //    //int b = Convert.ToInt32(ielemento.inventario_movil);
            //    //int c = b - a;

            //    int a = Convert.ToInt32(ielemento.fecha_inv_mov);
            //    int b = Convert.ToInt32(ielemento.cantidad_minima);

            //    if (a <= b)
            //    {
            //        gdvInventario.Rows[fila].ForeColor = Color.Yellow;
            //    }
            //    else
            //    {
            //        gdvInventario.DataBind();
            //    }
            //}
        }
    }
}