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
 public partial class proveedores_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<proveedores_E> Lista_proveedores = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_proveedores = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<proveedores_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_proveedores_lista"); 
    Lista_proveedores = new List<proveedores_E>(); 
    while (dr.Read()) 
    { 
     proveedores_E proveedores = new proveedores_E(); 
     proveedores.codproveedor =(string) dr["codproveedor"]; 
     proveedores.razonsocial =(string) dr["razonsocial"]; 
     proveedores.direccion =(string) dr["direccion"]; 
     proveedores.ruc =(string) dr["ruc"]; 
     proveedores.telefono =(string) dr["telefono"]; 
     proveedores.paterno =(string) dr["paterno"]; 
     proveedores.materno =(string) dr["materno"]; 
     proveedores.nombre =(string) dr["nombre"]; 
     proveedores.codpersona =(string) dr["codpersona"]; 
     proveedores.codlocal =(string) dr["codlocal"]; 
     proveedores.correo =(string) dr["correo"]; 
     proveedores.codusuario =(string) dr["codusuario"];
     proveedores.descripcionpersona = (string)dr["descripcionpersona"];
                    proveedores.xfecreg = (string)dr["xfecreg"];
                    //proveedores.fecreg =(DateTime) dr["fecreg"]; 
     proveedores.fecmod =(DateTime) dr["fecmod"];
                    Lista_proveedores.Add(proveedores);
                }
    return Lista_proveedores; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<proveedores_E> ListaPorCodigo(proveedores_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.ruc}; 
     dr = objDA.Ejecutar_Reader("usp_proveedores_consultar_por_ruc", Args1); 
     Lista_proveedores = new List<proveedores_E>();
     while (dr.Read()) 
     { 
      proveedores_E proveedores = new proveedores_E(); 
      proveedores.codproveedor =(string) dr["codproveedor"]; 
      proveedores.razonsocial =(string) dr["razonsocial"]; 
      proveedores.direccion =(string) dr["direccion"]; 
      proveedores.ruc =(string) dr["ruc"]; 
      proveedores.telefono =(string) dr["telefono"]; 
      proveedores.paterno =(string) dr["paterno"]; 
      proveedores.materno =(string) dr["materno"]; 
      proveedores.nombre =(string) dr["nombre"]; 
      proveedores.codpersona =(string) dr["codpersona"]; 
      proveedores.codlocal =(string) dr["codlocal"]; 
      proveedores.correo =(string) dr["correo"]; 
      proveedores.codusuario =(string) dr["codusuario"]; 
      proveedores.fecreg =(DateTime) dr["fecreg"]; 
      proveedores.fecmod =(DateTime) dr["fecmod"];
      proveedores.descripcionpersona = (string)dr["descripcionpersona"];
      Lista_proveedores.Add(proveedores); 
     } 
     return Lista_proveedores; 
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
 
  public int Agregar(proveedores_E proveedores)
  {
    try  
   {  
    Args1 = new object[] {proveedores.codproveedor,proveedores.razonsocial,proveedores.direccion,proveedores.ruc,proveedores.telefono,proveedores.paterno,proveedores.materno,proveedores.nombre,proveedores.codpersona,proveedores.codlocal,proveedores.correo,proveedores.codusuario,proveedores.fecreg,proveedores.fecmod};
    return objDA.Ejecutar_Comando("usp_proveedores_insertar", Args1);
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
 
  public int Editar(proveedores_E proveedores)
  {
    try  
   {  
    Args1 = new object[] {proveedores.xcodproveedor, proveedores.codproveedor,proveedores.razonsocial,proveedores.direccion,proveedores.ruc,proveedores.telefono,proveedores.paterno,proveedores.materno,proveedores.nombre,proveedores.codpersona,proveedores.codlocal,proveedores.correo,proveedores.codusuario,proveedores.fecreg,proveedores.fecmod};
    return objDA.Ejecutar_Comando("usp_proveedores_editar", Args1);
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
 
  public int Eliminar(proveedores_E proveedores)
  {
    try  
   {  
    Args1 = new object[] { proveedores.codproveedor}; 
    return objDA.Ejecutar_Comando("usp_proveedores_agregar", Args1);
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
        public List<proveedores_E> ListaEditar(proveedores_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.xcodproveedor, parametros.codproveedor, parametros.razonsocial, parametros.direccion, parametros.ruc, parametros.telefono, parametros.paterno, parametros.materno, parametros.nombre, parametros.codpersona, parametros.codlocal, parametros.correo, parametros.codusuario,parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_proveedores_editar", Args1);
                Lista_proveedores = new List<proveedores_E>();
                while (dr.Read())
                {
                    proveedores_E proveedores = new proveedores_E();
                    proveedores.codproveedor = (string)dr["codproveedor"];
                    proveedores.razonsocial = (string)dr["razonsocial"];
                    proveedores.direccion = (string)dr["direccion"];
                    proveedores.ruc = (string)dr["ruc"];
                    proveedores.telefono = (string)dr["telefono"];
                    proveedores.paterno = (string)dr["paterno"];
                    proveedores.materno = (string)dr["materno"];
                    proveedores.nombre = (string)dr["nombre"];
                    proveedores.codpersona = (string)dr["codpersona"];
                    proveedores.codlocal = (string)dr["codlocal"];
                    proveedores.correo = (string)dr["correo"];
                    proveedores.codusuario = (string)dr["codusuario"];
                    //proveedores.fecreg = (DateTime)dr["fecreg"];
                    //proveedores.fecmod = (DateTime)dr["fecmod"];
                    Lista_proveedores.Add(proveedores);
                }
                return Lista_proveedores;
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

        //proveedores filtro
        public List<proveedores_E> ProveedoesFiltro(proveedores_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.proveedor };
                dr = objDA.Ejecutar_Reader("usp_proveedores_filtro", Args1);
                Lista_proveedores = new List<proveedores_E>();
                while (dr.Read())
                {
                    proveedores_E proveedores = new proveedores_E();
                    proveedores.codproveedor = (string)dr["codproveedor"];
                    proveedores.razonsocial = (string)dr["razonsocial"];
                   
                    Lista_proveedores.Add(proveedores);
                }
                return Lista_proveedores;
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
 
