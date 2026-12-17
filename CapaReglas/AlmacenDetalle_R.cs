using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class AlmacenDetalle_R 
 { 
  private static AlmacenDetalle_L obj = new AlmacenDetalle_L(); 
 
  public static List<AlmacenDetalle_E> Lista() 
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
 
  public static List<AlmacenDetalle_E> ListaPorCodigo(AlmacenDetalle_E AlmacenDetalle) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(AlmacenDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(AlmacenDetalle_E AlmacenDetalle) 
  { 
   try 
   { 
    return obj.Agregar(AlmacenDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(AlmacenDetalle_E AlmacenDetalle) 
  { 
   try 
   { 
    return obj.Editar(AlmacenDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(AlmacenDetalle_E AlmacenDetalle) 
  { 
   try 
   { 
    return obj.Eliminar(AlmacenDetalle); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista de almacen por codigo
        public static List<AlmacenDetalle_E> ListaPorCodigoAlmacenDetalle(AlmacenDetalle_E AlmacenDetalle)
        {
            try
            {
                return obj.ListaPorCodigoAlmacenDetalle(AlmacenDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        public static List<AlmacenDetalle_E> ListaPorCodbarrasStock(AlmacenDetalle_E AlmacenDetalle)
        {
            try
            {
                return obj.ListaPorCodbarrasStock(AlmacenDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //consulta al sotck de cada producto para sumarlo al carrito
        public static List<AlmacenDetalle_E> ConsultaStockProducto(AlmacenDetalle_E AlmacenDetalle)
        {
            try
            {
                return obj.ConsultaStockProducto(AlmacenDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
