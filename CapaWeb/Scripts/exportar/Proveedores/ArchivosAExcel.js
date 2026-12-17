Sys.Application.add_load(function () {
    $('#btnTableToExcel').on('click', requestDescargar);

    function requestDescargar() {
        tableToExcel('DTproveedores', 'facturas proveedor')
    }

})