using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class TipoPago_R 
 { 
  private static TipoPago_L obj = new TipoPago_L(); 
 
  public static List<TipoPago_E> Lista() 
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
 
  public static List<TipoPago_E> ListaPorCodigo(TipoPago_E TipoPago) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(TipoPago); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(TipoPago_E TipoPago)
        {
            try
            {
                return obj.Agregar(TipoPago);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int Editar(TipoPago_E TipoPago) 
  { 
   try 
   { 
    return obj.Editar(TipoPago); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(TipoPago_E TipoPago) 
  { 
   try 
   { 
    return obj.Eliminar(TipoPago); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }

        public static List<TipoPago_E> ListaNuevo()
        {
            try
            {
                return obj.ListaNuevo();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista tipo pago editar
        public static List<TipoPago_E> ListaEditarTipoPago(TipoPago_E TipoPago)
        {
            try
            {
                return obj.ListaEditarTipoPago(TipoPago);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista combo
        public static List<TipoPago_E> ListaCombo()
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
