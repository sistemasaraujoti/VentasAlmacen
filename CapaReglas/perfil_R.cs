using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class perfil_R 
 { 
  private static perfil_L obj = new perfil_L();

        public static List<perfil_E> Lista()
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
        //ListaNuevo
        public static List<perfil_E> ListaNuevo()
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
        public static List<perfil_E> ListaPefilCombo() 
  { 
   try 
   { 
    return obj.ListaPefilCombo(); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static List<perfil_E> ListaPorCodigo(perfil_E perfil) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(perfil_E perfil)
        {
            try
            {
                return obj.Agregar(perfil);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int Editar(perfil_E perfil) 
  { 
   try 
   { 
    return obj.Editar(perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(perfil_E perfil) 
  { 
   try 
   { 
    return obj.Eliminar(perfil); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //ListaEditarPerfil
        public static List<perfil_E> ListaEditarPerfil(perfil_E perfil)
        {
            try
            {
                return obj.ListaEditarPerfil(perfil);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
} 
