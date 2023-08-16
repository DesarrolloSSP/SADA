using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.OfAbastecimientos.Retroactivo
{
    public partial class CambioDeFechas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }

        protected void gvSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int nFila = 0;
            if (int.TryParse(e.CommandArgument.ToString(), out nFila))
            {
                int idReg = 0;
                if (int.TryParse(gvSolicitudes.DataKeys[nFila].Value.ToString(), out idReg))
                {
                    if (e.CommandName.Equals("Editar"))
                    {
                        gvSolicitudes.EditIndex = nFila;
                        gvSolicitudes.DataBind();
                    }
                }
            }
        }

        protected void gvSolicitudes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtFechaGuardado = gvSolicitudes.Rows[e.RowIndex].FindControl("txtFechaGuardado") as TextBox;
            if (txtFechaGuardado != null)
            {
                DateTime fechaNueva = new DateTime();
                if (DateTime.TryParse(txtFechaGuardado.Text, out fechaNueva))
                {
                    int idSol = (int)e.Keys["id"];
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSol);
                    if (solicitud != null)
                    {
                        fechaNueva = new DateTime(fechaNueva.Year, fechaNueva.Month, fechaNueva.Day, solicitud.fechaGuardado.Value.Hour, solicitud.fechaGuardado.Value.Minute, solicitud.fechaGuardado.Value.Second);
                        string texto = $"CAMBIO DE FECHA DE GUARDADO. FECHA ANTERIOR:{solicitud.fechaGuardado.Value.ToString("dd/MM/yyyy hh:ss tt")} | FECHA NUEVA:{fechaNueva.ToString("dd/MM/yyyy hh:ss tt")}";
                        AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
                        addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Edición_de_Solicitud, solicitud, User.Identity.Name,texto);
                        e.NewValues["fechaGuardado"] = fechaNueva;
                    }
                }
                else
                {
                    e.NewValues["fechaGuardado"] = e.OldValues["fechaGuardado"];
                }
            }
        }

        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            gvSolicitudes.UpdateRow(gvSolicitudes.EditIndex, false);
            gvSolicitudes.EditIndex = -1;
            gvSolicitudes.DataBind();
        }

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            gvSolicitudes.EditIndex = -1;
            gvSolicitudes.DataBind();
        }
    }
}