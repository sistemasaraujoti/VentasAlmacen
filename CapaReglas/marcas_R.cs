using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class marcas_R 
 { 
  private static marcas_L obj = new marcas_L(); 
 
  public static List<marcas_E> Lista() 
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
 
  public static List<marcas_E> ListaPorCodigo(marcas_E marcas) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(marcas); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(marcas_E marcas) 
  { 
   try 
   { 
    return obj.Agregar(marcas); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(marcas_E marcas) 
  { 
   try 
   { 
    return obj.Editar(marcas); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(marcas_E marcas) 
  { 
   try 
   { 
    return obj.Eliminar(marcas); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista nuevo
        public static List<marcas_E> ListaNuevo()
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
        //lista marcas
        public static List<marcas_E> ListaMarcas()
        {
            try
            {
                return obj.ListaMarcas();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista editar marca
        public static List<marcas_E> ListaEditarMarca(marcas_E marcas)
        {
            try
            {
                return obj.ListaEditarMarca(marcas);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista combo activos
        public static List<marcas_E> ListaComboActivos()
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
