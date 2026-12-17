using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class DocumentoCompraCabecera_R 
 { 
  private static DocumentoCompraCabecera_L obj = new DocumentoCompraCabecera_L(); 
 
  public static List<DocumentoCompraCabecera_E> Lista() 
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
 
  public static List<DocumentoCompraCabecera_E> ListaPorCodigo(DocumentoCompraCabecera_E DocumentoCompraCabecera) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(DocumentoCompraCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(DocumentoCompraCabecera_E DocumentoCompraCabecera) 
  { 
   try 
   { 
    return obj.Agregar(DocumentoCompraCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(DocumentoCompraCabecera_E DocumentoCompraCabecera) 
  { 
   try 
   { 
    return obj.Editar(DocumentoCompraCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(DocumentoCompraCabecera_E DocumentoCompraCabecera) 
  { 
   try 
   { 
    return obj.Eliminar(DocumentoCompraCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //dashboard compras
        public static List<DocumentoCompraCabecera_E> DashboardCompras(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.DashboardCompras(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //lista de compras por fechas
        public static List<DocumentoCompraCabecera_E> ListaConsultaPorFechas(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaConsultaPorFechas(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaCompraCabecera
        public static List<DocumentoCompraCabecera_E> ListaCompraCabecera(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaCompraCabecera(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaConsultaPorAñoMes
        public static List<DocumentoCompraCabecera_E> ListaConsultaPorAñoMes(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaConsultaPorAñoMes(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasAnual
        public static List<DocumentoCompraCabecera_E> ListaComprasAnual(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprasAnual(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasMensual
        public static List<DocumentoCompraCabecera_E> ListaComprasMensual(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprasMensual(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaGraficoLineal
        public static List<DocumentoCompraCabecera_E> ListaGraficoLineal(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaGraficoLineal(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaGraficoLinealMinMax
        public static List<DocumentoCompraCabecera_E> ListaGraficoLinealMinMax(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaGraficoLinealMinMax(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasAnualGrafico
        public static List<DocumentoCompraCabecera_E> ListaComprasAnualGrafico(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprasAnualGrafico(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasVentasAnualGrafico
        public static List<DocumentoCompraCabecera_E> ListaComprasVentasAnualGrafico(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprasVentasAnualGrafico(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasPorProveedor
        public static List<DocumentoCompraCabecera_E> ListaComprasPorProveedor(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprasPorProveedor(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprbantesComprasVentas
        public static List<DocumentoCompraCabecera_E> ListaComprbantesComprasVentas(DocumentoCompraCabecera_E DocumentoCompraCabecera)
        {
            try
            {
                return obj.ListaComprbantesComprasVentas(DocumentoCompraCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
} 
