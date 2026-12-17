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
 public partial class DocumentoVentaCabecera_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<DocumentoVentaCabecera_E> Lista_DocumentoVentaCabecera = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_DocumentoVentaCabecera = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<DocumentoVentaCabecera_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_DocumentoVentaCabecera_lista"); 
    Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>(); 
    while (dr.Read()) 
    { 
     DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E(); 
     DocumentoVentaCabecera.codocumento =(string) dr["codocumento"]; 
     DocumentoVentaCabecera.numero_serie =(string) dr["numero_serie"]; 
     DocumentoVentaCabecera.numero_documento =(string) dr["numero_documento"]; 
     DocumentoVentaCabecera.codcliente =(string) dr["codcliente"]; 
     DocumentoVentaCabecera.ruc =(string) dr["ruc"]; 
     DocumentoVentaCabecera.importe =(decimal) dr["importe"]; 
     DocumentoVentaCabecera.subtotal =(decimal) dr["subtotal"]; 
     DocumentoVentaCabecera.igv =(decimal) dr["igv"]; 
     DocumentoVentaCabecera.igv_porcentaje =(decimal) dr["igv_porcentaje"]; 
     DocumentoVentaCabecera.codtipopago =(string) dr["codtipopago"]; 
     DocumentoVentaCabecera.estado =(string) dr["estado"]; 
     DocumentoVentaCabecera.fec_emision =(DateTime) dr["fec_emision"]; 
     DocumentoVentaCabecera.HoraEmision =(string) dr["HoraEmision"]; 
     DocumentoVentaCabecera.fec_reg =(DateTime) dr["fec_reg"]; 
     DocumentoVentaCabecera.codlocal =(string) dr["codlocal"]; 
     DocumentoVentaCabecera.codusuario =(string) dr["codusuario"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
    return Lista_DocumentoVentaCabecera; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<DocumentoVentaCabecera_E> ListaPorCodigo(DocumentoVentaCabecera_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codocumento, parametros.numero_documento, parametros.numero_serie}; 
     dr = objDA.Ejecutar_Reader("usp_DocumentoVentaCabecera_lista_por_codigo",Args1); 
     Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
     while (dr.Read()) 
     { 
      DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E(); 
      DocumentoVentaCabecera.codocumento =(string) dr["codocumento"]; 
      DocumentoVentaCabecera.numero_serie =(string) dr["numero_serie"]; 
      DocumentoVentaCabecera.numero_documento =(string) dr["numero_documento"]; 
      DocumentoVentaCabecera.codcliente =(string) dr["codcliente"]; 
      DocumentoVentaCabecera.ruc =(string) dr["ruc"]; 
      DocumentoVentaCabecera.importe =(decimal) dr["importe"]; 
      DocumentoVentaCabecera.subtotal =(decimal) dr["subtotal"]; 
      DocumentoVentaCabecera.igv =(decimal) dr["igv"]; 
      DocumentoVentaCabecera.igv_porcentaje =(decimal) dr["igv_porcentaje"]; 
      DocumentoVentaCabecera.codtipopago =(string) dr["codtipopago"]; 
      DocumentoVentaCabecera.estado =(string) dr["estado"]; 
      DocumentoVentaCabecera.fec_emision =(DateTime) dr["fec_emision"]; 
      DocumentoVentaCabecera.HoraEmision =(string) dr["HoraEmision"]; 
      DocumentoVentaCabecera.fec_reg =(DateTime) dr["fec_reg"]; 
      DocumentoVentaCabecera.codlocal =(string) dr["codlocal"]; 
      DocumentoVentaCabecera.codusuario =(string) dr["codusuario"]; 
      Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera); 
     } 
     return Lista_DocumentoVentaCabecera; 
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
 
  public int Agregar(DocumentoVentaCabecera_E DocumentoVentaCabecera)
  {
    try  
   {  
    Args1 = new object[] {DocumentoVentaCabecera.codocumento,DocumentoVentaCabecera.numero_serie,DocumentoVentaCabecera.numero_documento,DocumentoVentaCabecera.codcliente,DocumentoVentaCabecera.ruc,DocumentoVentaCabecera.importe,DocumentoVentaCabecera.subtotal,DocumentoVentaCabecera.igv,DocumentoVentaCabecera.igv_porcentaje,DocumentoVentaCabecera.codtipopago,DocumentoVentaCabecera.estado,DocumentoVentaCabecera.fec_emision,DocumentoVentaCabecera.HoraEmision,DocumentoVentaCabecera.fec_reg,DocumentoVentaCabecera.codlocal,DocumentoVentaCabecera.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoVentaCabecera_insertar", Args1);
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
 
  public int Editar(DocumentoVentaCabecera_E DocumentoVentaCabecera)
  {
    try  
   {  
    Args1 = new object[] {DocumentoVentaCabecera.codocumento,DocumentoVentaCabecera.numero_serie,DocumentoVentaCabecera.numero_documento,DocumentoVentaCabecera.codcliente,DocumentoVentaCabecera.ruc,DocumentoVentaCabecera.importe,DocumentoVentaCabecera.subtotal,DocumentoVentaCabecera.igv,DocumentoVentaCabecera.igv_porcentaje,DocumentoVentaCabecera.codtipopago,DocumentoVentaCabecera.estado,DocumentoVentaCabecera.fec_emision,DocumentoVentaCabecera.HoraEmision,DocumentoVentaCabecera.fec_reg,DocumentoVentaCabecera.codlocal,DocumentoVentaCabecera.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoVentaCabecera_agregar", Args1);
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
 
  public int Eliminar(DocumentoVentaCabecera_E DocumentoVentaCabecera)
  {
    try  
   {  
    Args1 = new object[] { DocumentoVentaCabecera.codlocal, DocumentoVentaCabecera.codocumento, DocumentoVentaCabecera.numero_documento, DocumentoVentaCabecera.numero_serie}; 
    return objDA.Ejecutar_Comando("usp_DocumentoVentaCabecera_agregar", Args1);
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
        //seleccionar cabecera
        public List<DocumentoVentaCabecera_E> ListaDocumentoCabeceraVentaSeleccionar(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] {parametros.codocumento, parametros.numero_serie, parametros.numero_documento,parametros.codlocal };
                dr = objDA.Ejecutar_Reader("usp_DocumentoVentaCabecera_seleccionar", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.cajero= (string)dr["cajero"];
                    DocumentoVentaCabecera.cliente = (string)dr["cliente"];
                    DocumentoVentaCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];

                    DocumentoVentaCabecera.codocumento = (string)dr["codocumento"];
                    DocumentoVentaCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoVentaCabecera.numero_serie = (string)dr["numero_serie"];
                    DocumentoVentaCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoVentaCabecera.codcliente = (string)dr["codcliente"];
                    DocumentoVentaCabecera.ruc = (string)dr["ruc"];
                    DocumentoVentaCabecera.importe = (decimal)dr["importe"];
                    DocumentoVentaCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoVentaCabecera.igv = (decimal)dr["igv"];
                    DocumentoVentaCabecera.igv_porcentaje = (decimal)dr["igv_porcentaje"];
                    DocumentoVentaCabecera.codtipopago = (string)dr["codtipopago"];
                    DocumentoVentaCabecera.estado = (string)dr["estado"];
                    DocumentoVentaCabecera.xfec_emision = (string)dr["xfec_emision"];
                    DocumentoVentaCabecera.HoraEmision = (string)dr["HoraEmision"];
                    DocumentoVentaCabecera.fec_reg = (DateTime)dr["fec_reg"];
                    DocumentoVentaCabecera.codlocal = (string)dr["codlocal"];
                    DocumentoVentaCabecera.codusuario = (string)dr["codusuario"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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

        //dashboard Ventas
        public List<DocumentoVentaCabecera_E> DashboardVentas(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.mes, };
                dr = objDA.Ejecutar_Reader("usp_ventas_dashboard", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.mes = (int)dr["mes"];
                    DocumentoVentaCabecera.monto = (decimal)dr["monto"];
                    DocumentoVentaCabecera.porcentaje = (double)dr["porcentaje"];

                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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
        //consulta por fecha
        public List<DocumentoVentaCabecera_E> ListaConsultaPorFechas(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.fechainicio, parametros.fechafin };
                dr = objDA.Ejecutar_Reader("usp_DocumentoVentaCabecera_consultar_por_fechas", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.sfec_emision = (string)dr["sfec_emision"];
                    DocumentoVentaCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoVentaCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoVentaCabecera.razonsocial = (string)dr["razonsocial"];
                    DocumentoVentaCabecera.usuario = (string)dr["usuario"];
                    DocumentoVentaCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    DocumentoVentaCabecera.importe = (decimal)dr["importe"];
                    DocumentoVentaCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoVentaCabecera.igv = (decimal)dr["igv"];
                    DocumentoVentaCabecera.estado = (string)dr["estado"];
                    DocumentoVentaCabecera.codocumento = (string)dr["codocumento"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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
        //ListaConsultaPorAñoMes
        public List<DocumentoVentaCabecera_E> ListaConsultaPorAñoMes(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año, parametros.xmes};
                dr = objDA.Ejecutar_Reader("usp_DocumentoVentaCabecera_consultar_por_mes", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.sfec_emision = (string)dr["sfec_emision"];
                    DocumentoVentaCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoVentaCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoVentaCabecera.razonsocial = (string)dr["razonsocial"];
                    DocumentoVentaCabecera.usuario = (string)dr["usuario"];
                    DocumentoVentaCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    DocumentoVentaCabecera.importe = (decimal)dr["importe"];
                    DocumentoVentaCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoVentaCabecera.igv = (decimal)dr["igv"];
                    DocumentoVentaCabecera.estado = (string)dr["estado"];
                    DocumentoVentaCabecera.codocumento = (string)dr["codocumento"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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
        //imprimir ventas anual
        public List<DocumentoVentaCabecera_E> ListaVentasAnual(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.xaño, parametros.xaño2, parametros.cantidadAños };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Anual_Ventas", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.año = (string)dr["año"];
                    DocumentoVentaCabecera.importe = (decimal)dr["importe"];
                    DocumentoVentaCabecera.porcentaje = (double)dr["porcentaje"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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

        //imprimir ventas mensual
        public List<DocumentoVentaCabecera_E> ListaVentasMensual(DocumentoVentaCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Mensual_Ventas", Args1);
                Lista_DocumentoVentaCabecera = new List<DocumentoVentaCabecera_E>();
                while (dr.Read())
                {
                    DocumentoVentaCabecera_E DocumentoVentaCabecera = new DocumentoVentaCabecera_E();
                    DocumentoVentaCabecera.año = (string)dr["año"];
                    DocumentoVentaCabecera.xmes = (string)dr["xmes"];
                    DocumentoVentaCabecera.importe = (decimal)dr["importe"];
                    DocumentoVentaCabecera.xtotal = (decimal)dr["xtotal"];
                    DocumentoVentaCabecera.porcentaje = (double)dr["porcentaje"];
                    Lista_DocumentoVentaCabecera.Add(DocumentoVentaCabecera);
                }
                return Lista_DocumentoVentaCabecera;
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
 
