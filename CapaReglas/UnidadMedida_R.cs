using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class UnidadMedida_R 
 { 
  private static UnidadMedida_L obj = new UnidadMedida_L(); 
 
  public static List<UnidadMedida_E> Lista() 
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
 
  public static List<UnidadMedida_E> ListaPorCodigo(UnidadMedida_E UnidadMedida) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(UnidadMedida); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(UnidadMedida_E UnidadMedida) 
  { 
   try 
   { 
    return obj.Agregar(UnidadMedida); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(UnidadMedida_E UnidadMedida) 
  { 
   try 
   { 
    return obj.Editar(UnidadMedida); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(UnidadMedida_E UnidadMedida) 
  { 
   try 
   { 
    return obj.Eliminar(UnidadMedida); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista unidad de medida
        public static List<UnidadMedida_E> ListaUnidadMedida()
        {
            try
            {
                return obj.ListaUnidadMedida();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista editar unidad medida
        public static List<UnidadMedida_E> ListaEditarUnidadMedida(UnidadMedida_E UnidadMedida)
        {
            try
            {
                return obj.ListaEditarUnidadMedida(UnidadMedida);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        //lista unidad de medida
        public static List<UnidadMedida_E> ListaNuevo()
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
        //lista combo activos
        public static List<UnidadMedida_E> ListaComboActivos()
        {
            try
            {
                return obj.ListaComboActivos();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
