Sys.Application.add_load(function () {

    //funcion captura valores
    $(".use-address").click(function () {

        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : '0' + (fullDate.getMonth() + 1);
        var currentDate = fullDate.getDate() + "/" + twoDigitMonth + "/" + fullDate.getFullYear();
        $('[id$=lblfechamodificacioneditar]').text(currentDate);

        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text(); // this will be the text of each <td>
            if (index == 0) {
                $('[id$=lblcodtipopagoeditar]').text(textval);
                $('[id$=txttipopagoeditar]').val(textval);
            }
            else if (index == 1) {
                $('[id$=txtnombretipopagoeditar]').val(textval);
            }
            else if (index == 2) {
                if (textval == "Activo") {
                    $('[id$=ddlestadoeditar]').val("A").change();
                }
                else if (textval == "Inactivo") {
                    $('[id$=ddlestadoeditar]').val("I").change();
                }
            }
            else if (index == 3) {
                $('[id$=lblfecharegistroeditar]').text(textval);
            }
        });

    });


    $('#btnAddtipopago').click(function () {
        $('[id$=ddlestado]').val("0").change();
        //obtener fecha actual
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : '0' + (fullDate.getMonth() + 1);
        var currentDate = fullDate.getDate() + "/" + twoDigitMonth + "/" + fullDate.getFullYear();
        $('[id$=lblfecharegistrotipopago]').text(currentDate);

        $.ajax({
            type: "POST",
            url: "TipoPago.aspx/ListaNuevoTipoPago",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                var json = $.parseJSON(response.d);

                $('[id$=lblcodigotipopagonuevo]').text(json.codtipopago);
                $('[id$=txtcodigotipopagonuevo]').val(json.codtipopago);
                //txtnombretipopago
                $('[id$=txtnombretipopago]').focus();
            }
        })
    })
})