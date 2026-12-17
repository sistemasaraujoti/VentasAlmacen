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
 public partial class perfil_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<perfil_E> Lista_perfil = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_perfil = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<perfil_E> ListaPefilCombo() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_perfil_combo"); 
    Lista_perfil = new List<perfil_E>(); 
    while (dr.Read()) 
    { 
     perfil_E perfil = new perfil_E(); 
     perfil.codperfil =(string) dr["codperfil"]; 
     perfil.descripcionperfil =(string) dr["descripcionperfil"]; 
  
                    Lista_perfil.Add(perfil);
                }
    return Lista_perfil; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
        public List<perfil_E> Lista()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_perfil_lista");
                Lista_perfil = new List<perfil_E>();
                while (dr.Read())
                {
                    perfil_E perfil = new perfil_E();
                    perfil.codperfil = (string)dr["codperfil"];
                    perfil.descripcionperfil = (string)dr["descripcionperfil"];
                    perfil.codusuario = (string)dr["codusuario"];
                    perfil.codlocal = (string)dr["codlocal"];
                    perfil.estado = (string)dr["estado"];
                    perfil.xfecreg = (string)dr["xfecreg"];
                    perfil.xfecmod = (string)dr["xfecmod"];
                    Lista_perfil.Add(perfil);
                }
                return Lista_perfil;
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

        public List<perfil_E> ListaPorCodigo(perfil_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codperfil}; 
     dr = objDA.Ejecutar_Reader("usp_perfil_lista_por_codigo", Args1); 
     Lista_perfil = new List<perfil_E>();
     while (dr.Read()) 
     { 
      perfil_E perfil = new perfil_E(); 
      perfil.codperfil =(string) dr["codperfil"]; 
      perfil.descripcionperfil =(string) dr["descripcionperfil"]; 
      perfil.codusuario =(string) dr["codusuario"]; 
      perfil.codlocal =(string) dr["codlocal"]; 
      perfil.estado =(string) dr["estado"]; 
      perfil.xfecreg =(string) dr["xfecreg"]; 
      perfil.xfecmod =(string) dr["xfecmod"]; 
      Lista_perfil.Add(perfil); 
     } 
     return Lista_perfil; 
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
 
  public int Agregar(perfil_E perfil)
  {
            try
            {
                Args1 = new object[] {perfil.descripcionperfil,
                            perfil.codlocal,
                            perfil.estado,
                            perfil.codusuario,
                            perfil.fecreg,
                            perfil.fecmod};
                return objDA.Ejecutar_Comando("usp_perfil_insertar", Args1);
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
 
  public int Editar(perfil_E perfil)
  {
    try  
   {  
    Args1 = new object[] {perfil.codperfil,perfil.descripcionperfil,perfil.codlocal,perfil.estado,perfil.codusuario,perfil.fecmod};
    return objDA.Ejecutar_Comando("usp_perfil_editar", Args1);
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
 
  public int Eliminar(perfil_E perfil)
  {
    try  
   {  
    Args1 = new object[] { perfil.codperfil}; 
    return objDA.Ejecutar_Comando("usp_perfil_agregar", Args1);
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
        //lista perfil nuevo codigo
        public List<perfil_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_perfil_codigo");
                Lista_perfil = new List<perfil_E>();
                while (dr.Read())
                {
                    perfil_E perfil = new perfil_E();
                    perfil.codperfil = (string)dr["codperfil"];
                    Lista_perfil.Add(perfil);
                }
                return Lista_perfil;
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
        //lista editar perfil
        public List<perfil_E> ListaEditarPerfil(perfil_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codperfil, parametros.descripcionperfil, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_perfil_editar", Args1);
                Lista_perfil = new List<perfil_E>();
                while (dr.Read())
                {
                    perfil_E perfil = new perfil_E();
                    perfil.codperfil = (string)dr["codperfil"];
                    perfil.descripcionperfil = (string)dr["descripcionperfil"];
                    perfil.codusuario = (string)dr["codusuario"];
                    perfil.codlocal = (string)dr["codlocal"];
                    perfil.estado = (string)dr["estado"];
                    perfil.xfecreg = (string)dr["xfecreg"];
                    perfil.xfecmod = (string)dr["xfecmod"];
                    Lista_perfil.Add(perfil);
                }
                return Lista_perfil;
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
 
