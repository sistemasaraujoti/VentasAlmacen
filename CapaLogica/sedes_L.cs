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
 public partial class sedes_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<sedes_E> Lista_sedes = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_sedes = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<sedes_E> ListaSedesCombo() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_sedes_combo"); 
    Lista_sedes = new List<sedes_E>(); 
    while (dr.Read()) 
    { 
     sedes_E sedes = new sedes_E(); 
     sedes.codigo =(string) dr["codigo"]; 
     sedes.Sede =(string) dr["Sede"]; 

                    Lista_sedes.Add(sedes);
                }
    return Lista_sedes; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<sedes_E> ListaPorCodigo(sedes_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codigo}; 
     dr = objDA.Ejecutar_Reader("usp_sedes_lista_por_codigo",Args1); 
     Lista_sedes = new List<sedes_E>();
     while (dr.Read()) 
     { 
      sedes_E sedes = new sedes_E(); 
      sedes.codigo =(string) dr["codigo"]; 
      sedes.Sede =(string) dr["Sede"]; 
      sedes.Abreviado =(string) dr["Abreviado"]; 
      sedes.Estado =(string) dr["Estado"]; 
      Lista_sedes.Add(sedes); 
     } 
     return Lista_sedes; 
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
 
  public int Agregar(sedes_E sedes)
  {
    try  
   {  
    Args1 = new object[] {sedes.codigo,sedes.Sede,sedes.Abreviado,sedes.Estado};
    return objDA.Ejecutar_Comando("usp_sedes_agregar", Args1);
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
 
  public int Editar(sedes_E sedes)
  {
    try  
   {  
    Args1 = new object[] {sedes.codigo,sedes.Sede,sedes.Abreviado,sedes.Estado};
    return objDA.Ejecutar_Comando("usp_sedes_agregar", Args1);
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
 
  public int Eliminar(sedes_E sedes)
  {
    try  
   {  
    Args1 = new object[] { sedes.codigo}; 
    return objDA.Ejecutar_Comando("usp_sedes_agregar", Args1);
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
 
