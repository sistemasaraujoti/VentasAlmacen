using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class MENU_E 
{ 
public string codmenu{ get; set;} 
public string nombremenu{ get; set;} 
public string nivel{ get; set;} 
public string url{ get; set;} 
public string codusuario{ get; set;} 
public string codlocal{ get; set;} 
public DateTime fecreg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
     public string estado { get; set; }
        public string codperfil { get; set; }
 
} 
}