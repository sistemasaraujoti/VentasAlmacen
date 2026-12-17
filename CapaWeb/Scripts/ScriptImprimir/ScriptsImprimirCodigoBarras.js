//funcion para imprimir
function printCanvas() {
    //se invoca al id del elemento CANVAS que contiene el codigo de barras
    const dataUrl = document.getElementById('CodiBarras').toDataURL();

    let windowContent = '<!DOCTYPE html>';
    windowContent += '<html>';
    windowContent += '<head><title>IMPRIMIR CODIGO DE BARRAS</title></head>';
    windowContent += '<body>';
    windowContent += '<img src="' + dataUrl + '">';
    windowContent += '</body>';
    windowContent += '</html>';

    const printWin = window.open('', '', 'width=' + screen.availWidth + ',height=' + screen.availHeight);
    printWin.document.open();
    printWin.document.write(windowContent);

    printWin.document.addEventListener('load', function () {
        printWin.focus();
        printWin.print();
        printWin.document.close();
        printWin.close();
    }, true);
}
    //fin funcion para imprimir