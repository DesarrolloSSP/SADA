<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevasHerramientas.aspx.cs" Inherits="alimentos.Pruebas.NuevasHerramientas" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
        <script src="<%= ResolveUrl("~/Scripts/jquery-1.8.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/jquery-ui-1.8.24.min.js") %>"></script>
    <link rel="stylesheet" href="Content/themes/base/jquery.ui.autocomplete.css" />
    <link rel="stylesheet" href="Content/themes/base/jquery-ui.css" />
    <script src="../Scripts/Highcharts-4.0.1/js/highcharts.js" type="text/javascript"></script>


    <meta charset="utf-8">
  <title>jQuery UI Autocomplete - Combobox</title>
 
  


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="FeaturedContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="updPanel_Prueba" runat="server">
        <ContentTemplate>
    <%--    <asp:DropDownList ID="x" runat="server" DataSourceID="SqlDataSourceSolicitudes" DataTextField="folio" DataValueField="TotalArticulos">
    </asp:DropDownList>
    <asp:SqlDataSource ID="SqlDataSourceSolicitudes" runat="server" ConnectionString="Data Source=10.8.3.112;Initial Catalog=alimentacion_copy;User ID=desarrollo;Password=desarrollo2013;MultipleActiveResultSets=True;Application Name=EntityFramework" ProviderName="System.Data.SqlClient" SelectCommand="SELECT TOP (100) PERCENT solicitud_articulos.folio, solicitud_articulos.id AS IDSolicitud, COUNT(ARTDET.id) AS TotalArticulos, CASE WHEN Cantidades_1.ARTS_CATEGORIA1 IS NULL THEN 0 ELSE Cantidades_1.ARTS_CATEGORIA1 END AS Art_Cat_1, CASE WHEN Cantidades_2.ARTS_CATEGORIA2 IS NULL THEN 0 ELSE Cantidades_2.ARTS_CATEGORIA2 END AS Art_Cat_2, CASE WHEN Cantidades_3.ARTS_CATEGORIA3 IS NULL THEN 0 ELSE Cantidades_3.ARTS_CATEGORIA3 END AS Art_Cat_3, CASE WHEN Cantidades_4.ARTS_CATEGORIA4 IS NULL THEN 0 ELSE Cantidades_4.ARTS_CATEGORIA4 END AS Art_Cat_4 FROM solicitud_art_details AS ARTDET INNER JOIN cat_licitacion ON ARTDET.id_art_lic = cat_licitacion.idarticulo INNER JOIN solicitud_articulos ON ARTDET.id_solicitud = solicitud_articulos.id LEFT OUTER JOIN (SELECT TOP (100) PERCENT ISNULL(COUNT(X_1.id), 0) AS ARTS_CATEGORIA1, X_1.id_solicitud AS ID_Solicitud FROM solicitud_art_details AS X_1 INNER JOIN cat_licitacion AS cat_licitacion_1 ON X_1.id_art_lic = cat_licitacion_1.idarticulo WHERE (cat_licitacion_1.idtipocategoria = 1) GROUP BY X_1.id_solicitud ORDER BY ID_Solicitud) AS Cantidades_1 ON ARTDET.id_solicitud = Cantidades_1.ID_Solicitud LEFT OUTER JOIN (SELECT TOP (100) PERCENT ISNULL(COUNT(X_2.id), 0) AS ARTS_CATEGORIA2, X_2.id_solicitud AS ID_Solicitud FROM solicitud_art_details AS X_2 INNER JOIN cat_licitacion AS cat_licitacion_2 ON X_2.id_art_lic = cat_licitacion_2.idarticulo WHERE (cat_licitacion_2.idtipocategoria = 2) GROUP BY X_2.id_solicitud ORDER BY ID_Solicitud) AS Cantidades_2 ON ARTDET.id_solicitud = Cantidades_2.ID_Solicitud LEFT OUTER JOIN (SELECT TOP (100) PERCENT ISNULL(COUNT(X_3.id), 0) AS ARTS_CATEGORIA3, X_3.id_solicitud AS ID_Solicitud FROM solicitud_art_details AS X_3 INNER JOIN cat_licitacion AS cat_licitacion_3 ON X_3.id_art_lic = cat_licitacion_3.idarticulo WHERE (cat_licitacion_3.idtipocategoria = 3) GROUP BY X_3.id_solicitud ORDER BY ID_Solicitud) AS Cantidades_3 ON ARTDET.id_solicitud = Cantidades_3.ID_Solicitud LEFT OUTER JOIN (SELECT TOP (100) PERCENT ISNULL(COUNT(X_4.id), 0) AS ARTS_CATEGORIA4, X_4.id_solicitud AS ID_Solicitud FROM solicitud_art_details AS X_4 INNER JOIN cat_licitacion AS cat_licitacion_4 ON X_4.id_art_lic = cat_licitacion_4.idarticulo WHERE (cat_licitacion_4.idtipocategoria = 4) GROUP BY X_4.id_solicitud ORDER BY ID_Solicitud) AS Cantidades_4 ON ARTDET.id_solicitud = Cantidades_4.ID_Solicitud GROUP BY solicitud_articulos.folio, solicitud_articulos.id, Cantidades_1.ARTS_CATEGORIA1, Cantidades_2.ARTS_CATEGORIA2, Cantidades_3.ARTS_CATEGORIA3, Cantidades_4.ARTS_CATEGORIA4 ORDER BY solicitud_articulos.folio">
    </asp:SqlDataSource>
    <asp:DropDownList ID="ddlDestinos" runat="server" AutoPostBack="True" AppendDataBoundItems="True" DataSourceID="eds_Destinos" DataTextField="delegacion" DataValueField="iddelegacion" OnSelectedIndexChanged="ddlDestinos_SelectedIndexChanged">
       <asp:ListItem Value="0" Text="-SELECCIONE-"></asp:ListItem>
   </asp:DropDownList>
    <asp:EntityDataSource ID="eds_Destinos" runat="server" ConnectionString="name=alimentacionEntities" DefaultContainerName="alimentacionEntities" EnableFlattening="False" EntitySetName="delegaciones">
    </asp:EntityDataSource>
    <br />
    <fieldset>
        <legend> GRÁFICA DE PRUEBA</legend>
        <ajaxToolkit:LineChart ID="LineChart1" runat="server" 
ChartWidth="450" ChartHeight="300" ChartType="Basic" 
ChartTitle="United States versus European Widget Production" 
CategoriesAxis="2007,2008,2009,2010,2011,2012" 
ChartTitleColor="#0E426C" CategoryAxisLineColor="#D08AD9" 
ValueAxisLineColor="#D08AD9" BaseLineColor="#A156AB" >
<Series>
    <ajaxToolkit:LineChartSeries Name="United States" 
    LineColor="#6C1E83" Data="110, 189, 255, 95, 107, 140" />
    <ajaxToolkit:LineChartSeries Name="Europe"  
    LineColor="#D08AD9" Data="49, 77, 95, 68, 70, 79" />
</Series>
</ajaxToolkit:LineChart>
    </fieldset>
    <fieldset>
        <legend> GRÁFICA CON DATOS DE BD</legend>
        <ajaxToolkit:LineChart ID="lcGraficaPedidos" runat="server" ChartHeight="300" ChartWidth="1500"
        ChartType="Basic" Visible="false" ChartTitleColor="#0E426C" CategoryAxisLineColor="#D08AD9"></ajaxToolkit:LineChart>
    </fieldset>
    <fieldset>
        <legend> GRÁFICA DE MS</legend>
        <asp:Chart ID="Chart1" runat="server" DataSourceID="eds_Destinos" Palette="EarthTones">
            <Series>
                <asp:Series Name="Series1" ChartType="Line" YValuesPerPoint="6"></asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1" Area3DStyle-Enable3D="True"></asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
    </fieldset>--%>
    <table style="width: 100%; height: 400px;">
        <tr>
            <td>
                <fieldset>
                    <legend>Cantidad de Solicitudes por Destino</legend>
                    <asp:Literal ID="ltrChart_CantSolicitudes" runat="server"></asp:Literal>

                </fieldset>
            </td>
            <td>
                <fieldset>
                    <legend>Cantidad ($ MNX) de la mas reciente solicitud por Destino</legend>
                    <asp:Literal ID="ltrChart_CantMonetarias" runat="server"></asp:Literal>
                </fieldset>
            </td>
            <td>
                <fieldset>
                    <legend>Cantidad de elementos de la mas reciente solicitud por Destino</legend>
                    <asp:Literal ID="ltrChart_CantidadElementos" runat="server"></asp:Literal>
                </fieldset>
            </td>
        </tr>
    </table>



     <style>
  .custom-combobox {
    position: relative;
    display: inline-block;
  }
  .custom-combobox-toggle {
    position: absolute;
    top: 0;
    bottom: 0;
    margin-left: -1px;
    padding: 0;
  }
  .custom-combobox-input {
    margin: 0;
    padding: 5px 10px;
  }
  </style>
    <script>
        (function ($) {
            $.widget("custom.combobox", {
                _create: function () {
                    this.wrapper = $("<span>")
                      .addClass("custom-combobox")
                      .insertAfter(this.element);

                    this.element.hide();
                    this._createAutocomplete();
                    this._createShowAllButton();
                },

                _createAutocomplete: function () {
                    var selected = this.element.children(":selected"),
                      value = selected.val() ? selected.text() : "";

                    this.input = $("<input>")
                      .appendTo(this.wrapper)
                      .val(value)
                      .attr("title", "")
                      .addClass("custom-combobox-input ui-widget ui-widget-content ui-state-default ui-corner-left")
                      .autocomplete({
                          delay: 0,
                          minLength: 0,
                          source: $.proxy(this, "_source")
                      })
                      .tooltip({
                          tooltipClass: "ui-state-highlight"
                      });

                    this._on(this.input, {
                        autocompleteselect: function (event, ui) {
                            ui.item.option.selected = true;
                            this._trigger("select", event, {
                                item: ui.item.option
                            });
                        },

                        autocompletechange: "_removeIfInvalid"
                    });
                },

                _createShowAllButton: function () {
                    var input = this.input,
                      wasOpen = false;

                    $("<a>")
                      .attr("tabIndex", -1)
                      .attr("title", "Show All Items")
                      .tooltip()
                      .appendTo(this.wrapper)
                      .button({
                          icons: {
                              primary: "ui-icon-triangle-1-s"
                          },
                          text: false
                      })
                      .removeClass("ui-corner-all")
                      .addClass("custom-combobox-toggle ui-corner-right")
                      .mousedown(function () {
                          wasOpen = input.autocomplete("widget").is(":visible");
                      })
                      .click(function () {
                          input.focus();

                          // Close if already visible
                          if (wasOpen) {
                              return;
                          }

                          // Pass empty string as value to search for, displaying all results
                          input.autocomplete("search", "");
                      });
                },

                _source: function (request, response) {
                    var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
                    response(this.element.children("option").map(function () {
                        var text = $(this).text();
                        if (this.value && (!request.term || matcher.test(text)))
                            return {
                                label: text,
                                value: text,
                                option: this
                            };
                    }));
                },

                _removeIfInvalid: function (event, ui) {

                    // Selected an item, nothing to do
                    if (ui.item) {
                        return;
                    }

                    // Search for a match (case-insensitive)
                    var value = this.input.val(),
                      valueLowerCase = value.toLowerCase(),
                      valid = false;
                    this.element.children("option").each(function () {
                        if ($(this).text().toLowerCase() === valueLowerCase) {
                            this.selected = valid = true;
                            return false;
                        }
                    });

                    // Found a match, nothing to do
                    if (valid) {
                        return;
                    }

                    // Remove invalid value
                    this.input
                      .val("")
                      .attr("title", value + " didn't match any item")
                      .tooltip("open");
                    this.element.val("");
                    this._delay(function () {
                        this.input.tooltip("close").attr("title", "");
                    }, 2500);
                    this.input.autocomplete("instance").term = "";
                },

                _destroy: function () {
                    this.wrapper.remove();
                    this.element.show();
                }
            });
        })(jQuery);

        $(function () {
            $("#combobox").combobox();
            $("#toggle").click(function () {
                $("#combobox").toggle();
            });
        });
  </script>

<%--<script>
    $.widget("ui.combobox", {
        _create: function () {
            var self = this;
            var select = this.element.hide(),
            selected = select.children(":selected"),
            value = selected.val() ? selected.text() : "";
            var input = $("<input />")
            .insertAfter(select)
            .val(value)
            .autocomplete({
                delay: 0,
                minLength: 0,
                source: function (request, response) {
                    var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
                    response(select.children("option").map(function () {
                        var text = $(this).text();
                        if (this.value && (!request.term || matcher.test(text)))
                            return {
                                label: text.replace(
                                new RegExp(
                                "(?![^&;]+;)(?!<[^<>]*)(" +
                                $.ui.autocomplete.escapeRegex(request.term) +
                                ")(?![^<>]*>)(?![^&;]+;)", "gi"),
                                "<strong>$1</strong>"),
                                value: text,
                                option: this
                            };
                    }));
                },
                select: function (event, ui) {
                    ui.item.option.selected = true;
                    self._trigger("selected", event, {
                        item: ui.item.option
                    });
                },
                change: function (event, ui) {
                    if (!ui.item) {
                        var matcher = new RegExp("^" + $.ui.autocomplete.escapeRegex($(this).val()) + "$", "i"),
                        valid = false;
                        select.children("option").each(function () {
                            if (this.value.match(matcher)) {
                                this.selected = valid = true;
                                return false;
                            }
                        });
                        if (!valid) {
                            // remove invalid value, as it didn't match anything
                            $(this).val("");
                            select.val("");
                            return false;
                        }
                    }
                }
            })
            .addClass("ui-widget ui-widget-content ui-corner-left");

            input.data("autocomplete")._renderItem = function (ul, item) {
                return $("<li></li>")
                .data("item.autocomplete", item)
                .append("<a>" + item.label + "</a>")
                .appendTo(ul);
            };

            $("<button> </button>")
            .attr("tabIndex", -1)
            .attr("title", "Show All Items")
            .insertAfter(input)
            .button({
                icons: {
                    primary: "ui-icon-triangle-1-s"
                },
                text: false
            })
            .removeClass("ui-corner-all")
            .addClass("ui-corner-right ui-button-icon")
            .click(function () {
                // close if already visible
                if (input.autocomplete("widget").is(":visible")) {
                    input.autocomplete("close");
                    return;
                }
                // pass empty string as value to search for, displaying all results
                input.autocomplete("search", "");
                input.focus();
            });
        }
    });
</script>--%>

<div class="ui-widget">
  <label>Your preferred programming language: </label>
  <select id="combobox">
    <option value="">Select one...</option>
    <option value="ActionScript">ActionScript</option>
    <option value="AppleScript">AppleScript</option>
    <option value="Asp">Asp</option>
    <option value="BASIC">BASIC</option>
    <option value="C">C</option>
    <option value="C++">C++</option>
    <option value="Clojure">Clojure</option>
    <option value="COBOL">COBOL</option>
    <option value="ColdFusion">ColdFusion</option>
    <option value="Erlang">Erlang</option>
    <option value="Fortran">Fortran</option>
    <option value="Groovy">Groovy</option>
    <option value="Haskell">Haskell</option>
    <option value="Java">Java</option>
    <option value="JavaScript">JavaScript</option>
    <option value="Lisp">Lisp</option>
    <option value="Perl">Perl</option>
    <option value="PHP">PHP</option>
    <option value="Python">Python</option>
    <option value="Ruby">Ruby</option>
    <option value="Scala">Scala</option>
    <option value="Scheme">Scheme</option>
  </select>
</div>
<button id="toggle">Show underlying select</button>
 
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
