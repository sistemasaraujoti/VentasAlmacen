using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class tipodocuemntoIdentidad_R 
 { 
  private static tipodocuemntoIdentidad_L obj = new tipodocuemntoIdentidad_L(); 
 
  public static List<tipodocuemntoIdentidad_E> Lista() 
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
 
  public static List<tipodocuemntoIdentidad_E> ListaPorCodigo(tipodocuemntoIdentidad_E tipodocuemntoIdentidad) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(tipodocuemntoIdentidad); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad) 
  { 
   try 
   { 
    return obj.Agregar(tipodocuemntoIdentidad); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad) 
  { 
   try 
   { 
    return obj.Editar(tipodocuemntoIdentidad); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad) 
  { 
   try 
   { 
    return obj.Eliminar(tipodocuemntoIdentidad); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
