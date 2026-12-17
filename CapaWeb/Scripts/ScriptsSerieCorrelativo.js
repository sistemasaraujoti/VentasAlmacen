Sys.Application.add_load(function () {

   
    $('[id$=ddlcomprobanteditar]').attr("disabled", true); 
    $(".use-address").click(function () {
        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text(); // this will be the text of each <td>
            if (index == 0) {

                $('[id$=ddlcomprobanteditar]').val(textval).change();

            }
            else if (index == 2) {
                $('[id$=txtserieditarX]').val(textval);
                $('[id$=txtserieditar]').val(textval);
            }
            else if (index == 3) {
                $('[id$=txtcorrelativoeditar]').val(textval);
            }
            else if (index == 4) {
                if (textval == "Activo") {
                    $('[id$=ddlestadoeditar]').val("A").change();
                }
                else if (textval == "Inactivo") {
                    $('[id$=ddlestadoeditar]').val("I").change();
                }
            }
        })
    })



    $('#btnAddSerieCorrelativo').click(function () {
        $('[id$=ddlestado]').val("0").change();
        $('[id$=ddltipodocumento]').val("00").change();

        $('[id$=txtserienuevo]').val('');
        $('[id$=txtcorrelativo]').val('');
    })

    //funcion para cantidad ee caracteres serie
    $('[id$=txtserienuevo]')
        .keypress(function (event) {
            if (event.which < 48 || event.which > 57 || this.value.length === 3) {
                return false;
            }
        });

    //funcion para cantidad ee caracteres numero de documento
    $('[id$=txtcorrelativo]')
        .keypress(function (event) {
            if (event.which < 48 || event.which > 57 || this.value.length === 8) {
                return false;
            }
        });


    //funcion para cantidad ee caracteres serie
    $('[id$=txtserieditar]')
        .keypress(function (event) {
            if (event.which < 48 || event.which > 57 || this.value.length === 3) {
                return false;
            }
        });

    //funcion para cantidad ee caracteres numero de documento
    $('[id$=txtcorrelativoeditar]')
        .keypress(function (event) {
            if (event.which < 48 || event.which > 57 || this.value.length === 8) {
                return false;
            }
        });

})