Sys.Application.add_load(function () {

   

    $(".use-address").click(function () {

        var textval;
        $(this).closest('tr').find('td').each(function (index) {

            textval = $(this).text(); 
            textval = textval.trim();
            if (index == 3) {
                //alert(textval.substr(0, 3));
                //alert(textval.substr(6, 8));
                //alert(textval.substr(14, 2));
                //alert(textval.substr(16, 2));

                var xCodLocal = $('[id$=txtcodlocal]').val();

                localStorage.setItem("xNumeroCorrelativo", textval.substr(6, 8));
                localStorage.setItem("xNumeroSerie", textval.substr(0, 3));
                localStorage.setItem("xCodDocumento", textval.substr(14, 2));
                localStorage.setItem("xCodLocal", xCodLocal);
               
            }

        });

    });

});