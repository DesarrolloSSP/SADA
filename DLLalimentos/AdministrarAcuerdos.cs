using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLLalimentos
{
    public class AdministrarAcuerdos
    {
        //AL MOMENTO DE CARGAR EL NUEVO ACUERDO, ES SUMAMENTE IMPORTANTE COLOCAR EL ID NUEVO.

        //UNA VEZ QUE QUEDE LA ACTUALIZACIÓN DEL SISTEMA, A PARTIR DE ESE MOMENTO QUEDARÍA EL NUEVO ACUERDO.
        public enum Acuerdos { ACUERDO_2014 = 1, ACUERDO_2015 = 2, ACUERDO_2016 = 3, ACUERDO_2017 = 4, ACUERDO_2018 = 5, ACUERDO_2019_PLATILLOS = 6, ACUERDO_2019 = 7, ACUERDO_2020 = 8, ACUERDO_2021 = 9, ACUERDO_2022 = 10, ACUERDO_2002i = 11}
        //public static int idAcuerdoActual = (int)Acuerdos.ACUERDO_2020;
        public static int GetIdAcuerdoActual()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idAcuerdo = ctx.cat_acuerdo.Where(a => a.activo == true).Select(a => a.id).FirstOrDefault();
            if (idAcuerdo == 0)
            {
                idAcuerdo = ctx.cat_acuerdo.OrderByDescending(a => a.fechaRegistro).Select(a => a.id).FirstOrDefault();
            }
            return idAcuerdo;
        }
    }
}
