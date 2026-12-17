Sys.Application.add_load(function () {
    $("#DTcategorias").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    $('#example2').DataTable({
        "paging": true,
        "lengthChange": false,
        "searching": false,
        "ordering": true,
        "info": true,
        "autoWidth": false,
        "responsive": true,
    });
    $("#DTmarcas").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    $("#DTUnidadMedida").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    $("#DTAlmacen").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    $("#DtTipoDocumento").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    $("#DTTipoPago").DataTable({
        "responsive": true,
        "autoWidth": false,
    });
    //$("#DTusuarios").DataTable({
    //    "responsive": true,
    //    "autoWidth": false,
    //});

    //$("#DTclientes").DataTable({
    //    "responsive": true,
    //    "autoWidth": false,
    //    "columnDefs": [
    //        { "visible": false, "targets": 0 },
    //        { "visible": false, "targets": 8 },
    //        { "visible": false, "targets": 9 },
    //        { "visible": false, "targets": 10 },
    //        { "visible": false, "targets": 11 },
    //        { "visible": false, "targets": 12 },
    //        { "visible": false, "targets": 13 },
    //        { "visible": false, "targets": 14 },
    //        { "visible": false, "targets": 15 },
    //        { "visible": false, "targets": 16 }
    //    ],
       

    //});
    
});