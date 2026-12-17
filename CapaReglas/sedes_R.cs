using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class sedes_R 
 { 
  private static sedes_L obj = new sedes_L(); 
 
  public static List<sedes_E> ListaSedesCombo() 
  { 
   try 
   { 
    return obj.ListaSedesCombo(); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static List<sedes_E> ListaPorCodigo(sedes_E sedes) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(sedes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(sedes_E sedes) 
  { 
   try 
   { 
    return obj.Agregar(sedes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(sedes_E sedes) 
  { 
   try 
   { 
    return obj.Editar(sedes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(sedes_E sedes) 
  { 
   try 
   { 
    return obj.Eliminar(sedes); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
