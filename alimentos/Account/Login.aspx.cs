using System;
using System.Collections.Generic;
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
                    lblError.Text = "SE HA BLOQUADO EL USUARIO";
                }
                else
                {
                    FormsAuthentication.SetAuthCookie(usuario.UserName, createPersistentCookie: false);
                    Response.Redirect("~/");
                }
            }
            else
            {
                if (usuario != null && usuario.IsLockedOut)
                {
                    lblError.Text = "SE HA BLOQUEADO EL USUARIO DEBIDO AL MÁXIMO NÚMERO DE INTENTOS FALLIDOS, FAVOR DE CONTACTAR AL ADMINISTRADOR DEL SISTEMA AL TELÉFONO (228) 1-41-38-00 Ext. 8000";
                }
                else
                {
                    lblError.Text = "ERROR DE USUARIO Y/O CONTRASEÑA";
                }
            }
        }
    }
}