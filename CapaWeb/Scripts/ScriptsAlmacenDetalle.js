

Sys.Application.add_load(function () {
//window.onload = alert(localStorage.getItem("nombre_variable"));
    //alert(localStorage.getItem("nombre_variable"));
   
  
    var codalmacen = localStorage.getItem("nombre_variable");

    //$('[id$=txtcodigoalmacenX]').val(codalmacen);

    var AlmacenDetalle = {};
    AlmacenDetalle.codalmacen = codalmacen

    $.ajax({
        type: "POST",
        url: "AlmacenDetalle.aspx/ListaPorAlamcen",
        data: '{obj:' + JSON.stringify(AlmacenDetalle) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var json = $.parseJSON(response.d);

            $.each(json, function (i, item) {
                //alert(json[i].descripcioncategoria);
                var htmlTags = '<tr>' +
                    '<td style="display:none">' + json[i].codalmacen + '</td>' +
                    '<td style="display:none">' + json[i].codmarca + '</td>' +
                    '<td style="display:none">' + json[i].codunidad + '</td>' +
                    '<td style="display:none">' + json[i].codcategoria + '</td>' +

                    '<td>' + json[i].codproducto + '</td>' +
                    '<td>' + json[i].descripcionproductos + '</td>' +
                    '<td>' + json[i].descripcionmarca + '</td>' +
                    '<td>' + json[i].descripcionunidadmedida + '</td>' +
                    '<td>' + json[i].descripcioncategoria + '</td>' +                    
                    '<td>' + json[i].unidadesXcodunidad + '</td>' +
                    '<td>' + json[i].stock + '</td>' +
                    //'<td><button type="button" class="btn btn-block bg-gradient-primary btn-xs" >Desglosar</button></td>' +
                    '<td style="display:none">' + json[i].preciocompra.toFixed(2) + '</td>' +
                    '<td style="display:none">' + json[i].precioventa.toFixed(2) + '</td>' +
                    
                    '</tr>';

                $('#DtAlmacenDetalle tbody').append(htmlTags);
               
            });
            $('#cargando').hide();
        },
        error: function (err) {
            
        }
    })

})