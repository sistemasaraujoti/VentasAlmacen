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
 public partial class marcas_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<marcas_E> Lista_marcas = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_marcas = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<marcas_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_marcas_lista"); 
    Lista_marcas = new List<marcas_E>(); 
    while (dr.Read()) 
    { 
     marcas_E marcas = new marcas_E(); 
     marcas.codmarca =(string) dr["codmarca"]; 
     marcas.descripcionmarca =(string) dr["descripcionmarca"]; 
     marcas.codlocal =(string) dr["codlocal"]; 
     marcas.estado =(string) dr["estado"]; 
     marcas.codusuario =(string) dr["codusuario"]; 
     marcas.fecreg =(DateTime) dr["fecreg"]; 
     marcas.fecmod =(DateTime) dr["fecmod"];
                    Lista_marcas.Add(marcas);
                }
    return Lista_marcas; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<marcas_E> ListaPorCodigo(marcas_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codmarca}; 
     dr = objDA.Ejecutar_Reader("usp_marcas_lista_por_codigo",Args1); 
     Lista_marcas = new List<marcas_E>();
     while (dr.Read()) 
     { 
      marcas_E marcas = new marcas_E(); 
      marcas.codmarca =(string) dr["codmarca"]; 
      marcas.descripcionmarca =(string) dr["descripcionmarca"]; 
      marcas.codlocal =(string) dr["codlocal"]; 
      marcas.estado =(string) dr["estado"]; 
      marcas.codusuario =(string) dr["codusuario"]; 
      marcas.xfecreg =(string) dr["xfecreg"]; 
      marcas.xfecmod =(string) dr["xfecmod"]; 
      Lista_marcas.Add(marcas); 
     } 
     return Lista_marcas; 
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
 
  public int Agregar(marcas_E marcas)
  {
    try  
   {  
    Args1 = new object[] {marcas.descripcionmarca,marcas.codlocal,marcas.estado,marcas.codusuario,marcas.fecreg,marcas.fecmod};
    return objDA.Ejecutar_Comando("usp_marcas_insertar", Args1);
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
 
  public int Editar(marcas_E marcas)
  {
    try  
   {  
    Args1 = new object[] {marcas.codmarca,marcas.descripcionmarca,marcas.codlocal,marcas.estado,marcas.codusuario,marcas.fecreg,marcas.fecmod};
    return objDA.Ejecutar_Comando("usp_marcas_agregar", Args1);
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
 
  public int Eliminar(marcas_E marcas)
  {
    try  
   {  
    Args1 = new object[] { marcas.codmarca}; 
    return objDA.Ejecutar_Comando("usp_marcas_agregar", Args1);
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

        //lista categoria nuevo codigo
        public List<marcas_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_marcas_codigo");
                Lista_marcas = new List<marcas_E>();
                while (dr.Read())
                {
                    marcas_E marcas = new marcas_E();
                    marcas.codmarca= (string)dr["codmarca"];
                    Lista_marcas.Add(marcas);
                }
                return Lista_marcas;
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
        //lista marcas
        public List<marcas_E> ListaMarcas()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_marcas_lista");
                Lista_marcas = new List<marcas_E>();
                while (dr.Read())
                {
                    marcas_E marcas = new marcas_E();
                    marcas.codmarca = (string)dr["codmarca"];
                    marcas.descripcionmarca = (string)dr["descripcionmarca"];
                    //categorias.codlocal = (string)dr["codlocal"];
                    marcas.estado = (string)dr["estado"];
                    marcas.xfecreg = (string)dr["xfecreg"];
                    marcas.xfecmod = (string)dr["xfecmod"];
                    marcas.codusuario = (string)dr["codusuario"];
                    Lista_marcas.Add(marcas);
                }
                return Lista_marcas;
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
        public List<marcas_E> ListaEditarMarca(marcas_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codmarca, parametros.descripcionmarca, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_marcas_editar", Args1);
                Lista_marcas = new List<marcas_E>();
                while (dr.Read())
                {
                    marcas_E marcas = new marcas_E();
                    marcas.codmarca = (string)dr["codmarca"];
                    marcas.descripcionmarca = (string)dr["descripcionmarca"];
                    marcas.codlocal = (string)dr["codlocal"];
                    marcas.estado = (string)dr["estado"];
                    marcas.codusuario = (string)dr["codusuario"];
                    marcas.xfecreg = (string)dr["xfecreg"];
                    marcas.xfecmod = (string)dr["xfecmod"];
                    Lista_marcas.Add(marcas);
                }
                return Lista_marcas;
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
        //lista marca activos
        public List<marcas_E> ListaComboActivos()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_marcas_combo_activos");
                Lista_marcas = new List<marcas_E>();
                while (dr.Read())
                {
                    marcas_E marcas = new marcas_E();
                    marcas.codmarca = (string)dr["codmarca"];
                    marcas.descripcionmarca = (string)dr["descripcionmarca"];
                  
                    Lista_marcas.Add(marcas);
                }
                return Lista_marcas;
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
 
