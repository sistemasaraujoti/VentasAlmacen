using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class AlmacenDetalle_E 
{ 
public string codalmacen{ get; set;} 
public string codproducto{ get; set;} 
public string codcategoria{ get; set;} 
public string codmarca{ get; set;} 
public string codunidad{ get; set;} 
public string codlocal{ get; set;} 
public int stock{ get; set;} 
public decimal preciocompra{ get; set;} 
public decimal precioventa{ get; set;} 
public string codusuario{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
        public string descripcionproductos { get; set; }
        public string descripcionmarca { get; set; }
        public string descripcionunidadmedida { get; set; }
        public string descripcioncategoria { get; set; }
        public int unidadesXcodunidad { get; set; }



} 
}