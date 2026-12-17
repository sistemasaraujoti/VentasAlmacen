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
 public partial class DocumentoCompraCabecera_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<DocumentoCompraCabecera_E> Lista_DocumentoCompraCabecera = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_DocumentoCompraCabecera = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<DocumentoCompraCabecera_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_DocumentoCompraCabecera_lista"); 
    Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>(); 
    while (dr.Read()) 
    { 
     DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E(); 
     DocumentoCompraCabecera.codocumento =(string) dr["codocumento"]; 
     DocumentoCompraCabecera.numero_serie =(string) dr["numero_serie"]; 
     DocumentoCompraCabecera.numero_documento =(string) dr["numero_documento"]; 
     DocumentoCompraCabecera.codproveedor =(string) dr["codproveedor"]; 
     DocumentoCompraCabecera.ruc =(string) dr["ruc"]; 
     DocumentoCompraCabecera.importe =(decimal) dr["importe"]; 
     DocumentoCompraCabecera.subtotal =(decimal) dr["subtotal"]; 
     DocumentoCompraCabecera.igv =(decimal) dr["igv"]; 
     DocumentoCompraCabecera.igv_porcentaje =(decimal) dr["igv_porcentaje"]; 
     DocumentoCompraCabecera.codtipopago =(string) dr["codtipopago"]; 
     DocumentoCompraCabecera.estado =(string) dr["estado"]; 
     DocumentoCompraCabecera.fec_emision =(DateTime) dr["fec_emision"]; 
     DocumentoCompraCabecera.fec_reg =(DateTime) dr["fec_reg"]; 
     DocumentoCompraCabecera.codlocal =(string) dr["codlocal"]; 
     DocumentoCompraCabecera.codusuario =(string) dr["codusuario"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
    return Lista_DocumentoCompraCabecera; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<DocumentoCompraCabecera_E> ListaPorCodigo(DocumentoCompraCabecera_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codocumento, parametros.numero_documento, parametros.numero_serie}; 
     dr = objDA.Ejecutar_Reader("usp_DocumentoCompraCabecera_lista_por_codigo",Args1); 
     Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
     while (dr.Read()) 
     { 
      DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E(); 
      DocumentoCompraCabecera.codocumento =(string) dr["codocumento"]; 
      DocumentoCompraCabecera.numero_serie =(string) dr["numero_serie"]; 
      DocumentoCompraCabecera.numero_documento =(string) dr["numero_documento"]; 
      DocumentoCompraCabecera.codproveedor =(string) dr["codproveedor"]; 
      DocumentoCompraCabecera.ruc =(string) dr["ruc"]; 
      DocumentoCompraCabecera.importe =(decimal) dr["importe"]; 
      DocumentoCompraCabecera.subtotal =(decimal) dr["subtotal"]; 
      DocumentoCompraCabecera.igv =(decimal) dr["igv"]; 
      DocumentoCompraCabecera.igv_porcentaje =(decimal) dr["igv_porcentaje"]; 
      DocumentoCompraCabecera.codtipopago =(string) dr["codtipopago"]; 
      DocumentoCompraCabecera.estado =(string) dr["estado"]; 
      DocumentoCompraCabecera.fec_emision =(DateTime) dr["fec_emision"]; 
      DocumentoCompraCabecera.fec_reg =(DateTime) dr["fec_reg"]; 
      DocumentoCompraCabecera.codlocal =(string) dr["codlocal"]; 
      DocumentoCompraCabecera.codusuario =(string) dr["codusuario"]; 
      Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera); 
     } 
     return Lista_DocumentoCompraCabecera; 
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
 
  public int Agregar(DocumentoCompraCabecera_E DocumentoCompraCabecera)
  {
    try  
   {  
    Args1 = new object[] {DocumentoCompraCabecera.codocumento,
        DocumentoCompraCabecera.numero_serie,
        DocumentoCompraCabecera.numero_documento,
        DocumentoCompraCabecera.codproveedor,
        DocumentoCompraCabecera.ruc,
        DocumentoCompraCabecera.importe,
        DocumentoCompraCabecera.subtotal,
        DocumentoCompraCabecera.igv,
        DocumentoCompraCabecera.igv_porcentaje,
        DocumentoCompraCabecera.codtipopago,
        DocumentoCompraCabecera.estado,
        DocumentoCompraCabecera.fec_emision,
        DocumentoCompraCabecera.HoraEmision,
        DocumentoCompraCabecera.fec_reg,
        DocumentoCompraCabecera.codlocal,
        DocumentoCompraCabecera.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoCompraCabecera_insertar", Args1);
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
 
  public int Editar(DocumentoCompraCabecera_E DocumentoCompraCabecera)
  {
    try  
   {  
    Args1 = new object[] {DocumentoCompraCabecera.codocumento,DocumentoCompraCabecera.numero_serie,DocumentoCompraCabecera.numero_documento,DocumentoCompraCabecera.codproveedor,DocumentoCompraCabecera.ruc,DocumentoCompraCabecera.importe,DocumentoCompraCabecera.subtotal,DocumentoCompraCabecera.igv,DocumentoCompraCabecera.igv_porcentaje,DocumentoCompraCabecera.codtipopago,DocumentoCompraCabecera.estado,DocumentoCompraCabecera.fec_emision,DocumentoCompraCabecera.fec_reg,DocumentoCompraCabecera.codlocal,DocumentoCompraCabecera.codusuario};
    return objDA.Ejecutar_Comando("usp_DocumentoCompraCabecera_agregar", Args1);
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
 
  public int Eliminar(DocumentoCompraCabecera_E DocumentoCompraCabecera)
  {
    try  
   {  
    Args1 = new object[] { DocumentoCompraCabecera.codlocal, DocumentoCompraCabecera.codocumento, DocumentoCompraCabecera.numero_documento, DocumentoCompraCabecera.numero_serie}; 
    return objDA.Ejecutar_Comando("usp_DocumentoCompraCabecera_agregar", Args1);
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
        //dashboard compras
        public List<DocumentoCompraCabecera_E> DashboardCompras(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.mes,};
                dr = objDA.Ejecutar_Reader("usp_compras_dashboard", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.mes = (int)dr["mes"];
                    DocumentoCompraCabecera.monto = (decimal)dr["monto"];
                    DocumentoCompraCabecera.porcentaje= (double)dr["porcentaje"];
                    
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //consultar compras por fechas
        public List<DocumentoCompraCabecera_E> ListaConsultaPorFechas(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.fechainicio,parametros.fechafin };
                dr = objDA.Ejecutar_Reader("usp_DocumentoCompraCabecera_consultar_por_fechas", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.sfec_emision = (string)dr["sfec_emision"];
                    DocumentoCompraCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoCompraCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoCompraCabecera.razonsocial = (string)dr["razonsocial"];
                    DocumentoCompraCabecera.ruc = (string)dr["ruc"];
                    DocumentoCompraCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoCompraCabecera.igv = (decimal)dr["igv"];                                                        
                    DocumentoCompraCabecera.estado = (string)dr["estado"];
                    DocumentoCompraCabecera.codocumento = (string)dr["codocumento"];
                   
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //lista compra cabecera
        public List<DocumentoCompraCabecera_E> ListaCompraCabecera(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codocumento, parametros.numero_serie, parametros.numero_documento, parametros.codlocal,parametros.ruc};
                dr = objDA.Ejecutar_Reader("usp_DocumentoCompraCabecera_seleccionar", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.cajero = (string)dr["cajero"];
                    DocumentoCompraCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    DocumentoCompraCabecera.codocumento = (string)dr["codocumento"];
                    DocumentoCompraCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoCompraCabecera.numero_serie = (string)dr["numero_serie"];
                    DocumentoCompraCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoCompraCabecera.ruc = (string)dr["ruc"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoCompraCabecera.igv = (decimal)dr["igv"];
                    DocumentoCompraCabecera.igv_porcentaje = (decimal)dr["igv_porcentaje"];
                    DocumentoCompraCabecera.codtipopago = (string)dr["codtipopago"];
                    DocumentoCompraCabecera.estado = (string)dr["estado"];
                    DocumentoCompraCabecera.xfec_emision = (string)dr["xfec_emision"];
                    DocumentoCompraCabecera.HoraEmision = (string)dr["HoraEmision"];
                    DocumentoCompraCabecera.fec_reg = (DateTime)dr["fec_reg"];
                    DocumentoCompraCabecera.codlocal = (string)dr["codlocal"];
                    DocumentoCompraCabecera.codusuario = (string)dr["codusuario"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //AÑO MES
        public List<DocumentoCompraCabecera_E> ListaConsultaPorAñoMes(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año, parametros.xmes };
                dr = objDA.Ejecutar_Reader("usp_DocumentoCompraCabecera_consultar_por_mes", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.sfec_emision = (string)dr["sfec_emision"];
                    DocumentoCompraCabecera.descripcionDocumento = (string)dr["descripcionDocumento"];
                    DocumentoCompraCabecera.numero_documento = (string)dr["numero_documento"];
                    DocumentoCompraCabecera.razonsocial = (string)dr["razonsocial"];
                    DocumentoCompraCabecera.ruc = (string)dr["ruc"];
                    DocumentoCompraCabecera.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.subtotal = (decimal)dr["subtotal"];
                    DocumentoCompraCabecera.igv = (decimal)dr["igv"];
                    DocumentoCompraCabecera.estado = (string)dr["estado"];
                    DocumentoCompraCabecera.codocumento = (string)dr["codocumento"];

                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //imprimir compras anual
        public List<DocumentoCompraCabecera_E> ListaComprasAnual(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.xaño, parametros.xaño2, parametros.cantidadAños};
                dr = objDA.Ejecutar_Reader("usp_Reporte_Anual_Compras", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.año = (string)dr["año"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.porcentaje = (double)dr["porcentaje"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //imprimir compras mensual
        public List<DocumentoCompraCabecera_E> ListaComprasMensual(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Mensual_Compras", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.año = (string)dr["año"];
                    DocumentoCompraCabecera.xmes = (string)dr["xmes"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.xtotal = (decimal)dr["xtotal"];
                    DocumentoCompraCabecera.porcentaje = (double)dr["porcentaje"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //imprimir grafico de linea
        public List<DocumentoCompraCabecera_E> ListaGraficoLineal(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Ingresos_Egresos_Graficos_Lineales", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.añocompra = (string)dr["añocompra"];                   
                    DocumentoCompraCabecera.xmes = (string)dr["xmes"];
                    DocumentoCompraCabecera.mescompra = (int)dr["mescompra"];
                    DocumentoCompraCabecera.importecompra = (decimal)dr["importecompra"];
                    DocumentoCompraCabecera.añoventa = (string)dr["añoventa"];
                    DocumentoCompraCabecera.mesventa = (int)dr["mesventa"];
                    DocumentoCompraCabecera.importeventa = (decimal)dr["importeventa"];                 
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Destructor();
            }
        }//imprimir grafico de linea minimo maximo
        public List<DocumentoCompraCabecera_E> ListaGraficoLinealMinMax(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año };
                dr = objDA.Ejecutar_Reader("usp_Reporte_min_max_lineal_por_mes", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.minimo = (decimal)dr["minimo"];
                    DocumentoCompraCabecera.maximo = (decimal)dr["maximo"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //reporte compras anual estadistica
        public List<DocumentoCompraCabecera_E> ListaComprasAnualGrafico(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.xaño, parametros.xaño2, parametros.cantidadAños };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Anual_Compras_Graficos", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.xaño = (int)dr["xaño"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.xtotal = (decimal)dr["xtotal"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //reporte compras anual estadistica
        public List<DocumentoCompraCabecera_E> ListaComprasVentasAnualGrafico(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.xaño, parametros.xaño2, parametros.cantidadAños };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Anual_Compras_Ventas_Graficos", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.xaño = (int)dr["xaño"];
                    DocumentoCompraCabecera.importeCompras = (decimal)dr["importeCompras"];
                    DocumentoCompraCabecera.importeVentas = (decimal)dr["importeVentas"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //lista reporte compras por proveedor
        public List<DocumentoCompraCabecera_E> ListaComprasPorProveedor(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.fechainicio, parametros.fechafin };
                dr = objDA.Ejecutar_Reader("usp_Reporte_Compras_Por_Proveedor", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.ruc = (string)dr["ruc"];
                    DocumentoCompraCabecera.razonsocial = (string)dr["razonsocial"];
                    DocumentoCompraCabecera.importe = (decimal)dr["importe"];
                    DocumentoCompraCabecera.xtotal = (decimal)dr["xtotal"];
                    DocumentoCompraCabecera.porcentaje = (double)dr["porcentaje"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
        //dashborad comprobantes compras y ventas
        public List<DocumentoCompraCabecera_E> ListaComprbantesComprasVentas(DocumentoCompraCabecera_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.año,parametros.mes };
                dr = objDA.Ejecutar_Reader("usp_DocumentoCompraVentaCabecera_Dashboard", Args1);
                Lista_DocumentoCompraCabecera = new List<DocumentoCompraCabecera_E>();
                while (dr.Read())
                {
                    DocumentoCompraCabecera_E DocumentoCompraCabecera = new DocumentoCompraCabecera_E();
                    DocumentoCompraCabecera.descripcion = (string)dr["descripcion"];
                    DocumentoCompraCabecera.totales = (int)dr["totales"];
                    Lista_DocumentoCompraCabecera.Add(DocumentoCompraCabecera);
                }
                return Lista_DocumentoCompraCabecera;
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
 
