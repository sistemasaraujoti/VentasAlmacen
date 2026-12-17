

//$('#Text1').val('h');
//$('#Text2').val('o');
//$('#Text3').val('l');
//$('#Text4').val('a');

//Sys.Application.add_load(function () {
var codlocal = localStorage.getItem("xCodLocal");
var numero_serie = localStorage.getItem("xNumeroSerie");
var numero_documento = localStorage.getItem("xNumeroCorrelativo");
var codocumento = localStorage.getItem("xCodDocumento");

    

    //alert(codlocal + ' ' + numero_serie + ' ' + numero_documento + ' ' + codocumento);

$('[id$=txtcodlocal]').val(codlocal);
$('[id$=txtcodocumento]').val(codocumento);
$('[id$=txtnumeroserie]').val(numero_serie);
$('[id$=txtnumerocorrelativo]').val(numero_documento);

    //$.ajax({
    //    type: "POST",
    //    url: "RptImprimirComprobante.aspx/GetCurrentTime",
    //    data: '{ycodlocal: "' + codlocal + '" }',
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    success: function (response) {
    //        $('[id$=txtcodlocal]').val(codlocal);
    //    },
    //    failure: function (response) {
    //        alert(response.d);
    //    }
    //});
//});