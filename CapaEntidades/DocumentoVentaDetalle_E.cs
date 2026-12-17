using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing; 
namespace CapaEntidades 
{ 
public partial  class DocumentoVentaDetalle_E 
{ 
public string codocumento{ get; set;} 
public string numero_serie{ get; set;} 
public string numero_documento{ get; set;} 
public string indice{ get; set;} 
public string codbarras{ get; set;} 
public string codmarca{ get; set;} 
public string codcategoria{ get; set;} 
public string codunidad{ get; set;} 
public string codproducto{ get; set;} 
public int cantidad{ get; set;} 
public decimal precioventa{ get; set;} 
public DateTime fec_emision{ get; set;} 
public string HoraEmision{ get; set;} 
public DateTime fec_reg{ get; set;} 
public string codlocal{ get; set;} 
public string codusuario{ get; set;} 
        //agregados
        public string producto { get; set; }

        public string descripcionproductos { get; set; }
        public string descripcionmarca { get; set; }
        public string descripcionunidadmedida { get; set; }
        public int unidadesXcodunidad { get; set; }
        public string fechainicio { get; set; }
        public string fechafin { get; set; }

} 
}