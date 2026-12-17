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
 public partial class USUARIO_MENU_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<USUARIO_MENU_E> Lista_USUARIO_MENU = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_USUARIO_MENU = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<USUARIO_MENU_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_USUARIO_MENU_lista"); 
    Lista_USUARIO_MENU = new List<USUARIO_MENU_E>(); 
    while (dr.Read()) 
    { 
     USUARIO_MENU_E USUARIO_MENU = new USUARIO_MENU_E(); 
     USUARIO_MENU.codmenu =(string) dr["codmenu"]; 
     USUARIO_MENU.codusuario =(string) dr["codusuario"]; 
     USUARIO_MENU.codlocal =(string) dr["codlocal"]; 
     USUARIO_MENU.estado =(string) dr["estado"]; 
     USUARIO_MENU.usuario =(string) dr["usuario"]; 
     USUARIO_MENU.fecreg =(DateTime) dr["fecreg"];
                    Lista_USUARIO_MENU.Add(USUARIO_MENU);
                }
    return Lista_USUARIO_MENU; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<USUARIO_MENU_E> ListaPorCodigo(USUARIO_MENU_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codlocal, parametros.codmenu, parametros.codusuario}; 
     dr = objDA.Ejecutar_Reader("usp_USUARIO_MENU_lista_por_codigo",Args1); 
     Lista_USUARIO_MENU = new List<USUARIO_MENU_E>();
     while (dr.Read()) 
     { 
      USUARIO_MENU_E USUARIO_MENU = new USUARIO_MENU_E(); 
      USUARIO_MENU.codmenu =(string) dr["codmenu"]; 
      USUARIO_MENU.codusuario =(string) dr["codusuario"]; 
      USUARIO_MENU.codlocal =(string) dr["codlocal"]; 
      USUARIO_MENU.estado =(string) dr["estado"]; 
      USUARIO_MENU.usuario =(string) dr["usuario"]; 
      USUARIO_MENU.fecreg =(DateTime) dr["fecreg"]; 
      Lista_USUARIO_MENU.Add(USUARIO_MENU); 
     } 
     return Lista_USUARIO_MENU; 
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
 
  public int Agregar(USUARIO_MENU_E USUARIO_MENU)
  {
    try  
   {  
    Args1 = new object[] {USUARIO_MENU.codmenu,USUARIO_MENU.codusuario,USUARIO_MENU.codlocal,USUARIO_MENU.estado,USUARIO_MENU.usuario,USUARIO_MENU.fecreg};
    return objDA.Ejecutar_Comando("usp_USUARIO_MENU_agregar", Args1);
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
 
  public int Editar(USUARIO_MENU_E USUARIO_MENU)
  {
    try  
   {  
    Args1 = new object[] {USUARIO_MENU.codmenu,USUARIO_MENU.codusuario,USUARIO_MENU.codlocal,USUARIO_MENU.estado,USUARIO_MENU.usuario,USUARIO_MENU.fecreg};
    return objDA.Ejecutar_Comando("usp_USUARIO_MENU_agregar", Args1);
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
 
  public int Eliminar(USUARIO_MENU_E USUARIO_MENU)
  {
    try  
   {  
    Args1 = new object[] { USUARIO_MENU.codlocal, USUARIO_MENU.codmenu, USUARIO_MENU.codusuario}; 
    return objDA.Ejecutar_Comando("usp_USUARIO_MENU_agregar", Args1);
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
 
