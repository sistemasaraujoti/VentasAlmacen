using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class productos_R 
 { 
  private static productos_L obj = new productos_L(); 
 
  public static List<productos_E> Lista() 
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
 
  public static List<productos_E> ListaPorCodigo(productos_E productos) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(productos); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(productos_E productos) 
  { 
   try 
   { 
    return obj.Agregar(productos); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(productos_E productos) 
  { 
   try 
   { 
    return obj.Editar(productos); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(productos_E productos) 
  { 
   try 
   { 
    return obj.Eliminar(productos); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista editar
        public static List<productos_E> ListaEditar(productos_E productos)
        {
            try
            {
                return obj.ListaEditar(productos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //productos filtro compra
        public static List<productos_E> ProductosFiltroCompra(productos_E productos)
        {
            try
            {
                return obj.ProductosFiltroCompra(productos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //productos filtro venta
        public static List<productos_E> ProductosFiltroVenta(productos_E productos)
        {
            try
            {
                return obj.ProductosFiltroVenta(productos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //productos para añadir compra
        public static List<productos_E> ListaPorCodigoCompra(productos_E productos)
        {
            try
            {
                return obj.ListaPorCodigoCompra(productos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //productos para añadir ventas
        public static List<productos_E> ListaPorCodigoVenta(productos_E productos)
        {
            try
            {
                return obj.ListaPorCodigoVenta(productos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
