using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using CapaEntidades; 
using CapaLogica; 
namespace CapaReglas 
{ 
 public partial class DocumentoVentaCabecera_R 
 { 
  private static DocumentoVentaCabecera_L obj = new DocumentoVentaCabecera_L(); 
 
  public static List<DocumentoVentaCabecera_E> Lista() 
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
 
  public static List<DocumentoVentaCabecera_E> ListaPorCodigo(DocumentoVentaCabecera_E DocumentoVentaCabecera) 
  { 
   try 
   { 
    return obj.ListaPorCodigo(DocumentoVentaCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Agregar(DocumentoVentaCabecera_E DocumentoVentaCabecera) 
  { 
   try 
   { 
    return obj.Agregar(DocumentoVentaCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Editar(DocumentoVentaCabecera_E DocumentoVentaCabecera) 
  { 
   try 
   { 
    return obj.Editar(DocumentoVentaCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  } 
 
  public static int Eliminar(DocumentoVentaCabecera_E DocumentoVentaCabecera) 
  { 
   try 
   { 
    return obj.Eliminar(DocumentoVentaCabecera); 
   } 
   catch (Exception ex) 
   { 
    throw ex; 
   } 
  }
        //seleccionar cabecwera
        public static List<DocumentoVentaCabecera_E> ListaDocumentoCabeceraVentaSeleccionar(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.ListaDocumentoCabeceraVentaSeleccionar(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //dashboard Ventas
        public static List<DocumentoVentaCabecera_E> DashboardVentas(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.DashboardVentas(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaConsultaPorFechas
        public static List<DocumentoVentaCabecera_E> ListaConsultaPorFechas(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.ListaConsultaPorFechas(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaConsultaPorAñoMes
        public static List<DocumentoVentaCabecera_E> ListaConsultaPorAñoMes(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.ListaConsultaPorAñoMes(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasAnual
        public static List<DocumentoVentaCabecera_E> ListaVentasAnual(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.ListaVentasAnual(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //ListaComprasMensual
        public static List<DocumentoVentaCabecera_E> ListaVentasMensual(DocumentoVentaCabecera_E DocumentoVentaCabecera)
        {
            try
            {
                return obj.ListaVentasMensual(DocumentoVentaCabecera);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
} 
