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
 public partial class tipopersona_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<tipopersona_E> Lista_tipopersona = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_tipopersona = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<tipopersona_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_tipopersona_lista"); 
    Lista_tipopersona = new List<tipopersona_E>(); 
    while (dr.Read()) 
    { 
     tipopersona_E tipopersona = new tipopersona_E(); 
     tipopersona.codpersona =(string) dr["codpersona"]; 
     tipopersona.descripcionpersona =(string) dr["descripcionpersona"]; 
     tipopersona.codlocal =(string) dr["codlocal"]; 
     tipopersona.codusuario =(string) dr["codusuario"]; 
     tipopersona.fecreg =(DateTime) dr["fecreg"]; 
     tipopersona.fecmod =(DateTime) dr["fecmod"];
                    Lista_tipopersona.Add(tipopersona);
                }
    return Lista_tipopersona; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<tipopersona_E> ListaPorCodigo(tipopersona_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codpersona}; 
     dr = objDA.Ejecutar_Reader("usp_tipopersona_lista_por_codigo",Args1); 
     Lista_tipopersona = new List<tipopersona_E>();
     while (dr.Read()) 
     { 
      tipopersona_E tipopersona = new tipopersona_E(); 
      tipopersona.codpersona =(string) dr["codpersona"]; 
      tipopersona.descripcionpersona =(string) dr["descripcionpersona"]; 
      tipopersona.codlocal =(string) dr["codlocal"]; 
      tipopersona.codusuario =(string) dr["codusuario"]; 
      tipopersona.fecreg =(DateTime) dr["fecreg"]; 
      tipopersona.fecmod =(DateTime) dr["fecmod"]; 
      Lista_tipopersona.Add(tipopersona); 
     } 
     return Lista_tipopersona; 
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
 
  public int Agregar(tipopersona_E tipopersona)
  {
    try  
   {  
    Args1 = new object[] {tipopersona.codpersona,tipopersona.descripcionpersona,tipopersona.codlocal,tipopersona.codusuario,tipopersona.fecreg,tipopersona.fecmod};
    return objDA.Ejecutar_Comando("usp_tipopersona_agregar", Args1);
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
 
  public int Editar(tipopersona_E tipopersona)
  {
    try  
   {  
    Args1 = new object[] {tipopersona.codpersona,tipopersona.descripcionpersona,tipopersona.codlocal,tipopersona.codusuario,tipopersona.fecreg,tipopersona.fecmod};
    return objDA.Ejecutar_Comando("usp_tipopersona_agregar", Args1);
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
 
  public int Eliminar(tipopersona_E tipopersona)
  {
    try  
   {  
    Args1 = new object[] { tipopersona.codpersona}; 
    return objDA.Ejecutar_Comando("usp_tipopersona_agregar", Args1);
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
        //lista combo tipo persona
        public List<tipopersona_E> ListaCombo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_tipopersona_combo");
                Lista_tipopersona = new List<tipopersona_E>();
                while (dr.Read())
                {
                    tipopersona_E tipopersona = new tipopersona_E();
                    tipopersona.codpersona = (string)dr["codpersona"];
                    tipopersona.descripcionpersona = (string)dr["descripcionpersona"];
                    
                    Lista_tipopersona.Add(tipopersona);
                }
                return Lista_tipopersona;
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
 
