Sys.Application.add_load(function () {
    $('#btnTableToExcel').on('click', requestDescargar);

    function requestDescargar() {
        tableToExcel('DTAlmacen', 'facturas proveedor')
    }

})