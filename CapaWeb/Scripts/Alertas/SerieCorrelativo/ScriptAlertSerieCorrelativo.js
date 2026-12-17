//Sys.Application.add_load(function () {
function mError() {
    //$('[id$=btnaddcategoria]').click(function (e) {
    swal("Error!", "Revise Antes de Guardar El Documento!", "error");
    //});
}
//});
function mExito() {
    //$('[id$=btnaddcategoria]').click(function (e) {
    swal("Exito!", "Registro De Documento Guardado!", "success");
    //});
}

function mExitoE() {
    //$('[id$=btnaddcategoria]').click(function (e) {
    swal("Exito!", "Registro De Documento Modificado!", "success");
    //});
}

function mWarning() {
    //$('[id$=btnaddcategoria]').click(function (e) {
    swal("Advertencia!", "Revise Campos Obligatorios Antes de Guardar", "warning");
    //});
}

function mErrorKey() {
    //$('[id$=btnaddcategoria]').click(function (e) {
    swal("Error!", "La serie ya Existe para el documento seleccionado", "error");
    //});
}
