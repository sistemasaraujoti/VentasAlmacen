using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class clientes_E 
{ 
public string cod_cliente{ get; set;}
        public string xcod_cliente { get; set; }
        public string ruc{ get; set;} 
public string paterno{ get; set;} 
public string materno{ get; set;} 
public string nombres{ get; set;} 
public string razonsocial{ get; set;} 
public string telefono{ get; set;} 
public string celular{ get; set;} 
public string codtipopersona{ get; set;} 
public string DNI{ get; set;} 
public string domicilio{ get; set;} 
public string email{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
public string codlocal{ get; set;} 
public string codusuario{ get; set;}
        //agregado

        public string descripcionpersona { get; set; }
        public string xfecreg { get; set; }
        public string xfecmod { get; set; }

        public string cliente { get; set; }

 
} 
}