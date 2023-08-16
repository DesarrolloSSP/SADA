using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using Microsoft.AspNet.Membership.OpenAuth;
using Microsoft.AspNet.Membership.OpenAuth;
using DLLalimentos;
using System.Web.Security;
using System.ComponentModel;

namespace alimentos.Catalogos
{
    public partial class frmCat_personas : System.Web.UI.Page
    {
        int numColEdit = 7;
        private int NumColBtnEditar = 7;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //rblistActInact.SelectedIndex = 0;
                //Asignaciones.Visible = false;
                //Asignaciones.Visible = true;
                //filtrarGV_Personas();
                //field_agregaNuevo.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
                //gvCat_Personas.Columns[numColEdit].Visible =false;
                ddlCargoRolSistema.DataBind();
            }
        }
        //protected void ddlCargoPersona_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    filtrarGV_Personas();
        //    //gvCat_Personas.PageIndex = 0;
        //    //gvCat_Personas.DataBind();
        //    bool esAdministrador = (ddlCargoPersona.SelectedItem.Text == AdministrarPersonas.CargoAdministrador);
        //    if (esAdministrador)
        //    {
        //        newPersona.Visible = !esAdministrador;
        //        //gvCat_Personas.Columns[numColEdit].Visible = !esAdministrador;
        //    }
        //    bool esCapturista = (ddlCargoPersona.SelectedItem.Text == AdministrarPersonas.CargoCapturista);
        //    if (esCapturista)
        //    {
        //        newPersona.Visible = !esCapturista;
        //        //gvCat_Personas.Columns[numColEdit].Visible = !esCapturista;
        //        //rqv_Usuario.EnableClientScript = esCapturista;
        //        //rqv_Usuario.Enabled = esCapturista;
        //        //rqv_Contrasena.EnableClientScript = esCapturista;
        //        //rqv_Contrasena.Enabled = esCapturista;
        //        //lblUsuario.Visible = esCapturista;
        //        //lblPassword.Visible = esCapturista;
        //        //txtUsuarioPersona.Enabled = esCapturista;
        //        //txtUsuarioPersona.Visible = esCapturista;
        //        //txtPasswordPersona.Enabled = esCapturista;
        //        //txtPasswordPersona.Visible = esCapturista;
        //    }
        //    bool esEnlace = (ddlCargoPersona.SelectedItem.Text == AdministrarPersonas.CargoEnlace);
        //    if (esEnlace)
        //    {
        //        newPersona.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        //        //gvCat_Personas.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        //    }
        //    bool esProveedor = (ddlCargoPersona.SelectedItem.Text == "PROVEEDOR");
        //    if (esProveedor)
        //    {
        //        newPersona.Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        //        //gvCat_Personas.Columns[numColEdit].Visible = User.IsInRole(AdministrarPersonas.CargoAdmonAbast);
        //    }
        //}
        protected void btnInsertar_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(),
            //  "err_msg",
            //  "alert('Dispatch assignment saved, but you forgot to click Confirm or Cancel!)');",
            //  true);
            if (string.IsNullOrWhiteSpace(txtNombrePersona.Text))
            {
                lblMsj.Text = "Favor de especificar el nombre de la persona nueva";
                ScriptManager.RegisterStartupScript(this, GetType(), "AccionModal", $"AccionModal('ModalMsj','show');", true);
            }
            else
            {
                try
                {
                    cat_personas nuevaPersona = new cat_personas();
                    nuevaPersona.NombrePersona = txtNombrePersona.Text;
                    nuevaPersona.CargoPersona = ddlCargoRolSistema.SelectedItem.Text;
                    nuevaPersona.CargoOrganizacional = txtCargoOrganizacional.Text;
                    nuevaPersona.fechaRegistro = DateTime.Now;
                    alimentacionEntities ctx = new alimentacionEntities();
                    ctx.cat_personas.Add(nuevaPersona);
                    ctx.SaveChanges();
                    gvPersonas.DataBind();
                    lblMsj.Text = "Se ha agregado el registro satisfactoriamente";
                    ScriptManager.RegisterStartupScript(this, GetType(), "AccionModal", $"AccionModal('ModalMsj','show');", true);
                    //string usuario = "";
                    //MembershipCreateStatus statusUsuarioCreado;
                    //var Usuario = Membership.GetUser(txtUsuarioPersona.Text);
                    //if (Usuario == null)
                    //{
                    //    if (ddlCargoPersona.SelectedItem.Text == AdministrarPersonas.CargoCapturista)
                    //    {
                    //        MembershipUser usuarioCreado = Membership.CreateUser(txtUsuarioPersona.Text, txtPasswordPersona.Text, txtEmailPersona.Text, null, null, true, out statusUsuarioCreado);
                    //        if (statusUsuarioCreado == MembershipCreateStatus.Success)
                    //        {
                    //            Roles.AddUserToRole(usuarioCreado.UserName, ddlCargoPersona.SelectedItem.Text);
                    //            usuario = usuarioCreado.UserName;
                    //        }
                    //    }
                    //    alimentacionEntities ctx = new alimentacionEntities();
                    //    cat_personas persona = new cat_personas();
                    //    persona.NombrePersona = txtNombrePersona.Text;
                    //    persona.CargoPersona = ddlCargoPersona.SelectedItem.Text;
                    //    persona.celular = txtCelularPersona.Text;
                    //    persona.email = txtEmailPersona.Text;
                    //    persona.usuario = usuario;
                    //    persona.fechaRegistro = DateTime.Now;
                    //    persona.Activo = true;
                    //    ctx.cat_personas.Add(persona);
                    //    ctx.SaveChanges();
                    //    //gvCat_Personas.DataBind();
                    //    txtNombrePersona.Text = "";
                    //    txtCelularPersona.Text = "";
                    //    txtEmailPersona.Text = "";
                    //    txtUsuarioPersona.Text = "";
                    //    txtPasswordPersona.Text = "";
                    //    filtrarGV_Personas();
                    //    //gvCat_Personas.DataBind();
                    //    limpiarCuadros();
                    //    lbl_msj.Text = ddlCargoPersona.SelectedItem.Text + " '" + persona.NombrePersona + "' agregado con éxito";
                    //    mpe_msj.Show();
                    //}
                }
                catch (Exception ex)
                {
                    lbl_msj.Text = "No se pudo completar la acción: " + ex.Message;
                    mpe_msj.Show();
                    //throw;
                }
            }
        }

        protected void txtUsuarioPersona_TextChanged(object sender, EventArgs e)
        {
            //OTRA VERSIÓN - NO BORRAR
            //MembershipAdapter membership = new MembershipAdapter();
            //var Usuario = membership.GetUser(txtNombrePersona.Text);
            //if (Usuario != null)
            //    lblMsjUsuario.Text = "NOMBRE DE USUARIO OCUPADO";
            //else
            //    lblMsjUsuario.Text = "NOMBRE DE USUARIO DISPONIBLE";
        }

        //protected void gvCat_Personas_Sorting(object sender, GridViewSortEventArgs e)
        //{
        //    filtrarGV_Personas();
        //}
        //protected void gvCat_Personas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    filtrarGV_Personas();
        //}
        //protected void gvCat_Personas_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "EditarFila")
        //    {
        //        int index = Convert.ToInt32(e.CommandArgument);
        //        //gvCat_Personas.EditIndex = index;
        //        //gvCat_Personas.Columns[NumColBtnEditar].Visible = false;
        //        //ddlCargoPersona.Enabled = false;
        //        filtrarGV_Personas();
        //        //gvCat_Personas.DataBind();
        //        limpiarCuadros();
        //    }
        //}
        //protected void imgbtnActualizar_Click(object sender, ImageClickEventArgs e)
        //{
        //    //gvCat_Personas.UpdateRow(gvCat_Personas.EditIndex, false);
        //    //gvCat_Personas.EditIndex = -1;
        //    //gvCat_Personas.Columns[NumColBtnEditar].Visible = true;
        //    //ddlCargoPersona.Enabled = true;
        //    filtrarGV_Personas();
        //    //gvCat_Personas.DataBind();
        //}

        protected void imgbtnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            //gvCat_Personas.EditIndex = -1;
            //gvCat_Personas.Columns[NumColBtnEditar].Visible = true;
            //ddlCargoPersona.Enabled = true;
            //filtrarGV_Personas();
            //gvCat_Personas.DataBind();
        }
        protected void gvCat_Personas_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!(bool)e.NewValues["Activo"])
            {
                int idPersona = (int)e.Keys["idpersona"];
                AdministrarPersonas admon = new AdministrarPersonas();
                admon.desactivarTodasDelegsAPersona(idPersona);
            }
        }
        //protected void rblistActInact_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    filtrarGV_Personas();
        //}
        //private void filtrarGV_Personas()
        //{
        //    string activosql = rblistActInact.SelectedIndex == 0 ? " AND it.Activo" : " AND !it.Activo";
        //    if (ddlCargoPersona.SelectedIndex != 0)
        //    {
        //        string cargoPersonasql = ddlCargoPersona.SelectedItem.Text == AdministrarPersonas.CargoAdministrador ?
        //            "it.CargoPersona LIKE '%" + AdministrarPersonas.CargoJefe + "%' OR it.CargoPersona LIKE '%" + AdministrarPersonas.CargoValidador + "%'" :
        //            "it.CargoPersona LIKE '" + ddlCargoPersona.SelectedItem.Text + "'";
        //        edsCat_Personas.Where = cargoPersonasql + activosql;
        //    }
        //    else
        //    {
        //        edsCat_Personas.Where = "(it.CargoPersona ='Capturista de Solicitudes' OR it.CargoPersona ='Enlace Administrativo'" +
        //        " OR it.CargoPersona = 'Jefe de la Oficina de Servicios de Alimentación' OR it.CargoPersona = 'Revisión de Alimentos' OR it.CargoPersona = 'Proveedor')" +
        //        activosql;
        //    }
        //    edsCat_Personas.DataBind();
        //    //gvCat_Personas.DataBind();
        //    //msjSinRegistros.Visible = (gvCat_Personas.Rows.Count == 0);
        //    //gvCat_Personas.Visible = (gvCat_Personas.Rows.Count != 0);
        //}

        #region Sección Asignaciones - Temporalmente deshabilitado
        //OTRA VERSIÓN - NO BORRAR
        //void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        //{
        //    int index = this.listBox1.IndexFromPoint(e.Location);
        //    if (index != System.Windows.Forms.ListBox.NoMatches)
        //    {
        //        MessageBox.Show(index.ToString());
        //    }
        //}
        protected void tblRelTipoRel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void limpiarCuadros()
        {
            //ddlRelPersona.Items.Clear();
            //listbxDestinosDisponibles.Items.Clear();
            //listbxDestinosDisponibles.DataBind();
            //listbxDestinosAsignados.Items.Clear();
            //listbxDestinosAsignados.DataBind();
        }
        protected void ddlRelCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlRelCargo.SelectedIndex != 0)
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    AdministrarPersonas admon = new AdministrarPersonas();

            //    List<cat_personas> listaPersonasPorCargo = new List<cat_personas>();
            //    if (ddlRelCargo.SelectedItem.Text == AdministrarPersonas.CargoAdministrador)
            //    {
            //        listaPersonasPorCargo = ctx.cat_personas.Where(p => p.CargoPersona == AdministrarPersonas.CargoJefe || p.CargoPersona == AdministrarPersonas.CargoValidador && p.Activo).ToList();
            //    }
            //    else
            //    {
            //        listaPersonasPorCargo = ctx.cat_personas.Where(p => p.CargoPersona == ddlRelCargo.SelectedItem.Text && p.Activo).ToList();
            //    }
            //    //List<cat_personas> listaPersonasPorCargo = ctx.cat_personas.Where(p => p.CargoPersona == ddlRelCargo.SelectedItem.Text && p.Activo).ToList();
            //    ddlRelPersona.DataSource = listaPersonasPorCargo;
            //    ddlRelPersona.DataBind();
            //    ddlRelPersona.Items.Insert(0, new ListItem("-SELECCIONE-", "0"));
            //    ddlRelPersona.ClearSelection();
            //    listbxDestinosDisponibles.DataSource = admon.getListaDelegsSinAsigXcargo(ddlRelCargo.SelectedItem.Text);
            //    listbxDestinosDisponibles.DataBind();
            //    listbxDestinosAsignados.Items.Clear();
            //    listbxDestinosAsignados.DataBind();
            //}
            //else
            //    limpiarCuadros();
        }

        protected void ddlRelPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlRelPersona.SelectedIndex != 0)
            //{
            //    AdministrarPersonas admon = new AdministrarPersonas();
            //    int id;
            //    int.TryParse(ddlRelPersona.SelectedValue, out id);
            //    listbxDestinosAsignados.DataSource = admon.getListaDelegsActivasXPersona(id);
            //    listbxDestinosAsignados.DataBind();
            //}
            //else
            //{
            //    listbxDestinosAsignados.Items.Clear();
            //    listbxDestinosAsignados.DataBind();
            //}
        }

        protected void imgBtnAsignar_Click(object sender, ImageClickEventArgs e)
        {
            //if (listbxDestinosDisponibles.SelectedItem != null)
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idCargo;
            //    int.TryParse(ddlRelCargo.SelectedItem.Value, out idCargo);
            //    int idPersona;
            //    int.TryParse(ddlRelPersona.SelectedItem.Value, out idPersona);
            //    int idDelegSeleccionada;
            //    int.TryParse(listbxDestinosDisponibles.SelectedItem.Value, out idDelegSeleccionada);
            //    delegaciones delegacion = ctx.delegaciones.Find(idDelegSeleccionada);
            //    cat_personas persona = ctx.cat_personas.Find(idPersona);
            //    if (idCargo != 0 && idPersona != 0 && delegacion != null && persona != null)
            //    {
            //        AdministrarPersonas admon = new AdministrarPersonas();
            //        admon.guardarRelacionDelegPersona(idDelegSeleccionada, idPersona, persona.CargoPersona);
            //        listbxDestinosDisponibles.DataSource = admon.getListaDelegsSinAsigXcargo(persona.CargoPersona);
            //        listbxDestinosDisponibles.DataBind();
            //        listbxDestinosAsignados.DataSource = admon.getListaDelegsActivasXPersona(idPersona);
            //        listbxDestinosAsignados.DataBind();
            //    }
            //}
        }

        protected void imgBtnRetirar_Click(object sender, ImageClickEventArgs e)
        {
            //if (listbxDestinosAsignados.SelectedItem != null)
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idCargo;
            //    int.TryParse(ddlRelCargo.SelectedItem.Value, out idCargo);
            //    int idPersona;
            //    int.TryParse(ddlRelPersona.SelectedItem.Value, out idPersona);
            //    int idDelegSeleccionada;
            //    int.TryParse(listbxDestinosAsignados.SelectedItem.Value, out idDelegSeleccionada);
            //    delegaciones delegacion = ctx.delegaciones.Find(idDelegSeleccionada);
            //    cat_personas persona = ctx.cat_personas.Find(idPersona);
            //    if (idCargo != 0 && idPersona != 0 && delegacion != null && persona != null)
            //    {
            //        AdministrarPersonas admon = new AdministrarPersonas();
            //        admon.desactivarUltimaRelDelegPersona(idDelegSeleccionada, idPersona);
            //        listbxDestinosDisponibles.DataSource = admon.getListaDelegsSinAsigXcargo(persona.CargoPersona);
            //        listbxDestinosDisponibles.DataBind();
            //        listbxDestinosAsignados.DataSource = admon.getListaDelegsActivasXPersona(idPersona);
            //        listbxDestinosAsignados.DataBind();
            //    }
            //}
        }

        protected void imgBtnAsignarTodos_Click(object sender, ImageClickEventArgs e)
        {
            //if (ddlRelCargo.SelectedItem != null && ddlRelPersona.SelectedItem != null)
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idCargo;
            //    int.TryParse(ddlRelCargo.SelectedItem.Value, out idCargo);
            //    int idPersona;
            //    int.TryParse(ddlRelPersona.SelectedItem.Value, out idPersona);
            //    cat_personas persona = ctx.cat_personas.Find(idPersona);
            //    if (idCargo != 0 && idPersona != 0 && persona != null)
            //    {
            //        AdministrarPersonas admon = new AdministrarPersonas();
            //        admon.setDelegsRestantesAPersona(idPersona, persona.CargoPersona);
            //        listbxDestinosDisponibles.DataSource = admon.getListaDelegsSinAsigXcargo(persona.CargoPersona);
            //        listbxDestinosDisponibles.DataBind();
            //        listbxDestinosAsignados.DataSource = admon.getListaDelegsActivasXPersona(idPersona);
            //        listbxDestinosAsignados.DataBind();
            //    }
            //}
        }

        protected void imgBtnRetirarTodos_Click(object sender, ImageClickEventArgs e)
        {
            //if (ddlRelCargo.SelectedItem != null && ddlRelPersona.SelectedItem != null)
            //{
            //    alimentacionEntities ctx = new alimentacionEntities();
            //    int idCargo;
            //    int.TryParse(ddlRelCargo.SelectedItem.Value, out idCargo);
            //    int idPersona;
            //    int.TryParse(ddlRelPersona.SelectedItem.Value, out idPersona);
            //    cat_personas persona = ctx.cat_personas.Find(idPersona);
            //    if (idCargo != 0 && idPersona != 0 && persona != null)
            //    {
            //        AdministrarPersonas admon = new AdministrarPersonas();
            //        admon.desactivarTodasDelegsAPersona(idPersona);
            //        listbxDestinosDisponibles.DataSource = admon.getListaDelegsSinAsigXcargo(persona.CargoPersona);
            //        listbxDestinosDisponibles.DataBind();
            //        listbxDestinosAsignados.DataSource = admon.getListaDelegsActivasXPersona(idPersona);
            //        listbxDestinosAsignados.DataBind();
            //    }
            //}
        }
        #endregion

        #region Sección Pager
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
            //gvCat_Personas.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gvCat_Personas_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                //InicializarPager(gvCat_Personas, e.Row, this, "ddlSelector");
            }
        }

        protected void gvCat_Personas_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            //if (gvCat_Personas.Rows.Count == 0 && gvCat_Personas.PageIndex != 0)
            //{
            //    gvCat_Personas.PageIndex--;
            //}
        }
        #endregion

        protected void ddlCargoRolSistema_DataBound(object sender, EventArgs e)
        {
            ddlCargoRolSistema.Items.Add("Autorizador");
            ddlCargoRolSistema.Items.Add("Autorizador_FuerzaCivil");
            ddlCargoRolSistema.Items.Add("Capturista de Solicitudes");
            ddlCargoRolSistema.Items.Add("Delegado Administrativo");
            ddlCargoRolSistema.Items.Add("Jefe de la Oficina de Servicios de Alimentación");
            ddlCargoRolSistema.Items.Add("Jefa de la Oficina de Servicios de Alimentación");
            ddlCargoRolSistema.Items.Add("Jefe de la Oficina de Abastecimiento");
            ddlCargoRolSistema.Items.Add("Jefa de la Oficina de Abastecimiento");
            ddlCargoRolSistema.Items.Add("Validador");
            ddlCargoRolSistema.Items.Add("Validador_FuerzaCivil");
            ddlCargoRolSistema.Items.Add("Validador_Logistica");
            ddlCargoRolSistema.Items.Add("Validador_Transito");
            ddlCargoRolSistema.Items.Add("VoBo");
        }

        protected void ddlCargoRolSistema_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCargoOrganizacional.Text = ddlCargoRolSistema.SelectedItem.Text;
        }

        protected void btnGardarEdit_Click(object sender, EventArgs e)
        {
            int idPersona = 0;
            if (!string.IsNullOrWhiteSpace(hfIDPersonaEdit.Value) && 
                int.TryParse(hfIDPersonaEdit.Value, out idPersona) &&
                idPersona != 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                cat_personas persona = ctx.cat_personas.Find(idPersona);
                if (persona != null)
                {
                    persona.NombrePersona = txtNombrePersonaEdit.Text;
                    persona.CargoPersona = txtCargoPersonaEdit.Text;
                    persona.CargoOrganizacional = txtCargoOrgPersonaEdit.Text;
                    ctx.SaveChanges();
                    gvPersonas.DataBind();
                    ScriptManager.RegisterStartupScript(this, GetType(), "AccionModal", $"AccionModal('ModalEditarPersona','hide');", true);
                    
                }
            }
        }

        protected void gvPersonas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idPersona = 0;
            if (e.CommandName.Equals("EditarPersona") && int.TryParse(e.CommandArgument.ToString(), out idPersona) && idPersona != 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                cat_personas persona = ctx.cat_personas.Find(idPersona);
                if (persona != null)
                {
                    txtNombrePersonaEdit.Text = persona.NombrePersona;
                    txtCargoPersonaEdit.Text = persona.CargoPersona;
                    txtCargoOrgPersonaEdit.Text = persona.CargoOrganizacional;
                    hfIDPersonaEdit.Value = persona.idpersona.ToString();
                    ScriptManager.RegisterStartupScript(this, GetType(), "AccionModal", $"AccionModal('ModalEditarPersona','show');", true);
                }
            }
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
    }
}