using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class usuarios_E 
{ 
public string codusuario{ get; set;} 
public string codperfil{ get; set;} 
public string codlocal{ get; set;} 
public string coddocumento{ get; set;} 
public string apellidos{ get; set;} 
public string nombres{ get; set;} 
public string genero{ get; set;} 
public string estado{ get; set;} 
public string clave{ get; set;} 
public DateTime? fereg{ get; set;} 
public DateTime fecmod{ get; set;} 
        //agregados
        public string descripcionperfil { get; set; }
        public string xfecreg { get; set; }
        public string xfecmod { get; set; }

} 
}