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
 public partial class DocumentoCompraDetalle_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<DocumentoCompraDetalle_E> Lista_DocumentoCompraDetalle = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_DocumentoCompraDetalle = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<DocumentoCompraDetalle_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_DocumentoCompraDetalle_lista"); 
    Lista_DocumentoCompraDetalle = new List<DocumentoCompraDetalle_E>(); 
    while (dr.Read()) 
    { 
     DocumentoCompraDetalle_E DocumentoCompraDetalle = new DocumentoCompraDetalle_E(); 
     DocumentoCompraDetalle.codocumento =(string) dr["codocumento"]; 
     DocumentoCompraDetalle.numero_serie =(string) dr["numero_serie"]; 
     DocumentoCompraDetalle.numero_documento =(string) dr["numero_documento"]; 
     DocumentoCompraDetalle.codbarras =(string) dr["codbarras"]; 
     DocumentoCompraDetalle.codmarca =(string) dr["codmarca"]; 
     DocumentoCompraDetalle.codcategoria =(string) dr["codcategoria"]; 
     DocumentoCompraDetalle.codunidad =(string) dr["codunidad"]; 
     DocumentoCompraDetalle.codproducto =(string) dr["codproducto"]; 
     DocumentoCompraDetalle.cantindad =(int) dr["cantindad"]; 
     DocumentoCompraDetalle.preciocompra =(decimal) dr["preciocompra"]; 
     DocumentoCompraDetalle.fec_emision =(DateTime) dr["fec_emision"]; 
     DocumentoCompraDetalle.fec_reg =(DateTime) dr["fec_reg"]; 
     DocumentoCompraDetalle.codlocal =(string) dr["codlocal"]; 
     DocumentoCompraDetalle.codusuario =(string) dr["codusuario"];
                    Lista_DocumentoCompraDetalle.Add(DocumentoCompraDetalle);
                }
    return Lista_DocumentoCompraDetalle; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<DocumentoCompraDetalle_E> ListaPorCodigo(DocumentoCompraDetalle_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codocumento, parametros.numero_documento, parametros.numero_serie}; 
     dr = objDA.Ejecutar_Reader("usp_DocumentoCompraDetalle_lista_por_codigo",Args1); 
     Lista_DocumentoCompraDetalle = new List<DocumentoCompraDetalle_E>();
     while (dr.Read()) 
     { 
      DocumentoCompraDetalle_E DocumentoCompraDetalle = new DocumentoCompraDetalle_E(); 
      DocumentoCompraDetalle.codocumento =(string) dr["codocumento"]; 
      DocumentoCompraDetalle.numero_serie =(string) dr["numero_serie"]; 
      DocumentoCompraDetalle.numero_documento =(string) dr["numero_documento"]; 
      DocumentoCompraDetalle.codbarras =(string) dr["codbarras"]; 
      DocumentoCompraDetalle.codmarca =(string) dr["codmarca"]; 
      DocumentoCompraDetalle.codcategoria =(string) dr["codcategoria"]; 
      DocumentoCompraDetalle.codunidad =(string) dr["codunidad"]; 
      DocumentoCompraDetalle.codproducto =(string) dr["codproducto"]; 
      DocumentoCompraDetalle.cantindad =(int) dr["cantindad"]; 
      DocumentoCompraDetalle.preciocompra =(decimal) dr["preciocompra"]; 
      DocumentoCompraDetalle.fec_emision =(DateTime) dr["fec_emision"]; 
      DocumentoCompraDetalle.fec_reg =(DateTime) dr["fec_reg"]; 
      DocumentoCompraDetalle.codlocal =(string) dr["codlocal"]; 
      DocumentoCompraDetalle.codusuario =(string) dr["codusuario"]; 
      Lista_DocumentoCompraDetalle.Add(DocumentoCompraDetalle); 
     } 
     return Lista_DocumentoCompraDetalle; 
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
 
  public int Agregar(DocumentoCompraDetalle_E DocumentoCompraDetalle)
  {
    try  
   {  
    Args1 = new object[] {DocumentoCompraDetalle.codocumento,
                            DocumentoCompraDetalle.numero_serie,
                            DocumentoCompraDetalle.numero_documento,
                            DocumentoCompraDetalle.indice,
                            DocumentoCompraDetalle.codproveedor,
                            DocumentoCompraDetalle.codbarras,
                            DocumentoCompraDetalle.codmarca,
                            DocumentoCompraDetalle.codcategoria,
                            DocumentoCompraDetalle.codunidad,
                            DocumentoCompraDetalle.codproducto,
                            DocumentoCompraDetalle.cantindad,
                            DocumentoCompraDetalle.preciocompra,
                            DocumentoCompraDetalle.fec_emision,
                            DocumentoCompraDetalle.HoraEmision,
                            DocumentoCompraDetalle.fec_reg,
                            DocumentoCompraDetalle.codlocal,
                            DocumentoCompraDetalle.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoCompraDetalle_insertar", Args1);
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
 
  public int Editar(DocumentoCompraDetalle_E DocumentoCompraDetalle)
  {
    try  
   {  
    Args1 = new object[] {DocumentoCompraDetalle.codocumento,DocumentoCompraDetalle.numero_serie,DocumentoCompraDetalle.numero_documento,DocumentoCompraDetalle.codbarras,DocumentoCompraDetalle.codmarca,DocumentoCompraDetalle.codcategoria,DocumentoCompraDetalle.codunidad,DocumentoCompraDetalle.codproducto,DocumentoCompraDetalle.cantindad,DocumentoCompraDetalle.preciocompra,DocumentoCompraDetalle.fec_emision,DocumentoCompraDetalle.fec_reg,DocumentoCompraDetalle.codlocal,DocumentoCompraDetalle.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoCompraDetalle_agregar", Args1);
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
 
  public int Eliminar(DocumentoCompraDetalle_E DocumentoCompraDetalle)
  {
    try  
   {  
    Args1 = new object[] { DocumentoCompraDetalle.codlocal, DocumentoCompraDetalle.codocumento, DocumentoCompraDetalle.numero_documento, DocumentoCompraDetalle.numero_serie}; 
    return objDA.Ejecutar_Comando("usp_DocumentoCompraDetalle_agregar", Args1);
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
        //detalle compra 1
        public List<DocumentoCompraDetalle_E> ListaDetallePorCodigo(DocumentoCompraDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codocumento, parametros.numero_serie, parametros.numero_documento , parametros.codlocal,parametros.ruc};
                dr = objDA.Ejecutar_Reader("usp_DocumentoCompraDetalle_seleccionar", Args1);
                Lista_DocumentoCompraDetalle = new List<DocumentoCompraDetalle_E>();
                while (dr.Read())
                {
                    DocumentoCompraDetalle_E DocumentoCompraDetalle = new DocumentoCompraDetalle_E();
                    
                    DocumentoCompraDetalle.codproducto = (string)dr["codproducto"];
                    DocumentoCompraDetalle.cantindad = (int)dr["cantindad"];
                    DocumentoCompraDetalle.producto = (string)dr["producto"];
                    DocumentoCompraDetalle.descripcionmarca = (string)dr["descripcionmarca"];
                    DocumentoCompraDetalle.preciocompra = (decimal)dr["preciocompra"];
                    
                    Lista_DocumentoCompraDetalle.Add(DocumentoCompraDetalle);
                }
                return Lista_DocumentoCompraDetalle;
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
 
