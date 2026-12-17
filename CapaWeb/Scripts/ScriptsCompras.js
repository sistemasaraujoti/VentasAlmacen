//la siguiente funcion sirve para cambiar el foco con enter y evitar postback
function nextFocus(inputF, inputS) {
    document.getElementById(inputF).addEventListener('keydown', function (event) {
        if (event.keyCode == 13) {
            document.getElementById(inputS).focus();
        }
    });
}//y aqui termina




    //detener enter y postback en input text pasar foco con enter y disparar click en boton buscar
    function stopRKey(evt) {
        var evt = (evt) ? evt : ((event) ? event : null);
        var node = (evt.target) ? evt.target : ((evt.srcElement) ? evt.srcElement : null);

        var id = $('[id$=btnbuscarproductocompras]').attr('id');


        if ((evt.keyCode == 13) && (node.type == "text") && (id == 'btnbuscarproductocompras')) {
            //intrucciones
            //$("#lkbbuscarapoderado").focus();
            $('[id$=btnbuscarproductocompras]').focus();
            $('[id$=btnbuscarproductocompras]').trigger('click');
            //alert(id);
            return false;
        }
       


    }
    //detener enter y postback en input text
    document.onkeypress = stopRKey;




//eliminar fila de la tabla de compras
function deleteRow(btn) {

    var row = btn.parentNode.parentNode;
    row.parentNode.removeChild(row);

    var total = 0;
    ////desde aqui se hace el recalculo del total de la compra
    $(".total").each(function () {

        if (isNaN(parseFloat($(this).val()))) {

            total += 0;

        } else {

            total += parseFloat($(this).val());

        }

    });

    //alert(total);
    $('[id$=sumitatotal]').text('S/. ' + total.toFixed(2));
    $('[id$=lbltotal]').text('S/. ' + total.toFixed(2));
   /////aqui termina el recalculo del total de la compra

    //aqui se calcula el igv del monto total

    var TipoDocumento = $('[id$=ddldocumento]').val();

    
    //validar calculo de subtotal igv y total si es factura
    var igv = $('[id$=lbligvN]').text();
    igv = igv.substr(5, 2);
    if (TipoDocumento == '01') {
        var TotalIgv = (igv * total) / 100;
        var subtotal = total - TotalIgv;
        $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
        $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
    }
    else {
        $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
        $('[id$=lbligv]').text('S/. '+ (0.00).toFixed(2));
    }

    
}

Sys.Application.add_load(function () {
    
    //gif y div cargando
    $('#cargando').hide();

    //$('.toastrDefaultError').click(function () {
        toastr.error('Por favor primero seleccione el tipo de documento')
    //});

    // bloquear textbox al cargar pagina
    $('[id$=txtproductocomprafiltro]').attr('readonly', true);

    //cargar monto de igv al cargar
    $.ajax({
        type: "POST",
        url: "Compras.aspx/ListaTipoDocumentoIgv",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var json = $.parseJSON(response.d);
            $('[id$=lbligvN]').text('IGV (' + json.igv+' %) :');
            //lbligv
                        
        }
    })


    //evento selectedindexchanged dropdownlist
    $('[id$=ddldocumento]').change(function () {
        var TipoDocumento = $('[id$=ddldocumento]').val();
        var TipoPago = $('[id$=ddltipopago]').val();
        
        if (TipoDocumento != '00' && TipoPago!='00') {
            $('[id$=txtproductocomprafiltro]').attr('readonly', false);
            $('[id$=txtproductocomprafiltro]').focus();
            sumar();
        }
        else {
            $('[id$=txtproductocomprafiltro]').attr('readonly', true);
            //$('[id$=btnCancelarCompra]').trigger('click');
            sumar();
        }
        
    })
    //evento selectedindexchanged dropdownlist 
    $('[id$=ddltipopago]').change(function () {
        var TipoDocumento = $('[id$=ddldocumento]').val();
        var TipoPago = $('[id$=ddltipopago]').val();
        if (TipoDocumento != '00' && TipoPago != '00') {
            $('[id$=txtproductocomprafiltro]').attr('readonly', false);
            $('[id$=txtproductocomprafiltro]').focus();
            sumar();
        }
        else {
            $('[id$=txtproductocomprafiltro]').attr('readonly', true);
            //$('[id$=btnCancelarCompra]').trigger('click');
            sumar();
        }

    })

    $('[id$=btnCancelarCompra]').click(function () {

        $("#DtTablaCompras > tbody").html("");
        $('[id$=lblsubtotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=lbltotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=sumitatotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=ddldocumento]').val("00").change();
        $('[id$=ddltipopago]').val("00").change();
        $('[id$=txtserie]').val('');
        $('[id$=txtnventa]').val('');
        $('[id$=txtproveedorFiltro]').val('');
        $('[id$=txtproductocomprafiltro]').val('');
        $('[id$=txtproductocomprafiltro]').focus();
       //lblsubtotal lbligv lbltotal sumitatotal
    })


    $('[id$=btnGuardarCompra]').click(function () {

       

        resultado();
        //var nFilas = $("#DtTablaCompras > tbody tr").length;
        //alert(nFilas);
    })

    //eliminar fila y recalcular total


    //////////////////////////////////////////////////////////////////////

    //funcion suma de totales
    function sumar() {

        var total = 0;

        $(".total").each(function () {

            if (isNaN(parseFloat($(this).val()))) {

                total += 0;

            } else {

                total += parseFloat($(this).val());

            }

        });

        //alert(total);
        $('[id$=sumitatotal]').text('S/. ' + total.toFixed(2));
        $('[id$=lbltotal]').text('S/. ' + total.toFixed(2));

        //desde aqui empieza el calculo del igv si es factura o boleta
        var TipoDocumento = $('[id$=ddldocumento]').val();
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);
        if (TipoDocumento == '01') {
            
            //aqui se calcula el igv del monto total
            //validar calculo de subtotal igv y total si es factura

            var TotalIgv = (igv * total) / 100;
            var subtotal = total - TotalIgv;
            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));


        }
        else {
            $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
            $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
        }

                    //document.getElementById('spTotal').innerHTML = total;
    }     

    //completar digitos de serie y correlativo
    function padDigits(number, digits) {
        return Array(Math.max(digits - String(number).length + 1, 0)).join(0) + number;
    }


    function resultado() {
        var filas = $("#ajuste").find("tr"); //devulve las filas del body de tu tabla segun el ejemplo que brindaste

        var totalfilas = filas.length;
       
        //var resultado = "";
        
        //captura tipo documento
        var TipoDocumento = $('[id$=ddldocumento]').val();
        //CAPTURA NUMERO DE SERIE
        var numero_serie = $('[id$=txtserie]').val();
        numero_serie = padDigits(numero_serie, 3);
        //CAPTURA NUMERO DE DOCUMENTO
        var numero_documento = $('[id$=txtnventa]').val();
        numero_documento = padDigits(numero_documento, 8);
        //CAPTURA CODIGO DE LOCAL
        var codlocal = $('[id$=txtcodlocal]').val();
        //CAPTURAR USUARIO
        var codusuario = $('[id$=txtusuario]').val();

        var fecha = $('[id$=txtfechacompra]').val();
        //var now = new Date().getHours() + ":" + new Date().getMinutes() + ":" + new Date().getSeconds();
        var hora = padDigits(new Date().getHours(), 2) + ":" + padDigits(new Date().getMinutes(), 2) + ":" + padDigits(new Date().getSeconds(), 2)
        //$("#txtDate").val($.format.date(new Date(), 'dd M yy'));txtfechacompra
        //var FechaHora = fecha.substr(3, 2) + "/" + fecha.substr(0, 2) + "/" + fecha.substr(6, 4) + " " + hora;

        var regex = /(\d+)/g;
        var ruc = $('[id$=txtproveedorFiltro]').val();
        ruc = ruc.match(regex);


        var codiproveedor = $('[id$=txtproveedorFiltro]').val();
        var tamañocodiproveedor = codiproveedor.length;
        codiproveedor = codiproveedor.substr(tamañocodiproveedor - 11, 11);
        //alert(ruc);
        //alert(FechaHora);
        
        //importe CABECERA
        var cadenatotal = $('[id$=lbltotal]').text();
        var tamañototal = cadenatotal.length;
        cadenatotal=cadenatotal.substr(4, tamañototal - 4)

        //importe subtotal cabecera
        var cadenasubtotal = $('[id$=lblsubtotal]').text();
        var tamañosubtotal = cadenasubtotal.length;
        cadenasubtotal=cadenasubtotal.substr(4, tamañosubtotal - 4);

        //importe igv cabecera
        var cadenaigv = $('[id$=lbligv]').text();
        var tamañoigv = cadenaigv.length;
        cadenaigv=cadenaigv.substr(4, tamañoigv - 4);       

        //calcular igv
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);

        //obtener valor tipopago
        var TipoPago = $('[id$=ddltipopago]').val();

        if (totalfilas == '0') {
            mWarningTablaVacia();
        }
        else if (TipoDocumento == '00') {
            mWarningTipodocumento();
        }
        else if (TipoPago == '00') {
            mWarningTipoPago();
        }
        else if (numero_serie == '000') {
            mWarningNumeroSerie();
        }
        else if (numero_documento == '00000000') {
            mWarningNumeroDocumento();
        }
        else if (fecha.length != 10) {
            mWarningFechaEmision();
        }

        else if (codiproveedor.length != 11) {
            mWarningProveedor();
        }
        else {
            
                //////////////////// DESDE AQUI SE GUARDA LA CABECERA
                var DocumentoCompraCabecera = {};
                DocumentoCompraCabecera.codocumento = TipoDocumento;
                DocumentoCompraCabecera.numero_serie = numero_serie;
                DocumentoCompraCabecera.numero_documento = numero_documento;
                DocumentoCompraCabecera.codproveedor = ruc.toString();
                DocumentoCompraCabecera.ruc = ruc.toString();
                DocumentoCompraCabecera.importe = cadenatotal;
                DocumentoCompraCabecera.subtotal = cadenasubtotal;
                DocumentoCompraCabecera.igv = cadenaigv;
                DocumentoCompraCabecera.igv_porcentaje = igv;
                DocumentoCompraCabecera.codtipopago = TipoPago;
                DocumentoCompraCabecera.estado = 'A';
                DocumentoCompraCabecera.fec_emision = new Date(fecha);
                DocumentoCompraCabecera.HoraEmision = hora;
                DocumentoCompraCabecera.fec_reg = new Date();
                DocumentoCompraCabecera.codlocal = codlocal;
                DocumentoCompraCabecera.codusuario = codusuario;

                $.ajax({
                    url: 'Compras.aspx/GuardarDocumentoCabecera',
                    method: 'post',
                    data: '{obj:' + JSON.stringify(DocumentoCompraCabecera) + '}',
                    contentType: "application/json; charset=utf-8",
                    success: function () {
                        //alert('¡Datos Grabados Correctamente!');
                        //wow_default_alert();
                        //setTimeout("location.reload()", 2000);
                        //location.reload();
                    },
                    error: function (err) {
                        //alert(err);
                    }
                })


                ////////////////////(DOCUMENTO DETALLE)DESDE A AQUI CALCULA FILA X FILA `PARA INSERTAR EN LA TABLA////////////////////////////
                for (i = 0; i < filas.length; i++) { //Recorre las filas 1 a 1
                    var celdas = $(filas[i]).find("td"); //devolverá las celdas de una fila
                    //codigo = $(celdas[0]).text();
                    //descripcion = $(celdas[1]).text();
                    var cantidad = $($(celdas[3]).children("input")[0]).val();
                    var precio = $($(celdas[4]).children("input")[0]).val();
                    var codproducto = $(celdas[7]).text();
                    var codbarras = $(celdas[8]).text();
                    var codmarca = $(celdas[9]).text();
                    var codunidad = $(celdas[10]).text();
                    var codcategoria = $(celdas[11]).text();
                    //impuesto = $($(celdas[4]).children("input")[0]).val();

                    //resultado += TipoDocumento + " - " + numero_serie + " - "+cantidad + " - " + precio + " - " + codproducto + " - " + codbarras + " - " + " - " + codmarca + " - " + codunidad + " - " + codcategoria + "\n";
                    var DocumentoDetalle = {};
                    DocumentoDetalle.codocumento = TipoDocumento;
                    DocumentoDetalle.numero_serie = numero_serie;
                    DocumentoDetalle.numero_documento = numero_documento;
                    DocumentoDetalle.indice = (i + 1).toString();
                    DocumentoDetalle.codproveedor = ruc.toString();
                    DocumentoDetalle.codbarras = codbarras;
                    DocumentoDetalle.codmarca = codmarca;
                    DocumentoDetalle.codcategoria = codcategoria;
                    DocumentoDetalle.codunidad = codunidad;
                    DocumentoDetalle.codproducto = codproducto;
                    DocumentoDetalle.cantindad = cantidad;
                    DocumentoDetalle.preciocompra = precio;
                    DocumentoDetalle.fec_emision = new Date(fecha);
                    DocumentoDetalle.HoraEmision = hora;
                    DocumentoDetalle.fec_reg = new Date();
                    DocumentoDetalle.codlocal = codlocal;
                    DocumentoDetalle.codusuario = codusuario;



                    $.ajax({
                        url: 'Compras.aspx/GuardarDocumentoDetalle',
                        method: 'post',
                        data: '{obj:' + JSON.stringify(DocumentoDetalle) + '}',
                        contentType: "application/json; charset=utf-8",
                        success: function () {
                            //alert('¡Datos Grabados Correctamente!');
                            //wow_default_alert();
                            //setTimeout("location.reload()", 2000);
                            //location.reload();
                        },
                        error: function (err) {
                            //alert(err);
                        }
                    })


                }
                mExito();
            $('[id$=btnCancelarCompra]').trigger('click');
            
          
            
        }

    }

    // funcion que genera la multiplicacion
    function multiplica() {

        // nos posicionamos en el tr del producto
        var tr = this.closest("tr");

        var total = 1;

        // recorremos todos los elementos del tr que tienen la clase .input
        var inputs = tr.querySelectorAll(".input");
        inputs.forEach(function (e) {
            total *= e.value;
        });

        // mostramos el total con dos decimales
        tr.querySelector(".total").value = total.toFixed(2);

        // indicamos que calcule el total
        calcularTotal(this.closest("table"));
    }
    // funcion que calcula la suma total de los productos
    function calcularTotal(e) {
        var total = 0;

        // obtenemos todos los totales y los sumamos
        var totales = e.querySelectorAll(".total");
        totales.forEach(function (e) {
            total += parseFloat(e.value);
        });

        // mostramos la suma total con dos decimales
        //e.getElementsByClassName("totales")[0].value = total.toFixed(2);     
        $('[id$=sumitatotal]').text('S/. ' + total.toFixed(2));
        $('[id$=lbltotal]').text('S/. ' + total.toFixed(2));

        //aqui se calcula el igv del monto total
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);
        var TipoDocumento = $('[id$=ddldocumento]').val();
        //validar calculo de subtotal igv y total si es factura
        if (TipoDocumento == '01') {
            var TotalIgv = (igv * total) / 100;
            var subtotal = total - TotalIgv;
            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
        }
        else {
            $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
            $('[id$=lbligv]').text('S/. '+(0.00).toFixed(2));
        }
    }




    $('[id$=btnbuscarproductocompras]').click(function () {

        var contenido = $('[id$=txtproductocomprafiltro]').val();

        if (contenido != '') {

            $('#cargando').show();

            var EsNumero = $('[id$=txtproductocomprafiltro]').val();
            //isNumeric para verificar si se ingreso numero o no en caja de texto de filtro
            if ($.isNumeric(EsNumero) == true) {
                //alert(EsNumero);
                $.ajax({
                    type: "POST",
                    url: "Compras.aspx/ListaProductoPorCodigo",
                    data: '{"codProducto":"' + EsNumero + '"}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        //gif y div cargando
                        $('#cargando').hide();
                        var json = $.parseJSON(response.d);

                        var ISNUMBER = json.codproducto;
                        encontradoResultado = false;

                        //realizamos el recorrido solo por las celdas que contienen el código, que es la primera
                        $("#DtTablaCompras tr").find('td:eq(7)').each(function () {
                            //obtenemos el codigo de la celda
                            codigo = $(this).html();
                            //comparamos para ver si el código es igual a la busqueda
                            if (codigo == ISNUMBER) {
                                mWarning();
                                $('#cargando').hide();
                                $('[id$=txtproductocomprafiltro]').val('');
                                $('[id$=txtproductocomprafiltro]').focus();
                                encontradoResultado = true;
                            }

                        })
                        if (!encontradoResultado)
                            var htmlTags = '<tr>' +
                                '<td class="rank"><span></span></td>' +

                                '<td>' + json.producto + '</td>' +
                                '<td>' + json.descripcionmarca + '</td>' +
                                '<td><input  type="number" class="InputCantidad input"  value="1" /></td>' +
                                '<td><input id="Text2" type="number" class="InputPrecio input"  value="' + json.preciocompra.toFixed(2) + '" /></td>' +
                                '<td> <input  type="text" class="InputPrecio total"  value="' + json.preciocompra.toFixed(2) + '" disabled/></td>' +
                                '<td><button type="button" class="btn btn-block bg-gradient-danger btn-xs" onclick="deleteRow(this)"><i class="icon-recicle"></i></button></td>' +

                                '<td style="display:none;">' + json.codproducto + '</td>' +
                                '<td style="display:none;">' + json.codbarras + '</td>' +
                                '<td style="display:none;">' + json.codmarca + '</td>' +
                                '<td style="display:none;">' + json.codunidad + '</td>' +
                                '<td style="display: none;">' + json.codcategoria + '</td>' +
                                '</tr>';
                        $('#DtTablaCompras tbody').append(htmlTags);
                        $('[id$=txtproductocomprafiltro]').val('');
                        $('[id$=txtproductocomprafiltro]').focus();
                        //////////////////////////////////////////////////////////////
                        sumar();
                        ///////////////////////////////////////////////////////
                        //generamos un evento click y keyup para cada elemento input con la clase .input

                        var input = document.querySelectorAll(".input");
                        input.forEach(function (e) {
                            e.addEventListener("click", multiplica);
                            e.addEventListener("keyup", multiplica);
                        },
                        );

                    }
                })
            }
            else {
                EsNumero = EsNumero.substr(EsNumero.length - 4, 4);

                //utilizamos esta variable solo de ayuda y mostrar que se encontro
                encontradoResultado = false;

                //realizamos el recorrido solo por las celdas que contienen el código, que es la primera
                $("#DtTablaCompras tr").find('td:eq(7)').each(function () {
                    //obtenemos el codigo de la celda
                    codigo = $(this).html();
                    //comparamos para ver si el código es igual a la busqueda
                    if (codigo == EsNumero) {
                        mWarning();
                        $('#cargando').hide();
                        $('[id$=txtproductocomprafiltro]').val('');
                        $('[id$=txtproductocomprafiltro]').focus();
                        encontradoResultado = true;
                    }

                })
                if (!encontradoResultado)
                    $.ajax({
                        type: "POST",
                        url: "Compras.aspx/ListaProductoPorCodigo",
                        data: '{"codProducto":"' + EsNumero + '"}',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            //gif y div cargando
                            $('#cargando').hide();
                            var json = $.parseJSON(response.d);
                            //alert(json.preciocompra.toFixed(2));
                            var htmlTags = '<tr>' +
                                '<td class="rank"><span></span></td>' +

                                '<td>' + json.producto + '</td>' +
                                '<td>' + json.descripcionmarca + '</td>' +
                                '<td><input  type="number" class="InputCantidad input"  value="1" /></td>' +
                                '<td><input id="Text2" type="number" class="InputPrecio input"  value="' + json.preciocompra.toFixed(2) + '" /></td>' +
                                '<td> <input  type="text" class="InputPrecio total"  value="' + json.preciocompra.toFixed(2) + '" disabled/></td>' +
                                '<td><button type="button" class="btn btn-block bg-gradient-danger btn-xs" onclick="deleteRow(this)"><i class="icon-recicle"></i></button></td>' +

                                '<td style="display:none;">' + json.codproducto + '</td>' +
                                '<td style="display:none;">' + json.codbarras + '</td>' +
                                '<td style="display:none;">' + json.codmarca + '</td>' +
                                '<td style="display:none;">' + json.codunidad + '</td>' +
                                '<td style="display: none;">' + json.codcategoria + '</td>' +
                                '</tr>';
                            $('#DtTablaCompras tbody').append(htmlTags);
                            $('[id$=txtproductocomprafiltro]').val('');
                            $('[id$=txtproductocomprafiltro]').focus();
                            //////////////////////////////////////////////////////////////
                            sumar();
                            ///////////////////////////////////////////////////////
                            //generamos un evento click y keyup para cada elemento input con la clase .input

                            var input = document.querySelectorAll(".input");
                            input.forEach(function (e) {
                                e.addEventListener("click", multiplica);
                                e.addEventListener("keyup", multiplica);
                            },
                            );

                        }
                    })
            }

        }

    });


   
})