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
 public partial class categorias_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<categorias_E> Lista_categorias = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_categorias = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<categorias_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_categorias_lista"); 
    Lista_categorias = new List<categorias_E>(); 
    while (dr.Read()) 
    { 
     categorias_E categorias = new categorias_E(); 
     categorias.codcategoria =(string) dr["codcategoria"]; 
     categorias.descripcioncategoria =(string) dr["descripcioncategoria"]; 
     categorias.codlocal =(string) dr["codlocal"]; 
     categorias.estado =(string) dr["estado"]; 
     categorias.codusuario =(string) dr["codusuario"]; 
     categorias.fecreg =(DateTime) dr["fecreg"]; 
     categorias.fecmod =(DateTime) dr["fecmod"];
                    Lista_categorias.Add(categorias);
                }
    return Lista_categorias; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<categorias_E> ListaPorCodigo(categorias_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codcategoria}; 
     dr = objDA.Ejecutar_Reader("usp_Categorias_lista_por_codigo", Args1); 
     Lista_categorias = new List<categorias_E>();
     while (dr.Read()) 
     { 
      categorias_E categorias = new categorias_E(); 
      categorias.codcategoria =(string) dr["codcategoria"]; 
      categorias.descripcioncategoria =(string) dr["descripcioncategoria"]; 
      categorias.codlocal =(string) dr["codlocal"]; 
      categorias.estado =(string) dr["estado"]; 
      categorias.codusuario =(string) dr["codusuario"]; 
      categorias.xfecreg =(string) dr["xfecreg"]; 
      categorias.xfecmod =(string) dr["xfecmod"]; 
      Lista_categorias.Add(categorias); 
     } 
     return Lista_categorias; 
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
 
  public int Agregar(categorias_E categorias)
  {
    try  
   {  
    Args1 = new object[] {categorias.descripcioncategoria,categorias.codlocal,categorias.estado,categorias.codusuario,categorias.fecreg,categorias.fecmod};
    return objDA.Ejecutar_Comando("usp_categorias_insertar", Args1);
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
 
  public int Editar(categorias_E categorias)
  {
    try  
   {  
    Args1 = new object[] {categorias.codcategoria,categorias.descripcioncategoria,categorias.codlocal,categorias.estado,categorias.codusuario,categorias.fecmod};
    return objDA.Ejecutar_Comando("usp_catrgorias_editar", Args1);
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
 
  public int Eliminar(categorias_E categorias)
  {
    try  
   {  
    Args1 = new object[] { categorias.codcategoria}; 
    return objDA.Ejecutar_Comando("usp_categorias_agregar", Args1);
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
        public List<categorias_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_categorias_codigo");
                Lista_categorias = new List<categorias_E>();
                while (dr.Read())
                {
                    categorias_E categorias = new categorias_E();
                    categorias.codcategoria = (string)dr["codcategoria"];
                    Lista_categorias.Add(categorias);
                }
                return Lista_categorias;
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
        //lista tabla json
        public List<categorias_E> ListaCategorias()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_categorias_lista");
                Lista_categorias = new List<categorias_E>();
                while (dr.Read())
                {
                    categorias_E categorias = new categorias_E();
                    categorias.codcategoria = (string)dr["codcategoria"];
                    categorias.descripcioncategoria = (string)dr["descripcioncategoria"];
                    //categorias.codlocal = (string)dr["codlocal"];
                    categorias.estado = (string)dr["estado"];                    
                    categorias.xfecreg = (string)dr["xfecreg"];
                    categorias.xfecmod = (string)dr["xfecmod"];
                    categorias.codusuario = (string)dr["codusuario"];
                    Lista_categorias.Add(categorias);
                }
                return Lista_categorias;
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
        public List<categorias_E> ListaEditarCategoria(categorias_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codcategoria, parametros.descripcioncategoria, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_catrgorias_editar", Args1);
                Lista_categorias = new List<categorias_E>();
                while (dr.Read())
                {
                    categorias_E categorias = new categorias_E();
                    categorias.codcategoria = (string)dr["codcategoria"];
                    categorias.descripcioncategoria = (string)dr["descripcioncategoria"];
                    categorias.codlocal = (string)dr["codlocal"];
                    categorias.estado = (string)dr["estado"];
                    categorias.codusuario = (string)dr["codusuario"];
                    categorias.xfecreg = (string)dr["xfecreg"];
                    categorias.xfecmod = (string)dr["xfecmod"];
                    Lista_categorias.Add(categorias);
                }
                return Lista_categorias;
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
        //lista combo categorias activos
        public List<categorias_E> ListaComboActivos()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_categorias_combo_activos");
                Lista_categorias = new List<categorias_E>();
                while (dr.Read())
                {
                    categorias_E categorias = new categorias_E();
                    categorias.codcategoria = (string)dr["codcategoria"];
                    categorias.descripcioncategoria = (string)dr["descripcioncategoria"];
                    
                    Lista_categorias.Add(categorias);
                }
                return Lista_categorias;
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
 
