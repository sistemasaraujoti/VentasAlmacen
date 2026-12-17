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
 public partial class usuario_perfil_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<usuario_perfil_E> Lista_usuario_perfil = null; 
  //string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_usuario_perfil = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<usuario_perfil_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_usuario_perfil_lista"); 
    Lista_usuario_perfil = new List<usuario_perfil_E>(); 
    while (dr.Read()) 
    { 
     usuario_perfil_E usuario_perfil = new usuario_perfil_E(); 
     usuario_perfil.codperfil =(string) dr["codperfil"]; 
     usuario_perfil.codmenu =(string) dr["codmenu"]; 
     usuario_perfil.estado =(string) dr["estado"]; 
     usuario_perfil.codusuario =(string) dr["codusuario"];
     Lista_usuario_perfil.Add(usuario_perfil);
     }
    return Lista_usuario_perfil; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<usuario_perfil_E> ListaPorCodigo(usuario_perfil_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codmenu, parametros.codperfil}; 
     dr = objDA.Ejecutar_Reader("usp_usuario_perfil_lista_por_codigo",Args1); 
     Lista_usuario_perfil = new List<usuario_perfil_E>();
     while (dr.Read()) 
     { 
      usuario_perfil_E usuario_perfil = new usuario_perfil_E(); 
      usuario_perfil.codperfil =(string) dr["codperfil"]; 
      usuario_perfil.codmenu =(string) dr["codmenu"]; 
      usuario_perfil.estado =(string) dr["estado"]; 
      usuario_perfil.codusuario =(string) dr["codusuario"]; 
      Lista_usuario_perfil.Add(usuario_perfil); 
     } 
     return Lista_usuario_perfil; 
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
 
  public int Agregar(usuario_perfil_E usuario_perfil)
  {
    try  
   {  
    Args1 = new object[] {usuario_perfil.codperfil,usuario_perfil.codmenu,usuario_perfil.estado,usuario_perfil.codusuario};
    return objDA.Ejecutar_Comando("usp_usuario_perfil_agregar", Args1);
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
 
  public int Editar(usuario_perfil_E usuario_perfil)
  {
    try  
   {  
    Args1 = new object[] {usuario_perfil.codperfil,usuario_perfil.codmenu,usuario_perfil.estado,usuario_perfil.codusuario};
    return objDA.Ejecutar_Comando("usp_usuario_perfil_agregar", Args1);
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
 
  public int Eliminar(usuario_perfil_E usuario_perfil)
  {
    try  
   {  
    Args1 = new object[] { usuario_perfil.codmenu, usuario_perfil.codperfil}; 
    return objDA.Ejecutar_Comando("usp_usuario_perfil_agregar", Args1);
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
 
