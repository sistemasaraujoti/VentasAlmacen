using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class categorias_R 
 { 
  private static categorias_L obj = new categorias_L(); 
 
  public static List<categorias_E> Lista() 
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
 
  public static List<categorias_E> ListaPorCodigo(categorias_E categorias) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(categorias); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(categorias_E categorias) 
  { 
   try 
   { 
    return obj.Agregar(categorias); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(categorias_E categorias) 
  { 
   try 
   { 
    return obj.Editar(categorias); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(categorias_E categorias) 
  { 
   try 
   { 
    return obj.Eliminar(categorias); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista nuevo
        public static List<categorias_E> ListaNuevo()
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

        public static List<categorias_E> ListaCategorias()
        {
            try
            {
                return obj.ListaCategorias();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //lisyta categoria editar
        public static List<categorias_E> ListaEditarCategoria(categorias_E categorias)
        {
            try
            {
                return obj.ListaEditarCategoria(categorias);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lsita combo activos
        public static List<categorias_E> ListaComboActivos()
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
