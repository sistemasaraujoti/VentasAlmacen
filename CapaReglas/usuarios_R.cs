using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class usuarios_R 
 { 
  private static usuarios_L obj = new usuarios_L(); 
 
  public static List<usuarios_E> ListaUsuario() 
  { 
   try 
   { 
    return obj.ListaUsuario(); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static List<usuarios_E> ListaPorCodigo(usuarios_E usuarios) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(usuarios); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(usuarios_E usuarios) 
  { 
   try 
   { 
    return obj.Agregar(usuarios); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(usuarios_E usuarios) 
  { 
   try 
   { 
    return obj.Editar(usuarios); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(usuarios_E usuarios) 
  { 
   try 
   { 
    return obj.Eliminar(usuarios); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //usuario login
        public static List<usuarios_E> ListaUsiarioLogin(usuarios_E usuarios)
        {
            try
            {
                return obj.ListaUsiarioLogin(usuarios);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
