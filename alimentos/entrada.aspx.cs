using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos
{
    public partial class entrada : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void FormView1_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            gvEntrada.DataBind();
            gvInventario.DataBind();
        }

        protected void ddlClave_SelectedIndexChanged(object sender, EventArgs e)
        {

            DropDownList ddl = null;
            if (FormView1.Row != null)
                ddl = (DropDownList)FormView1.Row.FindControl("ddlClave");
            int i = Convert.ToInt32(ddl.SelectedValue.ToString());
            DropDownList ddlconcepto = null;
            if (FormView1.Row != null)
                ddlconcepto = (DropDownList)FormView1.Row.FindControl("ddlDescripcion");
            ddlconcepto.SelectedValue = i.ToString();
        }

        protected void ddlDescripcion_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlconcepto = null;
            if (FormView1.Row != null)
                ddlconcepto = (DropDownList)FormView1.Row.FindControl("ddlDescripcion");
            int i = Convert.ToInt32(ddlconcepto.SelectedValue.ToString());
            DropDownList dll = null;
            if (FormView1.Row != null)
                dll = (DropDownList)FormView1.Row.FindControl("ddlClave");
            dll.SelectedValue = i.ToString();
        }

        protected void FormView1_ItemInserting(object sender, FormViewInsertEventArgs e)
        {

            DropDownList ddlClave = null;
            if (FormView1.Row != null)
                ddlClave = (DropDownList)FormView1.Row.FindControl("ddlClave");

            e.Values["idarticulo"] = Convert.ToInt32(ddlClave.SelectedValue);

            alimentacionEntities ctx = new alimentacionEntities();

            int i = Convert.ToInt32(ddlClave.SelectedValue);
            inventario ielemento = ctx.inventario.Where(x => x.idarticulo == i).FirstOrDefault();
            
            TextBox cantidadTextBox = null;
            cantidadTextBox = FormView1.FindControl("cantidadTextBox") as TextBox;            
            ielemento.inventariomovil = Convert.ToInt32(ielemento.inventariomovil) + Convert.ToInt32(cantidadTextBox.Text);

            //Se registran datos referentes al movimiento, en este caso de entrada a almacén.
            /*movimientos entradaarticulos = new movimientos();

            DropDownList ddlTipoMovimiento = null;
                if (FormView1.Row != null)
                    ddlTipoMovimiento = (DropDownList)FormView1.Row.FindControl("ddlTipoMovimiento");
                int idtipomovimiento = Convert.ToInt32(ddlTipoMovimiento.SelectedValue);

                DropDownList ddlEstadoProducto = null;
                if (FormView1.Row != null)
                    ddlEstadoProducto = (DropDownList)FormView1.Row.FindControl("ddlEstadoProducto");
                int idestadoproducto = Convert.ToInt32(ddlEstadoProducto.SelectedValue);

                entradaarticulos.idtipomovimiento = idtipomovimiento;
                entradaarticulos.idmotivomovimiento = 5;
                entradaarticulos.idarticulo = Convert.ToInt32(e.Values["idarticulo"].ToString());
                entradaarticulos.cantidad = Convert.ToInt32(cantidadTextBox.Text);                
                entradaarticulos.fechamovimiento = DateTime.Now;
                entradaarticulos.hora = DateTime.Now.TimeOfDay;
                entradaarticulos.idestadoproducto = idestadoproducto;
                TextBox txtobservaciones = FormView1.FindControl("observacionTextBox") as TextBox;
                entradaarticulos.observacion = txtobservaciones.Text;
                entradaarticulos.iddelegacion = 1;
                entradaarticulos.idinventario = null;
                entradaarticulos.fecharegistro = DateTime.Now;
            */
            ctx.SaveChanges();
            gvEntrada.DataBind();
            gvInventario.DataBind();
        }

        protected void edsMovimiento_Selecting(object sender, EntityDataSourceSelectingEventArgs e)
        {

        }

        protected void edsEstadoProducto_Selecting(object sender, EntityDataSourceSelectingEventArgs e)
        {

        }
    }
}