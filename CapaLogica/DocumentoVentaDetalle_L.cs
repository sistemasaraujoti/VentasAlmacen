using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using System.Data; 
using System.Drawing; 
using CapaDatos; 
using CapaEntidades; 
namespace CapaLogica 
 { 
 public partial class DocumentoVentaDetalle_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<DocumentoVentaDetalle_E> Lista_DocumentoVentaDetalle = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_DocumentoVentaDetalle = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<DocumentoVentaDetalle_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_DocumentoVentaDetalle_lista"); 
    Lista_DocumentoVentaDetalle = new List<DocumentoVentaDetalle_E>(); 
    while (dr.Read()) 
    { 
     DocumentoVentaDetalle_E DocumentoVentaDetalle = new DocumentoVentaDetalle_E(); 
     DocumentoVentaDetalle.codocumento =(string) dr["codocumento"]; 
     DocumentoVentaDetalle.numero_serie =(string) dr["numero_serie"]; 
     DocumentoVentaDetalle.numero_documento =(string) dr["numero_documento"]; 
     DocumentoVentaDetalle.indice =(string) dr["indice"]; 
     DocumentoVentaDetalle.codbarras =(string) dr["codbarras"]; 
     DocumentoVentaDetalle.codmarca =(string) dr["codmarca"]; 
     DocumentoVentaDetalle.codcategoria =(string) dr["codcategoria"]; 
     DocumentoVentaDetalle.codunidad =(string) dr["codunidad"]; 
     DocumentoVentaDetalle.codproducto =(string) dr["codproducto"]; 
     DocumentoVentaDetalle.cantidad =(int) dr["cantidad"]; 
     DocumentoVentaDetalle.precioventa =(decimal) dr["precioventa"]; 
     DocumentoVentaDetalle.fec_emision =(DateTime) dr["fec_emision"]; 
     DocumentoVentaDetalle.HoraEmision =(string) dr["HoraEmision"]; 
     DocumentoVentaDetalle.fec_reg =(DateTime) dr["fec_reg"]; 
     DocumentoVentaDetalle.codlocal =(string) dr["codlocal"]; 
     DocumentoVentaDetalle.codusuario =(string) dr["codusuario"];
                    Lista_DocumentoVentaDetalle.Add(DocumentoVentaDetalle);
                }
    return Lista_DocumentoVentaDetalle; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<DocumentoVentaDetalle_E> ListaPorCodigo(DocumentoVentaDetalle_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codocumento, parametros.indice, parametros.numero_documento, parametros.numero_serie}; 
     dr = objDA.Ejecutar_Reader("usp_DocumentoVentaDetalle_lista_por_codigo",Args1); 
     Lista_DocumentoVentaDetalle = new List<DocumentoVentaDetalle_E>();
     while (dr.Read()) 
     { 
      DocumentoVentaDetalle_E DocumentoVentaDetalle = new DocumentoVentaDetalle_E(); 
      DocumentoVentaDetalle.codocumento =(string) dr["codocumento"]; 
      DocumentoVentaDetalle.numero_serie =(string) dr["numero_serie"]; 
      DocumentoVentaDetalle.numero_documento =(string) dr["numero_documento"]; 
      DocumentoVentaDetalle.indice =(string) dr["indice"]; 
      DocumentoVentaDetalle.codbarras =(string) dr["codbarras"]; 
      DocumentoVentaDetalle.codmarca =(string) dr["codmarca"]; 
      DocumentoVentaDetalle.codcategoria =(string) dr["codcategoria"]; 
      DocumentoVentaDetalle.codunidad =(string) dr["codunidad"]; 
      DocumentoVentaDetalle.codproducto =(string) dr["codproducto"]; 
      DocumentoVentaDetalle.cantidad =(int) dr["cantidad"]; 
      DocumentoVentaDetalle.precioventa =(decimal) dr["precioventa"]; 
      DocumentoVentaDetalle.fec_emision =(DateTime) dr["fec_emision"]; 
      DocumentoVentaDetalle.HoraEmision =(string) dr["HoraEmision"]; 
      DocumentoVentaDetalle.fec_reg =(DateTime) dr["fec_reg"]; 
      DocumentoVentaDetalle.codlocal =(string) dr["codlocal"]; 
      DocumentoVentaDetalle.codusuario =(string) dr["codusuario"]; 
      Lista_DocumentoVentaDetalle.Add(DocumentoVentaDetalle); 
     } 
     return Lista_DocumentoVentaDetalle; 
   }
    catch (Exception ex)
   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public int Agregar(DocumentoVentaDetalle_E DocumentoVentaDetalle)
  {
    try  
   {  
    Args1 = new object[] {DocumentoVentaDetalle.codocumento,DocumentoVentaDetalle.numero_serie,DocumentoVentaDetalle.numero_documento,DocumentoVentaDetalle.indice,DocumentoVentaDetalle.codbarras,DocumentoVentaDetalle.codmarca,DocumentoVentaDetalle.codcategoria,DocumentoVentaDetalle.codunidad,DocumentoVentaDetalle.codproducto,DocumentoVentaDetalle.cantidad,DocumentoVentaDetalle.precioventa,DocumentoVentaDetalle.fec_emision,DocumentoVentaDetalle.HoraEmision,DocumentoVentaDetalle.fec_reg,DocumentoVentaDetalle.codlocal,DocumentoVentaDetalle.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoVentaDetalle_insertar", Args1);
   }  
   catch (Exception ex)
   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public int Editar(DocumentoVentaDetalle_E DocumentoVentaDetalle)
  {
    try  
   {  
    Args1 = new object[] {DocumentoVentaDetalle.codocumento,DocumentoVentaDetalle.numero_serie,DocumentoVentaDetalle.numero_documento,DocumentoVentaDetalle.indice,DocumentoVentaDetalle.codbarras,DocumentoVentaDetalle.codmarca,DocumentoVentaDetalle.codcategoria,DocumentoVentaDetalle.codunidad,DocumentoVentaDetalle.codproducto,DocumentoVentaDetalle.cantidad,DocumentoVentaDetalle.precioventa,DocumentoVentaDetalle.fec_emision,DocumentoVentaDetalle.HoraEmision,DocumentoVentaDetalle.fec_reg,DocumentoVentaDetalle.codlocal,DocumentoVentaDetalle.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoVentaDetalle_agregar", Args1);
   }  
   catch (Exception ex)
   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public int Eliminar(DocumentoVentaDetalle_E DocumentoVentaDetalle)
  {
    try  
   {  
    Args1 = new object[] { DocumentoVentaDetalle.codlocal, DocumentoVentaDetalle.codocumento, DocumentoVentaDetalle.indice, DocumentoVentaDetalle.numero_documento, DocumentoVentaDetalle.numero_serie}; 
    return objDA.Ejecutar_Comando("usp_DocumentoVentaDetalle_agregar", Args1);
   }  
   catch (Exception ex)
   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
        //seleccionar detalle
        public List<DocumentoVentaDetalle_E> ListaDocumentoDetalleVentaSeleccionar(DocumentoVentaDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codocumento, parametros.numero_serie, parametros.numero_documento, parametros.codlocal };
                dr = objDA.Ejecutar_Reader("usp_DocumentoVentaDetalle_seleccionar", Args1);
                Lista_DocumentoVentaDetalle = new List<DocumentoVentaDetalle_E>();
                while (dr.Read())
                {
                    DocumentoVentaDetalle_E DocumentoVentaDetalle = new DocumentoVentaDetalle_E();
                   
                    DocumentoVentaDetalle.codproducto = (string)dr["codproducto"];
                    DocumentoVentaDetalle.cantidad = (int)dr["cantidad"];
                    DocumentoVentaDetalle.producto = (string)dr["producto"];
                    DocumentoVentaDetalle.precioventa = (decimal)dr["precioventa"];
                    
                    Lista_DocumentoVentaDetalle.Add(DocumentoVentaDetalle);
                }
                return Lista_DocumentoVentaDetalle;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Destructor();
            }
        }
        //reporte de productos mas vendidos
        public List<DocumentoVentaDetalle_E> ListaReporteProductosMasVendidos(DocumentoVentaDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.fechainicio,parametros.fechafin };
                dr = objDA.Ejecutar_Reader("usp_Reporte_producto_mas_vendido", Args1);
                Lista_DocumentoVentaDetalle = new List<DocumentoVentaDetalle_E>();
                while (dr.Read())
                {
                    DocumentoVentaDetalle_E DocumentoVentaDetalle = new DocumentoVentaDetalle_E();
                   
                    DocumentoVentaDetalle.codproducto = (string)dr["codproducto"];
                    DocumentoVentaDetalle.descripcionproductos = (string)dr["descripcionproductos"];
                    DocumentoVentaDetalle.descripcionmarca = (string)dr["descripcionmarca"];
                    DocumentoVentaDetalle.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    DocumentoVentaDetalle.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
                    DocumentoVentaDetalle.cantidad = (int)dr["cantidad"];
                    Lista_DocumentoVentaDetalle.Add(DocumentoVentaDetalle);
                }
                return Lista_DocumentoVentaDetalle;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Destructor();
            }
        }
        //ingresos en linea
        public List<DocumentoVentaDetalle_E> ListaReporteIngresosEnLinea(DocumentoVentaDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.fechainicio};
                dr = objDA.Ejecutar_Reader("usp_Rpt_ingresos_En_Linea", Args1);
                Lista_DocumentoVentaDetalle = new List<DocumentoVentaDetalle_E>();
                while (dr.Read())
                {
                    DocumentoVentaDetalle_E DocumentoVentaDetalle = new DocumentoVentaDetalle_E();

                    DocumentoVentaDetalle.codproducto = (string)dr["codproducto"];
                    DocumentoVentaDetalle.descripcionproductos = (string)dr["descripcionproductos"];
                    DocumentoVentaDetalle.descripcionmarca = (string)dr["descripcionmarca"];
                    DocumentoVentaDetalle.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    DocumentoVentaDetalle.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
                    DocumentoVentaDetalle.precioventa = (decimal)dr["precioventa"];
                    Lista_DocumentoVentaDetalle.Add(DocumentoVentaDetalle);
                }
                return Lista_DocumentoVentaDetalle;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Destructor();
            }
        }
    }
 }
 
