using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class Inventario_E 
{ 
public string codinventario{ get; set;} 
public string codproducto{ get; set;} 
public string codcategoria{ get; set;} 
public string codmarca{ get; set;} 
public string codunidad{ get; set;} 
public string codlocal{ get; set;} 
public int stock{ get; set;} 
public string codusuario{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
        public string descripcionproductos { get; set; }
        public string descripcionmarca { get; set; }
        public int entradas { get; set; }
        public int salidas { get; set; }
        public string descripcionunidadmedida { get; set; }
        public int unidadesXcodunidad { get; set; }


} 
}