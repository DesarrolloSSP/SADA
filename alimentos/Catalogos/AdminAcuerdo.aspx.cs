using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Catalogos
{
    public partial class AdminAcuerdo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                chkacuerdo.Text = (DateTime.Now.Year + 1).ToString();
            }
        }
    }
}