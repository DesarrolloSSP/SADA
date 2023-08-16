function JSFechaHora() {
    var FechaHora = new Date();
    var Meses = new Array("Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre");
    var Fecha = FechaHora.getDate() + " " + Meses[FechaHora.getMonth()] + " " + FechaHora.getFullYear();
    var Hora = FechaHora.getHours()
    var Minuto = FechaHora.getMinutes()
    var Segundo = FechaHora.getSeconds()
    if (Hora < 10) { Hora = "0" + Hora }
    if (Minuto < 10) { Minuto = "0" + Minuto }
    if (Segundo < 10) { Segundo = "0" + Segundo }
    var HoraFinal = Hora + ":" + Minuto + ":" + Segundo
    JSEscribe("IDCabeceraFechaHora", "Xalapa, Ver. <br /> " + HoraFinal + " Hrs. <br /> " + Fecha);
    setTimeout("JSFechaHora()", 1000);
}