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
 public partial class usuarios_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<usuarios_E> Lista_usuarios = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_usuarios = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<usuarios_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_usuarios_lista"); 
    Lista_usuarios = new List<usuarios_E>(); 
    while (dr.Read()) 
    { 
     usuarios_E usuarios = new usuarios_E(); 
     usuarios.codusuario =(string) dr["codusuario"]; 
     usuarios.codperfil =(string) dr["codperfil"]; 
     usuarios.codlocal =(string) dr["codlocal"]; 
     //usuarios.coddocumento =(string) dr["coddocumento"]; 
     usuarios.apellidos =(string) dr["apellidos"]; 
     usuarios.nombres =(string) dr["nombres"]; 
     usuarios.genero =(string) dr["genero"]; 
     usuarios.estado =(string) dr["estado"]; 
     usuarios.clave =(string) dr["clave"]; 
     usuarios.fereg =(DateTime) dr["fereg"]; 
     usuarios.fecmod =(DateTime) dr["fecmod"];
                    Lista_usuarios.Add(usuarios);
                }
    return Lista_usuarios; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<usuarios_E> ListaPorCodigo(usuarios_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codusuario}; 
     dr = objDA.Ejecutar_Reader("usp_usuarios_lista_por_codigo",Args1); 
     Lista_usuarios = new List<usuarios_E>();
     while (dr.Read()) 
     { 
      usuarios_E usuarios = new usuarios_E(); 
      usuarios.codusuario =(string) dr["codusuario"]; 
      usuarios.codperfil =(string) dr["codperfil"]; 
      usuarios.codlocal =(string) dr["codlocal"]; 
     // usuarios.coddocumento =(string) dr["coddocumento"]; 
      usuarios.apellidos =(string) dr["apellidos"]; 
      usuarios.nombres =(string) dr["nombres"]; 
      usuarios.genero =(string) dr["genero"]; 
      usuarios.estado =(string) dr["estado"]; 
      usuarios.clave =(string) dr["clave"]; 
      usuarios.fereg =(DateTime) dr["fereg"]; 
      usuarios.fecmod =(DateTime) dr["fecmod"]; 
      Lista_usuarios.Add(usuarios); 
     } 
     return Lista_usuarios; 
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
 
  public int Agregar(usuarios_E usuarios)
  {
    try  
   {  
    Args1 = new object[] {usuarios.codusuario,usuarios.codperfil,usuarios.codlocal,usuarios.apellidos,usuarios.nombres,usuarios.genero,usuarios.estado,usuarios.clave,usuarios.fereg,usuarios.fecmod};
    return objDA.Ejecutar_Comando("usp_usuarios_insertar", Args1);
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
 
  public int Editar(usuarios_E usuarios)
  {
    try  
   {  
    Args1 = new object[] {usuarios.codusuario,usuarios.codperfil,usuarios.codlocal,usuarios.apellidos,usuarios.nombres,usuarios.genero,usuarios.estado,usuarios.clave,usuarios.fereg,usuarios.fecmod};
    return objDA.Ejecutar_Comando("usp_usuarios_editar", Args1);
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
 
  public int Eliminar(usuarios_E usuarios)
  {
    try  
   {  
    Args1 = new object[] { usuarios.codusuario}; 
    return objDA.Ejecutar_Comando("usp_usuarios_agregar", Args1);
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
        //login usuario
        public List<usuarios_E> ListaUsiarioLogin(usuarios_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codusuario,parametros.codperfil, parametros.codlocal,parametros.clave };
                dr = objDA.Ejecutar_Reader("usp_usuarios_login", Args1);
                Lista_usuarios = new List<usuarios_E>();
                while (dr.Read())
                {
                    usuarios_E usuarios = new usuarios_E();
                    usuarios.codusuario = (string)dr["codusuario"];
                    usuarios.codperfil = (string)dr["codperfil"];
                    usuarios.codlocal = (string)dr["codlocal"];
                    //usuarios.coddocumento = (string)dr["coddocumento"];
                    usuarios.apellidos = (string)dr["apellidos"];
                    usuarios.nombres = (string)dr["nombres"];
                    usuarios.genero = (string)dr["genero"];
                    usuarios.estado = (string)dr["estado"];
                    usuarios.clave = (string)dr["clave"];
                    usuarios.descripcionperfil = (string)dr["descripcionperfil"];
                    usuarios.fereg = (DateTime)dr["fereg"];
                    usuarios.fecmod = (DateTime)dr["fecmod"];
                    Lista_usuarios.Add(usuarios);
                }
                return Lista_usuarios;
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
        //lista usuario
        public List<usuarios_E> ListaUsuario()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_usuarios_lista");
                Lista_usuarios = new List<usuarios_E>();
                while (dr.Read())
                {
                    usuarios_E usuarios = new usuarios_E();
                    usuarios.codusuario = (string)dr["codusuario"];
                    usuarios.apellidos = (string)dr["apellidos"];
                    usuarios.nombres = (string)dr["nombres"];
                    usuarios.descripcionperfil = (string)dr["descripcionperfil"];
                    usuarios.estado = (string)dr["estado"];
                    usuarios.genero = (string)dr["genero"];
                    usuarios.clave = (string)dr["clave"];
                    //usuarios.coddocumento = (string)dr["coddocumento"];
                    usuarios.codperfil = (string)dr["codperfil"];
                    usuarios.xfecreg= (string)dr["xfecreg"];
                    usuarios.xfecmod = (string)dr["xfecmod"];
                    Lista_usuarios.Add(usuarios);
                }
                return Lista_usuarios;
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
 
