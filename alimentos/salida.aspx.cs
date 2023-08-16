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
    public partial class salida : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void FormView1_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            int idseleccionado = Convert.ToInt32(gvInventario.SelectedValue.ToString());


            e.Values["idinventario"] = Convert.ToInt32(gvInventario.SelectedDataKey.Value);

            GridViewRow row = gvInventario.SelectedRow;

            DropDownList ddlLicitacion = null;
            if (FormView1.Row != null)
                ddlLicitacion = (DropDownList)FormView1.Row.FindControl("ddlLicitacion");

            e.Values["idarticulo"] = Convert.ToInt32(ddlLicitacion.SelectedValue);

            alimentacionEntities ctx = new alimentacionEntities();
            

            inventario ielemento = ctx.inventario.Where(x => x.idinventario == idseleccionado).FirstOrDefault();
            int cod = Convert.ToInt32(ielemento.idarticulo);

            TextBox cantidadTextBox = null;
            cantidadTextBox = FormView1.FindControl("cantidadTextBox") as TextBox;
            int a = Convert.ToInt32(cantidadTextBox.Text);
            int b = Convert.ToInt32(ielemento.inventariomovil);
            int c = b - a;
            ielemento.inventariomovil = c;

            ctx.SaveChanges();
            gvInventario.DataBind();
            gvSalida.DataBind();

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the currently selected row using the SelectedRow property.
            GridViewRow row = gvInventario.SelectedRow;
            gvInventario.DataBind();
            // Display the first name from the selected row.
            // In this example, the third column (index 2) contains
            // the first name.


            int idseleccionado = Convert.ToInt32(gvInventario.SelectedValue.ToString());            

            alimentacionEntities ctx = new alimentacionEntities();

            
            inventario ielemento = ctx.inventario.Where(x => x.idinventario == idseleccionado).FirstOrDefault();

            
            
            DropDownList ddlLicitacion = null;
            if (FormView1.Row != null)
                ddlLicitacion = (DropDownList)FormView1.Row.FindControl("ddlLicitacion");
            
            int a = Convert.ToInt32(ielemento.idarticulo);
            ddlLicitacion.SelectedValue = a.ToString();
        }
        
        protected void cantidadTextBox_TextChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvInventario.SelectedRow;
            int fila = row.DataItemIndex;
            alimentacionEntities ctx = new alimentacionEntities();
            int idseleccionado = Convert.ToInt32(gvInventario.SelectedValue.ToString());
            
            inventario ielemento = ctx.inventario.Where(x => x.idinventario == idseleccionado).FirstOrDefault();
            int Cod = Convert.ToInt32(ielemento.idarticulo);
            TextBox cantidadTextBox = null;
            cantidadTextBox = FormView1.FindControl("cantidadTextBox") as TextBox;

            int a = Convert.ToInt32(cantidadTextBox.Text);
            int b = Convert.ToInt32(ielemento.inventariomovil);
            int c = b - a;

            if (a >= b)
            {
                gvInventario.Rows[fila].ForeColor = Color.Red;
            }
            else
            {

            }

            
        }

        protected void FormView1_PageIndexChanging(object sender, FormViewPageEventArgs e)
        {

        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}