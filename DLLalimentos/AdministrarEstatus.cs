using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Colores de Referencia: http://msdn.microsoft.com/es-es/library/aa358802(vs.85).aspx

namespace DLLalimentos
{
    ///<summary>
    ///Clase para controlar los estatus de la solicitud y sus respectivos comportamientos
    ///</summary>
    ///<remarks>
    ///Contiene métodos para reaccionar ante un determinado estatus
    ///</remarks>
    public class AdministrarEstatus
    {
        ///<summary>
        ///Enumeración con los tipos de estatus de la solicitud, la numeración corresponde a su equivalente en la BD
        ///</summary>
        public enum Estatus
        {
            Borrador = 1, 
            Capturada = 2, 
            A_Corrección = 3, 
            Validada = 4,
            Enviada_A_Provedor = 5, 
            A_Modificación = 6, 
            Entregada_Incompleta = 7, 
            Entregada = 8, 
            Cancelada = 9, 
            En_Abastecimientos = 10, 
            Modificada = 11, 
            Revisada = 12,
            En_Almacen = 13, 
            Revisada_Por_Almacen = 14,
            Entrega_Parcial = 15,
            VoBo = 16
        }
        public void getColorDeEstatus(int idStatus, out int rojo, out int verde, out int azul)
        {
            switch (idStatus)
            {
                case 1:         //BORRADOR              //"Black"

                    rojo = 0; verde = 0; azul = 0;
                    break;
                case 2:         //CAPTURADA             //"DarkCyan"

                    rojo = 0; verde = 139; azul = 139;
                    break;
                case 3:         //A CORRECCIÓN          //-Parecido al naranja oscuro-

                    rojo = 204; verde = 113; azul = 0;
                    break;
                case 4:         //VALIDADA              //"DodgerBlue"

                    rojo = 30; verde = 144; azul = 255;
                    break;
                case 5:         //ENVIADA A PROVEEDOR   //"MediumSlateBlue"

                    rojo = 123; verde = 104; azul = 238;
                    break;
                case 6:         //A MODIFICACIÓN        //-Parecido al naranja oscuro-

                    rojo = 204; verde = 113; azul = 0;
                    break;
                case 7:         //ENTREGADA INCOMPLETA  //-Parecido al Salmón, pero con tono oscuro-

                    rojo = 199; verde = 71; azul = 71;
                    break;
                case 8:         //ENTREGADA             //"ForestGreen"

                    rojo = 34; verde = 139; azul = 34;
                    break;
                case 9:         //CANCELADA             //"ROJO mediano"

                    rojo = 196; verde = 0; azul = 0;
                    break;
                case 10:         //EN ABASTECIMIENTOS   //"Azul Marino fuerte"

                    rojo = 41; verde = 78; azul = 111;
                    break;
                case 11:         //MODIFICADA           //"Verde Oliva"

                    rojo = 143; verde = 163; azul = 80;
                    break;
                case 12:         //REVISADA             //"Azul Marino"

                    rojo = 0; verde = 90; azul = 181;
                    break;
                case 13:         //EN ALMACEN             //"Púrpura"

                    rojo = 60; verde = 22; azul = 158;
                    break;
                case 14:         //REVISADA POR ALMACEN   //Guinda"

                    rojo = 160; verde = 17; azul = 208;
                    break;
                //case 15:         //ENTREGA PARCIAL   //Gris oscuro

                //    rojo = 86; verde = 86; azul = 86;
                //    break;
                case 16:
                    //Vo.Bo.                            //Azul ultramar
                    rojo = 4; verde = 44; azul = 90;
                    break;
                default:                                //-Por default, el gris-

                    rojo = 128; verde = 128; azul = 128;
                    break;
            }
        }
        #region Antes de la integración de Abastecimientos
        //public List<status> ListaEstatusSiguientes(int idStatus, string CargoPersona)
        //{
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    List<status> listaEstSiguientes = new List<status>();
        //    switch (idStatus)
        //    {
        //        case 1:         //BORRADOR
        //            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
        //            break;
        //        case 2:         //CAPTURADA
        //            if (CargoPersona == AdministrarPersonas.CargoValidador)
        //                listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
        //            if (CargoPersona == AdministrarPersonas.CargoCapturista)
        //                listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
        //            break;
        //        case 3:         //A CORRECCIÓN
        //            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
        //            break;
        //        case 4:         //VALIDADA
        //            listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
        //            break;
        //        case 5:         //ENVIADA A PROVEEDOR
        //            listaEstSiguientes = ctx.status.Where(s => s.id == 6 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
        //            break;
        //        case 6:         //A MODIFICACIÓN
        //            listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
        //            break;
        //        case 7:         //ENTREGADA INCOMPLETA
        //            break;
        //        case 8:         //ENTREGADA
        //            break;
        //        case 9:         //CANCELADA
        //            break;
        //        default:
        //            break;
        //    }
        //    listaEstSiguientes.Insert(0, ctx.status.Find(idStatus));
        //    return listaEstSiguientes;
        //    //switch (idStatus)
        //    //{
        //    //    case 1:         //BORRADOR
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 2 || s.id == 9).ToList();
        //    //        break;
        //    //    case 2:         //CAPTURADA
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
        //    //        break;
        //    //    case 3:         //A CORRECCIÓN
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 2 || s.id == 9).ToList();
        //    //        break;
        //    //    case 4:         //VALIDADA
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
        //    //        break;
        //    //    case 5:         //ENVIADA A PROVEEDOR
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 6 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
        //    //        break;
        //    //    case 6:         //A MODIFICACIÓN
        //    //        listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
        //    //        break;
        //    //    case 7:         //ENTREGADA INCOMPLETA
        //    //        break;
        //    //    case 8:         //ENTREGADA
        //    //        break;
        //    //    case 9:         //CANCELADA
        //    //        break;
        //    //    default:
        //    //        break;
        //    //}
        //    //listaEstSiguientes.Insert(0,ctx.status.Find(idStatus));
        //    //return listaEstSiguientes;
        //}
        //public bool PuedeExportarse(int idStatus)
        //{
        //    bool puede;
        //    switch (idStatus)
        //    {
        //        case 1:         //BORRADOR
        //            puede = false;
        //            break;
        //        case 2:         //CAPTURADA
        //            puede = false;
        //            break;
        //        case 3:         //A CORRECCIÓN
        //            puede = false;
        //            break;
        //        case 4:         //VALIDADA
        //            puede = true;
        //            break;
        //        case 5:         //ENVIADA A PROVEEDOR
        //            puede = true;
        //            break;
        //        case 6:         //A MODIFICACIÓN
        //            puede = false;
        //            break;
        //        case 7:         //ENTREGADA INCOMPLETA
        //            puede = true;
        //            break;
        //        case 8:         //ENTREGADA
        //            puede = true;
        //            break;
        //        case 9:         //CANCELADA
        //            puede = true;
        //            break;
        //        default:
        //            puede = false;
        //            break;
        //    }
        //    return puede;
        //}
        //public bool PuedeEditarse(int idStatus)
        //{
        //    bool puede;
        //    switch (idStatus)
        //    {
        //        case 1:         //BORRADOR
        //            puede = true;
        //            break;
        //        case 2:         //CAPTURADA
        //            puede = false;
        //            break;
        //        case 3:         //A CORRECCIÓN
        //            puede = true;
        //            break;
        //        case 4:         //VALIDADA
        //            puede = false;
        //            break;
        //        case 5:         //ENVIADA A PROVEEDOR
        //            puede = false;
        //            break;
        //        case 6:         //A MODIFICACIÓN
        //            puede = true;
        //            break;
        //        case 7:         //ENTREGADA INCOMPLETA
        //            puede = false;
        //            break;
        //        case 8:         //ENTREGADA
        //            puede = false;
        //            break;
        //        case 9:         //CANCELADA
        //            puede = false;
        //            break;
        //        default:
        //            puede = false;
        //            break;
        //    }
        //    return puede;
        //}
        //public bool PuedeReutilizarse(int idStatus)
        //{
        //    bool puede;
        //    switch (idStatus)
        //    {
        //        case 1:         //BORRADOR
        //            puede = false;
        //            break;
        //        case 2:         //CAPTURADA
        //            puede = true;
        //            break;
        //        case 3:         //A CORRECCIÓN
        //            puede = false;
        //            break;
        //        case 4:         //VALIDADA
        //            puede = true;
        //            break;
        //        case 5:         //ENVIADA A PROVEEDOR
        //            puede = true;
        //            break;
        //        case 6:         //A MODIFICACIÓN
        //            puede = false;
        //            break;
        //        case 7:         //ENTREGADA INCOMPLETA
        //            puede = true;
        //            break;
        //        case 8:         //ENTREGADA
        //            puede = true;
        //            break;
        //        case 9:         //CANCELADA
        //            puede = false;
        //            break;
        //        default:
        //            puede = false;
        //            break;
        //    }
        //    return puede;
        //}
        #endregion

        #region Después de la integración de Abastecimientos
        public List<status> ListaEstatusSiguientes(int idStatus, string CargoPersona, bool Revision, bool perteneceAUnAlmacen)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<status> listaEstSiguientes = new List<status>();
            if (CargoPersona != AdministrarPersonas.CargoValidadorAbast && CargoPersona != AdministrarPersonas.CargoAdmonAbast)
            {
                switch (idStatus)
                {
                    case 1:         //BORRADOR
                        listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                        break;
                    case 2:         //CAPTURADA
                        //if (CargoPersona == AdministrarPersonas.CargoValidador)
                        //    listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                        //if (CargoPersona == AdministrarPersonas.CargoCapturista)
                        //    listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                        //break;
                        //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                        //listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                        //break;
                        //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                        if (CargoPersona == AdministrarPersonas.CargoValidador || CargoPersona == AdministrarPersonas.CargoCapturistaDGPRS)
                            listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id ==  16 || s.id == 9).ToList(); //a corrección, validada,Cancelada
                        if (CargoPersona == AdministrarPersonas.CargoCapturista)
                            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList(); //Cancelar
                        break;

                    case 3:         //A CORRECCIÓN
                        listaEstSiguientes = ctx.status.Where(s => s.id == 9 || s.id == 12).ToList();
                        break;
                    case 4:         //VALIDADA
                        listaEstSiguientes = ctx.status.Where(s => s.id == 10 || s.id == 9).ToList();
                        break;
                    case 5:         //ENVIADA A PROVEEDOR
                        //Activada por pruebas de centros de trabajo 05/06/2025
                        listaEstSiguientes = ctx.status.Where(s => s.id == 6 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
                        break;
                    case 6:         //A MODIFICACIÓN
                        listaEstSiguientes = ctx.status.Where(s => s.id == 11 || s.id == 9).ToList();
                        break;
                    case 7:         //ENTREGADA INCOMPLETA
                        listaEstSiguientes = ctx.status.Where(s => s.id == 8).ToList();
                        break;
                    case 8:         //ENTREGADA
                        listaEstSiguientes = ctx.status.Where(s => s.id == 7).ToList();
                        break;
                    case 9:         //CANCELADA
                        break;
                    case 10:        //EN ABASTECIMIENTOS
                        //listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 6).ToList();
                        break;
                    case 11:        //MODIFICADA
                        //if (CargoPersona == AdministrarPersonas.CargoValidador)
                        //    listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                        //if (CargoPersona == AdministrarPersonas.CargoCapturista)
                        //    listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                        //break;
                        //ACTUALIZACIÓN_23/06/14_VALIDACIONPROPIA: Solicitaron que las capturistas pudieran validad sus propias solicitudes
                        //listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                        //break;
                        //ACTUALIZACIÓN_23/10/14_VALIDACION_POR_REVISION: Solicitaron que se regresara a que las capturistas no pudieran validar sus propias solicitudes
                        if (CargoPersona == AdministrarPersonas.CargoValidador || CargoPersona == AdministrarPersonas.CargoCapturistaDGPRS)
                            listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 5 || s.id == 9).ToList();
                        if (CargoPersona == AdministrarPersonas.CargoCapturista)
                            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                        break;
                    case 12:         //REVISADA
                        //listaEstSiguientes = ctx.status.Where(s => s.id == 5).ToList();
                        listaEstSiguientes = ctx.status.Where(s => s.id == 9 || s.id == 5).ToList();
                        break;
                    case 16: //VoBo
                        listaEstSiguientes = ctx.status.Where(f => f.id == 2 || f.id == 9).ToList();
                        break;
                    default:
                        break;
                }
            }
            else
            {
                /***06/11/14 -> Abastecimientos volverá (de nuevo) a crear solicitudes ***/
                if (Revision)
                {
                    switch (idStatus)
                    {
                        case 1:         //BORRADOR
                            break;
                        case 2:         //CAPTURADA
                            break;
                        case 3:         //A CORRECCIÓN
                            break;
                        case 4:         //VALIDADA
                            break;
                        case 5:         //ENVIADA A PROVEEDOR
                            //listaEstSiguientes = ctx.status.Where(s => s.id == 6 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
                            //Actualización a la versión 2
                            //listaEstSiguientes = ctx.status.Where(s => s.id == 10 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
                            //Actualización para los requerimientos de Almacén (19/01/15-Manejo de la Remisión)
                            //listaEstSiguientes = ctx.status.Where(s => s.id == 10 || s.id == 15 || s.id == 9).ToList();
                            //Se regresa al esquema anterior, puesto que aún no es posible tener controlada la entrega en TODOS los destinos, sólo los del almacén. (10/02/15)
                            listaEstSiguientes = ctx.status.Where(s => s.id == 10 || s.id == 7 || s.id == 8 || s.id == 9).ToList();
                            break;
                        case 6:         //A MODIFICACIÓN
                            break;
                        case 7:         //ENTREGADA INCOMPLETA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 8).ToList();
                            break;
                        case 8:         //ENTREGADA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 7).ToList();
                            break;
                        case 9:         //CANCELADA
                            break;
                        case 10:        //EN ABASTECIMIENTOS
                            listaEstSiguientes = ctx.status.Where(s => s.id == 6 || s.id == 9).ToList();
                            break;
                        case 11:        //MODIFICADA
                            break;
                        case 12:         //REVISADA
                            if (perteneceAUnAlmacen)
                                listaEstSiguientes = ctx.status.Where(s => s.id == 13 || s.id == 9).ToList();
                            else
                                listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
                            break;
                        case 13:        //EN ALMACÉN
                            break;
                        case 14:        //REVISADA POR ALMACÉN
                            //listaEstSiguientes = ctx.status.Where(s => s.id == 5 || s.id == 9).ToList();
                            //Ahora tendrán que entrar a visualizar la solicitud, si o si. 24/02/15
                            break;
                        //case 15:        //ENTREGA PARCIAL
                        //    listaEstSiguientes = ctx.status.Where(s => s.id == 7 || s.id == 8).ToList();
                        //    break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (idStatus)
                    {
                        case 1:         //BORRADOR
                            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                            break;
                        case 2:         //CAPTURADA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                            break;
                        case 3:         //A CORRECCIÓN
                            listaEstSiguientes = ctx.status.Where(s => s.id == 9).ToList();
                            break;
                        case 4:         //VALIDADA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 10 || s.id == 9).ToList();
                            break;
                        case 5:         //ENVIADA A PROVEEDOR
                            break;
                        case 6:         //A MODIFICACIÓN
                            listaEstSiguientes = ctx.status.Where(s => s.id == 11 || s.id == 9).ToList();
                            break;
                        case 7:         //ENTREGADA INCOMPLETA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 8).ToList();
                            break;
                        case 8:         //ENTREGADA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 7).ToList();
                            break;
                        case 9:         //CANCELADA
                            break;
                        case 10:        //EN ABASTECIMIENTOS
                            break;
                        case 11:        //MODIFICADA
                            listaEstSiguientes = ctx.status.Where(s => s.id == 3 || s.id == 4 || s.id == 9).ToList();
                            break;
                        case 12:         //REVISADA
                            break;
                        default:
                            break;
                    }

                }
            }
            listaEstSiguientes.Insert(0, ctx.status.Find(idStatus));
            return listaEstSiguientes;
        }
        public bool perteneceAAlgunAlmacen(int idSolicitud)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
            {
                if (solicitud.delegaciones.cat_almacen != null)
                    return true;
                //if (solicitud.delegaciones.id_tipo_delegacion == 23)            //ALMACÉN AHORA REVISA LAS SOLICITUDES DE ALIMENTOS CUARTEL - 04/03/15
                //    return true;
                //QUE SIEMPRE NO (PUDIERON). ALMACÉN YA NO REVISARÁ - 08/05/15
            }
            return false;
        }
        public bool PuedeExportarse(int idStatus, bool perteneceAUnAlmacen, string CargoPersona)
        {
            bool puede;
            if (CargoPersona.Equals(AdministrarPersonas.CargoValidadorAbast) || CargoPersona.Equals(AdministrarPersonas.CargoAdmonAbast) || 
                CargoPersona.Equals(AdministrarPersonas.CargoCapturistaDGPRS) || CargoPersona.Equals(AdministrarPersonas.CargoRevisionAlmacen) ||
                CargoPersona.Equals(AdministrarPersonas.CargoCapturistaFuerzaCivil) || CargoPersona.Equals(AdministrarPersonas.CargoCapturistaTransito) ||
                CargoPersona.Equals(AdministrarPersonas.CargoCapturistaCENDI) || CargoPersona.Equals(AdministrarPersonas.CargoCapturistaCEIS) ||
                CargoPersona.Equals(AdministrarPersonas.CargoCapturistaSubLog))
            {
                switch (idStatus)
                {
                    case 1:         //BORRADOR
                        puede = false;
                        break;
                    case 2:         //CAPTURADA
                        puede = false;
                        break;
                    case 3:         //A CORRECCIÓN
                        puede = false;
                        break;
                    case 4:         //VALIDADA
                        puede = false;
                        break;
                    case 5:         //ENVIADA A PROVEEDOR
                        puede = true;
                        break;
                    case 6:         //A MODIFICACIÓN
                        puede = false;
                        break;
                    case 7:         //ENTREGADA INCOMPLETA
                        puede = true;
                        break;
                    case 8:         //ENTREGADA
                        puede = true;
                        break;
                    case 9:         //CANCELADA
                        puede = true;
                        break;
                    case 10:        //EN ABASTECIMIENTOS
                        puede = false;
                        break;
                    case 11:        //MODIFICADA
                        puede = false;
                        break;
                    case 12:        //REVISADA
                        if (perteneceAUnAlmacen)
                            puede = false;
                        else
                            puede = true;
                        break;
                    case 13:        //EN ALMACEN
                        if (CargoPersona.Equals(AdministrarPersonas.CargoRevisionAlmacen))
                            puede = true;
                        else
                            puede = false;
                        break;
                    case 14:        //REVISADA POR ALMACEN
                        puede = false;
                        break;
                    default:
                        puede = false;
                        break;
                }
            }
            else
            {
                puede = false;
            }
            return puede;
        }
        public bool PuedeEditarse(int idStatus)
        {
            bool puede;
            switch (idStatus)
            {
                case 1:         //BORRADOR
                    puede = true;
                    break;
                case 2:         //CAPTURADA
                    puede = false;
                    break;
                case 3:         //A CORRECCIÓN
                    puede = true;
                    break;
                case 4:         //VALIDADA
                    puede = false;
                    break;
                case 5:         //ENVIADA A PROVEEDOR
                    puede = false;
                    break;
                case 6:         //A MODIFICACIÓN
                    puede = true;
                    break;
                case 7:         //ENTREGADA INCOMPLETA
                    puede = false;
                    break;
                case 8:         //ENTREGADA
                    puede = false;
                    break;
                case 9:         //CANCELADA
                    puede = false;
                    break;
                case 10:        //EN ABASTECIMIENTOS
                    //if (CargoPersona == AdministrarPersonas.CargoValidadorAbast)
                    //{
                    //    puede = true;
                    //}
                    //else
                    //{
                    //    puede = false;
                    //}
                    puede = false;
                    break;
                case 11:        //MODIFICADA
                    puede = false;
                    break;
                case 12:        //REVISADA = FALSE, cambios por separación de dependencias
                    puede = true;
                    break;
                case 13:        //EN ALMACEN
                    puede = false;
                    break;
                case 14:        //REVISADA POR ALMACEN
                    puede = false;
                    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        public bool PuedeValidarse(int idStatus)
        {
            bool puede;
            switch (idStatus)
            {
                case 16:
                    puede = true;
                    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        public bool PuedeValidarse(int idStatus, string CargoOrganizacional)
        {
            bool puede;
            switch (idStatus)
            {
                case 10:        //EN ABASTECIMIENTOS
                    if (CargoOrganizacional == AdministrarPersonas.CargoValidadorAbast || CargoOrganizacional == AdministrarPersonas.CargoAdmonAbast)
                    {
                        puede = true;
                    }
                    else
                    {
                        puede = false;
                    }
                    break;
                case 14:        //REVISADA POR ALMACÉN
                    if (CargoOrganizacional == AdministrarPersonas.CargoValidadorAbast || CargoOrganizacional == AdministrarPersonas.CargoAdmonAbast)
                    {
                        puede = true;
                    }
                    else
                    {
                        puede = false;
                    }
                    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        public bool PuedeReutilizarse(int idStatus)
        {
            bool puede;
            switch (idStatus)
            {
                case 1:         //BORRADOR
                    puede = false;
                    break;
                case 2:         //CAPTURADA
                    puede = true;
                    break;
                case 3:         //A CORRECCIÓN
                    puede = false;
                    break;
                case 4:         //VALIDADA
                    puede = true;
                    break;
                case 5:         //ENVIADA A PROVEEDOR
                    puede = true;
                    break;
                case 6:         //A MODIFICACIÓN
                    puede = false;
                    break;
                case 7:         //ENTREGADA INCOMPLETA
                    puede = true;
                    break;
                case 8:         //ENTREGADA
                    puede = true;
                    break;
                case 9:         //CANCELADA
                    puede = false;
                    break;
                case 10:        //EN ABASTECIMIENTOS
                    puede = false;
                    break;
                case 11:        //MODIFICADA
                    puede = false;
                    break;
                case 12:        //REVISADA
                    puede = false;
                    break;
                case 13:        //EN ALMACEN
                    puede = false;
                    break;
                case 14:        //REVISADA POR ALMACEN
                    puede = false;
                    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        public bool ConsideradaEnInformes(int idStatus)
        {
            bool puede;
            switch (idStatus)
            {
                case 1:         //BORRADOR
                    puede = false;
                    break;
                case 2:         //CAPTURADA
                    puede = false;
                    break;
                case 3:         //A CORRECCIÓN
                    puede = false;
                    break;
                case 4:         //VALIDADA
                    puede = false;
                    break;
                case 5:         //ENVIADA A PROVEEDOR
                    puede = true;
                    break;
                case 6:         //A MODIFICACIÓN
                    puede = false;
                    break;
                case 7:         //ENTREGADA INCOMPLETA
                    puede = true;
                    break;
                case 8:         //ENTREGADA
                    puede = true;
                    break;
                case 9:         //CANCELADA
                    puede = false;
                    break;
                case 10:        //EN ABASTECIMIENTOS
                    puede = false;
                    break;
                case 11:        //MODIFICADA
                    puede = false;
                    break;
                case 12:        //REVISADA
                    puede = false;
                    break;
                case 13:        //EN ALMACEN
                    puede = false;
                    break;
                case 14:        //REVISADA POR ALMACEN
                    puede = false;
                    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        public bool PuedeRemisionarse(int idEstatus)
        {
            bool puede = false;
            switch (idEstatus)
            {
                case 5:         //ENVIADA A PROVEEDOR
                    puede = true;
                    break;
                //case 15:        //ENTREGA PARCIAL
                //    puede = true;
                //    break;
                default:
                    puede = false;
                    break;
            }
            return puede;
        }
        #endregion
    }
}
