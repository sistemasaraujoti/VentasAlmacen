    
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
                $('[id$=lblcodalmaceneditar]').text(textval);
                $('[id$=txtalmaceneditar]').val(textval);

                localStorage.setItem("nombre_variable", textval);
         
            }
            else if (index == 1) {
                $('[id$=txtnombrealmaceneditar]').val(textval);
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
    //fin funcion captura valores

    //boton que abre el modal de categoria
    $('#btnAddalmacen').click(function () {

       
        $('[id$=ddlestado]').val("0").change();
        $('[id$=txtnombrealmacen]').focus();


        //obtener fecha actual
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : '0' + (fullDate.getMonth() + 1);
        var currentDate = fullDate.getDate() + "/" + twoDigitMonth + "/" + fullDate.getFullYear();
        $('[id$=lblfecharegistroalmacen]').text(currentDate);

        $('[id$=txtnombrealmacen]').val('');
        $('[id$=txtnombrealmacen]').focus();
        $.ajax({
            type: "POST",
            url: "Almacenes.aspx/ListaNuevoAlmacen",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                var json = $.parseJSON(response.d);

                $('[id$=lblcodigoalmacennuevo]').text(json.codalmacen);
                $('[id$=txtcodigoalmacennuevo]').val(json.codalmacen);


            }
        })
    })
    //boton para guardar categoria

})