using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Drawing;
namespace CapaEntidades
{
    public partial class DocumentoCompraCabecera_E
    {
        public string codocumento { get; set; }
        public string numero_serie { get; set; }
        public string numero_documento { get; set; }
        public string codproveedor { get; set; }
        public string ruc { get; set; }
        public decimal importe { get; set; }
        public decimal subtotal { get; set; }
        public decimal igv { get; set; }
        public decimal igv_porcentaje { get; set; }
        public string codtipopago { get; set; }
        public string estado { get; set; }
        public DateTime fec_emision { get; set; }
        public string HoraEmision { get; set; }
        public DateTime fec_reg { get; set; }
        public string codlocal { get; set; }
        public string codusuario { get; set; }

        //agregados
        public int mes { get; set; }
        public decimal monto { get; set; }
        public double porcentaje { get; set; }
        public string sfec_emision { get; set; }
        public string descripcionDocumento { get; set; }
        public string razonsocial { get; set; }
        public string descripcionTipoPago { get; set; }
        public string fechainicio { get; set; }
        public string fechafin { get; set; }
        public string descripcionpersona { get; set; }
        //agregados
        public string cajero { get; set; }
        public string xfec_emision { get; set; }

        public string año { get; set; }

        public string xmes { get; set; }
        public int total { get; set; }
        public int xaño { get; set; }
        public int xaño2 { get; set; }
        public int cantidadAños { get; set; }
        public decimal xtotal { get; set; }
       
        public string añocompra { get; set; }
        public string añoventa { get; set; }

        public int mescompra { get; set; }
        public int mesventa { get; set; }
        public decimal importecompra { get; set; }
        public decimal importeventa { get; set; }

        public decimal minimo { get; set; }
        public decimal maximo { get; set; }

        public decimal importeCompras { get; set; }
        public decimal importeVentas { get; set; }
        public string descripcion { get; set; }
        public int totales { get; set; }
       
    }
}