using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class Correccion_Folios_130815 : System.Web.UI.Page
    {
        private int[] idDestinos = { 001, 001, 001, 001, 001, 001, 001, 001, 001, 001, 001, 001, 001, 001, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 004, 006, 006, 006, 006, 006, 006, 006, 008, 008, 008, 008, 008, 008, 008, 011, 011, 011, 011, 011, 011, 011, 016, 016, 016, 016, 016, 016, 016, 016, 016, 016, 016, 016, 016, 016, 019, 026, 026, 026, 026, 026, 026, 026, 026, 026, 026, 026, 026, 026, 026, 029, 029, 029, 029, 029, 029, 029, 029, 029, 029, 029, 029, 029, 029, 036, 036, 036, 036, 036, 036, 036, 036, 036, 036, 036, 036, 036, 036, 064, 064, 064, 064, 064, 064, 064, 064, 064, 064, 064, 064, 064, 064, 076, 076, 076, 076, 076, 076, 076, 076, 076, 076, 076, 076, 076, 076, 078, 078, 078, 078, 078, 078, 078, 078, 078, 078, 078, 078, 087, 087, 087, 087, 087, 087, 087, 087, 087, 087, 087, 087, 087, 087, 090, 090, 090, 090, 090, 090, 090, 090, 090, 090, 090, 090, 090, 090, 091, 091, 091, 091, 091, 091, 091, 091, 091, 091, 091, 091, 091, 091, 096, 096, 096, 096, 096, 096, 096, 101, 101, 101, 101, 101, 101, 101, 104, 104, 104, 104, 104, 104, 104, 161, 162, 163, 163, 181, 183, 183, 183, 183, 183, 183, 183, 183, 187, 187, 200, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 099, 069, 070, 086, 039, 061, 203, 197, 202, 198, 189, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 099, 069, 070, 086, 189, 060, 059, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 099, 069, 070, 086, 039, 189, 209, 209, 062, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 099, 069, 070, 086, 039, 197, 060, 209, 147, 025, 038, 088, 089, 028, 058, 058, 075, 072, 073, 068, 069, 070, 086, 061, 060, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 069, 070, 086, 147, 025, 038, 088, 089, 028, 058, 075, 072, 073, 068, 069, 086, 061, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 002, 003, 010, 012, 013, 079, 009, 018, 021, 023, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 023, 100, 085, 199, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 023, 100, 085, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 002, 003, 010, 012, 013, 079, 009, 018, 021, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 100, 085, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 023, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 023, 100, 085, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 023, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 100, 085, 002, 003, 007, 010, 012, 013, 079, 009, 018, 021, 100, 085, 192, 189, 060, 212, 182, 182 };
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void correccionFolios()
        {
            int idDestinoAnterior = 0;
            foreach (int idDestino in idDestinos)
            {
                if (idDestino != idDestinoAnterior)
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    List<solicitud_articulos> listaSolicitudesOrdenadas = ctx.solicitud_articulos.Where(s => s.delegacion == idDestino).OrderBy(s => s.id).ToList();
                    int consecutivo = 0;
                    foreach (solicitud_articulos solicitud in listaSolicitudesOrdenadas)
                    {
                        string folio = solicitud.folio;
                        string[] primerSegmentado = folio.Split('-'); //Para dividir el folio en primer lugar por la '-D', en caso de que no la tenga, no pasa nada
                        string[] segundoSegmentado = primerSegmentado[0].Split('/'); //Para dividir el folio restante entre el divisorio del idDestino/Consecutivo
                        int consecutivoActual = Convert.ToInt32(segundoSegmentado[1]);
                        if (consecutivoActual > consecutivo)
                            consecutivo = consecutivoActual;
                        else
                        {
                            if (folio.IndexOf("-D") < 0 && consecutivoActual < consecutivo)        //Si no es un fragmentado, y el consecutivo es menor al más alto, entonces es una solicitud cuyo folio está mal. Hay que sustituirlo
                            {
                                consecutivo++;
                                string inicioFolio = "";
                                if (idDestino < 10)
                                    inicioFolio = Convert.ToString("00" + idDestino);
                                else if (idDestino >= 10 && idDestino < 100)
                                    inicioFolio = Convert.ToString("0" + idDestino);
                                else if (idDestino >= 100)
                                    inicioFolio = Convert.ToString(idDestino);

                                string consecFolio = "";
                                if (consecutivo < 10)
                                {
                                    consecFolio = Convert.ToString("000" + consecutivo);
                                }
                                else if (consecutivo >= 10 & consecutivo < 100)
                                {
                                    consecFolio = Convert.ToString("00" + consecutivo);
                                }
                                else if (consecutivo >= 100 & consecutivo < 1000)
                                {
                                    consecFolio = Convert.ToString("0" + consecutivo);
                                }
                                else if (consecutivo >= 1000)
                                {
                                    consecFolio = Convert.ToString(consecutivo);
                                }

                                string nuevoFolio = inicioFolio + "/" + consecFolio;
                                solicitud.folio = nuevoFolio;
                                ctx.SaveChanges();
                                txtCorregidas.Text += "ID:" + idDestino + " - FOLIO:" + folio + " - NUEVO FOLIO:" + nuevoFolio + " | ";
                            }
                        }
                    }
                }
                idDestinoAnterior = idDestino;
            }

        }
        protected string solicitudCrearNuevoFolio(int idDestino)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<solicitud_articulos> listaSolicitudesOrdenadas = ctx.solicitud_articulos.Where(s => s.delegacion == idDestino).OrderBy(s => s.id).ToList();
            int consecutivo = 0;
            string nuevoFolio = "";
            foreach (solicitud_articulos solicitud in listaSolicitudesOrdenadas)
            {
                string folio = solicitud.folio;
                string[] primerSegmentado = folio.Split('-'); //Para dividir el folio en primer lugar por la '-D', en caso de que no la tenga, no pasa nada
                string[] segundoSegmentado = primerSegmentado[0].Split('/'); //Para dividir el folio restante entre el divisorio del idDestino/Consecutivo
                int consecutivoActual = Convert.ToInt32(segundoSegmentado[1]);
                if (consecutivoActual > consecutivo)
                    consecutivo = consecutivoActual;
                else
                {
                    if (folio.IndexOf("-D") >= 0)        //Si es un fragmentado,no hacer nada y continuar
                    {

                    }
                }
            }
            consecutivo++;
            string inicioFolio = "";
            if (idDestino < 10)
                inicioFolio = Convert.ToString("00" + idDestino);
            else if (idDestino >= 10 && idDestino < 100)
                inicioFolio = Convert.ToString("0" + idDestino);
            else if (idDestino >= 100)
                inicioFolio = Convert.ToString(idDestino);

            string consecFolio = "";
            if (consecutivo < 10)
            {
                consecFolio = Convert.ToString("000" + consecutivo);
            }
            else if (consecutivo >= 10 & consecutivo < 100)
            {
                consecFolio = Convert.ToString("00" + consecutivo);
            }
            else if (consecutivo >= 100 & consecutivo < 1000)
            {
                consecFolio = Convert.ToString("0" + consecutivo);
            }
            else if (consecutivo >= 1000)
            {
                consecFolio = Convert.ToString(consecutivo);
            }

            nuevoFolio = inicioFolio + "/" + consecFolio;
            return nuevoFolio;
        }

        protected void btnCoreccion_Click(object sender, EventArgs e)
        {
            correccionFolios();
        }
    }
}