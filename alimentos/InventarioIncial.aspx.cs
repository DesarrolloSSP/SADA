using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos
{
    public partial class InventarioIncial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ddlClave_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = null;
            if (FormView1.Row != null)
                ddl = (DropDownList)FormView1.Row.FindControl("ddlClave");
            int i = Convert.ToInt32(ddl.SelectedValue.ToString());
            DropDownList ddlClasificacion = null;
            if (FormView1.Row != null)
                ddlClasificacion = (DropDownList)FormView1.Row.FindControl("ddlClasificacion");
            ddlClasificacion.SelectedValue = i.ToString();

            DropDownList ddlPrecio = null;
            if(FormView1.Row != null)
                ddlPrecio = (DropDownList)FormView1.Row.FindControl("ddlPrecio");
            ddlPrecio.SelectedValue = i.ToString();

            muestramedida(i);
        }

        protected void ddlClasificacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlClasificacion = null;
            if (FormView1.Row != null)
                ddlClasificacion = (DropDownList)FormView1.Row.FindControl("ddlClasificacion");
            int i = Convert.ToInt32(ddlClasificacion.SelectedValue.ToString());
           
            DropDownList dll = null;
            if (FormView1.Row != null)
                dll = (DropDownList)FormView1.Row.FindControl("ddlClave");
            dll.SelectedValue = i.ToString();
           
            DropDownList ddlPrecio = null;
            if (FormView1.Row != null)
                ddlPrecio = (DropDownList)FormView1.Row.FindControl("ddlPrecio");
            ddlPrecio.SelectedValue = i.ToString();

            muestramedida(i);
        }

        protected void muestramedida(int id)
        {

            DropDownList ddlMedida = null;
            alimentacionEntities ctx = new alimentacionEntities();
            cat_licitacion ielemento = ctx.cat_licitacion.Where(x => x.idarticulo == id).FirstOrDefault();
            ddlMedida = FormView1.FindControl("ddlMedida") as DropDownList;
            if (ddlMedida != null)
            {
                if (ielemento.medida != null)
                {
                    ddlMedida.SelectedValue = ielemento.medida.id.ToString();
                    ddlMedida.Enabled = true;
                }
                //
            }


        }

        protected void txtMinima_TextChanged(object sender, EventArgs e)
        {
            TextBox txtMinima = null;
            if (FormView1.Row != null)
                txtMinima = (TextBox)FormView1.Row.FindControl("txtMinima");
            int b = Convert.ToInt32(txtMinima.Text);

            TextBox txtReposicion = null;
            if (FormView1.Row != null)
                txtReposicion = (TextBox)FormView1.Row.FindControl("txtReposicion");
            int a = Convert.ToInt32(txtReposicion.Text);

            TextBox cantidad_minima = null;
            if (FormView1.Row != null)
                cantidad_minima = (TextBox)FormView1.Row.FindControl("cantidad_minimaTextBox");
            //int c = Convert.ToInt32(cantidad_minima.Text);
            int c = a * b;

            cantidad_minima.Text = c.ToString();
        }

        protected void txtReposicion_TextChanged(object sender, EventArgs e)
        {
             TextBox txtMinima = null;
            if (FormView1.Row != null)
                txtMinima = (TextBox)FormView1.Row.FindControl("txtMinima");
            int a = Convert.ToInt32(txtMinima.Text);

             TextBox txtReposicion = null;
            if (FormView1.Row != null)
                txtReposicion = (TextBox)FormView1.Row.FindControl("txtReposicion");
            int b = Convert.ToInt32(txtReposicion.Text);

            TextBox cantidad_minima = null;
            if (FormView1.Row != null)
                cantidad_minima = (TextBox)FormView1.Row.FindControl("cantidad_minimaTextBox");
            //int c = Convert.ToInt32(cantidad_minima.Text);
            int c = a * b;

            cantidad_minima.Text = c.ToString();
        }

        protected void txtConsumoMaximo_TextChanged(object sender, EventArgs e)
        {

            TextBox txtConsumoMaximo = null;
            if (FormView1.Row != null)
                txtConsumoMaximo = (TextBox)FormView1.Row.FindControl("txtConsumoMaximo");
            int a = Convert.ToInt32(txtConsumoMaximo.Text);

            TextBox txtTR = null;
            if (FormView1.Row != null)
                txtTR = (TextBox)FormView1.Row.FindControl("txtTR");
            int b = Convert.ToInt32(txtTR.Text);

            TextBox txtMinimoSuma = null;
            if (FormView1.Row != null)
                txtMinimoSuma = (TextBox)FormView1.Row.FindControl("txtMinimoSuma");
            

            TextBox cantidad_minima = null;
            if (FormView1.Row != null)
                cantidad_minima = (TextBox)FormView1.Row.FindControl("cantidad_minimaTextBox");

            txtMinimoSuma.Text = cantidad_minima.Text;

            int c = Convert.ToInt32(txtMinimoSuma.Text);

            TextBox cantidad_maximaTextBox = null;
            if (FormView1.Row != null)
                cantidad_maximaTextBox = (TextBox)FormView1.Row.FindControl("cantidad_maximaTextBox");
            

            int d = a * b + c;
            cantidad_maximaTextBox.Text = d.ToString();
            
        }

        protected void txtTR_TextChanged(object sender, EventArgs e)
        {
            TextBox txtConsumoMaximo = null;
            if (FormView1.Row != null)
                txtConsumoMaximo = (TextBox)FormView1.Row.FindControl("txtConsumoMaximo");
            int a = Convert.ToInt32(txtConsumoMaximo.Text);

            TextBox txtTR = null;
            if (FormView1.Row != null)
                txtTR = (TextBox)FormView1.Row.FindControl("txtTR");
            int b = Convert.ToInt32(txtTR.Text);

            TextBox txtMinimoSuma = null;
            if (FormView1.Row != null)
                txtMinimoSuma = (TextBox)FormView1.Row.FindControl("txtMinimoSuma");


            TextBox cantidad_minima = null;
            if (FormView1.Row != null)
                cantidad_minima = (TextBox)FormView1.Row.FindControl("cantidad_minimaTextBox");

            txtMinimoSuma.Text = cantidad_minima.Text;

            int c = Convert.ToInt32(txtMinimoSuma.Text);

            TextBox cantidad_maximaTextBox = null;
            if (FormView1.Row != null)
                cantidad_maximaTextBox = (TextBox)FormView1.Row.FindControl("cantidad_maximaTextBox");


            int d = a * b + c;
            cantidad_maximaTextBox.Text = d.ToString();
        }

        protected void txtMinimoSuma_TextChanged(object sender, EventArgs e)
        {

        }

        protected void FormView1_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            //solicitud_articulos ielemento = ctx.solicitud_articulos.Where(x => x.fecha == null).FirstOrDefault();

            DropDownList ddlClave = null;
            if (FormView1.Row != null)
                ddlClave = (DropDownList)FormView1.Row.FindControl("ddlClave");

            e.Values["cod"] = ddlClave.SelectedValue;

            TextBox inventario_inicialTextBox = null;
            if (FormView1.Row != null)
                inventario_inicialTextBox = (TextBox)FormView1.Row.FindControl("inventario_inicialTextBox");

            e.Values["inventario_movil"] = inventario_inicialTextBox.Text;

            TextBox cantidad_minimaTextBox = null;
            if (FormView1.Row != null)
                cantidad_minimaTextBox = (TextBox)FormView1.Row.FindControl("cantidad_minimaTextBox");

            e.Values["cantidad_minima"] = cantidad_minimaTextBox.Text;

            TextBox cantidad_maximaTextBox = null;
            if (FormView1.Row != null)
                cantidad_maximaTextBox = (TextBox)FormView1.Row.FindControl("cantidad_maximaTextBox");

            e.Values["cantidad_maxima"] = cantidad_maximaTextBox.Text;

            GridView1.DataBind();
        }

        protected void FormView1_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            GridView1.DataBind();
        }
    }
}