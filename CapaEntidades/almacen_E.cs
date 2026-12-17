using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class almacen_E 
{ 
public string codalmacen{ get; set;} 
public string descripcion{ get; set;} 
public string codlocal{ get; set;} 
public string estado{ get; set;} 
public string codusuario{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
        public string xfecreg { get; set; }
        public string xfecmod { get; set; }

 
} 
}