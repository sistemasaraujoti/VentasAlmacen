using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class DocumentoCompraDetalle_R 
 { 
  private static DocumentoCompraDetalle_L obj = new DocumentoCompraDetalle_L(); 
 
  public static List<DocumentoCompraDetalle_E> Lista() 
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
 
  public static List<DocumentoCompraDetalle_E> ListaPorCodigo(DocumentoCompraDetalle_E DocumentoCompraDetalle) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(DocumentoCompraDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(DocumentoCompraDetalle_E DocumentoCompraDetalle) 
  { 
   try 
   { 
    return obj.Agregar(DocumentoCompraDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(DocumentoCompraDetalle_E DocumentoCompraDetalle) 
  { 
   try 
   { 
    return obj.Editar(DocumentoCompraDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(DocumentoCompraDetalle_E DocumentoCompraDetalle) 
  { 
   try 
   { 
    return obj.Eliminar(DocumentoCompraDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //detalle de compra
        public static List<DocumentoCompraDetalle_E> ListaDetallePorCodigo(DocumentoCompraDetalle_E DocumentoCompraDetalle)
        {
            try
            {
                return obj.ListaDetallePorCodigo(DocumentoCompraDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
