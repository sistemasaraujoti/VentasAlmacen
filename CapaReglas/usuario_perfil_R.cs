using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class usuario_perfil_R 
 { 
  private static usuario_perfil_L obj = new usuario_perfil_L(); 
 
  public static List<usuario_perfil_E> Lista() 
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
 
  public static List<usuario_perfil_E> ListaPorCodigo(usuario_perfil_E usuario_perfil) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(usuario_perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(usuario_perfil_E usuario_perfil) 
  { 
   try 
   { 
    return obj.Agregar(usuario_perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(usuario_perfil_E usuario_perfil) 
  { 
   try 
   { 
    return obj.Editar(usuario_perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(usuario_perfil_E usuario_perfil) 
  { 
   try 
   { 
    return obj.Eliminar(usuario_perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
