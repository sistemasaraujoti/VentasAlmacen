using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class MENU_R 
 { 
  private static MENU_L obj = new MENU_L(); 
 
  public static List<MENU_E> Lista() 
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
 
  public static List<MENU_E> ListaPorCodigo(MENU_E MENU) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(MENU_E MENU) 
  { 
   try 
   { 
    return obj.Agregar(MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(MENU_E MENU) 
  { 
   try 
   { 
    return obj.Editar(MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(MENU_E MENU) 
  { 
   try 
   { 
    return obj.Eliminar(MENU); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //menu padre
        public static List<MENU_E> ListaPadre(MENU_E MENU)
        {
            try
            {
                return obj.ListaPadre(MENU);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista hijo
        public static List<MENU_E> ListaHijo(MENU_E MENU)
        {
            try
            {
                return obj.ListaHijo(MENU);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaHijoPermisos
        public static List<MENU_E> ListaHijoPermisos(MENU_E MENU)
        {
            try
            {
                return obj.ListaHijoPermisos(MENU);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaHijoPermisosActivos
        public static List<MENU_E> ListaHijoPermisosActivos(MENU_E MENU)
        {
            try
            {
                return obj.ListaHijoPermisosActivos(MENU);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
} 
