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
 public partial class clientes_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<clientes_E> Lista_clientes = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_clientes = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<clientes_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_clientes_lista"); 
    Lista_clientes = new List<clientes_E>(); 
    while (dr.Read()) 
    { 
     clientes_E clientes = new clientes_E(); 
     clientes.cod_cliente =(string) dr["cod_cliente"]; 
     clientes.ruc =(string) dr["ruc"]; 
     clientes.paterno =(string) dr["paterno"]; 
     clientes.materno =(string) dr["materno"]; 
     clientes.nombres =(string) dr["nombres"]; 
     clientes.razonsocial =(string) dr["razonsocial"]; 
     clientes.telefono =(string) dr["telefono"]; 
     clientes.celular =(string) dr["celular"]; 
     clientes.codtipopersona =(string) dr["codtipopersona"];
     clientes.descripcionpersona = (string)dr["descripcionpersona"];
     clientes.DNI =(string) dr["DNI"]; 
     clientes.domicilio =(string) dr["domicilio"]; 
     clientes.email =(string) dr["email"];
                    //clientes.fecreg =(DateTime) dr["fecreg"]; 
                    //clientes.fecmod =(DateTime) dr["fecmod"];
                    clientes.xfecreg = (string)dr["fecreg"];
                    clientes.xfecmod = (string)dr["fecmod"];
                    clientes.codlocal =(string) dr["codlocal"]; 
     clientes.codusuario =(string) dr["codusuario"];
                    Lista_clientes.Add(clientes);
                }
    return Lista_clientes; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<clientes_E> ListaPorCodigo(clientes_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.cod_cliente}; 
     dr = objDA.Ejecutar_Reader("usp_clientes_por_codigo", Args1); 
     Lista_clientes = new List<clientes_E>();
     while (dr.Read()) 
     { 
      clientes_E clientes = new clientes_E(); 
      clientes.cod_cliente =(string) dr["cod_cliente"]; 
      clientes.ruc =(string) dr["ruc"]; 
      clientes.paterno =(string) dr["paterno"]; 
      clientes.materno =(string) dr["materno"]; 
      clientes.nombres =(string) dr["nombres"]; 
      clientes.razonsocial =(string) dr["razonsocial"]; 
      clientes.telefono =(string) dr["telefono"]; 
      clientes.celular =(string) dr["celular"]; 
      clientes.codtipopersona =(string) dr["codtipopersona"]; 
      clientes.DNI =(string) dr["DNI"]; 
      clientes.domicilio =(string) dr["domicilio"]; 
      clientes.email =(string) dr["email"]; 
      clientes.fecreg =(DateTime) dr["fecreg"]; 
      clientes.fecmod =(DateTime) dr["fecmod"]; 
      clientes.codlocal =(string) dr["codlocal"]; 
      clientes.codusuario =(string) dr["codusuario"]; 
      Lista_clientes.Add(clientes); 
     } 
     return Lista_clientes; 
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
 
  public int Agregar(clientes_E clientes)
  {
    try  
   {  
    Args1 = new object[] {clientes.cod_cliente,clientes.ruc,clientes.paterno,clientes.materno,clientes.nombres,clientes.razonsocial,clientes.telefono,clientes.celular,clientes.codtipopersona,clientes.DNI,clientes.domicilio,clientes.email,clientes.fecreg,clientes.fecmod,clientes.codlocal,clientes.codusuario};
    return objDA.Ejecutar_Comando("usp_clientes_insertar", Args1);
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
 
  public int Editar(clientes_E clientes)
  {
    try  
   {  
    Args1 = new object[] {clientes.cod_cliente,clientes.xcod_cliente, clientes.ruc,clientes.paterno,clientes.materno,clientes.nombres,clientes.razonsocial,clientes.telefono,clientes.celular,clientes.codtipopersona,clientes.DNI,clientes.domicilio,clientes.email,clientes.fecmod,clientes.codlocal,clientes.codusuario};
    return objDA.Ejecutar_Comando("usp_clientes_actualizar", Args1);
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
 
  public int Eliminar(clientes_E clientes)
  {
    try  
   {  
    Args1 = new object[] { clientes.cod_cliente}; 
    return objDA.Ejecutar_Comando("usp_clientes_agregar", Args1);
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
        //filtro cliente
        public List<clientes_E> ClientesFiltro(clientes_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.cliente };
                dr = objDA.Ejecutar_Reader("usp_clientes_filtro", Args1);
                Lista_clientes = new List<clientes_E>();
                while (dr.Read())
                {
                    clientes_E clientes = new clientes_E();
                    clientes.cod_cliente = (string)dr["cod_cliente"];
                    clientes.cliente = (string)dr["cliente"];
                    Lista_clientes.Add(clientes);
                }
                return Lista_clientes;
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
 
