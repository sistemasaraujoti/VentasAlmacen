using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class SerieCorrelativo_R 
 { 
  private static SerieCorrelativo_L obj = new SerieCorrelativo_L(); 
 
  public static List<SerieCorrelativo_E> Lista() 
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
 
  public static List<SerieCorrelativo_E> ListaPorCodigo(SerieCorrelativo_E SerieCorrelativo) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(SerieCorrelativo); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(SerieCorrelativo_E SerieCorrelativo) 
  { 
   try 
   { 
    return obj.Agregar(SerieCorrelativo); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(SerieCorrelativo_E SerieCorrelativo) 
  { 
   try 
   { 
    return obj.Editar(SerieCorrelativo); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(SerieCorrelativo_E SerieCorrelativo) 
  { 
   try 
   { 
    return obj.Eliminar(SerieCorrelativo); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //lista serie correlativo
        public static List<SerieCorrelativo_E> ListaSerieCorrelativo()
        {
            try
            {
                return obj.ListaSerieCorrelativo();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista por serie
        public static List<SerieCorrelativo_E> ListaPorserie(SerieCorrelativo_E SerieCorrelativo)
        {
            try
            {
                return obj.ListaPorserie(SerieCorrelativo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //serie por documento
        public static List<SerieCorrelativo_E> SeriePorDocumento(SerieCorrelativo_E SerieCorrelativo)
        {
            try
            {
                return obj.SeriePorDocumento(SerieCorrelativo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //genera serie correlativo
        public static List<SerieCorrelativo_E> GenereSerieCorrelativo(SerieCorrelativo_E SerieCorrelativo)
        {
            try
            {
                return obj.GenereSerieCorrelativo(SerieCorrelativo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    } 
} 
