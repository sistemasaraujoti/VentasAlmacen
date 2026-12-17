using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class DocumentoVentaDetalle_R 
 { 
  private static DocumentoVentaDetalle_L obj = new DocumentoVentaDetalle_L(); 
 
  public static List<DocumentoVentaDetalle_E> Lista() 
  { 
   try 
   { 
    return obj.Lista(); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static List<DocumentoVentaDetalle_E> ListaPorCodigo(DocumentoVentaDetalle_E DocumentoVentaDetalle) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(DocumentoVentaDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(DocumentoVentaDetalle_E DocumentoVentaDetalle) 
  { 
   try 
   { 
    return obj.Agregar(DocumentoVentaDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(DocumentoVentaDetalle_E DocumentoVentaDetalle) 
  { 
   try 
   { 
    return obj.Editar(DocumentoVentaDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(DocumentoVentaDetalle_E DocumentoVentaDetalle) 
  { 
   try 
   { 
    return obj.Eliminar(DocumentoVentaDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //seleccionar detalle
        public static List<DocumentoVentaDetalle_E> ListaDocumentoDetalleVentaSeleccionar(DocumentoVentaDetalle_E DocumentoVentaDetalle)
        {
            try
            {
                return obj.ListaDocumentoDetalleVentaSeleccionar(DocumentoVentaDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaReporteProductosMasVendidos
        public static List<DocumentoVentaDetalle_E> ListaReporteProductosMasVendidos(DocumentoVentaDetalle_E DocumentoVentaDetalle)
        {
            try
            {
                return obj.ListaReporteProductosMasVendidos(DocumentoVentaDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaReporteIngresosEnLinea
        public static List<DocumentoVentaDetalle_E> ListaReporteIngresosEnLinea(DocumentoVentaDetalle_E DocumentoVentaDetalle)
        {
            try
            {
                return obj.ListaReporteIngresosEnLinea(DocumentoVentaDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
} 
