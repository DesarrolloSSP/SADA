using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class Eliminar_Repetidas_FormaSegura : System.Web.UI.Page
    {
        //REALES, PERO PARA PROBAR EL FUNCIONAMIENTO
        //string[] folios = { "147/0010-D" };
        //string[] PeriodosDeConsumo = { "DEL 02 AL 08 DE JULIO" };
        string[] folios = { "025/0022-D", "038/0021-D", "088/0070-D", "089/0021-D", "028/0022-D", "058/0080-D", "075/0021-D", "072/0022-D", "073/0021-D", "068/0021-D", 
                              "099/0021-D", "069/0021-D", "070/0021-D", "086/0067-D", "039/0018-D", "061/0026-D", "147/0011-D", "025/0023-D", "038/0022-D", "088/0074-D", "089/0022-D", 
                              "028/0023-D", "058/0084-D", "075/0022-D", "072/0023-D", "073/0022-D", "068/0022-D", "099/0022-D", "069/0022-D", "070/0022-D", "086/0070-D", "147/0012-D", 
                              "025/0024-D", "038/0023-D", "088/0077-D", "089/0023-D", "028/0024-D", "058/0087-D", "075/0023-D", "072/0024-D", "073/0023-D", "068/0023-D", "099/0023-D", 
                              "069/0023-D", "070/0023-D", "086/0073-D", "039/0020-D", "147/0013-D", "025/0025-D", "038/0024-D", "088/0080-D", "089/0024-D", "028/0025-D", "058/0092-D", 
                              "075/0024-D", "072/0025-D", "073/0024-D", "068/0024-D", "099/0024-D", "069/0024-D", "070/0024-D", "086/0076-D", "039/0021-D", "147/0014-D", "025/0026-D", 
                              "038/0025-D", "088/0084-D", "089/0025-D", "028/0026-D", "058/0095-D", "058/0099-D", "075/0025-D", "072/0026-D", "073/0025-D", "068/0025-D", "069/0025-D", 
                              "070/0025-D", "086/0079-D", "061/0030-D", "147/0015-D", "025/0027-D", "038/0026-D", "088/0087-D", "089/0026-D", "028/0027-D", "058/0100-D", "075/0026-D", 
                              "072/0027-D", "073/0026-D", "068/0026-D", "069/0026-D", "070/0026-D", "086/0082-D", "147/0016-D", "025/0028-D", "038/0027-D", "088/0090-D", "089/0027-D", 
                              "028/0028-D", "058/0103-D", "075/0027-D", "072/0028-D", "073/0027-D", "068/0027-D", "069/0027-D", "086/0085-D", "061/0032-D" };
        string[] PeriodosDeConsumo = { "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", 
                                         "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", 
                                         "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 02 AL 08 DE JULIO", "DEL 09 AL 15 DE JULIO", 
                                         "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", 
                                         "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", 
                                         "DEL 09 AL 15 DE JULIO", "DEL 09 AL 15 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", 
                                         "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", 
                                         "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", "DEL 16 AL 22 DE JULIO", 
                                         "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", 
                                         "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", 
                                         "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 23 AL 29 DE JULIO", "DEL 30 DE JULIO AL 05 DE AGOSTO", 
                                         "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", 
                                         "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", 
                                         "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", 
                                         "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 30 DE JULIO AL 05 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", 
                                         "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", 
                                         "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", 
                                         "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 06 AL 12 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", 
                                         "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", 
                                         "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO", 
                                         "DEL 13 AL 19 DE AGOSTO", "DEL 13 AL 19 DE AGOSTO" };

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void borrarDuplicadas()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<solicitud_articulos> solicitudesABorrar = new List<solicitud_articulos>();
            //List<solicitud_articulos> solicitudesAModifFechas = new List<solicitud_articulos>();
            int totalSolicitudesAModificar = folios.Count();
            string folio = "";
            for (int i = 0; i < totalSolicitudesAModificar; i++)
            {
                folio = folios[i];
                List<solicitud_articulos> listadoSolicitudes = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio)).ToList();
                if (listadoSolicitudes.Count > 1)
                {
                    foreach (solicitud_articulos solicitud in listadoSolicitudes)
                    {
                        if (solicitud.solicitud_art_details == null || solicitud.solicitud_art_details.Count == 0)
                        {
                            solicitudesABorrar.Add(solicitud);
                        }
                        else
                        {
                            solicitud.periodo_consumo = PeriodosDeConsumo[i];
                            DateTime fechaInicio; DateTime fechaFin; DateTime fechaEntrega; DateTime fechaElaboracion; DateTime fechaGuardado;
                            obtenerFechas(PeriodosDeConsumo[i], out fechaInicio, out fechaFin, out fechaEntrega, out fechaElaboracion, out fechaGuardado);
                            solicitud.fechaInicioPeriodo = fechaInicio;
                            solicitud.fechaFinPeriodo = fechaFin;
                            solicitud.dia_surtir = fechaEntrega;
                            solicitud.fechaCreacion = fechaElaboracion;
                            solicitud.fechaGuardado = fechaGuardado;
                            ctx.SaveChanges();
                        }
                    }
                }
            }
            //Borrar las repetidas que no tienen artículos
            foreach (solicitud_articulos solicitudABorrar in solicitudesABorrar)
            {
                List<seguimientosolicitud> ListadoSegSol = ctx.seguimientosolicitud.Where(ss => ss.idsolicitud == solicitudABorrar.id).ToList();
                if (ListadoSegSol.Count>0)
                {
                    foreach (seguimientosolicitud segsol in ListadoSegSol)
                    {
                        ctx.seguimientosolicitud.Remove(segsol);
                        ctx.SaveChanges();
                    }
                }
                ctx.solicitud_articulos.Remove(solicitudABorrar);
                ctx.SaveChanges();
            }
        }

        protected void obtenerFechas(string fechaPeriodo, out DateTime fechaInicio, out DateTime fechaFin, out DateTime fechaEntrega, out DateTime fechaElaboracion, out DateTime fechaGuardado)
        {
            //"DEL 14 AL 20 DE MAYO"
            //"DEL 11 DE FEBRERO AL 15 DE MARZO"
            //"EL 11 DE FEBRERO DE 2014"
            string diaInicio;
            string diaFinal;
            string mesInicial;
            string mesFinal;
            string encabezado = fechaPeriodo.Substring(0, 3);
            int dia; int mes; int anio;
            if (encabezado.Equals("DEL"))
            {
                string conjuncion = fechaPeriodo.Substring(7, 2);
                if (conjuncion.Equals("AL"))
                {
                    diaInicio = fechaPeriodo.Substring(4, 2);
                    diaFinal = fechaPeriodo.Substring(10, 2);
                    mesInicial = fechaPeriodo.Substring(16);

                    dia = Convert.ToInt32(diaInicio);
                    mes = Convert.ToInt32(obtenerMes(mesInicial));
                    anio = 2015;

                    fechaInicio = new DateTime(anio, mes, dia);
                    fechaEntrega = new DateTime(anio, mes, dia);
                    fechaElaboracion = new DateTime(anio, mes, dia, 0, 0, 0);
                    fechaGuardado = new DateTime(anio, mes, dia, 0, 0, 0);

                    dia = Convert.ToInt32(diaFinal);

                    fechaFin = new DateTime(anio, mes, dia);

                }
                else //if (conjuncion.Equals("DE"))
                {
                    diaInicio = fechaPeriodo.Substring(4, 2);
                    int indexComparativa = fechaPeriodo.IndexOf("AL");
                    diaFinal = fechaPeriodo.Substring(indexComparativa + 3, 2);
                    mesInicial = fechaPeriodo.Substring(10, (indexComparativa - 1) - 10);
                    mesFinal = fechaPeriodo.Substring(indexComparativa + 9);

                    dia = Convert.ToInt32(diaInicio);
                    mes = Convert.ToInt32(obtenerMes(mesInicial));
                    anio = 2015;

                    fechaInicio = new DateTime(anio, mes, dia);
                    fechaEntrega = new DateTime(anio, mes, dia);
                    fechaElaboracion = new DateTime(anio, mes, dia, 0, 0, 0);
                    fechaGuardado = new DateTime(anio, mes, dia, 0, 0, 0);

                    dia = Convert.ToInt32(diaFinal);
                    mes = Convert.ToInt32(obtenerMes(mesFinal));

                    fechaFin = new DateTime(anio, mes, dia);

                }
            }
            else //if (encabezado.Equals("EL "))
            {
                diaInicio = fechaPeriodo.Substring(3, 2);
                mesInicial = fechaPeriodo.Substring(9);

                dia = Convert.ToInt32(diaInicio);
                mes = Convert.ToInt32(obtenerMes(mesInicial));
                anio = 2015;

                fechaInicio = new DateTime(anio, mes, dia);
                fechaEntrega = new DateTime(anio, mes, dia);
                fechaElaboracion = new DateTime(anio, mes, dia, 0, 0, 0);
                fechaGuardado = new DateTime(anio, mes, dia, 0, 0, 0);
                fechaFin = new DateTime(anio, mes, dia);
            }
        }
        private string obtenerMes(string mesString)
        {
            if (mesString.Equals("ENERO")) return "01";
            if (mesString.Equals("FEBRERO")) return "02";
            if (mesString.Equals("MARZO")) return "03";
            if (mesString.Equals("ABRIL")) return "04";
            if (mesString.Equals("MAYO")) return "05";
            if (mesString.Equals("JUNIO")) return "06";
            if (mesString.Equals("JULIO")) return "07";
            if (mesString.Equals("AGOSTO")) return "08";
            if (mesString.Equals("SEPTIEMBRE")) return "09";
            if (mesString.Equals("OCTUBRE")) return "10";
            if (mesString.Equals("NOVIEMBRE")) return "11";
            if (mesString.Equals("DICIEMBRE")) return "12";
            return "00";
        }

        protected void btnCorreccion_Click(object sender, EventArgs e)
        {
            borrarDuplicadas();
        }

    }
}