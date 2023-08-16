using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Pruebas
{
    public partial class Pruebas_Procedimientos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void probarSplit_Click(object sender, EventArgs e)
        {
            string texto = origen.Text;
            string[] segmentado = texto.Split('-');
            foreach (string txt in segmentado)
            {
                txtResultado_1.Text += txt + " | ";
            }
        }
    }
}