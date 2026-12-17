using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class almacen_R 
 { 
  private static almacen_L obj = new almacen_L(); 
 
  public static List<almacen_E> Lista() 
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
 
  public static List<almacen_E> ListaPorCodigo(almacen_E almacen) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(almacen); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(almacen_E almacen) 
  { 
   try 
   { 
    return obj.Agregar(almacen); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(almacen_E almacen) 
  { 
   try 
   { 
    return obj.Editar(almacen); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(almacen_E almacen) 
  { 
   try 
   { 
    return obj.Eliminar(almacen); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista unidad de medida
        public static List<almacen_E> ListaAlmacen()
        {
            try
            {
                return obj.ListaAlmacen();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista editar unidad medida
        public static List<almacen_E> ListaEditarAlmacen(almacen_E almacen)
        {
            try
            {
                return obj.ListaEditarAlmacen(almacen);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        //lista unidad de medida
        public static List<almacen_E> ListaNuevo()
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
        } 
} 
