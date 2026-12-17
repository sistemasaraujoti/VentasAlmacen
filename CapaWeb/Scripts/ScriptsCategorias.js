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
                $('[id$=lblcodcategoriaeditar]').text(textval);               
                $('[id$=txtcategoriaeditar]').val(textval);
            }
            else if (index == 1) {
                $('[id$=txtnombrecategoriaeditar]').val(textval);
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
    $('#btnAddCategoria').click(function () {

        //seleccionar siempre el primer item del select
        //$("#selectEstado").val("Z");
        //$('#selectEstado').change();
       
        //setear dropdownlist sin autopostback desde jquery
        $('[id$=ddlestado]').val("0").change();
        $('[id$=txtnombrecategoria]').focus();


        //obtener fecha actual
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : '0' + (fullDate.getMonth() + 1);
        var currentDate = fullDate.getDate() + "/" + twoDigitMonth + "/" + fullDate.getFullYear();
        $('[id$=lblfecharegistrocategoria]').text(currentDate);

        $('[id$=txtnombrecategoria]').val('');
        $('[id$=txtnombrecategoria]').focus();
        $.ajax({
            type: "POST",
            url: "Categoria.aspx/ListaNuevoCategoria",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                var json = $.parseJSON(response.d);

                $('[id$=lblcodigocategorianuevo]').text(json.codcategoria);
                $('[id$=txtcodigocategorianuevo]').val(json.codcategoria);


            }
        })
    })
    //boton para guardar categoria
   
})