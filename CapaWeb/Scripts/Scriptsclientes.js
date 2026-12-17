


Sys.Application.add_load(function () {
    //paginacion inicio
    $('#data').before('<div id="nav"></div>');
    var rowsShown = 500;
    var rowsTotal = $('#data tbody tr').length;
    var numPages = rowsTotal / rowsShown;
    for (i = 0; i < numPages; i++) {
        var pageNum = i + 1;
        $('#nav').append('<a href="#" rel="' + i + '">' + pageNum + '</a> ');
    }    
    $('#data tbody tr').hide();
    $('#data tbody tr').slice(0, rowsShown).show();
    $('#nav a:first').addClass('active');
    $('#nav a').bind('click', function () {

        $('#nav a').removeClass('active');
        $(this).addClass('active');
        var currPage = $(this).attr('rel');
        var startItem = currPage * rowsShown;
        var endItem = startItem + rowsShown;
        $('#data tbody tr').css('opacity', '0.0').hide().slice(startItem, endItem).
            css('display', 'table-row').animate({ opacity: 1 }, 300);
    });
    //paginacion final



    $(".use-address").click(function () {

        var textval;
        $(this).closest('tr').find('td').each(function (index) {
            textval = $(this).text(); 
            if (index == 0) {
                $('[id$=txtcodigoclienteditar]').val(textval);
                $('[id$=txtrucclienteEditar]').val(textval);
            }
            else if (index == 8) {
                if (textval == "NATURAL") {
                    $('[id$=ddltipopersonaEditar]').val("01").change();
                }
                else if (textval == "JURIDICA") {
                    $('[id$=ddltipopersonaEditar]').val("02").change();
                }

            }
            else if (index == 5) {

                $('[id$=txtrazonsocialclientesEditar]').val(textval);                
            }
            else if (index == 2) {

                $('[id$=txtpaternoclientesEditar]').val(textval);
            }
            else if (index == 3) {

                $('[id$=txtmaternoclientesEditar]').val(textval);
            }
            else if (index == 4) {

                $('[id$=txtnombresclientesEditar]').val(textval);
            }
            else if (index == 6) {

                $('[id$=txttelefonoclientesEditar]').val(textval);
            }
            else if (index == 7) {

                $('[id$=txtcelularclientesEditar]').val(textval);
            }
            else if (index == 9) {

                $('[id$=txtdomicilioclientesEditar]').val(textval);
            }
            else if (index == 10) {

                $('[id$=txtdniclientesEditar]').val(textval);
            }
            else if (index == 11) {

                $('[id$=txtemailclientesEditar]').val(textval);
            }
         
        });

    });



    $('#btnAddClientes').click(function () {
        $('[id$=ddltipopersona]').val("00").change();
        $('[id$=txtruccliente]').val('');
        $('[id$=txtrazonsocialclientes]').val('');

        $('[id$=txtpaternoclientes]').val('');
        $('[id$=txtmaternoclientes]').val('');
        $('[id$=txtnombresclientes]').val('');

        $('[id$=txttelefonoclientes]').val('');
        $('[id$=txtcelularclientes]').val('');
        $('[id$=txtdniclientes]').val('');

        $('[id$=txtdomicilioclientes]').val('');
        $('[id$=txtemailclientes]').val('');
    })


  
})