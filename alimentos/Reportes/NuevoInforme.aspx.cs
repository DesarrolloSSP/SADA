using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using DotNet.Highcharts.Options;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using System.Data.Entity.Infrastructure;

namespace alimentos.Reportes
{
    public partial class NuevoInforme : System.Web.UI.Page
    {
        int[] mesesDias = new int[] { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        string[] mesesNombre = new string[] { "", "ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO", "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE" };
        public enum Categorias
        {
            TOTAL = 0, ID_ABARROTE = 1, ID_CARNES = 2, ID_DESECHABLES = 3, ID_FRUTASYVERDURAS = 4, PLATILLOS = 5, AGUA = 9, TORTILLA = 10, TOTALARTICULOS = 6, TOTALARTICULOSPROV = 7
        }
        public enum TipoDatoAlmacenado
        {
            SOLICITUD = 0, DESTINO = 1, TIPO_DESTINO = 2
        }
        public enum TipoDatoPreciso
        {
            MAXIMO = 0, MINIMO = 1, PROMEDIO = 2
        }
        public enum TipoDeInforme
        {
            SOLICITUD = 1, DESTINO = 2, TIPO_DESTINO = 3, PROVEEDOR = 4, ALMACEN = 5, COMPLETO = 6, DEPENDENCIA = 7, FUNCION = 8, PROGRAMA = 9, ORGANIZACION = 10, SOLICITUD_SEGMENTO = 11
        }
        public enum TipoFiltro
        {
            NINGUNO = 0, DIA = 1, MES = 2, ANO = 3, PERIODO = 4
        }
        //OFICIO NO. SO/DA/SRM/ABAST/022/2017 - IMPLEMENTADO EL 17 DE FEBRERO DE 2017. SI, YA QUISIERA YO HABÉRMELO INVENTADO.
        // Modificar la cantidad de gramaje en la pierna de pollo congelada de .500 a .300 grs. a partir de la fecha. Con el fin de que los informes salgan con el costo real que se maneja con el proveedor (FECHA: 17/01/17)
        // PARA HACER ESTO, SE CONSIDERARÁN TODAS LAS SOLICITUDES CUYA FECHA DE INICIO DE PERIODO DE CONSUMO EMPIECEN O SEAN MAYORES A 17/01/17 EN LAS PIERNAS DE POLLO SE LES APLICARÁ GRAMAJE BRUTO (0.300). TODAS LAS DEMÁS, SERÁ UN VALOR FIJO DE 0.500.
        public DateTime FECHA_PIERNAS_POLLO = new DateTime(2017, 01, 17, 0, 0, 0);
        //NUEVA ACTUALIZACIÓN DE LAS PIERNAS DE POLLO. SE TOMARÁN COMO CUALQUIER OTRO ARTÍCULO EN LOS COSTEOS A PARTIR DEL DÍA 01/03/19 - OFICIO SO/DA/SRM/ABAST/0256/2019 (30/09/19)
        public DateTime NUEVA_FECHA_PIERNAS_POLLO = new DateTime(2019, 03, 01, 0, 0, 0);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                inicializarDefault();
            }
        }
        private void inicializarDefault()
        {
            ocultarFieldsets();
            iniciarDDLS();
            hfIdInforme.Value = Guid.NewGuid().ToString();
        }
        private void iniciarDDLS()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            List<cat_Funcion> listadoFuncion = ctx.cat_Funcion.ToList();
            ListItem item = new ListItem("- SELECCIONE -", "0");
            ddlFuncion.Items.Add(item);
            foreach (cat_Funcion funcion in listadoFuncion)
            {
                item = new ListItem(funcion.clave + " - " + funcion.descripcion, funcion.id.ToString());
                ddlFuncion.Items.Add(item);
            }
            ddlFuncion.DataBind();

            List<cat_Programa> listadoPrograma = ctx.cat_Programa.ToList();
            item = new ListItem("- SELECCIONE -", "0");
            ddlPrograma.Items.Add(item);
            foreach (cat_Programa programa in listadoPrograma)
            {
                item = new ListItem(programa.clave + " - " + programa.descripcion, programa.id.ToString());
                ddlPrograma.Items.Add(item);
            }
            ddlPrograma.DataBind();

            List<cat_Organizacion> listadoOrganizacion = ctx.cat_Organizacion.ToList();
            item = new ListItem("- SELECCIONE -", "0");
            ddlOrganizacion.Items.Add(item);
            foreach (cat_Organizacion org in listadoOrganizacion)
            {
                item = new ListItem(org.clave + " - " + org.descripcion, org.id.ToString());
                ddlOrganizacion.Items.Add(item);
            }
            ddlOrganizacion.DataBind();
        }
        private void ocultarFieldsets()
        {
            //Tipos de Informes
            FSSeccion_Solicitud.Visible = false;
            FSSeccion_Destino.Visible = false;
            lblDestinoSeleccionado.Text = "NINGUNO";
            hfIdDestino.Value = "0";

            FSSeccion_Tipo_Destino.Visible = false;
            FSSeccion_Proveedor.Visible = false;
            FSSeccion_Almacen.Visible = false;
            FSSeccion_Completo.Visible = false;
            FSSeccion_Dependencia.Visible = false;
            FSSeccion_Funcion.Visible = false;
            FSSeccion_Programa.Visible = false;
            FSSeccion_Organizacion.Visible = false;
            FSSeccion_SolicitudSegmento.Visible = false;
            //Filtrado
            FSSeccion_Filtros.Visible = false;
            txtFiltro_FechaInicio.Visible = false;
            txtFiltro_FechaFin.Visible = false;
            //Listados
            FSSeccion_Informacion.Visible = false;
            limpiarInformacion();
        }
        protected void ddl_TipoDeInforme_SelectedIndexChanged(object sender, EventArgs e)
        {
            int seleccion = Convert.ToInt32(ddl_TipoDeInforme.SelectedValue);
            ocultarFieldsets();
            switch (seleccion)
            {
                case (int)TipoDeInforme.SOLICITUD:
                    FSSeccion_Solicitud.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.SOLICITUD_SEGMENTO:
                    FSSeccion_SolicitudSegmento.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    txtBuscarSolSegFolio.Text = "";
                    ddlBuscarSolSegProveedor.Items.Clear();
                    alimentacionEntities ctx = new alimentacionEntities();
                    ddlBuscarSolSegProveedor.Items.Add(new ListItem("-SELECCIONE-", "0"));
                    foreach (cat_proveedores proveedor in ctx.cat_proveedores)
                    {
                        ddlBuscarSolSegProveedor.Items.Add(new ListItem(proveedor.nombre, proveedor.id.ToString()));
                    }
                    break;
                case (int)TipoDeInforme.DESTINO:
                    FSSeccion_Destino.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.TIPO_DESTINO:
                    FSSeccion_Tipo_Destino.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.PROVEEDOR:
                    FSSeccion_Proveedor.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.ALMACEN:
                    FSSeccion_Almacen.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.COMPLETO:
                    FSSeccion_Completo.Visible = true;
                    //FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.DEPENDENCIA:
                    FSSeccion_Dependencia.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.FUNCION:
                    FSSeccion_Funcion.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.PROGRAMA:
                    FSSeccion_Programa.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                case (int)TipoDeInforme.ORGANIZACION:
                    FSSeccion_Organizacion.Visible = true;
                    FSSeccion_Filtros.Visible = true;
                    break;
                default: break;
            }
            gvListadoGeneral.PageIndex = 0;
            gvListadoGeneral.PageIndex = 0;
            //Session["InformeSeleccionado"] = seleccion;
        }
        #region ##########--CONSULTAS--##########
        //MÉTODO UTILIZADO PARA OBTENER EL FACTOR DIVISORIO DE LA SOLICITUD, QUE REFLEJA LA CANTIDAD DE DÍAS PORCENTUALES QUE SE CONSUMIERON LOS ARTÍCULOS DE LA SOLICITUD, EN RELACIÓN
        //CON EL PERIODO DE CONSUMO Y EL PERIODO SOLICITADO DE TIEMPO PARA EL INFORME
        private decimal factorDivisorioSolicitud(solicitud_articulos solicitud, int idFiltroSeleccionado, out int diasPeriodo, out int diasUtilizados)
        {
            int dp = 0;
            int du = 0;
            decimal factorDivisorio = 0;
            try
            {
                alimentacionEntities ctx = new alimentacionEntities();
                //UN SWITCH PARA ELEGIR EL COMPORTAMIENTO Y LA CONSULTA DEPENDIENDO DEL TIPO DE FILTRO SELECCIONADO
                if (solicitud != null)
                {
                    DateTime FechaInicioConsumo = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                    DateTime FechaFinalConsumo = Convert.ToDateTime(solicitud.fechaFinPeriodo);
                    switch (idFiltroSeleccionado)
                    {
                        //Obtener la lista de artículos dinámicamente
                        case (int)TipoFiltro.NINGUNO:
                            {
                                factorDivisorio = 1;
                                TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                int diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                dp = diasTotalesConsumo;
                                du = diasTotalesConsumo;
                                break;
                            }
                        case (int)TipoFiltro.DIA:
                            {
                                DateTime fechaDia = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                if (fechaDia == FechaInicioConsumo && fechaDia == FechaFinalConsumo)
                                {
                                    factorDivisorio = 1;
                                    dp = 1;
                                    du = 1;
                                }
                                break;
                            }
                        case (int)TipoFiltro.MES:
                            {
                                DateTime fechaMes = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                int mesSeleccionado = fechaMes.Month;
                                int anoSeleccionado = fechaMes.Year;
                                if (FechaInicioConsumo.Month == mesSeleccionado && FechaInicioConsumo.Year == anoSeleccionado &&
                                    FechaFinalConsumo.Month == mesSeleccionado && FechaFinalConsumo.Year == anoSeleccionado)
                                {
                                    //La solicitud fue consumida dentro del mes seleccionado
                                    factorDivisorio = 1;

                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    int diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    dp = diasTotalesConsumo;
                                    du = diasTotalesConsumo;
                                }
                                else
                                {
                                    //Averiguar si la solicitud se empezó a consumir en el mes y año solicitado...
                                    if (FechaInicioConsumo.Month == mesSeleccionado && FechaInicioConsumo.Year == anoSeleccionado)
                                    {
                                        //...y se terminó de consumir en el mes siguiente o en enero del año siguiente
                                        if ((FechaFinalConsumo.Month == mesSeleccionado + 1 && FechaFinalConsumo.Year == anoSeleccionado) ||
                                            (FechaFinalConsumo.Month == 1 && FechaFinalConsumo.Year == anoSeleccionado + 1))
                                        {
                                            /*Anterior Forma, errónea*/
                                            //decimal diasDelMesABuscar = mesesDias[FechaInicioConsumo.Month];
                                            //decimal diaInicialConsumo = FechaInicioConsumo.Day;
                                            //decimal diasConsumoEnElMes = diasDelMesABuscar - diaInicialConsumo;
                                            //decimal diaFinalConsumo = FechaFinalConsumo.Day;
                                            //decimal diasConsumoTotales = diasConsumoEnElMes + diaFinalConsumo;
                                            //factorDivisorio = diasConsumoEnElMes / diasConsumoTotales;

                                            /*Nueva Forma - 25/09/15*/
                                            decimal diasDelMesABuscar = DateTime.DaysInMonth(anoSeleccionado, mesSeleccionado);
                                            decimal diaInicialConsumo = FechaInicioConsumo.Day;
                                            decimal diasConsumoEnElMes = (diasDelMesABuscar - diaInicialConsumo) + 1;
                                            TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                            decimal diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                            factorDivisorio = diasConsumoEnElMes / diasTotalesConsumo;

                                            dp = Convert.ToInt32(diasTotalesConsumo);
                                            du = Convert.ToInt32(diasConsumoEnElMes);
                                        }
                                    }
                                    else
                                    {
                                        //Si la solicitud empezó a consumirse en el mes anterior al solicitado o incluso en diciembre del año pasado...
                                        if ((FechaInicioConsumo.Month == mesSeleccionado - 1 && FechaInicioConsumo.Year == anoSeleccionado) ||
                                            (FechaInicioConsumo.Month == 12 && FechaInicioConsumo.Year == anoSeleccionado - 1))
                                        {
                                            //...pero terminó de consumirse en el mes buscado...
                                            if (FechaFinalConsumo.Month == mesSeleccionado && FechaFinalConsumo.Year == anoSeleccionado)
                                            {
                                                /*Anterior Forma, errónea*/
                                                //decimal diasDelMesAnterior = mesesDias[FechaInicioConsumo.Month];
                                                //decimal diasConsumoMesAnterior = diasDelMesAnterior - FechaInicioConsumo.Day;
                                                //decimal diasConsumoMesBuscado = FechaFinalConsumo.Day;
                                                //decimal diasConsumoTotales = diasConsumoMesAnterior + diasConsumoMesBuscado;
                                                //factorDivisorio = diasConsumoMesBuscado / diasConsumoTotales;

                                                /*Nueva Forma -  25/09/15*/
                                                decimal diasDelMesABuscar = DateTime.DaysInMonth(anoSeleccionado, mesSeleccionado);
                                                decimal diasConsumoEnElMes = FechaFinalConsumo.Day;
                                                TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                                decimal diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                                factorDivisorio = diasConsumoEnElMes / diasTotalesConsumo;

                                                dp = Convert.ToInt32(diasTotalesConsumo);
                                                du = Convert.ToInt32(diasConsumoEnElMes);
                                            }
                                            //...o su consumo excede el día último del mes...o del año siguiente
                                            else
                                            {
                                                if ((FechaFinalConsumo.Month == mesSeleccionado + 1 && FechaFinalConsumo.Year == anoSeleccionado) ||
                                                    (FechaFinalConsumo.Month == 1 && FechaFinalConsumo.Year == anoSeleccionado + 1))
                                                {
                                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                                    decimal diasConsumoTotales = fechaDiasConsumo.Days;
                                                    decimal diasDelMesABuscar = DateTime.DaysInMonth(anoSeleccionado, mesSeleccionado);
                                                    factorDivisorio = diasDelMesABuscar / diasConsumoTotales;

                                                    dp = Convert.ToInt32(diasConsumoTotales);
                                                    du = Convert.ToInt32(diasDelMesABuscar);
                                                }

                                            }
                                        }
                                    }
                                }
                                break;
                            }
                        case (int)TipoFiltro.ANO:
                            {
                                DateTime fechaAnio = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                int mesSeleccionado = fechaAnio.Month;
                                int anoSeleccionado = fechaAnio.Year;
                                if (FechaInicioConsumo.Year == anoSeleccionado && FechaFinalConsumo.Year == anoSeleccionado)
                                {
                                    //La solicitud fue consumida dentro del año seleccionado
                                    factorDivisorio = 1;
                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    int diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    dp = diasTotalesConsumo;
                                    du = diasTotalesConsumo;
                                }
                                else
                                {
                                    //Averiguar si la solicitud se empezó a consumir en el año solicitado...
                                    if (FechaInicioConsumo.Year == anoSeleccionado)
                                    {
                                        //...y se terminó de consumir en enero del año siguiente
                                        if (FechaFinalConsumo.Month == 1 && FechaFinalConsumo.Year == anoSeleccionado + 1)
                                        {
                                            decimal diasDelMesABuscar = mesesDias[FechaInicioConsumo.Month];
                                            decimal diaInicialConsumo = FechaInicioConsumo.Day;
                                            decimal diasConsumoEnElMes = diasDelMesABuscar - diaInicialConsumo;
                                            decimal diaFinalConsumo = FechaFinalConsumo.Day;
                                            decimal diasConsumoTotales = diasConsumoEnElMes + diaFinalConsumo;
                                            factorDivisorio = diasConsumoEnElMes / diasConsumoTotales;

                                            dp = Convert.ToInt32(diasConsumoTotales);
                                            du = Convert.ToInt32(diasConsumoEnElMes);
                                        }
                                    }
                                    else
                                    {
                                        //Si la solicitud empezó a consumirse en diciembre del año pasado...
                                        if (FechaInicioConsumo.Month == 12 && FechaInicioConsumo.Year == anoSeleccionado - 1)
                                        {
                                            //...pero terminó de consumirse en el año buscado
                                            if (FechaFinalConsumo.Year == anoSeleccionado)
                                            {
                                                decimal diasDelMesAnterior = mesesDias[FechaInicioConsumo.Month];
                                                decimal diasConsumoMesAnterior = diasDelMesAnterior - FechaInicioConsumo.Day;
                                                decimal diasConsumoMesBuscado = FechaFinalConsumo.Day;
                                                decimal diasConsumoTotales = diasConsumoMesAnterior + diasConsumoMesBuscado;
                                                factorDivisorio = diasConsumoMesBuscado / diasConsumoTotales;

                                                dp = Convert.ToInt32(diasConsumoTotales);
                                                du = Convert.ToInt32(diasConsumoMesBuscado);
                                            }
                                        }
                                    }
                                }
                                break;
                            }
                        case (int)TipoFiltro.PERIODO:
                            {
                                DateTime FechaInicioPeriodo = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                DateTime FechaFinalPeriodo = Convert.ToDateTime(txtFiltro_FechaFin.Text);
                                if (FechaInicioConsumo >= FechaInicioPeriodo && FechaFinalConsumo <= FechaFinalPeriodo)
                                {
                                    //Si está dentro del periodo de consulta el consumo, tenerlo en cuenta
                                    factorDivisorio = 1;
                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    int diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    dp = diasTotalesConsumo;
                                    du = diasTotalesConsumo;
                                }
                                else if (FechaInicioConsumo < FechaInicioPeriodo && FechaFinalConsumo > FechaFinalPeriodo)
                                {
                                    //Si el periodo de consumo es mas amplio que el periodo buscado, tomar en cuenta los días consumidos

                                    /*ANTERIOR*/
                                    //TimeSpan diferencia = FechaFinalConsumo - FechaInicioConsumo;
                                    //decimal totalDiasConsumo = diferencia.Days;
                                    //diferencia = FechaInicioPeriodo - FechaInicioConsumo;
                                    //decimal totalDiasAntes = diferencia.Days;
                                    //diferencia = FechaFinalConsumo - FechaFinalPeriodo;
                                    //decimal totalDiasDespues = diferencia.Days;
                                    //decimal diasFueraPeriodo = totalDiasAntes + totalDiasDespues;
                                    //decimal diasConsumoDentro = totalDiasConsumo - diasFueraPeriodo;
                                    //factorDivisorio = diasConsumoDentro / totalDiasConsumo;

                                    /*NUEVO-25/09/15*/
                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    decimal diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    TimeSpan fechaDiasPeriodoSolicitado = FechaFinalPeriodo - FechaInicioPeriodo;
                                    decimal diasTotalesPeriodo = fechaDiasPeriodoSolicitado.Days + 1;
                                    factorDivisorio = diasTotalesPeriodo / diasTotalesConsumo;

                                    dp = Convert.ToInt32(diasTotalesConsumo);
                                    du = Convert.ToInt32(diasTotalesPeriodo);
                                }
                                else if (FechaInicioConsumo <= FechaInicioPeriodo && FechaFinalConsumo <= FechaFinalPeriodo && FechaInicioConsumo < FechaFinalPeriodo && FechaFinalConsumo >= FechaInicioPeriodo)
                                {
                                    //Si el periodo de consumo empezó antes pero acaba dentro del margen buscado, no tomar en cuenta los días anteriores al periodo buscado

                                    /*ANTERIOR*/
                                    //TimeSpan diferencia = FechaFinalConsumo - FechaInicioConsumo;
                                    //decimal totalDiasConsumo = diferencia.Days;
                                    //diferencia = FechaInicioPeriodo - FechaInicioConsumo;
                                    //decimal totalDiasAntes = diferencia.Days;
                                    //decimal diasConsumoDentro = totalDiasConsumo - totalDiasAntes;
                                    //factorDivisorio = diasConsumoDentro / totalDiasConsumo;

                                    /*NUEVO-25/09/15*/
                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    decimal diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    TimeSpan fechaDiasAntesDelPeriodo = FechaInicioPeriodo - FechaInicioConsumo;
                                    decimal diasAntesDelPeriodo = fechaDiasAntesDelPeriodo.Days;
                                    decimal diasConsumoEnPeriodo = diasTotalesConsumo - diasAntesDelPeriodo;
                                    factorDivisorio = diasConsumoEnPeriodo / diasTotalesConsumo;

                                    dp = Convert.ToInt32(diasTotalesConsumo);
                                    du = Convert.ToInt32(diasConsumoEnPeriodo);
                                }
                                else if (FechaInicioConsumo >= FechaInicioPeriodo && FechaFinalConsumo >= FechaFinalPeriodo && FechaInicioConsumo <= FechaFinalPeriodo && FechaFinalConsumo > FechaInicioPeriodo)
                                {
                                    //Si el periodo de consumo empezó dentro del margen buscado, pero finalizó después del margen, no tomar en cuenta los días siguientes al periodo buscado
                                    /*ANTERIOR*/
                                    //TimeSpan diferencia = FechaFinalConsumo - FechaInicioConsumo;
                                    //decimal totalDiasConsumo = diferencia.Days;
                                    //diferencia = FechaFinalConsumo - FechaFinalPeriodo;
                                    //decimal totalDiasDespues = diferencia.Days;
                                    //decimal diasConsumoDentro = totalDiasConsumo - totalDiasDespues;
                                    //factorDivisorio = diasConsumoDentro / totalDiasConsumo;
                                    /*NUEVO-25/09/15*/
                                    TimeSpan fechaDiasConsumo = FechaFinalConsumo - FechaInicioConsumo;
                                    decimal diasTotalesConsumo = fechaDiasConsumo.Days + 1;
                                    TimeSpan fechaDiasDespuesDelPeriodo = FechaFinalConsumo - FechaFinalPeriodo;
                                    decimal diasAntesDelPeriodo = fechaDiasDespuesDelPeriodo.Days;
                                    decimal diasConsumoEnPeriodo = diasTotalesConsumo - diasAntesDelPeriodo;
                                    factorDivisorio = diasConsumoEnPeriodo / diasTotalesConsumo;

                                    dp = Convert.ToInt32(diasTotalesConsumo);
                                    du = Convert.ToInt32(diasConsumoEnPeriodo);
                                }
                                break;
                            }
                        default: break;
                    }
                }

                diasPeriodo = dp;
                diasUtilizados = du;
                return factorDivisorio;
                //return Math.Round(factorDivisorio, 2);
            }
            catch (Exception ex)
            {
                diasPeriodo = dp;
                diasUtilizados = du;
                return factorDivisorio;
            }
        }
        #endregion
        /************************************************************************************************************************************/
        #region ##########-- TIPOS DE INFORME --##########--
        #region -> SOLICITUDES
        protected void consultar_Solicitud()
        {
            int pierna; 
            if (!string.IsNullOrEmpty(txtFolioSolicitud.Text))
            {
                AdministrarMenus admonMenus = new AdministrarMenus();
                alimentacionEntities ctx = new alimentacionEntities();
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio == txtFolioSolicitud.Text).FirstOrDefault();
                if (solicitud != null)
                {
                    AdministrarEstatus admonEstatus = new AdministrarEstatus();
                    decimal[] cantidades = new decimal[20];
                    decimal cantidadTotalSolicitud = new decimal();
                    decimal totalArticulosSolicitud = 0;
                    decimal totalArticulosSolicitudConProv = 0;
                    bool tieneProveedores = true;
                    List<DatoListado> listaDatosListado = new List<DatoListado>();
                    List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
                    Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(Convert.ToDateTime(solicitud.fechaInicioPeriodo), Convert.ToDateTime(solicitud.fechaFinPeriodo), (int)TipoFiltro.NINGUNO);
                    if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                    {
                        Session["InfoEncabezado_General" + hfIdInforme.Value] = "ESTA SOLICITUD ES CONSIDERADA EN LOS INFORMES YA QUE TIENE EL ESTATUS DE: " + solicitud.tipoStatus.descipcion + " | <b>" + (solicitud.no_elementos + solicitud.elementos_comp).ToString() + " PERSONAS </b>";
                    }
                    else
                    {
                        Session["InfoEncabezado_General" + hfIdInforme.Value] = "ESTA SOLICITUD <H4>NO</H4> ES CONSIDERADA EN LOS INFORMES YA QUE TIENE EL ESTATUS DE: " + solicitud.tipoStatus.descipcion + " | <b>" + (solicitud.no_elementos + solicitud.elementos_comp).ToString() + " PERSONAS </b>";
                    }
                    //NAVEGANDO POR ARTÍCULO
                    int idSeleccionFiltro = 0;
                    int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
                    int dp;
                    int du;
                    decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                    if (factorDivisorio != 0)
                    {
                        List<solicitud_art_detail> listaArticulosSolicitud = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id).ToList();
                        totalArticulosSolicitud = listaArticulosSolicitud.Count;
                        List<solicitud_art_detail> listaArticulosSolicitudConProveedor = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id && a.idProveedorAsignado > 0).ToList();
                        totalArticulosSolicitudConProv = listaArticulosSolicitudConProveedor.Count;
                        tieneProveedores = totalArticulosSolicitud == totalArticulosSolicitudConProv;
                        List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();
                        foreach (solicitud_art_detail articuloSolicitud in listaArticulosSolicitud)
                        {
                            int idCategoriaArt = articuloSolicitud.cat_licitacion.idtipocategoria.Value;
                            decimal totalArticulo = 0;
                            string txtMsj = "";
                            if (!IDCategoriasNoSurtidas.Contains(idCategoriaArt))
                            {
                                decimal cantidadSolicitada = articuloSolicitud.cantidad != null ? (decimal)articuloSolicitud.cantidad : 0;
                                decimal precioUnitario = articuloSolicitud.cat_licitacion.precio != null ? (decimal)articuloSolicitud.cat_licitacion.precio : 0;
                                if (articuloSolicitud.cat_licitacion.descripcion == "PIERNA DE POLLO C/MUSLO FRESCO")
                                {
                                    precioUnitario = (decimal)11.1725; 
                                }
                                if (articuloSolicitud.cat_licitacion.descripcion == "PIERNA DE POLLO C/MUSLO CONGELADO")
                                {
                                    precioUnitario = (decimal)10.428;
                                }
                                totalArticulo = cantidadSolicitada * precioUnitario;
                                //Considerar la pend$%&da de las piernas con muslo frescas y congeladas....esas se multiplican por el gramaje 05/03/15
                                //if (articuloSolicitud.id_art_lic == 431 || articuloSolicitud.id_art_lic == 432 || articuloSolicitud.id_art_lic == 1521 || articuloSolicitud.id_art_lic == 1522 || )
                                //if (admonMenus.piernasDePolloInforme((int)articuloSolicitud.id_art_lic))
                                //{
                                //    decimal gramajeEnBruto = 0;
                                //    if (admonMenus.piernasDePolloCongeladasInforme((int)articuloSolicitud.id_art_lic) && solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                //    {
                                //        gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                //    }
                                //    else
                                //    {
                                //        gramajeEnBruto = Convert.ToDecimal(0.5);
                                //    }
                                //    totalArticulo = totalArticulo * gramajeEnBruto;
                                //}

                                //NUEVA ACTUALIZACIÓN DE LAS PIERNAS DE POLLO. SE TOMARÁN COMO CUALQUIER OTRO ARTÍCULO EN LOS COSTEOS A PARTIR DEL DÍA 01/03/19 - OFICIO SO/DA/SRM/ABAST/0256/2019 (30/09/19)
                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                                {
                                    //ACTUALIZACIÓN DE LAS PIERNAS DE POLLO. 17/01/17
                                    decimal gramajeEnBruto = 0;
                                    if (admonMenus.piernasDePolloFrescaInforme((int)articuloSolicitud.id_art_lic))
                                    {
                                        gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                        totalArticulo = totalArticulo * gramajeEnBruto;
                                    }
                                    else if (admonMenus.piernasDePolloCongeladasInforme((int)articuloSolicitud.id_art_lic))
                                    {
                                        if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                        {
                                            gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                        }
                                        else
                                        {
                                            gramajeEnBruto = Convert.ToDecimal(0.5);
                                        }
                                        totalArticulo = totalArticulo * gramajeEnBruto;
                                    }
                                }
                                totalArticulo = totalArticulo * factorDivisorio;
                                switch (articuloSolicitud.cat_licitacion.idtipocategoria)
                                {
                                    case (int)Categorias.ID_ABARROTE:
                                        cantidades[(int)Categorias.ID_ABARROTE] += totalArticulo;
                                        break;
                                    case (int)Categorias.ID_CARNES:                    
                                        cantidades[(int)Categorias.ID_CARNES] += totalArticulo;
                                        break;
                                    case (int)Categorias.ID_FRUTASYVERDURAS:
                                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += totalArticulo;
                                        break;
                                    case (int)Categorias.ID_DESECHABLES:
                                        cantidades[(int)Categorias.ID_DESECHABLES] += totalArticulo;
                                        break;
                                    case (int)Categorias.PLATILLOS:
                                        cantidades[(int)Categorias.PLATILLOS] += totalArticulo;
                                        break;
                                    case (int)Categorias.AGUA:
                                        cantidades[(int)Categorias.AGUA] += totalArticulo;
                                        break;
                                    case (int)Categorias.TORTILLA:
                                        cantidades[(int)Categorias.TORTILLA] += totalArticulo;
                                        break;
                                    default: break;
                                }
                            }
                            else
                            {
                                txtMsj = $"<b>ARTÍCULO NO CONSIDERADO</b><br />";
                            }

                            //Llenar datos del Listado (En este caso, de ARTÍCULOS)
                            DatoListado itemListado = new DatoListado();
                            itemListado.idItem = articuloSolicitud.id;
                            itemListado.DescripcionItem = txtMsj;
                            itemListado.DescripcionItem += articuloSolicitud.cat_licitacion.descripcion.ToUpper() + ((bool)articuloSolicitud.cat_licitacion.esLicitado ? "" : " | NO LICITADO*") +
                                 " | " + articuloSolicitud.cantidad + " " + articuloSolicitud.cat_licitacion.medida.unidad_medida + "(S)" +
                                 (!tieneProveedores ? "" : " | " + articuloSolicitud.cat_proveedores.nombre.ToUpper());
                            itemListado.CantidadItem = totalArticulo;
                            itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.SOLICITUD;
                            listaDatosListado.Add(itemListado);

                            cantidadTotalSolicitud += totalArticulo;

                            if (tieneProveedores)
                            {
                                DatoProveedorCorto proveedor = listaDatosProveedores.Find(ldp => ldp.idItemProv == articuloSolicitud.idProveedorAsignado);
                                if (proveedor == null)
                                {
                                    DatoProveedorCorto nuevoProveedor = new DatoProveedorCorto();
                                    nuevoProveedor.idItemProv = (int)articuloSolicitud.idProveedorAsignado;
                                    nuevoProveedor.DescripcionItemProv = articuloSolicitud.cat_proveedores.nombre;
                                    nuevoProveedor.TotalArticulos = 1;
                                    nuevoProveedor.PorcentajeSolicitado = 0;
                                    nuevoProveedor.CantidadItemProv = totalArticulo;
                                    listaDatosProveedores.Add(nuevoProveedor);
                                }
                                else
                                {
                                    DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == articuloSolicitud.idProveedorAsignado);
                                    proveedorActualizado.TotalArticulos++;
                                    proveedorActualizado.CantidadItemProv += totalArticulo;
                                    listaDatosProveedores.Remove(proveedor);
                                    listaDatosProveedores.Add(proveedorActualizado);
                                }
                            }
                            totalArticulo = 0;
                        }
                    }
                    cantidades[(int)Categorias.TOTALARTICULOS] = totalArticulosSolicitud;
                    cantidades[(int)Categorias.TOTALARTICULOSPROV] = totalArticulosSolicitudConProv;
                    cantidades[(int)Categorias.TOTAL] = cantidadTotalSolicitud;
                    Session["DatosResumen" + hfIdInforme.Value] = cantidades;
                    Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
                    foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
                    {
                        datoProveedor.PorcentajeSolicitado = (datoProveedor.TotalArticulos / totalArticulosSolicitud);
                    }
                    Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
                    generarDatosPrecisos(listaDatosListado);
                    llenadoInformacion();
                }
            }
        }
        #endregion
        #region -> DESTINOS
        protected void consultar_Destino()
        {
            try
            {
                int idDestino = 0;
                int.TryParse(hfIdDestino.Value, out idDestino);
                if (idDestino != 0)
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    AdministrarEstatus admonEstatus = new AdministrarEstatus();
                    AdministrarMenus admonMenus = new AdministrarMenus();
                    decimal[] cantidades = new decimal[20];
                    decimal cantidadTotal = new decimal();
                    decimal cantidadDestino = new decimal();
                    decimal cantidadTotalSolicitud = new decimal();
                    decimal cantidadSA = new decimal();
                    decimal cantidadSC = new decimal();
                    decimal cantidadSFV = new decimal();
                    decimal cantidadSD = new decimal();
                    decimal cantidadSP = new decimal();
                    decimal cantidadSAg = new decimal();
                    decimal cantidadSTo = new decimal();

                    int totalArticulosSolicitud = 0;
                    int totalArticulosSolicitudConProv = 0;
                    int articulosTotalesDestino = 0;
                    int articulosTotalesDestinoProveedor = 0;
                    int idSeleccionFiltro = 0;
                    int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
                    DateTime fechaInicialSolicitud = DateTime.Now;
                    DateTime fechaFinalSolicitud = new DateTime();
                    List<DatoListado> listaDatosListado = new List<DatoListado>();
                    List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
                    delegaciones destino = ctx.delegaciones.Find(idDestino);
                    if (destino != null)
                    {
                        Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DEL DESTINO: '" + destino.delegacion.ToUpper() + "'";
                        List<solicitud_articulos> listaSolicitudes = new List<solicitud_articulos>();
                        switch (idSeleccionFiltro)
                        {
                            case (int)TipoFiltro.NINGUNO:
                                {
                                    listaSolicitudes = ctx.solicitud_articulos.Where(s => s.delegacion == destino.iddelegacion && !s.folio.Contains("-R")).ToList();
                                }
                                break;
                            case (int)TipoFiltro.MES:
                                {
                                    DateTime fechaMes = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                    int mesSeleccionado = fechaMes.Month;
                                    int anoSeleccionado = fechaMes.Year;
                                    listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && ((s.fechaFinPeriodo.Value.Month == mesSeleccionado && s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Month == mesSeleccionado && s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
                                }
                                break;
                            case (int)TipoFiltro.ANO:
                                {
                                    DateTime fechaanio = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                    int anoSeleccionado = fechaanio.Year;
                                    listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && ((s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
                                }
                                break;
                            case (int)TipoFiltro.PERIODO:
                                {
                                    DateTime FechaInicioPeriodo = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                    DateTime FechaFinalPeriodo = Convert.ToDateTime(txtFiltro_FechaFin.Text);
                                    listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && (
                                                                                    (s.fechaFinPeriodo >= FechaInicioPeriodo && s.fechaFinPeriodo <= FechaFinalPeriodo) ||
                                                                                    (s.fechaInicioPeriodo >= FechaInicioPeriodo && s.fechaFinPeriodo <= FechaFinalPeriodo) ||
                                                                                    (s.fechaInicioPeriodo <= FechaInicioPeriodo && s.fechaFinPeriodo >= FechaFinalPeriodo))).ToList();
                                }
                                break;
                        }

                        //NAVEGANDO POR SOLICITUD
                        foreach (solicitud_articulos solicitud in listaSolicitudes)
                        {
                            List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();

                            if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                            {
                                int dp;
                                int du;
                                decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                                if (factorDivisorio != 0)
                                {
                                    if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
                                        fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                                    if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
                                        fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);


                                    totalArticulosSolicitud = solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    //msj
                                    string txtMsj = IDCategoriasNoSurtidas.Count > 0 ? "<b>ENTREGADA INCOMPLETA</b><br />" : "";
                                    if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                                    {
                                        cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                                                                                                                                        (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963) && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                        //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
                                        if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                            cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                        else
                                        {
                                            decimal gramajeFijo = Convert.ToDecimal(0.5);
                                            cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
                                        }
                                    }
                                    else
                                    {
                                        cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    }

                                    cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    cantidadSP = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.PLATILLOS && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    cantidadSAg = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.AGUA && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                    cantidadSTo = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.TORTILLA && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                    cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD + cantidadSP + cantidadSAg + cantidadSTo);
                                    cantidadDestino += cantidadTotalSolicitud;

                                    cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
                                    cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
                                    cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
                                    cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;
                                    cantidades[(int)Categorias.PLATILLOS] += cantidadSP;
                                    cantidades[(int)Categorias.AGUA] += cantidadSAg;
                                    cantidades[(int)Categorias.TORTILLA] += cantidadSTo;

                                    if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
                                    {
                                        int cantidadProvSol = 0;
                                        List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
                                        foreach (cat_proveedores proveedor in listaProveedores)
                                        {
                                            DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
                                            if (dpc == null)
                                            {
                                                DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                                nuevoDP.idItemProv = proveedor.id;
                                                nuevoDP.DescripcionItemProv = proveedor.nombre;
                                                cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id && s.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(s.cat_licitacion.idtipocategoria.Value)).Count();
                                                nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id && s.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(s.cat_licitacion.idtipocategoria.Value)).Count();
                                                nuevoDP.PorcentajeSolicitado = 0;
                                                nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                listaDatosProveedores.Add(nuevoDP);
                                            }
                                            else
                                            {
                                                cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id && s.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(s.cat_licitacion.idtipocategoria.Value)).Count();
                                                dpc.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id && s.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(s.cat_licitacion.idtipocategoria.Value)).Count();
                                                dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                        if (dpc == null)
                                        {
                                            DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                            nuevoDP.idItemProv = -1;
                                            nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
                                            nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null && s.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(s.cat_licitacion.idtipocategoria.Value)).Count();
                                            nuevoDP.PorcentajeSolicitado = 0;
                                            nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                            nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                            listaDatosProveedores.Add(nuevoDP);
                                        }
                                        else
                                        {
                                            DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                            proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
                                            proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                            proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && a.cat_licitacion.idtipocategoria.HasValue && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                            listaDatosProveedores.Remove(dpc);
                                            listaDatosProveedores.Add(proveedorActualizado);
                                        }
                                    }
                                    cantidadTotal += cantidadTotalSolicitud;
                                    articulosTotalesDestino += totalArticulosSolicitud;
                                    articulosTotalesDestinoProveedor += totalArticulosSolicitudConProv;
                                    //Llenar datos del Listado (En este caso, de SOLICITUD)
                                    DatoListado itemListado = new DatoListado();
                                    itemListado.idItem = solicitud.id;
                                    itemListado.DescripcionItem = txtMsj + "FOLIO SOLICITUD: " + solicitud.folio + "  |  " + solicitud.periodo_consumo.ToUpper();
                                    itemListado.CantidadItem = cantidadTotalSolicitud;
                                    itemListado.TotalArticulos = totalArticulosSolicitud;
                                    itemListado.SubCantidadA = cantidadSA;
                                    itemListado.SubCantidadC = cantidadSC;
                                    itemListado.SubCantidadFV = cantidadSFV;
                                    itemListado.SubCantidadD = cantidadSD;
                                    itemListado.SubCantidadP = cantidadSP;
                                    itemListado.SubCantidadAg = cantidadSAg;
                                    itemListado.SubCantidadTo = cantidadSTo;
                                    itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.SOLICITUD;
                                    listaDatosListado.Add(itemListado);
                                }
                                //else
                                //{
                                //    //AQUÍ NO DEBERÍA ENTRAR JAMÁS?
                                //    string x = "NO MANCHES";
                                //}


                            }
                            else
                            {
                                string s = "No considerada";
                                //lblDumbC.Text = "NO CONSIDERADA - FOLIO: " + solicitud.folio + " " + solicitud.solicitud_art_details.Count +  " <br />";
                            }
                        }
                    }

                    Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
                    foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
                    {
                        datoProveedor.PorcentajeSolicitado = (Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesDestino));
                    }
                    cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesDestino;
                    cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesDestinoProveedor;
                    cantidades[(int)Categorias.TOTAL] = cantidadTotal;
                    Session["DatosResumen" + hfIdInforme.Value] = cantidades;
                    Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
                    Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
                    generarDatosPrecisos(listaDatosListado);
                    llenadoInformacion();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }

        }
        protected void ddlDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idDestinoSeleccionado = Convert.ToInt32(((DropDownList)sender).SelectedValue);
            if (idDestinoSeleccionado != 0)
            {
                alimentacionEntities ctx = new alimentacionEntities();
                delegaciones destinoSelecciondo = ctx.delegaciones.Find(idDestinoSeleccionado);
                if (destinoSelecciondo != null)
                {
                    lblDestinoSeleccionado.Text = destinoSelecciondo.delegacion.ToUpper();
                }
            }
            else
            {
                lblDestinoSeleccionado.Text = "NINGUNO";
            }
            hfIdDestino.Value = idDestinoSeleccionado.ToString();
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
            gvDestinos.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gvDestinos_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gvDestinos, e.Row, this, "ddlSelector");
            }
        }
        protected void gvDestinos_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            if (gvDestinos.Rows.Count == 0 && gvDestinos.PageIndex != 0)
            {
                gvDestinos.PageIndex--;
            }
        }
        protected void gvDestinos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("SeleccionarDestino"))
            {
                int numFila = 0;
                if (int.TryParse(e.CommandArgument.ToString(), out numFila))
                {
                    int idDestinoSeleccionado = 0;
                    if (int.TryParse(gvDestinos.DataKeys[numFila].Value.ToString(), out idDestinoSeleccionado))
                    {
                        alimentacionEntities ctx = new alimentacionEntities();
                        delegaciones destinoSeleccionado = ctx.delegaciones.Find(idDestinoSeleccionado);
                        if (destinoSeleccionado != null)
                        {
                            lblDestinoSeleccionado.Text = destinoSeleccionado.delegacion.ToUpper();
                            hfIdDestino.Value = idDestinoSeleccionado.ToString();
                        }
                    }

                }

            }
        }
        protected void imgBtnCancelarDestino_Click(object sender, ImageClickEventArgs e)
        {
            lblDestinoSeleccionado.Text = "NINGUNO";
            hfIdDestino.Value = "0";
        }
        #endregion
        #region -> TIPO DE DESTINO
        protected void consultar_TipoDestino()
        {
            try
            {
                int idTipoDestino = Convert.ToInt32(ddl_TipoDestino.SelectedValue);
                if (idTipoDestino != 0)
                {

                    alimentacionEntities ctx = new alimentacionEntities();
                    AdministrarEstatus admonEstatus = new AdministrarEstatus();
                    AdministrarMenus admonMenus = new AdministrarMenus();
                    decimal[] cantidades = new decimal[20];
                    decimal cantidadTotal = new decimal();
                    decimal cantidadDestino = new decimal();
                    decimal cantidadDestinoA = new decimal();
                    decimal cantidadDestinoC = new decimal();
                    decimal cantidadDestinoFV = new decimal();
                    decimal cantidadDestinoD = new decimal();
                    decimal cantidadDestinoP = new decimal();
                    decimal cantidadDestinoAg = new decimal();
                    decimal cantidadDestinoTo = new decimal();

                    decimal cantidadSA = new decimal();
                    decimal cantidadSC = new decimal();
                    decimal cantidadSFV = new decimal();
                    decimal cantidadSD = new decimal();
                    decimal cantidadSP = new decimal();

                    decimal cantidadSAg = new decimal();
                    decimal cantidadSTo = new decimal();

                    decimal cantidadTotalSolicitud = new decimal();
                    int totalArticulosSolicitud = 0;
                    int totalArticulosSolicitudConProv = 0;
                    int articulosTotalesTipoDestino = 0;
                    int articulosTotalesTipoDestinoProveedor = 0;
                    int articulosTotalesDestino = 0;
                    int idSeleccionFiltro = 0;
                    int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
                    int cuentas = 0;
                    DateTime fechaInicialSolicitud = DateTime.Now;
                    DateTime fechaFinalSolicitud = new DateTime();
                    List<DatoListado> listaDatosListado = new List<DatoListado>();
                    List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
                    tipo_delegacion tipoDestino = ctx.tipo_delegacion.Find(idTipoDestino);
                    if (tipoDestino != null)
                    {
                        Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DEL TIPO DE DESTINO: '" + tipoDestino.tipo.ToUpper() + "'";
                        //NAVEGANDO POR DESTINO
                        List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.id_tipo_delegacion == idTipoDestino).OrderBy(d => d.delegacion).ToList();
                        foreach (delegaciones destino in listaDestinos)
                        {
                            List<solicitud_articulos> listaSolicitudes = new List<solicitud_articulos>();
                            switch (idSeleccionFiltro)
                            {
                                case (int)TipoFiltro.NINGUNO:
                                    {
                                        listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
                                    }
                                    break;
                                case (int)TipoFiltro.MES:
                                    {
                                        DateTime fechaMes = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                        int mesSeleccionado = fechaMes.Month;
                                        int anoSeleccionado = fechaMes.Year;
                                        listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && ((s.fechaFinPeriodo.Value.Month == mesSeleccionado && s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Month == mesSeleccionado && s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
                                    }
                                    break;
                                case (int)TipoFiltro.ANO:
                                    {
                                        DateTime fechaanio = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                        int anoSeleccionado = fechaanio.Year;
                                        listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && ((s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
                                    }
                                    break;
                                case (int)TipoFiltro.PERIODO:
                                    {
                                        DateTime FechaInicioPeriodo = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                                        DateTime FechaFinalPeriodo = Convert.ToDateTime(txtFiltro_FechaFin.Text);
                                        listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && (s.delegacion == destino.iddelegacion) && (
                                                                                        (s.fechaFinPeriodo >= FechaInicioPeriodo && s.fechaFinPeriodo <= FechaFinalPeriodo) ||
                                                                                        (s.fechaInicioPeriodo >= FechaInicioPeriodo && s.fechaFinPeriodo <= FechaFinalPeriodo) ||
                                                                                        (s.fechaInicioPeriodo <= FechaInicioPeriodo && s.fechaFinPeriodo >= FechaFinalPeriodo))).ToList();
                                    }
                                    break;
                            }
                            //NAVEGANDO POR SOLICITUD
                            int SolicitudesIncompletas = 0;
                            foreach (solicitud_articulos solicitud in listaSolicitudes)
                            {
                                List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();
                                if (IDCategoriasNoSurtidas.Count > 0)
                                    SolicitudesIncompletas++;
                                if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                                {
                                    int dp;
                                    int du;
                                    decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                                    if (factorDivisorio != 0)
                                    {
                                        if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
                                            fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                                        if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
                                            fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);


                                        totalArticulosSolicitud = solicitud.solicitud_art_details.Where(a => !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                        totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                        //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                        //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                        //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                                        {
                                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                                                                                                    (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                            //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
                                            cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                            //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
                                            if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                            else
                                            {
                                                decimal gramajeFijo = Convert.ToDecimal(0.5);
                                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
                                            }
                                        }
                                        else
                                        {
                                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        }

                                        cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSP = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.PLATILLOS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        cantidadSAg = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.AGUA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSTo = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.TORTILLA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD + cantidadSP + cantidadSAg + cantidadSTo);
                                        cantidadDestino += cantidadTotalSolicitud;

                                        cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
                                        cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
                                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
                                        cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;
                                        cantidades[(int)Categorias.PLATILLOS] += cantidadSP;
                                        cantidades[(int)Categorias.AGUA] += cantidadSAg;
                                        cantidades[(int)Categorias.TORTILLA] += cantidadSTo;

                                        cantidadDestinoA += cantidadSA;
                                        cantidadDestinoC += cantidadSC;
                                        cantidadDestinoFV += cantidadSFV;
                                        cantidadDestinoD += cantidadSD;
                                        cantidadDestinoP += cantidadSP;
                                        cantidadDestinoAg += cantidadSAg;
                                        cantidadDestinoTo += cantidadSTo;

                                        if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
                                        {
                                            int cantidadProvSol = 0;
                                            List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
                                            foreach (cat_proveedores proveedor in listaProveedores)
                                            {
                                                DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
                                                if (dpc == null)
                                                {
                                                    DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                                    nuevoDP.idItemProv = proveedor.id;
                                                    nuevoDP.DescripcionItemProv = proveedor.nombre;
                                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    nuevoDP.PorcentajeSolicitado = 0;
                                                    nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                    nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                    listaDatosProveedores.Add(nuevoDP);
                                                }
                                                else
                                                {
                                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    dpc.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                }
                                            }
                                            //if (totalArticulosSolicitud != cantidadProvSol)
                                            //{
                                            //    //HAY UN ERROR
                                            //    string x = "ERROR CHAVO";
                                            //}
                                        }
                                        else
                                        {
                                            cuentas++;
                                            DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                            if (dpc == null)
                                            {
                                                DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                                nuevoDP.idItemProv = -1;
                                                nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
                                                nuevoDP.ListaSolicitudesNoAsignadas = $"{solicitud.folio}|";
                                                nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                nuevoDP.PorcentajeSolicitado = 0;
                                                nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                listaDatosProveedores.Add(nuevoDP);
                                            }
                                            else
                                            {
                                                DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                                if (!proveedorActualizado.ListaSolicitudesNoAsignadas.Contains(solicitud.folio))
                                                {
                                                    if (cuentas % 4 == 0)
                                                    {
                                                        proveedorActualizado.ListaSolicitudesNoAsignadas += $"{solicitud.folio}|<br />";
                                                    }
                                                    else
                                                    {
                                                        proveedorActualizado.ListaSolicitudesNoAsignadas += $"{solicitud.folio}|";
                                                    }
                                                }
                                                proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                listaDatosProveedores.Remove(dpc);
                                                listaDatosProveedores.Add(proveedorActualizado);
                                            }
                                        }
                                    }
                                    //else
                                    //{
                                    //    //AQUÍ NO DEBERÍA ENTRAR JAMÁS?
                                    //    string x = "NO MANCHES";
                                    //}
                                }
                                else
                                {
                                    string s = "No considerada";
                                    //lblDumbC.Text = "NO CONSIDERADA - FOLIO: " + solicitud.folio + " " + solicitud.solicitud_art_details.Count +  " <br />";
                                }
                                cantidadTotal += cantidadTotalSolicitud;
                                articulosTotalesTipoDestino += totalArticulosSolicitud;
                                articulosTotalesDestino += totalArticulosSolicitud;
                                articulosTotalesTipoDestinoProveedor += totalArticulosSolicitudConProv;
                                cantidadTotalSolicitud = 0;
                                totalArticulosSolicitud = 0;
                                totalArticulosSolicitudConProv = 0;
                            }
                            //Llenar datos del Listado (En este caso, de DESTINO)
                            DatoListado itemListado = new DatoListado();
                            itemListado.idItem = destino.iddelegacion;
                            string mt = SolicitudesIncompletas > 0 ? $"<b>PRESENTA {SolicitudesIncompletas} SOLICITUDES INCOMPLETAS<br /></b>" : "";
                            string msjTxt = $"{mt}{destino.delegacion}";
                            itemListado.DescripcionItem = msjTxt;
                            itemListado.TotalArticulos = articulosTotalesDestino;
                            itemListado.CantidadItem = cantidadDestino;
                            itemListado.SubCantidadA = cantidadDestinoA;
                            itemListado.SubCantidadC = cantidadDestinoC;
                            itemListado.SubCantidadFV = cantidadDestinoFV;
                            itemListado.SubCantidadD = cantidadDestinoD;
                            itemListado.SubCantidadP = cantidadDestinoP;
                            itemListado.SubCantidadAg = cantidadDestinoAg;
                            itemListado.SubCantidadTo = cantidadDestinoTo;

                            itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
                            listaDatosListado.Add(itemListado);
                            cantidadDestino = 0;
                            cantidadDestinoA = 0;
                            cantidadDestinoC = 0;
                            cantidadDestinoFV = 0;
                            cantidadDestinoD = 0;
                            cantidadDestinoP = 0;
                            cantidadDestinoAg = 0;
                            cantidadDestinoTo = 0;
                            articulosTotalesDestino = 0;
                        }
                        //Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
                        Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
                    }
                    foreach (DatoProveedorCorto dpc in listaDatosProveedores)
                    {
                        dpc.PorcentajeSolicitado = Convert.ToDecimal(dpc.TotalArticulos) / Convert.ToDecimal(articulosTotalesTipoDestino);
                    }
                    cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesTipoDestino;
                    cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesTipoDestinoProveedor;
                    cantidades[(int)Categorias.TOTAL] = cantidadTotal;
                    Session["DatosResumen" + hfIdInforme.Value] = cantidades;
                    Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
                    Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
                    generarDatosPrecisos(listaDatosListado);
                    llenadoInformacion();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
        }
        //protected void consultar_TipoDestino()
        //{
        //    int idTipoDestino = Convert.ToInt32(ddl_TipoDestino.SelectedValue);
        //    if (idTipoDestino != 0)
        //    {
        //        alimentacionEntities ctx = new alimentacionEntities();
        //        AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //        AdministrarMenus admonMenus = new AdministrarMenus();
        //        decimal[] cantidades = new decimal[5];
        //        decimal cantidadTotal = new decimal();
        //        decimal cantidadDestino = new decimal();
        //        decimal cantidadDestinoA = new decimal();
        //        decimal cantidadDestinoC = new decimal();
        //        decimal cantidadDestinoFV = new decimal();
        //        decimal cantidadDestinoD = new decimal();
        //        decimal cantidadTotalSolicitud = new decimal();
        //        decimal totalArticulosSolicitud = 0;
        //        decimal totalArticulosSolicitudConProv = 0;
        //        decimal articulosTotalesTipoDestino = 0;
        //        int idSeleccionFiltro = 0;
        //        DateTime fechaInicialSolicitud = DateTime.Now;
        //        DateTime fechaFinalSolicitud = new DateTime();
        //        bool tieneProveedores = true;
        //        List<DatoListado> listaDatosListado = new List<DatoListado>();
        //        List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
        //        tipo_delegacion tipoDestino = ctx.tipo_delegacion.Find(idTipoDestino);
        //        if (tipoDestino != null)
        //        {
        //            //NAVEGANDO POR DESTINO
        //            List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.id_tipo_delegacion == idTipoDestino).OrderBy(d => d.delegacion).ToList();
        //            foreach (delegaciones destino in listaDestinos)
        //            {
        //                //NAVEGANDO POR SOLICITUD
        //                List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => s.delegacion == destino.iddelegacion).ToList();
        //                foreach (solicitud_articulos solicitud in listaSolicitudes)
        //                {
        //                    if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                    {
        //                        int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //                        int dp;
        //                        int du;
        //                        decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                        if (factorDivisorio != 0)
        //                        {
        //                            if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                                fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                            if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                                fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);
        //                            List<solicitud_art_detail> listaArticulosSolicitud = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id).ToList();
        //                            totalArticulosSolicitud = listaArticulosSolicitud.Count;
        //                            List<solicitud_art_detail> listaArticulosSolicitudConProveedor = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id && a.idProveedorAsignado > 0).ToList();
        //                            totalArticulosSolicitudConProv = listaArticulosSolicitudConProveedor.Count;
        //                            tieneProveedores = totalArticulosSolicitud == totalArticulosSolicitudConProv;
        //                            //NAVEGANDO POR ARTÍCULO
        //                            foreach (solicitud_art_detail articuloSolicitud in listaArticulosSolicitud)
        //                            {
        //                                decimal cantidadSolicitada = articuloSolicitud.cantidad != null ? (decimal)articuloSolicitud.cantidad : 0;
        //                                decimal precioUnitario = articuloSolicitud.cat_licitacion.precio != null ? (decimal)articuloSolicitud.cat_licitacion.precio : 0;
        //                                decimal totalArticulo = cantidadSolicitada * precioUnitario;
        //                                //Considerar la pend$%&da de las piernas con muslo frescas y congeladas....esas se multiplican por el gramaje 05/03/15
        //                                if (admonMenus.piernasDePolloInforme((int)articuloSolicitud.id_art_lic))
        //                                {
        //                                    decimal gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
        //                                    totalArticulo = totalArticulo * gramajeEnBruto;
        //                                }
        //                                totalArticulo = totalArticulo * factorDivisorio;
        //                                switch (articuloSolicitud.cat_licitacion.idtipocategoria)
        //                                {
        //                                    case (int)Categorias.ID_ABARROTE:
        //                                        cantidades[(int)Categorias.ID_ABARROTE] += totalArticulo;
        //                                        cantidadDestinoA += totalArticulo;
        //                                        break;
        //                                    case (int)Categorias.ID_CARNES:
        //                                        cantidades[(int)Categorias.ID_CARNES] += totalArticulo;
        //                                        cantidadDestinoC += totalArticulo;
        //                                        break;
        //                                    case (int)Categorias.ID_FRUTASYVERDURAS:
        //                                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += totalArticulo;
        //                                        cantidadDestinoFV += totalArticulo;
        //                                        break;
        //                                    case (int)Categorias.ID_DESECHABLES:
        //                                        cantidades[(int)Categorias.ID_DESECHABLES] += totalArticulo;
        //                                        cantidadDestinoD += totalArticulo;
        //                                        break;
        //                                    default: break;
        //                                }
        //                                cantidadTotalSolicitud += totalArticulo;

        //                                if (tieneProveedores)
        //                                {
        //                                    DatoProveedorCorto proveedor = listaDatosProveedores.Find(ldp => ldp.idItemProv == articuloSolicitud.idProveedorAsignado);
        //                                    if (proveedor == null)
        //                                    {
        //                                        DatoProveedorCorto nuevoProveedor = new DatoProveedorCorto();
        //                                        nuevoProveedor.idItemProv = (int)articuloSolicitud.idProveedorAsignado;
        //                                        nuevoProveedor.DescripcionItemProv = articuloSolicitud.cat_proveedores.nombre;
        //                                        nuevoProveedor.TotalArticulos = 1;
        //                                        nuevoProveedor.PorcentajeSolicitado = 0;
        //                                        nuevoProveedor.CantidadItemProv = totalArticulo;
        //                                        listaDatosProveedores.Add(nuevoProveedor);
        //                                    }
        //                                    else
        //                                    {
        //                                        DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == articuloSolicitud.idProveedorAsignado);
        //                                        proveedorActualizado.TotalArticulos++;
        //                                        proveedorActualizado.CantidadItemProv += totalArticulo;
        //                                        listaDatosProveedores.Remove(proveedor);
        //                                        listaDatosProveedores.Add(proveedorActualizado);
        //                                    }
        //                                }
        //                                totalArticulo = 0;
        //                                articulosTotalesTipoDestino++;
        //                            }
        //                            cantidadTotal += cantidadTotalSolicitud;
        //                            cantidadDestino += cantidadTotalSolicitud;
        //                        }
        //                    }
        //                    cantidadTotalSolicitud = 0;
        //                }
        //                //Llenar datos del Listado (En este caso, de DESTINO)
        //                DatoListado itemListado = new DatoListado();
        //                itemListado.idItem = destino.iddelegacion;
        //                itemListado.DescripcionItem = destino.delegacion;
        //                itemListado.CantidadItem = cantidadDestino;
        //                itemListado.SubCantidadA = cantidadDestinoA;
        //                itemListado.SubCantidadC = cantidadDestinoC;
        //                itemListado.SubCantidadFV = cantidadDestinoFV;
        //                itemListado.SubCantidadD = cantidadDestinoD;
        //                itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
        //                listaDatosListado.Add(itemListado);
        //                cantidadDestino = 0;
        //                cantidadDestinoA = 0;
        //                cantidadDestinoC = 0;
        //                cantidadDestinoFV = 0;
        //                cantidadDestinoD = 0;
        //            }
        //            Session["InfoEncabezado_FechaFiltro"] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //        }
        //        cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //        Session["DatosResumen"] = cantidades;
        //        Session["DatosListado"] = listaDatosListado;
        //        foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
        //        {
        //            datoProveedor.PorcentajeSolicitado = (datoProveedor.TotalArticulos / articulosTotalesTipoDestino);
        //        }
        //        Session["DatosListadoProveedor"] = listaDatosProveedores.ToList();
        //        generarDatosPrecisos(listaDatosListado);
        //        llenadoInformacion();
        //    }
        //}
        #endregion
        #region -> PROVEEDORES
        //protected void consultar_Proveedor()
        //{
        //    try
        //    {
        //        int idProveedor = Convert.ToInt32(ddlProveedor.SelectedValue);
        //        if (idProveedor != 0)
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //            AdministrarMenus admonMenus = new AdministrarMenus();
        //            decimal[] cantidades = new decimal[7];
        //            decimal cantidadTotal = new decimal();
        //            decimal cantidadSA = new decimal();
        //            decimal cantidadSC = new decimal();
        //            decimal cantidadSFV = new decimal();
        //            decimal cantidadSD = new decimal();
        //            decimal cantidadTotalSolicitud = new decimal();
        //            int totalArticulosSolicitud = 0;
        //            int totalArticulosSolicitudDelProv = 0;
        //            int idSeleccionFiltro = 0;
        //            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //            int totalArticulosProveedor = 0;
        //            int totalArticulosSolicitados = 0;
        //            DateTime fechaInicialSolicitud = DateTime.Now;
        //            DateTime fechaFinalSolicitud = new DateTime();
        //            List<DatoListadoProveedor> ListadoParaProveedor = new List<DatoListadoProveedor>();
        //            Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DEL PROVEEDOR: '" + ctx.cat_proveedores.Find(idProveedor).nombre.ToUpper() + "'";
        //            List<solicitud_articulos> listaSolicitudes = new List<solicitud_articulos>();
        //            switch (idSeleccionFiltro)
        //            {
        //                //ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor)
        //                case (int)TipoFiltro.NINGUNO:
        //                    {
        //                        listaSolicitudes = ctx.solicitud_articulos.Where(s => s.solicitud_proveedores.Where(sp => sp.idProveedor == idProveedor).Count() > 0).Distinct().ToList();// = ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor).Select(rel => rel.solicitud_articulos).ToList();
        //                    }
        //                    break;
        //                case (int)TipoFiltro.MES:
        //                    {
        //                        DateTime fechaMes = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
        //                        int mesSeleccionado = fechaMes.Month;
        //                        int anoSeleccionado = fechaMes.Year;
        //                        listaSolicitudes = ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor).Select(rel => rel.solicitud_articulos).Where(s => ((s.fechaFinPeriodo.Value.Month == mesSeleccionado && s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Month == mesSeleccionado && s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
        //                    }
        //                    break;
        //                case (int)TipoFiltro.ANO:
        //                    {
        //                        DateTime fechaanio = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
        //                        int anoSeleccionado = fechaanio.Year;
        //                        listaSolicitudes = ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor).Select(rel => rel.solicitud_articulos).Where(s => ((s.fechaFinPeriodo.Value.Year == anoSeleccionado) || (s.fechaInicioPeriodo.Value.Year == anoSeleccionado))).ToList();
        //                    }
        //                    break;
        //                case (int)TipoFiltro.PERIODO:
        //                    {
        //                        DateTime FechaInicioPeriodo = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
        //                        DateTime FechaFinalPeriodo = Convert.ToDateTime(txtFiltro_FechaFin.Text);
        //                        listaSolicitudes = ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor &&
        //                                                                        (rel.solicitud_articulos.fechaFinPeriodo >= FechaInicioPeriodo && rel.solicitud_articulos.fechaFinPeriodo <= FechaFinalPeriodo ||
        //                                                                         rel.solicitud_articulos.fechaInicioPeriodo >= FechaInicioPeriodo && rel.solicitud_articulos.fechaInicioPeriodo <= FechaFinalPeriodo ||
        //                                                                         rel.solicitud_articulos.fechaInicioPeriodo <= FechaInicioPeriodo && rel.solicitud_articulos.fechaFinPeriodo >= FechaFinalPeriodo
        //                                                                        )).Select(rel => rel.solicitud_articulos).Distinct().ToList();
        //                    }
        //                    break;
        //            }
        //            foreach (solicitud_articulos solicitud in listaSolicitudes)
        //            {
        //                if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                {
        //                    int dp;
        //                    int du;
        //                    decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                    if (factorDivisorio != 0)
        //                    {
        //                        if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                            fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                        if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                            fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

        //                        totalArticulosSolicitud = solicitud.solicitud_art_details.Count;
        //                        totalArticulosSolicitudDelProv = solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor).Count();
        //                        cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && a.idProveedorAsignado == idProveedor).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && a.idProveedorAsignado == idProveedor &&
        //                                                                                                        (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                        cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && a.idProveedorAsignado == idProveedor).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && a.idProveedorAsignado == idProveedor).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                        //cantidadSA = (Convert.ToDecimal(ctx.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && a.id_solicitud == solicitud.id).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        //cantidadSC = (Convert.ToDecimal(ctx.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && a.id_solicitud == solicitud.id &&
        //                        //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        //cantidadSC += (Convert.ToDecimal(ctx.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && a.id_solicitud == solicitud.id && (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                        //cantidadSFV = (Convert.ToDecimal(ctx.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && a.id_solicitud == solicitud.id).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                        //cantidadSD = (Convert.ToDecimal(ctx.solicitud_art_details.Where(a => a.idProveedorAsignado == idProveedor && a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && a.id_solicitud == solicitud.id).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                        cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD);

        //                        cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
        //                        cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
        //                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
        //                        cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;

        //                        //Listado de solicitudes
        //                        //DatoListadoProveedor datoListado = new DatoListadoProveedor();
        //                        //datoListado.idItem = solicitud.id;
        //                        //datoListado.FolioSolicitud = solicitud.folio;
        //                        //datoListado.totalDiasPeriodo = dp;
        //                        //datoListado.totalDiasUtilizados = du;
        //                        //datoListado.PeriodoConsumoSolicitud = solicitud.periodo_consumo;
        //                        //datoListado.PorcentajePeriodoConsumo = factorDivisorio;
        //                        //datoListado.totalArticulosSolicitud = totalArticulosSolicitud;
        //                        //datoListado.totalArticulosDelProveedor = totalArticulosSolicitudDelProv;
        //                        //datoListado.PorcentajeArticulosProv = Convert.ToDecimal(totalArticulosSolicitudDelProv) / Convert.ToDecimal(totalArticulosSolicitud);
        //                        //datoListado.CantidadMonetariaSolicitada = cantidadTotalSolicitud;
        //                        //ListadoParaProveedor.Add(datoListado);
        //                    }
        //                }
        //                else
        //                {
        //                    //lblDumbC.Text = "NO CONSIDERADA - FOLIO: " + solicitud.folio + " " + solicitud.solicitud_art_details.Count +  " <br />";
        //                }
        //                cantidadTotal += cantidadTotalSolicitud;
        //                totalArticulosProveedor += totalArticulosSolicitudDelProv;
        //                totalArticulosSolicitados += totalArticulosSolicitud;
        //                cantidadTotalSolicitud = 0;
        //                totalArticulosSolicitud = 0;
        //                totalArticulosSolicitudDelProv = 0;
        //                //}
        //            }
        //            Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //            cantidades[(int)Categorias.TOTALARTICULOS] = totalArticulosSolicitados;
        //            cantidades[(int)Categorias.TOTALARTICULOSPROV] = totalArticulosProveedor;
        //            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //            Session["DatosResumen" + hfIdInforme.Value] = cantidades;
        //            Session["DatosListado" + hfIdInforme.Value] = null;
        //            Session["DatosListadoParaProveedor" + hfIdInforme.Value] = null;// ListadoParaProveedor.ToList();
        //            generarDatosPrecisos(null);
        //            llenadoInformacion();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string error = ex.Message;
        //    }
        //}
        protected void consultar_Proveedor()
        {
            try
            {
                int idProveedor = Convert.ToInt32(ddlProveedor.SelectedValue);
                if (idProveedor != 0)
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    AdministrarEstatus admonEstatus = new AdministrarEstatus();
                    AdministrarMenus admonMenus = new AdministrarMenus();
                    ((IObjectContextAdapter)ctx).ObjectContext.CommandTimeout = 180; //EXTENDER TIEMPO DE EJECUCIÓN
                    decimal[] cantidades = new decimal[20];
                    decimal cantidadTotal = new decimal();
                    decimal cantidadTotalSolicitud = new decimal();
                    int TOTALARTICULOS = 0;
                    int TOTALARTICULOSPROVEEDOR = 0;
                    int idSeleccionFiltro = 0;
                    DateTime fechaInicialSolicitud = DateTime.Now;
                    DateTime fechaFinalSolicitud = new DateTime();
                    List<int> idSolicitudesDelProveedor = new List<int>();
                    List<DatoListadoProveedor> ListadoParaProveedor = new List<DatoListadoProveedor>();
                    // && rel.fechaRegistro.Value.Year == DateTime.Now.Year
                    DateTime fi = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                    DateTime ff = Convert.ToDateTime(txtFiltro_FechaFin.Text);
                    List<solicitud_proveedores> listaRelSolProv = ctx.solicitud_proveedores.Where(rel => rel.idProveedor == idProveedor && rel.fechaRegistro.Value.Year >= fi.Year && rel.fechaRegistro.Value.Month >= fi.Month && rel.fechaRegistro.Value.Day >= fi.Day && rel.fechaRegistro.Value.Year <= ff.Year && rel.fechaRegistro.Value.Month <= ff.Month && rel.fechaRegistro.Value.Day <= ff.Day).Distinct().ToList();
                    foreach (solicitud_proveedores relSol in listaRelSolProv)
                    {
                        if (idSolicitudesDelProveedor.IndexOf((int)relSol.idSolicitud) == -1)
                        {
                            idSolicitudesDelProveedor.Add((int)relSol.idSolicitud);
                            solicitud_articulos solicitud = relSol.solicitud_articulos;
                            if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                            {
                                List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();
                                string msjTxt = IDCategoriasNoSurtidas.Count > 0 ? "<b>ENTREGA INCOMPLETA</b><br />" : "";
                                int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
                                if (solicitud.folio.Equals("156/0004"))
                                {
                                    bool Checar = true;
                                }
                                int dp;
                                int du;
                                decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                                if (factorDivisorio != 0)
                                {
                                    //NAVEGANDO POR ARTÍCULO
                                    //List<solicitud_art_detail> listaArticulosSolicitud = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id && a.idProveedorAsignado == idProveedor).ToList();
                                    List<solicitud_art_detail> listaArticulosSolicitud = ctx.solicitud_art_details.Where(a => a.id_solicitud == solicitud.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).ToList();

                                    if (listaArticulosSolicitud != null && listaArticulosSolicitud.Count > 0)
                                    {

                                        //decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro);
                                        //if (factorDivisorio != 0)
                                        //{
                                        if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
                                            fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                                        if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
                                            fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);
                                        decimal totalArticulosSolicitud = 0;
                                        decimal totalArticulosDelProveedor = 0;
                                        Session["idPrueba"] = solicitud.id.ToString();
                                        foreach (solicitud_art_detail articuloSolicitud in listaArticulosSolicitud)
                                        {


                                            if (articuloSolicitud.idProveedorAsignado != null && articuloSolicitud.idProveedorAsignado == idProveedor)
                                            {
                                                decimal cantidadSolicitada = articuloSolicitud.cantidad != null ? (decimal)articuloSolicitud.cantidad : 0;
                                                decimal precioUnitario = articuloSolicitud.cat_licitacion.precio != null ? (decimal)articuloSolicitud.cat_licitacion.precio : 0;
                                                decimal totalArticulo = cantidadSolicitada * precioUnitario;
                                                //Considerar la pend$%&da de las piernas con muslo frescas y congeladas....esas se multiplican por el gramaje 05/03/15
                                                //if (admonMenus.piernasDePolloInforme((int)articuloSolicitud.id_art_lic))
                                                //{
                                                //    //decimal gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                                //    decimal gramajeEnBruto = 0;
                                                //    if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                                //    {
                                                //        gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                                //    }
                                                //    else
                                                //    {
                                                //        gramajeEnBruto = Convert.ToDecimal(0.5);
                                                //    }
                                                //    totalArticulo = totalArticulo * gramajeEnBruto;
                                                //}
                                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                                                {
                                                    decimal gramajeEnBruto = 0;
                                                    if (admonMenus.piernasDePolloFrescaInforme((int)articuloSolicitud.id_art_lic))
                                                    {
                                                        gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                                        totalArticulo = totalArticulo * gramajeEnBruto;
                                                    }
                                                    else if (admonMenus.piernasDePolloCongeladasInforme((int)articuloSolicitud.id_art_lic))
                                                    {
                                                        if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                                        {
                                                            gramajeEnBruto = articuloSolicitud.cat_licitacion.gramajeEnBruto != null ? (decimal)articuloSolicitud.cat_licitacion.gramajeEnBruto : 0;
                                                        }
                                                        else
                                                        {
                                                            gramajeEnBruto = Convert.ToDecimal(0.5);
                                                        }
                                                        totalArticulo = totalArticulo * gramajeEnBruto;
                                                    }
                                                }

                                                totalArticulo = totalArticulo * factorDivisorio;
                                                switch (articuloSolicitud.cat_licitacion.idtipocategoria)
                                                {
                                                    case (int)Categorias.ID_ABARROTE:
                                                        cantidades[(int)Categorias.ID_ABARROTE] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.ID_CARNES:
                                                        cantidades[(int)Categorias.ID_CARNES] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.ID_FRUTASYVERDURAS:
                                                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.ID_DESECHABLES:
                                                        cantidades[(int)Categorias.ID_DESECHABLES] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.PLATILLOS:
                                                        cantidades[(int)Categorias.PLATILLOS] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.AGUA:
                                                        cantidades[(int)Categorias.AGUA] += totalArticulo;
                                                        break;
                                                    case (int)Categorias.TORTILLA:
                                                        cantidades[(int)Categorias.TORTILLA] += totalArticulo;
                                                        break;
                                                    default: break;
                                                }
                                                cantidadTotalSolicitud += totalArticulo;
                                                totalArticulo = 0;
                                                totalArticulosDelProveedor++;
                                            }
                                            totalArticulosSolicitud++;
                                        }
                                        cantidadTotal += cantidadTotalSolicitud;
                                        //}
                                        DatoListadoProveedor datoListado = new DatoListadoProveedor();
                                        datoListado.idItem = solicitud.id;
                                        datoListado.FolioSolicitud = msjTxt + solicitud.folio;
                                        datoListado.totalDiasPeriodo = dp;
                                        datoListado.totalDiasUtilizados = du;
                                        datoListado.PeriodoConsumoSolicitud = solicitud.periodo_consumo;
                                        datoListado.PorcentajePeriodoConsumo = factorDivisorio;
                                        datoListado.totalArticulosSolicitud = totalArticulosSolicitud;
                                        datoListado.totalArticulosDelProveedor = totalArticulosDelProveedor;
                                        factorDivisorio = totalArticulosDelProveedor / totalArticulosSolicitud;
                                        TOTALARTICULOS += Convert.ToInt32(totalArticulosSolicitud);
                                        TOTALARTICULOSPROVEEDOR += Convert.ToInt32(totalArticulosDelProveedor);
                                        if (factorDivisorio == 0)
                                        {
                                            bool chequear = true;
                                        }
                                        datoListado.PorcentajeArticulosProv = factorDivisorio;
                                        datoListado.CantidadMonetariaSolicitada = cantidadTotalSolicitud;
                                        ListadoParaProveedor.Add(datoListado);
                                    }
                                }
                            }
                            cantidadTotalSolicitud = 0;
                        }
                    }
                    Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
                    cantidades[(int)Categorias.TOTALARTICULOS] = TOTALARTICULOS;
                    cantidades[(int)Categorias.TOTALARTICULOSPROV] = TOTALARTICULOSPROVEEDOR;
                    cantidades[(int)Categorias.TOTAL] = cantidadTotal;
                    Session["DatosResumen" + hfIdInforme.Value] = cantidades;
                    Session["DatosListado" + hfIdInforme.Value] = null;
                    Session["DatosListadoParaProveedor" + hfIdInforme.Value] = ListadoParaProveedor.ToList();
                    generarDatosPrecisos(null);
                    llenadoInformacion();
                }
            }
            catch (Exception ex) 
            {                
                throw;
            }

        }
        #endregion
        #region -> ALMACENES
        protected void consultar_Almacen()
        {
            string idAlmacen = ddlAlmacen.SelectedItem.Value;
            if (!idAlmacen.Equals("0"))
            {
                Guid idAlmacenSeleccionado = Guid.Parse(idAlmacen);
                try
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    AdministrarEstatus admonEstatus = new AdministrarEstatus();
                    AdministrarMenus admonMenus = new AdministrarMenus();
                    decimal[] cantidades = new decimal[20];
                    decimal cantidadTotal = new decimal();
                    decimal cantidadDestino = new decimal();
                    decimal cantidadDestinoA = new decimal();
                    decimal cantidadDestinoC = new decimal();
                    decimal cantidadDestinoFV = new decimal();
                    decimal cantidadDestinoD = new decimal();
                    decimal cantidadDestinoP = new decimal();
                    decimal cantidadDestinoAg = new decimal();
                    decimal cantidadDestinoTo = new decimal();

                    decimal cantidadSA = new decimal();
                    decimal cantidadSC = new decimal();
                    decimal cantidadSFV = new decimal();
                    decimal cantidadSD = new decimal();
                    decimal cantidadSP = new decimal();
                    decimal cantidadSAg = new decimal();
                    decimal cantidadSTo = new decimal();

                    decimal cantidadTotalSolicitud = new decimal();
                    int totalArticulosSolicitud = 0;
                    int totalArticulosSolicitudConProv = 0;
                    int articulosTotalesDestino = 0;
                    int articulosTotalesAlmacen = 0;
                    int articulosTotalesAlmacenProveedor = 0;
                    int idSeleccionFiltro = 0;
                    DateTime fechaInicialSolicitud = DateTime.Now;
                    DateTime fechaFinalSolicitud = new DateTime();
                    List<DatoListado> listaDatosListado = new List<DatoListado>();
                    List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
                    cat_almacen almacenSeleccionado = ctx.cat_almacen.Find(idAlmacenSeleccionado);
                    if (almacenSeleccionado != null)
                    {
                        Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DEL ALMACÉN: '" + almacenSeleccionado.nombre.ToUpper() + "'";

                        //NAVEGANDO POR DESTINO
                        List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.idAlmacen == idAlmacenSeleccionado).OrderBy(d => d.delegacion).ToList();
                        foreach (delegaciones destino in listaDestinos)
                        {
                            //NAVEGANDO POR SOLICITUD
                            List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
                            int SolicitudesIncompletas = 0;
                            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
                            foreach (solicitud_articulos solicitud in listaSolicitudes)
                            {
                                List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();
                                if (IDCategoriasNoSurtidas.Count > 0)
                                    SolicitudesIncompletas++;
                                if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                                {

                                    int dp;
                                    int du;
                                    decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                                    if (factorDivisorio != 0)
                                    {

                                        if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
                                            fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                                        if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
                                            fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

                                        totalArticulosSolicitud = solicitud.solicitud_art_details.Where(a => !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                        totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                        //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                        //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                        //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                                        {
                                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                                                                                                   (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                            //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
                                            cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                            //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
                                            if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                                            else
                                            {
                                                decimal gramajeFijo = Convert.ToDecimal(0.5);
                                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
                                            }
                                        }
                                        else
                                        {
                                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        }

                                        cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSP = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.PLATILLOS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        cantidadSAg = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.AGUA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                                        cantidadSTo = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.TORTILLA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                                        cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD + cantidadSP + cantidadSAg + cantidadSTo);
                                        cantidadDestino += cantidadTotalSolicitud;

                                        cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
                                        cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
                                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
                                        cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;
                                        cantidades[(int)Categorias.PLATILLOS] += cantidadSP;
                                        cantidades[(int)Categorias.AGUA] += cantidadSAg;
                                        cantidades[(int)Categorias.TORTILLA] += cantidadSTo;

                                        cantidadDestinoA += cantidadSA;
                                        cantidadDestinoC += cantidadSC;
                                        cantidadDestinoFV += cantidadSFV;
                                        cantidadDestinoD += cantidadSD;
                                        cantidadDestinoP += cantidadSP;
                                        cantidadDestinoAg += cantidadSAg;
                                        cantidadDestinoTo += cantidadSTo;


                                        if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
                                        {
                                            int cantidadProvSol = 0;
                                            List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Where(a => !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Select(s => s.cat_proveedores).Distinct().ToList();
                                            foreach (cat_proveedores proveedor in listaProveedores)
                                            {
                                                DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
                                                if (dpc == null)
                                                {
                                                    DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                                    nuevoDP.idItemProv = proveedor.id;
                                                    nuevoDP.DescripcionItemProv = proveedor.nombre;
                                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    nuevoDP.PorcentajeSolicitado = 0;
                                                    nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                    nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                    listaDatosProveedores.Add(nuevoDP);
                                                }
                                                else
                                                {
                                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    dpc.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                            if (dpc == null)
                                            {
                                                DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                                nuevoDP.idItemProv = -1;
                                                nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
                                                nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                nuevoDP.PorcentajeSolicitado = 0;
                                                nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                listaDatosProveedores.Add(nuevoDP);
                                            }
                                            else
                                            {
                                                DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                                proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                                listaDatosProveedores.Remove(dpc);
                                                listaDatosProveedores.Add(proveedorActualizado);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    string s = "No considerada";
                                }
                                cantidadTotal += cantidadTotalSolicitud;
                                articulosTotalesDestino += totalArticulosSolicitud;
                                articulosTotalesAlmacen += totalArticulosSolicitud;
                                articulosTotalesAlmacenProveedor += totalArticulosSolicitudConProv;
                                cantidadTotalSolicitud = 0;
                                totalArticulosSolicitud = 0;
                                totalArticulosSolicitudConProv = 0;
                            }
                            //Llenar datos del Listado (En este caso, de DESTINO)
                            DatoListado itemListado = new DatoListado();
                            itemListado.idItem = destino.iddelegacion;
                            string mt = SolicitudesIncompletas > 0 ? $"<b>PRESENTA {SolicitudesIncompletas} SOLICITUDES INCOMPLETAS<br /></b>" : "";
                            string msjTxt = $"{mt}{destino.delegacion}";
                            itemListado.DescripcionItem = msjTxt;
                            itemListado.CantidadItem = cantidadDestino;
                            itemListado.TotalArticulos = articulosTotalesDestino;
                            itemListado.SubCantidadA = cantidadDestinoA;
                            itemListado.SubCantidadC = cantidadDestinoC;
                            itemListado.SubCantidadFV = cantidadDestinoFV;
                            itemListado.SubCantidadD = cantidadDestinoD;
                            itemListado.SubCantidadP = cantidadDestinoP;
                            itemListado.SubCantidadAg = cantidadDestinoAg;
                            itemListado.SubCantidadTo = cantidadDestinoTo;
                            itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
                            listaDatosListado.Add(itemListado);
                            cantidadDestino = 0;
                            cantidadDestinoA = 0;
                            cantidadDestinoC = 0;
                            cantidadDestinoFV = 0;
                            cantidadDestinoD = 0;
                            cantidadDestinoP = 0;
                            cantidadDestinoAg = 0;
                            cantidadDestinoTo = 0;
                            articulosTotalesDestino = 0;
                        }
                        Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
                    }
                    cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesAlmacen;
                    cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesAlmacenProveedor;
                    cantidades[(int)Categorias.TOTAL] = cantidadTotal;
                    Session["DatosResumen" + hfIdInforme.Value] = cantidades;
                    Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
                    foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
                    {
                        datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesAlmacen);
                    }
                    Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
                    generarDatosPrecisos(listaDatosListado);
                    llenadoInformacion();
                }
                catch (Exception ex)
                {
                    string error = ex.Message;
                }
            }
        }
        #endregion


        //DEPRECATED :V
        #region -> SOLICITUDES-'SEGMENTO'

        protected void btnSolSegBuscar_Click(object sender, EventArgs e)
        {
            if (Session["DatosListadoSolSeg"] != null)
            {
                string folio = txtBuscarSolSegFolio.Text;
                string nombreProveedor = ddlBuscarSolSegProveedor.SelectedItem.Text;
                List<DatoListadoSolicitudSegmento> listadoGV = (List<DatoListadoSolicitudSegmento>)Session["DatosListadoSolSeg"];
                List<DatoListadoSolicitudSegmento> listadoFiltrado = new List<DatoListadoSolicitudSegmento>();
                if (nombreProveedor.Equals("-SELECCIONE-") && string.IsNullOrEmpty(folio))
                {
                    listadoFiltrado = listadoGV;
                }
                else if (nombreProveedor.Equals("-SELECCIONE-") && !string.IsNullOrEmpty(folio))
                {
                    listadoFiltrado = listadoGV.Where(l => l.FolioSolicitud.StartsWith(folio)).ToList();
                }
                else if (!nombreProveedor.Equals("-SELECCIONE-") && string.IsNullOrEmpty(folio))
                {
                    listadoFiltrado = listadoGV.Where(l => (!string.IsNullOrEmpty(l.Abarrotes) && l.Abarrotes.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.Carnes) && l.Carnes.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.FrutasVerduras) && l.FrutasVerduras.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.Desechables) && l.Desechables.Contains(nombreProveedor))).ToList();
                }
                else if (!nombreProveedor.Equals("-SELECCIONE-") && !string.IsNullOrEmpty(folio))
                {
                    listadoFiltrado = listadoGV.Where(l => l.FolioSolicitud.StartsWith(folio) &&
                        (!string.IsNullOrEmpty(l.Abarrotes) && l.Abarrotes.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.Carnes) && l.Carnes.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.FrutasVerduras) && l.FrutasVerduras.Contains(nombreProveedor)) ||
                        (!string.IsNullOrEmpty(l.Desechables) && l.Desechables.Contains(nombreProveedor))).ToList();
                }
                gvSolicitudesSegmento.DataSource = listadoFiltrado;
                gvSolicitudesSegmento.DataBind();
            }

        }
        protected void consultar_Solicitud_Segmento()
        {
            if (!string.IsNullOrEmpty(txtFolioSolSeg.Text))
            {
                alimentacionEntities ctx = new alimentacionEntities();
                List<solicitud_articulos> listadoSolicitudes = ctx.solicitud_articulos.Where(s => s.folio.StartsWith(txtFolioSolSeg.Text)).OrderBy(s => s.folio).ToList();
                List<DatoListadoSolicitudSegmento> listadoSolSeg = new List<DatoListadoSolicitudSegmento>();
                foreach (solicitud_articulos solicitud in listadoSolicitudes)
                {
                    List<DatoProveedorCorto> listadoProveedores = new List<DatoProveedorCorto>();
                    List<int> idCategorias = new List<int>();
                    int totalAbarrotes = 0;
                    int totalFrutas = 0;
                    int totalCarnes = 0;
                    int totalDesechables = 0;
                    int totalAgua = 0;
                    int totalTortilla = 0;
                    DatoListadoSolicitudSegmento ss = new DatoListadoSolicitudSegmento();
                    ss.idItemSD = solicitud.id;
                    ss.FolioSolicitud = solicitud.folio;
                    ss.PeriodoConsumoSolicitud = solicitud.periodo_consumo;
                    ss.TotalArticulos = solicitud.solicitud_art_details.Count;
                    ss.Estatus = solicitud.tipoStatus.descipcion;
                    List<solicitud_art_detail> listadoDetalle = ctx.solicitud_art_details.Where(art => art.id_solicitud == solicitud.id).ToList();
                    foreach (solicitud_art_detail artSolicitud in listadoDetalle)
                    {
                        if (!idCategorias.Contains((int)artSolicitud.cat_licitacion.idtipocategoria))
                        {
                            idCategorias.Add((int)artSolicitud.cat_licitacion.idtipocategoria);
                        }
                        switch ((int)artSolicitud.cat_licitacion.idtipocategoria)
                        {
                            case (int)Categorias.ID_ABARROTE: totalAbarrotes++; break;
                            case (int)Categorias.ID_CARNES: totalCarnes++; break;
                            case (int)Categorias.ID_FRUTASYVERDURAS: totalFrutas++; break;
                            case (int)Categorias.ID_DESECHABLES: totalDesechables++; break;
                            case (int)Categorias.AGUA: totalAgua++; break;
                            case (int)Categorias.TORTILLA: totalTortilla++; break;
                            default: break;
                        }
                        if (artSolicitud.idProveedorAsignado != null)
                        {
                            //Aquí utilicé de otra forma el CantItemProv (almacenando en vez el tipoCategoria), para no re-estructurar la clase o crear otra que posiblemente no se use (y por las prisas, como siempre)
                            DatoProveedorCorto proveedor = listadoProveedores.Find(lp => lp.idItemProv == artSolicitud.idProveedorAsignado &&
                                                                                    lp.CantidadItemProv == (decimal)artSolicitud.cat_licitacion.idtipocategoria);
                            if (proveedor != null)
                            {
                                DatoProveedorCorto paraBorrar = listadoProveedores.Find(lp => lp.idItemProv == artSolicitud.idProveedorAsignado &&
                                                                                    lp.CantidadItemProv == (decimal)artSolicitud.cat_licitacion.idtipocategoria);
                                proveedor.TotalArticulos++;
                                listadoProveedores.Remove(paraBorrar);
                                listadoProveedores.Add(proveedor);
                            }
                            else
                            {
                                DatoProveedorCorto nuevoProveedor = new DatoProveedorCorto();
                                nuevoProveedor.idItemProv = (int)artSolicitud.idProveedorAsignado;
                                nuevoProveedor.DescripcionItemProv = artSolicitud.cat_proveedores.nombre;
                                nuevoProveedor.TotalArticulos++;
                                nuevoProveedor.CantidadItemProv = (decimal)artSolicitud.cat_licitacion.idtipocategoria;
                                listadoProveedores.Add(nuevoProveedor);
                            }
                        }

                    }
                    foreach (int idCat in idCategorias)
                    {
                        string texto = "";
                        int totalArt = 0;
                        List<DatoProveedorCorto> listDP = listadoProveedores.Where(lp => lp.CantidadItemProv == (decimal)idCat).ToList();
                        foreach (DatoProveedorCorto dp in listDP)
                        {
                            texto += dp.DescripcionItemProv + " (" + dp.TotalArticulos + ")" + " / ";
                            totalArt += dp.TotalArticulos;
                        }
                        //texto = "TOTAL (" + totalArt + ")" + " : " + texto;
                        switch (idCat)
                        {
                            case (int)Categorias.ID_ABARROTE: ss.Abarrotes = "TOTAL (" + totalAbarrotes + ")" + " : " + texto; break;
                            case (int)Categorias.ID_CARNES: ss.Carnes = "TOTAL (" + totalCarnes + ")" + " : " + texto; break;
                            case (int)Categorias.ID_FRUTASYVERDURAS: ss.FrutasVerduras = "TOTAL (" + totalFrutas + ")" + " : " + texto; break;
                            case (int)Categorias.ID_DESECHABLES: ss.Desechables = "TOTAL (" + totalDesechables + ")" + " : " + texto; break;
                            case (int)Categorias.AGUA: ss.Agua = "TOTAL (" + totalAgua + ")" + " : " + texto; break;
                            case (int)Categorias.TORTILLA: ss.Tortilla = "TOTAL (" + totalTortilla + ")" + " : " + texto; break;
                            default: break;
                        }
                    }
                    listadoSolSeg.Add(ss);
                }
                Session["DatosResumen" + hfIdInforme.Value] = null;
                Session["DatosListado" + hfIdInforme.Value] = null;
                Session["DatosListadoSolSeg" + hfIdInforme.Value] = listadoSolSeg;
                llenadoInformacion();
            }
        }
        #endregion
        #region -> DEPENDENCIA
        //protected void consultar_Dependencia()
        //{
        //    int idDependencia = Convert.ToInt32(ddlDependencia.SelectedItem.Value);
        //    if (!idDependencia.Equals("0"))
        //    {
        //        try
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //            AdministrarMenus admonMenus = new AdministrarMenus();
        //            decimal[] cantidades = new decimal[7];
        //            decimal cantidadTotal = new decimal();
        //            decimal cantidadDestino = new decimal();
        //            decimal cantidadDestinoA = new decimal();
        //            decimal cantidadDestinoC = new decimal();
        //            decimal cantidadDestinoFV = new decimal();
        //            decimal cantidadDestinoD = new decimal();
        //            decimal cantidadSA = new decimal();
        //            decimal cantidadSC = new decimal();
        //            decimal cantidadSFV = new decimal();
        //            decimal cantidadSD = new decimal();
        //            decimal cantidadTotalSolicitud = new decimal();
        //            int totalArticulosSolicitud = 0;
        //            int totalArticulosSolicitudConProv = 0;
        //            int articulosTotalesDependencia = 0;
        //            int articulosTotalesDependenciaProveedor = 0;
        //            int articulosTotalesDestino = 0;
        //            int idSeleccionFiltro = 0;
        //            DateTime fechaInicialSolicitud = DateTime.Now;
        //            DateTime fechaFinalSolicitud = new DateTime();
        //            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //            List<DatoListado> listaDatosListado = new List<DatoListado>();
        //            List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
        //            cat_Dependencia dependenciaSeleccionada = ctx.cat_Dependencia.Find(idDependencia);
        //            if (dependenciaSeleccionada != null)
        //            {
        //                Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DE LA DEPENDENCIA: " + dependenciaSeleccionada.descripcion.ToUpper();
        //                //NAVEGANDO POR DESTINO
        //                List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.idDependencia == idDependencia).OrderBy(d => d.delegacion).ToList();
        //                foreach (delegaciones destino in listaDestinos)
        //                {
        //                    //NAVEGANDO POR SOLICITUD
        //                    List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
        //                    foreach (solicitud_articulos solicitud in listaSolicitudes)
        //                    {

        //                        if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                        {
        //                            int dp;
        //                            int du;
        //                            decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                            if (factorDivisorio != 0)
        //                            {

        //                                if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                                    fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                                if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                                    fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

        //                                totalArticulosSolicitud = solicitud.solicitud_art_details.Count;
        //                                totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null).Count();
        //                                //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                                                                                            (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
        //                                    cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
        //                                    if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    else
        //                                    {
        //                                        decimal gramajeFijo = Convert.ToDecimal(0.5);
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                }

        //                                cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD);

        //                                cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
        //                                cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
        //                                cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
        //                                cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;

        //                                if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
        //                                {
        //                                    int cantidadProvSol = 0;
        //                                    List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
        //                                    foreach (cat_proveedores proveedor in listaProveedores)
        //                                    {
        //                                        DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
        //                                        if (dpc == null)
        //                                        {
        //                                            DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                            nuevoDP.idItemProv = proveedor.id;
        //                                            nuevoDP.DescripcionItemProv = proveedor.nombre;
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.PorcentajeSolicitado = 0;
        //                                            nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                            listaDatosProveedores.Add(nuevoDP);
        //                                        }
        //                                        else
        //                                        {
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                    if (dpc == null)
        //                                    {
        //                                        DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                        nuevoDP.idItemProv = -1;
        //                                        nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
        //                                        nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        nuevoDP.PorcentajeSolicitado = 0;
        //                                        nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Add(nuevoDP);
        //                                    }
        //                                    else
        //                                    {
        //                                        DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                        proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Remove(dpc);
        //                                        listaDatosProveedores.Add(proveedorActualizado);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            string s = "No considerada";
        //                        }
        //                        cantidadTotal += cantidadTotalSolicitud;
        //                        articulosTotalesDependencia += totalArticulosSolicitud;
        //                        articulosTotalesDependenciaProveedor += totalArticulosSolicitudConProv;
        //                        articulosTotalesDestino += totalArticulosSolicitud;
        //                        cantidadTotalSolicitud = 0;
        //                        totalArticulosSolicitud = 0;
        //                        totalArticulosSolicitudConProv = 0;
        //                        cantidadTotalSolicitud = 0;

        //                    }
        //                    //Llenar datos del Listado (En este caso, de DESTINO)
        //                    DatoListado itemListado = new DatoListado();
        //                    itemListado.idItem = destino.iddelegacion;
        //                    itemListado.DescripcionItem = destino.delegacion;
        //                    itemListado.TotalArticulos = articulosTotalesDestino;
        //                    itemListado.CantidadItem = cantidadDestino;
        //                    itemListado.SubCantidadA = cantidadDestinoA;
        //                    itemListado.SubCantidadC = cantidadDestinoC;
        //                    itemListado.SubCantidadFV = cantidadDestinoFV;
        //                    itemListado.SubCantidadD = cantidadDestinoD;
        //                    itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
        //                    listaDatosListado.Add(itemListado);
        //                    cantidadDestino = 0;
        //                    cantidadDestinoA = 0;
        //                    cantidadDestinoC = 0;
        //                    cantidadDestinoFV = 0;
        //                    cantidadDestinoD = 0;
        //                    articulosTotalesDestino = 0;
        //                }
        //                Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //            }
        //            cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesDependencia;
        //            cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesDependenciaProveedor;
        //            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //            Session["DatosResumen" + hfIdInforme.Value] = cantidades;
        //            Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
        //            foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
        //            {
        //                datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesDependencia);
        //            }
        //            Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
        //            generarDatosPrecisos(listaDatosListado);
        //            llenadoInformacion();
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }
        //}
        #endregion
        #region -> FUNCIÓN
        //protected void consultar_Funcion()
        //{
        //    int idFuncion = Convert.ToInt32(ddlFuncion.SelectedItem.Value);
        //    if (!idFuncion.Equals("0"))
        //    {
        //        try
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //            AdministrarMenus admonMenus = new AdministrarMenus();
        //            decimal[] cantidades = new decimal[7];
        //            decimal cantidadTotal = new decimal();
        //            decimal cantidadDestino = new decimal();
        //            decimal cantidadDestinoA = new decimal();
        //            decimal cantidadDestinoC = new decimal();
        //            decimal cantidadDestinoFV = new decimal();
        //            decimal cantidadDestinoD = new decimal();
        //            decimal cantidadSA = new decimal();
        //            decimal cantidadSC = new decimal();
        //            decimal cantidadSFV = new decimal();
        //            decimal cantidadSD = new decimal();
        //            decimal cantidadTotalSolicitud = new decimal();
        //            int totalArticulosSolicitud = 0;
        //            int totalArticulosSolicitudConProv = 0;
        //            int articulosTotalesFuncion = 0;
        //            int articulosTotalesFuncionProveedor = 0;
        //            int articulosTotalesDestino = 0;
        //            int idSeleccionFiltro = 0;
        //            DateTime fechaInicialSolicitud = DateTime.Now;
        //            DateTime fechaFinalSolicitud = new DateTime();
        //            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //            List<DatoListado> listaDatosListado = new List<DatoListado>();
        //            List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
        //            cat_Funcion funcionSeleccionada = ctx.cat_Funcion.Find(idFuncion);
        //            if (funcionSeleccionada != null)
        //            {
        //                Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DE LA FUNCIÓN: " + funcionSeleccionada.clave + " - " + funcionSeleccionada.descripcion.ToUpper();
        //                //NAVEGANDO POR DESTINO
        //                List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.cat_Dependencia.idFuncion == idFuncion).OrderBy(d => d.delegacion).ToList();
        //                foreach (delegaciones destino in listaDestinos)
        //                {
        //                    //NAVEGANDO POR SOLICITUD
        //                    List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
        //                    foreach (solicitud_articulos solicitud in listaSolicitudes)
        //                    {

        //                        if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                        {
        //                            int dp;
        //                            int du;
        //                            decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                            if (factorDivisorio != 0)
        //                            {

        //                                if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                                    fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                                if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                                    fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

        //                                totalArticulosSolicitud = solicitud.solicitud_art_details.Count;
        //                                totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null).Count();
        //                                //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                                                                                            (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
        //                                    cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
        //                                    if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    else
        //                                    {
        //                                        decimal gramajeFijo = Convert.ToDecimal(0.5);
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                                }

        //                                cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD);

        //                                cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
        //                                cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
        //                                cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
        //                                cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;

        //                                if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
        //                                {
        //                                    int cantidadProvSol = 0;
        //                                    List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
        //                                    foreach (cat_proveedores proveedor in listaProveedores)
        //                                    {
        //                                        DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
        //                                        if (dpc == null)
        //                                        {
        //                                            DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                            nuevoDP.idItemProv = proveedor.id;
        //                                            nuevoDP.DescripcionItemProv = proveedor.nombre;
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.PorcentajeSolicitado = 0;
        //                                            nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                            listaDatosProveedores.Add(nuevoDP);
        //                                        }
        //                                        else
        //                                        {
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                    if (dpc == null)
        //                                    {
        //                                        DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                        nuevoDP.idItemProv = -1;
        //                                        nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
        //                                        nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        nuevoDP.PorcentajeSolicitado = 0;
        //                                        nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Add(nuevoDP);
        //                                    }
        //                                    else
        //                                    {
        //                                        DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                        proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Remove(dpc);
        //                                        listaDatosProveedores.Add(proveedorActualizado);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            string s = "No considerada";
        //                        }
        //                        cantidadTotal += cantidadTotalSolicitud;
        //                        articulosTotalesFuncion += totalArticulosSolicitud;
        //                        articulosTotalesFuncionProveedor += totalArticulosSolicitudConProv;
        //                        articulosTotalesDestino += totalArticulosSolicitud;
        //                        cantidadTotalSolicitud = 0;
        //                        totalArticulosSolicitud = 0;
        //                        totalArticulosSolicitudConProv = 0;
        //                        cantidadTotalSolicitud = 0;
        //                    }
        //                    //Llenar datos del Listado (En este caso, de DESTINO)
        //                    DatoListado itemListado = new DatoListado();
        //                    itemListado.idItem = destino.iddelegacion;
        //                    itemListado.DescripcionItem = destino.delegacion;
        //                    itemListado.TotalArticulos = articulosTotalesDestino;
        //                    itemListado.CantidadItem = cantidadDestino;
        //                    itemListado.SubCantidadA = cantidadDestinoA;
        //                    itemListado.SubCantidadC = cantidadDestinoC;
        //                    itemListado.SubCantidadFV = cantidadDestinoFV;
        //                    itemListado.SubCantidadD = cantidadDestinoD;
        //                    itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
        //                    listaDatosListado.Add(itemListado);
        //                    cantidadDestino = 0;
        //                    cantidadDestinoA = 0;
        //                    cantidadDestinoC = 0;
        //                    cantidadDestinoFV = 0;
        //                    cantidadDestinoD = 0;
        //                    articulosTotalesDestino = 0;
        //                }
        //                Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //            }
        //            cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesFuncion;
        //            cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesFuncionProveedor;
        //            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //            Session["DatosResumen" + hfIdInforme.Value] = cantidades;
        //            Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
        //            foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
        //            {
        //                datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesFuncion);
        //            }
        //            Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
        //            generarDatosPrecisos(listaDatosListado);
        //            llenadoInformacion();
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }
        //}
        #endregion
        #region -> PROGRAMA
        //protected void consultar_Programa()
        //{
        //    int idPrograma = Convert.ToInt32(ddlPrograma.SelectedItem.Value);
        //    if (!idPrograma.Equals("0"))
        //    {
        //        try
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //            AdministrarMenus admonMenus = new AdministrarMenus();
        //            decimal[] cantidades = new decimal[7];
        //            decimal cantidadTotal = new decimal();
        //            decimal cantidadDestino = new decimal();
        //            decimal cantidadDestinoA = new decimal();
        //            decimal cantidadDestinoC = new decimal();
        //            decimal cantidadDestinoFV = new decimal();
        //            decimal cantidadDestinoD = new decimal();
        //            decimal cantidadSA = new decimal();
        //            decimal cantidadSC = new decimal();
        //            decimal cantidadSFV = new decimal();
        //            decimal cantidadSD = new decimal();
        //            decimal cantidadTotalSolicitud = new decimal();
        //            int totalArticulosSolicitud = 0;
        //            int totalArticulosSolicitudConProv = 0;
        //            int articulosTotalesPrograma = 0;
        //            int articulosTotalesProgramaProveedor = 0;
        //            int articulosTotalesDestino = 0;
        //            int idSeleccionFiltro = 0;
        //            DateTime fechaInicialSolicitud = DateTime.Now;
        //            DateTime fechaFinalSolicitud = new DateTime();
        //            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //            List<DatoListado> listaDatosListado = new List<DatoListado>();
        //            List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
        //            cat_Programa programaSeleccionado = ctx.cat_Programa.Find(idPrograma);
        //            if (programaSeleccionado != null)
        //            {
        //                Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DEL PROGRAMA: " + programaSeleccionado.clave + " - " + programaSeleccionado.descripcion.ToUpper();
        //                //NAVEGANDO POR DESTINO
        //                List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.cat_Dependencia.idPrograma == idPrograma).OrderBy(d => d.delegacion).ToList();
        //                foreach (delegaciones destino in listaDestinos)
        //                {
        //                    //NAVEGANDO POR SOLICITUD
        //                    List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
        //                    foreach (solicitud_articulos solicitud in listaSolicitudes)
        //                    {


        //                        if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                        {
        //                            int dp;
        //                            int du;
        //                            decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                            if (factorDivisorio != 0)
        //                            {

        //                                if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                                    fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                                if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                                    fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

        //                                totalArticulosSolicitud = solicitud.solicitud_art_details.Count;
        //                                totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null).Count();
        //                                //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

        //                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                                                                                            (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
        //                                    cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
        //                                    if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    else
        //                                    {
        //                                        decimal gramajeFijo = Convert.ToDecimal(0.5);
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                }

        //                                cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD);

        //                                cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
        //                                cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
        //                                cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
        //                                cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;

        //                                if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
        //                                {
        //                                    int cantidadProvSol = 0;
        //                                    List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
        //                                    foreach (cat_proveedores proveedor in listaProveedores)
        //                                    {
        //                                        DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
        //                                        if (dpc == null)
        //                                        {
        //                                            DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                            nuevoDP.idItemProv = proveedor.id;
        //                                            nuevoDP.DescripcionItemProv = proveedor.nombre;
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.PorcentajeSolicitado = 0;
        //                                            nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                            listaDatosProveedores.Add(nuevoDP);
        //                                        }
        //                                        else
        //                                        {
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                    if (dpc == null)
        //                                    {
        //                                        DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                        nuevoDP.idItemProv = -1;
        //                                        nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
        //                                        nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        nuevoDP.PorcentajeSolicitado = 0;
        //                                        nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Add(nuevoDP);
        //                                    }
        //                                    else
        //                                    {
        //                                        DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                        proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Remove(dpc);
        //                                        listaDatosProveedores.Add(proveedorActualizado);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            string s = "No considerada";
        //                        }
        //                        cantidadTotal += cantidadTotalSolicitud;
        //                        articulosTotalesPrograma += totalArticulosSolicitud;
        //                        articulosTotalesProgramaProveedor += totalArticulosSolicitudConProv;
        //                        articulosTotalesDestino += totalArticulosSolicitud;
        //                        cantidadTotalSolicitud = 0;
        //                        totalArticulosSolicitud = 0;
        //                        totalArticulosSolicitudConProv = 0;
        //                        cantidadTotalSolicitud = 0;
        //                    }
        //                    //Llenar datos del Listado (En este caso, de DESTINO)
        //                    DatoListado itemListado = new DatoListado();
        //                    itemListado.idItem = destino.iddelegacion;
        //                    itemListado.DescripcionItem = destino.delegacion;
        //                    itemListado.TotalArticulos = articulosTotalesDestino;
        //                    itemListado.CantidadItem = cantidadDestino;
        //                    itemListado.SubCantidadA = cantidadDestinoA;
        //                    itemListado.SubCantidadC = cantidadDestinoC;
        //                    itemListado.SubCantidadFV = cantidadDestinoFV;
        //                    itemListado.SubCantidadD = cantidadDestinoD;
        //                    itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
        //                    listaDatosListado.Add(itemListado);
        //                    cantidadDestino = 0;
        //                    cantidadDestinoA = 0;
        //                    cantidadDestinoC = 0;
        //                    cantidadDestinoFV = 0;
        //                    cantidadDestinoD = 0;
        //                    articulosTotalesDestino = 0;
        //                }
        //                Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //            }
        //            cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesPrograma;
        //            cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesProgramaProveedor;
        //            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //            Session["DatosResumen" + hfIdInforme.Value] = cantidades;
        //            Session["DatosListado" + hfIdInforme.Value] = listaDatosListado;
        //            foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
        //            {
        //                datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesPrograma);
        //            }
        //            Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
        //            generarDatosPrecisos(listaDatosListado);
        //            llenadoInformacion();
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }
        //}
        #endregion
        #region -> ORGANIZACION
        //protected void consultar_Organizacion()
        //{
        //    int idOrganizacion = Convert.ToInt32(ddlOrganizacion.SelectedItem.Value);
        //    if (!idOrganizacion.Equals("0"))
        //    {
        //        try
        //        {
        //            alimentacionEntities ctx = new alimentacionEntities();
        //            AdministrarEstatus admonEstatus = new AdministrarEstatus();
        //            AdministrarMenus admonMenus = new AdministrarMenus();
        //            decimal[] cantidades = new decimal[7];
        //            decimal cantidadTotal = new decimal();
        //            decimal cantidadDestino = new decimal();
        //            decimal cantidadDestinoA = new decimal();
        //            decimal cantidadDestinoC = new decimal();
        //            decimal cantidadDestinoFV = new decimal();
        //            decimal cantidadDestinoD = new decimal();
        //            decimal cantidadSA = new decimal();
        //            decimal cantidadSC = new decimal();
        //            decimal cantidadSFV = new decimal();
        //            decimal cantidadSD = new decimal();
        //            decimal cantidadTotalSolicitud = new decimal();
        //            int totalArticulosSolicitud = 0;
        //            int totalArticulosSolicitudConProv = 0;
        //            int articulosTotalesOrganizacion = 0;
        //            int articulosTotalesOrganizacionProveedor = 0;
        //            int articulosTotalesDestino = 0;
        //            int idSeleccionFiltro = 0;
        //            DateTime fechaInicialSolicitud = DateTime.Now;
        //            DateTime fechaFinalSolicitud = new DateTime();
        //            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
        //            List<DatoListado> listaDatosListado = new List<DatoListado>();
        //            List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
        //            cat_Organizacion organizacionSeleccionada = ctx.cat_Organizacion.Find(idOrganizacion);
        //            if (organizacionSeleccionada != null)
        //            {
        //                Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME DE LA ORGANIZACIÓN: " + organizacionSeleccionada.clave + " - " + organizacionSeleccionada.descripcion.ToUpper();
        //                //NAVEGANDO POR DESTINO
        //                List<delegaciones> listaDestinos = ctx.delegaciones.Where(d => d.cat_Dependencia.idOrganizacion == idOrganizacion).OrderBy(d => d.delegacion).ToList();
        //                foreach (delegaciones destino in listaDestinos)
        //                {
        //                    //NAVEGANDO POR SOLICITUD
        //                    List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R") && s.delegacion == destino.iddelegacion).ToList();
        //                    foreach (solicitud_articulos solicitud in listaSolicitudes)
        //                    {
        //                        if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
        //                        {
        //                            int dp;
        //                            int du;
        //                            decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
        //                            if (factorDivisorio != 0)
        //                            {
        //                                if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
        //                                    fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
        //                                if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
        //                                    fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);


        //                                totalArticulosSolicitud = solicitud.solicitud_art_details.Count;
        //                                totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null).Count();
        //                                //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;


        //                                if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
        //                                                                                                            (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
        //                                    cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
        //                                    if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
        //                                    else
        //                                    {
        //                                        decimal gramajeFijo = Convert.ToDecimal(0.5);
        //                                        cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                }

        //                                cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
        //                                cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD);

        //                                cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
        //                                cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
        //                                cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
        //                                cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;

        //                                if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
        //                                {
        //                                    int cantidadProvSol = 0;
        //                                    List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Select(s => s.cat_proveedores).Distinct().ToList();
        //                                    foreach (cat_proveedores proveedor in listaProveedores)
        //                                    {
        //                                        DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
        //                                        if (dpc == null)
        //                                        {
        //                                            DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                            nuevoDP.idItemProv = proveedor.id;
        //                                            nuevoDP.DescripcionItemProv = proveedor.nombre;
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            nuevoDP.PorcentajeSolicitado = 0;
        //                                            nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                            listaDatosProveedores.Add(nuevoDP);
        //                                        }
        //                                        else
        //                                        {
        //                                            cantidadProvSol += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.idProveedorAsignado == proveedor.id).Count();
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                            dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                    if (dpc == null)
        //                                    {
        //                                        DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
        //                                        nuevoDP.idItemProv = -1;
        //                                        nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
        //                                        nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        nuevoDP.PorcentajeSolicitado = 0;
        //                                        nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Add(nuevoDP);
        //                                    }
        //                                    else
        //                                    {
        //                                        DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
        //                                        proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(s => s.cat_proveedores == null).Count();
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
        //                                        proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
        //                                        listaDatosProveedores.Remove(dpc);
        //                                        listaDatosProveedores.Add(proveedorActualizado);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            string s = "No considerada";
        //                        }
        //                        cantidadTotal += cantidadTotalSolicitud;
        //                        articulosTotalesOrganizacion += totalArticulosSolicitud;
        //                        articulosTotalesOrganizacionProveedor += totalArticulosSolicitudConProv;
        //                        articulosTotalesDestino += totalArticulosSolicitud;
        //                        cantidadTotalSolicitud = 0;
        //                        totalArticulosSolicitud = 0;
        //                        totalArticulosSolicitudConProv = 0;
        //                        cantidadTotalSolicitud = 0;
        //                    }
        //                    //Llenar datos del Listado (En este caso, de DESTINO)
        //                    DatoListado itemListado = new DatoListado();
        //                    itemListado.idItem = destino.iddelegacion;
        //                    itemListado.DescripcionItem = destino.delegacion;
        //                    itemListado.TotalArticulos = totalArticulosSolicitud;
        //                    itemListado.CantidadItem = cantidadDestino;
        //                    itemListado.SubCantidadA = cantidadDestinoA;
        //                    itemListado.SubCantidadC = cantidadDestinoC;
        //                    itemListado.SubCantidadFV = cantidadDestinoFV;
        //                    itemListado.SubCantidadD = cantidadDestinoD;
        //                    itemListado.tipoDatoAlmacenado = (int)TipoDatoAlmacenado.DESTINO;
        //                    listaDatosListado.Add(itemListado);
        //                    cantidadDestino = 0;
        //                    cantidadDestinoA = 0;
        //                    cantidadDestinoC = 0;
        //                    cantidadDestinoFV = 0;
        //                    cantidadDestinoD = 0;
        //                }
        //                Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
        //            }
        //            cantidades[(int)Categorias.TOTALARTICULOS] = articulosTotalesOrganizacion;
        //            cantidades[(int)Categorias.TOTALARTICULOSPROV] = articulosTotalesOrganizacionProveedor;
        //            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
        //            Session["DatosResumen"] = cantidades;
        //            Session["DatosListado"] = listaDatosListado;
        //            foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
        //            {
        //                datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(articulosTotalesOrganizacion);
        //            }
        //            Session["DatosListadoProveedor"] = listaDatosProveedores.ToList();
        //            generarDatosPrecisos(listaDatosListado);
        //            llenadoInformacion();
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //    }
        //}
        #endregion
        #region -> COMPLETO
        protected void consultar_Completo()
        {
            alimentacionEntities ctx = new alimentacionEntities();
            AdministrarEstatus admonEstatus = new AdministrarEstatus();
            AdministrarMenus admonMenus = new AdministrarMenus();
            decimal[] cantidades = new decimal[7];
            decimal cantidadTotal = new decimal();
            decimal cantidadTotalSolicitud = new decimal();
            decimal cantidadSA = new decimal();
            decimal cantidadSC = new decimal();
            decimal cantidadSFV = new decimal();
            decimal cantidadSD = new decimal();
            decimal cantidadSP = new decimal();
            decimal cantidadSAg = new decimal();
            decimal cantidadSTo = new decimal();

            int totalArticulosSolicitud = 0;
            int totalArticulosSolicitudConProv = 0;
            int totalArticulosCompleto = 0;
            int totalArticulosCompletoProveedor = 0;
            int idSeleccionFiltro = 0;
            DateTime fechaInicialSolicitud = DateTime.Now;
            DateTime fechaFinalSolicitud = new DateTime();
            int.TryParse(rblFiltro_Seleccion.SelectedValue, out idSeleccionFiltro);
            List<int> idSolicitudesDelProveedor = new List<int>();
            List<solicitud_articulos> listaSolicitudes = ctx.solicitud_articulos.Where(s => !s.folio.Contains("-R")).ToList();
            List<DatoProveedorCorto> listaDatosProveedores = new List<DatoProveedorCorto>();
            //NAVEGANDO POR SOLICITUD
            foreach (solicitud_articulos solicitud in listaSolicitudes)
            {
                List<int> IDCategoriasNoSurtidas = solicitud.solicitud_proveedores.Where(r => r.fueEntregadoTotalmente == false && r.idCategoriaArticulo.HasValue).Select(r => r.idCategoriaArticulo.Value).Distinct().ToList();

                Session["InfoEncabezado_General" + hfIdInforme.Value] = "INFORME COMPLETO";
                if (admonEstatus.ConsideradaEnInformes((int)solicitud.status))
                {
                    int dp;
                    int du;
                    decimal factorDivisorio = factorDivisorioSolicitud(solicitud, idSeleccionFiltro, out dp, out du);
                    if (factorDivisorio != 0)
                    {
                        if (fechaInicialSolicitud > Convert.ToDateTime(solicitud.fechaInicioPeriodo))
                            fechaInicialSolicitud = Convert.ToDateTime(solicitud.fechaInicioPeriodo);
                        if (fechaFinalSolicitud < Convert.ToDateTime(solicitud.fechaFinPeriodo))
                            fechaFinalSolicitud = Convert.ToDateTime(solicitud.fechaFinPeriodo);

                        totalArticulosSolicitud = solicitud.solicitud_art_details.Where(a => !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                        totalArticulosSolicitudConProv = solicitud.solicitud_art_details.Where(a => a.cat_proveedores != null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                        //cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        //cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                        //                                                                                (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        //cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                        //cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        //cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        cantidadSA = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_ABARROTE && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                        if (solicitud.fechaInicioPeriodo < NUEVA_FECHA_PIERNAS_POLLO)
                        {
                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES &&
                                                                                                    (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                            //SUMAR LAS PIERNAS DE POLLO FRESCAS COMO SE VENÍA HACIENDO
                            cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 1521 || a.id_art_lic == 1963) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                            //SUMAR LAS PIERNAS DE POLLO CONGELADAS CON EL NUEVO REQUERIMIENTO
                            if (solicitud.fechaInicioPeriodo >= FECHA_PIERNAS_POLLO)
                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto))) * factorDivisorio;
                            else
                            {
                                decimal gramajeFijo = Convert.ToDecimal(0.5);
                                cantidadSC += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 432 || a.id_art_lic == 1522 || a.id_art_lic == 1964) && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * gramajeFijo))) * factorDivisorio;
                            }
                        }
                        else
                        {
                            cantidadSC = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_CARNES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        }

                        cantidadSFV = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_FRUTASYVERDURAS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        cantidadSD = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.ID_DESECHABLES && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                        cantidadSP = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.PLATILLOS && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        cantidadSAg = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.AGUA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;
                        cantidadSTo = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)Categorias.TORTILLA && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad))) * factorDivisorio;

                        cantidadTotalSolicitud = (cantidadSA + cantidadSC + cantidadSFV + cantidadSD + cantidadSAg + cantidadSTo);

                        cantidades[(int)Categorias.ID_ABARROTE] += cantidadSA;
                        cantidades[(int)Categorias.ID_CARNES] += cantidadSC;
                        cantidades[(int)Categorias.ID_FRUTASYVERDURAS] += cantidadSFV;
                        cantidades[(int)Categorias.ID_DESECHABLES] += cantidadSD;
                        cantidades[(int)Categorias.PLATILLOS] += cantidadSP;
                        cantidades[(int)Categorias.AGUA] += cantidadSAg;
                        cantidades[(int)Categorias.TORTILLA] += cantidadSTo;

                        if (totalArticulosSolicitud == totalArticulosSolicitudConProv)
                        {
                            int cantidadProvSol = 0;
                            List<cat_proveedores> listaProveedores = solicitud.solicitud_art_details.Where(a => !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Select(s => s.cat_proveedores).Distinct().ToList();
                            foreach (cat_proveedores proveedor in listaProveedores)
                            {
                                DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == proveedor.id);
                                if (dpc == null)
                                {
                                    DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                    nuevoDP.idItemProv = proveedor.id;
                                    nuevoDP.DescripcionItemProv = proveedor.nombre;
                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    nuevoDP.PorcentajeSolicitado = 0;
                                    nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                    nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                    listaDatosProveedores.Add(nuevoDP);
                                }
                                else
                                {
                                    cantidadProvSol += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    dpc.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                    dpc.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.idProveedorAsignado == proveedor.id && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                }
                            }
                        }
                        else
                        {
                            DatoProveedorCorto dpc = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                            if (dpc == null)
                            {
                                DatoProveedorCorto nuevoDP = new DatoProveedorCorto();
                                nuevoDP.idItemProv = -1;
                                nuevoDP.DescripcionItemProv = "-NO ASIGNADOS-";
                                nuevoDP.TotalArticulos = solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                nuevoDP.PorcentajeSolicitado = 0;
                                nuevoDP.CantidadItemProv = (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                nuevoDP.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                listaDatosProveedores.Add(nuevoDP);
                            }
                            else
                            {
                                DatoProveedorCorto proveedorActualizado = listaDatosProveedores.Find(ldp => ldp.idItemProv == -1);
                                proveedorActualizado.TotalArticulos += solicitud.solicitud_art_details.Where(a => a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Count();
                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic != 431 && a.id_art_lic != 432 && a.id_art_lic != 1521 && a.id_art_lic != 1522 && a.id_art_lic != 1963 && a.id_art_lic != 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => a.cat_licitacion.precio * a.cantidad)) * factorDivisorio);
                                proveedorActualizado.CantidadItemProv += (Convert.ToDecimal(solicitud.solicitud_art_details.Where(a => (a.id_art_lic == 431 || a.id_art_lic == 432 || a.id_art_lic == 1521 || a.id_art_lic == 1522 || a.id_art_lic == 1963 || a.id_art_lic == 1964) && a.cat_proveedores == null && !IDCategoriasNoSurtidas.Contains(a.cat_licitacion.idtipocategoria.Value)).Sum(a => (a.cat_licitacion.precio * a.cantidad) * a.cat_licitacion.gramajeEnBruto)) * factorDivisorio);
                                listaDatosProveedores.Remove(dpc);
                                listaDatosProveedores.Add(proveedorActualizado);
                            }
                        }
                    }
                }
                else
                {
                    string s = "No considerada";
                }
                cantidadTotal += cantidadTotalSolicitud;
                totalArticulosCompleto += totalArticulosSolicitud;
                totalArticulosCompletoProveedor += totalArticulosSolicitudConProv;
                cantidadTotalSolicitud = 0;
                totalArticulosSolicitud = 0;
                totalArticulosSolicitudConProv = 0;
                cantidadTotalSolicitud = 0;
            }
            Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = crearPeriodoInforme(fechaInicialSolicitud, fechaFinalSolicitud, idSeleccionFiltro);
            cantidades[(int)Categorias.TOTALARTICULOS] = totalArticulosCompleto;
            cantidades[(int)Categorias.TOTALARTICULOSPROV] = totalArticulosCompletoProveedor;
            cantidades[(int)Categorias.TOTAL] = cantidadTotal;
            Session["DatosResumen" + hfIdInforme.Value] = cantidades;
            Session["DatosListado" + hfIdInforme.Value] = null;
            foreach (DatoProveedorCorto datoProveedor in listaDatosProveedores)
            {
                datoProveedor.PorcentajeSolicitado = Convert.ToDecimal(datoProveedor.TotalArticulos) / Convert.ToDecimal(totalArticulosCompleto);
            }
            Session["DatosListadoProveedor" + hfIdInforme.Value] = listaDatosProveedores.ToList();
            generarDatosPrecisos(null);
            llenadoInformacion();
        }
        #endregion
        //-DEPRECATED :V

        #endregion
        /************************************************************************************************************************************/
        #region ##########-- FILTRADO --##########--
        protected void rblFiltro_Seleccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            int opcion = Convert.ToInt32(rblFiltro_Seleccion.SelectedValue);
            limpiarFiltro();
            switch (opcion)
            {
                case (int)TipoFiltro.NINGUNO:
                    {
                        break;
                    }
                case (int)TipoFiltro.DIA:
                    {
                        lblFiltro_FechaInicio.Text = "DÍA";
                        lblFiltro_FechaInicio.Visible = true;
                        txtFiltro_FechaInicio.Text = "";
                        txtFiltro_FechaInicio.Visible = true;
                        break;
                    }
                case (int)TipoFiltro.MES:
                    {
                        lblFiltro_FechaInicio.Text = "MES (SE CONSIDERARÁ SÓLO LA PARTE DEL MES DE LA FECHA INGRESADA)";
                        lblFiltro_FechaInicio.Visible = true;
                        txtFiltro_FechaInicio.Text = "";
                        txtFiltro_FechaInicio.Visible = true;
                        break;
                    }
                case (int)TipoFiltro.ANO:
                    {
                        lblFiltro_FechaInicio.Text = "AÑO (SE CONSIDERARÁ SÓLO LA PARTE DEL AÑO DE LA FECHA INGRESADA)";
                        lblFiltro_FechaInicio.Visible = true;
                        txtFiltro_FechaInicio.Text = "";
                        txtFiltro_FechaInicio.Visible = true;
                        break;
                    }
                case (int)TipoFiltro.PERIODO:
                    {
                        lblFiltro_FechaInicio.Text = "DEL";
                        lblFiltro_FechaInicio.Visible = true;
                        lblFiltro_FechaFin.Text = "AL";
                        lblFiltro_FechaFin.Visible = true;
                        txtFiltro_FechaInicio.Text = "";
                        txtFiltro_FechaInicio.Visible = true;
                        txtFiltro_FechaFin.Text = "";
                        txtFiltro_FechaFin.Visible = true;
                        break;
                    }
                default: break;
            }
            //Session["idFiltroSeleccionado"] = opcion;
        }
        protected void limpiarFiltro()
        {
            lblFiltro_FechaInicio.Text = "";
            lblFiltro_FechaInicio.Visible = false;
            lblFiltro_FechaFin.Text = "";
            lblFiltro_FechaFin.Visible = false;
            txtFiltro_FechaInicio.Text = "";
            txtFiltro_FechaInicio.Visible = false;
            txtFiltro_FechaFin.Text = "";
            txtFiltro_FechaFin.Visible = false;
        }
        #endregion
        /************************************************************************************************************************************/
        #region ##########-- LLENADO DE INFORMACIÓN --##########--
        protected void btnCrearInforme_Click(object sender, EventArgs e)
        {
            DateTime fInicioInforme = DateTime.Now;
            limpiarInformacion();
            int seleccion = Convert.ToInt32(ddl_TipoDeInforme.SelectedValue);
            switch (seleccion)
            {
                case (int)TipoDeInforme.SOLICITUD:
                    consultar_Solicitud();
                    break;
                //case (int)TipoDeInforme.SOLICITUD_SEGMENTO:
                //    consultar_Solicitud_Segmento();
                //    break;
                case (int)TipoDeInforme.DESTINO:
                    consultar_Destino();
                    break;
                case (int)TipoDeInforme.TIPO_DESTINO:
                    consultar_TipoDestino();
                    break;
                case (int)TipoDeInforme.PROVEEDOR:
                    consultar_Proveedor();
                    break;
                case (int)TipoDeInforme.ALMACEN:
                    consultar_Almacen();
                    break;
                //case (int)TipoDeInforme.COMPLETO:
                //    consultar_Completo();
                //    break;
                //case (int)TipoDeInforme.DEPENDENCIA:
                //    consultar_Dependencia();
                //    break;
                //case (int)TipoDeInforme.FUNCION:
                //    consultar_Funcion();
                //    break;
                //case (int)TipoDeInforme.PROGRAMA:
                //    consultar_Programa();
                //    break;
                //case (int)TipoDeInforme.ORGANIZACION:
                //    consultar_Organizacion();
                //    break;
                default: break;
            }
            DateTime fFinInforme = DateTime.Now;
            TimeSpan diferencia = fFinInforme - fInicioInforme;
            lblTiempoRealizacion.Text = "TIEMPO DE REALIZACIÓN: " + diferencia.Minutes + " MIN(S) " + diferencia.Seconds + " SEG(S).";
        }
        public class DatoListado
        {
            public int idItem { get; set; }
            public string DescripcionItem { get; set; }
            public decimal CantidadItem { get; set; }
            public int TotalArticulos { get; set; }
            public int tipoDatoAlmacenado { get; set; }
            public decimal SubCantidadA { get; set; }
            public decimal SubCantidadC { get; set; }
            public decimal SubCantidadFV { get; set; }
            public decimal SubCantidadD { get; set; }
            public decimal SubCantidadP { get; set; }
            public decimal SubCantidadAg { get; set; }
            public decimal SubCantidadTo { get; set; }

            public DatoListado()
            { }
            public DatoListado(int idItem, string DescripcionItem, decimal CantidadItem, int TotalArticulos, int tipoDatoAlmacenado, decimal subA, decimal subC, decimal subFV, decimal subD, decimal subP)
            {
                this.idItem = idItem;
                this.DescripcionItem = DescripcionItem;
                this.CantidadItem = CantidadItem;
                this.TotalArticulos = TotalArticulos;
                this.tipoDatoAlmacenado = tipoDatoAlmacenado;
                this.SubCantidadA = subA;
                this.SubCantidadC = subC;
                this.SubCantidadFV = subFV;
                this.SubCantidadD = subD;
                this.SubCantidadP = subP;
            }
        }
        public class DatoProveedorCorto
        {
            public int idItemProv { get; set; }
            public string DescripcionItemProv { get; set; }
            public decimal CantidadItemProv { get; set; }
            public int TotalArticulos { get; set; }
            public decimal PorcentajeSolicitado { get; set; }
            public string ListaSolicitudesNoAsignadas { get; set; }
            public DatoProveedorCorto()
            { }
            public DatoProveedorCorto(int idItem, string DescripcionItem, decimal CantidadItem, int totalArticulos, decimal porcentajeSolicitado)
            {
                this.idItemProv = idItem;
                this.DescripcionItemProv = DescripcionItem;
                this.CantidadItemProv = CantidadItem;
                this.TotalArticulos = totalArticulos;
                this.PorcentajeSolicitado = porcentajeSolicitado;
            }
        }
        public class DatoListadoProveedor
        {
            public int idItem { get; set; }
            public string FolioSolicitud { get; set; }
            public string PeriodoConsumoSolicitud { get; set; }
            public int totalDiasPeriodo { get; set; }
            public int totalDiasUtilizados { get; set; }
            public decimal PorcentajePeriodoConsumo { get; set; }
            public decimal totalArticulosSolicitud { get; set; }
            public decimal totalArticulosDelProveedor { get; set; }
            public decimal PorcentajeArticulosProv { get; set; }
            public decimal CantidadMonetariaSolicitada { get; set; }

            public DatoListadoProveedor()
            { }
            public DatoListadoProveedor(int idItem, string FolioSolicitud, string PeriodoConsumoSolicitud, decimal PorcentajePeriodoConsumo, decimal CantidadMonetariaSolicitada, int totalDiasPeriodo, int totalDiasUtilizados, int totalArticulosSol, int totalArticulosProv, decimal PorcentajeArticulosProv)
            {
                this.idItem = idItem;
                this.FolioSolicitud = FolioSolicitud;
                this.PeriodoConsumoSolicitud = PeriodoConsumoSolicitud;
                this.totalDiasPeriodo = totalDiasPeriodo;
                this.totalDiasUtilizados = totalDiasUtilizados;
                this.PorcentajePeriodoConsumo = PorcentajePeriodoConsumo;
                this.totalArticulosSolicitud = totalArticulosSolicitud;
                this.totalArticulosDelProveedor = totalArticulosDelProveedor;
                this.PorcentajeArticulosProv = PorcentajeArticulosProv;
                this.CantidadMonetariaSolicitada = CantidadMonetariaSolicitada;
            }
        }
        public class DatoListadoSolicitudSegmento
        {
            public int idItemSD { get; set; }
            public string FolioSolicitud { get; set; }
            public string PeriodoConsumoSolicitud { get; set; }
            public string Abarrotes { get; set; }
            public int TotalAbarrotes { get; set; }
            public string Carnes { get; set; }
            public int TotalCarnes { get; set; }
            public string FrutasVerduras { get; set; }
            public int TotalFrutasVerduras { get; set; }
            public string Desechables { get; set; }
            public int TotalDesechables { get; set; }

            public string Agua { get; set; }
            public int TotalAgua { get; set; }
            public string Tortilla { get; set; }
            public int TotalTortilla { get; set; }

            public int TotalArticulos { get; set; }
            public string Estatus { get; set; }

            //public DatoListadoSolicitudSegmento()
            //{ }
            //public DatoListadoSolicitudSegmento(int idItemSD, string FolioSolicitud, string PeriodoConsumoSolicitud, string Abarrotes, string Carnes, string FrutasVerduras, string Desechables, int totalArticulos, string Estatus)
            //{
            //    this.idItemSD = idItemSD;
            //    this.FolioSolicitud = FolioSolicitud;
            //    this.PeriodoConsumoSolicitud = PeriodoConsumoSolicitud;
            //    this.Abarrotes = Abarrotes;
            //    this.Carnes = Carnes;
            //    this.FrutasVerduras = FrutasVerduras;
            //    this.Desechables = Desechables;
            //    this.TotalArticulos = totalArticulos;
            //    this.Estatus = Estatus;
            //}
        }
        private void llenadoInformacion()
        {
            FSSeccion_Informacion.Visible = true;
            informacion_LlenadoEncabezado();
            informacion_LlenadoResumen();
            informacion_LlenadoListado();
            informacion_LlenadoDatosPrecisos();
            informacion_LlenadoListadoProveedor();
            informacion_LlenadoListadoSolSeg();
        }
        private void limpiarInformacion()
        {
            //ENCABEZADO
            Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value] = null;
            lblInfoFechaFiltrado.Text = "";
            Session["InfoEncabezado_General" + hfIdInforme.Value] = null;
            lblInfoGeneralInforme.Text = "";
            lblInfoFechaGeneracionInforme.Text = "";
            //RESUMEN
            Session["DatosResumen" + hfIdInforme.Value] = null;
            informacion_LlenadoResumen();
            //LISTADO PRINCIPAL
            Session["DatosListado" + hfIdInforme.Value] = null;
            Session["DatosListadoParaProveedor" + hfIdInforme.Value] = null;
            informacion_LlenadoListado();
            //DATOS
            Session["DatosPrecisos" + hfIdInforme.Value] = null;
            informacion_LlenadoDatosPrecisos();
            //LISTADO PROVEEDORES
            Session["DatosListadoProveedor" + hfIdInforme.Value] = null;
            informacion_LlenadoListadoProveedor();
            //LISTADO SOLICITUD-SEGMENTOS
            Session["DatosListadoSolSeg" + hfIdInforme.Value] = null;
            informacion_LlenadoListadoSolSeg();
            txtBuscarSolSegFolio.Text = "";
        }
        private void informacion_LlenadoEncabezado()
        {
            if (!String.IsNullOrEmpty((string)Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value]))
            {
                lblInfoFechaFiltrado.Text = (string)Session["InfoEncabezado_FechaFiltro" + hfIdInforme.Value];
            }
            else
            {
                lblInfoFechaFiltrado.Text = "INFORME TOTAL";
            }
            if (!String.IsNullOrEmpty((string)Session["InfoEncabezado_General" + hfIdInforme.Value]))
            {
                lblInfoGeneralInforme.Text = (string)Session["InfoEncabezado_General + hfIdInforme.Value"];
            }
            else
            {
                lblInfoGeneralInforme.Text = "";
            }
            lblInfoFechaGeneracionInforme.Text = "FECHA DE ELABORACIÓN: " + DateTime.Now.ToString();
        }
        private void informacion_LlenadoResumen()
        {
            try
            {
                if (Session["DatosResumen" + hfIdInforme.Value] != null)
                {
                    decimal[] cantidadesResumen = (decimal[])Session["DatosResumen" + hfIdInforme.Value];
                    lblInformeAbarrote.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.ID_ABARROTE]);
                    lblInformeCarnes.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.ID_CARNES]);
                    lblInformeFrutasYVerduras.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.ID_FRUTASYVERDURAS]);
                    lblInformeDesechables.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.ID_DESECHABLES]);
                    lblInformePlatillos.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.PLATILLOS]);
                    lblInformeAgua.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.AGUA]);
                    lblInformeTortilla.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.TORTILLA]);
                    lblInformeTotal.Text = String.Format("{0:C}", cantidadesResumen[(int)Categorias.TOTAL]);
                    lblTotalArticulos.Text = cantidadesResumen[(int)Categorias.TOTALARTICULOS].ToString();
                    lblTotalArticulosProveedor.Text = cantidadesResumen[(int)Categorias.TOTALARTICULOSPROV].ToString();
                    FSInforme_Categorias.Visible = true;
                }
                else
                {
                    lblInformeAbarrote.Text = "";
                    lblInformeCarnes.Text = "";
                    lblInformeFrutasYVerduras.Text = "";
                    lblInformeDesechables.Text = "";
                    lblInformePlatillos.Text = "";
                    lblInformeTotal.Text = "";
                    FSInforme_Categorias.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }
        private void informacion_LlenadoListado()
        {
            try
            {
                if (Session["DatosListado" + hfIdInforme.Value] != null)
                {
                    List<DatoListado> listaDatosListado = (List<DatoListado>)Session["DatosListado" + hfIdInforme.Value];
                    gvListadoGeneral.DataSource = listaDatosListado.ToList();
                    gvListadoGeneral.DataBind();
                    FSInforme_Listado_General.Visible = true;

                    gvListadoProveedor.DataSource = null;
                    gvListadoProveedor.DataBind();
                    FSInforme_Listado_Proveedor.Visible = false;
                }
                else
                {
                    if (Session["DatosListadoParaProveedor" + hfIdInforme.Value] != null)
                    {
                        List<DatoListadoProveedor> listadoParaProveedor = (List<DatoListadoProveedor>)Session["DatosListadoParaProveedor" + hfIdInforme.Value];
                        gvListadoProveedor.DataSource = listadoParaProveedor.OrderBy(l => l.PeriodoConsumoSolicitud).ToList();
                        gvListadoProveedor.DataBind();
                        FSInforme_Listado_Proveedor.Visible = true;
                    }
                    else
                    {
                        gvListadoProveedor.DataSource = null;
                        gvListadoProveedor.DataBind();
                        FSInforme_Listado_Proveedor.Visible = false;
                    }
                    gvListadoGeneral.DataSource = null;
                    gvListadoGeneral.DataBind();
                    FSInforme_Listado_General.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }
        private void informacion_LlenadoDatosPrecisos()
        {
            try
            {
                if (Session["DatosPrecisos" + hfIdInforme.Value] != null)
                {
                    string[] datosPrecisos = (string[])Session["DatosPrecisos" + hfIdInforme.Value];
                    lblInformeMaximo.Text = datosPrecisos[(int)TipoDatoPreciso.MAXIMO];
                    lblInformeMinimo.Text = datosPrecisos[(int)TipoDatoPreciso.MINIMO];
                    lblInformePromedio.Text = datosPrecisos[(int)TipoDatoPreciso.PROMEDIO];
                    FSInforme_Datos.Visible = true;
                }
                else
                {
                    lblInformeMaximo.Text = "";
                    lblInformeMinimo.Text = "";
                    lblInformePromedio.Text = "";
                    FSInforme_Datos.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }
        private void informacion_LlenadoListadoProveedor()
        {
            try
            {
                if (Session["DatosListadoProveedor" + hfIdInforme.Value] != null)
                {
                    List<DatoProveedorCorto> listaDatosListadoProveedor = (List<DatoProveedorCorto>)Session["DatosListadoProveedor" + hfIdInforme.Value];
                    if (listaDatosListadoProveedor != null && listaDatosListadoProveedor.Count > 0)
                    {
                        gvProveedoresCorto.DataSource = listaDatosListadoProveedor.ToList();
                        gvProveedoresCorto.DataBind();
                        FSInforme_Proveedores.Visible = true;
                    }
                    else
                    {
                        gvProveedoresCorto.DataSource = null;
                        gvProveedoresCorto.DataBind();
                        FSInforme_Proveedores.Visible = false;
                    }
                }
                else
                {
                    gvProveedoresCorto.DataSource = null;
                    gvProveedoresCorto.DataBind();
                    FSInforme_Proveedores.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }
        private void informacion_LlenadoListadoSolSeg()
        {
            try
            {
                if (Session["DatosListadoSolSeg" + hfIdInforme.Value] != null)
                {
                    List<DatoListadoSolicitudSegmento> listadoParaSolSeg = (List<DatoListadoSolicitudSegmento>)Session["DatosListadoSolSeg" + hfIdInforme.Value];
                    gvSolicitudesSegmento.DataSource = listadoParaSolSeg.OrderBy(l => l.FolioSolicitud).ToList();
                    gvSolicitudesSegmento.DataBind();
                    FSInforme_Listado_SolSec.Visible = true;
                }
                else
                {
                    gvSolicitudesSegmento.DataSource = null;
                    gvSolicitudesSegmento.DataBind();
                    FSInforme_Listado_SolSec.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }




        private void generarDatosPrecisos(List<DatoListado> listaitems)
        {
            if (listaitems != null && listaitems.Count > 0)
            {
                DatoListado datoMax = new DatoListado();
                DatoListado datoMin = new DatoListado();
                decimal cantidadTotal = 0;
                foreach (DatoListado dato in listaitems)
                {
                    if (dato.CantidadItem > datoMax.CantidadItem || datoMax.CantidadItem == 0)
                    {
                        datoMax = dato;
                    }
                    if (dato.CantidadItem < datoMin.CantidadItem || datoMin.CantidadItem == 0)
                    {
                        datoMin = dato;
                    }
                    cantidadTotal += dato.CantidadItem;
                }
                string[] datosPrecisos = new string[3];
                datosPrecisos[(int)TipoDatoPreciso.MAXIMO] = datoMax.DescripcionItem.ToUpper() + " => " + String.Format("{0:C}", datoMax.CantidadItem);
                datosPrecisos[(int)TipoDatoPreciso.MINIMO] = datoMin.DescripcionItem.ToUpper() + " => " + String.Format("{0:C}", datoMin.CantidadItem);
                datosPrecisos[(int)TipoDatoPreciso.PROMEDIO] = String.Format("{0:C}", cantidadTotal / (listaitems.Count() == 0 ? 1 : listaitems.Count()));
                Session["DatosPrecisos" + hfIdInforme.Value] = datosPrecisos;
            }
        }
        protected void gvListadoGeneral_Sorting(object sender, GridViewSortEventArgs e)
        {
            List<DatoListado> listaDatosListado = (List<DatoListado>)Session["DatosListado"];
            var listado = listaDatosListado;
            //var listadoGridView = gvListado.DataSource as List<DatoListado>;
            SortDirection direccionAnterior = Session["OrdenColumna" + e.SortExpression] != null ? (SortDirection)Session["OrdenColumna" + e.SortExpression] : SortDirection.Ascending;
            if (e.SortExpression.Equals("DescripcionItem"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListado.OrderByDescending(dl => dl.DescripcionItem).ToList();
                    Session["OrdenColumna" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListado.OrderBy(dl => dl.DescripcionItem).ToList();
                    Session["OrdenColumna" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            if (e.SortExpression.Equals("CantidadItem"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListado.OrderByDescending(dl => dl.CantidadItem).ToList();
                    Session["OrdenColumna" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListado.OrderBy(dl => dl.CantidadItem).ToList();
                    Session["OrdenColumna" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            gvListadoGeneral.DataSource = listado;
            gvListadoGeneral.DataBind();
        }
        protected void gvProveedoresCorto_Sorting(object sender, GridViewSortEventArgs e)
        {
            List<DatoProveedorCorto> listaDatosListadoProveedor = (List<DatoProveedorCorto>)Session["DatosListadoProveedor" + hfIdInforme.Value];
            var listado = listaDatosListadoProveedor;
            SortDirection direccionAnterior = Session["OrdenColumnaProv" + e.SortExpression] != null ? (SortDirection)Session["OrdenColumnaProv" + e.SortExpression] : SortDirection.Ascending;
            if (e.SortExpression.Equals("DescripcionItemProv"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListadoProveedor.OrderByDescending(dl => dl.DescripcionItemProv).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListadoProveedor.OrderBy(dl => dl.DescripcionItemProv).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            else if (e.SortExpression.Equals("TotalArticulos"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListadoProveedor.OrderByDescending(dl => dl.TotalArticulos).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListadoProveedor.OrderBy(dl => dl.TotalArticulos).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            else if (e.SortExpression.Equals("PorcentajeSolicitado"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListadoProveedor.OrderByDescending(dl => dl.PorcentajeSolicitado).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListadoProveedor.OrderBy(dl => dl.PorcentajeSolicitado).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            else if (e.SortExpression.Equals("CantidadItemProv"))
            {
                if (direccionAnterior == SortDirection.Ascending)
                {
                    listado = listaDatosListadoProveedor.OrderByDescending(dl => dl.CantidadItemProv).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Descending;
                }
                else if (direccionAnterior == SortDirection.Descending)
                {
                    listado = listaDatosListadoProveedor.OrderBy(dl => dl.CantidadItemProv).ToList();
                    Session["OrdenColumnaProv" + e.SortExpression] = SortDirection.Ascending;
                }
            }
            gvProveedoresCorto.DataSource = listado;
            gvProveedoresCorto.DataBind();
        }
        private string crearPeriodoInforme(DateTime fechaInicio, DateTime fechaFinal, int opcion)
        {
            string periodo = "";
            try
            {
                string[] fInicio = fechaInicio.ToString().Split('/');
                string[] fFinal = fechaFinal.ToString().Split('/');
                switch (opcion)
                {
                    case (int)TipoFiltro.NINGUNO:
                        {
                            //SI SON IGUALES = 'EL DÍA 11 DE FEBRERO DE 2014'
                            if (fechaInicio == fechaFinal)
                                periodo = "INFORME DEL DÍA " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year;
                            //SI ES EL MISMO MES Y AÑO = 'DEL 11 AL 15 DE FEBRERO DE 2014'
                            else if (fechaInicio.Month == fechaFinal.Month && fechaInicio.Year == fechaFinal.Year)
                                periodo = "INFORME DEL " + fInicio[0] + " AL " + fFinal[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year;
                            //SI ES EL MISMO AÑO = 'DEL 11 DE FEBRERO AL 15 DE MARZO DE 2014'
                            else if (fechaInicio.Year == fechaFinal.Year)
                                periodo = "INFORME DEL " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " AL " + fFinal[0] + " DE " + mesesNombre[fechaFinal.Month] + " DE " + fechaFinal.Year;
                            //SI ES TODO DIFERENTE = 'DEL 11 DE FEBRERO DE 2014 AL 15 DE MARZO DE 2015'
                            else periodo = "INFORME DEL " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year + " AL " + fFinal[0] + " DE " + mesesNombre[fechaFinal.Month] + " DE " + fechaFinal.Year;
                            break;
                        }
                    case (int)TipoFiltro.DIA:
                        {
                            //'EL DÍA 11 DE FEBRERO DE 2014'
                            periodo = " INFORME DEL DÍA " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year;
                            break;
                        }
                    case (int)TipoFiltro.MES:
                        {
                            //'EL MES DE ENERO DE 2015'
                            DateTime fechaMes = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                            periodo = "INFORME DEL MES DE " + mesesNombre[fechaMes.Month] + " DE " + fechaMes.Year;
                            break;
                        }
                    case (int)TipoFiltro.ANO:
                        {
                            //'EL AÑO 2015'
                            DateTime fechaAnio = Convert.ToDateTime(txtFiltro_FechaInicio.Text);
                            periodo = "INFORME DEL AÑO " + fechaAnio.Year;
                            break;
                        }
                    case (int)TipoFiltro.PERIODO:
                        {
                            //SI SON IGUALES = 'EL DÍA 11 DE FEBRERO DE 2014'
                            if (fechaInicio == fechaFinal)
                                periodo = "INFORME DEL DÍA " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year;
                            //SI ES EL MISMO MES Y AÑO = 'DEL 11 AL 15 DE FEBRERO DE 2014'
                            else if (fechaInicio.Month == fechaFinal.Month && fechaInicio.Year == fechaFinal.Year)
                                periodo = "INFORME DEL " + fInicio[0] + " AL " + fFinal[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year;
                            //SI ES EL MISMO AÑO = 'DEL 11 DE FEBRERO AL 15 DE MARZO DE 2014'
                            else if (fechaInicio.Year == fechaFinal.Year)
                                periodo = "INFORME DEL " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " AL " + fFinal[0] + " DE " + mesesNombre[fechaFinal.Month] + " DE " + fechaFinal.Year;
                            //SI ES TODO DIFERENTE = 'DEL 11 DE FEBRERO DE 2014 AL 15 DE MARZO DE 2015'
                            else periodo = "INFORME DEL " + fInicio[0] + " DE " + mesesNombre[fechaInicio.Month] + " DE " + fechaInicio.Year + " AL " + fFinal[0] + " DE " + mesesNombre[fechaFinal.Month] + " DE " + fechaFinal.Year;
                            break;
                        }
                    default: break;
                }
                return periodo;
            }
            catch (Exception ex)
            {
                return periodo;
            }
        }
        #endregion

        protected void gvListadoProveedor_Sorting(object sender, GridViewSortEventArgs e)
        {

        }

        protected void txtFolioSolicitud_TextChanged(object sender, EventArgs e)
        {

        }

        //protected void timPrueba_Tick(object sender, EventArgs e)
        //{
        //    if (Session["idPrueba"] != null)
        //        lblDummy.Text = Session["idPrueba"].ToString();
        //}
    }
}