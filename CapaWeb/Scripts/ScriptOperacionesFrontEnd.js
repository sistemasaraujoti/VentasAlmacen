Sys.Application.add_load(function () {
    $('.BlockDeletion').on('keydown', function (e) {
        try {
            if ((e.keyCode == 8 || e.keyCode == 46))
                return false;
            else
                return true;
        }
        catch (Exception) {
            return false;
        }
    });
    //solo decimales
    $('.decimales').on('input', function () {
        this.value = this.value.replace(/[^0-9,.]/g, '').replace(/,/g, '.');
    });
    //solo enteros
    $('.enteros').on('input', function () {
        this.value = this.value.replace(/[^0-9]/g, '').replace(/,/g, '.');
    });
  
});