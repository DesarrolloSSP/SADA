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
using alimentos.Reportes;

namespace alimentos
{
    public partial class BandejaSolicitudes : System.Web.UI.Page
    {
        private int numColVerReporte = 15;
        private int numColEditar = 16;
        private int numColReutilizar = 17;
        private int numColCambiarEstatus = 18;
        private int numColAceptarCancelar = 19;
        private static int TIPO_DESTINO_CERESO = 7;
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
            if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //edsSolicitud.Where = "it.userName =='" + User.Identity.Name + "'" + " AND ((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88))";
                // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                //edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "'" + " AND ((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88))) || (it.userName =='" + User.Identity.Name + "'" + " AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE +"))";
                edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "'" + " AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                Session["NombreUsuario"] = User.Identity.Name;
                cat_personas persona = ctx.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
                Session["idUsuario"] = persona != null ? (int)persona.idpersona : -1;
                Session["cargoUsuario"] = AdministrarPersonas.CargoCapturista;
                lblFiltroCreadoPor.Visible = false;
                txtFiltroCreadoPor.Visible = false;
            }
            else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
            {
                Session["cargoUsuario"] = AdministrarPersonas.CargoValidador;
                Session["NombreUsuario"] = null;
                lblFiltroCreadoPor.Visible = true;
                txtFiltroCreadoPor.Visible = true;
                solicitud_articulos s = new solicitud_articulos();
                edsSolicitud.Where = "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO;
            }
            else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            {
                Session["cargoUsuario"] = AdministrarPersonas.CargoValidador;
                Session["NombreUsuario"] = null;
                lblFiltroCreadoPor.Visible = true;
                txtFiltroCreadoPor.Visible = true;
                solicitud_articulos s = new solicitud_articulos();
                // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                //edsSolicitud.Where = "(it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + "AND ((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88))) || (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                edsSolicitud.Where = "(it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                //edsStatus.Where = "it.[descipcion] != 'Borrador'";
            }
            //GVSolicitudes.Columns[numColAceptarCancelar].Visible=false;
            edsSolicitud.DataBind();
            GVSolicitudes.DataBind();
            #region Filtrado con fechas en default
            /*PARA EL CFILTRADO CON FECHAS*/
            //string inicio = "";
            //string final = "";
            //llenarSemana(out inicio, out final);
            //txtDiaInicio.Text = inicio;
            //txtDiaFin.Text = final;
            //Session["NombreUsuario"] = null;
            //DDLStatus.SelectedIndex = 0;
            //if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            //{
            //    string fechaInicial = DateTime.Parse(txtDiaInicio.Text).ToString("yyyy-MM-dd HH:mm");
            //    string fechaFinal = DateTime.Parse(txtDiaFin.Text).ToString("yyyy-MM-dd");
            //    edsSolicitud.Where = "it.userName =='" + User.Identity.Name + "'" + " AND it.fechaCreacion >= DATETIME '" + fechaInicial + "' AND it.fechaCreacion <= DATETIME '" + fechaFinal + " 23:59'";
            //    Session["NombreUsuario"] = User.Identity.Name;
            //    lblFiltroCreadoPor.Visible = false;
            //    txtFiltroCreadoPor.Visible = false;
            //}
            //else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            //{
            //    /* FUNCA!!*/
            //    string fechaInicial = DateTime.Parse(txtDiaInicio.Text).ToString("yyyy-MM-dd HH:mm");
            //    string fechaFinal = DateTime.Parse(txtDiaFin.Text).ToString("yyyy-MM-dd");
            //    edsSolicitud.Where = "it.fechaCreacion >= DATETIME '" + fechaInicial + "' AND it.fechaCreacion <= DATETIME '" + fechaFinal + " 23:59'";


            //    Session["NombreUsuario"] = null;
            //    lblFiltroCreadoPor.Visible = true;
            //    txtFiltroCreadoPor.Visible = true;
            //    //edsStatus.Where = "it.[descipcion] != 'Borrador'";
            //}
            ////GVSolicitudes.Columns[numColAceptarCancelar].Visible=false;
            //edsSolicitud.DataBind();
            //GVSolicitudes.DataBind();
            #endregion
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
                    if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS) && solicitud.idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
                    {
                        boton.Visible = false;
                    }
                }
            }
            boton = (ImageButton)fila.FindControl("imgBtnModificarStatus");
            if (boton != null)
            {
                AdministrarEstatus addorStatus = new AdministrarEstatus();
                if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                {
                    if (Session["idUsuario"] != null)
                    {
                        int idPersona = (int)Session["idUsuario"];
                        AdministrarPersonas addorPers = new AdministrarPersonas();
                        if (addorPers.estaEnGuardia(DateTime.Now, idPersona))
                        {
                            boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);     //CAPTURADA Y VALIDADA
                        }
                        else
                        {
                            
                            //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
                            //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                            //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
                            //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                            boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);          //VALIDADA
                        }
                    }
                    else
                    {
                        //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
                        //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                        //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
                        //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                        boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);          //VALIDADA
                    }

                }
                else if (User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                {
                    //string rol = System.Web.Security.Roles.GetRolesForUser(User.Identity.Name).ToString();
                    //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);     //CAPTURADA Y VALIDADA
                    boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1);
                    //boton.Visible = true;     //CAPTURADA Y VALIDADA
                }
            }
            //Nuevo por separación de las dependencias
            boton = (ImageButton)fila.FindControl("imgBtnValidar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeValidarse(idStatus);
            }

        }
        protected bool esDeSuOficina(solicitud_articulos solicitud)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            cat_personas personaCreadora = ctx.cat_personas.Where(p => p.usuario.Equals(solicitud.userName)).FirstOrDefault();
            if (personaCreadora != null)
            {
                if (personaCreadora.CargoPersona == (AdministrarPersonas.CargoCapturista) || personaCreadora.CargoPersona == (AdministrarPersonas.CargoValidador) || personaCreadora.CargoPersona == (AdministrarPersonas.CargoCapturistaDGPRS))
                {
                    return true;
                }
            }
            return false;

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
                    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                    {
                        if (Session["idUsuario"] != null)
                        {
                            int idPersona = (int)Session["idUsuario"];
                            AdministrarPersonas addorPers = new AdministrarPersonas();
                            if (addorPers.estaEnGuardia(DateTime.Now, idPersona))
                            {
                                ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                            }
                            else
                            {
                                //ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista);
                                //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                                //ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador);
                                //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                                ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                            }
                        }
                        else
                        {
                            //ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista);
                            //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                            //ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador);
                            //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                            ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                        }
                    }
                    else if (User.IsInRole(AdministrarPersonas.CargoValidador) || User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                    {
                        ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                    }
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
                    int idSol = (int)GVSolicitudes.DataKeys[nrow].Value;
                    int idAcuerdo = ctx.solicitud_articulos.Where(s => s.id == idSol && s.idAcuerdo.HasValue).Select(s => s.idAcuerdo.Value).FirstOrDefault();
                    Session["idSolicitud"] = idSol;
                    Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Edicion;
                    if (idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
                        Response.Redirect("~/OfAlimentosDGPRS/SolicitudPlatillos.aspx");
                    else
                        Response.Redirect("~/OfAlimentos/Solicitud.aspx");
                }
            }
            //Nueva accion por separacion de dependencias
            else if (e.CommandName == "ValidarSolicitud")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    int idSolicitud = (int)GVSolicitudes.DataKeys[nrow].Value;
                    int idEstatusSol = (int)ctx.solicitud_articulos.Find(idSolicitud).status;
                    if (idEstatusSol == (int)AdministrarEstatus.Estatus.Enviada_A_Provedor)
                    {
                        //Mandar a VISUALIZARLA
                        Session["idSolicitud"] = idSolicitud;
                        Session["TipoVisualizacion"] = VisualizarSolicitud.TipoVisualizacion.RevisionAbastecimientos;
                        Response.Redirect("~/Reportes/VisualizarSolicitud.aspx");
                    }
                    else if (idEstatusSol == (int)AdministrarEstatus.Estatus.VoBo)
                    {
                        //Mandar a REVISARLA
                        int idSol = (int)GVSolicitudes.DataKeys[nrow].Value;
                        int idAcuerdo = ctx.solicitud_articulos.Where(s => s.id == idSol && s.idAcuerdo.HasValue).Select(s => s.idAcuerdo.Value).FirstOrDefault();
                        Session["idSolicitud"] = idSol;
                        Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Revision;
                        if (idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS)
                            Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitudesPlatillos.aspx");
                        else
                            Response.Redirect("~/OfAbastecimientos/Externo/RevisarSolicitud.aspx");
                    }
                }

            }
            //else if (e.CommandName == "RevisarSolicitud")
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    var i = e.CommandArgument;
            //    int nrow;
            //    if (int.TryParse(e.CommandArgument.ToString(), out nrow))
            //    {
            //        Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
            //        Session["Accion_Solicitud"] = ElaboracionSolicitud.Accion.Revision;
            //        //Response.Redirect("~/SolicitudAlimentos.aspx");
            //        Response.Redirect("~/Solicitud.aspx");
            //    }
            //}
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
                                ////Response.Redirect("~/Solicitud.aspx");
                                solicitud_articulos solicitudPrevia = ctx.solicitud_articulos.Where(s => s.folio.Equals(solicitudSeleccionada.folio + "-R")).FirstOrDefault();
                                Session["rutaSolicitud_Reutilización"] = solicitudSeleccionada.idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2019_PLATILLOS ? "~/OfAlimentosDGPRS/SolicitudPlatillos.aspx" : "~/OfAlimentos/Solicitud.aspx";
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
                                Session["idSolicitud"] = null;
                                Session["rutaSolicitud_Reutilización"] = null;
                                lbl_msj.Text = "La solicitud con folio ´" + solicitudSeleccionada.folio +
                                    "´ No puede ser reutilizada debido a que existe una reciente solicitud sin terminar con folio ´" +
                                    ultimaSolicitud.folio + "´ realizada por '" + solicitudSeleccionada.userName + "'. Favor de finalizarla.";
                                mpe_msj.Show();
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
                    //if (DDLStatus.SelectedIndex != 0)
                    //{
                    //    int idStatusAct = (int.Parse(DDLStatus.SelectedValue));
                    //    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                    //    {
                    //        // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //        //edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    //        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                    //    }
                    //    else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                    //    {
                    //        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";
                    //    }
                    //    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                    //    {
                    //        // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //        //edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + ")" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    //        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + ")" + " AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                    //    }
                    //}
                    //else
                    //{
                    //    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                    //        // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //        //edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    //        edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                    //    else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                    //        edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";// AND (it.cat_proveedores.nombre LIKE'%" + txtFiltroProveedor.Text + "%')";
                    //    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                    //        // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //        //edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + ")" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    //        edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                    //}
                    //GVSolicitudes.DataBind();

                    //filtradoGridView();

                    if (DDLStatus.SelectedIndex != 0)
                    {

                        int idStatus = (int.Parse(DDLStatus.SelectedValue));
                        if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                        {
                            edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                        }
                        else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                        {
                            edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                        }
                        else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                        {
                            edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";// AND (it.cat_proveedores.nombre LIKE'%" + txtFiltroProveedor.Text + "%')";
                        }
                    }
                    else
                    {
                        if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                            edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                        else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                            edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";
                        else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                            edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                    }
                    GVSolicitudes.DataBind();

                }
            }
        }

        protected void btnNuevaSolicitud_Click(object sender, EventArgs e)
        {
            Session["NombreUsuario"] = null;
            //Response.Redirect("~/SolicitudAlimentos.aspx");
            Response.Redirect("~/OfAlimentos/Solicitud.aspx");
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
        #region Filtrado por fechas
        /*PARA EL FILTRADO POR FECHAS*/
        //private string filtradoFechas()
        //{
        //    string result = "";
        //    string campo = "";
        //    switch (ddlFiltroFechas.SelectedIndex)
        //    {
        //        case 0: //Creación
        //            campo = "fechaCreacion";
        //            break;
        //        case 1: //Guardado
        //            campo = "fechaGuardado";
        //            break;
        //        case 2: //Día de Entrega
        //            campo = "dia_surtir";
        //            break;
        //    }
        //    if (!string.IsNullOrEmpty(txtDiaInicio.Text) && !string.IsNullOrEmpty(txtDiaFin.Text))
        //    {
        //        string fechaInicial = DateTime.Parse(txtDiaInicio.Text).ToString("yyyy-MM-dd HH:mm");
        //        string fechaFinal = DateTime.Parse(txtDiaFin.Text).ToString("yyyy-MM-dd");
        //        result = "(it." + campo + " >= DATETIME '" + fechaInicial + "') AND (it." + campo + " <= DATETIME '" + fechaFinal + " 23:59')";
        //    }
        //    else if (!string.IsNullOrEmpty(txtDiaInicio.Text))
        //    {
        //        string fechaInicial = DateTime.Parse(txtDiaInicio.Text).ToString("yyyy-MM-dd HH:mm");
        //        result = "(it." + campo + " >= DATETIME '" + fechaInicial + "')";
        //    }
        //    else if (!string.IsNullOrEmpty(txtDiaFin.Text))
        //    {
        //        string fechaFinal = DateTime.Parse(txtDiaFin.Text).ToString("yyyy-MM-dd");
        //        result = "(it." + campo + " <= DATETIME '" + fechaFinal + " 23:59')";
        //    }
        //    return result;
        //}
        #endregion
        protected void filtradoGridView()
        {
            if (DDLStatus.SelectedIndex != 0)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                //GVSolicitudes.Columns[numColEditar].Visible = addor.PuedeEditarse((int.Parse(DDLStatus.SelectedValue)));
                //GVSolicitudes.Columns[numColReutilizar].Visible = addor.PuedeReutilizarse((int.Parse(DDLStatus.SelectedValue)));
                int idStatus = (int.Parse(DDLStatus.SelectedValue));
                if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                {
                    if (Session["idUsuario"] != null)
                    {
                        int idPersona = (int)Session["idUsuario"];
                        AdministrarPersonas addorPers = new AdministrarPersonas();
                        if (addorPers.estaEnGuardia(DateTime.Now, idPersona))
                        {
                            GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, false).Count > 1);     //CAPTURADA Y VALIDADA
                        }
                        else
                        {
                            //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
                            //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                            //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
                            //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                            GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, false).Count > 1);          //VALIDADA
                        }
                    }
                    else
                    {
                        //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
                        //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                        //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
                        //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                        GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista, false, false).Count > 1);          //VALIDADA
                    }
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                }
                else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                {
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, false).Count > 1);     //CAPTURADA Y VALIDADA
                    //edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + ")" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                }
                else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                {
                    GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, false).Count > 1);     //CAPTURADA Y VALIDADA
                    edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";// AND (it.cat_proveedores.nombre LIKE'%" + txtFiltroProveedor.Text + "%')";
                }
            }
            else
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                GVSolicitudes.Columns[numColEditar].Visible = true;
                GVSolicitudes.Columns[numColReutilizar].Visible = true;
                GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
                if (User.IsInRole(AdministrarPersonas.CargoCapturista))
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%')" + " AND (it.userName =='" + User.Identity.Name + "'" + " AND it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";
                else if (User.IsInRole(AdministrarPersonas.CargoCapturistaDGPRS))
                    edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion ==" + TIPO_DESTINO_CERESO + ")";
                else if (User.IsInRole(AdministrarPersonas.CargoValidador))
                    // 20/11/14 -> Cambio al sistema. Ahora Alimentos sólo podrá crear solicitudes emergentes. Nada más.
                    //edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" + "it.delegaciones.id_tipo_delegacion !=" + TIPO_DESTINO_CERESO + ")" + " AND (((it.delegaciones.iddelegacion == 86) || (it.delegaciones.iddelegacion == 27) || (it.delegaciones.iddelegacion == 58) || (it.delegaciones.iddelegacion == 60) || (it.delegaciones.iddelegacion == 88)) || (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + "))";
                    edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (it.delegaciones.id_tipo_delegacion ==" + ID_OPERATIVO_EMERGENTE + ")";

            }
            GVSolicitudes.DataBind();

            #region Filtrados Anteriores
            /*FILTRADO ANTERIOR*/
            //if (DDLStatus.SelectedIndex != 0)
            //{
            //    AdministrarEstatus addor = new AdministrarEstatus();
            //    GVSolicitudes.Columns[numColEditar].Visible = addor.PuedeEditarse((int.Parse(DDLStatus.SelectedValue)));
            //    GVSolicitudes.Columns[numColReutilizar].Visible = addor.PuedeReutilizarse((int.Parse(DDLStatus.SelectedValue)));
            //    int idStatus = (int.Parse(DDLStatus.SelectedValue));
            //    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            //    {
            //        if (Session["idUsuario"] != null)
            //        {
            //            int idPersona = (int)Session["idUsuario"];
            //            AdministrarPersonas addorPers = new AdministrarPersonas();
            //            if (addorPers.estaEnGuardia(DateTime.Now, idPersona))
            //            {
            //                GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
            //            }
            //            else
            //            {
            //                GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
            //            }
            //        }
            //        else
            //        {
            //            GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
            //        }
            //        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')";

            //        //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (idStatus >= 4 && addor.ListaEstatusSiguientes(idStatus).Count > 1);          //VALIDADA

            //        //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoCapturista).Count > 1);          //VALIDADA
            //        //edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')";
            //    }
            //    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            //    {
            //        //GVSolicitudes.Columns[numColCambiarEstatus].Visible = (idStatus == 2 || idStatus >= 4 && addor.ListaEstatusSiguientes(idStatus).Count > 1);     //CAPTURADA Y VALIDADA
            //        GVSolicitudes.Columns[numColCambiarEstatus].Visible = (addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador).Count > 1);     //CAPTURADA Y VALIDADA
            //        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%')";
            //    }
            //}
            //else
            //{
            //    AdministrarEstatus addor = new AdministrarEstatus();
            //    GVSolicitudes.Columns[numColEditar].Visible = true;
            //    GVSolicitudes.Columns[numColReutilizar].Visible = true;
            //    GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
            //    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            //        edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')";
            //    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            //        edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%')";
            //}
            ////GVSolicitudes.PageIndex = 0;
            //GVSolicitudes.DataBind();

            ///*PARA EL FILTRADO POR FECHAS*/
            ////ddlFiltroFechas.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////lblMostrando.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////txtDiaInicio.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////lblDesde.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////txtDiaFin.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////lblHasta.Visible = (string.IsNullOrEmpty(txtFiltroFolio.Text));
            ////string filtroFechas = !string.IsNullOrEmpty(filtradoFechas()) && string.IsNullOrEmpty(txtFiltroFolio.Text) ? " AND " + filtradoFechas() : "";
            ////if (DDLStatus.SelectedIndex != 0)
            ////{
            ////    //string fechaInicial = DateTime.Parse(txtDiaInicio.Text).ToString("yyyy-MM-dd HH:mm");
            ////    //string fechaFinal = DateTime.Parse(txtDiaFin.Text).ToString("yyyy-MM-dd HH:mm");
            ////    //edsSolicitud.Where = "it.dia_surtir >= DATETIME '" + fechaInicial + "' AND it.dia_surtir <= DATETIME '" + fechaFinal + "'";

            ////    AdministrarEstatus addor = new AdministrarEstatus();
            ////    GVSolicitudes.Columns[numColEditar].Visible = addor.PuedeEditarse((int.Parse(DDLStatus.SelectedValue)));
            ////    GVSolicitudes.Columns[numColReutilizar].Visible = addor.PuedeReutilizarse((int.Parse(DDLStatus.SelectedValue)));
            ////    int idStatus = (int.Parse(DDLStatus.SelectedValue));
            ////    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            ////    {
            ////        GVSolicitudes.Columns[numColCambiarEstatus].Visible = (idStatus >= 4 && addor.ListaEstatusSiguientes(idStatus).Count > 1);          //VALIDADA
            ////        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')" + filtroFechas;
            ////    }
            ////    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            ////    {
            ////        GVSolicitudes.Columns[numColCambiarEstatus].Visible = (idStatus == 2 || idStatus >= 4 && addor.ListaEstatusSiguientes(idStatus).Count > 1);     //CAPTURADA Y VALIDADA
            ////        edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%')" + filtroFechas;
            ////    }
            ////}
            ////else
            ////{
            ////    AdministrarEstatus addor = new AdministrarEstatus();
            ////    GVSolicitudes.Columns[numColEditar].Visible = true;
            ////    GVSolicitudes.Columns[numColReutilizar].Visible = true;
            ////    GVSolicitudes.Columns[numColCambiarEstatus].Visible = true;
            ////    if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            ////        edsSolicitud.Where = "(it.userName =='" + User.Identity.Name + "') AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')" + filtroFechas;
            ////    else if (User.IsInRole(AdministrarPersonas.CargoValidador))
            ////        edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%')" + filtroFechas;
            ////}
            //////GVSolicitudes.PageIndex = 0;
            ////GVSolicitudes.DataBind();
            #endregion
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

        //protected void btn_ConfirmarCancelacion_Click(object sender, EventArgs e)
        //{
        //    if (Session["idSolicitudACancelar"] != null && (bool)Session["idSolicitudACancelar"] == true)
        //    {
        //        int idSolicitudAEditar = (int)Session["idSolicitudACancelar"];
        //        Session["idSolicitudACancelar"] = null;
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        solicitud_articulos solCanc = ctx.solicitud_articulos.Find(idSolicitudAEditar);
        //        solCanc.status = (int)AdministrarEstatus.Estatus.Cancelada;
        //    }
        //}

        //protected void btn_CancelarCancelacion_Click(object sender, EventArgs e)
        //{
        //    if (Session["idSolicitudACancelar"] != null && (bool)Session["idSolicitudACancelar"] == true)
        //    {
        //        Session["idSolicitudACancelar"] = null;

        //    }
        //}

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

            Response.Redirect("~/OfAlimentos/Solicitud.aspx");
        }

        protected void btn_CancelarReutilizacion_Click(object sender, EventArgs e)
        {
            Session["idSolicitud"] = null;
            Session["rutaSolicitud_Reutilización"] = null;
            Session["Accion_Solicitud"] = null;
            mpe_ConfirmaReutilizacion.Hide();
        }

        protected void imgBtnRNuevoFolio_Click(object sender, ImageClickEventArgs e)
        {
            Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion;
            Response.Redirect(Session["rutaSolicitud_Reutilización"].ToString());
        }

        protected void imgBtnRMismoFolio_Click(object sender, ImageClickEventArgs e)
        {
            Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion_reposicion;
            Response.Redirect(Session["rutaSolicitud_Reutilización"].ToString());
        }

        protected void btn_CancelarReutilizacionSolicitud_Click(object sender, EventArgs e)
        {
            Session["idSolicitud"] = null;
            Session["rutaSolicitud_Reutilización"] = null;
            Session["Accion_Solicitud"] = null;
        }
    }
}