using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Account
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Login1_LoggedIn(object sender, EventArgs e)
        {
            Response.Redirect("~/");
        }
        protected void LoginButton_Click(object sender, EventArgs e)
        {
            MembershipUser usuario = Membership.GetUser(UserName.Text);
            if (Membership.ValidateUser(UserName.Text, Password.Text))
            {
                if (usuario.IsLockedOut)
                {
                    //lblError.Text = "SE HA BLOQUADO EL USUARIO";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "errorAlert", "Swal.fire({ icon: 'error', title: 'Error', text: 'Usuario bloqueado.' });", true);

                }
                else
                {
                    FormsAuthentication.SetAuthCookie(usuario.UserName, createPersistentCookie: false);
                    string url = ResolveUrl("~/Default.aspx");
                    string script = $@"
    Swal.fire({{
        icon: 'success',
        title: 'Bienvenido',
        text: 'Inicio de sesión exitoso.',
        timer: 1500,
        showConfirmButton: false
    }}).then(() => {{
        window.location.href = '{url}';
    }});";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "successAlert", script, true);



                    //FormsAuthentication.SetAuthCookie(usuario.UserName, createPersistentCookie: false);
                    //Response.Redirect("~/");
                }
            }
            else
            {
                if (usuario != null && usuario.IsLockedOut)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "errorAlert", "Swal.fire({ icon: 'error', title: 'Error', text: 'Usuario bloqueado por intentos fallidos.' });", true);
                    //lblError.Text = "SE HA BLOQUEADO EL USUARIO DEBIDO AL MÁXIMO NÚMERO DE INTENTOS FALLIDOS, FAVOR DE CONTACTAR AL ADMINISTRADOR DEL SISTEMA AL TELÉFONO (228) 1-41-38-00 Ext. 8000";
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "errorAlert", "Swal.fire({ icon: 'error', title: 'Error', text: 'Error en los datos ingresados.' });", true);
                    UserName.Focus();
                    //lblError.Text = "ERROR DE USUARIO Y/O CONTRASEÑA";
                }
            }
        }
    }
}