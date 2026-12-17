using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class TipoDocumento_E 
{ 
public string codocumento{ get; set;} 
public string descripcionDocumento{ get; set;} 
public string estado{ get; set;} 
public decimal igv{ get; set;} 
public string codlocal{ get; set;} 
public DateTime fechareg{ get; set;} 
public DateTime fecmod{ get; set;} 
public string codusuario{ get; set;} 
        //agregados
        public string xfecreg { get; set; }
        public string xfecmod { get; set; }


} 
}