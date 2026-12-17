using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class proveedores_E 
{ 
public string codproveedor{ get; set;} 
public string razonsocial{ get; set;} 
public string direccion{ get; set;} 
public string ruc{ get; set;} 
public string telefono{ get; set;} 
public string paterno{ get; set;} 
public string materno{ get; set;} 
public string nombre{ get; set;} 
public string codpersona{ get; set;} 
public string codlocal{ get; set;} 
public string correo{ get; set;} 
public string codusuario{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;}
        
        public string xfecreg { get; set; }
        public string descripcionpersona { get; set; }

        public string xcodproveedor { get; set; }

        public string proveedor { get; set; }
     
} 
}