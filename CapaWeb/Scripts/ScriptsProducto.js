
Sys.Application.add_load(function () {


 


    $('#btnAddProductos').click(function () {

        $('[id$=ddlestado]').val("0").change();
        $('[id$=ddlcategoria]').val("000").change();
        $('[id$=ddlmarca]').val("0000").change();
        $('[id$=ddlunidadmedida]').val("00").change();

    });

    //funcion captura valores
    $(".use-address").click(function () {
        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text();
            if (index == 0) {
                $('[id$=txtcodproductoeditar]').val(textval);
            }
            else if (index == 1) {
                //txtnombreproductoEditar
                $('[id$=txtnombreproductoEditar]').val(textval);
            }
            else if (index == 6) {
                //txtnombreproductoEditar
                $('[id$=txtconcentracionproductoEditar]').val(textval);
            }
            else if (index == 4) {
                if (textval == "A") {
                    $('[id$=ddlestadoEditar]').val("A").change();
                }
                else if (textval == "I") {
                    $('[id$=ddlestadoEditar]').val("I").change();
                }
            }
            else if (index == 12) {

                $('[id$=ddlmarcaEditar]').val(textval).change();

            }
            else if (index == 13) {

                $('[id$=ddlcategoriaEditar]').val(textval).change();
            }
            else if (index == 14) {

                $('[id$=ddlunidadmedidaEditar]').val(textval).change();
            }
            else if (index == 9) {
                var valorcompra = $.trim(textval.substring(4, 10));
                $('[id$=txtpreciocompraEditar]').val(valorcompra);
                  //$('[id$=txtpreciocompraEditar]').val(textval);
            }
            else if (index == 10) {
                var valorventa = $.trim(textval.substring(4, 10));
                $('[id$=txtprecioventaEditar]').val(valorventa);
                //$('[id$=txtprecioventaEditar]').val(textval);
            }
            else if (index == 7) {

                $('[id$=txtstockminimoEditar]').val(textval);
            }
            else if (index == 8) {

                $('[id$=txtstockmaximoEditar]').val(textval);
            }
            else if (index == 5) {

                $('[id$=txtunidadesproductoEditar]').val(textval);
            }
            else if (index == 11) {
                //SCRIPT PARA LEER CODIGO DE BARRAS CON LA LIBRERIA JsBarcode.all.min.js
                $("#CodiBarras").JsBarcode(textval, { displayValue: true, fontSize: 20 });
                //alert(textval);
                $('[id$=txtcodbarraseditar]').val(textval);
            }
        });
    });

    //funcion para imprimir
    function printCanvas() {
        const dataUrl = document.getElementById('CodiBarras').toDataURL();

        let windowContent = '<!DOCTYPE html>';
        windowContent += '<html>';
        windowContent += '<head><title>Print canvas</title></head>';
        windowContent += '<body>';
        windowContent += '<img src="' + dataUrl + '">';
        windowContent += '</body>';
        windowContent += '</html>';

        const printWin = window.open('', '', 'width=' + screen.availWidth + ',height=' + screen.availHeight);
        printWin.document.open();
        printWin.document.write(windowContent);

        printWin.document.addEventListener('load', function () {
            printWin.focus();
            printWin.print();
            printWin.document.close();
            printWin.close();
        }, true);
    }
    //fin funcion para imprimir

})