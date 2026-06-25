using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using System.Data;
using System.Drawing;
using System.Web.Providers.Entities;

namespace alimentos
{
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
        private string _antiXsrfTokenValue;

        protected void Page_Init(object sender, EventArgs e)
        {
            // The code below helps to protect against XSRF attacks
            var requestCookie = Request.Cookies[AntiXsrfTokenKey];
            Guid requestCookieGuidValue;
            if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
            {
                // Use the Anti-XSRF token from the cookie
                _antiXsrfTokenValue = requestCookie.Value;
                Page.ViewStateUserKey = _antiXsrfTokenValue;
            }
            else
            {
                // Generate a new Anti-XSRF token and save to the cookie
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N");
                Page.ViewStateUserKey = _antiXsrfTokenValue;

                var responseCookie = new HttpCookie(AntiXsrfTokenKey)
                {
                    HttpOnly = true,
                    Value = _antiXsrfTokenValue
                };
                if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
                {
                    responseCookie.Secure = true;
                }
                Response.Cookies.Set(responseCookie);
            }

            Page.PreLoad += master_Page_PreLoad;
        }

        protected void master_Page_PreLoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set Anti-XSRF token
                ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
                ViewState[AntiXsrfUserNameKey] = Context.User.Identity.Name ?? String.Empty;
            }
            else
            {
                // Validate the Anti-XSRF token
                if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
                    || (string)ViewState[AntiXsrfUserNameKey] != (Context.User.Identity.Name ?? String.Empty))
                {
                    throw new InvalidOperationException("Validation of Anti-XSRF token failed.");
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    MembershipUser myObject = Membership.GetUser();
                    string UserID = myObject.ProviderUserKey.ToString();

                    string textoGuardia = "";
                    alimentacionEntities ctx = new alimentacionEntities();
                    cat_personas personas = ctx.cat_personas.Where(p => p.usuario == Context.User.Identity.Name).FirstOrDefault();
                    if (personas != null)
                    {
                        AdministrarPersonas addorPers = new AdministrarPersonas();
                        string txt = addorPers.getTextoGuardia(DateTime.Now, personas.idpersona);
                        textoGuardia = string.IsNullOrEmpty(txt) ? "" : " | " + txt;
                    }

                    lblRol.Text = "| " + Roles.GetRolesForUser(Context.User.Identity.Name)[0] + textoGuardia;


                    //MembershipUser myObject = Membership.GetUser();
                    //string UserID = myObject.ProviderUserKey.ToString();
                    ////lblRol.Text = Context.User.ToString();
                    //lblRol.Text ="| " + Roles.GetRolesForUser(Context.User.Identity.Name)[0];
                }
                catch (Exception ex) { ex.GetBaseException(); }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            // Remove the forms-authentication ticket from the browser
            FormsAuthentication.SignOut();
            Response.Redirect("~/");
        }

        protected void imgBtn_CerrarSesion_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("~/Account/frmLogout.aspx");
        }
        protected void lnkLogo_Click(object sender, EventArgs e)
        {
            // Redirect to the SSP website
            Response.Redirect("~/");
        }
    }
}