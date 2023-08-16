using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Data.Objects;

namespace alimentos.OfAbastFuerzaCivil
{
    public partial class BandejaSolicitudesFC : System.Web.UI.Page
    {
        private int numColVerReporte = 16;
        private int numColEditar = 17;
        private int numColReutilizar = 18;
        private int numColCambiarEstatus = 19;
        private int numColAceptarCancelar = 20;

        private static int ID_TIPODESTINO_MARITIMO = 4;
        private static int ID_TIPODESTINO_MODULO = 13;
        private static int ID_TIPODESTINO_CABALLERIA = 2;
        private static int ID_TIPODESTINO_AGRUPAMIENTO = 1;
        private static int ID_TIPODESTINO_CABALGATAS = 6;
        private static int ID_TIPODESTINO_FESSP = 12;
        private static int ID_TIPODESTINO_FUERZACIVIL = 22;
        private static int ID_TIPODESTINO_PEC = 17;

        private static int ID_OPERATIVO_EMERGENTE = 23;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mostrarDefault();
            }
        }
        protected int ObtenerIDAcuerdoPagina()
        {
            int idAcuerdo = int.Parse(hfIdAcuerdoActual.Value);
            idAcuerdo = idAcuerdo != 0 ? idAcuerdo : AdministrarAcuerdos.GetIdAcuerdoActual();
            return idAcuerdo;
        }
        protected void mostrarDefault()
        {
            int idAcuerdoActual = AdministrarAcuerdos.GetIdAcuerdoActual();
            hfIdAcuerdoActual.Value = idAcuerdoActual.ToString();

            Session["NombreUsuario"] = null;
            Session["idUsuario"] = null;
            Session["cargoUsuario"] = "";
            DDLStatus.SelectedIndex = 0;
            Session["cargoUsuario"] = AdministrarPersonas.CargoValidador;
            Session["NombreUsuario"] = null;
            lblFiltroCreadoPor.Visible = true;
            txtFiltroCreadoPor.Visible = true;
            solicitud_articulos s = new solicitud_articulos();
            edsSolicitud.Where =
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + ")";
            edsSolicitud.DataBind();
            GVSolicitudes.DataBind();
        }
        private void llenarSemana(out string diaInico, out string diaFinal)
        {
            DateTime hoy = DateTime.Now;
            int diaDelAñoInicio = hoy.DayOfYear;
            int diaDelAñoFinal = hoy.DayOfYear;
            switch (hoy.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    diaDelAñoInicio -= 7;
                    diaDelAñoFinal += 6;

                    break;
                case DayOfWeek.Tuesday:
                    diaDelAñoInicio -= 8;
                    diaDelAñoFinal += 5;
                    break;
                case DayOfWeek.Wednesday:
                    diaDelAñoInicio -= 9;
                    diaDelAñoFinal += 4;
                    break;
                case DayOfWeek.Thursday:
                    diaDelAñoInicio -= 10;
                    diaDelAñoFinal += 3;
                    break;
                case DayOfWeek.Friday:
                    diaDelAñoInicio -= 11;
                    diaDelAñoFinal += 2;
                    break;
                case DayOfWeek.Saturday:
                    diaDelAñoInicio -= 12;
                    diaDelAñoFinal += 1;
                    break;
                case DayOfWeek.Sunday:
                    diaDelAñoInicio -= 13;
                    break;
            }
            DateTime fechaInicial = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoInicio - 1);
            DateTime fechaFinal = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoFinal - 1);
            diaInico = fechaInicial.ToShortDateString();
            diaFinal = fechaFinal.ToShortDateString();
        }
        static class EntityDataSourceExtensions
        {
            public static TEntity GetItemObject<TEntity>(object dataItem) where TEntity : class
            {
                var entity = dataItem as TEntity;
                if (entity != null)
                {
                    return entity;
                }
                var td = dataItem as ICustomTypeDescriptor;
                if (td != null)
                {
                    return (TEntity)td.GetPropertyOwner(null);
                }
                return null;
            }
        }
        protected bool solicitudCreadaEnGuardia(int idSolicitud)
        {
            if (idSolicitud != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitud != null && solicitud.realizadoEnGuardia != null)
                {
                    return (bool)solicitud.realizadoEnGuardia;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        protected void comportamientoBotones(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            solicitud_articulos solicitud = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem);
            ImageButton boton = (ImageButton)fila.FindControl("imgBtnEditar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeEditarse(idStatus);
            }
            boton = (ImageButton)fila.FindControl("imgBtnRevisar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeValidarse(idStatus, Session["cargoUsuario"].ToString());
            }
            boton = (ImageButton)fila.FindControl("imgBtnReutilizar");
            if (boton != null)
            {
                AdministrarPersonas addorPers = new AdministrarPersonas();
                var idPersona = Session["idUsuario"];
                if (solicitud.realizadoEnGuardia != null && (bool)solicitud.realizadoEnGuardia && idPersona != null && !addorPers.estaEnGuardia(DateTime.Now, (int)idPersona) && !addorPers.estaActivaRelPerDeleg((int)idPersona, (int)solicitud.delegacion))
                {
                    boton.Visible = false;
                }
                else
                {
                    boton.Visible = administrador.PuedeReutilizarse(idStatus);
                }
            }
            boton = (ImageButton)fila.FindControl("imgBtnModificarStatus");
            if (boton != null)
            {
                AdministrarEstatus addorStatus = new AdministrarEstatus();

                //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);
                boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1);
            }

        }
      
        protected void comportamientoColores(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            int rojo; int verde; int azul;
            administrador.getColorDeEstatus(idStatus, out rojo, out verde, out azul);
            Label lblStatus = (Label)fila.FindControl("lblStatus");
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            var enGuardia = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem).realizadoEnGuardia;
            if (enGuardia != null && (bool)enGuardia)
            {
                lblStatus.Text += "*";
                lblStatus.ToolTip += "Realizada en Guardia";
            }
        }
        protected void GVSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex)
                {
                    AdministrarEstatus addor = new AdministrarEstatus();
                    solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    DropDownList ddlCambiaStatus = (DropDownList)e.Row.FindControl("GVDDLStatus");
                    int idStatus = (int)solicitudActual.status;
                    ddlCambiaStatus.Items.Clear();
                    AdministrarEstatus addorStatus = new AdministrarEstatus();
                    ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                    ddlCambiaStatus.DataBind();
                    ddlCambiaStatus.Items.FindByValue(idStatus.ToString()).Selected = true;
                }
                else
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        AdministrarEstatus addor = new AdministrarEstatus();
                        solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                        comportamientoBotones((int)solicitudActual.status, addor, e.Row);
                        comportamientoColores((int)solicitudActual.status, addor, e.Row);
                    }
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditarSolicitud")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Edicion;
                    Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
                }
            }
            else if (e.CommandName == "ReutilizarSolicitud")
            {
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    int idSol = (int)GVSolicitudes.DataKeys[nrow].Value;
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitudSeleccionada = ctx.solicitud_articulos.Find(idSol);
                    solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == solicitudSeleccionada.delegacion).AsEnumerable().LastOrDefault();
                    AdministrarPersonas adorPers = new AdministrarPersonas();
                    cat_personas persona = ctx.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
                    if (solicitudSeleccionada.realizadoEnGuardia != null && (bool)solicitudSeleccionada.realizadoEnGuardia && persona != null && !adorPers.estaEnGuardia(DateTime.Now, persona.idpersona) && !adorPers.estaActivaRelPerDeleg(persona.idpersona, (int)solicitudSeleccionada.delegacion))
                    {
                        lbl_msj.Text = "La solicitud con folio ´" + solicitudSeleccionada.folio +
                                    "´ No puede ser reutilizada debido a que fue elaborada en guardia ´" +
                                    ultimaSolicitud.folio + "´. Se podrá reutilizar cuando tenga guardia de nuevo.";
                        mpe_msj.Show();
                    }
                    else
                    {
                        if (ultimaSolicitud != null)
                        {
                            if (ultimaSolicitud.enuso == false)
                            {
                                ////Session["idSolicitud"] = idSol;
                                ////Session["Accion_Solicitud"] = ElaboracionSolicitud.Accion.Clonacion;
                                ////Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
                                //Session["idSolicitud"] = idSol;
                                //Session["Accion_Solicitud"] = ElaboracionSolicitud.Accion.Clonacion;

                                //string mensaje = "¿Está seguro de reutilizar la solicitud? Reutilizarla generará un nuevo folio. ";
                                //lbl_ConfirmarReutilizacion.Text = mensaje;
                                ////if (solicitudSeleccionada.idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2014)
                                ////{
                                ////    lbl_ConfirmarReutilizacion.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada contiene artículos pertenecientes al Acuerdo 2014, por lo que se reutilizará <b>SIN ARTÍCULOS</b>";
                                ////}
                                //if (solicitudSeleccionada.idAcuerdo != ObtenerIDAcuerdoPagina())
                                //{
                                //    if (solicitudSeleccionada.idMenuUtilizado != null)
                                //    {
                                //        lbl_ConfirmarReutilizacion.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada hace uso de un menú que pertenece a un acuerdo/contrato diferente al actual por lo que se reutilizará <b>SIN ARTÍCULOS</b>, deberá seleccionar un <b>NUEVO MENÚ</b> del acuerdo/contrato actual en caso de requerirlo";
                                //    }
                                //    else
                                //    {
                                //        lbl_ConfirmarReutilizacion.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada contiene artículos pertenecientes a un acuerdo/contrato anterior, por lo que al reutilizarla<b> los artículos PUEDEN O NO ser agregados en su totalidad</b> dependiendo de si están presentes en el nuevo acuerdo, deberá revisar los artículos agregados";
                                //    }

                                //}
                                //mpe_ConfirmaReutilizacion.Show();


                                

                                
                                solicitud_articulos solicitudPrevia = ctx.solicitud_articulos.Where(s => s.folio.Equals(solicitudSeleccionada.folio + "-R")).FirstOrDefault();
                                if (solicitudPrevia != null || solicitudSeleccionada.folio.Contains("-R"))
                                {
                                    //Ya existe una reposición de esa solicitud, así que no se puede crear otra
                                    Session["idSolicitud"] = idSol;
                                    Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion;
                                    lbl_ConfirmarReutilizacionNormal.Text = "¿Está seguro de reutilizar la solicitud? Reutilizarla generará un nuevo folio.";
                                    if (solicitudSeleccionada.idAcuerdo != ObtenerIDAcuerdoPagina())
                                    {
                                        if (solicitudSeleccionada.idMenuUtilizado != null)
                                        {
                                            lbl_ConfirmarReutilizacionNormal.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada hace uso de un menú que pertenece a un acuerdo/contrato diferente al actual por lo que se reutilizará <b>SIN ARTÍCULOS</b>, deberá seleccionar un <b>NUEVO MENÚ</b> del acuerdo/contrato actual en caso de requerirlo";
                                        }
                                        else
                                        {
                                            lbl_ConfirmarReutilizacionNormal.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada contiene artículos pertenecientes a un acuerdo/contrato anterior, por lo que al reutilizarla<b> los artículos PUEDEN O NO ser agregados en su totalidad</b> dependiendo de si están presentes en el nuevo acuerdo, deberá revisar los artículos agregados";
                                        }
                                    }
                                    mpe_ConfirmaReutilizacion.Show();
                                }
                                else
                                {
                                    //No existe una reposición
                                    Session["idSolicitud"] = idSol;
                                    if (solicitudSeleccionada.idAcuerdo != ObtenerIDAcuerdoPagina())
                                    {
                                        if (solicitudSeleccionada.idMenuUtilizado != null)
                                        {
                                            lbl_ConfirmarReutilizacion.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada hace uso de un menú que pertenece a un acuerdo/contrato diferente al actual por lo que se reutilizará <b>SIN ARTÍCULOS</b>, deberá seleccionar un <b>NUEVO MENÚ</b> del acuerdo/contrato actual en caso de requerirlo";
                                        }
                                        else
                                        {
                                            lbl_ConfirmarReutilizacion.Text += "<b>IMPORTANTE:</b> La solicitud seleccionada contiene artículos pertenecientes a un acuerdo/contrato anterior, por lo que al reutilizarla<b> los artículos PUEDEN O NO ser agregados en su totalidad</b> dependiendo de si están presentes en el nuevo acuerdo, deberá revisar los artículos agregados";
                                        }

                                    }
                                    mpe_ConfirmaReutilizacionSolicitud.Show();
                                }                              
                            }
                            else
                            {
                                lbl_msj.Text = "La solicitud con folio ´" + solicitudSeleccionada.folio +
                                    "´ No puede ser reutilizada debido a que existe una reciente solicitud sin terminar con folio ´" +
                                    ultimaSolicitud.folio + "´ realizada por '" + solicitudSeleccionada.userName + "'. Favor de finalizarla.";
                                mpe_msj.Show();
                                Session["idSolicitud"] = null;
                            }
                        }
                    }
                }
            }
            else if (e.CommandName == "ReporteSolicitud")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('Reportes/ReporteSolicitud.aspx');", true);


                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('~/Reportes/ReporteSolicitud.aspx');", true);
                    Response.Redirect("~/Reportes/ReporteSolicitud.aspx");
                }
            }
            else
                if (e.CommandName == "ModificarStatus")
                {
                    int nrow;
                    if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                    {
                        GVSolicitudes.EditIndex = nrow;
                        GVvisibilidadcolumnas(false);
                        GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 120;
                        Session["idSolicitudEstatus"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                        if (DDLStatus.SelectedIndex != 0)
                        {

                            int idStatus = (int.Parse(DDLStatus.SelectedValue));
                            edsSolicitud.Where =
                                    "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')" +
                                    "AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " +
                                    "AND (" +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
                        }
                        else
                        {
                            edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') " +
                                "AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
                        }
                        GVSolicitudes.DataBind();

                    }
                }
        }

        protected void btnNuevaSolicitud_Click(object sender, EventArgs e)
        {
            Session["NombreUsuario"] = null;
            Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
        }

        protected void lnkbtnActualizar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.UpdateRow(GVSolicitudes.EditIndex, false);
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }

        protected void lnkbtnCancelar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }
        protected void filtradoGridView()
        {
            if (DDLStatus.SelectedIndex != 0)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                int idStatus = (int.Parse(DDLStatus.SelectedValue));
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, false).Count > 1);     //CAPTURADA Y VALIDADA
                edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND " +
                    "(it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
            }
            else
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                GVSolicitudes.Columns[numColEditar].Visible = true;
                GVSolicitudes.Columns[numColReutilizar].Visible = true;
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
                edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND " +
                    "(it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND " +
                    "(it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";

            }
            GVSolicitudes.DataBind();

        }
        protected void GVvisibilidadcolumnas(bool x)
        {
            GVSolicitudes.Columns[numColVerReporte].Visible = x;
            GVSolicitudes.Columns[numColEditar].Visible = x;
            GVSolicitudes.Columns[numColReutilizar].Visible = x;
            GVSolicitudes.Columns[numColCambiarEstatus].Visible = x;
            checarUsuarios();
        }

        protected void checarUsuarios()
        {
            if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            {
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = false;
            }
        }

        protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = GVSolicitudes.Rows[e.RowIndex];
            DropDownList ddlCambioStatus = (DropDownList)fila.FindControl("GVDDLStatus");
            e.NewValues["status"] = ddlCambioStatus.SelectedValue;
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                e.NewValues["enuso"] = false;
            }
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Validada)
            {
                e.NewValues["revisoDalimentos"] = User.Identity.Name;
                e.NewValues["status"] = (int)AdministrarEstatus.Estatus.En_Abastecimientos;
            }
        }
        public void InicializarPager(GridView gridView, GridViewRow gvFilaPager, Page pager, string ddlPaginador)
        {
            int pagActual = gridView.PageIndex;
            int pagTotales = gridView.PageCount;
            ImageButton btnFirst = (ImageButton)gvFilaPager.FindControl("imgBtnPrimera");
            ImageButton btnPrevious = (ImageButton)gvFilaPager.FindControl("imgBtnAnterior");
            ImageButton btnNext = (ImageButton)gvFilaPager.FindControl("imgBtnSiguiente");
            ImageButton btnLast = (ImageButton)gvFilaPager.FindControl("imgBtnUltima");
            btnFirst.Enabled = btnPrevious.Enabled = (pagActual != 0);
            btnNext.Enabled = btnLast.Enabled = (pagActual < (pagTotales - 1));
            DropDownList ddlSelectPag = (DropDownList)gvFilaPager.FindControl(ddlPaginador);
            ddlSelectPag.Items.Clear();
            for (int i = 1; i <= gridView.PageCount; i++)
            {
                ddlSelectPag.Items.Add(i.ToString());
            }
            ddlSelectPag.SelectedIndex = pagActual;
            string strPgeIndx = "Página " + Convert.ToString(gridView.PageIndex + 1) + " de " + gridView.PageCount.ToString();
            Label lblpageindx = (Label)gvFilaPager.FindControl("lblPagActual");
            lblpageindx.Text = strPgeIndx;
        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
            GVSolicitudes.PageIndex = ((DropDownList)sender).SelectedIndex;

        }
        protected void GVSolicitudes_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVSolicitudes, e.Row, this, "ddlSelector");
            }
        }

        protected void txtFiltroFolio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            int idSolicitud = (int)Session["idSolicitudEstatus"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
                addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitud, User.Identity.Name, null);
            if (GVSolicitudes.Rows.Count == 0 && GVSolicitudes.PageIndex != 0)
            {
                GVSolicitudes.PageIndex--;
            }
        }

        protected void txtFiltroCreadoPor_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_PageIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVDDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.Cancelada).ToString())
            {
                lbl_msj.Text = "Advertencia: Al cancelar la solicitud el folio también será cancelado y no podrá reutilizar la solicitud. (Favor de especificar la razón en el recuadro de 'Observaciones').";
                mpe_msj.Show();
            }
            else
            {
                if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.En_Abastecimientos).ToString())
                {
                    lbl_msj.Text = "Observación: Al marcarla como 'En Abastecimientos', el sistema no permitirá exportar la solicitud a PDF, si requiere exportarlo antes no cambie el estatus.";
                    mpe_msj.Show();
                }
            }
        }

        protected void GVSolicitudes_Sorted(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaInicio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaFin_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void ddlFiltroFechas_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroProveedor_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void btnActualizarLista_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            GVSolicitudes.Columns[numColAceptarCancelar].ItemStyle.Width = 0;
            filtradoGridView();
        }
        protected void btn_ConfirmarReutilizacion_Click(object sender, EventArgs e)
        {

            Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
        }

        protected void btn_CancelarReutilizacion_Click(object sender, EventArgs e)
        {
            Session["idSolicitud"] = null;
            Session["Accion_Solicitud"] = null;
            mpe_ConfirmaReutilizacion.Hide();
        }

        protected void imgBtnRNuevoFolio_Click(object sender, ImageClickEventArgs e)
        {
            Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion;
            Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
        }

        protected void imgBtnRMismoFolio_Click(object sender, ImageClickEventArgs e)
        {
            Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion;
            Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
        }

        protected void btn_CancelarReutilizacionSolicitud_Click(object sender, EventArgs e)
        {
            Session["idSolicitud"] = null;
            Session["Accion_Solicitud"] = null;
        }
        
    }
}