using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class productos_E 
{ 
public string codproducto{ get; set;} 
public string codbarras{ get; set;} 
public string descripcionproductos{ get; set;} 
public string concentracion{ get; set;} 
public string codmarca{ get; set;} 
public string codcategoria{ get; set;} 
public string codunidad{ get; set;} 
public int unidadesXcodunidad{ get; set;} 
public string estado{ get; set;} 
public int stockminimo{ get; set;} 
public int stockmaximo{ get; set;} 
public decimal preciocompra{ get; set;} 
public decimal precioventa{ get; set;} 
public string codlocal{ get; set;} 
public string codusuario{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
        public string xfecreg { get; set; }
        public string xfecmod { get; set; }

        public string descripcionmarca { get; set; }
        public string descripcionunidadmedida { get; set; }

 public string producto { get; set; }
        
} 
}