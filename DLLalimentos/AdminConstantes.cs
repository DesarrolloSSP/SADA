using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLLalimentos
{
    public class AdminConstantes
    {
        public static string AGUA = "AGUA PURIFICADA";
        public static string TORTILLA = "TORTILLA DE MAÍZ";
        public enum TipoSolicitud { 
            Solicitud_Normal = 1, 
            Complemento_Incompleta = 2, 
            Complemento_Operativo = 3, 
            Complemento_Evento = 4, 
            Reposicion = 5, 
            Complemento = 19, 
            AGUA_TORTILLA = 20 
        }

        public enum TipoCategoria { 
            ID_ABARROTE = 1, 
            ID_CARNES = 2, 
            ID_DESECHABLES = 3, 
            ID_FRUTASYVERDURAS = 4, 
            PLATILLOS = 5, 
            ID_AGUA = 9, 
            ID_TORTILLA = 10 
        }        
    }
}
