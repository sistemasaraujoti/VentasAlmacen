using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class empresa_R 
 { 
  private static empresa_L obj = new empresa_L(); 
 
  public static List<empresa_E> Lista() 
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
 
  public static List<empresa_E> ListaPorCodigo(empresa_E empresa) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(empresa); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(empresa_E empresa) 
  { 
   try 
   { 
    return obj.Agregar(empresa); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(empresa_E empresa) 
  { 
   try 
   { 
    return obj.Editar(empresa); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(empresa_E empresa) 
  { 
   try 
   { 
    return obj.Eliminar(empresa); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
