using DLLalimentos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Pruebas
{
    public partial class Modificacion_Solicitudes_FuerzaCivil : System.Web.UI.Page
    {
        

        private static int ID_TIPODESTINO_MARITIMO = 4;
        private static int ID_TIPODESTINO_MODULO = 13;
        private static int ID_TIPODESTINO_CABALLERIA = 2;
        private static int ID_TIPODESTINO_AGRUPAMIENTO = 1;
        private static int ID_TIPODESTINO_CABALGATAS = 6;
        private static int ID_TIPODESTINO_FESSP = 12;
        private static int ID_TIPODESTINO_FUERZACIVIL = 22;
        private static int ID_TIPODESTINO_PEC = 17;

        private static int ID_OPERATIVO_EMERGENTE = 23;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mostrarDefault();



                List<string> listaFolios = new List<string>() { 
                "091/0015",
"026/0015",
"001/0015",
"004/0015",
"087/0014",
"076/0014",
"078/0014",
"029/0014",
"064/0014",
"056/0014",
"036/0015",
"016/0015",
"090/0015",
"091/0016",
"026/0016",
"001/0016",
"004/0016",
"087/0015",
"076/0015",
"078/0016",
"029/0015",
"064/0015",
"056/0015",
"036/0016",
"016/0016",
"090/0016",
"091/0017",
"026/0017",
"001/0017",
"004/0017",
"087/0016",
"076/0016",
"029/0016",
"064/0016",
"056/0016",
"036/0017",
"016/0017",
"090/0017",
"091/0018",
"026/0018",
"001/0018",
"004/0018",
"087/0017",
"076/0017",
"029/0017",
"064/0017",
"056/0017",
"036/0018",
"016/0018",
"090/0018",
"091/0019",
"026/0019",
"001/0019",
"004/0019",
"087/0018",
"076/0018",
"078/0018",
"029/0018",
"064/0018",
"056/0018",
"036/0019",
"016/0019",
"090/0019",
"091/0020",
"026/0020",
"001/0019",
"004/0020",
"087/0019",
"076/0019",
"078/0019",
"029/0019",
"064/0018",
"056/0019",
"036/0020",
"016/0020",
"090/0019",
"181/0002",
"041/0014",
"098/0014",
"047/0014",
"051/0014",
"006/0014",
"019/0014",
"011/0014",
"015/0014",
"024/0014",
"008/0016",
"096/0015",
"017/0014",
"033/0014",
"022/0014",
"077/0014",
"034/0014",
"052/0014",
"055/0014",
"046/0014",
"049/0016",
"042/0014",
"045/0014",
"048/0014",
"050/0014",
"054/0014",
"057/0014",
"005/0014",
"014/0014",
"020/0014",
"095/0014",
"065/0014",
"066/0014",
"094/0014",
"092/0015",
"089/0014",
"035/0014",
"058/0051",
"058/0052",
"058/0053",
"038/0014",
"073/0014",
"072/0015",
"071/0014",
"074/0014",
"069/0014",
"075/0014",
"081/0014",
"086/0043",
"086/0044",
"086/0045",
"071/0014",
"061/0017",
"059/0037",
"085/0015",
"093/0014",
"068/0014",
"025/0015",
"147/0003",
"028/0015",
"070/0014",
"099/0014",
"027/0015",
"062/0018",
"063/0014",
"039/0011",
"100/0014",
"102/0013",
"146/0003",
"104/0011",
"101/0013",
"088/0047",
"088/0048",
"155/0001",
"059/0041",
"088/0053",
"058/0057",
"086/0049",
"060/0008",
"153/0001",
"153/0002",
"041/0015",
"098/0015",
"047/0015",
"051/0015",
"006/0015",
"019/0015",
"011/0015",
"015/0015",
"024/0015",
"008/0017",
"096/0016",
"017/0015",
"033/0015",
"022/0015",
"077/0015",
"034/0015",
"052/0015",
"055/0015",
"046/0015",
"049/0017",
"042/0015",
"045/0015",
"048/0015",
"050/0015",
"054/0015",
"057/0015",
"005/0015",
"014/0015",
"020/0015",
"095/0015",
"065/0015",
"066/0015",
"094/0015",
"092/0016",
"089/0015",
"035/0015",
"058/0054",
"058/0055",
"058/0056",
"058/0057",
"038/0015",
"073/0015",
"072/0016",
"071/0015",
"074/0015",
"069/0015",
"075/0015",
"081/0015",
"086/0046",
"086/0047",
"086/0048",
"086/0049",
"061/0018",
"059/0039",
"059/0040",
"059/0041",
"085/0016",
"093/0015",
"068/0015",
"025/0016",
"147/0004",
"028/0016",
"070/0015",
"099/0015",
"027/0016",
"062/0019",
"063/0015",
"039/0012",
"100/0015",
"102/0014",
"146/0004",
"104/0012",
"101/0014",
"088/0050",
"088/0051",
"088/0053",
"155/0002",
"164/0001",
"058/0061",
"166/0001",
"041/0016",
"096/0016",
"047/0016",
"051/0016",
"006/0016",
"019/0016",
"011/0016",
"015/0016",
"024/0016",
"008/0018",
"096/0017",
"017/0016",
"033/0016",
"022/0016",
"077/0016",
"034/0016",
"052/0016",
"055/0016",
"046/0016",
"049/0018",
"042/0016",
"045/0016",
"048/0016",
"050/0016",
"054/0016",
"057/0016",
"050/0016",
"014/0016",
"020/0016",
"095/0016",
"065/0016",
"066/0016",
"094/0016",
"092/0014",
"089/0016",
"035/0016",
"058/0058",
"058/0059",
"058/0060",
"058/0061",
"038/0016",
"073/0016",
"072/0017",
"071/0016",
"074/0016",
"069/0016",
"075/0016",
"081/0016",
"086/0050",
"086/0051",
"086/0052",
"061/0019",
"059/0042",
"059/0043",
"085/0017",
"093/0016",
"068/0016",
"025/0017",
"147/0005",
"028/0017",
"070/0016",
"099/0016",
"027/0017",
"062/0020",
"063/0016",
"039/0013",
"100/0016",
"102/0015",
"146/0005",
"104/0013",
"101/0015",
"088/0054",
"088/0055",
"155/0003",
"058/0065",
"058/0066",
"060/0009",
"041/0017",
"098/0017",
"047/0017",
"051/0017",
"006/0017",
"019/0017",
"011/0017",
"015/0017",
"024/0017",
"008/0019",
"096/0018",
"017/0017",
"033/0017",
"022/0017",
"077/0017",
"034/0017",
"052/0017",
"055/0017",
"046/0017",
"049/0019",
"080/0010",
"042/0017",
"045/0017",
"048/0017",
"050/0017",
"054/0017",
"057/0017",
"050/0017",
"014/0017",
"020/0017",
"095/0017",
"065/0017",
"066/0017",
"094/0017",
"092/0018",
"089/0017",
"035/0017",
"058/0062",
"058/0063",
"058/0064",
"038/0017",
"073/0017",
"072/0018",
"071/0017",
"071/0017",
"069/0017",
"075/0017",
"081/0017",
"086/0053",
"086/0054",
"083/0055",
"061/0020",
"059/0044",
"059/0045",
"085/0018",
"093/0017",
"068/0017",
"025/0018",
"147/0006",
"028/0018",
"070/0017",
"099/0017",
"027/0018",
"062/0021",
"063/0017",
"039/0014",
"100/0017",
"102/0016",
"146/0006",
"104/0014",
"101/0016",
"088/0058",
"155/0004",
"088/0063",
"058/0067",
"060/0010",
"170/0002",
"172/0001",
"041/0018",
"098/0018",
"047/0018",
"051/0018",
"006/0018",
"019/0018",
"011/0018",
"015/0018",
"024/0018",
"008/0021",
"096/0019",
"017/0018",
"033/0018",
"022/0018",
"077/0018",
"034/0018",
"052/0018",
"055/0018",
"046/0018",
"049/0020",
"080/0011",
"042/0018",
"045/0018",
"048/0018",
"050/0018",
"054/0018",
"057/0018",
"005/0018",
"014/0018",
"020/0018",
"095/0018",
"065/0018",
"066/0018",
"094/0018",
"092/0019",
"089/0018",
"035/0018",
"058/0068",
"058/0069",
"058/0070",
"038/0018",
"073/0018",
"072/0019",
"071/0018",
"074/0018",
"069/0018",
"075/0018",
"086/0056",
"086/0057",
"086/0058",
"061/0021",
"059/0046",
"059/0047",
"059/0048",
"085/0019",
"093/0018",
"068/0018",
"025/0019",
"147/0007",
"028/0019",
"070/0018",
"099/0018",
"027/0019",
"062/0022",
"063/0018",
"039/0015",
"100/0018",
"102/0017",
"146/0007",
"104/0015",
"101/0017",
"088/0060",
"088/0061",
"155/0005",
"058/0071",
"041/0019",
"098/0019",
"047/0019",
"051/0019",
"006/0019",
"019/0019",
"011/0019",
"015/0019",
"024/0019",
"008/0022",
"096/0020",
"017/0019",
"033/0019",
"022/0019",
"077/0019",
"034/0019",
"052/0019",
"055/0019",
"046/0019",
"049/0021",
"080/0012",
"042/0019",
"045/0019",
"048/0018",
"050/0019",
"054/0019",
"057/0019",
"005/0019",
"014/0019",
"020/0019",
"095/0019",
"065/0019",
"066/0019",
"094/0019",
"092/0020",
"089/0019",
"035/0019",
"058/0072",
"038/0019",
"073/0019",
"072/0020",
"071/0019",
"074/0019",
"069/0019",
"075/0019",
"086/0059",
"061/0022",
"061/0023",
"059/0049",
"059/0050",
"085/0020",
"093/0019",
"068/0019",
"025/0020",
"147/0008",
"028/0020",
"070/0019",
"099/0019",
"027/0020",
"062/0023",
"063/0019",
"039/0006",
"100/0019",
"102/0018",
"146/0008",
"104/0016",
"101/0018",
"088/0064",
"088/0065",
"088/0066",
"155/0006",
"060/0011",
"171/0002",
"175/0001",
"176/0001",
"179/0001",
"185/0001",
"003/0014",
"030/0015",
"037/0014",
"031/0014",
"032/0014",
"010/0014",
"007/0014",
"012/0015",
"013/0014",
"021/0014",
"002/0014",
"079/0014",
"009/0014",
"040/0016",
"044/0014",
"053/0014",
"003/0015",
"030/0016",
"037/0015",
"031/0015",
"032/0015",
"010/0015",
"007/0015",
"012/0016",
"013/0015",
"021/0015",
"002/0015",
"018/0015",
"079/0015",
"009/0015",
"040/0017",
"044/0015",
"053/0015",
"003/0016",
"030/0017",
"037/0016",
"031/0016",
"032/0016",
"010/0016",
"007/0016",
"012/0017",
"013/0016",
"021/0016",
"002/0016",
"053/0016",
"079/0016",
"009/0016",
"040/0018",
"044/0016",
"053/0016",
"003/0017",
"030/0018",
"037/0017",
"031/0017",
"032/0017",
"010/0017",
"007/0017",
"012/0018",
"013/0017",
"021/0017",
"002/0017",
"053/0017",
"079/0017",
"009/0017",
"040/0019",
"044/0017",
"053/0017",
"043/0017",
"023/0010",
"071/0018",
"003/0018",
"030/0019",
"037/0018",
"031/0018",
"032/0018",
"010/0018",
"012/0019",
"013/0018",
"021/0018",
"002/0018",
"018/0018",
"079/0019",
"009/0018",
"040/0020",
"044/0018",
"053/0018",
"023/0011",
"003/0019",
"030/0020",
"037/0019",
"031/0019",
"032/0019",
"010/0019",
"012/0020",
"013/0019",
"021/0019",
"002/0019",
"018/0019",
"079/0020",
"009/0019",
"040/0021",
"044/0019",
"053/0019",
"062/0018",
"063/0014",
"100/0014",
"102/0013",
"146/0003",
"101/0013",
"088/0046",
"088/0047",
"088/0049",
"104/0001",
"062/0019",
"063/0015",
"100/0015",
"102/0014",
"146/0004",
"101/0014",
"088/0050",
"088/0051",
"088/0052",
"104/0012",
"062/0020",
"063/0016",
"100/0016",
"102/0015",
"146/0005",
"101/0015",
"088/0054",
"088/0055",
"088/0056",
"104/0013",
"062/0021",
"063/0017",
"100/0017",
"102/0016",
"146/0006",
"101/0016",
"088/0057",
"088/0058",
"088/0059",
"104/0014",
"062/0022",
"063/0018",
"100/0018",
"102/0017",
"146/0007",
"101/0017",
"088/0060",
"088/0061",
"088/0062",
"104/0015",
"062/0023",
"063/0019",
"088/0064",
"088/0065",
"088/0066",
"088/0031",
"088/0032",
"088/0033",
"062/0012",
"063/0009",
"100/0008",
"100/0009",
"101/0008",
"102/0008",
"104/0006",
"027/0010",
"088/0034",
"088/0035",
"088/0036",
"062/0013",
"063/0010",
"100/0010",
"101/0009",
"102/0009",
"104/0007",
"027/0011",
"088/0037",
"088/0038",
"088/0039",
"062/0014",
"063/0011",
"100/0011",
"101/0010",
"102/0010",
"104/0008",
"027/0012",
"103/0007",
"088/0040",
"088/0041",
"088/0042",
"062/0015",
"063/0012",
"100/0012",
"101/0011",
"102/0011",
"104/0009",
"027/0013",
"146/0001",
"088/0043",
"088/0044",
"088/0045",
"062/0016",
"063/0013",
"100/0013",
"101/0012",
"102/0012",
"104/0010",
"027/0014",
"146/0002",
"100/0019",
"101/0018",
"102/0018",
"104/0016",
"027/0020",
"146/0008",
"043/0011",
"043/0013",
"043/0014",
"043/0015",
"043/0016",
"043/0017",
"043/0018",
"043/0019",
"001/0019",
"090/0019",
"001/0020",
"090/0020",
"005/0016",
"005/0017",
"018/0016",
"018/0017",
"043/0011",
"043/0013",
"043/0014",
"043/0015",
"043/0016",
"043/0017",
"043/0018",
"043/0019"
            };
                Session["ListaFolios"] = listaFolios.ToList();


            }
        }
        protected void mostrarDefault()
        {
            Session["NombreUsuario"] = null;
            Session["idUsuario"] = null;
            Session["cargoUsuario"] = "";
            DDLStatus.SelectedIndex = 0;
            Session["cargoUsuario"] = AdministrarPersonas.CargoValidador;
            Session["NombreUsuario"] = null;
            lblFiltroCreadoPor.Visible = true;
            txtFiltroCreadoPor.Visible = true;
            solicitud_articulos s = new solicitud_articulos();
            edsSolicitud.Where =
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + ")";
            edsSolicitud.DataBind();
            GVSolicitudes.DataBind();
        }
        private void llenarSemana(out string diaInico, out string diaFinal)
        {
            DateTime hoy = DateTime.Now;
            int diaDelAñoInicio = hoy.DayOfYear;
            int diaDelAñoFinal = hoy.DayOfYear;
            switch (hoy.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    diaDelAñoInicio -= 7;
                    diaDelAñoFinal += 6;

                    break;
                case DayOfWeek.Tuesday:
                    diaDelAñoInicio -= 8;
                    diaDelAñoFinal += 5;
                    break;
                case DayOfWeek.Wednesday:
                    diaDelAñoInicio -= 9;
                    diaDelAñoFinal += 4;
                    break;
                case DayOfWeek.Thursday:
                    diaDelAñoInicio -= 10;
                    diaDelAñoFinal += 3;
                    break;
                case DayOfWeek.Friday:
                    diaDelAñoInicio -= 11;
                    diaDelAñoFinal += 2;
                    break;
                case DayOfWeek.Saturday:
                    diaDelAñoInicio -= 12;
                    diaDelAñoFinal += 1;
                    break;
                case DayOfWeek.Sunday:
                    diaDelAñoInicio -= 13;
                    break;
            }
            DateTime fechaInicial = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoInicio - 1);
            DateTime fechaFinal = new DateTime(DateTime.UtcNow.Year, 1, 1).AddDays(diaDelAñoFinal - 1);
            diaInico = fechaInicial.ToShortDateString();
            diaFinal = fechaFinal.ToShortDateString();
        }
        static class EntityDataSourceExtensions
        {
            public static TEntity GetItemObject<TEntity>(object dataItem) where TEntity : class
            {
                var entity = dataItem as TEntity;
                if (entity != null)
                {
                    return entity;
                }
                var td = dataItem as ICustomTypeDescriptor;
                if (td != null)
                {
                    return (TEntity)td.GetPropertyOwner(null);
                }
                return null;
            }
        }
        protected bool solicitudCreadaEnGuardia(int idSolicitud)
        {
            if (idSolicitud != null)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
                if (solicitud != null && solicitud.realizadoEnGuardia != null)
                {
                    return (bool)solicitud.realizadoEnGuardia;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        protected void comportamientoBotones(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            solicitud_articulos solicitud = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem);
            ImageButton boton = (ImageButton)fila.FindControl("imgBtnEditar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeEditarse(idStatus);
            }
            boton = (ImageButton)fila.FindControl("imgBtnRevisar");
            if (boton != null)
            {
                boton.Visible = administrador.PuedeValidarse(idStatus, Session["cargoUsuario"].ToString());
            }
            boton = (ImageButton)fila.FindControl("imgBtnReutilizar");
            if (boton != null)
            {
                AdministrarPersonas addorPers = new AdministrarPersonas();
                var idPersona = Session["idUsuario"];
                if (solicitud.realizadoEnGuardia != null && (bool)solicitud.realizadoEnGuardia && idPersona != null && !addorPers.estaEnGuardia(DateTime.Now, (int)idPersona) && !addorPers.estaActivaRelPerDeleg((int)idPersona, (int)solicitud.delegacion))
                {
                    boton.Visible = false;
                }
                else
                {
                    boton.Visible = administrador.PuedeReutilizarse(idStatus);
                }
            }
            boton = (ImageButton)fila.FindControl("imgBtnModificarStatus");
            if (boton != null)
            {
                AdministrarEstatus addorStatus = new AdministrarEstatus();

                //boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1) && esDeSuOficina(solicitud);
                boton.Visible = (administrador.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitud.id)).Count > 1);
            }

        }
        
        protected void comportamientoColores(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            int rojo; int verde; int azul;
            administrador.getColorDeEstatus(idStatus, out rojo, out verde, out azul);
            Label lblStatus = (Label)fila.FindControl("lblStatus");
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
            var enGuardia = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(fila.DataItem).realizadoEnGuardia;
            if (enGuardia != null && (bool)enGuardia)
            {
                lblStatus.Text += "*";
                lblStatus.ToolTip += "Realizada en Guardia";
            }
        }
        protected void GVSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (GVSolicitudes.EditIndex != -1 && GVSolicitudes.EditIndex == e.Row.RowIndex)
                {
                    AdministrarEstatus addor = new AdministrarEstatus();
                    solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                    DropDownList ddlCambiaStatus = (DropDownList)e.Row.FindControl("GVDDLStatus");
                    int idStatus = (int)solicitudActual.status;
                    ddlCambiaStatus.Items.Clear();
                    AdministrarEstatus addorStatus = new AdministrarEstatus();
                    ddlCambiaStatus.DataSource = addor.ListaEstatusSiguientes(idStatus, AdministrarPersonas.CargoValidador, false, addorStatus.perteneceAAlgunAlmacen(solicitudActual.id));
                    ddlCambiaStatus.DataBind();
                    ddlCambiaStatus.Items.FindByValue(idStatus.ToString()).Selected = true;
                }
                else
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        AdministrarEstatus addor = new AdministrarEstatus();
                        solicitud_articulos solicitudActual = EntityDataSourceExtensions.GetItemObject<solicitud_articulos>(e.Row.DataItem);
                        comportamientoBotones((int)solicitudActual.status, addor, e.Row);
                        comportamientoColores((int)solicitudActual.status, addor, e.Row);
                    }
            }
            catch (Exception ex) { ex.GetBaseException(); }
        }
        protected void GVSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditarSolicitud")
            {
                alimentacionEntities ctx = new alimentacionEntities();
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Edicion;
                    Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
                }
            }
            else if (e.CommandName == "ReutilizarSolicitud")
            {
                var i = e.CommandArgument;
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    int idSol = (int)GVSolicitudes.DataKeys[nrow].Value;
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitudSeleccionada = ctx.solicitud_articulos.Find(idSol);
                    solicitud_articulos ultimaSolicitud = ctx.solicitud_articulos.Where(x => x.delegacion == solicitudSeleccionada.delegacion).AsEnumerable().LastOrDefault();
                    AdministrarPersonas adorPers = new AdministrarPersonas();
                    cat_personas persona = ctx.cat_personas.Where(p => p.usuario == User.Identity.Name).FirstOrDefault();
                    if (solicitudSeleccionada.realizadoEnGuardia != null && (bool)solicitudSeleccionada.realizadoEnGuardia && persona != null && !adorPers.estaEnGuardia(DateTime.Now, persona.idpersona) && !adorPers.estaActivaRelPerDeleg(persona.idpersona, (int)solicitudSeleccionada.delegacion))
                    {
                        lbl_msj.Text = "La solicitud con folio ´" + solicitudSeleccionada.folio +
                                    "´ No puede ser reutilizada debido a que fue elaborada en guardia ´" +
                                    ultimaSolicitud.folio + "´. Se podrá reutilizar cuando tenga guardia de nuevo.";
                        mpe_msj.Show();
                    }
                    else
                    {
                        if (ultimaSolicitud != null)
                        {
                            if (ultimaSolicitud.enuso == false)
                            {
                                Session["idSolicitud"] = idSol;
                                Session["Accion_Solicitud"] = AdministrarSolicitud.AccionSolicitud.Clonacion;
                                Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
                            }
                            else
                            {
                                lbl_msj.Text = "La solicitud con folio ´" + solicitudSeleccionada.folio +
                                    "´ No puede ser reutilizada debido a que existe una reciente solicitud sin terminar con folio ´" +
                                    ultimaSolicitud.folio + "´ realizada por '" + solicitudSeleccionada.userName + "'. Favor de finalizarla.";
                                mpe_msj.Show();
                                Session["idSolicitud"] = null;
                            }
                        }
                    }
                }
            }
            else if (e.CommandName == "ReporteSolicitud")
            {
                int nrow;
                if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                {
                    Session["idSolicitud"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('Reportes/ReporteSolicitud.aspx');", true);


                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('~/Reportes/ReporteSolicitud.aspx');", true);
                    Response.Redirect("~/Reportes/ReporteSolicitud.aspx");
                }
            }
            else
                if (e.CommandName == "ModificarStatus")
                {
                    int nrow;
                    if (int.TryParse(e.CommandArgument.ToString(), out nrow))
                    {
                        GVSolicitudes.EditIndex = nrow;
                        GVvisibilidadcolumnas(false);
                        Session["idSolicitudEstatus"] = (int)GVSolicitudes.DataKeys[nrow].Value;
                        if (DDLStatus.SelectedIndex != 0)
                        {

                            int idStatus = (int.Parse(DDLStatus.SelectedValue));
                            edsSolicitud.Where =
                                    "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%')" +
                                    "AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') " +
                                    "AND (" +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                                       "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
                        }
                        else
                        {
                            edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') " +
                                "AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                                "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
                        }
                        GVSolicitudes.DataBind();

                    }
                }
        }

        protected void btnNuevaSolicitud_Click(object sender, EventArgs e)
        {
            Session["NombreUsuario"] = null;
            Response.Redirect("~/OfAbastFuerzaCivil/SolicitudFC.aspx");
        }

        protected void lnkbtnActualizar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.UpdateRow(GVSolicitudes.EditIndex, false);
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }

        protected void lnkbtnCancelar_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }
        protected void filtradoGridView()
        {
            if (DDLStatus.SelectedIndex != 0)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                int idStatus = (int.Parse(DDLStatus.SelectedValue));
               edsSolicitud.Where = "(it.tipoStatus.id==" + DDLStatus.SelectedValue + ") AND (it.folio LIKE'" + txtFiltroFolio.Text + "%') AND " +
                    "(it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";
            }
            else
            {
                AdministrarEstatus addor = new AdministrarEstatus();
               
                edsSolicitud.Where = "(it.folio LIKE'" + txtFiltroFolio.Text + "%') AND (it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND " +
                    "(it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND " +
                    "(it.userName LIKE '%" + txtFiltroCreadoPor.Text + "%') AND (it.delegaciones.delegacion LIKE'%" + txtFiltroDestino.Text + "%') AND (" +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MODULO + " AND (it.delegacion == 70 || it.delegacion == 68))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_AGRUPAMIENTO + " AND (it.delegacion == 147 || it.delegacion == 27 || it.delegacion == 26))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FUERZACIVIL + " AND (it.delegacion != 103 || it.delegacion != 135))" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALGATAS + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_CABALLERIA + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_FESSP + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_MARITIMO + ")" + " || " +
                    "(it.delegaciones.id_tipo_delegacion ==" + ID_TIPODESTINO_PEC + "))";

            }
            GVSolicitudes.DataBind();

        }
        protected void GVvisibilidadcolumnas(bool x)
        {
          
            checarUsuarios();
        }

        protected void checarUsuarios()
        {
            if (User.IsInRole(AdministrarPersonas.CargoCapturista))
            {
               
            }
        }

        protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow fila = GVSolicitudes.Rows[e.RowIndex];
            DropDownList ddlCambioStatus = (DropDownList)fila.FindControl("GVDDLStatus");
            e.NewValues["status"] = ddlCambioStatus.SelectedValue;
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Cancelada)
            {
                e.NewValues["enuso"] = false;
            }
            if (int.Parse(ddlCambioStatus.SelectedValue) == (int)AdministrarEstatus.Estatus.Validada)
            {
                e.NewValues["revisoDalimentos"] = User.Identity.Name;
                e.NewValues["status"] = (int)AdministrarEstatus.Estatus.En_Abastecimientos;
            }
        }
        public void InicializarPager(GridView gridView, GridViewRow gvFilaPager, Page pager, string ddlPaginador)
        {
            int pagActual = gridView.PageIndex;
            int pagTotales = gridView.PageCount;
            ImageButton btnFirst = (ImageButton)gvFilaPager.FindControl("imgBtnPrimera");
            ImageButton btnPrevious = (ImageButton)gvFilaPager.FindControl("imgBtnAnterior");
            ImageButton btnNext = (ImageButton)gvFilaPager.FindControl("imgBtnSiguiente");
            ImageButton btnLast = (ImageButton)gvFilaPager.FindControl("imgBtnUltima");
            btnFirst.Enabled = btnPrevious.Enabled = (pagActual != 0);
            btnNext.Enabled = btnLast.Enabled = (pagActual < (pagTotales - 1));
            DropDownList ddlSelectPag = (DropDownList)gvFilaPager.FindControl(ddlPaginador);
            ddlSelectPag.Items.Clear();
            for (int i = 1; i <= gridView.PageCount; i++)
            {
                ddlSelectPag.Items.Add(i.ToString());
            }
            ddlSelectPag.SelectedIndex = pagActual;
            string strPgeIndx = "Página " + Convert.ToString(gridView.PageIndex + 1) + " de " + gridView.PageCount.ToString();
            Label lblpageindx = (Label)gvFilaPager.FindControl("lblPagActual");
            lblpageindx.Text = strPgeIndx;
        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
            GVSolicitudes.PageIndex = ((DropDownList)sender).SelectedIndex;

        }
        protected void GVSolicitudes_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(GVSolicitudes, e.Row, this, "ddlSelector");
            }
        }

        protected void txtFiltroFolio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarSeguimiento addorSeg = new AdministrarSeguimiento();
            int idSolicitud = (int)Session["idSolicitudEstatus"];
            solicitud_articulos solicitud = ctx.solicitud_articulos.Find(idSolicitud);
            if (solicitud != null)
                addorSeg.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Ciclo_de_Vida, solicitud, User.Identity.Name, null);
            if (GVSolicitudes.Rows.Count == 0 && GVSolicitudes.PageIndex != 0)
            {
                GVSolicitudes.PageIndex--;
            }
        }

        protected void txtFiltroCreadoPor_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVSolicitudes_PageIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void GVDDLStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.Cancelada).ToString())
            {
                lbl_msj.Text = "Advertencia: Al cancelar la solicitud el folio también será cancelado y no podrá reutilizar la solicitud. (Favor de especificar la razón en el recuadro de 'Observaciones').";
                mpe_msj.Show();
            }
            else
            {
                if (((DropDownList)sender).SelectedValue == ((int)AdministrarEstatus.Estatus.En_Abastecimientos).ToString())
                {
                    lbl_msj.Text = "Observación: Al marcarla como 'En Abastecimientos', el sistema no permitirá exportar la solicitud a PDF, si requiere exportarlo antes no cambie el estatus.";
                    mpe_msj.Show();
                }
            }
        }

        protected void GVSolicitudes_Sorted(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaInicio_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtDiaFin_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void ddlFiltroFechas_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroDestino_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void txtFiltroProveedor_TextChanged(object sender, EventArgs e)
        {
            filtradoGridView();
        }

        protected void btnActualizarLista_Click(object sender, EventArgs e)
        {
            GVSolicitudes.EditIndex = -1;
            GVvisibilidadcolumnas(true);
            filtradoGridView();
        }

        protected void btnModificacion_Click(object sender, EventArgs e)
        {
            
            alimentacionEntities ctx = new alimentacionEntities();
            string prueba = "";
            int TOTAL_A_PROCESAR = 0;
            int TOTAL_PROCESADAS = 0;

            List<solicitud_articulos> listaSolFuerzaCivil = ctx.solicitud_articulos.Where(s => s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_PEC ||
                 ((s.delegacion == 70 || s.delegacion == 68) ||
                 (s.delegacion == 147 || s.delegacion == 27 || s.delegacion == 26) ||
                 (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FUERZACIVIL && (s.delegacion != 103 || s.delegacion != 135)) ||
                 (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALGATAS) ||
                 (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALLERIA) ||
                 (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FESSP) ||
                 (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MARITIMO)
                 )).ToList();

            //List<string> folios = (List<string>)Session["ListaFolios"];
            //TOTAL_A_PROCESAR = folios.Count;
            //foreach (string folio in folios)
            //{
                //solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio) &&
                //   ((s.delegacion == 70 || s.delegacion == 68) ||
                //   (s.delegacion == 147 || s.delegacion == 27 || s.delegacion == 26) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FUERZACIVIL && (s.delegacion != 103 || s.delegacion != 135)) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALGATAS) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_CABALLERIA) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_FESSP) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_MARITIMO) ||
                //   (s.delegaciones.id_tipo_delegacion == ID_TIPODESTINO_PEC))).FirstOrDefault();

            DateTime fechaInicioPeriodo = new DateTime(2015,03,13);
            TOTAL_A_PROCESAR = listaSolFuerzaCivil.Count;
            foreach (solicitud_articulos solicitud in listaSolFuerzaCivil)
            {
                if (solicitud.fechaInicioPeriodo >= fechaInicioPeriodo)
                {
                    solicitud.solicita = "C. POL. GRACIELA CONTRERAS RIVERA";
                    solicitud.cargoOrgSolicita = "Jefa del Departamento de Recursos Materiales".ToUpper();

                    solicitud.reviso = "C. POL. REYNA DEL CARMEN MARCIAL COLORADO";
                    solicitud.cargoOrgRevisa = "Oficina de Abastecimiento".ToUpper();

                    solicitud.autorizo = "C. TTE. MIGUEL ÁNGEL DOMINGUEZ JASSO";
                    solicitud.cargoOrgAutoriza = "JEFE DE ESTADO MAYOR LOGÍSTICO";

                    solicitud.vobo = "C. SUBTTE. JUAN ABEL DÍAZ GARCÍA";
                    solicitud.cargoOrgVoBo = "JEFE DEL DEPARTAMENTO DE RECURSOS FINANCIEROS";

                    ctx.SaveChanges();
                    TOTAL_PROCESADAS++;
                }
               
            }
            GVSolicitudes.DataBind();
        }
        
    }
}