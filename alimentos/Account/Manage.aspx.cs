using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Security;
using System.Web.UI;
using Microsoft.AspNet.Membership.OpenAuth;

namespace alimentos.Account
{
    public partial class Manage : System.Web.UI.Page
    {
        protected string SuccessMessage
        {
            get;
            private set;
        }

        protected bool CanRemoveExternalLogins
        {
            get;
            private set;
        }

        protected void Page_Load()
        {
            if (!IsPostBack)
            {
                // Determine the sections to render
                var hasLocalPassword = OpenAuth.HasLocalPassword(User.Identity.Name);
                //setPassword.Visible = !hasLocalPassword;
                //changePassword.Visible = hasLocalPassword;

                CanRemoveExternalLogins = hasLocalPassword;

                // Render success message
                var message = Request.QueryString["m"];
                if (message != null)
                {
                    // Strip the query string from action
                    Form.Action = ResolveUrl("~/Account/Manage");

                    SuccessMessage =
                        message == "ChangePwdSuccess" ? "Tu contraseña ha sido cambiada"
                        : message == "SetPwdSuccess" ? "Tu contraseña ha sido creada."
                        : message == "RemoveLoginSuccess" ? "El login externo ha sido removido."
                        : String.Empty;
                    successMessage.Visible = !String.IsNullOrEmpty(SuccessMessage);
                }
            }

        }

        protected void setPassword_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                //var result = OpenAuth.AddLocalPassword(User.Identity.Name, password.Text);
                //if (result.IsSuccessful)
                //{
                //    Response.Redirect("~/Account/Manage?m=SetPwdSuccess");
                //}
                //else
                //{

                //    ModelState.AddModelError("NewPassword", result.ErrorMessage);

                //}
            }
        }


        public IEnumerable<OpenAuthAccountData> GetExternalLogins()
        {
            var accounts = OpenAuth.GetAccountsForUser(User.Identity.Name);
            CanRemoveExternalLogins = CanRemoveExternalLogins || accounts.Count() > 1;
            return accounts;
        }

        public void RemoveExternalLogin(string providerName, string providerUserId)
        {
            var m = OpenAuth.DeleteAccount(User.Identity.Name, providerName, providerUserId)
                ? "?m=RemoveLoginSuccess"
                : String.Empty;
            Response.Redirect("~/Account/Manage" + m);
        }


        protected static string ConvertToDisplayDateTime(DateTime? utcDateTime)
        {
            // You can change this method to convert the UTC date time into the desired display
            // offset and format. Here we're converting it to the server timezone and formatting
            // as a short date and a long time string, using the current thread culture.
            return utcDateTime.HasValue ? utcDateTime.Value.ToLocalTime().ToString("G") : "[never]";
        }

        protected void btn_CambiaPassword_Click(object sender, EventArgs e)
        {
            string username = User.Identity.Name;
            string password = NewPassword.Text;
            string oldPassword = CurrentPassword.Text;
            MembershipUser mu = Membership.GetUser(username);
            if (mu != null)
            {
                mu.IsApproved = true;
                if (mu.IsLockedOut)
                {
                    mu.UnlockUser();
                }
                if (Membership.ValidateUser(username, oldPassword))
                {
                    //mu.ChangePassword(mu.ResetPassword(), password);
                    lbl_msj.Text = "Contraseña cambiada exitosamente";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Contraseña cambiada exitosamente','info')", true);
                    //mpe_msj.Show();
                }
                else
                {
                    lbl_msj.Text = "Contraseña actual incorrecta, no se han realizado cambios";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Contraseña actual incorrecta, no se han realizado cambios','warning')", true);
                    //mpe_msj.Show();
                }
            }
        }
    }
}