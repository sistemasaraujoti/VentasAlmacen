Sys.Application.add_load(function () {

    $('#btnAddUsuarios').click(function () {
        //ddlgenero ddlestado ddlperfil
        $('[id$=ddlgenero]').val("0").change();
        $('[id$=ddlestado]').val("0").change();
        $('[id$=ddlperfil]').val("00").change();
        $('[id$=txtcodusuario]').val('');
        $('[id$=txtnombreusuario]').val('');
        $('[id$=txtapellidosusuario]').val('');
        $('[id$=txtclaveusuario]').val('');
    });

    $(".use-address").click(function () {

        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text(); // this will be the text of each <td>
            if (index == 0) {
                $('[id$=txtcodusuarioeditar]').val(textval);
                
            }
            else if (index == 1) {
                $('[id$=txtapellidosusuarioeditar]').val(textval);
            }
            else if (index == 2) {
                $('[id$=txtnombreusuarioeditar]').val(textval);
            }
            else if (index == 7) {
                $('[id$=ddlperfileditar]').val(textval).change();
            }

            else if (index == 4) {
                if (textval == "A") {
                    $('[id$=ddlestadoeditar]').val("A").change();
                }
                else if (textval == "I") {
                    $('[id$=ddlestadoeditar]').val("I").change();
                }
            }
            else if (index == 5) {
                $('[id$=ddlgeneroeditar]').val(textval).change();
            }
            else if (index == 6) {
                $('[id$=txtclaveusuarioeditar]').val(textval);
            }
        });
    });

})