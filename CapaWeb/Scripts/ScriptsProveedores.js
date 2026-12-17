Sys.Application.add_load(function () {

    $('#btnAddProveedores').click(function () {

        //$('[id$=ddlestado]').val("0").change();
        $('[id$=ddltipopersona]').val("00").change();

        $('[id$=txtnombrerazonsocial]').val('');
        $('[id$=txtrucproveedores]').val('');
        $('[id$=txtdireccionproveedores]').val('');
        $('[id$=txtelefonoproveedores]').val('');
        $('[id$=txtpaternoproveedores]').val('');
        $('[id$=txtmaternoproveedores]').val('');
        $('[id$=txtnompreproveedor]').val('');
        $('[id$=txtcorreoproveedores]').val('');
    });

    //funcion captura valores
    $(".use-address").click(function () {
        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text();
            if (index == 0) {
                $('[id$=txtcodproveedorEditar]').val(textval);
                $('[id$=txtrucproveedoresEditar]').val(textval);
            }
            else if (index == 1) {
                $('[id$=txtnombrerazonsocialEditar]').val(textval);
            }
            else if (index == 6) {
                $('[id$=txtdireccionproveedoresEditar]').val(textval);
            }
            else if (index == 3) {
                $('[id$=txtelefonoproveedoresEditar]').val(textval);
            }
            else if (index == 7) {
                $('[id$=txtpaternoproveedoresEditar]').val(textval);
            }
            else if (index == 8) {
                $('[id$=txtmaternoproveedoresEditar]').val(textval);
            }
            else if (index == 9) {
                $('[id$=txtnompreproveedorEditar]').val(textval);
            }
            else if (index == 4) {
                $('[id$=txtcorreoproveedoresEditar]').val(textval);
            }
            else if (index == 10) {
                if (textval == "01") {
                    $('[id$=ddltipopersonaEditar]').val("01").change();
                }
                else if (textval == "02") {
                    $('[id$=ddltipopersonaEditar]').val("02").change();
                }
            }
        })
    })

})