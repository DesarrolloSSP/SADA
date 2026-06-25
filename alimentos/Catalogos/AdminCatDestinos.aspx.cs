using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Delegacion
{
    public partial class AdminCatDestinos : System.Web.UI.Page
    {
        private int _rowIndex = 0;
        private static int numColEdit = 15;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ((DropDownList)fvDelegaciones.Row.FindControl("ddlLocalidad")).Enabled = false;
                comportamientoDestinos();
            }
        }
        private void comportamientoDestinos()
        {
            field_agregaNuevo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            gvDelegaciones.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
            ((Label)fvDelegaciones.FindControl("lblCapturista")).Visible = false;//User.IsInRole(AdministrarPersonas.CargoValidador);
            ((DropDownList)fvDelegaciones.FindControl("ddlCapturista")).Visible = false;//User.IsInRole(AdministrarPersonas.CargoValidador);
        }
        private void ddlsEnCascada(DropDownList ddlOrigen, DropDownList ddlAfectado)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idItemSeleccionado = Convert.ToInt32(ddlOrigen.SelectedValue.ToString());
            if (idItemSeleccionado != 0)
            {
                var valores = ctx.localidad.Where(l => l.CVE_MUN == idItemSeleccionado).ToList();
                ddlAfectado.Items.Clear();
                ddlAfectado.DataSource = valores;
                ddlAfectado.DataBind();
                ddlAfectado.Enabled = true;
            }
            else
            {
                ListItem itemNulo = new ListItem("-SELECCIONE-", "0");
                ddlAfectado.Items.Clear();
                ddlAfectado.Items.Add(itemNulo);
                //ddlAfectado.Enabled = false;
            }
        }
        #region Alex_ItemInserting
        //protected void fvDelegaciones_ItemInserting(object sender, FormViewInsertEventArgs e)
        //{
        //    try
        //    {
        //        e.Values["id_tipo_delegacion"] = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlTipoDelegacion")).SelectedItem.Value);
        //        e.Values["diaentrega"] = ((DropDownList)fvDelegaciones.Row.FindControl("ddlDiaEntrega")).SelectedItem.Text;
        //        e.Values["ndiaentrega"] = Convert.ToInt16(((DropDownList)fvDelegaciones.Row.FindControl("ddlDiaEntrega")).SelectedItem.Value);
        //        e.Values["diaentrega"] = ((DropDownList)fvDelegaciones.Row.FindControl("ddlDiaEntrega")).SelectedItem.Text;
        //        e.Values["idCentroTrabajo"] = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlCentroTrabajo")).SelectedItem.Value);
        //        string idLocalidad = ((DropDownList)fvDelegaciones.Row.FindControl("ddlLocalidad")).SelectedItem.Value;

        //        if (!String.IsNullOrEmpty(idLocalidad) && !(idLocalidad.Equals("0")))
        //        {
        //            e.Values["idlocalidad"] = Guid.Parse(idLocalidad);
        //        }
        //        else
        //        {
        //            e.Values["idlocalidad"] = null;
        //        }
        //        e.Values["activo"] = true;
        //        e.Values["fechaRegistro"] = DateTime.Now;

        //        int idResponsable = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlResponsable")).SelectedItem.Value);
        //        int idValidador = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlValidador")).SelectedValue);
        //        int idCapturista = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlCapturista")).SelectedItem.Value);
        //        int idAutorizador = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlAutorizador")).SelectedItem.Value);
        //        int idVoBo = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlVoBo")).SelectedItem.Value);
        //        if (idResponsable != 0)
        //            Session["idResponsable"] = idResponsable;
        //        else
        //            Session["idResponsable"] = null;
        //        if (idValidador != 0)
        //            Session["idValidador"] = idValidador;
        //        else
        //            Session["idValidador"] = null;
        //        if (idCapturista != 0)
        //            Session["idCapturista"] = idCapturista;
        //        else
        //            Session["idCapturista"] = null;
        //        if (idAutorizador != 0)
        //            Session["idAutorizador"] = idAutorizador;
        //        else
        //            Session["idAutorizador"] = null;
        //        if (idVoBo != 0)
        //            Session["idVoBo"] = idVoBo;
        //        else
        //            Session["idVoBo"] = null;
        //        //int idAlmacen = Convert.ToInt32(((DropDownList)fvDelegaciones.Row.FindControl("ddlGVAlmacen")).SelectedItem.Value);
        //        //if (idAlmacen != 0)
        //        //    Session["idAlmacen"] = idAlmacen;
        //        //else
        //        Session["idAlmacen"] = null;


        //    }
        //    catch (Exception ex)
        //    {
        //        lbl_msj.Text = "Error al agregar el destino: " + ex.Message;
        //        mpe_msj.Show();
        //    }

        //}
        #endregion

        #region new_ItemInserting
        protected void fvDelegaciones_ItemInserting(object sender, FormViewInsertEventArgs e)
        {
            try
            {
                // OPCIÓN A (recomendada cuando iddelegacion es identity/int):
                // Hacer la inserción manualmente con EF aquí y obtener el id generado inmediatamente.
                // Luego cancelar el insert que haría el EntityDataSource (e.Cancel = true).
                alimentacionEntities ctx = new alimentacionEntities();

                // Crear entidad y poblarla desde los controles del FormView
                var del = new DLLalimentos.delegaciones();
                // Ejemplo de asignación de campos que normalmente se llenan en el FormView.
                // Ajustar nombres de controles según su .aspx si difieren.
                var ddlTipo = (DropDownList)fvDelegaciones.Row.FindControl("ddlTipoDelegacion");
                var txtNombre = (TextBox)fvDelegaciones.Row.FindControl("tbDestino"); // ajuste si el ID es distinto
                var ddlDia = (DropDownList)fvDelegaciones.Row.FindControl("ddlDiaEntrega");
                var ddlCentro = (DropDownList)fvDelegaciones.Row.FindControl("ddlCentroTrabajo");
                var ddlLocalidad = (DropDownList)fvDelegaciones.Row.FindControl("ddlLocalidad");
                var txtNoElementos = (TextBox)fvDelegaciones.Row.FindControl("tbElementos");
                var txtTelefono = (TextBox)fvDelegaciones.Row.FindControl("tbTelefono");
                var txtDireccion = (TextBox)fvDelegaciones.Row.FindControl("tbDireccion");

                if (ddlTipo != null && ddlTipo.SelectedValue != "0")
                    del.id_tipo_delegacion = Convert.ToInt32(ddlTipo.SelectedValue);
                if (txtNombre != null)
                    del.delegacion = txtNombre.Text;
                if (txtTelefono != null)
                    del.telefono = txtTelefono.Text.Trim();
                else
                    del.telefono = "";
                if (txtDireccion != null)
                    del.direccion = txtDireccion.Text.Trim();
                else
                    del.direccion = "S/D";
                if (ddlDia != null && ddlDia.SelectedValue != "0")
                {
                    del.diaentrega = ddlDia.SelectedItem.Text;
                    del.ndiaentrega = Convert.ToInt16(ddlDia.SelectedValue);
                }
                if (ddlCentro != null && ddlCentro.SelectedValue != "0")
                    del.IdCentroTrabajo = Convert.ToInt32(ddlCentro.SelectedValue);
                if (ddlLocalidad != null && !string.IsNullOrEmpty(ddlLocalidad.SelectedValue) && ddlLocalidad.SelectedValue != "0")
                    del.idlocalidad = Guid.Parse(ddlLocalidad.SelectedValue);
                del.activo = true;
                del.fechaRegistro = DateTime.Now;

                // Asignar otros campos necesarios aquí...
                del.elementos = txtNoElementos != null ? int.Parse(txtNoElementos.Text) : 1;

                // Guardar y obtener el id generado
                ctx.delegaciones.Add(del);
                ctx.SaveChanges();

                // iddelegacion ya disponible
                Session["iddelegacionnueva"] = del.iddelegacion;

                // Si usaba Session para personas (como en el código original), aquí puede continuar guardando relaciones
                AdministrarPersonas admon = new AdministrarPersonas();
                int idDelegacion = del.iddelegacion;
                if (Session["idResponsable"] != null)
                {
                    int idPersona = (int)Session["idResponsable"];
                    string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                    admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                }
                // ... resto de relaciones como en su lógica original

                // Evitar que el EntityDataSource haga la inserción por segunda vez
                e.Cancel = true;

                // Actualizar grillas / mensajes
                if (ddlFiltroTipoDelegacion.SelectedValue != "0")
                    edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
                else
                    edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";

                edsDelegacion.DataBind();
                gvDelegaciones.DataBind();
                lbl_msj.Text = "Destino agregado con éxito";
                mpe_msj.Show();

                return;
            }
            catch (Exception ex)
            {
                // Si algo falla en la inserción manual, mostrar error
                lbl_msj.Text = "Error al agregar el destino (inserción manual): " + ex.Message;
                mpe_msj.Show();
                e.Cancel = true;
                return;
            }

            // OPCIÓN B (si la PK es GUID en lugar de identity):
            // Puede generar el GUID antes de la inserción y colocarlo en e.Values para que el EntityDataSource
            // lo inserte y usted conozca el id en ItemInserted/edsDelegacion_Inserted igualmente.
            // Ejemplo:
            // Guid nuevoId = Guid.NewGuid();
            // e.Values["iddelegacion"] = nuevoId;
            // // EntityDataSource insertará usando ese GUID y podrá recuperarlo en ItemInserted.
        }
        #endregion
        protected void edsDelegacion_Inserted(object sender, EntityDataSourceChangedEventArgs e)
        {
            Session["iddelegacionnueva"] = ((delegaciones)e.Entity).iddelegacion;
            //int idDelegacion = ((delegaciones)e.Entity).iddelegacion;
            //Session["iddelegacionnueva"] = idDelegacion; // opcional
        }
        protected void fvDelegaciones_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();

            int idDelegacion = (int)Session["iddelegacionnueva"];
            int idPersona = 0;
            string cargoPersona = "";
            if (Session["idResponsable"] != null)
            {
                idPersona = (int)Session["idResponsable"];
                cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
            }
            if (Session["idValidador"] != null)
            {
                idPersona = (int)Session["idValidador"];
                cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
            }
            if (Session["idCapturista"] != null)
            {
                idPersona = (int)Session["idCapturista"];
                cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.CAPTURISTA);
            }
            if (Session["idAutorizador"] != null)
            {
                idPersona = (int)Session["idAutorizador"];
                cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
            }
            if (Session["idVoBo"] != null)
            {
                idPersona = (int)Session["idVoBo"];
                cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
            }
            if (ddlFiltroTipoDelegacion.SelectedValue != "0")
            {
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            }
            else
            {
                edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
            }
            edsDelegacion.DataBind();
            gvDelegaciones.DataBind();
            lbl_msj.Text = "Destino agregado con éxito";
            mpe_msj.Show();
        }

        protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        {
            gvDelegaciones.UpdateRow(gvDelegaciones.EditIndex, false);
            gvDelegaciones.EditIndex = -1;
            gvDelegaciones.Columns[numColEdit].Visible = true;
            if (ddlFiltroTipoDelegacion.SelectedValue != "0")
            {
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            }
            else
            {
                edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
            }
            edsDelegacion.DataBind();
            gvDelegaciones.DataBind();
        }

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            gvDelegaciones.EditIndex = -1;
            gvDelegaciones.Columns[numColEdit].Visible = true;
            ddlFiltroTipoDelegacion.Enabled = true;
            if (ddlFiltroTipoDelegacion.SelectedValue != "0")
            {
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            }
            else
            {
                edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
            }
            edsDelegacion.DataBind();
            gvDelegaciones.DataBind();
        }

        protected void gvDelegaciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EliminarFila")
            {
                #region SiSeDeseaEliminarDelegaciones
                //int index = Convert.ToInt32(e.CommandArgument);
                //GridViewRow selectedRow = gvDelegaciones.Rows[index];
                //TableCell contactName = selectedRow.Cells[1];
                //int delegacionid = Convert.ToInt32(gvDelegaciones.DataKeys[selectedRow.RowIndex].Value);
                //using (alimentacionEntities context = new alimentacionEntities())
                //{
                //    delegaciones obj = context.delegaciones.First(x => x.iddelegacion == delegacionid);
                //    context.delegaciones.Remove(obj);
                //    context.SaveChanges();
                //    gvDelegaciones.DataBind();
                //}
                //_rowIndex--;
                #endregion
            }
            if (e.CommandName == "EditarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                gvDelegaciones.EditIndex = index;
                gvDelegaciones.Columns[numColEdit].Visible = false;
                ddlFiltroTipoDelegacion.Enabled = false;
                if (ddlFiltroTipoDelegacion.SelectedValue != "0")
                {
                    edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
                }
                else
                {
                    edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
                }
                edsDelegacion.DataBind();
                gvDelegaciones.DataBind();

            }
        }

        protected void ddlMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlsEnCascada((DropDownList)sender, (DropDownList)fvDelegaciones.Row.FindControl("ddlLocalidad"));
        }

        protected void ddlGVMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlAAfectar = (DropDownList)((DropDownList)sender).Parent.FindControl("ddlGVLocalidad");
            ddlsEnCascada((DropDownList)sender, ddlAAfectar);
        }

        protected void ddlTipoDelegacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedIndex != 0)
                ((Label)fvDelegaciones.Row.FindControl("lblDestino")).Text = "NOMBRE " + ((DropDownList)sender).SelectedItem.Text + ":";
            else
                ((Label)fvDelegaciones.Row.FindControl("lblDestino")).Text = "NOMBRE:";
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
        protected void gvDelegaciones_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (gvDelegaciones.EditIndex != -1 && gvDelegaciones.EditIndex == e.Row.RowIndex)
            //if (gvDelegaciones.EditIndex != -1 && e.Row.RowType == DataControlRowType.DataRow)
            if (gvDelegaciones.EditIndex != -1 && gvDelegaciones.EditIndex == e.Row.RowIndex)                           //EDITANDO
            {
                AdministrarPersonas admon = new AdministrarPersonas();
                var entityDeleg = EntityDataSourceExtensions.GetItemObject<DLLalimentos.delegaciones>(e.Row.DataItem);
                alimentacionEntities ctx = new alimentacionEntities();
                DropDownList ddlResponsable = (DropDownList)e.Row.FindControl("gvddlResponsable");
                DropDownList ddlValidador = (DropDownList)e.Row.FindControl("gvddlValidador");
                DropDownList ddlAutorizador = (DropDownList)e.Row.FindControl("gvddlAutorizador");
                DropDownList ddlVoBo = (DropDownList)e.Row.FindControl("gvddlVoBo");
                //DropDownList ddlCapturista = (DropDownList)e.Row.FindControl("gvddlCapturista");
                DropDownList ddlAlmacen = (DropDownList)e.Row.FindControl("ddlGVAlmacen");
                DropDownList ddlDependencia = (DropDownList)e.Row.FindControl("ddlDependencia");
                //CheckBox 
                //cat_personas ultCapturista = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.CAPTURISTA);
                //ddlCapturista.SelectedValue = ultCapturista != null ? ddlCapturista.Items.FindByText(ultCapturista.NombrePersona).Value : ddlCapturista.Items.FindByText("-SELECCIONE-").Value;
                cat_personas ultEnlace = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                ddlResponsable.SelectedValue = ultEnlace != null ? (ddlResponsable.Items.FindByText(ultEnlace.NombrePersona) != null ? ddlResponsable.Items.FindByText(ultEnlace.NombrePersona).Value : ddlResponsable.Items.FindByText("-SELECCIONE-").Value) : ddlResponsable.Items.FindByText("-SELECCIONE-").Value;
                cat_personas ultValidador = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                ddlValidador.SelectedValue = ultValidador != null ? (ddlValidador.Items.FindByText(ultValidador.NombrePersona) != null ? ddlValidador.Items.FindByText(ultValidador.NombrePersona).Value : ddlValidador.Items.FindByText("-SELECCIONE-").Value) : ddlValidador.Items.FindByText("-SELECCIONE-").Value;
                cat_personas ultAutorizador = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                ddlAutorizador.SelectedValue = ultAutorizador != null ? (ddlAutorizador.Items.FindByText(ultAutorizador.NombrePersona) != null ? ddlAutorizador.Items.FindByText(ultAutorizador.NombrePersona).Value : ddlAutorizador.Items.FindByText("-SELECCIONE-").Value) : ddlAutorizador.Items.FindByText("-SELECCIONE-").Value;
                cat_personas ultVoBo = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
                ddlVoBo.SelectedValue = ultVoBo != null ? (ddlVoBo.Items.FindByText(ultVoBo.NombrePersona) != null ? ddlVoBo.Items.FindByText(ultVoBo.NombrePersona).Value : ddlVoBo.Items.FindByText("-SELECCIONE-").Value) : ddlVoBo.Items.FindByText("-SELECCIONE-").Value;
                DropDownList ddlMpio = (DropDownList)e.Row.FindControl("ddlGVMunicipio");
                DropDownList ddlLoc = (DropDownList)e.Row.FindControl("ddlGVLocalidad");
                //ddlCapturista.Visible = User.IsInRole(AdministrarPersonas.CargoValidador);
                //Label lblCapturista = (Label)e.Row.FindControl("gvlblPersonasRelacionadasCapturista");
                //lblCapturista.Visible = User.IsInRole(AdministrarPersonas.CargoValidador);
                if (entityDeleg.localidad != null)
                {
                    ddlMpio.Items.FindByValue(entityDeleg.localidad.municipio.cve_mpio.ToString()).Selected = true;
                    ddlsEnCascada(ddlMpio, ddlLoc);
                    ddlLoc.Items.FindByValue(entityDeleg.localidad.idlocalidad.ToString()).Selected = true;
                }
                DropDownList ddlDiaEntrega = (DropDownList)e.Row.FindControl("ddlGVDiaEntrega");
                if (entityDeleg.ndiaentrega == null)
                {
                    ddlDiaEntrega.SelectedIndex = 0;
                }
                else
                {
                    ddlDiaEntrega.SelectedIndex = (int)entityDeleg.ndiaentrega;
                }
                //ddlAlmacen.SelectedValue = Convert.ToInt32(entityDeleg.idAlmacen).ToString() ;
                //    string idAlmacen = ((DropDownList)fila.FindControl("ddlGVAlmacen")).SelectedItem.Value;
                //      if (!idAlmacen.Equals("0"))
                //          e.NewValues["idAlmacen"] = Guid.Parse(idAlmacen);
                //    else
                //          e.NewValues["idAlmacen"] = null;
                if (entityDeleg.idAlmacen != null)
                {
                    ddlAlmacen.SelectedValue = entityDeleg.idAlmacen.ToString();
                }
                else
                {
                    ddlAlmacen.ClearSelection();
                }
                if (entityDeleg.idDependencia != null)
                {
                    ddlDependencia.SelectedValue = entityDeleg.idDependencia.ToString();
                }
                else
                {
                    ddlDependencia.ClearSelection();
                }

                //if (entityDeleg.tipo_delegacion.tipo.Equals("DELEGACIÓN"))
                //{
                //    CheckBox activo = (CheckBox)e.Row.FindControl("activo");
                //    activo.Visible=false;
                //}
            }
            else
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    AdministrarPersonas admon = new AdministrarPersonas();
                    var entityDeleg = EntityDataSourceExtensions.GetItemObject<DLLalimentos.delegaciones>(e.Row.DataItem);
                    alimentacionEntities ctx = new alimentacionEntities();
                    delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == entityDeleg.iddelegacion).FirstOrDefault();
                    Label lblPersonas = (Label)e.Row.FindControl("gvlblPersonasRelacionadas");
                    lblPersonas.Text = "";
                    cat_personas ultEnlace = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                    lblPersonas.Text = ultEnlace != null ? " RESPONSABLE: " + ultEnlace.NombrePersona + " | " : "";
                    cat_personas ultValidador = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                    lblPersonas.Text += ultValidador != null ? " VALIDADOR: " + ultValidador.NombrePersona + " | " : "";
                    cat_personas ultAutorizador = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                    lblPersonas.Text += ultAutorizador != null ? " AUTORIZADOR: " + ultAutorizador.NombrePersona + " | " : "";
                    cat_personas ultVoBo = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
                    lblPersonas.Text += ultVoBo != null ? " Vo. Bo.: " + ultVoBo.NombrePersona + " | " : "";
                    cat_personas ultCapturista = admon.getRecientePersonaXTipoRelacionEnUnaDeleg(entityDeleg.iddelegacion, AdministrarPersonas.TipoRelacion.CAPTURISTA);
                    lblPersonas.Text += ultCapturista != null ? " CAPTURISTA: " + ultCapturista.NombrePersona : "";
                }
            }
        }

        protected void gvDelegaciones_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = gvDelegaciones.Rows[e.RowIndex];
            DropDownList ddlTipoDestino = (DropDownList)fila.FindControl("ddlGVTipoDelegacion");
            DropDownList ddlLoc = (DropDownList)fila.FindControl("ddlGVLocalidad");
            DropDownList diaSemana = (DropDownList)fila.FindControl("ddlGVDiaEntrega");
            DropDownList responsable = (DropDownList)fila.FindControl("gvddlResponsable");
            DropDownList validador = (DropDownList)fila.FindControl("gvddlValidador");
            DropDownList autorizador = (DropDownList)fila.FindControl("gvddlAutorizador");
            DropDownList VoBo = (DropDownList)fila.FindControl("gvddlVoBo");
            CheckBox chbxAguaTortilla = (CheckBox)fila.FindControl("chbxAguaTortilla");

            //DropDownList capturista = (DropDownList)fila.FindControl("gvddlCapturista");
            if (ddlTipoDestino.SelectedValue.Equals("0"))
            {
                e.NewValues["id_tipo_delegacion"] = e.OldValues["id_tipo_delegacion"];
            }
            if (ddlLoc.SelectedItem.Value != "0")
            {
                Guid IdMunicipio = Guid.Parse(ddlLoc.SelectedItem.Value);
                e.NewValues["idlocalidad"] = IdMunicipio;
            }
            else
                e.NewValues["idlocalidad"] = null;
            if (diaSemana.SelectedItem.Value != "0")
                e.NewValues["diaentrega"] = diaSemana.SelectedItem.Text;
            else
                e.NewValues["diaentrega"] = "";
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarPersonas admon = new AdministrarPersonas();
            int idDelegacion = (int)e.Keys["iddelegacion"];
            if (responsable.SelectedItem.Value != "0")
            {
                int idPersona = int.Parse(responsable.SelectedItem.Value);
                string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
            }
            else
                //admon.desactivarUltimaRelDelegPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
                admon.desactivaTodasRelDelgPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.SOLICITA_FIRMA);
            if (validador.SelectedItem.Value != "0")
            {
                int idPersona = int.Parse(validador.SelectedItem.Value);
                string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
            }
            else
                //admon.desactivarUltimaRelDelegPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
                admon.desactivaTodasRelDelgPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.VALIDA_FIRMA);
            if (autorizador.SelectedItem.Value != "0")
            {
                int idPersona = int.Parse(autorizador.SelectedItem.Value);
                string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
            }
            else
                //admon.desactivarUltimaRelDelegPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
                admon.desactivaTodasRelDelgPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.AUTORIZA_FIRMA);
            if (VoBo.SelectedItem.Value != "0")
            {
                int idPersona = int.Parse(VoBo.SelectedItem.Value);
                string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
                admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
            }
            else
                //admon.desactivarUltimaRelDelegPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
                admon.desactivaTodasRelDelgPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.VoBo_FIRMA);
            //if (capturista.SelectedItem.Value != "0")
            //{
            //    int idPersona = int.Parse(capturista.SelectedItem.Value);
            //    string cargoPersona = ctx.cat_personas.Find(idPersona).CargoPersona;
            //    admon.guardarRelacionDelegPersona(idDelegacion, idPersona, cargoPersona, AdministrarPersonas.TipoRelacion.CAPTURISTA);
            //}
            //else
            //    //admon.desactivarUltimaRelDelegPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.CAPTURISTA);
            //    admon.desactivaTodasRelDelgPersonaXTipo(idDelegacion, AdministrarPersonas.TipoRelacion.CAPTURISTA);
            gvDelegaciones.EditIndex = -1;
            gvDelegaciones.DataBind();
            ddlFiltroTipoDelegacion.Enabled = true;
            string idAlmacen = ((DropDownList)fila.FindControl("ddlGVAlmacen")).SelectedItem.Value;
            if (!idAlmacen.Equals("0"))
                e.NewValues["idAlmacen"] = Guid.Parse(idAlmacen);
            else
                e.NewValues["idAlmacen"] = null;
            int idDependenciaSeleccionada = Convert.ToInt32(((DropDownList)fila.FindControl("ddlDependencia")).SelectedValue);
            if (idDependenciaSeleccionada != 0)
            {
                e.NewValues["idDependencia"] = idDependenciaSeleccionada;
            }
            else
            {
                e.NewValues["idDependencia"] = null;
            }
            if (chbxAguaTortilla != null)
            {
                int iddelegacion = int.Parse(e.Keys["iddelegacion"].ToString());
                if (iddelegacion > 0)
                {
                    delegaciones del = ctx.delegaciones.Find(iddelegacion);
                    if (del != null)
                    {
                        if (del.delegaciones_opciones == null)
                        {
                            del.delegaciones_opciones = new delegaciones_opciones();
                            del.delegaciones_opciones.fechaReg = DateTime.Now;
                        }
                        del.delegaciones_opciones.PedidosAguaYTortilla = chbxAguaTortilla.Checked;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        protected void ddlFiltroTipoDelegacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedValue != "0")
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ((DropDownList)sender).SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            else
            {
                edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
            }
            edsDelegacion.DataBind();
            gvDelegaciones.DataBind();
        }

        protected void rbl_Activo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFiltroTipoDelegacion.SelectedValue != "0")
            {
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            }
            else
            {
                edsDelegacion.Where = "it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue);
            }
            gvDelegaciones.DataBind();
            gvDelegaciones.PageIndex = 0;
        }
        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            if (ddlFiltroTipoDelegacion.SelectedValue != "0")
                edsDelegacion.Where = "it.id_tipo_delegacion==" + ddlFiltroTipoDelegacion.SelectedValue + " AND it.activo==" + Boolean.Parse(rbl_Activo.SelectedValue) + " AND it.delegacion LIKE '%%" + txtFiltroDestino.Text + "%'";
            else
            {
                edsDelegacion.Where = "it.delegacion LIKE '%" + txtFiltroDestino.Text + "%'";
            }
            edsDelegacion.DataBind();
            gvDelegaciones.DataBind();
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
            gvDelegaciones.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gvDelegaciones_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gvDelegaciones, e.Row, this, "ddlSelector");
            }
        }

        protected void gvDelegaciones_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gvDelegaciones.Rows.Count == 0 && gvDelegaciones.PageIndex != 0)
            {
                gvDelegaciones.PageIndex--;
            }
        }
    }
}