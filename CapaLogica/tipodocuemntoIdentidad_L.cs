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
 public partial class tipodocuemntoIdentidad_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<tipodocuemntoIdentidad_E> Lista_tipodocuemntoIdentidad = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_tipodocuemntoIdentidad = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<tipodocuemntoIdentidad_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_tipodocuemntoIdentidad_lista"); 
    Lista_tipodocuemntoIdentidad = new List<tipodocuemntoIdentidad_E>(); 
    while (dr.Read()) 
    { 
     tipodocuemntoIdentidad_E tipodocuemntoIdentidad = new tipodocuemntoIdentidad_E(); 
     tipodocuemntoIdentidad.coddocumento =(string) dr["coddocumento"]; 
     tipodocuemntoIdentidad.DescripcionDocumento =(string) dr["DescripcionDocumento"]; 
     tipodocuemntoIdentidad.codusuario =(string) dr["codusuario"]; 
     tipodocuemntoIdentidad.codlocal =(string) dr["codlocal"]; 
     tipodocuemntoIdentidad.estado =(string) dr["estado"]; 
     tipodocuemntoIdentidad.fecreg =(DateTime) dr["fecreg"]; 
     tipodocuemntoIdentidad.fecmod =(DateTime) dr["fecmod"];
                    Lista_tipodocuemntoIdentidad.Add(tipodocuemntoIdentidad);
                }
    return Lista_tipodocuemntoIdentidad; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<tipodocuemntoIdentidad_E> ListaPorCodigo(tipodocuemntoIdentidad_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.coddocumento}; 
     dr = objDA.Ejecutar_Reader("usp_tipodocuemntoIdentidad_lista_por_codigo",Args1); 
     Lista_tipodocuemntoIdentidad = new List<tipodocuemntoIdentidad_E>();
     while (dr.Read()) 
     { 
      tipodocuemntoIdentidad_E tipodocuemntoIdentidad = new tipodocuemntoIdentidad_E(); 
      tipodocuemntoIdentidad.coddocumento =(string) dr["coddocumento"]; 
      tipodocuemntoIdentidad.DescripcionDocumento =(string) dr["DescripcionDocumento"]; 
      tipodocuemntoIdentidad.codusuario =(string) dr["codusuario"]; 
      tipodocuemntoIdentidad.codlocal =(string) dr["codlocal"]; 
      tipodocuemntoIdentidad.estado =(string) dr["estado"]; 
      tipodocuemntoIdentidad.fecreg =(DateTime) dr["fecreg"]; 
      tipodocuemntoIdentidad.fecmod =(DateTime) dr["fecmod"]; 
      Lista_tipodocuemntoIdentidad.Add(tipodocuemntoIdentidad); 
     } 
     return Lista_tipodocuemntoIdentidad; 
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
 
  public int Agregar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad)
  {
    try  
   {  
    Args1 = new object[] {tipodocuemntoIdentidad.coddocumento,tipodocuemntoIdentidad.DescripcionDocumento,tipodocuemntoIdentidad.codusuario,tipodocuemntoIdentidad.codlocal,tipodocuemntoIdentidad.estado,tipodocuemntoIdentidad.fecreg,tipodocuemntoIdentidad.fecmod};
    return objDA.Ejecutar_Comando("usp_tipodocuemntoIdentidad_agregar", Args1);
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
 
  public int Editar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad)
  {
    try  
   {  
    Args1 = new object[] {tipodocuemntoIdentidad.coddocumento,tipodocuemntoIdentidad.DescripcionDocumento,tipodocuemntoIdentidad.codusuario,tipodocuemntoIdentidad.codlocal,tipodocuemntoIdentidad.estado,tipodocuemntoIdentidad.fecreg,tipodocuemntoIdentidad.fecmod};
    return objDA.Ejecutar_Comando("usp_tipodocuemntoIdentidad_agregar", Args1);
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
 
  public int Eliminar(tipodocuemntoIdentidad_E tipodocuemntoIdentidad)
  {
    try  
   {  
    Args1 = new object[] { tipodocuemntoIdentidad.coddocumento}; 
    return objDA.Ejecutar_Comando("usp_tipodocuemntoIdentidad_agregar", Args1);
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
 
