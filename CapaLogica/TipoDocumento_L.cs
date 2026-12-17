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
 public partial class TipoDocumento_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<TipoDocumento_E> Lista_TipoDocumento = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_TipoDocumento = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<TipoDocumento_E> ListaTipoDocumento() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_TipoDocumento_lista"); 
    Lista_TipoDocumento = new List<TipoDocumento_E>(); 
    while (dr.Read()) 
    { 
     TipoDocumento_E TipoDocumento = new TipoDocumento_E(); 
     TipoDocumento.codocumento =(string) dr["codocumento"]; 
     TipoDocumento.descripcionDocumento =(string) dr["descripcionDocumento"]; 
     TipoDocumento.estado =(string) dr["estado"]; 
     TipoDocumento.igv =(decimal) dr["igv"]; 
     //TipoDocumento.codlocal =(string) dr["codlocal"]; 
     TipoDocumento.xfecreg =(string) dr["xfecreg"]; 
     TipoDocumento.xfecmod =(string) dr["xfecmod"]; 
     TipoDocumento.codusuario =(string) dr["codusuario"];
                    Lista_TipoDocumento.Add(TipoDocumento);
                }
    return Lista_TipoDocumento; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<TipoDocumento_E> ListaPorCodigo(TipoDocumento_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codocumento}; 
     dr = objDA.Ejecutar_Reader("usp_TipoDocumento_lista_por_codigo", Args1); 
     Lista_TipoDocumento = new List<TipoDocumento_E>();
     while (dr.Read()) 
     { 
      TipoDocumento_E TipoDocumento = new TipoDocumento_E(); 
      TipoDocumento.codocumento =(string) dr["codocumento"]; 
      TipoDocumento.descripcionDocumento =(string) dr["descripcionDocumento"];
                    TipoDocumento.codlocal = (string)dr["codlocal"];
                    TipoDocumento.estado =(string) dr["estado"]; 
      TipoDocumento.igv =(decimal) dr["igv"];
                    TipoDocumento.codusuario = (string)dr["codusuario"];
                    TipoDocumento.xfecreg =(string) dr["xfecreg"]; 
      TipoDocumento.xfecmod =(string) dr["xfecmod"]; 
      
      Lista_TipoDocumento.Add(TipoDocumento); 
     } 
     return Lista_TipoDocumento; 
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
 
  public int Agregar(TipoDocumento_E TipoDocumento)
  {
    try  
   {  
    Args1 = new object[] {TipoDocumento.codocumento,TipoDocumento.descripcionDocumento,TipoDocumento.estado,TipoDocumento.igv,TipoDocumento.codlocal,TipoDocumento.fechareg,TipoDocumento.fecmod,TipoDocumento.codusuario};
    return objDA.Ejecutar_Comando("usp_TipoDocumento_insertar", Args1);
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
 
  public int Editar(TipoDocumento_E TipoDocumento)
  {
    try  
   {  
    Args1 = new object[] {TipoDocumento.codocumento,TipoDocumento.descripcionDocumento,TipoDocumento.estado,TipoDocumento.igv,TipoDocumento.codlocal,TipoDocumento.fechareg,TipoDocumento.fecmod,TipoDocumento.codusuario};
    return objDA.Ejecutar_Comando("usp_TipoDocumento_agregar", Args1);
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
 
  public int Eliminar(TipoDocumento_E TipoDocumento)
  {
    try  
   {  
    Args1 = new object[] { TipoDocumento.codocumento}; 
    return objDA.Ejecutar_Comando("usp_TipoDocumento_agregar", Args1);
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
        //lista tipodocumento nuevo
        public List<TipoDocumento_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_TipoDocumento_codigo");
                Lista_TipoDocumento = new List<TipoDocumento_E>();
                while (dr.Read())
                {
                    TipoDocumento_E TipoDocumento = new TipoDocumento_E();
                    TipoDocumento.codocumento = (string)dr["codocumento"];
                  
                    Lista_TipoDocumento.Add(TipoDocumento);
                }
                return Lista_TipoDocumento;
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
        //listaeditar
        public List<TipoDocumento_E> ListaEditarTipoDocumentoEditar(TipoDocumento_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codocumento, parametros.descripcionDocumento, parametros.codlocal, parametros.estado, parametros.igv, parametros.codusuario, parametros.fecmod };
                 dr = objDA.Ejecutar_Reader("usp_TipoDocumento_editar", Args1);
                Lista_TipoDocumento = new List<TipoDocumento_E>();
                while (dr.Read())
                {
                    TipoDocumento_E TipoDocumento = new TipoDocumento_E();
                    TipoDocumento.codocumento= (string)dr["codocumento"];
                    TipoDocumento.descripcionDocumento = (string)dr["descripcionDocumento"];
                    TipoDocumento.codlocal= (string)dr["codlocal"];
                    TipoDocumento.estado = (string)dr["estado"];
                    TipoDocumento.igv = (decimal)dr["igv"];
                    TipoDocumento.codusuario = (string)dr["codusuario"];
                    TipoDocumento.xfecreg = (string)dr["xfecreg"];
                    TipoDocumento.xfecmod = (string)dr["xfecmod"];
                    Lista_TipoDocumento.Add(TipoDocumento);

                }
                return Lista_TipoDocumento;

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
        //combo
        public List<TipoDocumento_E> COMBO()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_tipoDocumento_combo");
                Lista_TipoDocumento = new List<TipoDocumento_E>();
                while (dr.Read())
                {
                    TipoDocumento_E TipoDocumento = new TipoDocumento_E();
                    TipoDocumento.codocumento = (string)dr["codocumento"];
                    TipoDocumento.descripcionDocumento = (string)dr["descripcionDocumento"];
                   
                    Lista_TipoDocumento.Add(TipoDocumento);
                }
                return Lista_TipoDocumento;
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
        //lista IGV
        public List<TipoDocumento_E> ListaTipoDocumentoIgv()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_TipoDocumento_igv");
                Lista_TipoDocumento = new List<TipoDocumento_E>();
                while (dr.Read())
                {
                    TipoDocumento_E TipoDocumento = new TipoDocumento_E();
                    TipoDocumento.codocumento = (string)dr["codocumento"];
                    TipoDocumento.descripcionDocumento = (string)dr["descripcionDocumento"];
                    TipoDocumento.estado = (string)dr["estado"];
                    TipoDocumento.igv = (decimal)dr["igv"];
                    TipoDocumento.codlocal = (string)dr["codlocal"];
                    TipoDocumento.fechareg = (DateTime)dr["fechareg"];
                    TipoDocumento.fecmod = (DateTime)dr["fecmod"];
                    TipoDocumento.codusuario = (string)dr["codusuario"];
                    Lista_TipoDocumento.Add(TipoDocumento);
                }
                return Lista_TipoDocumento;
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
 
