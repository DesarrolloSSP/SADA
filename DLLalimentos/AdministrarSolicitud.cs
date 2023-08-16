using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLLalimentos
{
    public class AdministrarSolicitud
    {
        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;
        public enum AccionSolicitud { Edicion, Clonacion, Clonacion_reposicion, Revision}
        public static decimal CantidadRedondeada(decimal resultadoMult, int unidadMedida, int? idTipoCat)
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
                    decimal limite = (decimal)0.3;
                    if (idTipoCat == (int)AdminConstantes.TipoCategoria.ID_AGUA)
                    {
                        limite = (decimal)0.40001;
                    }
                    if (parteEntera == 0)
                    {
                        if (decimas >= limite)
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
                        if (decimas >= limite)
                            parteEntera++;
                        decimas = 0;
                    }
                }
            }
            return (parteEntera + decimas);
        }
    }
}
