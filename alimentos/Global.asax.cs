using System;
using System.IO;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace alimentos
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AuthConfig.RegisterOpenAuth();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();

            if (ex == null)
                return;

            int codigo = 500;

            if (ex is HttpException httpException)
            {
                codigo = httpException.GetHttpCode();
            }

            // Aquí irá el logger
            // ErrorLogger.Log(ex);

            Server.ClearError();

            string paginaDestino;

            switch (codigo)
            {
                case 401:
                    paginaDestino = "~/Error/401.aspx";
                    break;

                case 403:
                    paginaDestino = "~/Error/403.aspx";
                    break;

                case 404:
                    paginaDestino = "~/Error/404.aspx";
                    break;

                default:
                    paginaDestino = "~/Error/500.aspx";
                    break;
            }

            Response.Clear();
            Response.TrySkipIisCustomErrors = true;
            Response.Redirect(paginaDestino, false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}