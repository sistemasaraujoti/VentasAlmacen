using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class Inventario_R 
 { 
  private static Inventario_L obj = new Inventario_L();

        public static List<Inventario_E> GenerarInventarioDiario()
        {
            try
            {
                return obj.GenerarInventarioDiario();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<Inventario_E> Lista() 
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
 
  public static List<Inventario_E> ListaPorCodigo(Inventario_E Inventario) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(Inventario); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(Inventario_E Inventario) 
  { 
   try 
   { 
    return obj.Agregar(Inventario); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(Inventario_E Inventario) 
  { 
   try 
   { 
    return obj.Editar(Inventario); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(Inventario_E Inventario) 
  { 
   try 
   { 
    return obj.Eliminar(Inventario); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 } 
} 
