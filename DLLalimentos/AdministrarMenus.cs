using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLLalimentos
{
    public class AdministrarMenus
    {
        //ARTÍCULOS QUE SON 'AZÚCAR', 'ACEITE', 'SAL' Y 'CARNE DE POLLO'
        List<int> listadoIdArticulosNoAplicaAumento = new List<int>{ 38, 39, 40, 537, 553, 1139, 1140, 1141,1623,1624,1625, 
                                              2, 3, 1104, 583, 549, 1105, 4, 5, 1106, 1594,1595,1596,
                                              1343, 217, 216, 1344, 1812,1813,
                                              357, 358, 1481, 1480, 355, 356, 482, 90, 400, 401, 424, 1515, 1522, 432, 431, 1521, 1523, 481, 1587, 531, 654, 653, 429, 430, 1519, 1520, 427, 428, 1517, 1518,1929,1930,1961,1962,1963,1964,1965,
                                              3335,3336,3367,3368,3365,3366};
        
        public AdministrarMenus()
        { }
        public decimal porcentajeAjustado(decimal porcentaje, int idArticulo)
        {
            decimal nuevoPorcentaje = porcentaje;
            //EL PORCENTAJE DE REDUCCIÓN QUEDA A 30%...EXCEPTO EN ARTÍCULOS DE LA SOLCITUD QUE SEAN ABARROTES, FRUTAS Y VERDURAS, CARNES....EXCEPTO 'AZÚCAR', 'ACEITE', 'SAL' Y 'CARNE DE POLLO'
            //QUE QUEDA EN 20%
            if (listadoIdArticulosNoAplicaAumento.IndexOf(idArticulo) >= 0)
            {
                nuevoPorcentaje = (decimal)0.20;
            }
            return nuevoPorcentaje;
        }
        public decimal aplicarReduccion(cat_menu menu, cat_licitacion articulo, decimal cantidadAReducir)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menu != null && menu.puedeReducirse != null && (bool)menu.puedeReducirse && menu.porcentajeReduccion != null)
            {
                if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
                {
                    decimal reduccion = cantidadAReducir * porcentajeAjustado((decimal)menu.porcentajeReduccion, articulo.idarticulo);
                    return cantidadAReducir - reduccion;
                }
            }
            return cantidadAReducir;
        }
        public decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, cat_licitacion articulo, decimal cantidadAReducir)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menuPuedeReducirse)
            {
                if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
                {
                    decimal reducción = cantidadAReducir * porcentajeAjustado((decimal)porcentajeReduccion, articulo.idarticulo);
                    return cantidadAReducir - reducción;
                }
            }
            return cantidadAReducir;
        }
        public decimal aplicarReduccion(bool menuPuedeReducirse, decimal porcentajeReduccion, bool articuloPuedeReducirse, decimal cantidadAReducir, int idArticulo)
        {
            // 06/11/14 Quitar un 20% de la cantidad cuando sean menús del: Menu 1, Menu 2, Menu 3, Menu 4, Comedor-Pecx-Base16 1,2,3 y 4 con sus variantes 1°,2° y 3° Entregas
            if (menuPuedeReducirse)
            {
                if (articuloPuedeReducirse)
                {
                    decimal reducción = cantidadAReducir * porcentajeAjustado((decimal)porcentajeReduccion, idArticulo);
                    return cantidadAReducir - reducción;
                }
            }
            return cantidadAReducir;
        }
        public bool piernasDePolloInforme(int idArticulo)
        {
            bool considerada = false;
            if (idArticulo == 431 || idArticulo == 432 || idArticulo == 1521 || idArticulo == 1522 || idArticulo == 1963 || idArticulo == 1964)
                considerada = true;
            return considerada;
        }
        public bool piernasDePolloFrescaInforme(int idArticulo)
        {
            bool considerada = false;
            if (idArticulo == 431 || idArticulo == 1521 || idArticulo == 1963)
                considerada = true;
            return considerada;
        }
        public bool piernasDePolloCongeladasInforme(int idArticulo)
        {
            bool considerada = false;
            if (idArticulo == 432 || idArticulo == 1522 || idArticulo == 1964)
                considerada = true;
            return considerada;
        }
        public bool puedeEditarGramajes(int? idAcuerdo)
        {
            //A PARTIR DEL ACUERDO 2017, EL GRAMAJE DEL ARTÍCULO PRESENTE EN EL MENÚ NO NECESARIAMENTE SERÁ IGUAL AL GRAMAJE DEL MISMO ARTÍCULO PRESENTE EN EL CATÁLOGO DE ARTÍCULOS, POR LO QUE LA VISUALIZACIÓN Y EDICIÓN DE GRAMAJES DE MENÚS DEL ACUERDO 2017 PARA 'ARRIBA' (PREVINIENDO EL 2018 Y DEMÁS AÑOS) SERÁ POR EL GRAMAJE GUARDADO EN EL MENÚ, LOS DEMÁS MOSTRARÁN GRAMAJES DE LOS ARTÍCULOS DEL CATÁLOGO
            if (idAcuerdo == null || idAcuerdo <= 0 || idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2014 || idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2015 || idAcuerdo == (int)AdministrarAcuerdos.Acuerdos.ACUERDO_2016)
                return false;
            else
                return true;
        }
    }
}
