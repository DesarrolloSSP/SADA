using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class Actualizacion_CategoriaRelacionSolProv : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //HashSet<int> lista = new HashSet<int>();
                //lista.Add(1);
                //lista.Add(18);
                //lista.Add(43);
                //lblFoliosANomalos.Text = string.Join(",", lista.ToArray());
            }
        }
        //POR PROBAR
        protected void btnActual_Click(object sender, EventArgs e)
        {
            ActualizaciónNueva();
        }
        protected void ActualizaciónPrevia()
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            alimentacionEntities ctx = new alimentacionEntities();
            //La idea es obtener las solicitudes desde x fecha hacia el presente.
            DateTime fechaInicial = new DateTime(2019, 6, 24);
            //DateTime fechaFinal = new DateTime(2019, 3, 2);
            DateTime fechaFinal = DateTime.Now;
            //List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.fechaCreacion >= fechaInicial && s.fechaCreacion <= fechaFinal && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => !sol.idCategoriaArticulo.HasValue).Count() > 0).ToList();
            List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.fechaCreacion >= fechaInicial && s.fechaCreacion <= fechaFinal && s.solicitud_proveedores.Count > 0).ToList();

            ////De las solicitudes, obtener el idproveedor y el id de la categoría de los artículos que ese proveedor surte
            ////List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.id == 46577 && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => !sol.idCategoriaArticulo.HasValue).Count() > 0).ToList();
            foreach (solicitud_articulos solicitud in solicitudes)

            //POR ID
            //42635,42834,42904,43835,43974,44463,44954,47277,47800,49204,49207,49222,49241,49255,49263,49264,49303,49352,49357,49420

            //42635, 42834, 42904, 43835, 43974, 44463, 44954, 47277, 47800, 49204, 49207, 49222, 49241, 49255, 49263, 49264, 49303, 49352, 49357, 49420 };
            //29/05/19
            //List<int> ids = new List<int>() { 52011 };//51941, 51530, 51967, 51819, 51827, 51830, 52011, 52043, 52062 };
            //52048, 51530, 51967, 51722, 52046, 52068, 51819, 51827, 51830, 52011, 52024, 52058, 52063, 52057, 52043, 52065, 51644, 52050, 51825, 52052, 52071, 52051, 51836, 52061, 52064, 51834, 52062, 52054, 52069, 51625, 52067, 52066 };
            //51598 }; //49212 };
            //47808 };
            //{ 46829, 48015, 49532, 49638, 49639, 49643, 49642, 49635, 49634, 49641, 49598, 49579, 49636, 49637, 49647, 49400, 47085, 49794, 49644, 47488 }; 
            //foreach (int id in ids)
            {
                //solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == id && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => !sol.idCategoriaArticulo.HasValue).Count() > 0).FirstOrDefault();
                if (solicitud != null)
                {
                    HashSet<int> idProveedores_Abarrotes = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_Carnes = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_Desechables = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_FrutasYVerduras = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    //Una vez obtenidos, verificar que los idcategoría tengan un solo proveedor asignado. 
                    //  De lo contrario marcar esa solicitud como anomalía para analizarla a detalle después
                    if (idProveedores_Abarrotes.Count > 1 ||
                        idProveedores_Carnes.Count > 1 ||
                        idProveedores_Desechables.Count > 1 ||
                        idProveedores_FrutasYVerduras.Count > 1)
                    {
                        // Es una anomalía, tomar en cuenta el folio
                        try
                        {
                            lblFoliosANomalos.Text += $"<b>{solicitud.folio}</b> - PROVS ABARROTES ({string.Join(",", idProveedores_Abarrotes.ToArray())}) | PROVS CARNES ({string.Join(",", idProveedores_Carnes.ToArray())}) | PROVS FRUTAS ({string.Join(",", idProveedores_FrutasYVerduras.ToArray())}) | PROVS DESECHABLES ({string.Join(",", idProveedores_Desechables.ToArray())})<br />";
                        }
                        catch (Exception ex)
                        {
                            lblFoliosANomalos.Text += $"<b>{solicitud.folio}</b><br />";
                        }
                    }
                    else
                    {
                        //Si todo está en orden, verificar si ya hay un registro solicitud-proveedor previo sin idCategoría y añadirle el primer idCategoría. 
                        //  Repetir hasta que no haya sol-prov vacíos
                        foreach (solicitud_proveedores solProv in solicitud.solicitud_proveedores)
                        {
                            int idProveedor = solProv.idProveedor.Value;
                            //ABARROTES
                            if (idProveedores_Abarrotes.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_ABARROTE;
                                idProveedores_Abarrotes.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //CARNES
                            else if (idProveedores_Carnes.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_CARNES;
                                idProveedores_Carnes.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //FRUTAS
                            else if (idProveedores_FrutasYVerduras.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS;
                                idProveedores_FrutasYVerduras.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //DESECHABLES
                            else if (idProveedores_Desechables.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES;
                                idProveedores_Desechables.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                        }
                        //Si ya no hay más, crear nuevas relaciones sol-prov con las categorías restantes.
                        foreach (int idPro in idProveedores_Abarrotes)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_ABARROTE);
                        }
                        foreach (int idPro in idProveedores_Carnes)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_CARNES);
                        }
                        foreach (int idPro in idProveedores_Desechables)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_DESECHABLES);
                        }
                        foreach (int idPro in idProveedores_FrutasYVerduras)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS);
                        }
                    }
                }

            }
            ProgressBarModalPopupExtender.Hide();
        }
        protected void ActualizaciónNueva()
        {
            //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
            alimentacionEntities ctx = new alimentacionEntities();
            //La idea es obtener las solicitudes desde x fecha hacia el presente.
            //DateTime fechaInicial = new DateTime(2019, 6, 10);
            //DateTime fechaFinal = new DateTime(2019, 3, 2);
            //DateTime fechaFinal = DateTime.Now;
            ////List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.fechaCreacion >= fechaInicial && s.fechaCreacion <= fechaFinal && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => !sol.idCategoriaArticulo.HasValue).Count() > 0).ToList();
            //List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.fechaCreacion >= fechaInicial && s.fechaCreacion <= fechaFinal && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => sol.idCategoriaArticulo.HasValue).Count() == 1).ToList();

            ////De las solicitudes, obtener el idproveedor y el id de la categoría de los artículos que ese proveedor surte
            ////List<solicitud_articulos> solicitudes = ctx.solicitud_articulos.Where(s => s.id == 46577 && s.solicitud_proveedores.Count > 0 && s.solicitud_proveedores.Where(sol => !sol.idCategoriaArticulo.HasValue).Count() > 0).ToList();
            //foreach (solicitud_articulos solicitud in solicitudes)

            //POR ID
            ////42635,42834,42904,43835,43974,44463,44954,47277,47800,49204,49207,49222,49241,49255,49263,49264,49303,49352,49357,49420

            ////42635, 42834, 42904, 43835, 43974, 44463, 44954, 47277, 47800, 49204, 49207, 49222, 49241, 49255, 49263, 49264, 49303, 49352, 49357, 49420 };
            ////29/05/19
            List<int> ids = new List<int>() { 52926,52091 };//53899, 54006, 53050, 53996 };//53065,53040,53047,53048,53049}; //{ 54132, 53043, 54023, 53925, 53875 };//51941, 51530, 51967, 51819, 51827, 51830, 52011, 52043, 52062 };
                                                                                  ////52048, 51530, 51967, 51722, 52046, 52068, 51819, 51827, 51830, 52011, 52024, 52058, 52063, 52057, 52043, 52065, 51644, 52050, 51825, 52052, 52071, 52051, 51836, 52061, 52064, 51834, 52062, 52054, 52069, 51625, 52067, 52066 };
                                                                                  ////51598 }; //49212 };
                                                                                  ////47808 };
                                                                                  ////{ 46829, 48015, 49532, 49638, 49639, 49643, 49642, 49635, 49634, 49641, 49598, 49579, 49636, 49637, 49647, 49400, 47085, 49794, 49644, 47488 }; 
            foreach (int id in ids)
            {
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.id == id && s.solicitud_proveedores.Count > 0).FirstOrDefault();
                if (solicitud != null)
                {
                    HashSet<int> idProveedores_Abarrotes = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_Carnes = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_Desechables = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    HashSet<int> idProveedores_FrutasYVerduras = solicitud.solicitud_art_details.Where(ar => ar.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Select(ar => ar.idProveedorAsignado.Value).ToHashSet();
                    //Una vez obtenidos, verificar que los idcategoría tengan un solo proveedor asignado. 
                    //  De lo contrario marcar esa solicitud como anomalía para analizarla a detalle después
                    if (idProveedores_Abarrotes.Count > 1 ||
                        idProveedores_Carnes.Count > 1 ||
                        idProveedores_Desechables.Count > 1 ||
                        idProveedores_FrutasYVerduras.Count > 1)
                    {
                        // Es una anomalía, tomar en cuenta el folio
                        try
                        {
                            lblFoliosANomalos.Text += $"<b>{solicitud.folio}</b> - PROVS ABARROTES ({string.Join(",", idProveedores_Abarrotes.ToArray())}) | PROVS CARNES ({string.Join(",", idProveedores_Carnes.ToArray())}) | PROVS FRUTAS ({string.Join(",", idProveedores_FrutasYVerduras.ToArray())}) | PROVS DESECHABLES ({string.Join(",", idProveedores_Desechables.ToArray())})<br />";
                        }
                        catch (Exception ex)
                        {
                            lblFoliosANomalos.Text += $"<b>{solicitud.folio}</b><br />";
                        }
                    }
                    else
                    {
                        //Si todo está en orden, verificar si ya hay un registro solicitud-proveedor previo sin idCategoría y añadirle el primer idCategoría. 
                        //  Repetir hasta que no haya sol-prov vacíos
                        foreach (solicitud_proveedores solProv in solicitud.solicitud_proveedores)
                        {
                            int idProveedor = solProv.idProveedor.Value;
                            //ABARROTES
                            if (idProveedores_Abarrotes.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_ABARROTE;
                                idProveedores_Abarrotes.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //CARNES
                            else if (idProveedores_Carnes.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_CARNES;
                                idProveedores_Carnes.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //FRUTAS
                            else if (idProveedores_FrutasYVerduras.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS;
                                idProveedores_FrutasYVerduras.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                            //DESECHABLES
                            else if (idProveedores_Desechables.Contains(idProveedor))
                            {
                                solProv.idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES;
                                idProveedores_Desechables.Remove(idProveedor);
                                ctx.SaveChanges();
                            }
                        }
                        //Si ya no hay más, crear nuevas relaciones sol-prov con las categorías restantes.
                        foreach (int idPro in idProveedores_Abarrotes)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_ABARROTE);
                        }
                        foreach (int idPro in idProveedores_Carnes)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_CARNES);
                        }
                        foreach (int idPro in idProveedores_Desechables)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_DESECHABLES);
                        }
                        foreach (int idPro in idProveedores_FrutasYVerduras)
                        {
                            CrearRelacion(ctx, solicitud.id, idPro, (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS);
                        }
                    }
                }

            }
            ProgressBarModalPopupExtender.Hide();
        }
        protected void CrearRelacion(alimentacionEntities ctx, int idSolicitud, int idProveedor, int idCategoria)
        {
            solicitud_proveedores solPrevia = ctx.solicitud_proveedores.Where(sol => sol.idSolicitud == idSolicitud && sol.idProveedor == idProveedor && sol.idCategoriaArticulo == idCategoria).FirstOrDefault();
            if (solPrevia == null)
            {
                solicitud_proveedores nuevaSolProv;
                nuevaSolProv = new solicitud_proveedores();
                nuevaSolProv.idSolicitud = idSolicitud;
                nuevaSolProv.idProveedor = idProveedor;
                nuevaSolProv.idCategoriaArticulo = idCategoria;
                nuevaSolProv.idRemision = null;
                nuevaSolProv.relacionadoDAntemano = true;
                nuevaSolProv.finalizado = false;
                nuevaSolProv.fechaRegistro = DateTime.Now;
                ctx.solicitud_proveedores.Add(nuevaSolProv);
                ctx.SaveChanges();
            }
        }
    }
    public static class Extensions
    {
        public static HashSet<T> ToHashSet<T>(
            this IEnumerable<T> source,
            IEqualityComparer<T> comparer = null)
        {
            return new HashSet<T>(source, comparer);
        }
    }
}