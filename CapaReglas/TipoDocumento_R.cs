using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class TipoDocumento_R 
 { 
  private static TipoDocumento_L obj = new TipoDocumento_L(); 
 
  public static List<TipoDocumento_E> ListaTipoDocumento() 
  { 
   try 
   { 
    return obj.ListaTipoDocumento(); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static List<TipoDocumento_E> ListaPorCodigo(TipoDocumento_E TipoDocumento) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(TipoDocumento); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(TipoDocumento_E TipoDocumento) 
  { 
   try 
   { 
    return obj.Agregar(TipoDocumento); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(TipoDocumento_E TipoDocumento) 
  { 
   try 
   { 
    return obj.Editar(TipoDocumento); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(TipoDocumento_E TipoDocumento) 
  { 
   try 
   { 
    return obj.Eliminar(TipoDocumento); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista nuevo
        public static List<TipoDocumento_E> ListaNuevo()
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
        //lista editar
        public static List<TipoDocumento_E> ListaEditarTipoDocumentoEditar(TipoDocumento_E TipoDocumento)
        {
            try
            {
                return obj.ListaEditarTipoDocumentoEditar(TipoDocumento);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //combo
        public static List<TipoDocumento_E> COMBO()
        {
            try
            {
                return obj.COMBO();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista tipodocumento igv
        public static List<TipoDocumento_E> ListaTipoDocumentoIgv()
        {
            try
            {
                return obj.ListaTipoDocumentoIgv();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
