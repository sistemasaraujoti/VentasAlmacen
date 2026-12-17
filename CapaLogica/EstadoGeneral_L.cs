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
 public partial class EstadoGeneral_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<EstadoGeneral_E> Lista_EstadoGeneral = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_EstadoGeneral = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<EstadoGeneral_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_EstadoGeneral_lista"); 
    Lista_EstadoGeneral = new List<EstadoGeneral_E>(); 
    while (dr.Read()) 
    { 
     EstadoGeneral_E EstadoGeneral = new EstadoGeneral_E(); 
     EstadoGeneral.codestado =(string) dr["codestado"]; 
     EstadoGeneral.nombrestado =(string) dr["nombrestado"]; 
     EstadoGeneral.codlocal =(string) dr["codlocal"]; 
     EstadoGeneral.codusuario =(string) dr["codusuario"]; 
     EstadoGeneral.fecreg =(DateTime) dr["fecreg"];
                    Lista_EstadoGeneral.Add(EstadoGeneral);
                }
    return Lista_EstadoGeneral; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<EstadoGeneral_E> ListaPorCodigo(EstadoGeneral_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codestado}; 
     dr = objDA.Ejecutar_Reader("usp_EstadoGeneral_lista_por_codigo",Args1); 
     Lista_EstadoGeneral = new List<EstadoGeneral_E>();
     while (dr.Read()) 
     { 
      EstadoGeneral_E EstadoGeneral = new EstadoGeneral_E(); 
      EstadoGeneral.codestado =(string) dr["codestado"]; 
      EstadoGeneral.nombrestado =(string) dr["nombrestado"]; 
      EstadoGeneral.codlocal =(string) dr["codlocal"]; 
      EstadoGeneral.codusuario =(string) dr["codusuario"]; 
      EstadoGeneral.fecreg =(DateTime) dr["fecreg"]; 
      Lista_EstadoGeneral.Add(EstadoGeneral); 
     } 
     return Lista_EstadoGeneral; 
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
 
  public int Agregar(EstadoGeneral_E EstadoGeneral)
  {
    try  
   {  
    Args1 = new object[] {EstadoGeneral.codestado,EstadoGeneral.nombrestado,EstadoGeneral.codlocal,EstadoGeneral.codusuario,EstadoGeneral.fecreg};
    return objDA.Ejecutar_Comando("usp_EstadoGeneral_agregar", Args1);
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
 
  public int Editar(EstadoGeneral_E EstadoGeneral)
  {
    try  
   {  
    Args1 = new object[] {EstadoGeneral.codestado,EstadoGeneral.nombrestado,EstadoGeneral.codlocal,EstadoGeneral.codusuario,EstadoGeneral.fecreg};
    return objDA.Ejecutar_Comando("usp_EstadoGeneral_agregar", Args1);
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
 
  public int Eliminar(EstadoGeneral_E EstadoGeneral)
  {
    try  
   {  
    Args1 = new object[] { EstadoGeneral.codestado}; 
    return objDA.Ejecutar_Comando("usp_EstadoGeneral_agregar", Args1);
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
        //lista estado combo
        public List<EstadoGeneral_E> ListaComboEstado()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_EstadoGeneral_combo");
                Lista_EstadoGeneral = new List<EstadoGeneral_E>();
                while (dr.Read())
                {
                    EstadoGeneral_E EstadoGeneral = new EstadoGeneral_E();
                    EstadoGeneral.codestado = (string)dr["codestado"];
                    EstadoGeneral.nombrestado = (string)dr["nombrestado"];
             
                    Lista_EstadoGeneral.Add(EstadoGeneral);
                }
                return Lista_EstadoGeneral;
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
 
