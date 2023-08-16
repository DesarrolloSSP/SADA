using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Administracion
{
    public partial class Guardias : System.Web.UI.Page
    {
        private int numColBorrar = 6;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                divParteHorario.Visible = false;
                fs_CreacionNuevaGuardia.Visible = false;
                fs_GuardiasDelDia.Visible = false;
                msj_GV.Visible = false;
                setearHoras();
            }
        }
        protected void setearHoras()
        {
            string pre;
            ListItem item;
            for (int i=0;i<=23;i++)
            {
                pre ="";
                if (i < 10)
                    pre = "0";
                item = new ListItem(pre + i.ToString());
                ddlHoraInicio_Hora.Items.Add(item);
                ddlHoraFinal_Hora.Items.Add(item);

            }
            for (int i = 0; i <= 59; i++)
            {
                pre = "";
                if (i < 10)
                    pre = "0";
                item = new ListItem(pre + i.ToString());
                ddlHoraInicio_Minuto.Items.Add(item);
                ddlHoraFinal_Minuto.Items.Add(item);
            }
            ddlHoraInicio_Hora.DataBind();
            ddlHoraInicio_Minuto.DataBind();
            ddlHoraFinal_Hora.DataBind();
            ddlHoraFinal_Minuto.DataBind();
        }
        //protected void setearHora(MKB.TimePicker.TimeSelector selector)
        //{
        //    //DateTime dt = DateTime.Parse("12:35 PM");
        //    //MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
        //    //if (dt.ToString("tt") == "AM")
        //    //{
        //    //    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
        //    //}
        //    //else.
        //    //{
        //    //    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
        //    //}
        //    //TimeSelector9.SetTime(dt.Hour, dt.Minute, am_pm);
        //}
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            AdministrarPersonas addorPers = new AdministrarPersonas();
            if (!addorPers.estaEnGuardia(DateTime.Parse(txtFechaGuardia.Text), int.Parse(ddlPersonas.SelectedValue)))
            {
                TimeSpan horaInicial = new TimeSpan(ddlHoraInicio_Hora.SelectedIndex, ddlHoraInicio_Minuto.SelectedIndex,0);
                TimeSpan horaFinal = new TimeSpan(ddlHoraFinal_Hora.SelectedIndex, ddlHoraFinal_Minuto.SelectedIndex, 0);
                int compararHoras = horaFinal.CompareTo(horaInicial);
                if (compararHoras >= 0)
                {
                    //alimentacionEntities ctx = new alimentacionEntities();
                    //guardias nuevaGuardia = new guardias();
                    //nuevaGuardia.idPersona = int.Parse(ddlPersonas.SelectedValue);
                    //nuevaGuardia.fechaGuardia = DateTime.Parse(txtFechaGuardia.Text);
                    //nuevaGuardia.considerarHoras = chbxHorario.Checked;
                    //if (chbxHorario.Checked)
                    //{
                    //    nuevaGuardia.horaInicial = new TimeSpan(ddlHoraInicio_Hora.SelectedIndex, ddlHoraInicio_Minuto.SelectedIndex, 0);
                    //    nuevaGuardia.horaFinal = new TimeSpan(ddlHoraFinal_Hora.SelectedIndex, ddlHoraFinal_Minuto.SelectedIndex, 0);
                    //}
                    //else
                    //{
                    //    nuevaGuardia.horaInicial = new TimeSpan(0,0,0);
                    //    nuevaGuardia.horaFinal = new TimeSpan(23,59,59);
                    //}
                    ////nuevaGuardia.visualizarTodosDestinos = chbxPuedeCrearTodas.Checked;
                    ////nuevaGuardia.crearOperativos = chbxPuedeCrearOperativos.Checked;
                    //nuevaGuardia.fechaRegistro = DateTime.Now;
                    //ctx.guardias.Add(nuevaGuardia);
                    //ctx.SaveChanges();
                    //gv_PersonasGuardia.DataBind();
                    //limpiarRegistro();
                }
                else
                {
                    lbl_msj.Text = "La hora final no puede ser menor a la incial. Los cambios no fueron guardados";
                    mpe_msj.Show();
                }
            }
            else
            {
                lbl_msj.Text = "La persona seleccionada ya ha sido asignada en una guardia el día seleccionado, no se puede asignar mas de una guardia al día a una misma persona";
                mpe_msj.Show();
            }

        }
        protected void filtradoGV()
        {
            DateTime fechaSeleccionada = DateTime.Parse(txtFechaGuardia.Text);
            string fechaGuardiaI = fechaSeleccionada.ToString("yyyy-MM-dd HH:mm");
            string fechaGuardiaF = fechaSeleccionada.ToString("yyyy-MM-dd");
            edsGuardias.Where = "(it.fechaGuardia >= DATETIME '" + fechaGuardiaI + "') AND (it.fechaGuardia <= DATETIME '" + fechaGuardiaF + " 23:59')";
            edsGuardias.DataBind();
            gv_PersonasGuardia.DataBind();
        }
        protected void limpiarRegistro()
        {
            ddlPersonas.ClearSelection();
            chbxHorario.Checked = false;
            divParteHorario.Visible = false;
            filtradoGV();
            msj_GV.Visible = false;
            ddlHoraInicio_Hora.ClearSelection();
            ddlHoraInicio_Minuto.ClearSelection();
            ddlHoraFinal_Hora.ClearSelection();
            ddlHoraFinal_Minuto.ClearSelection();
            //chbxPuedeCrearTodas.Checked = false;
            //chbxPuedeCrearOperativos.Checked = false;
        }
        protected void chbxHorario_CheckedChanged(object sender, EventArgs e)
        {
            divParteHorario.Visible = chbxHorario.Checked;
        }

        protected void txtFechaGuardia_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(txtFechaGuardia.Text))
            {
                DateTime fechaSeleccionada = DateTime.Parse(txtFechaGuardia.Text);
                DateTime hoy = DateTime.Now;
                int comparacion = DateTime.Compare(fechaSeleccionada.Date, DateTime.Now.Date);
                if (comparacion < 0)
                {
                    gv_PersonasGuardia.Columns[numColBorrar].Visible = false;
                    fs_CreacionNuevaGuardia.Visible = false;
                }
                else
                {
                    fs_CreacionNuevaGuardia.Visible = true;
                }
                filtradoGV();
                fs_GuardiasDelDia.Visible = true;
                if (gv_PersonasGuardia.Rows.Count == 0)
                {
                    msj_GV.Visible = true;
                }
                else
                {
                    msj_GV.Visible = false;
                }
            }
            else
            {
                gv_PersonasGuardia.Columns[numColBorrar].Visible = true;
                fs_CreacionNuevaGuardia.Visible = false;
                fs_GuardiasDelDia.Visible = false;
                msj_GV.Visible = false;
                edsGuardias.Where = "";
                edsGuardias.DataBind();
                gv_PersonasGuardia.DataBind();
            }
        }

        protected void ddlPersonas_SelectedIndexChanged(object sender, EventArgs e)
        {
            //alimentacionEntities ctx = new alimentacionEntities();
            //DateTime fechaSeleccionada = DateTime.Parse(txtFechaGuardia.Text);
            //guardias guardiaExistente = ctx.guardias.Where(g => g.fechaGuardia == fechaSeleccionada && g.idPersona == int.Parse(ddlPersonas.SelectedValue)).FirstOrDefault();
            //if ( guardiaExistente != null)
            //{
            //    //Notificar que existe
            //}

            AdministrarPersonas addorPers = new AdministrarPersonas();
            if (addorPers.estaEnGuardia(DateTime.Parse(txtFechaGuardia.Text), int.Parse(ddlPersonas.SelectedValue)))
            {
                lbl_msj.Text = "La persona seleccionada ya ha sido asignada en una guardia el día seleccionado, no se puede asignar mas de una guardia al día a una misma persona";
                mpe_msj.Show();
            }
        }

        protected void gv_PersonasGuardia_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EliminarFila")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = gv_PersonasGuardia.Rows[index];
                int idGuardia = Convert.ToInt32(gv_PersonasGuardia.DataKeys[selectedRow.RowIndex].Value);
                using (alimentacionEntities context = new alimentacionEntities())
                {
                    guardias guardia = context.guardias.Find(idGuardia);
                    context.guardias.Remove(guardia);
                    context.SaveChanges();
                    gv_PersonasGuardia.DataBind();
                    filtradoGV();
                }
            }
        }
    }
}