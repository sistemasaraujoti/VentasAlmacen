using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class tipopersona_R 
 { 
  private static tipopersona_L obj = new tipopersona_L(); 
 
  public static List<tipopersona_E> Lista() 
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
 
  public static List<tipopersona_E> ListaPorCodigo(tipopersona_E tipopersona) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(tipopersona); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(tipopersona_E tipopersona) 
  { 
   try 
   { 
    return obj.Agregar(tipopersona); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(tipopersona_E tipopersona) 
  { 
   try 
   { 
    return obj.Editar(tipopersona); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(tipopersona_E tipopersona) 
  { 
   try 
   { 
    return obj.Eliminar(tipopersona); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista combo
        public static List<tipopersona_E> ListaCombo()
        {
            try
            {
                return obj.ListaCombo();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
