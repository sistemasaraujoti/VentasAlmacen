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
 public partial class MENU_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<MENU_E> Lista_MENU = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_MENU = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<MENU_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_MENU_lista"); 
    Lista_MENU = new List<MENU_E>(); 
    while (dr.Read()) 
    { 
     MENU_E MENU = new MENU_E(); 
     MENU.codmenu =(string) dr["codmenu"]; 
     MENU.nombremenu =(string) dr["nombremenu"]; 
     MENU.nivel =(string) dr["nivel"]; 
     MENU.url =(string) dr["url"]; 
     MENU.codusuario =(string) dr["codusuario"]; 
     MENU.codlocal =(string) dr["codlocal"]; 
     MENU.fecreg =(DateTime) dr["fecreg"]; 
     MENU.fecmod =(DateTime) dr["fecmod"];
                    Lista_MENU.Add(MENU);
                }
    return Lista_MENU; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<MENU_E> ListaPorCodigo(MENU_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codmenu}; 
     dr = objDA.Ejecutar_Reader("usp_MENU_lista_por_codigo",Args1); 
     Lista_MENU = new List<MENU_E>();
     while (dr.Read()) 
     { 
      MENU_E MENU = new MENU_E(); 
      MENU.codmenu =(string) dr["codmenu"]; 
      MENU.nombremenu =(string) dr["nombremenu"]; 
      MENU.nivel =(string) dr["nivel"]; 
      MENU.url =(string) dr["url"]; 
      MENU.codusuario =(string) dr["codusuario"]; 
      MENU.codlocal =(string) dr["codlocal"]; 
      MENU.fecreg =(DateTime) dr["fecreg"]; 
      MENU.fecmod =(DateTime) dr["fecmod"]; 
      Lista_MENU.Add(MENU); 
     } 
     return Lista_MENU; 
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
 
  public int Agregar(MENU_E MENU)
  {
    try  
   {  
    Args1 = new object[] {MENU.codmenu,MENU.nombremenu,MENU.nivel,MENU.url,MENU.codusuario,MENU.codlocal,MENU.fecreg,MENU.fecmod};
    return objDA.Ejecutar_Comando("usp_MENU_agregar", Args1);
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
 
  public int Editar(MENU_E MENU)
  {
    try  
   {  
    Args1 = new object[] {MENU.codperfil,MENU.codmenu,MENU.estado,MENU.codusuario,MENU.codlocal};
    return objDA.Ejecutar_Comando("usp_usuario_perfil_editar", Args1);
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
 
  public int Eliminar(MENU_E MENU)
  {
    try  
   {  
    Args1 = new object[] { MENU.codmenu}; 
    return objDA.Ejecutar_Comando("usp_MENU_agregar", Args1);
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
        //menu padre
        public List<MENU_E> ListaPadre(MENU_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codlocal };
                dr = objDA.Ejecutar_Reader("usp_menu_listaPadre_local", Args1);
                Lista_MENU = new List<MENU_E>();
                while (dr.Read())
                {
                    MENU_E MENU = new MENU_E();
                    MENU.codmenu = (string)dr["codmenu"];
                    MENU.nombremenu = (string)dr["nombremenu"];
                    MENU.nivel = (string)dr["nivel"];
                    MENU.url = (string)dr["url"];
                    //MENU.codusuario = (string)dr["codusuario"];
                    MENU.codlocal = (string)dr["codlocal"];
                    //MENU.fecreg = (DateTime)dr["fecreg"];
                    //MENU.fecmod = (DateTime)dr["fecmod"];
                    Lista_MENU.Add(MENU);
                }
                return Lista_MENU;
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

        //lsita hijo
        public List<MENU_E> ListaHijo(MENU_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codusuario, parametros.codlocal,parametros.codperfil };
                dr = objDA.Ejecutar_Reader("usp_menu_listahijo_local", Args1);
                Lista_MENU = new List<MENU_E>();
                while (dr.Read())
                {
                    MENU_E MENU = new MENU_E();
                    MENU.codmenu = (string)dr["codmenu"];
                    MENU.nombremenu = (string)dr["nombremenu"];
                    MENU.nivel = (string)dr["nivel"];
                    MENU.url = (string)dr["url"];
                    MENU.estado = (string)dr["estado"];
                    MENU.codusuario = (string)dr["codusuario"];


                    Lista_MENU.Add(MENU);
                }
                return Lista_MENU;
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
        //lista hijo permisos
        //lsita hijo
        public List<MENU_E> ListaHijoPermisos(MENU_E parametros)
        {
            try
            {
                Args1 = new object[] {parametros.codlocal };
                dr = objDA.Ejecutar_Reader("usp_menu_listaHijo_local_permisos", Args1);
                Lista_MENU = new List<MENU_E>();
                while (dr.Read())
                {
                    MENU_E MENU = new MENU_E();
                    MENU.codmenu = (string)dr["codmenu"];
                    MENU.nombremenu = (string)dr["nombremenu"];
                    MENU.nivel = (string)dr["nivel"];
                    MENU.url = (string)dr["url"];                   
                    MENU.codlocal = (string)dr["codlocal"];


                    Lista_MENU.Add(MENU);
                }
                return Lista_MENU;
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
        //lista activos
        public List<MENU_E> ListaHijoPermisosActivos(MENU_E parametros)
        {
            try
            {
                Args1 = new object[] {parametros.codperfil, parametros.codlocal };
                dr = objDA.Ejecutar_Reader("usp_usuario_perfil_activos", Args1);
                Lista_MENU = new List<MENU_E>();
                while (dr.Read())
                {
                    MENU_E MENU = new MENU_E();
                    MENU.codperfil = (string)dr["codperfil"];
                    MENU.codmenu = (string)dr["codmenu"];
                    MENU.estado = (string)dr["estado"];
                    MENU.codusuario = (string)dr["codusuario"];
                    MENU.codlocal = (string)dr["codlocal"];


                    Lista_MENU.Add(MENU);
                }
                return Lista_MENU;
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
 
