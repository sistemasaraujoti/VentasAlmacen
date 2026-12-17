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
 public partial class SerieCorrelativo_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<SerieCorrelativo_E> Lista_SerieCorrelativo = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_SerieCorrelativo = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<SerieCorrelativo_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_SerieCorrelativo_lista"); 
    Lista_SerieCorrelativo = new List<SerieCorrelativo_E>(); 
    while (dr.Read()) 
    { 
     SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E(); 
     SerieCorrelativo.codocumento =(string) dr["codocumento"]; 
     SerieCorrelativo.numero_serie =(string) dr["numero_serie"]; 
     SerieCorrelativo.numero_documento =(string) dr["numero_documento"]; 
     SerieCorrelativo.codlocal =(string) dr["codlocal"]; 
     SerieCorrelativo.estado =(string) dr["estado"]; 
     SerieCorrelativo.codusuario =(string) dr["codusuario"]; 
     SerieCorrelativo.fecreg =(DateTime) dr["fecreg"]; 
     SerieCorrelativo.fecmod =(DateTime) dr["fecmod"];
                    Lista_SerieCorrelativo.Add(SerieCorrelativo);
                }
    return Lista_SerieCorrelativo; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<SerieCorrelativo_E> ListaPorCodigo(SerieCorrelativo_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codocumento, parametros.numero_documento, parametros.numero_serie}; 
     dr = objDA.Ejecutar_Reader("usp_SerieCorrelativo_por_codigo", Args1); 
     Lista_SerieCorrelativo = new List<SerieCorrelativo_E>();
     while (dr.Read()) 
     { 
      SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E(); 
      SerieCorrelativo.codocumento =(string) dr["codocumento"]; 
      SerieCorrelativo.numero_serie =(string) dr["numero_serie"]; 
      SerieCorrelativo.numero_documento =(string) dr["numero_documento"]; 
      SerieCorrelativo.codlocal =(string) dr["codlocal"]; 
      SerieCorrelativo.estado =(string) dr["estado"]; 
      SerieCorrelativo.codusuario =(string) dr["codusuario"]; 
      SerieCorrelativo.xfecreg =(string) dr["xfecreg"]; 
      SerieCorrelativo.xfecmod =(string) dr["xfecmod"]; 
      Lista_SerieCorrelativo.Add(SerieCorrelativo); 
     } 
     return Lista_SerieCorrelativo; 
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
 
  public int Agregar(SerieCorrelativo_E SerieCorrelativo)
  {
    try  
   {  
    Args1 = new object[] {SerieCorrelativo.codocumento,SerieCorrelativo.numero_serie,SerieCorrelativo.numero_documento,SerieCorrelativo.codlocal,SerieCorrelativo.estado,SerieCorrelativo.codusuario,SerieCorrelativo.fecreg,SerieCorrelativo.fecmod};
    return objDA.Ejecutar_Comando("usp_SerieCorrelativo_insertar", Args1);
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
 
  public int Editar(SerieCorrelativo_E SerieCorrelativo)
  {
    try  
   {  
    Args1 = new object[] {SerieCorrelativo.codocumento,
        SerieCorrelativo.numero_serie,
        SerieCorrelativo.numero_seriex,
        SerieCorrelativo.numero_documento,
        SerieCorrelativo.codlocal,
        SerieCorrelativo.estado,
        SerieCorrelativo.codusuario,
        SerieCorrelativo.fecreg,
        SerieCorrelativo.fecmod};
    return objDA.Ejecutar_Comando("usp_SerieCorrelativo_actualizar", Args1);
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
 
  public int Eliminar(SerieCorrelativo_E SerieCorrelativo)
  {
    try  
   {  
    Args1 = new object[] { SerieCorrelativo.codlocal, SerieCorrelativo.codocumento, SerieCorrelativo.numero_documento, SerieCorrelativo.numero_serie}; 
    return objDA.Ejecutar_Comando("usp_SerieCorrelativo_agregar", Args1);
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
        //lista serire correlativi
        public List<SerieCorrelativo_E> ListaSerieCorrelativo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_SerieCorrelativo_lista");
                Lista_SerieCorrelativo = new List<SerieCorrelativo_E>();
                while (dr.Read())
                {
                    SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E();
                    SerieCorrelativo.codocumento = (string)dr["codocumento"];
                    SerieCorrelativo.descripcionDocumento = (string)dr["descripcionDocumento"];
                    SerieCorrelativo.numero_serie = (string)dr["numero_serie"];
                    SerieCorrelativo.numero_documento = (string)dr["numero_documento"];
                    
                    SerieCorrelativo.estado = (string)dr["estado"];
                    SerieCorrelativo.codusuario = (string)dr["codusuario"];
                    SerieCorrelativo.codlocal = (string)dr["codlocal"];

                    SerieCorrelativo.xfecreg = (string)dr["xfecreg"];
                    SerieCorrelativo.xfecmod = (string)dr["xfecmod"];
                    
                    Lista_SerieCorrelativo.Add(SerieCorrelativo);
                }
                return Lista_SerieCorrelativo;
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

        //lista por serie
        public List<SerieCorrelativo_E> ListaPorserie(SerieCorrelativo_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codocumento,parametros.numero_serie ,parametros.codlocal};
                dr = objDA.Ejecutar_Reader("usp_SerieCorrelativo_por_Serie", Args1);
                Lista_SerieCorrelativo = new List<SerieCorrelativo_E>();
                while (dr.Read())
                {
                    SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E();
                    SerieCorrelativo.codocumento = (string)dr["codocumento"];
                    SerieCorrelativo.numero_serie = (string)dr["numero_serie"];
                    SerieCorrelativo.numero_documento = (string)dr["numero_documento"];
                    SerieCorrelativo.codlocal = (string)dr["codlocal"];
                    SerieCorrelativo.estado = (string)dr["estado"];
                    SerieCorrelativo.codusuario = (string)dr["codusuario"];
                    SerieCorrelativo.fecreg = (DateTime)dr["fecreg"];
                    SerieCorrelativo.fecmod = (DateTime)dr["fecmod"];
                    Lista_SerieCorrelativo.Add(SerieCorrelativo);
                }
                return Lista_SerieCorrelativo;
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
        //serie por tipo de documento
        public List<SerieCorrelativo_E> SeriePorDocumento(SerieCorrelativo_E parametros)
        {
            try
            {
                Args1 = new object[] {parametros.codocumento};
                dr = objDA.Ejecutar_Reader("usp_Serie_Por_Tipo_Documento", Args1);
                Lista_SerieCorrelativo = new List<SerieCorrelativo_E>();
                while (dr.Read())
                {
                    SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E();
                   
                    SerieCorrelativo.numero_serie = (string)dr["numero_serie"];
                   
                    Lista_SerieCorrelativo.Add(SerieCorrelativo);
                }
                return Lista_SerieCorrelativo;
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
        //seleecionar y genera serie correlativo de venta
        public List<SerieCorrelativo_E> GenereSerieCorrelativo(SerieCorrelativo_E parametros)
        {
            try
            {
                Args1 = new object[] {parametros.codocumento, parametros.numero_serie, parametros.codlocal};
                dr = objDA.Ejecutar_Reader("usp_selecciona_serieCorrelativo", Args1);
                Lista_SerieCorrelativo = new List<SerieCorrelativo_E>();
                while (dr.Read())
                {
                    SerieCorrelativo_E SerieCorrelativo = new SerieCorrelativo_E();
                    SerieCorrelativo.codocumento = (string)dr["codocumento"];
                    SerieCorrelativo.numero_serie = (string)dr["numero_serie"];
                    SerieCorrelativo.numero_documento = (string)dr["numero_documento"];
                    SerieCorrelativo.codlocal = (string)dr["codlocal"];
                    SerieCorrelativo.estado = (string)dr["estado"];
                    SerieCorrelativo.codusuario = (string)dr["codusuario"];
                    SerieCorrelativo.fecreg = (DateTime)dr["fecreg"];
                    SerieCorrelativo.fecmod = (DateTime)dr["fecmod"];
                    Lista_SerieCorrelativo.Add(SerieCorrelativo);
                }
                return Lista_SerieCorrelativo;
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
 
