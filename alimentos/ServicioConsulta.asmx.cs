using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace alimentos
{
    /// <summary>
    /// Summary description for ServicioConsulta
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class ServicioConsulta : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        [WebMethod]
        //public List<cat_licitacion> busquedaArticulo(string texto)
        public string busquedaArticulo(string texto)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var resultado = (from articulo in ctx.cat_licitacion
                                 where articulo.descripcion.ToLower().Contains(texto.ToLower())
                                 select articulo);
                //return resultado.ToList(); ;
                return texto;
            }
            catch (Exception e) { return null; }
        }
    }
}
