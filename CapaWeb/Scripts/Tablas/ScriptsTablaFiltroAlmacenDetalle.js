function Eliminar(i) {
    document.getElementsByTagName("table")[0].setAttribute("id", "tableid");
    document.getElementById("tableid").deleteRow(i);
}
function Buscar() {
    var tabla = document.getElementById('DtAlmacenDetalle');
    var busqueda = document.getElementById('txtalmacendetallefiltro').value.toLowerCase();
    var cellsOfRow = "";
    var found = false;
    var compareWith = "";
    for (var i = 1; i < tabla.rows.length; i++) {
        cellsOfRow = tabla.rows[i].getElementsByTagName('td');
        found = false;
        for (var j = 0; j < cellsOfRow.length && !found; j++) {
            compareWith = cellsOfRow[j].innerHTML.toLowerCase(); if (busqueda.length == 0 || (compareWith.indexOf(busqueda) > -1)) {
                found = true;
            }
        }
        if (found) {
            tabla.rows[i].style.display = '';
        } else {
            tabla.rows[i].style.display = 'none';
        }
    }
}