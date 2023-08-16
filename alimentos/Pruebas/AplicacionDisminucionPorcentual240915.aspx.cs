using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class AplicacionDisminucionPorcentual240915 : System.Web.UI.Page
    {
        //24-09-15
        //string[] listadoFoliosADisminuir = { "001/0072", "001/0073", "002/0048", "003/0048", "004/0103", "004/0104", "005/0048", "006/0049", "007/0048", "008/0053", "010/0048",
        //                             "011/0049", "012/0049", "013/0048", "014/0048", "015/0048", "016/0049", "017/0048", "017/0048", "018/0048", "019/0049", "020/0051",
        //                             "021/0048", "022/0048", "024/0048", "026/0049", "027/0049", "036/0049", "057/0048", "058/0184", "058/0185", "058/0186", "065/0048",
        //                             "066/0048", "076/0071", "076/0072", "078/0048", "079/0049", "085/0049", "086/0148", "086/0149", "086/0150", "087/0048", "088/0154",
        //                             "088/0155", "088/0156", "090/0049", "092/0049", "093/0048", "094/0048", "095/0048", "100/0051", "101/0047", "102/0047", "104/0045",
        //                             "146/0037", "155/0035", "171/0031", "183/0029", "215/0024", "250/0017", "253/0014", "257/0014", "261/0011", "265/0010", "277/0006" };
        //30-09-15
        //string[] listadoFoliosADisminuir = { "001/0074", "001/0075", "002/0049", "003/0049", "004/0106", "004/0107", "005/0049", "006/0050", "008/0056", "010/0049", "011/0050", "012/0050", 
        //                                       "013/0049", "014/0050", "015/0049", "016/0050", "017/0049", "018/0049", "019/0050", "020/0052", "021/0049", "022/0049", "024/0049", "026/0050",
        //                                       "027/0050", "030/0050", "036/0050", "057/0049", "058/0188", "058/0189", "058/0190", "065/0049", "066/0049", "076/0073", "076/0074", "078/0049",
        //                                       "079/0051", "085/0051", "086/0151", "086/0152", "086/0153", "087/0049", "088/0157", "088/0158", "088/0159", "090/0050", "092/0050", "093/0049",
        //                                       "094/0049", "095/0049", "100/0052", "101/0048", "102/0048", "104/0046", "146/0038", "171/0032", "183/0030", "215/0025", "250/0018", "253/0015",
        //                                       "257/0015", "261/0012", "265/0011", "277/0007" };
        //01-10-15
        //string[] listadoFoliosADisminuir = { "008/0056", "006/0050" };
        //06/10/15
        //string[] listadoFoliosADisminuir = { "001/0076", "001/0077", "002/0050", "003/0050", "004/0109", "004/0110", "005/0050", "006/0052", "007/0052", "008/0058", "010/0050", "011/0051", 
        //                                       "012/0051", "013/0050", "014/0051", "015/0050", "016/0051", "017/0050", "018/0050", "019/0051", "020/0053", "021/0050", "022/0050", "024/0050", 
        //                                       "045/0050", "057/0050", "058/0192", "058/0193", "058/0194", "065/0050", "066/0050", "076/0075", "076/0076", "078/0050", "079/0052", "085/0053", 
        //                                       "086/0154", "086/0155", "086/0156", "087/0050", "088/0160", "088/0161", "088/0162", "092/0051", "093/0050", "094/0050", "155/0036", "183/0031", 
        //                                       "250/0019", "257/0051" };
        //07-10-15
        //string[] listadoFoliosADisminuir = { "026/0051", "027/0051", "036/0051", "090/0001", "100/0053", "101/0049", "102/0049", "104/0047", "146/0040", "171/0033", 
        //                                       "215/0026", "253/0016", "265/0012", "277/0008", "286/0001", "287/0001" };
        //13/10/15
        //string[] listadoFoliosADisminuir = { "250/0020", "155/0037", "085/0054", "183/0032", "003/0051", "020/0054", "057/0051", "024/0051", "006/0053", "005/0051", "065/0051", "087/0051", 
        //                                       "013/0051", "018/0051", "011/0052", "015/0051", "022/0051", "014/0052", "066/0051", "093/0051", "078/0051", "021/0051", "094/0051", "079/0053", 
        //                                       "088/0163", "088/0164", "088/0165", "058/0198", "058/0199", "058/0200", "086/0157", "086/0158", "086/0159", "017/0051", "019/0052", "016/0052", 
        //                                       "010/0051", "008/0059", "012/0052", "002/0051", "257/0017", "261/0014", "092/0052", "095/0051" };
        //string[] listadoFoliosADisminuir = {"076/0078", "076/0077"};
        //20/10/15
        //string[] listadoFoliosADisminuir = { "015/0052", "022/0052", "014/0053", "066/0052", "065/0052", "078/0052", "007/0054", "021/0052", "094/0052", "079/0054", "088/0167", "088/0168", 
        //                                       "088/0169", "058/0205", "058/0206", "058/0207", "005/0052", "065/0052", "087/0052", "001/0080", "001/0081", "004/0114", "004/0115", "013/0052", 
        //                                       "018/0052", "011/0053", "017/0052", "008/0060", "016/0056", "010/0053", "092/0003", "012/0053", "095/0052", "002/0052", "257/0018", "019/0053", 
        //                                       "261/0015", "086/0160", "086/0161", "086/0162", "020/0055", "024/0052", "006/0054", "085/0055", "057/0052", "250/0021", "155/0038", "003/0052", 
        //                                       "183/0033", "027/0053", "171/0035", "100/0055", "102/0051", "265/0014", "101/0051", "104/0049", "215/0028", "277/0010", "253/0018", "026/0053", 
        //                                       "036/0053", "090/0053", "288/0002", "290/0002", "289/0003", "286/0004", "289/0002" };
        //20/10/15
        //string[] listadoFoliosADisminuir = { "027/0052", "171/0034", "100/0054", "102/0050", "265/0013", "101/0050", "104/0048", "215/0027", "277/0009", "253/0017", "026/0052", 
        //                                       "036/0052", "090/0052", "288/0001", "290/0001", "287/0002", "286/0002", "289/0001" };
        //27/10/15
        //string[] listadoFoliosADisminuir = { "058/0214", "005/0053", "065/0053", "087/0053", "001/0082", "001/0083", "004/0118", "013/0053", "018/0053", "011/0054", "015/0053", "022/0053", 
        //                                       "014/0054", "066/0053", "093/0053", "078/0053", "007/0055", "021/0053", "094/0053", "079/0056", "019/0054", "092/0054", "088/0171", "088/0172", 
        //                                       "088/0173", "016/0054", "012/0054", "257/0019", "057/0053", "085/0057", "006/0055", "024/0053", "020/0056", "250/0022", "003/0053", "155/0039", 
        //                                       "183/0034", "086/0163", "086/0164", "086/0165", "017/0053", "081/0062", "095/0053", "010/0053", "002/0053", "261/0016", "027/0054", "100/0056", 
        //                                       "102/0052", "104/0050", "036/0054", "090/0054", "289/0003" };
        //
        //27/10/15
        //string[] listadoFoliosADisminuir = { "171/0036", "265/0015", "101/0052", "215/0029", "277/0011", "253/0019", "026/0054", "288/0003", "290/0003", "287/0011", "286/0005" };
        //30/10/15
        //string[] listadoFoliosADisminuir = { "058/0216", "058/0217", "058/0218", "005/0054", "065/0054", "087/0054", "001/0084", "001/0085", "004/0121", "004/0122", "013/0054", "011/0055", 
        //                                       "015/0054", "022/0054", "014/0055", "066/0054", "018/0054", "093/0054", "078/0054", "007/0056", "021/0054", "094/0054", "079/0057", "088/0175", 
        //                                       "088/0176", "088/0177", "155/0040", "003/0054", "250/0023", "020/0057", "024/0054", "006/0056", "085/0058", "057/0054", "183/0035", "086/0166", 
        //                                       "086/0167", "086/0168" };

        //04/11/15
        //string[] listadoFoliosADisminuir = { "027/0055", "171/0037", "102/0053", "265/0016", "101/0053", "104/0051", "215/0030", "253/0020", "026/0055", "036/0055", 
        //                                       "090/0055", "289/0004", "261/0017", "257/0020", "019/0055", "002/0054" };
        //09/11/15
        //string[] listadoFoliosADisminuir = { "058/0223", "005/0055", "065/0055", "087/0055", "001/0086", "001/0087", "004/0124", "004/0125", "013/0056", "018/0055", 
        //                                       "011/0056", "017/0055", "095/0055", "010/0055", "015/0055", "022/0055", "014/0056", "066/0055", "093/0055", "078/0055", 
        //                                       "007/0057", "021/0055", "094/0055", "088/0178", "088/0179", "088/0180", "019/0056", "079/0058", "092/0056", "016/0056", 
        //                                       "012/0056", "257/0021", "009/0055", "183/0036", "155/0041", "003/0055", "250/0024", "020/0058", "057/0055", "024/0055", 
        //                                       "006/0057", "085/0059", "002/0055", "008/0064", "261/0018" };
        //09//11/15
        string[] listadoFoliosADisminuir = { "171/0038", "100/0058", "102/0054", "265/0017", "101/0054", "104/0052", "215/0031", "253/0021", "026/0056", 
                                               "036/0056", "090/0057", "288/0005", "289/0005" };
        //string[] listadoFoliosADisminuir = { };

        private static int ID_TIPO_UNIDADMEDIDA_KILO = 10;
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        //MÉTODO PARA REDUCIR EL 10% EXTRA A LOS ARTÍCULOS DE LAS SOLICITUDES DADAS (PARA CUMPLIR CON EL REQUERIMIENTO DE QUE AHORA LA REDUCCIÓN SERÁ DEL 30% Y HAY QUE APLICAR 
        //LA REDUCCIÓN RETROACTIVA DEL 10% A LAS SOLICITUDES QUE YA ESTABAN HECHAS
        protected void aplicarDisminuciones()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            foreach(string folio in listadoFoliosADisminuir)
            {
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio)).FirstOrDefault();
                string resultadoArticulo = "";
                if (solicitud != null)
                {
                    //SELECCIONAR ARTÍCULOS DE LA SOLCITUD QUE SEAN ABARROTES, FRUTAS Y VERDURAS, CARNES....EXCEPTO 'AZÚCAR', 'ACEITE', 'SAL' Y 'CARNE DE POLLO'
                    List<solicitud_art_detail> ListaArticulosSolicitados = ctx.solicitud_art_details.Where(art => 
                        art.id_solicitud == solicitud.id &&
                        (art.cat_licitacion.idtipocategoria == 1 || art.cat_licitacion.idtipocategoria == 2 || art.cat_licitacion.idtipocategoria == 4) &&
                        (art.id_art_lic != 38 && art.id_art_lic != 39 && art.id_art_lic != 40 && art.id_art_lic != 537 && art.id_art_lic != 553 && art.id_art_lic != 1139 && art.id_art_lic != 1140 && art.id_art_lic != 1141 &&
                        art.id_art_lic != 2 && art.id_art_lic != 3 && art.id_art_lic != 1104 && art.id_art_lic != 583 && art.id_art_lic != 549 && art.id_art_lic != 1105 && art.id_art_lic != 4 && art.id_art_lic != 5 && art.id_art_lic != 1106 &&
                        art.id_art_lic != 1343 && art.id_art_lic != 217 && art.id_art_lic != 216 && art.id_art_lic != 1344 && 
                        art.id_art_lic != 357 && art.id_art_lic != 358 && art.id_art_lic != 1481 && art.id_art_lic != 1480 && art.id_art_lic != 355 && art.id_art_lic != 356 && art.id_art_lic != 482 && art.id_art_lic != 90 && art.id_art_lic != 400 && art.id_art_lic != 401 && art.id_art_lic != 424 && art.id_art_lic != 1515 && art.id_art_lic != 1522 && art.id_art_lic != 432 && art.id_art_lic != 431 && art.id_art_lic != 1521 && art.id_art_lic != 1523 && art.id_art_lic != 481 && art.id_art_lic != 1587 && art.id_art_lic != 531 && art.id_art_lic != 654 && art.id_art_lic != 653 && art.id_art_lic != 429 && art.id_art_lic != 430 && art.id_art_lic != 1519 && art.id_art_lic != 1520 && art.id_art_lic != 427 && art.id_art_lic != 428 && art.id_art_lic != 1517 && art.id_art_lic != 1518
                        )).ToList();

                    //Método utilizado siempre en la normativa diaria
                    //if (menu != null && menu.puedeReducirse != null && (bool)menu.puedeReducirse && menu.porcentajeReduccion != null)
                    //{
                    //    if (articulo != null && articulo.puedeReducirse != null && (bool)articulo.puedeReducirse)
                    //    {
                    //        decimal reduccion = cantidadAReducir * (decimal)menu.porcentajeReduccion;
                    //        return cantidadAReducir - reduccion;
                    //    }
                    //}

                    foreach (solicitud_art_detail articuloSolicitado in ListaArticulosSolicitados)
                    {
                        decimal cantidadSolicitada = Convert.ToDecimal(articuloSolicitado.cantidad);
                        decimal cantidadReducida = cantidadSolicitada - (cantidadSolicitada * (decimal)0.10);
                        decimal cantidadNueva = AdministrarSolicitud.CantidadRedondeada(cantidadReducida, Convert.ToInt32(articuloSolicitado.cat_licitacion.idunidadmedida), articuloSolicitado.cat_licitacion.idtipocategoria);
                        articuloSolicitado.cantidad = cantidadNueva;
                        ctx.SaveChanges();

                        if (cantidadSolicitada != cantidadNueva)
                        {
                            resultadoArticulo += "<b>" + articuloSolicitado.cat_licitacion.descripcion.ToUpper() + " CANTIDAD ANTERIOR:" + cantidadSolicitada + " CANTIDAD NUEVA:" + articuloSolicitado.cantidad + " CATEGORIA:" + articuloSolicitado.cat_licitacion.tipo_cat.tipocategoria + "" + "</b>" + "<br />";
                        }
                        else
                        {
                            resultadoArticulo += articuloSolicitado.cat_licitacion.descripcion.ToUpper() + " CANTIDAD ANTERIOR:" + cantidadSolicitada + " CANTIDAD NUEVA:" + articuloSolicitado.cantidad + " CATEGORIA:" + articuloSolicitado.cat_licitacion.tipo_cat.tipocategoria + "" + "<br />";
                        }
                    }
                    txtResultado.Text += "------------FOLIO:" + folio + " ==========> " + "<br />" + resultadoArticulo + "<br />";
                }
            }
        }
        protected decimal cantidadRedondeada(decimal resultadoMult, int unidadMedida)
        {
            /*Si la unidad de medida del producto es KILO (Kilogramo) entonces se aplica el criterio => 3.433 sube a 3.500 || 3.423 baja a 3.400*/
            /*Si la unidad de medida del producto no es KILO (Kilogramo) entonces se aplica el criterio => 4.333 sube a 5 || 4.299 baja a 4*/
            // <> Kilo => FRASCO, LITRO, GARRAFA, PIEZA, PAQUETE, BULTO, BOLSA, ROLLO, BALON, CAJA (Hasta el momento - 13/10/14 02:26pm)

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

        protected void btnDisminuir_Click(object sender, EventArgs e)
        {
            aplicarDisminuciones();
        }
    }
}