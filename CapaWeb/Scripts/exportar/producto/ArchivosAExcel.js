Sys.Application.add_load(function () {
    $('#btnTableToExcel').on('click', requestDescargar);

    function requestDescargar() {
        tableToExcel('DTproductos2', 'facturas proveedor')
    }

})