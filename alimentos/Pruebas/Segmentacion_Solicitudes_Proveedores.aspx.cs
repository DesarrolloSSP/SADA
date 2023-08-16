using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Pruebas
{
    public partial class Segmentacion_Solicitudes_Proveedores : System.Web.UI.Page
    {
        //int ID_ABARROTE = 1; int ID_CARNES = 2; int ID_DESECHABLES = 3; int ID_FRUTASYVERDURAS = 4;
        int ID_IXTLA = 13;
        int ID_SAGSA = 17;
        int ID_BERSA = 21;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //implementar los métodos DUPLICAR_X
                //Duplicar_1();
                //Duplicar_2();
                //Duplicar_3();
                //Duplicar_4();
                /// PRIMERA SEMANA
                //DateTime fInicioPer = new DateTime(2019, 06, 26);
                //DateTime fFinPer = new DateTime(2019, 06, 27);
                //List<int> idSolicitudes = new List<int>() { 52084, 52085, 52087, 52114, 52223, 52139, 52158, 52081, 52225, 52096, 52116, 52193, 52086, 52240, 52178, 52192, 52334, 52115, 52106, 52201, 52109, 52237, 52107, 52123, 52145 };
                /// /// SEGUNDA SEMANA
                //DateTime fInicioPer = new DateTime(2019, 06, 28);
                //DateTime fFinPer = new DateTime(2019, 06, 29);
                //List<int> idSolicitudes = new List<int>() { 52232, 52275, 52278, 52337, 52339, 52248, 52247, 52270, 52250, 52262, 52335, 52285, 52504, 52258, 52332, 52235, 52340, 52355, 52361, 52364, 52357, 52263, 52156, 52287, 52296, 52359, 52406, 52224, 52392, 52393, 52277, 52265, 52244, 52338, 52200, 52286, 52298, 52254, 52227, 52360, 52230, 52231, 52372, 52342, 52307, 52274, 52309, 52310, 52311, 52312, 52358, 52363, 52365, 52368, 52293, 52249, 52370, 52352, 52281, 52383, 52366, 52288, 52264, 52369, 52367, 52378, 52375, 52271, 52374, 52256, 52245, 52349, 52280, 52236, 52273, 52304, 52351, 52336, 52295, 52291, 52268, 52373, 52299, 52356, 52261, 52380, 52314, 52253, 52243, 52345, 52390, 52226, 52333, 52389, 52251, 52246, 52344, 52284 };
                /// /// TERCERA SEMANA
                //DateTime fInicioPer = new DateTime(2019, 06, 30);
                //DateTime fFinPer = new DateTime(2019, 07, 01);
                //List<int> idSolicitudes = new List<int>() { 52417, 52451, 52458, 52497, 52498, 52411, 52430, 52492, 52442, 52429, 52431, 52413, 52476, 52459, 52688, 52446, 52496, 52401, 52493, 52508, 52362, 52522, 52511, 52464, 52301, 52484, 52485, 52495, 52556, 52397, 52505, 52507, 52475, 52487, 52427, 52437, 52305, 52482, 52486, 52438, 52404, 52513, 52399, 52407, 52410, 52499, 52402, 52403, 52474, 52510, 52517, 52520, 52527, 52529, 52531, 52533, 52535, 52644, 52481, 52415, 52681, 52509, 52532, 52354, 52480, 52516, 52537, 52290, 52467, 52534, 52536, 52526, 52528, 52472, 52468, 52416, 52420, 52503, 52477, 52419, 52443, 52490, 52400, 52421, 52469, 52466, 52471, 52463, 52470, 52541, 52460, 52525, 52494, 52457, 52462, 52512, 52465, 52479, 52750, 52461, 52500, 52677, 52694 };
                /// /// /// CUARTA SEMANA
                //DateTime fInicioPer = new DateTime(2019, 07, 02);
                //DateTime fFinPer = new DateTime(2019, 07, 03);
                //List<int> idSolicitudes = new List<int>() { 52549, 52602, 52603, 52628, 52641, 52594, 52576, 52658, 52600, 52553, 52597, 52545, 52609, 52606, 52840, 52561, 52612, 52567, 52578, 52638, 52656, 52664, 52650, 52581, 52488, 52620, 52623, 52675, 52751, 52565, 52613, 52689, 52585, 52559, 52592, 52590, 52489, 52659, 52662, 52554, 52546, 52654, 52660, 52548, 52550, 52676, 52621, 52568, 52584, 52678, 52679, 52680, 52682, 52683, 52684, 52685, 52686, 52818, 52563, 52573, 52624, 52671, 52629, 52562, 52646, 52666, 52574, 52557, 52672, 52673, 52668, 52669, 52583, 52631, 52615, 52551, 52692, 52586, 52564, 52601, 52589, 52661, 52569, 52577, 52575, 52582, 52607, 52579, 52674, 52580, 52667, 52599, 52596, 52608, 52627, 52598, 52610, 52653, 52605, 52827, 52847 };
                /// /// /// QUINTA SEMANA
                //DateTime fInicioPer = new DateTime(2019, 07, 04);
                //DateTime fFinPer = new DateTime(2019, 07, 10);
                //List<int> idSolicitudes = new List<int>() { 52698, 52718, 52723, 52739, 52742, 52771, 52770, 52788, 52715, 52700, 52710, 52697, 52779, 52727, 52850, 52709, 52733, 52737, 52734, 52808, 52813, 52814, 52810, 52712, 52626, 52792, 52793, 52794, 52848, 52722, 52820, 52823, 52720, 52766, 52769, 52773, 52663, 52800, 52804, 52707, 52747, 52811, 52778, 52748, 52752, 52844, 52753, 52744, 52719, 52821, 52831, 52832, 52833, 52834, 52835, 52836, 52837, 52768, 52704, 52759, 52799, 52790, 52767, 52763, 52815, 52705, 52713, 52817, 52816, 52819, 52812, 52717, 52735, 52729, 52699, 52693, 52721, 52756, 52703, 52726, 52782, 52757, 52711, 52706, 52716, 52730, 52714, 52839, 52736, 52822, 52731, 52772, 52774, 52830, 52776, 52780, 52741, 52725, 52732, 52858, 52849 };
                //Duplicar_6(fInicioPer, fFinPer, idSolicitudes);
                //Duplicar_A();

                ///*******////
                //List<int> idSolicitudes = new List<int>() { 52076, 52169, 52167, 52177, 52075, 52185, 52184, 52182, 52171, 52110, 52175, 52074, 52092, 52203, 52376, 52105, 52093, 52118, 52124, 52117, 52160, 52170, 52180, 52077, 52080, 52082 };
                //DateTime fInicioPer = new DateTime(2019, 07, 05);
                //DateTime fFinPer = new DateTime(2019, 07, 06);
                //DateTime fCreacion = new DateTime(2019, 07, 04);
                //Duplicar_B(fInicioPer, fFinPer, fCreacion, idSolicitudes);
                /*
                 PERIODO DE CONSUMO DEL 07 AL 08 DE JULIO  			FECHA DE ELABORACIÓN: 05 DE JULIO
            FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS
                 */


                /*
          
           PERIODO DE CONSUMO DEL 15 AL 17  DE JULIO				FECHA DE ELABORACIÓN: 08 DE JULIO		
            

             */
                //List<int> idSolicitudes = new List<int>() { 52890, 52967, 52984, 52903, 52888, 52963, 52909, 52969, 52996, 52939, 52997, 52942, 52755, 52986, 52976, 52922, 52937, 52933, 52974, 53001, 52998, 52897, 52894, 52896 };
                //DateTime fInicioPer = new DateTime(2019, 07, 15);
                //DateTime fFinPer = new DateTime(2019, 07, 17);
                //DateTime fCreacion = new DateTime(2019, 07, 08);
                //Duplicar_C(fInicioPer, fFinPer, fCreacion, idSolicitudes);
                //Duplicar_Huayacocotla();
                //lblSalida.Text += "ORIGINALES:<br />";
                //CorregirEstupidez1();
                //lblSalida.Text += "NUEVAS:<br />";
                //CorregirEstupidez2();
            }
        }
        /// <summary>
        /// IXTLA FOLIO ORIG. CON TODO Y SAGSA TODO MENOS DESECHABLE
        /// </summary>
        protected void Duplicar_1()
        {
            ////{ 52098, 52197, 52241, 52150, 52103, 52111, 52073, 52194, 52102, 52113, 52088, 52183, 52112, 52132, 52099, 52187, 52101, 52089, 52152, 52134, 52100, 52153, 52205 };
            //{ 52098 };
            List<int> idSolicitudes = new List<int>() { 52197, 52241, 52150, 52103, 52111, 52073, 52194, 52102, 52113, 52088, 52183, 52112, 52132, 52099, 52187, 52101, 52089, 52152, 52134, 52100, 52153, 52205 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_SAGSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = new DateTime(2019, 06, 26);
                        DateTime fFinPer = new DateTime(2019, 06, 27);
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }
        /// <summary>
        /// CANCELAR FOLIO ORIG. Y COMP. SAGSA CON LO QUE TIENE ASIGNADO LA SOL.
        /// </summary>
        protected void Duplicar_2()
        {
            List<int> idSolicitudes = new List<int>() { 52025, 52034, 52199, 52207, 52219, 52154 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_SAGSA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = new DateTime(2019, 06, 26);
                        DateTime fFinPer = new DateTime(2019, 06, 27);
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Cancelar la solicitud previa
                        sol.status = (int)AdministrarEstatus.Estatus.Cancelada;
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }
        /// <summary>
        /// FOLIO ORIG. IXTLA  SOLO CON DESECHABLE, COMP. SAGSA CARNES VERD. Y ABARROTES
        /// </summary>
        protected void Duplicar_3()
        {
            List<int> idSolicitudes = new List<int>() { 52130, 52155, 52396, 52191, 52166, 52174, 52176, 52168, 52209, 52210, 52095, 52090, 52162, 52173, 52181, 52179, 52104, 52097, 52119, 52146 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_SAGSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = new DateTime(2019, 06, 26);
                        DateTime fFinPer = new DateTime(2019, 06, 27);
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            //Borrar todos los que no sean desechables en la original
                            ctx.solicitud_art_details.Remove(s);
                        }
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }
        /// <summary>
        /// IXTLA FOLIO ORIGINAL CON TODO LO ASIGNADO EN LA SOLICITUD,SAGSA CON CARNES
        /// </summary>
        protected void Duplicar_4()
        {
            List<int> idSolicitudes = new List<int>() { 52202, 52204, 52208 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_SAGSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = new DateTime(2019, 06, 26);
                        DateTime fFinPer = new DateTime(2019, 06, 27);
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }
        /*//////////////////////////////////////////////////////////////////////////////////////////*/
        /// <summary>
        /// //PENDIENTE!!!!!!!!!!!!!!!!!!!!!
        /// FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA CON TODOS LOS CONCEPTOS ASIGNADOS EN LA SOLICITUD 
        ///     Y EL COMPLEMENTO DE FOLIO PARA EL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS; 
        ///     PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
        /// </summary>
        protected void Duplicar_5()
        {
            List<int> idSolicitudes = new List<int>() { 52076, 52169, 52167, 52177, 52075, 52185, 52184, 52182, 52171, 52110, 52175, 52074, 52092, 52203, 52376, 52105, 52093, 52118, 52124, 52117, 52160, 52170, 52180, 52077, 52080, 52082 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                    DateTime fInicioPer = new DateTime(2019, 06, 26);
                    DateTime fFinPer = new DateTime(2019, 06, 27);
                    solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                    nuevaSol.status = (int)AdministrarEstatus.Estatus.Borrador;
                    //Copiar los nuevos artículos
                    HashSet<int> IDCategorias = new HashSet<int>();
                    List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                    != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                    foreach (solicitud_art_detail art in articulosPrevios)
                    {
                        solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                        nuevaSol.solicitud_art_details.Add(nuevoArt);
                        if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                            IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                    }
                    //Crear relaciones de categorías con el nuevo proveedor
                    foreach (int idCat in IDCategorias)
                    {
                        nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                        {
                            idProveedor = idProveedorNuevo,
                            idCategoriaArticulo = idCat,
                            idRemision = null,
                            relacionadoDAntemano = null,
                            finalizado = null,
                            fechaRegistro = DateTime.Now
                        });
                    }
                    //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                    List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                    if (arts.Count > 0)
                    {
                        //Borrar las relaciones del proveedor previo
                        var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                        foreach (solicitud_proveedores r in relPrevs)
                        {
                            ctx.solicitud_proveedores.Remove(r);
                        }
                        //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                        foreach (solicitud_art_detail art_D in arts)
                        {
                            art_D.idProveedorAsignado = idProveedorUnitario;
                        }
                    }
                    //Borrar los artículos copiados de la solicitud original
                    //Depende de lo pedido
                    ctx.SaveChanges();
                }
            }
        }
        /*//////////////////////////////////////////////////////////////////////////////////////////*/

        /// <summary>
        /// FOLIO ORIGINAL SE QUEDA AL PROVEEDOR IXTLA SOLO CON DESECHABLE, 
        ///Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR DEL GOLFO CON CARNES, FRUTAS Y VERDURAS Y ABARROTES.
        /// PRIMERA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 06, 26);
        /// DateTime fFinPer = new DateTime(2019, 06, 27);
        /// List<int> idSolicitudes = new List<int>() { 52084, 52085, 52087, 52114, 52223, 52139, 52158, 52081, 52225, 52096, 52116, 52193, 52086, 52240, 52178, 52192, 52334, 52115, 52106, 52201, 52109, 52237, 52107, 52123, 52145 };
        /// /// SEGUNDA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 06, 28);
        /// DateTime fFinPer = new DateTime(2019, 06, 29);
        /// List<int> idSolicitudes = new List<int>() { 52232,52275,52278,52337,52339,52248,52247,52270,52250,52262,52335,52285,52504,52258,52332,52235,52340,52355,52361,52364,52357,52263,52156,52287,52296,52359,52406,52224,52392,52393,52277,52265,52244,52338,52200,52286,52298,52254,52227,52360,52230,52231,52372,52342,52307,52274,52309,52310,52311,52312,52358,52363,52365,52368,52293,52249,52370,52352,52281,52383,52366,52288,52264,52369,52367,52378,52375,52271,52374,52256,52245,52349,52280,52236,52273,52304,52351,52336,52295,52291,52268,52373,52299,52356,52261,52380,52314,52253,52243,52345,52390,52226,52333,52389,52251,52246,52344,52284};
        /// /// TERCERA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 06, 30);
        /// DateTime fFinPer = new DateTime(2019, 07, 01);
        /// List<int> idSolicitudes = new List<int>() { 52417,52451,52458,52497,52498,52411,52430,52492,52442,52429,52431,52413,52476,52459,52688,52446,52496,52401,52493,52508,52362,52522,52511,52464,52301,52484,52485,52495,52556,52397,52505,52507,52475,52487,52427,52437,52305,52482,52486,52438,52404,52513,52399,52407,52410,52499,52402,52403,52474,52510,52517,52520,52527,52529,52531,52533,52535,52644,52481,52415,52681,52509,52532,52354,52480,52516,52537,52290,52467,52534,52536,52526,52528,52472,52468,52416,52420,52503,52477,52419,52443,52490,52400,52421,52469,52466,52471,52463,52470,52541,52460,52525,52494,52457,52462,52512,52465,52479,52750,52461,52500,52677,52694 };
        /// /// /// CUARTA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 07, 02);
        /// DateTime fFinPer = new DateTime(2019, 07, 03);
        /// List<int> idSolicitudes = new List<int>() {52549,52602,52603,52628,52641,52594,52576,52658,52600,52553,52597,52545,52609,52606,52840,52561,52612,52567,52578,52638,52656,52664,52650,52581,52488,52620,52623,52675,52751,52565,52613,52689,52585,52559,52592,52590,52489,52659,52662,52554,52546,52654,52660,52548,52550,52676,52621,52568,52584,52678,52679,52680,52682,52683,52684,52685,52686,52818,52563,52573,52624,52671,52629,52562,52646,52666,52574,52557,52672,52673,52668,52669,52583,52631,52615,52551,52692,52586,52564,52601,52589,52661,52569,52577,52575,52582,52607,52579,52674,52580,52667,52599,52596,52608,52627,52598,52610,52653,52605,52827,52847 };
        /// /// /// QUINTA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 07, 04);
        /// DateTime fFinPer = new DateTime(2019, 07, 10);
        /// List<int> idSolicitudes = new List<int>() {52698,52718,52723,52739,52742,52771,52770,52788,52715,52700,52710,52697,52779,52727,52850,52709,52733,52737,52734,52808,52813,52814,52810,52712,52626,52792,52793,52794,52848,52722,52820,52823,52720,52766,52769,52773,52663,52800,52804,52707,52747,52811,52778,52748,52752,52844,52753,52744,52719,52821,52831,52832,52833,52834,52835,52836,52837,52768,52704,52759,52799,52790,52767,52763,52815,52705,52713,52817,52816,52819,52812,52717,52735,52729,52699,52693,52721,52756,52703,52726,52782,52757,52711,52706,52716,52730,52714,52839,52736,52822,52731,52772,52774,52830,52776,52780,52741,52725,52732,52858,52849 };
        /// 
        /// </summary>
        protected void Duplicar_6(DateTime fInicio, DateTime fFin, List<int> idSolicitudes)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_SAGSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las 
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicio, fFin, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            //Borrar todos los que no sean desechables en la original
                            ctx.solicitud_art_details.Remove(s);
                        }
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }


        /// <summary>
        ///FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE 
        ///Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS PENDIENTE DE LA FECHA DE ELABORACIÓN 
        ///Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
        /// /// SEGUNDA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 06, 28);
        /// DateTime fFinPer = new DateTime(2019, 06, 29);
        /// List<int> idSolicitudes = new List<int>() { 52228,52343,52341,52388,52229,52382,52371,52384,52385,52239,52381,52542,52238,52233,52348,52283,52234,52255,52260,52252,52391,52387,52386,52257,52259 };
        /// /// TERCERA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 06, 30);
        /// DateTime fFinPer = new DateTime(2019, 07, 01);
        /// List<int> idSolicitudes = new List<int>() { 52405,52473,52478,52519,52408,52524,52530,52523,52515,52423,52518,52238,52414,52398,52483,52418,52424,52426,52422,52506,52514,52521,52409,52412 };
        /// /// /// CUARTA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 07, 02);
        /// DateTime fFinPer = new DateTime(2019, 07, 03);
        /// List<int> idSolicitudes = new List<int>() {52547,52645,52649,52652,52560,52665,52670,52657,52640,52572,52651,52558,52552,52570,52587,52555,52591,52593,52588,52617,52632,52655,52566,52571 };
        /// /// /// QUINTA SEMANA
        /// DateTime fInicioPer = new DateTime(2019, 07, 04);
        /// DateTime fFinPer = new DateTime(2019, 07, 10);
        /// List<int> idSolicitudes = new List<int>() {52838,52740,52738,52828,52745,52824,52809,52825,52762,52764,52829,52765,52755,52743,52724,52754,52702,52701,52708,52758,52761,52826,52746,52749 };
        /// 
        /// </summary>
        protected void Duplicar_7(DateTime fInicio, DateTime fFin, List<int> idSolicitudes)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    //Crear una nueva solicitud, con casi todos los datos, menos las 
                    solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicio, fFin, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                    nuevaSol.status = (int)AdministrarEstatus.Estatus.Borrador;
                    //Copiar los nuevos artículos
                    HashSet<int> IDCategorias = new HashSet<int>();
                    List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                    != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                    foreach (solicitud_art_detail art in articulosPrevios)
                    {
                        solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                        nuevaSol.solicitud_art_details.Add(nuevoArt);
                        if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                            IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                    }
                    //Crear relaciones de categorías con el nuevo proveedor
                    foreach (int idCat in IDCategorias)
                    {
                        nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                        {
                            idProveedor = idProveedorNuevo,
                            idCategoriaArticulo = idCat,
                            idRemision = null,
                            relacionadoDAntemano = null,
                            finalizado = null,
                            fechaRegistro = DateTime.Now
                        });
                    }
                    //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                    List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                    if (arts.Count > 0)
                    {
                        //Borrar las relaciones del proveedor previo
                        var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                        foreach (solicitud_proveedores r in relPrevs)
                        {
                            ctx.solicitud_proveedores.Remove(r);
                        }
                        //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                        foreach (solicitud_art_detail art_D in arts)
                        {
                            art_D.idProveedorAsignado = idProveedorUnitario;
                        }
                    }
                    //Borrar los artículos copiados de la solicitud original
                    //Depende de lo pedido
                    foreach (solicitud_art_detail s in articulosPrevios)
                    {
                        //Borrar todos los que no sean desechables en la original
                        ctx.solicitud_art_details.Remove(s);
                    }
                    ctx.SaveChanges();
                }
            }
        }
        /// <summary>
        /// FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA CON TODOS LOS CONCEPTOS ASIGNADOS EN LA SOLICITUD 
        /// Y EL COMPLEMENTO DE FOLIO PARA EL PROVEEDOR BERSA  CON CARNES, ABARROTES, FRUTAS Y VERDURAS; 
        /// PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
        /// </summary>
        protected void Duplicar_8()
        {
            List<int> idSolicitudes = new List<int>() { 52076, 52169, 52167, 52177, 52075, 52185, 52184, 52182, 52171, 52110, 52175, 52074, 52092, 52203, 52376, 52105, 52093, 52118, 52124, 52117, 52160, 52170, 52180, 52077, 52080, 52082 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                    DateTime fInicioPer = new DateTime();
                    DateTime fFinPer = new DateTime();
                    solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                    //Copiar los nuevos artículos
                    HashSet<int> IDCategorias = new HashSet<int>();
                    List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                    != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                    foreach (solicitud_art_detail art in articulosPrevios)
                    {
                        solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                        nuevaSol.solicitud_art_details.Add(nuevoArt);
                        if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                            IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                    }
                    //Crear relaciones de categorías con el nuevo proveedor
                    foreach (int idCat in IDCategorias)
                    {
                        nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                        {
                            idProveedor = idProveedorNuevo,
                            idCategoriaArticulo = idCat,
                            idRemision = null,
                            relacionadoDAntemano = null,
                            finalizado = null,
                            fechaRegistro = DateTime.Now
                        });
                    }
                    //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                    List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                    if (arts.Count > 0)
                    {
                        //Borrar las relaciones del proveedor previo
                        var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                        foreach (solicitud_proveedores r in relPrevs)
                        {
                            ctx.solicitud_proveedores.Remove(r);
                        }
                        //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                        foreach (solicitud_art_detail art_D in arts)
                        {
                            art_D.idProveedorAsignado = idProveedorUnitario;
                        }
                    }
                    //Borrar los artículos copiados de la solicitud original
                    //Depende de lo pedido
                    ctx.SaveChanges();
                }
            }
        }


        /// <summary>
        /// ASIGNACIÓN DEL ÚLTIMO FOLIO, TODO ABSOLUTAMENTE IGUAL. EL ANTERIOR FOLIO SOLO SE CANCELA-
        /// </summary>
        protected void Duplicar_A()
        {
            List<int> idSolicitudes = new List<int>() { 52913, 52953, 52956, 52948, 52951, 52928, 52955, 52987, 52923, 52926, 52919, 52907, 52980, 52968, 52938, 52977, 52983, 52964, 52945, 52893, 52911, 52924, 52901, 52960, 52796, 52892, 52899, 52991, 53004, 52884, 52925, 52935, 52941, 52971, 52944, 52950, 52958, 52806, 52905, 52918, 52932, 52889, 52906, 52988, 52895, 52902, 52882, 52954, 52994, 52970, 52874, 52875, 52876, 52877, 52878, 52879, 52880, 52881, 52947, 52908, 53000, 52904, 52891, 52946, 52995, 52931, 52912, 52961, 52870, 52898, 52883, 52936, 52930, 52966, 52957, 52940, 52920, 52910, 52972, 52929, 52927, 52978, 52990, 52934, 52916, 52914, 52965, 52943, 52917, 52992, 52989, 52952, 52982, 52962, 52973, 52999, 52975, 52981, 52985, 52959, 52886, 52949, 53003, 53002 };
            alimentacionEntities ctx = new alimentacionEntities();
            //int idProveedorNuevo = ID_BERSA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = sol.fechaInicioPeriodo != null ? sol.fechaInicioPeriodo.Value : DateTime.Now;
                        DateTime fFinPer = sol.fechaFinPeriodo != null ? sol.fechaFinPeriodo.Value : DateTime.Now;
                        solicitud_articulos nuevaSol = ClonarSolicitud(sol, fInicioPer, fFinPer, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        HashSet<int> ID_PROVS = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, art.idProveedorAsignado);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (solicitud_proveedores solProv in sol.solicitud_proveedores)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = solProv.idProveedor,
                                idCategoriaArticulo = solProv.idCategoriaArticulo,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //foreach (int idCat in IDCategorias)
                        //{
                        //    nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                        //    {
                        //        idProveedor = idProveedorNuevo,
                        //        idCategoriaArticulo = idCat,
                        //        idRemision = null,
                        //        relacionadoDAntemano = null,
                        //        finalizado = null,
                        //        fechaRegistro = DateTime.Now
                        //    });
                        //}
                        //Cancelar la solicitud previa
                        sol.status = (int)AdministrarEstatus.Estatus.Cancelada;
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }



        /*
         * PERIODO DE CONSUMO DEL 05 al 06 DE JULIO  			FECHA DE ELABORACIÓN 04 DE JULIO			
         * FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA CON TODOS LOS CONCEPTOS ASIGNADOS EN LA SOLICITUD Y EL COMPLEMENTO DE FOLIO PARA EL PROVEEDOR BERSA  CON CARNES, ABARROTES, FRUTAS Y VERDURAS; PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
         52076,52169,52167,52177,52075,52185,52184,52182,52171,52110,52175,52074,52092,52203,52376,52105,52093,52118,52124,52117,52160,52170,52180,52077,52080,52082

            List<int> idSolicitudes = new List<int>() { 52076, 52169, 52167, 52177, 52075, 52185, 52184, 52182, 52171, 52110, 52175, 52074, 52092, 52203, 52376, 52105, 52093, 52118, 52124, 52117, 52160, 52170, 52180, 52077, 52080, 52082 };
            DateTime fInicioPer = new DateTime(2019, 07, 05);
            DateTime fFinPer = new DateTime(2019, 07, 06);
            DateTime fCreacion = new DateTime(2019, 07, 04);


            PERIODO DE CONSUMO DEL 07 AL 08 DE JULIO  			FECHA DE ELABORACIÓN: 05 DE JULIO
            FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO. DEJARLOS EN ESTATUS DE BORRADOR PENDIENTE
            52228,52343,52341,52388,52229,52382,52371,52384,52385,52239,52381,52238,52233,52348,52283,52234,52255,52260,52252,52391,52387,52386,52257,52259


            PERIODO DE CONSUMO DEL 09 AL 10 DE JULIO  					FECHA DE ELABORACIÓN: 06 DE JULIO			
            FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
            52405,52473,52478,52519,52408,52524,52530,52523,52515,52423,52518,52238,52414,52398,52483,52418,52424,52426,52422,52506,52514,52521,52409,52412

            PERIODO DE CONSUMO DEL 11 AL 12 DE JULIO			FECHA DE ELABORACIÓN: 08 DE JULIO		
            FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
            52547,52645,52649,52652,52560,52665,52670,52657,52640,52572,52651,52558,52552,52570,52587,52555,52591,52593,52588,52617,52632,52655,52566,52571

            PERIODO DE CONSUMO DEL 13 AL 14  DE JULIO			FECHA DE ELABORACIÓN: 08 DE JULIO		
            FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA SOLO CON DESECHABLE Y EL COMPLEMENTO DE FOLIO AL PROVEEDOR BERSA CON CARNES, ABARROTES, FRUTAS Y VERDURAS PENDIENTE DE LA FECHA DE ELABORACIÓN Y PERIODO DE CONSUMO PARA LA ASIGNACIÓN DE NUEVO FOLIO YA QUE NO HAN FIRMADO CONTRATO.
            52838,52740,52738,52828,52745,52824,52809,52825,52762,52764,52829,52765,52755,52743,52724,52754,52702,52701,52708,52758,52761,52826,52746,52749

            PERIODO DE CONSUMO DEL 15 AL 17  DE JULIO				FECHA DE ELABORACIÓN: 08 DE JULIO		
            52890,52967,52984,52903,52888,52963,52909,52969,52996,52939,52997,52942,52755,52986,52976,52922,52937,52933,52974,53001,52998,52897,52894,52896

             */
        protected void Duplicar_B(DateTime fInicio, DateTime fFin, DateTime fCreacion, List<int> idSolicitudes)
        {

            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        solicitud_articulos nuevaSol = ClonarSolicitud2(sol, fInicio, fFin, fCreacion, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }

        protected void Duplicar_C(DateTime fInicio, DateTime fFin, DateTime fCreacion, List<int> idSolicitudes)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        solicitud_articulos nuevaSol = ClonarSolicitud2(sol, fInicio, fFin, fCreacion, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            //Borrar todos los que no sean desechables en la original
                            ctx.solicitud_art_details.Remove(s);
                        }
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }






        /// <summary>
        /// FOLIO ORIGINAL SE QUEDA AL PROVEEDOR COMERCIALIZADORA IXTLA CON TODOS LOS CONCEPTOS ASIGNADOS EN LA SOLICITUD MENOS EL DESECHABLE
        /// Y EL COMPLEMENTO DE FOLIO PARA EL PROVEEDOR BERSA  CON CARNES, ABARROTES, FRUTAS Y VERDURAS SIN DESECHABLE; 

        /// </summary>
        protected void Duplicar_Huayacocotla()
        {
            List<int> idSolicitudes = new List<int>() { 52979 };//, , , ,  };//{ 52379 };//, 52491, 52595, 52728, 52979 };
            alimentacionEntities ctx = new alimentacionEntities();
            int idProveedorNuevo = ID_BERSA;
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        //Crear una nueva solicitud, con casi todos los datos, menos las fechas
                        DateTime fInicioPer = new DateTime(2019, 07, 15);
                        DateTime fFinPer = new DateTime(2019, 07, 16);
                        DateTime creacion = new DateTime(2019, 07, 08);
                        solicitud_articulos nuevaSol = ClonarSolicitud2(sol, fInicioPer, fFinPer, creacion, (int)AdministrarEstatus.Estatus.Enviada_A_Provedor);
                        //Copiar los nuevos artículos
                        HashSet<int> IDCategorias = new HashSet<int>();
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail art in articulosPrevios)
                        {
                            solicitud_art_detail nuevoArt = ClonarDetalle(art, idProveedorNuevo);
                            nuevaSol.solicitud_art_details.Add(nuevoArt);
                            if (!IDCategorias.Contains(art.cat_licitacion.idtipocategoria.Value))
                                IDCategorias.Add(art.cat_licitacion.idtipocategoria.Value);
                        }
                        //Crear relaciones de categorías con el nuevo proveedor
                        foreach (int idCat in IDCategorias)
                        {
                            nuevaSol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProveedorNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            //Borrar las relaciones del proveedor previo
                            var relPrevs = sol.solicitud_proveedores.Where(s => s.idProveedor != idProveedorUnitario).ToList();
                            foreach (solicitud_proveedores r in relPrevs)
                            {
                                ctx.solicitud_proveedores.Remove(r);
                            }
                            //Asignarle a los artículos el nuevo proveedor (opcional, depende de si lo piden o no, por que si no, se deben borrar)
                            foreach (solicitud_art_detail art_D in arts)
                            {
                                art_D.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        //Borrar los artículos copiados de la solicitud original
                        //Depende de lo pedido
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            //Borrar todos los que no sean desechables en la original
                            ctx.solicitud_art_details.Remove(s);
                        }
                        ctx.solicitud_articulos.Add(nuevaSol);
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}--{nuevaSol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }

        /// <summary>
        /// Borrar todos los artículos que no sean desechables
        /// </summary>
        protected void CorregirEstupidez1()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<int> idSolicitudes = new List<int>() { 52913, 52953, 52956, 52948, 52951, 52928, 52955, 52987, 52923, 52926, 52919, 52907, 52980, 52968, 52938, 52977, 52983, 52964, 52945, 52893, 52911, 52924, 52901, 52960, 52796, 52892, 52899, 52991, 53004, 52884, 52925, 52935, 52941, 52971, 52944, 52950, 52958, 52806, 52905, 52918, 52932, 52889, 52906, 52988, 52895, 52902, 52882, 52954, 52994, 52970, 52874, 52875, 52876, 52877, 52878, 52879, 52880, 52881, 52947, 52908, 53000, 52904, 52891, 52946, 52995, 52931, 52912, 52961, 52870, 52898, 52883, 52936, 52930, 52966, 52957, 52940, 52920, 52910, 52972, 52929, 52927, 52978, 52990, 52934, 52916, 52914, 52965, 52943, 52917, 52992, 52989, 52952, 52982, 52962, 52973, 52999, 52975, 52981, 52985, 52959, 52886, 52949, 53003, 53002 };
            int idProveedorUnitario = ID_IXTLA;
            foreach (int id in idSolicitudes)
            {
                //Borrar todos los artículos que no sean desechables
                //Borrar todas las relaciones de proveedores que no tengan la categoría de desechable (si no existe de esta última, crearla)
                //Poner los artículos de desechable con el proveedor especificado
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            //Borrar todos los que no sean desechables en la original
                            ctx.solicitud_art_details.Remove(s);
                        }
                        foreach (solicitud_proveedores solProv in sol.solicitud_proveedores.Where(s=>s.idCategoriaArticulo != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList())
                        {
                            ctx.solicitud_proveedores.Remove(solProv);
                        }
                        solicitud_proveedores solProvDesech = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).FirstOrDefault();
                        if (solProvDesech == null)
                        {
                            sol.solicitud_proveedores.Add(new solicitud_proveedores() {
                                idProveedor = idProveedorUnitario,
                                idCategoriaArticulo = (int)AdminConstantes.TipoCategoria.ID_DESECHABLES,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES &&  s.idProveedorAsignado != idProveedorUnitario).ToList();
                        if (arts.Count > 0)
                        {
                            foreach (solicitud_art_detail solDet in arts)
                            {
                                solDet.idProveedorAsignado = idProveedorUnitario;
                            }
                        }
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }
        /// <summary>
        /// Borrar todos los artículos desechables, la actualización de fechas será en planchado en BD
        /// </summary>
        protected void CorregirEstupidez2()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<int> idSolicitudes = new List<int>() { 53504, 53505, 53506, 53507, 53508, 53509, 53510, 53511, 53512, 53513, 53514, 53515, 53516, 53517, 53518, 53519, 53520, 53521, 53522, 53523, 53524, 53525, 53526, 53527, 53528, 53529, 53530, 53531, 53532, 53533, 53534, 53535, 53536, 53537, 53538, 53539, 53540, 53541, 53542, 53543, 53544, 53545, 53546, 53547, 53548, 53549, 53550, 53551, 53552, 53553, 53554, 53555, 53556, 53557, 53558, 53559, 53560, 53561, 53562, 53563, 53564, 53565, 53566, 53567, 53568, 53569, 53570, 53571, 53572, 53573, 53574, 53575, 53576, 53577, 53578, 53579, 53580, 53581, 53582, 53583, 53584, 53585, 53586, 53587, 53588, 53589, 53590, 53591, 53592, 53593, 53594, 53595, 53596, 53597, 53598, 53599, 53600, 53601, 53602, 53603, 53604, 53605, 53606, 53607 };
            int idProvNuevo = ID_SAGSA;
            foreach (int id in idSolicitudes)
            {
                //Borrar todos los artículos que sean desechables
                //Borrar todas las relaciones de proveedores que  tengan la categoría de desechable (si no existe de otras categorías, crearlas)
                //Poner los artículos de desechable con el proveedor especificado
                solicitud_articulos sol = ctx.solicitud_articulos.Find(id);
                if (sol != null)
                {
                    try
                    {
                        List<solicitud_art_detail> articulosPrevios = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria
                                        == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_art_detail s in articulosPrevios)
                        {
                            ctx.solicitud_art_details.Remove(s);
                        }
                        foreach (solicitud_proveedores solProv in sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList())
                        {
                            ctx.solicitud_proveedores.Remove(solProv);
                        }
                        HashSet<int> ID_Categorias = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria.HasValue && s.cat_licitacion.idtipocategoria != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Select(s => s.cat_licitacion.idtipocategoria.Value).ToHashSet();
                        List<solicitud_proveedores> solProvNoDesech = sol.solicitud_proveedores.Where(s => s.idCategoriaArticulo.HasValue && s.idCategoriaArticulo != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList();
                        foreach (solicitud_proveedores solProv in solProvNoDesech)
                        {
                            ID_Categorias.Remove(solProv.idCategoriaArticulo.Value);
                        }
                        foreach (int idCat in ID_Categorias)
                        {
                            sol.solicitud_proveedores.Add(new solicitud_proveedores()
                            {
                                idProveedor = idProvNuevo,
                                idCategoriaArticulo = idCat,
                                idRemision = null,
                                relacionadoDAntemano = null,
                                finalizado = null,
                                fechaRegistro = DateTime.Now
                            });
                        }
                        //Actualizar los artículos de la solicitud original para tener sólo un proveedor
                        List<solicitud_art_detail> arts = sol.solicitud_art_details.Where(s => s.cat_licitacion.idtipocategoria != (int)AdminConstantes.TipoCategoria.ID_DESECHABLES && s.idProveedorAsignado != idProvNuevo).ToList();
                        if (arts.Count > 0)
                        {
                            foreach (solicitud_art_detail solDet in arts)
                            {
                                solDet.idProveedorAsignado = idProvNuevo;
                            }
                        }
                        ctx.SaveChanges();
                        lblSalida.Text += $"{sol.folio}<br/>";
                    }
                    catch (Exception ex)
                    {
                        lblSalida.Text += $"ERROR FOLIO - {sol.folio}<br/>";
                        ctx = new alimentacionEntities();
                    }
                }
            }
        }

        protected solicitud_articulos ClonarSolicitud(solicitud_articulos solOriginal, DateTime fInicio, DateTime fFin, int idStatus)
        {
            solicitud_articulos nuevaSol = new solicitud_articulos();
            nuevaSol.folio = solicitudCrearNuevoFolio(solOriginal.delegacion.Value);
            nuevaSol.observaciones = solOriginal.observaciones;
            nuevaSol.tipo_pedido = solOriginal.tipo_pedido;
            nuevaSol.delegacion = solOriginal.delegacion;
            nuevaSol.fechaInicioPeriodo = fInicio;
            nuevaSol.fechaFinPeriodo = fFin;
            nuevaSol.fechaCreacion = fInicio;
            nuevaSol.fechaGuardado = fInicio;
            nuevaSol.periodo_consumo = crearPeriodo(nuevaSol.fechaInicioPeriodo.Value, nuevaSol.fechaFinPeriodo.Value);
            nuevaSol.dia_surtir = nuevaSol.fechaInicioPeriodo;
            nuevaSol.domicilio_surtir = solOriginal.domicilio_surtir;
            nuevaSol.no_elementos = solOriginal.no_elementos;
            nuevaSol.elementos_comp = solOriginal.elementos_comp;
            nuevaSol.solicita = solOriginal.solicita;
            nuevaSol.cargoOrgSolicita = solOriginal.cargoOrgSolicita;
            nuevaSol.reviso = solOriginal.reviso;
            nuevaSol.cargoOrgRevisa = solOriginal.cargoOrgRevisa;
            nuevaSol.autorizo = solOriginal.autorizo;
            nuevaSol.cargoOrgAutoriza = solOriginal.cargoOrgAutoriza;
            nuevaSol.lugar = solOriginal.lugar + "°";
            nuevaSol.observacionesValidador = solOriginal.observacionesValidador;
            nuevaSol.elaboro = solOriginal.elaboro;
            nuevaSol.folioRequisicion = solOriginal.folioRequisicion;
            nuevaSol.enuso = false;
            nuevaSol.status = idStatus;
            nuevaSol.userName = solOriginal.userName;
            nuevaSol.idSolicitudPadre = solOriginal.idSolicitudPadre;
            nuevaSol.realizadoEnGuardia = solOriginal.realizadoEnGuardia;
            nuevaSol.vobo = solOriginal.vobo;
            nuevaSol.cargoOrgVoBo = solOriginal.cargoOrgVoBo;
            nuevaSol.revisoDalimentos = solOriginal.revisoDalimentos;
            nuevaSol.observacionesAbastecimientos = solOriginal.observacionesAbastecimientos;
            nuevaSol.idMenuUtilizado = solOriginal.idMenuUtilizado;
            nuevaSol.observacionesCapturista = solOriginal.observacionesCapturista;
            nuevaSol.revisoDabastecimientos = solOriginal.revisoDabastecimientos;
            nuevaSol.idProveedor = null;
            nuevaSol.observacionesAlmacen = solOriginal.observacionesAlmacen;
            nuevaSol.revisoDalmacen = solOriginal.revisoDalmacen;
            nuevaSol.fechaUltModificacion = solOriginal.fechaUltModificacion;
            nuevaSol.idAcuerdo = solOriginal.idAcuerdo;
            nuevaSol.solVal = solOriginal.solVal;
            nuevaSol.seLeRetiraronDesechables = false;
            return nuevaSol;
        }
        protected solicitud_articulos ClonarSolicitud2(solicitud_articulos solOriginal, DateTime fInicio, DateTime fFin, DateTime fCreacion, int idStatus)
        {
            solicitud_articulos nuevaSol = new solicitud_articulos();
            nuevaSol.folio = solicitudCrearNuevoFolio(solOriginal.delegacion.Value);
            nuevaSol.observaciones = solOriginal.observaciones;
            nuevaSol.tipo_pedido = solOriginal.tipo_pedido;
            nuevaSol.delegacion = solOriginal.delegacion;
            nuevaSol.fechaInicioPeriodo = fInicio;
            nuevaSol.fechaFinPeriodo = fFin;
            nuevaSol.fechaCreacion = fInicio;
            nuevaSol.fechaGuardado = fInicio;
            nuevaSol.periodo_consumo = crearPeriodo(nuevaSol.fechaInicioPeriodo.Value, nuevaSol.fechaFinPeriodo.Value);
            nuevaSol.dia_surtir = nuevaSol.fechaInicioPeriodo;
            nuevaSol.domicilio_surtir = solOriginal.domicilio_surtir;
            nuevaSol.no_elementos = solOriginal.no_elementos;
            nuevaSol.elementos_comp = solOriginal.elementos_comp;
            nuevaSol.solicita = solOriginal.solicita;
            nuevaSol.cargoOrgSolicita = solOriginal.cargoOrgSolicita;
            nuevaSol.reviso = solOriginal.reviso;
            nuevaSol.cargoOrgRevisa = solOriginal.cargoOrgRevisa;
            nuevaSol.autorizo = solOriginal.autorizo;
            nuevaSol.cargoOrgAutoriza = solOriginal.cargoOrgAutoriza;
            nuevaSol.lugar = solOriginal.lugar + "°";
            nuevaSol.observacionesValidador = solOriginal.observacionesValidador;
            nuevaSol.elaboro = solOriginal.elaboro;
            nuevaSol.folioRequisicion = solOriginal.folioRequisicion;
            nuevaSol.enuso = false;
            nuevaSol.status = idStatus;
            nuevaSol.userName = solOriginal.userName;
            nuevaSol.idSolicitudPadre = solOriginal.idSolicitudPadre;
            nuevaSol.realizadoEnGuardia = solOriginal.realizadoEnGuardia;
            nuevaSol.vobo = solOriginal.vobo;
            nuevaSol.cargoOrgVoBo = solOriginal.cargoOrgVoBo;
            nuevaSol.revisoDalimentos = solOriginal.revisoDalimentos;
            nuevaSol.observacionesAbastecimientos = solOriginal.observacionesAbastecimientos;
            nuevaSol.idMenuUtilizado = solOriginal.idMenuUtilizado;
            nuevaSol.observacionesCapturista = solOriginal.observacionesCapturista;
            nuevaSol.revisoDabastecimientos = solOriginal.revisoDabastecimientos;
            nuevaSol.idProveedor = null;
            nuevaSol.observacionesAlmacen = solOriginal.observacionesAlmacen;
            nuevaSol.revisoDalmacen = solOriginal.revisoDalmacen;
            nuevaSol.fechaUltModificacion = solOriginal.fechaUltModificacion;
            nuevaSol.idAcuerdo = solOriginal.idAcuerdo;
            nuevaSol.solVal = solOriginal.solVal;
            nuevaSol.seLeRetiraronDesechables = false;
            return nuevaSol;
        }
        protected solicitud_art_detail ClonarDetalle(solicitud_art_detail art, int? idProveedorNuevo)
        {
            solicitud_art_detail nuevoArt = new solicitud_art_detail();
            nuevoArt.id_art_lic = art.id_art_lic;
            nuevoArt.gramaje = art.gramaje;
            nuevoArt.uv = art.uv;
            nuevoArt.cantidad = art.cantidad;
            nuevoArt.observacion = art.observacion;
            nuevoArt.checkRequisicion = art.checkRequisicion;
            nuevoArt.obserRequisicion = art.obserRequisicion;
            nuevoArt.medida = art.medida;
            nuevoArt.inventario = art.inventario;
            nuevoArt.fechaRegistro = DateTime.Now;
            nuevoArt.articuloGramajeEnBruto = art.articuloGramajeEnBruto;
            nuevoArt.obserAlmacen = art.obserAlmacen;
            nuevoArt.idProveedorAsignado = idProveedorNuevo;
            return nuevoArt;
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
                    if (folio.IndexOf("-R") >= 0)        //Si es una reposición,no hacer nada y continuar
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
        private string crearPeriodo(DateTime fechaInicio, DateTime fechaFinal)
        {
            string[] meses = new string[12] { "ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO", "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE" };
            string[] fInicio = fechaInicio.ToString().Split('/');
            string[] fFinal = fechaFinal.ToString().Split('/');
            if (fechaInicio == fechaFinal)                                                              //SI SON IGUALES = 'EL 11 DE FEBRERO DE 2014'
                return "EL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year;
            if (fechaInicio.Month == fechaFinal.Month && fechaInicio.Year == fechaFinal.Year)           //SI ES EL MISMO MES Y AÑO = 'DEL 11 AL 15 DE FEBRERO DE 2014'
                return "DEL " + fInicio[0] + " AL " + fFinal[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year;
            if (fechaInicio.Year == fechaFinal.Year)                                                    //SI ES EL MISMO AÑO = 'DEL 11 DE FEBRERO AL 15 DE MARZO DE 2014'
                return "DEL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " AL " + fFinal[0] + " DE " + meses[fechaFinal.Month - 1] + " DE " + fechaFinal.Year;
            //SI ES TODO DIFERENTE = 'DEL 11 DE FEBRERO DE 2014 AL 15 DE MARZO DE 2015'
            return "DEL " + fInicio[0] + " DE " + meses[fechaInicio.Month - 1] + " DE " + fechaInicio.Year + " AL " + fFinal[0] + " DE " + meses[fechaFinal.Month - 1] + " DE " + fechaFinal.Year;
        }
    }
}