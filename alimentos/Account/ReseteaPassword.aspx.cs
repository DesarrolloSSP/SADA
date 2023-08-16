using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Account
{
    public partial class ReseteaPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        //protected void Button1_Click(object sender, EventArgs e)
        //{

        //    string username = txtLogin.Text;
        //    string password = txtPassword.Text;
        //    MembershipUser mu = Membership.GetUser(username);

        //    if (mu != null)
        //    {
        //        mu.IsApproved = true;
        //        if (mu.IsLockedOut)
        //        {
        //            mu.UnlockUser();
        //        }
        //        mu.ChangePassword(mu.ResetPassword(), password);
        //    }

        //}
        protected void btnCambiarContrasena_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsuario.Text;
                string password = txtNuevaContrasena.Text;
                MembershipUser mu = Membership.GetUser(username);
                if (mu != null)
                {
                    if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                    {
                        mu.IsApproved = true;
                        if (mu.IsLockedOut)
                        {
                            mu.UnlockUser();
                        }
                        mu.ChangePassword(mu.ResetPassword(), password);
                        lbl_msj.Text = "La cuenta " + username + " ha sido actualizada con éxito.";
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('La cuenta ' + username + ' ha sido actualizada con éxito.','info')", true);
                        //mpe_msj.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                lbl_msj.Text = "Ocurrió un error al intentar cambiar la contraseña: " + ex.InnerException;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Ocurrió un error al intentar cambiar la contraseña','warning')", true);
                //mpe_msj.Show();
            }

        }

    }
}