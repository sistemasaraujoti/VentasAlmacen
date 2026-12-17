Sys.Application.add_load(function () {

    var fecha = new Date();
    var ano = fecha.getFullYear();
    //alert('El año actual es: ' + ano);
    $('#anio').text(ano);
    $('#anioV').text(ano);
})