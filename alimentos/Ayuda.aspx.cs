using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos
{
    public partial class Ayuda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                acordPane_Manual_Capturista.Visible = (User.IsInRole(AdministrarPersonas.CargoCapturista));
                acordPane_Manual_Revisor.Visible = (User.IsInRole(AdministrarPersonas.CargoValidador));
                acordPane_Manual_CrearSolicitud.Visible = true;
                //if (User.IsInRole(AdministrarPersonas.CargoValidadorAbast) || User.IsInRole(AdministrarPersonas.CargoAdmonAbast))
                //{
                //    imgEstatus.ImageUrl = "~/Reportes/EstatusDeLaSolicitud_v2.0.png";
                //}
                //else
                //{
                //    imgEstatus.ImageUrl = "~/Reportes/EstatusDeLaSolicitud_v1.6_FondoBlanco.png";
                //}
                //imgEstatus.ImageUrl = "~/Reportes/EstatusDeLaSolicitud_2_6.png";
                //imgEstatus.ImageUrl = "~/Reportes/EstatusDeLaSolicitud_2_8.png";
                imgEstatus.ImageUrl = "~/Reportes/EstatusDeLaSolicitud_3_4.png";
            }
        }

        protected void descargarManual(object sender, EventArgs e)
        {
            string path = "";
            if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            {
                path = Server.MapPath("Reportes/Manual_SADA_Capturista.pdf");
            }
            else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            {
                path = Server.MapPath("Reportes/Manual_SADA_RevisorSolicitudes.pdf");
            }
            descargarPDF(path, "Manual_SADA_v1.6");
        }
        protected void descargarPDF(string path, string nombrePDF)
        {
            byte[] bytes = System.IO.File.ReadAllBytes(path);

            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + nombrePDF + "." + "pdf");
            HttpContext.Current.Response.BinaryWrite(bytes);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
        protected void btnManualCreacion_Click(object sender, EventArgs e)
        {
            string path = Server.MapPath("Reportes/Manual_SADA_v2_8_LlenadoSolicitud.pdf");
            descargarPDF(path, "Manual_SADA_LlenadoSolicitud");
        }
    }
}