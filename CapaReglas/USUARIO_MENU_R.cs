using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class USUARIO_MENU_R 
 { 
  private static USUARIO_MENU_L obj = new USUARIO_MENU_L(); 
 
  public static List<USUARIO_MENU_E> Lista() 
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
 
  public static List<USUARIO_MENU_E> ListaPorCodigo(USUARIO_MENU_E USUARIO_MENU) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(USUARIO_MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(USUARIO_MENU_E USUARIO_MENU) 
  { 
   try 
   { 
    return obj.Agregar(USUARIO_MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(USUARIO_MENU_E USUARIO_MENU) 
  { 
   try 
   { 
    return obj.Editar(USUARIO_MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(USUARIO_MENU_E USUARIO_MENU) 
  { 
   try 
   { 
    return obj.Eliminar(USUARIO_MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
