using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;
using DotNet.Highcharts.Options;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Enums;

namespace alimentos.Pruebas
{
    public partial class NuevasHerramientas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //llenarGrafica();
        }

        protected void ddlDestinos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //protected void llenarGrafica()
        //{
        //    alimentacionEntities ctx = new alimentacionEntities();
        //    List<vDatosParaMapa> datosMapa = ctx.vDatosParaMapa.ToList();
        //    string[] leyendas = new string[datosMapa.Count];
        //    object[] datosSolicitudes = new object[datosMapa.Count];
        //    object[] datosMonetarios = new object[datosMapa.Count];
        //    object[] datosElementos = new object[datosMapa.Count];
        //    int i = 0;
        //    foreach (vDatosParaMapa dato in datosMapa)
        //    {
        //        datosSolicitudes[i] = new object[] { dato.Destino, dato.C_Total_de_Solicitudes };
        //        datosMonetarios[i] = new object[] { dato.Destino, dato.Total___Solicitud_Cantidad };
        //        datosElementos[i] = new object[] { dato.Destino, dato.No__Elementos___Solicitud };
        //        i++;
        //    }

        //    #region Gráfica - Solicitudes
        //    DotNet.Highcharts.Highcharts chartSolicitudes = new DotNet.Highcharts.Highcharts("chartSolicitudes")
        //        .InitChart(new Chart { PlotShadow = false })
        //        .SetTitle(new Title { Text = "Solicitudes totales por destino" })
        //        .SetTooltip(new Tooltip { Formatter = "function() { return '<b>'+ this.point.name +'</b>:'+ this.y; }" })
        //        .SetPlotOptions(new PlotOptions
        //        {
        //            Pie = new PlotOptionsPie
        //            {
        //                AllowPointSelect = true,
        //                Cursor = Cursors.Pointer,
        //                DataLabels = new PlotOptionsPieDataLabels
        //                {
        //                    Formatter = "function() { return '<b>'+ this.point.name +'</b>:'+ this.y; }"
        //                }
        //            }
        //        })
        //   .SetSeries(new Series
        //   {
        //       Type = ChartTypes.Pie,
        //       Data = new Data(datosSolicitudes)
        //   })
        //   ;
        //    ltrChart_CantSolicitudes.Text = chartSolicitudes.ToHtmlString();
        //    #endregion

        //    #region Gráfica - Monetaria
        //    DotNet.Highcharts.Highcharts chartMonetaria = new DotNet.Highcharts.Highcharts("chartMonetaria")
        //        .InitChart(new Chart { PlotShadow = false })
        //        .SetTitle(new Title { Text = "Cantidad solicitada ($)" })
        //        .SetTooltip(new Tooltip { Formatter = "function() { return '<b>'+ this.point.name +'</b>: $'+ this.y; }" })
        //        .SetPlotOptions(new PlotOptions
        //            {
        //                Pie = new PlotOptionsPie
        //                        {
        //                            AllowPointSelect = true,
        //                            Cursor = Cursors.Pointer,
        //                            DataLabels = new PlotOptionsPieDataLabels
        //                            {
        //                                Formatter = "function() { return '<b>'+ this.point.name +'</b>: $'+ this.y; }"
        //                            }
        //                        }
        //            })
        //   .SetSeries(new Series
        //   {
        //       Type = ChartTypes.Pie,
        //       Data = new Data(datosMonetarios)
        //   })
        //   ;
        //    ltrChart_CantMonetarias.Text = chartMonetaria.ToHtmlString();
        //    #endregion

        //    #region Gráfica - Elementos
        //    DotNet.Highcharts.Highcharts chartElementos = new DotNet.Highcharts.Highcharts("chartElementos")
        //        .InitChart(new Chart { PlotShadow = false })
        //        .SetTitle(new Title { Text = "Número de elementos por destino" })
        //        .SetTooltip(new Tooltip { Formatter = "function() { return '<b>'+ this.point.name +'</b>:'+ this.y; }" })
        //        .SetPlotOptions(new PlotOptions
        //        {
        //            Pie = new PlotOptionsPie
        //            {
        //                AllowPointSelect = true,
        //                Cursor = Cursors.Pointer,
        //                DataLabels = new PlotOptionsPieDataLabels
        //                {
        //                    Formatter = "function() { return '<b>'+ this.point.name +'</b>:'+ this.y; }"
        //                }
        //            }
        //        })
        //   .SetSeries(new Series
        //   {
        //       Type = ChartTypes.Pie,
        //       Data = new Data(datosElementos)
        //   })
        //   ;
        //    ltrChart_CantidadElementos.Text = chartElementos.ToHtmlString();
        //    #endregion

        //    #region Otras formas de hacer gráficas
        //    //    ////alimentacionEntities ctx = new alimentacionEntities();
        //    //    ////var listaUsuarios = ctx.vUsuarios.ToList();
        //    //    ////string[] x = new string[listaUsuarios.Count];
        //    //    ////decimal[] y = new decimal[listaUsuarios.Count];
        //    //    ////for (int i = 0; i < listaUsuarios.Count; i++)
        //    //    ////{
        //    //    ////    x[i] = listaUsuarios[i].UserName.ToString();
        //    //    ////    y[i] = i;
        //    //    ////}
        //    //    ////lcGraficaPedidos.Series.Add(new AjaxControlToolkit.LineChartSeries { Name="Usuarios", Data=y});
        //    //    ////lcGraficaPedidos.CategoriesAxis = string.Join(",",x);
        //    //    ////lcGraficaPedidos.ToolTip = x[1];
        //    //    ////lcGraficaPedidos.ChartTitle = "NOMBRES Y USUARIOS";
        //    //    ////lcGraficaPedidos.Visible=true;

        //    //    //alimentacionEntities ctx = new alimentacionEntities();
        //    //    //var listaUsuarios = ctx.vUsuarios.ToList();
        //    //    //string[] x = new string[listaUsuarios.Count];
        //    //    //decimal[] y = new decimal[listaUsuarios.Count];
        //    //    //for (int i = 0; i < listaUsuarios.Count; i++)
        //    //    //{
        //    //    //    x[i] = listaUsuarios[i].UserName.ToString();
        //    //    //    y[i] = i;
        //    //    //}
        //    //    //lcGraficaPedidos.Series.Add(new AjaxControlToolkit.LineChartSeries { Name = "Usuarios", Data = y });
        //    //    //lcGraficaPedidos.CategoriesAxis = string.Join(",", x);
        //    //    //lcGraficaPedidos.ToolTip = x[1];
        //    //    //lcGraficaPedidos.ChartTitle = "NOMBRES Y USUARIOS";
        //    //    //lcGraficaPedidos.Visible = true;

        //    //    alimentacionEntities ctx = new alimentacionEntities();
        //    //    List<vDatosParaMapa> datosMapa = ctx.vDatosParaMapa.ToList();
        //    //    string[] leyendas = new string[datosMapa.Count];
        //    //    object[] datos = new object[datosMapa.Count];
        //    //    int i = 0;
        //    //    foreach (vDatosParaMapa dato in datosMapa)
        //    //    {
        //    //        //leyendas[i] = dato.Destino;
        //    //        //datos[i] = Convert.ToDecimal(dato.Total___Solicitud_Cantidad);
        //    //        //conjuntoDato[0] = dato.Destino;
        //    //        //conjuntoDato[1] = dato.Total___Solicitud_Cantidad;
        //    //        datos[i] = new object[] { dato.Destino, dato.Total___Solicitud_Cantidad };
        //    //        i++;
        //    //    }
        //    //    DotNet.Highcharts.Highcharts chart = new DotNet.Highcharts.Highcharts("chart")
        //    //        //.SetXAxis(new XAxis
        //    //        //{
        //    //        //    //Categories = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" }
        //    //        //  Categories = leyendas
        //    //        //})
        //    //        .InitChart(new Chart { PlotShadow = false })
        //    //                .SetTitle(new Title { Text = "Cantidad solicitada ($)" })
        //    //                .SetTooltip(new Tooltip { Formatter = "function() { return '<b>'+ this.point.name +'</b>: $'+ this.y; }" })
        //    //        .SetPlotOptions(new PlotOptions
        //    //                        {
        //    //                            Pie = new PlotOptionsPie
        //    //                                  {
        //    //                                      AllowPointSelect = true,
        //    //                                      Cursor = Cursors.Pointer,
        //    //                                      DataLabels = new PlotOptionsPieDataLabels
        //    //                                                   {
        //    //                                                       Formatter = "function() { return '<b>'+ this.point.name +'</b>: $'+ this.y; }"
        //    //                                                   }
        //    //                                  }
        //    //                        })
        //    //   .SetSeries(new Series
        //    //   {
        //    //       Type = ChartTypes.Pie,
        //    //       //Data = new Data(new object[] { 29.9, 71.5, 106.4, 129.2, 144.0, 176.0, 135.6, 148.5, 216.4, 194.1, 95.6, 54.4 })
        //    //       Data = new Data(datos)
        //    //   })
        //    //   ;
        //    //    ltrChart.Text = chart.ToHtmlString();
        //    //}

        //    ////    public ActionResult PieChart()
        //    ////{
        //    ////    Highcharts chart = new Highcharts("chart")
        //    ////        .InitChart(new Chart { PlotShadow = false })
        //    ////        .SetTitle(new Title { Text = "Browser market shares at a specific website, 2010" })
        //    ////        .SetTooltip(new Tooltip { Formatter = "function() { return '<b>'+ this.point.name +'</b>: '+ this.percentage +' %'; }" })
        //    ////        .SetPlotOptions(new PlotOptions
        //    ////                        {
        //    ////                            Pie = new PlotOptionsPie
        //    ////                                  {
        //    ////                                      AllowPointSelect = true,
        //    ////                                      Cursor = Cursors.Pointer,
        //    ////                                      DataLabels = new PlotOptionsPieDataLabels
        //    ////                                                   {
        //    ////                                                       Color = ColorTranslator.FromHtml("#000000"),
        //    ////                                                       ConnectorColor = ColorTranslator.FromHtml("#000000"),
        //    ////                                                       Formatter = "function() { return '<b>'+ this.point.name +'</b>: '+ this.percentage +' %'; }"
        //    ////                                                   }
        //    ////                                  }
        //    ////                        })
        //    ////        .SetSeries(new Series
        //    ////                   {
        //    ////                       Type = ChartTypes.Pie,
        //    ////                       Name = "Browser share",
        //    ////                       Data = new Data(new object[]
        //    ////                                       {
        //    ////                                           new object[] { "Firefox", 45.0 },
        //    ////                                           new object[] { "IE", 26.8 },
        //    ////                                           new Point
        //    ////                                           {
        //    ////                                               Name = "Chrome",
        //    ////                                               Y = 12.8,
        //    ////                                               Sliced = true,
        //    ////                                               Selected = true
        //    ////                                           },
        //    ////                                           new object[] { "Safari", 8.5 },
        //    ////                                           new object[] { "Opera", 6.2 },
        //    ////                                           new object[] { "Others", 0.7 }
        //    ////                                       })
        //    ////                   });

        //    ////    return View(chart);
        //    ////}

        //    ////        <ajaxToolkit:LineChart ID="LineChart1" runat="server" 
        //    ////ChartWidth="450" ChartHeight="300" ChartType="Basic" 
        //    ////ChartTitle="United States versus European Widget Production" 
        //    ////CategoriesAxis="2007,2008,2009,2010,2011,2012" 
        //    ////ChartTitleColor="#0E426C" CategoryAxisLineColor="#D08AD9" 
        //    ////ValueAxisLineColor="#D08AD9" BaseLineColor="#A156AB">
        //    ////<Series>
        //    ////    <ajaxToolkit:LineChartSeries Name="United States" 
        //    ////    LineColor="#6C1E83" Data="110, 189, 255, 95, 107, 140" />
        //    ////    <ajaxToolkit:LineChartSeries Name="Europe"  
        //    ////    LineColor="#D08AD9" Data="49, 77, 95, 68, 70, 79" />
        //    ////</Series>
        //    ////</ajaxToolkit:LineChart>

        //    ////protected void Compare(object sender, EventArgs e)
        //    ////{
        //    ////    string query = string.Format("select datepart(year, orderdate) Year, count(datepart(year, orderdate)) TotalOrders from orders where shipcountry = '{0}' group by datepart(year, orderdate)", ddlCountry1.SelectedItem.Value);
        //    ////    DataTable dt = GetData(query);

        //    ////    string[] x = new string[dt.Rows.Count];
        //    ////    decimal[] y = new decimal[dt.Rows.Count];
        //    ////    for (int i = 0; i < dt.Rows.Count; i++)
        //    ////    {
        //    ////        x[i] = dt.Rows[i][0].ToString();
        //    ////        y[i] = Convert.ToInt32(dt.Rows[i][1]);
        //    ////    }
        //    ////    LineChart1.Series.Add(new AjaxControlToolkit.LineChartSeries { Name = ddlCountry1.SelectedItem.Value, Data = y });

        //    ////    query = string.Format("select datepart(year, orderdate) Year, count(datepart(year, orderdate)) TotalOrders from orders where shipcountry = '{0}' group by datepart(year, orderdate)", ddlCountry2.SelectedItem.Value);
        //    ////    dt = GetData(query);

        //    ////    y = new decimal[dt.Rows.Count];
        //    ////    for (int i = 0; i < dt.Rows.Count; i++)
        //    ////    {
        //    ////        x[i] = dt.Rows[i][0].ToString();
        //    ////        y[i] = Convert.ToInt32(dt.Rows[i][1]);
        //    ////    }
        //    ////    LineChart1.Series.Add(new AjaxControlToolkit.LineChartSeries { Name = ddlCountry2.SelectedItem.Value, Data = y });
        //    ////    LineChart1.CategoriesAxis = string.Join(",", x);

        //    ////    LineChart1.ChartTitle = string.Format("{0} and {1} Order Distribution", ddlCountry1.SelectedItem.Value, ddlCountry2.SelectedItem.Value);
        //    ////    LineChart1.Visible = true;
        //    ////}
        //    #endregion
        //}
    }




}