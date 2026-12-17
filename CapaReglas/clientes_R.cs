using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class clientes_R 
 { 
  private static clientes_L obj = new clientes_L(); 
 
  public static List<clientes_E> Lista() 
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
 
  public static List<clientes_E> ListaPorCodigo(clientes_E clientes) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(clientes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(clientes_E clientes) 
  { 
   try 
   { 
    return obj.Agregar(clientes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(clientes_E clientes) 
  { 
   try 
   { 
    return obj.Editar(clientes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(clientes_E clientes) 
  { 
   try 
   { 
    return obj.Eliminar(clientes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //clientes filtro
        public static List<clientes_E> ClientesFiltro(clientes_E clientes)
        {
            try
            {
                return obj.ClientesFiltro(clientes);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
