using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Inventario
{
    public partial class frmHistoricoMovimientos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvLoteMovimientos_SelectedIndexChanged(object sender, EventArgs e)
        {
            PanelD.Visible = true;
            PanelGral.Visible = false;
        }

        protected void btnVerPanel_Click(object sender, EventArgs e)
        {
            PanelD.Visible = false;
            PanelGral.Visible = true;
        }
    }
}