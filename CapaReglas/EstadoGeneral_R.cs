using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class EstadoGeneral_R 
 { 
  private static EstadoGeneral_L obj = new EstadoGeneral_L(); 
 
  public static List<EstadoGeneral_E> Lista() 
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
 
  public static List<EstadoGeneral_E> ListaPorCodigo(EstadoGeneral_E EstadoGeneral) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(EstadoGeneral); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(EstadoGeneral_E EstadoGeneral) 
  { 
   try 
   { 
    return obj.Agregar(EstadoGeneral); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(EstadoGeneral_E EstadoGeneral) 
  { 
   try 
   { 
    return obj.Editar(EstadoGeneral); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(EstadoGeneral_E EstadoGeneral) 
  { 
   try 
   { 
    return obj.Eliminar(EstadoGeneral); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista combo estado
        public static List<EstadoGeneral_E> ListaComboEstado()
        {
            try
            {
                return obj.ListaComboEstado();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
