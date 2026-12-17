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
 public partial class empresa_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<empresa_E> Lista_empresa = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_empresa = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<empresa_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_empresa_cabecera"); 
    Lista_empresa = new List<empresa_E>(); 
    while (dr.Read()) 
    { 
     empresa_E empresa = new empresa_E(); 
     empresa.RazonSocial =(string) dr["RazonSocial"]; 
     empresa.ruc =(string) dr["ruc"]; 
     empresa.telefono =(string) dr["telefono"]; 
     empresa.celular =(string) dr["celular"]; 
     empresa.correo =(string) dr["correo"]; 
     empresa.direccion =(string) dr["direccion"];
                    Lista_empresa.Add(empresa);
                }
    return Lista_empresa; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<empresa_E> ListaPorCodigo(empresa_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.ruc}; 
     dr = objDA.Ejecutar_Reader("usp_empresa_lista_por_codigo",Args1); 
     Lista_empresa = new List<empresa_E>();
     while (dr.Read()) 
     { 
      empresa_E empresa = new empresa_E(); 
      empresa.RazonSocial =(string) dr["RazonSocial"]; 
      empresa.ruc =(string) dr["ruc"]; 
      empresa.telefono =(string) dr["telefono"]; 
      empresa.celular =(string) dr["celular"]; 
      empresa.correo =(string) dr["correo"]; 
      empresa.direccion =(string) dr["direccion"]; 
      Lista_empresa.Add(empresa); 
     } 
     return Lista_empresa; 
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
 
  public int Agregar(empresa_E empresa)
  {
    try  
   {  
    Args1 = new object[] {empresa.RazonSocial,empresa.ruc,empresa.telefono,empresa.celular,empresa.correo,empresa.direccion};
    return objDA.Ejecutar_Comando("usp_empresa_agregar", Args1);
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
 
  public int Editar(empresa_E empresa)
  {
    try  
   {  
    Args1 = new object[] {empresa.RazonSocial,empresa.ruc,empresa.telefono,empresa.celular,empresa.correo,empresa.direccion};
    return objDA.Ejecutar_Comando("usp_empresa_agregar", Args1);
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
 
  public int Eliminar(empresa_E empresa)
  {
    try  
   {  
    Args1 = new object[] { empresa.ruc}; 
    return objDA.Ejecutar_Comando("usp_empresa_agregar", Args1);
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
 
