using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class proveedores_R 
 { 
  private static proveedores_L obj = new proveedores_L(); 
 
  public static List<proveedores_E> Lista() 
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
 
  public static List<proveedores_E> ListaPorCodigo(proveedores_E proveedores) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(proveedores); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(proveedores_E proveedores) 
  { 
   try 
   { 
    return obj.Agregar(proveedores); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(proveedores_E proveedores) 
  { 
   try 
   { 
    return obj.Editar(proveedores); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(proveedores_E proveedores) 
  { 
   try 
   { 
    return obj.Eliminar(proveedores); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista editar
        public static List<proveedores_E> ListaEditar(proveedores_E proveedores)
        {
            try
            {
                return obj.ListaEditar(proveedores);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //proveedores filtro
        public static List<proveedores_E> ProveedoesFiltro(proveedores_E proveedores)
        {
            try
            {
                return obj.ProveedoesFiltro(proveedores);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
