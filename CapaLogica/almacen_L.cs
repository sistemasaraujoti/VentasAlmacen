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
 public partial class almacen_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<almacen_E> Lista_almacen = null; 
 // string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_almacen = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<almacen_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_almacen_lista"); 
    Lista_almacen = new List<almacen_E>(); 
    while (dr.Read()) 
    { 
     almacen_E almacen = new almacen_E(); 
     almacen.codalmacen =(string) dr["codalmacen"]; 
     almacen.descripcion =(string) dr["descripcion"]; 
     almacen.codlocal =(string) dr["codlocal"]; 
     almacen.estado =(string) dr["estado"]; 
     almacen.codusuario =(string) dr["codusuario"]; 
     almacen.fecreg =(DateTime) dr["fecreg"]; 
     almacen.fecmod =(DateTime) dr["fecmod"];
                    Lista_almacen.Add(almacen);
                }
    return Lista_almacen; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<almacen_E> ListaPorCodigo(almacen_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codalmacen}; 
     dr = objDA.Ejecutar_Reader("usp_almacen_lista_por_codigo", Args1); 
     Lista_almacen = new List<almacen_E>();
     while (dr.Read()) 
     { 
      almacen_E almacen = new almacen_E(); 
      almacen.codalmacen =(string) dr["codalmacen"]; 
      almacen.descripcion =(string) dr["descripcion"]; 
      almacen.codlocal =(string) dr["codlocal"]; 
      almacen.estado =(string) dr["estado"]; 
      almacen.codusuario =(string) dr["codusuario"]; 
      almacen.xfecreg =(string) dr["xfecreg"]; 
      almacen.xfecmod =(string) dr["xfecmod"]; 
      Lista_almacen.Add(almacen); 
     } 
     return Lista_almacen; 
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
 
  public int Agregar(almacen_E almacen)
  {
    try  
   {  
    Args1 = new object[] {almacen.descripcion,almacen.codlocal,almacen.estado,almacen.codusuario,almacen.fecreg,almacen.fecmod};
    return objDA.Ejecutar_Comando("usp_almacen_insertar", Args1);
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
 
  public int Editar(almacen_E almacen)
  {
    try  
   {  
    Args1 = new object[] {almacen.codalmacen,almacen.descripcion,almacen.codlocal,almacen.estado,almacen.codusuario,almacen.fecreg,almacen.fecmod};
    return objDA.Ejecutar_Comando("usp_almacen_agregar", Args1);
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
 
  public int Eliminar(almacen_E almacen)
  {
    try  
   {  
    Args1 = new object[] { almacen.codalmacen}; 
    return objDA.Ejecutar_Comando("usp_almacen_agregar", Args1);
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

        //lista almacen nuevo codigo
        public List<almacen_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_almacen_codigo");
                Lista_almacen = new List<almacen_E>();
                while (dr.Read())
                {
                    almacen_E almacen = new almacen_E();
                    almacen.codalmacen = (string)dr["codalmacen"];
                    Lista_almacen.Add(almacen);
                }
                return Lista_almacen;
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
        //lista almacen
        public List<almacen_E> ListaAlmacen()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_almacen_lista");
                Lista_almacen = new List<almacen_E>();
                while (dr.Read())
                {
                    almacen_E almacen = new almacen_E();
                    almacen.codalmacen = (string)dr["codalmacen"];
                    almacen.descripcion = (string)dr["descripcion"];
                    //categorias.codlocal = (string)dr["codlocal"];
                    almacen.estado = (string)dr["estado"];
                    almacen.xfecreg = (string)dr["xfecreg"];
                    almacen.xfecmod = (string)dr["xfecmod"];
                    almacen.codusuario = (string)dr["codusuario"];
                    Lista_almacen.Add(almacen);
                }
                return Lista_almacen;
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
        //lista editar
        public List<almacen_E> ListaEditarAlmacen(almacen_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codalmacen, parametros.descripcion, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_almacen_Editar", Args1);
                Lista_almacen = new List<almacen_E>();
                while (dr.Read())
                {
                    almacen_E almacen = new almacen_E();
                    almacen.codalmacen = (string)dr["codalmacen"];
                    almacen.descripcion = (string)dr["descripcion"];
                    almacen.codlocal = (string)dr["codlocal"];
                    almacen.estado = (string)dr["estado"];
                    almacen.codusuario = (string)dr["codusuario"];
                    almacen.xfecreg = (string)dr["xfecreg"];
                    almacen.xfecmod = (string)dr["xfecmod"];
                    Lista_almacen.Add(almacen);
                }
                return Lista_almacen;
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
 
