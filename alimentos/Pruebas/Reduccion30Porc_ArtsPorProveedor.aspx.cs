using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class Reduccion30Porc_ArtsPorProveedor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        List<string> foliosSolicitudes = new List<string>();
        static int idProveedor = 0;
        protected void ProcesarSolicitudes()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<string> foliosSolicitudesCero = new List<string>();
            foreach (string folio in foliosSolicitudes)
            {
                bool cero = false;
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(foliosSolicitudes)).FirstOrDefault();
                if (solicitud != null)
                {
                    List<solicitud_art_detail> articulos = solicitud.solicitud_art_details.Where(d => d.idProveedorAsignado == idProveedor).ToList();
                    foreach (solicitud_art_detail articulo in articulos)
                    {
                        articulo.cantidad = articulo.cantidad - (articulo.cantidad.Value * (decimal)0.30);
                        articulo.cantidad = AdministrarSolicitud.CantidadRedondeada(articulo.cantidad.Value, (int)articulo.cat_licitacion.idunidadmedida, articulo.cat_licitacion.idtipocategoria);
                        if (!cero && articulo.cantidad <= 0)
                            cero = true;
                    }
                    ctx.SaveChanges();
                    if (cero)
                        foliosSolicitudesCero.Add(folio);
                }
            }
        }
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;
        protected decimal cantidadRedondeada(decimal resultadoMult, int unidadMedida)
        {
            /*Requerimiento de Alimentos y Abastecimientos (pfff al fin uno de las cosas que acordaron)....Iluso, dio algunos problemas, pero bueno, otro requerimiento más*/
            /*Si la unidad de medida del producto es KILO (Kilogramo) entonces se aplica el criterio => 3.433 sube a 3.500 || 3.423 baja a 3.400*/
            /*Si la unidad de medida del producto no es KILO (Kilogramo) entonces se aplica el criterio => 4.333 sube a 5 || 4.299 baja a 4*/
            // <> Kilo => FRASCO, LITRO, GARRAFA, PIEZA, PAQUETE, BULTO, BOLSA, ROLLO, BALON, CAJA (Hasta el momento - 13/10/14 02:26pm)
            //if (resultadoMult >= (decimal)0.26 && resultadoMult < (decimal)0.27)
            //{
            //    string entro = "si";
            //}
            decimal parteEntera = Math.Truncate(resultadoMult);
            decimal decimas = resultadoMult - parteEntera;
            if (unidadMedida != 0)
            {
                if (unidadMedida == ID_TIPO_UNIDADMEDIDA_KILO)
                {
                    if (parteEntera == 0)
                    {
                        return resultadoMult;
                    }
                    else
                    {
                        decimal cantidad = decimas * 10;
                        decimal decima = Math.Truncate(cantidad);
                        if (decima == 0)
                        {
                            if (cantidad >= (decimal)0.3)
                                decima++;
                            decimas = decima / 10;
                        }
                        else
                        {
                            decimal centecimas = cantidad - decima;
                            if (centecimas >= (decimal)0.3)
                                decima++;
                            decimas = decima / 10;
                        }
                    }
                }
                else
                {
                    if (parteEntera == 0)
                    {
                        if (decimas >= (decimal)0.3)
                        {
                            return 1;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                    else
                    {
                        if (decimas >= (decimal)0.3)
                            parteEntera++;
                        decimas = 0;
                    }
                }
            }
            return (parteEntera + decimas);
        }
    }
}
