//la siguiente funcion sirve para cambiar el foco con enter y evitar postback
function nextFocus(inputF, inputS) {
    document.getElementById(inputF).addEventListener('keydown', function (event) {
        if (event.keyCode == 13) {
            document.getElementById(inputS).focus();
        }
    });
}//y aqui termina


function myFunction() {
    window.open('RptImprimirComprobante.aspx', '_blank');
}


//detener enter y postback en input text pasar foco con enter y disparar click en boton buscar
function stopRKey(evt) {
    var evt = (evt) ? evt : ((event) ? event : null);
    var node = (evt.target) ? evt.target : ((evt.srcElement) ? evt.srcElement : null);

    var id = $('[id$=btnbuscarproductoventas]').attr('id');


    if ((evt.keyCode == 13) && (node.type == "text") && (node.id.toString() == 'ContentPlaceHolder1_txtproductoventafiltro')) {
        //intrucciones
        //$("#lkbbuscarapoderado").focus();
        $('[id$=btnbuscarproductoventas]').focus();
        $('[id$=btnbuscarproductoventas]').trigger('click');
        //var ide = node.id.toString();
        //alert('' + ide);
        //alert(id);
        return false;
    }
    else if ((evt.keyCode == 13) && (node.type == "text") && (node.id.toString() == 'ContentPlaceHolder1_txtfechaventa')) {
        $('[id$=txtclienteFiltro]').focus();
        return false;
    }
    else if ((evt.keyCode == 13) && (node.type == "text") && (node.id.toString() == 'txtclienteFiltro')) {
        $('[id$=txtmontorecibido]').focus();
        return false;
    }
    else if ((evt.keyCode == 13) && (node.type == "number") && (node.id.toString() == 'txtmontorecibido')) {
        $('[id$=btnGuardarVenta]').focus();
        $('[id$=btnGuardarVenta]').trigger('click');
        return false;
    }
    

  
    //if ((evt.keyCode == 13) && (node.type == "number")) {
        
    //    return false;
       
    //}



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

    $('[id$=tpagar]').text('S/. ' + total.toFixed(2));
    /////aqui termina el recalculo del total de la compra

    //aqui se calcula el igv del monto total

    var TipoDocumento = $('[id$=ddldocumento]').val();


    //validar calculo de subtotal igv y total si es factura
    var igv = $('[id$=lbligvN]').text();
    igv = igv.substr(5, 2);
    /*if (TipoDocumento == '01') {*/
        var TotalIgv = (igv * total) / 100;
        var subtotal = total - TotalIgv;
        $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
        $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
    //}
    //else {
    //    $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
    //    $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
    //}

    // calcular totales de abajo
    var montopagar = $('[id$=tpagar]').text();
    $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));

}

Sys.Application.add_load(function () {


    //bloquear caja de texto de serie de documento
    $('[id$=txtserie]').attr("disabled", true); 
    $('[id$=txtnventa]').attr("disabled", true); 

    //gif y div cargando
    $('#cargando').hide();

    //dis de LosTotales escondido
    $('#LosTotales').hide();

    //$('.toastrDefaultError').click(function () {
    toastr.error('Por favor primero seleccione el tipo de documento')
    //});

    // bloquear textbox al cargar pagina
    //$('[id$=txtproductoventafiltro]').attr('readonly', true);

    //cargar monto de igv al cargar
    $.ajax({
        type: "POST",
        url: "Compras.aspx/ListaTipoDocumentoIgv",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var json = $.parseJSON(response.d);
            $('[id$=lbligvN]').text('IGV (' + json.igv + ' %) :');
            //lbligv

        }
    })

    

    //cargar serie al seleccionar tipo de documento
    $('[id$=ddldocumento]').change(function () {
        
        $('#cargando').show();
              

        var codigo = $('[id$=ddldocumento]').val();
        $.ajax({
            type: "POST",
            url: "Ventas.aspx/SeriePorCodigoDocumento",
            data: '{"codocumento":"' + codigo + '"}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                $('#cargando').hide();
                var json = $.parseJSON(response.d);
                $('[id$=txtserie]').val(json.numero_serie);
            }
        })
        sumar();
       })

    $('[id$=btnCancelarVenta]').click(function () {

        $("#DtTablaVentas > tbody").html("");
        $('[id$=lblsubtotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=lbltotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=sumitatotal]').text('S/. ' + (0.00).toFixed(2));
        $('[id$=ddldocumento]').val("00").change();
        $('[id$=ddltipopago]').val("00").change();
        $('[id$=txtserie]').val('');
        $('[id$=txtnventa]').val('');
        $('[id$=txtclienteFiltro]').val('');
        $('[id$=txtmontorecibido]').val('');
        $('[id$=txtproductoventafiltro]').val('');
        $('[id$=txtproductoventafiltro]').focus();

        $('[id$=tpagar]').text('0.00');
        $('[id$=tpagacon]').text('0.00');
        $('[id$=tcambio]').text('0.00');

        $('#LosTotales').hide();
    })
   

    $('[id$=pruebita]').click(function () {
        window.open('www.google.com'); 
    })
    $('[id$=btnGuardarVenta]').click(function () {



        resultado();
        //var nFilas = $("#DtTablaCompras > tbody tr").length;
        //alert(nFilas);
    })
    
    function resultado() {
        var filas = $("#ajuste").find("tr"); //devulve las filas del body de tu tabla segun el ejemplo que brindaste

        var totalfilas = filas.length;
        //captura tipo documento
        var TipoDocumento = $('[id$=ddldocumento]').val();
        //CAPTURA NUMERO DE SERIE
        var numero_serie = $('[id$=txtserie]').val();
        //CAPTURA CODIGO DE LOCAL
        var codlocal = $('[id$=txtcodlocal]').val();
        //CAPTURAR USUARIO
        var codusuario = $('[id$=txtusuario]').val();

        var fecha = $('[id$=txtfechaventa]').val();
        //var now = new Date().getHours() + ":" + new Date().getMinutes() + ":" + new Date().getSeconds();
        var hora = padDigits(new Date().getHours(), 2) + ":" + padDigits(new Date().getMinutes(), 2) + ":" + padDigits(new Date().getSeconds(), 2)
        //$("#txtDate").val($.format.date(new Date(), 'dd M yy'));txtfechacompra
        //var FechaHora = fecha.substr(3, 2) + "/" + fecha.substr(0, 2) + "/" + fecha.substr(6, 4) + " " + hora;
        var regex = /(\d+)/g;
        var ruc = $('[id$=txtclienteFiltro]').val();
        ruc = ruc.match(regex);

        var codcliente = $('[id$=txtclienteFiltro]').val();
        var tamañocodcliente = codcliente.length;
        codcliente = codcliente.substr(tamañocodcliente - 11, 11);

        //importe cabecera
        var cadenatotal = $('[id$=lbltotal]').text();
        var tamañototal = cadenatotal.length;
        cadenatotal = cadenatotal.substr(4, tamañototal - 4)

        //importe subtotal cabecera
        var cadenasubtotal = $('[id$=lblsubtotal]').text();
        var tamañosubtotal = cadenasubtotal.length;
        cadenasubtotal = cadenasubtotal.substr(4, tamañosubtotal - 4);

        //importe igv cabecera
        var cadenaigv = $('[id$=lbligv]').text();
        var tamañoigv = cadenaigv.length;
        cadenaigv = cadenaigv.substr(4, tamañoigv - 4); 

        //calcular igv
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);

        //obtener valor tipopago
        var TipoPago = $('[id$=ddltipopago]').val();
        //var PagaCon
        var PagaCon = $('[id$=txtmontorecibido]').val();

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
        else if (fecha.length != 10) {
            mWarningFechaEmision();
        }

        else if (codcliente.length != 11) {
            mWarningCliente();
        }
        else if (PagaCon.length == '0') {
            mPagaCon();
        }
        else {
            
            var Numero_Documento
            $.ajax({
                type: "POST",
                url: "Ventas.aspx/GeneraSerieCorrelativo",
                data: "{'codocumento':'" + TipoDocumento + "','numero_serie':'" + numero_serie + "','codlocal':'" + codlocal+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var json = $.parseJSON(response.d);
                    //alert(json.numero_documento);
                    Numero_Documento = json.numero_documento;
                    //////////////////// DESDE AQUI SE GUARDA LA CABECERA
                    var DocumentoVentaCabecera = {};
                    DocumentoVentaCabecera.codocumento = TipoDocumento;
                    DocumentoVentaCabecera.numero_serie = numero_serie;
                    DocumentoVentaCabecera.numero_documento = Numero_Documento;
                    DocumentoVentaCabecera.codcliente = ruc.toString();
                    DocumentoVentaCabecera.ruc = ruc.toString();
                    DocumentoVentaCabecera.importe = cadenatotal;
                    DocumentoVentaCabecera.subtotal = cadenasubtotal;
                    DocumentoVentaCabecera.igv = cadenaigv;
                    DocumentoVentaCabecera.igv_porcentaje = igv;
                    DocumentoVentaCabecera.codtipopago = TipoPago;
                    DocumentoVentaCabecera.estado = 'A';
                    DocumentoVentaCabecera.fec_emision = new Date(fecha);
                    DocumentoVentaCabecera.HoraEmision = hora;
                    DocumentoVentaCabecera.fec_reg = new Date();
                    DocumentoVentaCabecera.codlocal = codlocal;
                    DocumentoVentaCabecera.codusuario = codusuario;

                    $('[id$=txtNumeroDeCorrelativo]').val('');
                    $('[id$=txtNumeroDeSerie]').val('');
                    $('[id$=txtCodDeDocumento]').val('');

                    $('[id$=txtNumeroDeCorrelativo]').val(Numero_Documento);
                    $('[id$=txtNumeroDeSerie]').val(numero_serie);
                    $('[id$=txtCodDeDocumento]').val(TipoDocumento);

                    $.ajax({
                        url: 'Ventas.aspx/GuardarDocumentoCabecera',
                        method: 'post',
                        data: '{obj:' + JSON.stringify(DocumentoVentaCabecera) + '}',
                        contentType: "application/json; charset=utf-8",
                        success: function () {
                            //alert('¡Datos Grabados Correctamente!');
                            for (i = 0; i < filas.length; i++) {
                                var celdas = $(filas[i]).find("td");

                                var cantidad = $($(celdas[3]).children("input")[0]).val();
                                var precio = $($(celdas[4]).children("input")[0]).val();
                                var codproducto = $(celdas[7]).text();
                                var codbarras = $(celdas[8]).text();
                                var codmarca = $(celdas[9]).text();
                                var codunidad = $(celdas[10]).text();
                                var codcategoria = $(celdas[11]).text();
                                //alert(cantidad);
                                var DocumentoDetalle = {};
                                DocumentoDetalle.codocumento = TipoDocumento;
                                DocumentoDetalle.numero_serie = numero_serie;
                                DocumentoDetalle.numero_documento = Numero_Documento;
                                DocumentoDetalle.indice = (i + 1).toString();
                                DocumentoDetalle.codbarras = codbarras;
                                DocumentoDetalle.codmarca = codmarca;
                                DocumentoDetalle.codcategoria = codcategoria;
                                DocumentoDetalle.codunidad = codunidad;
                                DocumentoDetalle.codproducto = codproducto;
                                DocumentoDetalle.cantidad = cantidad;
                                DocumentoDetalle.precioventa = precio;
                                DocumentoDetalle.fec_emision = new Date(fecha);
                                DocumentoDetalle.HoraEmision = hora;
                                DocumentoDetalle.fec_reg = new Date();
                                DocumentoDetalle.codlocal = codlocal;
                                DocumentoDetalle.codusuario = codusuario;

                                $.ajax({
                                    url: 'Ventas.aspx/GuardarDocumentoDetalle',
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
                            //fin del for

                            //mExito();
                            $('[id$=btnCancelarVenta]').trigger('click');
                            
                            $("#modalimrpimir").modal("show");
                            //$('[id$=TextBox1]').focus();
                            //window.open('RptImprimirComprobante.aspx'); 
                        },
                        error: function (err) {
                            //alert(err);
                        }
                    });
                    //alert(Numero_Documento);
                }
            });
            
        }
    }
    $('[id$=btnAceptStock]').click(function () {
        $('[id$=txtproductoventafiltro]').focus();
    })

    $('[id$=btnAceptproductorepetido]').click(function () {
        $('[id$=txtproductoventafiltro]').val('');
        $('[id$=txtproductoventafiltro]').focus();
    })

    $('[id$=btnimp]').click(function () {
        var xNumeroCorrelativo = $('[id$=txtNumeroDeCorrelativo]').val();
        var xNumeroSerie = $('[id$=txtNumeroDeSerie]').val();
        var xCodDocumento = $('[id$=txtCodDeDocumento]').val();
        var xCodLocal = $('[id$=txtcodlocal]').val();
        $('[id$=txtproductoventafiltro]').focus();
        localStorage.setItem("xNumeroCorrelativo", xNumeroCorrelativo);
        localStorage.setItem("xNumeroSerie", xNumeroSerie);
        localStorage.setItem("xCodDocumento", xCodDocumento);
        localStorage.setItem("xCodLocal", xCodLocal);
        
        
    })
    
    $('#modalimrpimir').on('shown.bs.modal', function () { $('[id$=btnimp]').focus(); }) 
  

    $(document).on('keyup', "#DtTablaVentas tr", function () {


        var indice = $("tr", $(this).closest("table")).index(this);
        //alert(indice);
        var filas = $("#ajuste").find("tr");
        for (i = 0; i < filas.length; i++) {
            var celdas = $(filas[indice - 1]).find("td");
            var cantidad = $($(celdas[3]).children("input")[0]).val();
            var precio = $($(celdas[4]).children("input")[0]).val();
            var codigoproducto = $(celdas[7]).text();
            //alert(cantidad + ' ' + codigoproducto);

            $.ajax({
                type: "POST",
                url: "Ventas.aspx/ConsultaStockDisponible",
                data: '{"codProducto":"' + codigoproducto + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var json = $.parseJSON(response.d);
                    var stock = json.stock;
                    /////////////////////////////////////////

                    /////////////////////////////////////////
                    if (cantidad > parseInt(stock)) {
                        //alert('STOCK DISPONIBLE ' + json.stock + ' UNIDADES');

                        $('[id$=spanstock]').text(json.stock.toString());
                        $("#modalstock").modal("show");
                        $('#modalstock').on('shown.bs.modal', function () { $('[id$=btnAceptStock]').focus(); }) 

                        $($(celdas[3]).children("input")[0]).val(json.stock);

                        $($(celdas[5]).children("input")[0]).val((json.stock * precio).toFixed(2));
                        var xfilas = $("#ajuste").find("tr");
                        //alert(xfilas.length);
                        var totalventa = 0;
                        for (x = 0; x < xfilas.length; x++) {
                            var xceldas = $(xfilas[x]).find("td");
                            var subtot = $($(xceldas[5]).children("input")[0]).val();
                            totalventa += parseFloat(subtot);
                            //alert(totalventa);
                        }
                        $('[id$=sumitatotal]').text('S/. ' + totalventa.toFixed(2));
                        $('[id$=lbltotal]').text('S/. ' + totalventa.toFixed(2));

                        $('[id$=tpagar]').text('S/. ' + totalventa.toFixed(2));

                        var montopagar = $('[id$=tpagar]').text();
                        $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
                        //txtmontorecibido
                        //aqui se calcula el igv del monto total
                        var igv = $('[id$=lbligvN]').text();
                        igv = igv.substr(5, 2);
                        var TipoDocumento = $('[id$=ddldocumento]').val();
                        //validar calculo de subtotal igv y total si es factura
                        //validar calculo de subtotal igv y total si es factura
                        /*if (TipoDocumento == '01') {*/
                            var TotalIgv = (igv * totalventa) / 100;
                            var subtotal = totalventa - TotalIgv;
                            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
                            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
                        //}
                        //else {
                        //    $('[id$=lblsubtotal]').text('S/. ' + totalventa.toFixed(2));
                        //    $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
                        //}
                        
                    }
                }
            })

            //alert('sigue el flujo');
            //$($(celdas[3]).children("input")[0]).val('0');
            //return;
            var tr = this.closest("tr");
            var total = 1;
            var inputs = tr.querySelectorAll(".input");
            inputs.forEach(function (e) {
                total *= e.value;
            });
            // mostramos el total con dos decimales
            tr.querySelector(".total").value = total.toFixed(2);
              // indicamos que calcule el total
            calcularTotal(this.closest("table"));
            //alert('sigue el flujo');
            var montopagar = $('[id$=tpagar]').text();
            $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
            return;
        }
        
    });

    $(document).on('click', "#DtTablaVentas tr", function () {


        var indice = $("tr", $(this).closest("table")).index(this);
        //alert(indice);
        var filas = $("#ajuste").find("tr");
        for (i = 0; i < filas.length; i++) {
            var celdas = $(filas[indice - 1]).find("td");
            var cantidad = $($(celdas[3]).children("input")[0]).val();
            var precio = $($(celdas[4]).children("input")[0]).val();
            var codigoproducto = $(celdas[7]).text();
            //alert(cantidad + ' ' + codigoproducto);

            $.ajax({
                type: "POST",
                url: "Ventas.aspx/ConsultaStockDisponible",
                data: '{"codProducto":"' + codigoproducto + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var json = $.parseJSON(response.d);
                    var stock = json.stock;
                    /////////////////////////////////////////

                    /////////////////////////////////////////
                    if (cantidad > parseInt(stock)) {
                        //alert('STOCK DISPONIBLE ' + json.stock +' UNIDADES');
                        $('[id$=spanstock]').text(json.stock.toString());
                        $("#modalstock").modal("show");
                        $('#modalstock').on('shown.bs.modal', function () { $('[id$=btnAceptStock]').focus(); }) 

                        $($(celdas[3]).children("input")[0]).val(json.stock);

                        $($(celdas[5]).children("input")[0]).val((json.stock * precio).toFixed(2));
                        var xfilas = $("#ajuste").find("tr");
                        //alert(xfilas.length);
                        var totalventa=0;
                        for (x = 0; x < xfilas.length; x++) {
                            var xceldas = $(xfilas[x]).find("td");
                            var subtot = $($(xceldas[5]).children("input")[0]).val();
                            totalventa += parseFloat(subtot);
                            //alert(totalventa);
                        }
                        $('[id$=sumitatotal]').text('S/. ' + totalventa.toFixed(2));
                        $('[id$=lbltotal]').text('S/. ' + totalventa.toFixed(2));

                        $('[id$=tpagar]').text('S/. ' + totalventa.toFixed(2));

                        var montopagar = $('[id$=tpagar]').text();
                        $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
                        //txtmontorecibido
                        //aqui se calcula el igv del monto total
                        var igv = $('[id$=lbligvN]').text();
                        igv = igv.substr(5, 2);
                        var TipoDocumento = $('[id$=ddldocumento]').val();
                        //validar calculo de subtotal igv y total si es factura
                        //validar calculo de subtotal igv y total si es factura
                       /* if (TipoDocumento == '01') {*/
                            var TotalIgv = (igv * totalventa) / 100;
                            var subtotal = totalventa - TotalIgv;
                            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
                            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
                        //}
                        //else {
                        //    $('[id$=lblsubtotal]').text('S/. ' + totalventa.toFixed(2));
                        //    $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
                        //}
                      
                    }
                }
            })

           

            //$($(celdas[3]).children("input")[0]).val('0');
            //return;
            var tr = this.closest("tr");
            var total = 1;
            var inputs = tr.querySelectorAll(".input");
            inputs.forEach(function (e) {
                total *= e.value;
            });
            // mostramos el total con dos decimales
            tr.querySelector(".total").value = total.toFixed(2);

           
            // indicamos que calcule el total
            calcularTotal(this.closest("table"));
            //alert('sigue el flujo');
            var montopagar = $('[id$=tpagar]').text();
            $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
            return;
        }
        
    });
   
    // funcion que genera la multiplicacion
    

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

        $('[id$=tpagar]').text('S/. ' + total.toFixed(2));

        //aqui se calcula el igv del monto total
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);
        var TipoDocumento = $('[id$=ddldocumento]').val();
        //validar calculo de subtotal igv y total si es factura
       /* if (TipoDocumento == '01') {*/
            var TotalIgv = (igv * total) / 100;
            var subtotal = total - TotalIgv;
            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));
        //}
        //else {
        //    $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
        //    $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
        //}
    }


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

        $('[id$=tpagar]').text('S/. ' + total.toFixed(2));

        //desde aqui empieza el calculo del igv si es factura o boleta
        var TipoDocumento = $('[id$=ddldocumento]').val();
        var igv = $('[id$=lbligvN]').text();
        igv = igv.substr(5, 2);
        /*if (TipoDocumento == '01') {*/

            //aqui se calcula el igv del monto total
            //validar calculo de subtotal igv y total si es factura

            var TotalIgv = (igv * total) / 100;
            var subtotal = total - TotalIgv;
            $('[id$=lbligv]').text('S/. ' + TotalIgv.toFixed(2));
            $('[id$=lblsubtotal]').text('S/. ' + subtotal.toFixed(2));


        //}
        //else {
        //    $('[id$=lblsubtotal]').text('S/. ' + total.toFixed(2));
        //    $('[id$=lbligv]').text('S/. ' + (0.00).toFixed(2));
        //}

        //document.getElementById('spTotal').innerHTML = total;
    } 

    //completar digitos de serie y correlativo
    function padDigits(number, digits) {
        return Array(Math.max(digits - String(number).length + 1, 0)).join(0) + number;
    }


    $('[id$=btnbuscarproductoventas]').click(function () {
        var contenido = $('[id$=txtproductoventafiltro]').val();

        if (contenido != '') {

            $('#cargando').show();

            var EsNumero = $('[id$=txtproductoventafiltro]').val();
            if (EsNumero != '') {
                if ($.isNumeric(EsNumero) == true) {
                    $.ajax({
                        type: "POST",
                        url: "Ventas.aspx/ListaProductoPorCodigoVentas",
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
                            $("#DtTablaVentas tr").find('td:eq(7)').each(function () {
                                //obtenemos el codigo de la celda
                                codigo = $(this).html();
                                //comparamos para ver si el código es igual a la busqueda
                                if (codigo == ISNUMBER) {
                                    mWarning();
                                    $('#cargando').hide();
                                    $('[id$=txtproductoventafiltro]').val('');
                                    $('[id$=txtproductoventafiltro]').focus();
                                    encontradoResultado = true;
                                }

                            })
                            if (!encontradoResultado)
                                var htmlTags = '<tr>' +
                                    '<td class="rank"><span></span></td>' +

                                    '<td>' + json.producto + '</td>' +
                                    '<td>' + json.descripcionmarca + '</td>' +
                                    '<td><input  type="number" class="InputCantidad input"  value="1" /></td>' +
                                    '<td><input id="Text2" type="number" class="InputPrecio input"  value="' + json.precioventa.toFixed(2) + '" /></td>' +
                                    '<td> <input  type="text" class="InputPrecio total"  value="' + json.precioventa.toFixed(2) + '" disabled/></td>' +
                                    '<td><button type="button" class="btn btn-block bg-gradient-danger btn-xs" onclick="deleteRow(this)"><i class="icon-recicle"></i></button></td>' +

                                    //'<td style="display:none;"><input id="Text3" type="text" class="codiprod" value="' + json.codproducto + '" /></td>' +
                                    '<td style="display:none;">' + json.codproducto + '</td>' +
                                    '<td style="display:none;">' + json.codbarras + '</td>' +
                                    '<td style="display:none;">' + json.codmarca + '</td>' +
                                    '<td style="display:none;">' + json.codunidad + '</td>' +
                                    '<td style="display: none;">' + json.codcategoria + '</td>' +
                                    '</tr>';
                            $('#DtTablaVentas tbody').append(htmlTags);
                            $('[id$=txtproductoventafiltro]').val('');
                            $('[id$=txtproductoventafiltro]').focus();


                            //////////////////////////////////////////////////////////////
                            sumar();

                            // calcular totales de abajo
                            var montopagar = $('[id$=tpagar]').text();
                            $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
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

                    $.ajax({
                        type: "POST",
                        url: "Ventas.aspx/ListaProductoPorCodigoVentas",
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
                            $("#DtTablaVentas tr").find('td:eq(7)').each(function () {
                                //obtenemos el codigo de la celda
                                codigo = $(this).html();
                                //comparamos para ver si el código es igual a la busqueda
                                if (codigo == ISNUMBER) {

                                    
                                    $("#modalproductorepetido").modal("show");
                                    $('#modalproductorepetido').on('shown.bs.modal', function () { $('[id$=btnAceptproductorepetido]').focus(); }) 

                                    $('#cargando').hide();
                                    
                                    encontradoResultado = true;
                                }

                            })
                            if (!encontradoResultado)
                                var htmlTags = '<tr>' +
                                    '<td class="rank"><span></span></td>' +

                                    '<td>' + json.producto + '</td>' +
                                    '<td>' + json.descripcionmarca + '</td>' +
                                    '<td><input  type="number" class="InputCantidad input"  value="1"/></td>' +
                                    '<td><input id="Text2" type="number" class="InputPrecio input"  value="' + json.precioventa.toFixed(2) + '" /></td>' +
                                    '<td> <input  type="text" class="InputPrecio total"  value="' + json.precioventa.toFixed(2) + '" disabled/></td>' +
                                    '<td><button type="button" class="btn btn-block bg-gradient-danger btn-xs" onclick="deleteRow(this)"><i class="icon-recicle"></i></button></td>' +

                                    //'<td style="display:none;"><input id="Text3" type="text" class="codiprod" value="' + json.codproducto + '" /></td>' +
                                    '<td style="display:none;">' + json.codproducto + '</td>' +
                                    '<td style="display:none;">' + json.codbarras + '</td>' +
                                    '<td style="display:none;">' + json.codmarca + '</td>' +
                                    '<td style="display:none;">' + json.codunidad + '</td>' +
                                    '<td style="display: none;">' + json.codcategoria + '</td>' +
                                    '</tr>';
                            $('#DtTablaVentas tbody').append(htmlTags);
                            $('[id$=txtproductoventafiltro]').val('');
                            $('[id$=txtproductoventafiltro]').focus();


                            //////////////////////////////////////////////////////////////
                            sumar();

                            // calcular totales de abajo
                            var montopagar = $('[id$=tpagar]').text();
                            $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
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
            else {
                $('#cargando').hide();
            }


            //estos son fuera del if y del esele if si no es numerico
            $('[id$=txtproductoventafiltro]').val('');
            $('[id$=txtproductoventafiltro]').focus();
        }

     
    })

    //validar contenido del monto a  pagar y con cuanto se paga
    $('[id$=txtmontorecibido]').keyup(function () {
        //alert('hola mundo');
        var monto = $('[id$=txtmontorecibido]').val();
        //alert(monto.length);
        if (monto.length == 0) {
            $('#LosTotales').hide();
        }
        else {
            $('#LosTotales').show();
            $('[id$=tpagacon]').text('S/. ' + $('[id$=txtmontorecibido]').val());
                       
            var montopagar = $('[id$=tpagar]').text();
            $('[id$=tcambio]').text('S/. ' + (parseFloat($('[id$=txtmontorecibido]').val()) - parseFloat(montopagar.substr(4, montopagar.length - 4))).toFixed(2));
            //txtmontorecibido
        }
       
    })

})