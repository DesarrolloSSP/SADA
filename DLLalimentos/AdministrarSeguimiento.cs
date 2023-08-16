using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DLLalimentos
{
    ///<summary>
    ///Clase para controlar el seguimiento del sistema
    ///</summary>
    ///<remarks>
    ///Contiene métodos para el control del seguimiento de la solicitud y de los catálogos
    ///</remarks>
    public class AdministrarSeguimiento
    {
        ///<summary>
        ///Enumeración con los tipos de seguimiento a almacenar, la numeración corresponde a su equivalente en la BD
        ///</summary>
        public enum TipoSeguimiento
        {
            Clonación_de_Solicitud =11,
            Ciclo_de_Vida = 1, Exportado_A_PDF = 2, Edición_de_Solicitud = 3,
            Edición_Artículo_Solcitud = 4, Eliminación_Artículo_Solcitud = 5,
            Creación_Registro_Catálogo = 6, Edición_Registro_Catálogo = 7,
            Activación_Registro_Catálogo = 8, Desactivación_Registro_Catálogo = 9, Revisión_de_Solicitud = 10
        }
        public enum TipoCatalogo
        {
            Articulos,Proveedores,Medidas,Gramajes,Personas,Destinos
        }
        /// <summary>
        /// Método para guardar el registro de lo realizado en cuanto a la solicitud. En el caso de eliminaciones implementarlo justo antes del SaveChanges() para mejores resultados
        /// </summary>
        /// <param name="tipoSeg">Tipo de Seguimiento a guardar</param>
        /// <param name="solicitud">Solicitud base a la cual se le aplicará el seguimiento</param>
        /// <param name="nombreUsuario">Nombre del usuario que realiza la acción, preferentemente utilizar el Identity</param>
        /// <param name="itemARegistrarValAnterior">Objeto que almacena los últimos valores del objeto a la cual se le está haciendo seguimiento. Necesario en Modificaciones y Ediciones. En Ciclo de Vida puede quedarse Nulo</param>
        /// <returns>La mas reciente persona con el cargo determinado</returns>
        public bool regSeguimientoSolicitud(TipoSeguimiento tipoSeg, solicitud_articulos solicitud, string nombreUsuario, Object itemARegistrarValAnterior)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                seguimientosolicitud segSolicitud = new seguimientosolicitud();
                if (solicitud != null)
                {
                    segSolicitud.idsolicitud = solicitud.id;
                    segSolicitud.idstatus = (int)solicitud.status;
                    segSolicitud.statusfecha = solicitud.fechaCreacion ?? DateTime.Now;
                }
                else
                {
                    segSolicitud.idsolicitud = -1;
                    segSolicitud.idstatus = -1;
                    segSolicitud.statusfecha = DateTime.Now;
                }
                segSolicitud.UserName = nombreUsuario;
                segSolicitud.idTipoSeguimiento = (int)tipoSeg;
                segSolicitud.notas = obtenerNota(tipoSeg, solicitud, nombreUsuario, itemARegistrarValAnterior);
                segSolicitud.fechaRegistro = DateTime.Now;
                ctx.seguimientosolicitud.Add(segSolicitud);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Método para guardar el registro de lo realizado en cuanto a la solicitud. En el caso de eliminaciones implementarlo justo antes del SaveChanges() para mejores resultados
        /// </summary>
        /// <param name="tipoSeg">Tipo de Seguimiento a guardar</param>
        /// <param name="solicitud">Solicitud base a la cual se le aplicará el seguimiento</param>
        /// <param name="nombreUsuario">Nombre del usuario que realiza la acción, preferentemente utilizar el Identity</param>
        /// <param name="nota">Texto directo describiendo el suceso</param>
        /// <returns>La mas reciente persona con el cargo determinado</returns>
        public bool regSeguimientoSolicitud(TipoSeguimiento tipoSeg, solicitud_articulos solicitud, string nombreUsuario, string nota)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                seguimientosolicitud segSolicitud = new seguimientosolicitud();
                if (solicitud != null)
                {
                    segSolicitud.idsolicitud = solicitud.id;
                    segSolicitud.idstatus = (int)solicitud.status;
                    segSolicitud.statusfecha = solicitud.fechaCreacion ?? DateTime.Now;
                }
                else
                {
                    segSolicitud.idsolicitud = -1;
                    segSolicitud.idstatus = -1;
                    segSolicitud.statusfecha = DateTime.Now;
                }
                segSolicitud.UserName = nombreUsuario;
                segSolicitud.idTipoSeguimiento = (int)tipoSeg;
                segSolicitud.notas = nota;
                segSolicitud.fechaRegistro = DateTime.Now;
                ctx.seguimientosolicitud.Add(segSolicitud);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// Método para guardar el registro de lo realizado en cuanto a la solicitud. En el caso de eliminaciones implementarlo justo antes del SaveChanges() para mejores resultados
        /// </summary>
        /// <param name="tipoSeg">Tipo de Seguimiento a guardar</param>
        /// <param name="solicitud">Solicitud base a la cual se le aplicará el seguimiento</param>
        /// <param name="nombreUsuario">Nombre del usuario que realiza la acción, preferentemente utilizar el Identity</param>
        /// <param name="itemARegistrarValAnterior">Objeto que almacena los últimos valores del objeto a la cual se le está haciendo seguimiento. Necesario en Modificaciones y Ediciones. En Ciclo de Vida puede quedarse Nulo</param>
        /// <returns>La mas reciente persona con el cargo determinado</returns>
        public bool regSeguimientoCatalogos(TipoSeguimiento tipoSeg, TipoCatalogo tipoCat, string nombreUsuario, Object itemARegistrarValAnterior)
        {
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //seguimientosolicitud segSolicitud = new seguimientosolicitud();
                //segSolicitud.idsolicitud = -1;
                //segSolicitud.idstatus = -1;
                //segSolicitud.statusfecha = DateTime.Now;
                //segSolicitud.UserName = nombreUsuario;
                //segSolicitud.idTipoSeguimiento = (int)tipoSeg;
                //segSolicitud.notas = obtenerNota(tipoSeg, null, nombreUsuario, itemARegistrarValAnterior);
                //segSolicitud.fechaRegistro = DateTime.Now;
                //ctx.seguimientosolicitud.Add(segSolicitud);
                seguimientocatalogo segCatalogo = new seguimientocatalogo();
                segCatalogo.idTipoSeguimiento = (int)tipoSeg;
                segCatalogo.UserName = nombreUsuario;
                segCatalogo.catalogo = tipoCat.ToString();
                segCatalogo.notas = obtenerNota(tipoSeg, null, nombreUsuario, itemARegistrarValAnterior);
                segCatalogo.fechaRegistro = DateTime.Now;
                ctx.seguimientocatalogo.Add(segCatalogo);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        private string obtenerNota(TipoSeguimiento tipoSeg, solicitud_articulos solicitud, string nombreUsuario, Object itemARegistrarValAnterior)
        {
            string nota = "";
            switch (tipoSeg)
            {
                case TipoSeguimiento.Clonación_de_Solicitud:
                    if (solicitud != null)
                    {
                        if (itemARegistrarValAnterior is string)
                        {
                            nota = "Reutilización de solicitud con folio: '" + (string)itemARegistrarValAnterior + "' | Folio de solicitud nueva:" + solicitud.folio + " REUTILIZADA POR:" + nombreUsuario;
                        }
                    }
                    break;
                case TipoSeguimiento.Ciclo_de_Vida:
                    {
                        if (solicitud != null)
                        {
                            switch (solicitud.status)
                            {
                                case (int)AdministrarEstatus.Estatus.Borrador:
                                    {
                                        //nota = "Folio de solicitud creada: '" + solicitud.folio + "' CREADA POR:" + nombreUsuario;
                                        nota = "Solicitud creada por:" + nombreUsuario;
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Capturada:
                                    {
                                        //nota = "Folio de solicitud capturada: '" + solicitud.folio + "' CAPTURADA POR:" + nombreUsuario;
                                        nota = "Solicitud capturada por:" + nombreUsuario;
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.A_Corrección:
                                    {
                                        //nota = "Solicitud con folio: '" + solicitud.folio + "' mandada a corrección con las siguientes observaciones: " + solicitud.observacionesValidador + " POR: " + nombreUsuario;
                                        nota = "Solicitud mandada a corrección con las siguientes observaciones: '" + solicitud.observacionesValidador + "' por: " + nombreUsuario;
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Validada:
                                    {
                                        //nota = "Solicitud con folio: '" + solicitud.folio + "' VALIDADA POR: " + nombreUsuario;
                                        nota = "Solicitud validada por: " + nombreUsuario;
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Enviada_A_Provedor:
                                    {
                                        //nota = "Solicitud con folio: '" + solicitud.folio + "' ENVIADA POR: " + nombreUsuario;
                                        nota = "Solicitud enviada a proveedor por: " + nombreUsuario;
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.A_Modificación:
                                    {
                                        nota = nombreUsuario + " cambió el estatus a 'A Modificación'";
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Entregada_Incompleta:
                                    {
                                        nota = nombreUsuario + " cambió el estatus a 'Entregada Incompleta'";
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Entregada:
                                    {
                                        nota = nombreUsuario + " cambió el estatus a 'Entregada'";
                                        break;
                                    }
                                case (int)AdministrarEstatus.Estatus.Cancelada:
                                    {
                                        nota = "Solicitud con folio: '" + solicitud.folio + "' |  Motivo de cancelación:" + solicitud.observacionesValidador;
                                        break;
                                    }
                            }
                        }
                        break;
                    }
                case TipoSeguimiento.Exportado_A_PDF:
                    {
                        nota = "Solicitud exportada a 'PDF' por: " + nombreUsuario;
                        break;
                    }
                case TipoSeguimiento.Edición_de_Solicitud:
                    {
                        if (solicitud != null)
                        {
                            if (itemARegistrarValAnterior is solicitud_articulos)
                            {
                                solicitud_articulos solicitudAntigua = (solicitud_articulos)itemARegistrarValAnterior;
                                nota = notaCambiosSolicitud(solicitud, solicitudAntigua) + "  EDITADA POR: " + nombreUsuario;
                            }
                        }
                        break;
                    }
                case TipoSeguimiento.Edición_Artículo_Solcitud:
                    {
                        if (solicitud != null)
                        {
                            if (itemARegistrarValAnterior is solicitud_art_detail)
                            {
                                solicitud_art_detail articuloAntiguo = (solicitud_art_detail)itemARegistrarValAnterior;
                                solicitud_art_detail articuloNuevo = solicitud.solicitud_art_details.Where(a => a.id == articuloAntiguo.id).FirstOrDefault();
                                if (articuloNuevo != null)
                                {
                                    nota = notaCambiosArticuloSolicitud(articuloNuevo, articuloAntiguo) + " EDITADA POR: " + nombreUsuario;
                                }
                            }
                        }
                        break;
                    }
                case TipoSeguimiento.Eliminación_Artículo_Solcitud:
                    {
                        if (solicitud != null)
                        {
                            if (itemARegistrarValAnterior is solicitud_art_detail)
                            {
                                solicitud_art_detail articuloEliminado = (solicitud_art_detail)itemARegistrarValAnterior;
                                nota = notaEliminacionArtSol(solicitud.folio, articuloEliminado) + " EDITADA POR: " + nombreUsuario;
                            }
                        }
                        break;
                    }
                case TipoSeguimiento.Creación_Registro_Catálogo:
                    {
                        alimentacionEntities ctx = new alimentacionEntities();
                        if (itemARegistrarValAnterior is cat_proveedores)
                        {
                            cat_proveedores proveedorNuevo = (cat_proveedores)itemARegistrarValAnterior;
                            nota = nombreUsuario + " creó un nuevo proveedor con nombre: " + proveedorNuevo.nombre;
                        }
                        else if (itemARegistrarValAnterior is cat_licitacion)
                        {
                            cat_licitacion articuloNuevo = (cat_licitacion)itemARegistrarValAnterior;
                            nota = nombreUsuario + " creó un nuevo artículo: " + articuloNuevo.descripcion + " con categoría: " + ctx.cat_licitacion.Find(articuloNuevo.idarticulo).tipo_cat.tipocategoria;
                        }
                        else if (itemARegistrarValAnterior is delegaciones)
                        {
                            delegaciones delegacionNueva = (delegaciones)itemARegistrarValAnterior;
                            nota = nombreUsuario + " creó un nuevo destino: " + delegacionNueva.delegacion + " de tipo: " + ctx.delegaciones.Find(delegacionNueva.iddelegacion).tipo_delegacion.tipo;
                        }
                        //else if (itemARegistrarValAnterior is cat_gramaje)
                        //{
                        //    cat_gramaje gramajeNuevo = (cat_gramaje)itemARegistrarValAnterior;
                        //    nota = nombreUsuario + " creó un nuevo gramaje: " + gramajeNuevo.producto + " con valor: " + gramajeNuevo.gramajes;
                        //}
                        else if (itemARegistrarValAnterior is medida)
                        {
                            medida medidaNueva = (medida)itemARegistrarValAnterior;
                            nota = nombreUsuario + " creó una nueva medida: " + medidaNueva.unidad_medida;
                        }
                        else if (itemARegistrarValAnterior is cat_personas)
                        {
                            cat_personas personaNueva = (cat_personas)itemARegistrarValAnterior;
                            nota = nombreUsuario + " registró una nueva persona con nombre: " + personaNueva.NombrePersona + " con perfil: " + personaNueva.CargoPersona;
                        }
                        break;
                    }
                case TipoSeguimiento.Edición_Registro_Catálogo:
                    {
                        if (itemARegistrarValAnterior is string)
                        {
                            string datosCambio = (string)itemARegistrarValAnterior;
                            nota = nombreUsuario + " realizó los siguientes cambios: " + datosCambio;
                        }
                        break;
                    }
                case TipoSeguimiento.Activación_Registro_Catálogo:
                    {
                        break;
                    }
                case TipoSeguimiento.Desactivación_Registro_Catálogo:
                    {
                        break;
                    }
                case TipoSeguimiento.Revisión_de_Solicitud:
                    {
                        if (solicitud != null)
                        {
                            if (itemARegistrarValAnterior is solicitud_articulos)
                            {
                                solicitud_articulos solicitudAntigua = (solicitud_articulos)itemARegistrarValAnterior;
                                nota = notaCambiosSolicitud(solicitud, solicitudAntigua) + "  REVISADA POR: " + nombreUsuario;
                            }
                        }
                        break;
                    }
                default:
                    {
                        nota = "-SIN DATOS-";
                        break;
                    }
            }
            return nota;
        }
        private string notaCambiosSolicitud(solicitud_articulos solNueva, solicitud_articulos solAnterior)
        {
            string nota = "";
            string valorAnterior = "";
            string valorActual = "";
            alimentacionEntities ctx = new alimentacionEntities();
            if (solAnterior.folio != solNueva.folio) { nota += "Folio Anterior:" + solAnterior.folio + "Folio Actual:" + solNueva.folio + Environment.NewLine; }
            if (solAnterior.observaciones != solNueva.observaciones) { nota += "Observaciones Anterior:" + solAnterior.observaciones + "Observaciones Actual:" + solNueva.observaciones + Environment.NewLine; }
            if (solAnterior.tipo_pedido != solNueva.tipo_pedido)
            {
                valorAnterior = ctx.tipo_pedido.Find(solAnterior.tipo_pedido) != null ? ctx.tipo_pedido.Find(solAnterior.tipo_pedido).pedido : " - ";
                valorActual = ctx.tipo_pedido.Find(solNueva.tipo_pedido) != null ? ctx.tipo_pedido.Find(solNueva.tipo_pedido).pedido : " - ";
                nota += "Tipo de Pedido Anterior:" + valorAnterior + "Tipo de Pedido Actual:" + valorActual + Environment.NewLine;
            }
            if (solAnterior.periodo_consumo != solNueva.periodo_consumo) { nota += "Periodo de Consumo Anterior:" + solAnterior.periodo_consumo + "Periodo de Consumo Actual:" + solNueva.periodo_consumo + Environment.NewLine; }
            if (solAnterior.dia_surtir != solNueva.dia_surtir) { nota += "Día a Surtir Anterior:" + solAnterior.dia_surtir + "Día a Surtir Actual:" + solNueva.dia_surtir + Environment.NewLine; }
            if (solAnterior.domicilio_surtir != solNueva.domicilio_surtir) { nota += "Domicilio a Surtir Anterior:" + solAnterior.domicilio_surtir + "Domicilio a Surtir Actual:" + solNueva.domicilio_surtir + Environment.NewLine; }

            if (solAnterior.no_elementos != solNueva.no_elementos) { nota += "Número de Elementos Anterior:" + solAnterior.no_elementos + "Número de Elementos Actual:" + solNueva.no_elementos + Environment.NewLine; }
            if (solAnterior.elementos_comp != solNueva.elementos_comp) { nota += "Número de Elementos Complementarios Anterior:" + solAnterior.elementos_comp + "Número de Elementos Complementarios Actual:" + solNueva.elementos_comp + Environment.NewLine; }

            if (solAnterior.solicita != solNueva.solicita) { nota += "Solicitante Anterior:" + solAnterior.solicita + "Solicitante Actual:" + solNueva.solicita + Environment.NewLine; }
            if (solAnterior.reviso != solNueva.reviso) { nota += "Revisor Anterior:" + solAnterior.reviso + "Revisor Actual:" + solNueva.reviso + Environment.NewLine; }
            if (solAnterior.autorizo != solNueva.autorizo) { nota += "Autorizante Anterior:" + solAnterior.autorizo + "Autorizante Actual:" + solNueva.autorizo + Environment.NewLine; }
            if (solAnterior.lugar != solNueva.lugar) { nota += "Lugar de Entrega Anterior:" + solAnterior.lugar + "Lugar de Entrega Actual:" + solNueva.lugar + Environment.NewLine; }
            if (solAnterior.folioRequisicion != solNueva.folioRequisicion) { nota += "Folio Requisición Anterior:" + solAnterior.folioRequisicion + "Folio Requisición Actual:" + solNueva.folioRequisicion + Environment.NewLine; }
            if (solAnterior.idSolicitudPadre != solNueva.idSolicitudPadre)
            {
                valorAnterior = ctx.solicitud_articulos.Find(solAnterior.idSolicitudPadre) != null ? ctx.solicitud_articulos.Find(solAnterior.idSolicitudPadre).folioRequisicion : " - ";
                valorActual = ctx.solicitud_articulos.Find(solNueva.idSolicitudPadre) != null ? ctx.solicitud_articulos.Find(solNueva.idSolicitudPadre).folioRequisicion : " - ";
                nota += "Folio Solicitud Complemento Anterior:" + valorAnterior + "Folio Solicitud Complemento Actual:" + valorActual + Environment.NewLine;
            }
            if (solAnterior.fechaInicioPeriodo != solNueva.fechaInicioPeriodo) { nota += "Fecha Inicio Periodo Consumo Anterior:" + solAnterior.fechaInicioPeriodo + "Fecha Inicio Periodo Consumo Actual:" + solNueva.fechaInicioPeriodo + Environment.NewLine; }
            if (solAnterior.fechaFinPeriodo != solNueva.fechaFinPeriodo) { nota += "Fecha Final Periodo Consumo Anterior:" + solAnterior.fechaFinPeriodo + "Fecha Final Periodo Consumo Actual:" + solNueva.fechaFinPeriodo + Environment.NewLine; }

            return nota;

        }
        private string notaCambiosArticuloSolicitud(solicitud_art_detail articuloNuevo, solicitud_art_detail articuloAnterior)
        {
            string nota = "";

            if (articuloNuevo.uv != articuloAnterior.uv) { nota += "Veces a Utilizar Anterior:" + articuloAnterior.uv + " Veces a Utilizar Actual:" + articuloNuevo.uv + Environment.NewLine; }
            if (articuloNuevo.cantidad != articuloAnterior.cantidad) { nota += "Cantidad Solicitada Anterior:" + articuloAnterior.cantidad + " Cantidad Solicitada Actual:" + articuloNuevo.cantidad + Environment.NewLine; }
            if (articuloNuevo.observacion != articuloAnterior.observacion) { nota += "Observación Anterior:" + articuloAnterior.observacion + " Observación Actual:" + articuloNuevo.observacion + Environment.NewLine; }

            return nota;
        }
        private string notaEliminacionArtSol(string folioSolicitud, solicitud_art_detail articuloEliminado)
        {
            string nota = "Eliminación de registro de producto de la solicitud con folio: " + folioSolicitud + " | Datos del producto:" + Environment.NewLine;

            nota += "Producto:" + articuloEliminado.cat_licitacion.descripcion + Environment.NewLine;
            //nota += "Gramaje:" + articuloEliminado.cat_gramaje.gramajes + Environment.NewLine;
            nota += "Veces a Utilizar:" + articuloEliminado.uv + Environment.NewLine;
            nota += "Cantidad Solicitada:" + articuloEliminado.cantidad + Environment.NewLine;
            nota += "Observaciones:" + articuloEliminado.observacion + Environment.NewLine;
            nota += "Unidad de Medida:" + articuloEliminado.cat_licitacion.medida.unidad_medida + Environment.NewLine;

            return nota;
        }
        //DEMASIADO PODER...LÁSTIMA MARGARITO :(
        //static class ObjectComparator
        //{
        //    public static bool CompareProperties(T newObject, T oldObject)
        //    {
        //        if (object.Equals(newObject, oldObject))
        //        {
        //            return true;
        //        }
        //        if (newObject.GetType().GetProperties().Length != oldObject.GetType().GetProperties().Length)
        //        {
        //            return false;
        //        }
        //        else
        //        {
        //            var oldProperties = oldObject.GetType().GetProperties();
        //            foreach (PropertyInfo newProperty in newObject.GetType().GetProperties())
        //            {
        //                try
        //                {
        //                    PropertyInfo oldProperty = oldProperties.Single(pi => pi.Name == newProperty.Name);
        //                    if (!object.Equals(newProperty.GetValue(newObject, null), oldProperty.GetValue(oldObject, null)))
        //                    {
        //                        return false;
        //                    }
        //                }
        //                catch
        //                {
        //                    return false;
        //                }
        //            }
        //            return true;
        //        }
        //    }
        //}
    }
}
