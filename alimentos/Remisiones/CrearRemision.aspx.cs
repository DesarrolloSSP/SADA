using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Remisiones
{
    public partial class CrearRemision : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idSolicitudRem"] != null)
                {
                    if (Session["idSolRem"] != null) { Session["idSolRem"] = null; }  //Por si navegaste con flechas del navegador o menús que no se quede el idsollicitud con un valor
                    int idsol = (int)Session["idSolicitudRem"];
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Where(x => x.id.Equals(idsol)).FirstOrDefault();
                    lblFolio.Text = solicitud.folio.ToString();
                    lblDelegacion.Text = solicitud.delegaciones.delegacion;
                    if (solicitud.dia_surtir != null)
                    {
                        DateTime diasurtir = (DateTime)solicitud.dia_surtir;
                        lblDiaSurtir.Text = diasurtir.ToString(" MMMM dd, yyyy");
                        lblPeriodoConsumo.Text = solicitud.periodo_consumo;
                    }

                    try
                    {
                        if (!solicitud.folioRequisicion.Equals(""))
                        {
                            txtFolioRequ.Text = solicitud.folioRequisicion;
                        }
                    }
                    catch (Exception ex) { }
                    edsArticulos.WhereParameters[0].DefaultValue = idsol.ToString();
                    edsArticulos.DataBind();
                    GVArticulos.DataBind();

                    //Session["PersEnlaceAdmin"] = solicitud.delegaciones.cat_personas.Where(x => x.CargoPersona.Equals("Enlace Administrativo")).FirstOrDefault();
                    AdministrarPersonas addorPers = new AdministrarPersonas();
                    Session["PersEnlaceAdmin"] =addorPers.getRecientePersonaXCargoEnUnaDeleg(solicitud.delegaciones.iddelegacion,AdministrarPersonas.CargoEnlace, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                    Session["idSolRem"] = idsol;
                    Session["idSolicitudRem"] = null;

                    ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
                    scriptManager.RegisterPostBackControl(this.btnRemision);
                }
                else
                {
                    Response.Redirect("~/Remisiones/ControlRemisiones");
                }
            }
        }
        //private cat_personas getRecientePersonaXCargo(delegaciones delegacion, string puesto)
        //{
        //    cat_personas persona = new cat_personas();
        //    List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
        //    IOrderedEnumerable<delegaciones_personas> listaPersonas = (listaRelacionDelPers.Where(rdp=>rdp.cat_personas.CargoPersona == puesto).OrderByDescending(lrdp=>lrdp.fechaRegistro));
        //    if (listaPersonas.ToList().Count!=0)
        //        persona = listaPersonas.FirstOrDefault().cat_personas;
        //    return persona;
        //}
        protected void btnRemision_Click(object sender, EventArgs e)
        {
            try
            {

                alimentacionEntities ctx = new alimentacionEntities();
                foreach (GridViewRow r in GVArticulos.Rows)
                {
                    if (r.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox CBRemision = r.FindControl("CBRemision") as CheckBox;
                        TextBox ObservacionesReq = r.FindControl("ObservacionesReq") as TextBox;
                        if (CBRemision != null)
                        {
                            int y = (int)GVArticulos.DataKeys[r.DataItemIndex].Value;
                            if (CBRemision.Checked == true)
                            {
                                solicitud_art_detail articulo = ctx.solicitud_art_details.Where(x => x.id.Equals(y)).FirstOrDefault();
                                articulo.checkRequisicion = true;
                                articulo.obserRequisicion = ObservacionesReq.Text;
                                articulo.inventario = false;
                            }
                        }
                    }
                }

                int idsolicitud = (int)Session["idSolRem"];
                cat_personas persona = (cat_personas)Session["PersEnlaceAdmin"];

                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(x => x.id.Equals(idsolicitud)).FirstOrDefault();
                solicitud.folioRequisicion = txtFolioRequ.Text;

                if (solicitud.solicitud_art_details.All(x => x.checkRequisicion == true))
                {
                    solicitud.status = 8;   //ENTREGADA
                }
                else
                {
                    solicitud.status = 7; // ENTREGADA INCOMPLETA
                }
                ctx.SaveChanges();

                ctx.sp_ILoteMovimientosEntrada(idsolicitud, persona.idpersona, User.Identity.Name);
                Session["idSolRem"] = null;
                Session["PersEnlaceAdmin"] = null;
                ClientScript.RegisterStartupScript(this.GetType(), "Remision Creada", @"<script type='text/javascript'>;setTimeout(function(){alert('Remisión Creada con Éxito')}, 500)</script>");
                Response.Redirect("~/Remisiones/ControlRemisiones", false);
            }
            catch (Exception ex)
            {

            }
        }

        protected void GVArticulos_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            CheckBox chk = (CheckBox)e.Row.FindControl("CBRemision");
            if (chk != null)
            {
                chk.Enabled = !chk.Checked;
            }
        }
    }
}