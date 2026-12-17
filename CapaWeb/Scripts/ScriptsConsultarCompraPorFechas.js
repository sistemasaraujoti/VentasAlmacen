Sys.Application.add_load(function () {
    //separador de miles jquery
    function SeparadorDeMiles(n) {
        n = n.toString()
        while (true) {
            var n2 = n.replace(/(\d)(\d{3})($|,|\.)/g, '$1,$2$3')
            if (n == n2) break
            n = n2
        }
        return n
    }


    $(".use-address").click(function () {
        $('#cargando').show();
        var textval;
        $(this).closest('tr').find('td').each(function (index) {

            textval = $(this).text(); 
            //alert(textval);

            if (index == 5) {
                //alert(textval);
                //alert(textval);
                $.ajax({
                    type: "POST",
                    url: "ConsultarCompras.aspx/ListaProveedorPorRuc",
                    data: '{"ruc":"' + textval.toString() + '"}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var json = $.parseJSON(response.d);
                        $('[id$=razonsocial]').text(json.razonsocial);
                        $('[id$=ruc]').text(json.ruc);
                        $('[id$=direccion]').text(json.direccion);
                        $('[id$=tpersona]').text(json.descripcionpersona);
                        //descripcionpersona

                    }
                });
            }
            else if (index == 1) {
                $('[id$=fechacompra]').text(textval);
            }
            else if (index == 3) {

                $('#DtDetalleCompra tbody').empty();

                $('[id$=nserie]').text(textval.substr(1, 3));
                $('[id$=ncomprobante]').text(textval.substr(7, 8));

                var DocumentoCompraDetalle = {};
                DocumentoCompraDetalle.codocumento = textval.substr(15, 2);
                DocumentoCompraDetalle.numero_serie = textval.substr(1, 3);
                DocumentoCompraDetalle.numero_documento = textval.substr(7, 8);
                DocumentoCompraDetalle.codlocal = $('[id$=txtcodlocal]').val();
                DocumentoCompraDetalle.ruc = textval.substr(17, 11);
                $.ajax({
                    type: "POST",
                    url: "ConsultarCompras.aspx/ListaCompraDetalle",
                    data: '{obj:' + JSON.stringify(DocumentoCompraDetalle) + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var json = $.parseJSON(response.d);
                        $.each(json, function (i, item) {

                            var htmlTags = '<tr>' +
                                '<td style="text-align: center">' + json[i].cantindad + '</td>' +
                                '<td>' + json[i].producto + '</td>' +
                                '<td>' + json[i].descripcionmarca + '</td>' +
                                '<td style="text-align: center">S/.' + json[i].preciocompra.toFixed(2) + '</td>' +
                                '<td style="text-align: center">S/.' + (json[i].preciocompra * json[i].cantindad).toFixed(2) + '</td>' +
                                '</tr>';
                            $('#DtDetalleCompra tbody').append(htmlTags);
                            
                        });
                        $('#cargando').hide();
                    },

                });

                $.ajax({
                    type: "POST",
                    url: "ConsultarCompras.aspx/ListaCompraCabecera",
                    data: '{obj:' + JSON.stringify(DocumentoCompraDetalle) + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var json = $.parseJSON(response.d);
                        $.each(json, function (i, item) {
                            //dsubtotal digvdtotal
                            $('[id$=dsubtotal]').text('S/. ' + json[i].subtotal.toFixed(2));
                            $('[id$=digv]').text('S/. ' + json[i].igv.toFixed(2));
                            $('[id$=dtotal]').text('S/. ' + SeparadorDeMiles(json[i].importe.toFixed(2)));
                            
                        });
                       
                    },

                });

                

            }
            else if (index == 6) {
                $('[id$=tipopago]').text(textval);
            }
            //else if (index == 8) {
            //    alert(index);
            //    $('[id$=dsubtotal]').text(textval).toFixed(2);
            //}
            //else if (index == 9) {
            //    alert(index);
            //    $('[id$=digv]').text(textval).toFixed(2);
            //}
        })
    })
})