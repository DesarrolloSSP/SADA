using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * Clase creada para administrar la relación Delegación-Persona con el fin de optimizar el manejo del código debido a que los métodos se usan en varios lugares...y es terrible hacer cambios :'(
 * NOTA: Está 'documentado' porque la verdad me perdía constantemente en la navegación de la tabla y qué rayos hacía cada método...no fue por fresón
 * By: Kakaroto
 */
namespace DLLalimentos
{
    public class AdministrarPersonas
    {
        public static string CargoEnlace = "Enlace Administrativo";
        public static string CargoCapturista = "Capturista de Solicitudes";
        public static string CargoCapturistaDGPRS = "Capturista de Solicitudes - DGPRS";
        public static string CargoValidador = "Revisión de Alimentos";
        public static string CargoEncargadoVivieres = "Encargado del Almacén de Víveres";
        public static string CargoJefe = "Jefe de la Oficina de Servicios de Alimentación";
        public static string CargoAdministrador = "Administradores";
        public static string CargoValidadorAbast = "Revisión de Abastecimientos";
        public static string CargoAdmonAbast = "Administrador Abastecimientos";
        public static string CargoRevisionAlmacen = "Revisión de Almacén";
        public static string CargoCapturistaFuerzaCivil = "Capturista de Solicitudes - FUERZA CIVIL";
        public static string CargoObservador = "Observador";
        public static string CargoCapturistaTransito = "Capturista de Solicitudes - TRANSITO";
        public static string CargoCapturistaCENDI = "Capturista de Solicitudes - CENDI";
        public static string CargoCapturistaCEIS = "Capturista de Solicitudes - C.E.I.S."; //Centro de Estudios e Investigación en Seguridad (a.k.a La Academia de Policía de El Lencero)
        public static string CargoCapturistaSubLog = "Capturista de Solicitudes - SUB. LOGISTICA";
        public static string CargoCapturistaCIEPA = "Capturista de Solicitudes - CIEPA";
        public static string CargoAdministradorAR = "Revisión de Abastecimiento - AR"; 
        public enum TipoRelacion
        {
            CAPTURISTA = 1, 
            SOLICITA_FIRMA = 2, 
            VALIDA_FIRMA = 3, 
            AUTORIZA_FIRMA = 4, 
            VoBo_FIRMA = 5, 
            REVISION_ALIMENTOS = 6, 
            REVISION_ABASTECIMIENTOS = 7
        }
        /// <summary>
        /// Método para obtener el más reciente registro de la persona con un cargo determinado en una delegación
        /// </summary>
        /// <param name="idDelegacion">ID de la delegación donde se buscará</param>
        /// <param name="cargo">Filtro a buscar en la relación, cargo de la persona ('Enlace Administrativo','Capturista', etc.)</param>
        /// <returns>La mas reciente persona con el cargo determinado</returns>
        public cat_personas getRecientePersonaXCargoEnUnaDeleg(int idDelegacion, string cargo, TipoRelacion tipoRel)
        {
            
            //alimentacionEntities ctx = new alimentacionEntities();
            //delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
            //cat_personas persona = null;
            //List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
            //IOrderedEnumerable<delegaciones_personas> listaPersonas = (listaRelacionDelPers.Where(rdp => rdp.cat_personas.CargoPersona == cargo).OrderByDescending(lrdp => lrdp.fechaRegistro));
            //if (listaPersonas.ToList().Count != 0)
            //    persona = listaPersonas.FirstOrDefault().cat_personas;
            //return persona;

            if (cargo == AdministrarPersonas.CargoAdministrador)
            {
                delegaciones_personas relDelegPersJefe = getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoJefe, tipoRel);
                delegaciones_personas relDelegPersValidador = getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoValidador, tipoRel);
                if (relDelegPersJefe != null && relDelegPersValidador != null)
                {
                    if (relDelegPersJefe.activa && relDelegPersValidador.activa)
                    {
                        if (relDelegPersJefe.fechaRegistro > relDelegPersValidador.fechaRegistro)
                            return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoJefe, tipoRel).cat_personas;
                        else
                            return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoValidador, tipoRel).cat_personas;
                    }
                    else
                    {
                        if (relDelegPersJefe.activa)
                            return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoJefe, tipoRel).cat_personas;
                        else
                            if (relDelegPersValidador.activa)
                                return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoValidador, tipoRel).cat_personas;
                            else
                                return null;
                    }
                }
                else
                {
                    if (relDelegPersJefe != null)
                        return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoJefe, tipoRel).cat_personas;
                    else
                        if (relDelegPersValidador != null)
                            return getRecienteRelacionDelgPersPorCargo(idDelegacion, AdministrarPersonas.CargoValidador, tipoRel).cat_personas;
                        else
                            return null;
                }
            }
            else
            {
                delegaciones_personas relDelegPers = getRecienteRelacionDelgPersPorCargo(idDelegacion, cargo, tipoRel);
                if (relDelegPers != null && relDelegPers.activa)
                    return getRecienteRelacionDelgPersPorCargo(idDelegacion, cargo, tipoRel).cat_personas;
                else
                    return null;
            }
        }
        public cat_personas getRecientePersonaXTipoRelacionEnUnaDeleg(int idDelegacion, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
            cat_personas persona = null;

            List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
            int idTipoRel = (int)tipoRel;
            IOrderedEnumerable<delegaciones_personas> listaPersonas = (listaRelacionDelPers.Where(rdp => rdp.idTipoRelacion == idTipoRel && rdp.activa).OrderByDescending(lrdp => lrdp.fechaRegistro));
            if (listaPersonas != null && listaPersonas.ToList().Count != 0)
                persona = listaPersonas.FirstOrDefault().cat_personas;
            return persona;
        }
        private delegaciones_personas getRecienteRelacionDelgPersPorCargo(int idDelegacion, string cargo, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
            List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
            int idTipoRelacion = (int)tipoRel;
            var listaOrdenada = listaRelacionDelPers.Where(dp => dp.cat_personas.CargoPersona == cargo && dp.idTipoRelacion == idTipoRelacion).OrderByDescending(dp => dp.fechaRegistro);
            return listaOrdenada.FirstOrDefault();
        }
        private delegaciones_personas getRecienteRelacionDelgPersPorTipo(int idDelegacion, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
            List<delegaciones_personas> listaRelacionDelPers = delegacion.delegaciones_personas.ToList();
            int idTipoRelacion = (int)tipoRel;
            var listaOrdenada = listaRelacionDelPers.Where(dp => dp.idTipoRelacion == idTipoRelacion).OrderByDescending(dp => dp.fechaRegistro);
            return listaOrdenada.FirstOrDefault();
        }
        /// <summary>
        /// Método para obtener la lista de delegaciones que pertenecen a una persona
        /// </summary>
        /// <param name="idPersona">ID de la persona a buscar</param>
        /// <returns>La lista de las delegaciones de la persona</returns>
        public List<delegaciones> getListaDelegsActivasXPersona(int idPersona)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            cat_personas persona = ctx.cat_personas.Where(p => p.idpersona == idPersona).FirstOrDefault();
            List<delegaciones> listaDelegaciones = persona.delegaciones_personas.Where(dp => dp.activa).Select(d => d.delegaciones).ToList();
            return listaDelegaciones;
        }
        /// <summary>
        /// Método para obtener la lista de delegaciones que aún no han sido asignadas según el cargo a buscar
        /// </summary>
        /// <param name="cargo">Filtro a buscar en la relación, cargo de la persona ('Enlace Administrativo','Capturista', etc.)</param>
        /// <returns>La lista de las delegaciones no asignadas</returns>
        public List<delegaciones> getListaDelegsSinAsigXcargo(string cargo)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<delegaciones> listaDelegsVacias = new List<delegaciones>();
            if (cargo == AdministrarPersonas.CargoAdministrador)
            {
                listaDelegsVacias = ctx.delegaciones.Except(ctx.delegaciones_personas.Where(dp => dp.cat_personas.CargoPersona == AdministrarPersonas.CargoJefe || dp.cat_personas.CargoPersona == AdministrarPersonas.CargoValidador && dp.activa).Select(dp => dp.delegaciones)).ToList();
            }
            else
            {
                listaDelegsVacias = ctx.delegaciones.Except(ctx.delegaciones_personas.Where(dp => dp.cat_personas.CargoPersona == cargo && dp.activa).Select(dp => dp.delegaciones)).ToList();
            }
            // ctx.delegaciones.Except(ctx.delegaciones_personas.Where(dp => dp.cat_personas.CargoPersona == cargo && dp.activa).Select(dp => dp.delegaciones)).ToList();
            return listaDelegsVacias;
        }
        /// <summary>
        /// Método para crear una nueva relación entre una delegación y una persona
        /// </summary>
        /// <param name="idDelegacion">ID de la delegación a guardar</param>
        /// <param name="idPersona">El ID de la persona a guardar</param>
        /// <returns>El ID de la relación creada. 0 si la persona a ingresar ya existe</returns>
        public int guardarRelacionDelegPersona(int idDelegacion, int idPersona, string cargo, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int id = 0;
            try
            {
                desactivaTodasRelDelgPersonaXTipo(idDelegacion, tipoRel);
                delegaciones_personas relDelPers = new delegaciones_personas();
                relDelPers.delegaciones = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
                relDelPers.cat_personas = ctx.cat_personas.Where(p => p.idpersona == idPersona).FirstOrDefault();
                relDelPers.activa = true;
                relDelPers.fechaRegistro = DateTime.Now;
                relDelPers.idTipoRelacion = (int)tipoRel;
                ctx.delegaciones_personas.Add(relDelPers);
                ctx.SaveChanges();
                return relDelPers.id;
            }
            catch (Exception exe)
            {
                return id;
            }
        }
        /// //ANTERIOR
        //public int guardarRelacionDelegPersona(int idDelegacion, int idPersona, string cargo, TipoRelacion tipoRel)
        //{
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    delegaciones_personas UltRelDelegPers = getRecienteRelacionDelgPersPorCargo(idDelegacion, cargo, tipoRel);
        //    if (UltRelDelegPers == null || UltRelDelegPers.cat_personas.idpersona != idPersona)
        //    {
        //        desactivarUltimaRelDelegPersona(idDelegacion, cargo, tipoRel);
        //        delegaciones_personas relDelPers = new delegaciones_personas();
        //        relDelPers.delegaciones = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
        //        relDelPers.cat_personas = ctx.cat_personas.Where(p => p.idpersona == idPersona).FirstOrDefault();
        //        relDelPers.activa = true;
        //        relDelPers.fechaRegistro = DateTime.Now;
        //        relDelPers.idTipoRelacion = (int)tipoRel;
        //        ctx.delegaciones_personas.Add(relDelPers);
        //        ctx.SaveChanges();
        //        return relDelPers.id;
        //    }
        //    else if (!UltRelDelegPers.activa) // Si la última relación estaba desactivada, se crea otra igual, que aunque sea igual, tiene otra fecha
        //    {
        //        delegaciones_personas relDelPers = new delegaciones_personas();
        //        relDelPers.delegaciones = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
        //        relDelPers.cat_personas = ctx.cat_personas.Where(p => p.idpersona == idPersona).FirstOrDefault();
        //        relDelPers.activa = true;
        //        relDelPers.idTipoRelacion = (int)tipoRel;
        //        relDelPers.fechaRegistro = DateTime.Now;
        //        ctx.delegaciones_personas.Add(relDelPers);
        //        ctx.SaveChanges();
        //        return relDelPers.id;
        //    }
        //    else
        //        return UltRelDelegPers.id;
        //}

        public void desactivarUltimaRelDelegPersona(int idDelegacion, int idPersona)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            delegaciones delegacion = ctx.delegaciones.Where(d => d.iddelegacion == idDelegacion).FirstOrDefault();
            cat_personas persona = ctx.cat_personas.Where(p => p.idpersona == idPersona).FirstOrDefault();
            var listaOrdenadaDP = ctx.delegaciones_personas.Where(dp => dp.iddelegacion == idDelegacion && dp.idpersona == idPersona).OrderByDescending(dp => dp.fechaRegistro);
            if (listaOrdenadaDP.FirstOrDefault() != null)
            {
                listaOrdenadaDP.FirstOrDefault().activa = false;
                ctx.SaveChanges();
            }
        }
        public void setDelegsRestantesAPersona(int idPersona, string cargo, TipoRelacion tipoRel)
        {
            List<delegaciones> listaDelegsVacias = getListaDelegsSinAsigXcargo(cargo);
            foreach (delegaciones deleg in listaDelegsVacias)
                guardarRelacionDelegPersona(deleg.iddelegacion, idPersona, cargo, tipoRel);
        }
        public void desactivarTodasDelegsAPersona(int idPersona)
        {
            List<delegaciones> listaDelegsPorPersona = getListaDelegsActivasXPersona(idPersona);
            foreach (delegaciones deleg in listaDelegsPorPersona)
            {
                desactivarUltimaRelDelegPersona(deleg.iddelegacion, idPersona);
            }
        }
        /// <summary>
        /// Método para desactivar la relación mas reciente entre una delegación y una persona
        /// </summary>
        /// <param name="idDelegacion">ID de la delegación a buscar</param>
        /// <param name="cargo">Filtro a buscar en la relación, cargo de la persona ('Enlace Administrativo','Capturista', etc.)</param>
        public void desactivarUltimaRelDelegPersona(int idDelegacion, string cargo, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            if (getRecienteRelacionDelgPersPorCargo(idDelegacion, cargo, tipoRel) != null)
            {
                int idRel = getRecienteRelacionDelgPersPorCargo(idDelegacion, cargo, tipoRel).id;
                var relDP = ctx.delegaciones_personas.Where(dp => dp.id == idRel).FirstOrDefault();
                relDP.activa = false;
                ctx.SaveChanges();
            }
        }
        public void desactivarUltimaRelDelegPersonaXTipo(int idDelegacion, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            if (getRecienteRelacionDelgPersPorTipo(idDelegacion, tipoRel) != null)
            {
                int idRel = getRecienteRelacionDelgPersPorTipo(idDelegacion, tipoRel).id;
                var relDP = ctx.delegaciones_personas.Where(dp => dp.id == idRel).FirstOrDefault();
                relDP.activa = false;
                ctx.SaveChanges();
            }
        }

        public void desactivaTodasRelDelgPersonaXTipo(int idDestino, TipoRelacion tipoRel)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idTipoRelacion = Convert.ToInt32(tipoRel);
            var listaRelacionesOrdenada = ctx.delegaciones_personas.Where(dp => dp.iddelegacion == idDestino && dp.idTipoRelacion == idTipoRelacion).ToList();
            if (listaRelacionesOrdenada != null)
            {
                foreach (delegaciones_personas relDP in listaRelacionesOrdenada)
                {
                    ctx.delegaciones_personas.Remove(relDP);
                }
            }
            ctx.SaveChanges();
        }
        public bool estaActivaRelPerDeleg(int idPersona, int idDelegacion)
        {
            List<delegaciones> listaDelegs = getListaDelegsActivasXPersona(idPersona);
            delegaciones delegacion = listaDelegs.Find(d => d.iddelegacion == idDelegacion);
            if (delegacion != null)
                return true;
            else
                return false;
        }
        public bool estaEnGuardia(DateTime fechaDeLaGuardia, int idPersona)
        {

            return false;
            //alimentacionEntities ctx = new alimentacionEntities();
            //guardias guardia = ctx.guardias.Where(g => g.fechaGuardia == fechaDeLaGuardia.Date && g.idPersona == idPersona).FirstOrDefault();
            //if (guardia != null)
            //{
            //    if ((bool)guardia.considerarHoras)
            //    {
            //        if (guardia.horaInicial != null && (guardia.horaInicial.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) <= 0))
            //        {
            //            if (guardia.horaFinal != null)
            //            {
            //                if (guardia.horaFinal.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) >= 0)
            //                {
            //                    return true;
            //                }
            //                else
            //                {
            //                    return false;
            //                }
            //            }
            //            else
            //            {
            //                return true;
            //            }
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            //else
            //{
            //    return false;
            //}

            //alimentacionEntities ctx = new alimentacionEntities();
            //guardias guardia = ctx.guardias.Where(g => g.fechaGuardia == fechaDeLaGuardia.Date && g.idPersona == idPersona).FirstOrDefault();
            //if (guardia != null)
            //{
            //    if (guardia.horaInicial != null && (guardia.horaInicial.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) <= 0))
            //    {
            //        if (guardia.horaFinal != null)
            //        {
            //            if (guardia.horaFinal.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) >= 0)
            //            {
            //                return true;
            //            }
            //            else
            //            {
            //                return false;
            //            }
            //        }
            //        else
            //        {
            //            return true;
            //        }
            //    }
            //    else
            //    {
            //        if (guardia.horaFinal != null && (guardia.horaFinal.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) >= 0))
            //        {
            //            return true;
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //}
            //else
            //{
            //    return false;
            //}
        }
        public string getTextoGuardia(DateTime fechaDeLaGuardia, int idPersona)
        {
            return "";
            //alimentacionEntities ctx = new alimentacionEntities();
            //guardias guardia = ctx.guardias.Where(g => g.fechaGuardia == fechaDeLaGuardia.Date && g.idPersona == idPersona).FirstOrDefault();
            //if (guardia != null)
            //{
            //    if ((bool)guardia.considerarHoras)
            //    {
            //        if (guardia.horaInicial != null && (guardia.horaInicial.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) <= 0))
            //        {
            //            if (guardia.horaFinal != null)
            //            {
            //                if (guardia.horaFinal.Value.CompareTo(fechaDeLaGuardia.TimeOfDay) >= 0)
            //                {
            //                    return "Guardia - Empezó a las " + guardia.horaInicial.ToString() + " Hrs. Finalizará a las " + guardia.horaFinal.ToString() +" Hrs.";
            //                }
            //                else
            //                {
            //                    return "Guardia - Finalizó a las " + guardia.horaFinal.ToString() + " Hrs.";
            //                }
            //            }
            //            else
            //            {
            //                return "Guardia - Empezó a las " + guardia.horaInicial.ToString() + " Hrs. Finalizará a las 00:00 Hrs.";
            //            }
            //        }
            //        else
            //        {
            //            return "Guardia - Empezará a las " + guardia.horaInicial.ToString() + " Hrs.";
            //        }
            //    }
            //    else
            //    {
            //        return "Guardia todo el día";
            //    }
            //}
            //else
            //{
            //    return "";
            //}
        }
    }
}
