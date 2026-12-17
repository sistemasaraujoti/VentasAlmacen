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
 public partial class UnidadMedida_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<UnidadMedida_E> Lista_UnidadMedida = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_UnidadMedida = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<UnidadMedida_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_UnidadMedida_lista"); 
    Lista_UnidadMedida = new List<UnidadMedida_E>(); 
    while (dr.Read()) 
    { 
     UnidadMedida_E UnidadMedida = new UnidadMedida_E(); 
     UnidadMedida.codunidad =(string) dr["codunidad"]; 
     UnidadMedida.descripcionunidadmedida =(string) dr["descripcionunidadmedida"]; 
     UnidadMedida.codlocal =(string) dr["codlocal"]; 
     UnidadMedida.estado =(string) dr["estado"]; 
     UnidadMedida.codusuario =(string) dr["codusuario"]; 
     UnidadMedida.fecreg =(DateTime) dr["fecreg"]; 
     UnidadMedida.fecmod =(DateTime) dr["fecmod"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
    return Lista_UnidadMedida; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }

        public List<UnidadMedida_E> ListaPorCodigo(UnidadMedida_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codunidad };
                dr = objDA.Ejecutar_Reader("usp_UnidadMedida_lista_por_codigo", Args1);
                Lista_UnidadMedida = new List<UnidadMedida_E>();
                while (dr.Read())
                {
                    UnidadMedida_E UnidadMedida = new UnidadMedida_E();
                    UnidadMedida.codunidad = (string)dr["codunidad"];
                    UnidadMedida.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    UnidadMedida.codlocal = (string)dr["codlocal"];
                    UnidadMedida.estado = (string)dr["estado"];
                    UnidadMedida.codusuario = (string)dr["codusuario"];
                    UnidadMedida.xfecreg = (string)dr["xfecreg"];
                    UnidadMedida.xfecmod = (string)dr["xfecmod"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
                return Lista_UnidadMedida;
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

        public int Agregar(UnidadMedida_E UnidadMedida)
        {
            try
            {
                Args1 = new object[] { UnidadMedida.descripcionunidadmedida, UnidadMedida.codlocal, UnidadMedida.estado, UnidadMedida.codusuario, UnidadMedida.fecreg, UnidadMedida.fecmod };
                return objDA.Ejecutar_Comando("usp_UnidadMedida_insertar", Args1);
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

        public int Editar(UnidadMedida_E UnidadMedida)
  {
    try  
   {  
    Args1 = new object[] {UnidadMedida.codunidad,UnidadMedida.descripcionunidadmedida,UnidadMedida.codlocal,UnidadMedida.estado,UnidadMedida.codusuario,UnidadMedida.fecreg,UnidadMedida.fecmod};
    return objDA.Ejecutar_Comando("usp_UnidadMedida_agregar", Args1);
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
 
  public int Eliminar(UnidadMedida_E UnidadMedida)
  {
    try  
   {  
    Args1 = new object[] { UnidadMedida.codunidad}; 
    return objDA.Ejecutar_Comando("usp_UnidadMedida_agregar", Args1);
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
        //lista unidadMedida nuevo codigo
        public List<UnidadMedida_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_UnidadMedida_codigo");
                Lista_UnidadMedida = new List<UnidadMedida_E>();
                while (dr.Read())
                {
                    UnidadMedida_E UnidadMedida = new UnidadMedida_E();
                    UnidadMedida.codunidad = (string)dr["codunidad"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
                return Lista_UnidadMedida;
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

        //lista UnidadMedida
        public List<UnidadMedida_E> ListaUnidadMedida()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_UnidadMedida_lista");
                Lista_UnidadMedida = new List<UnidadMedida_E>();
                while (dr.Read())
                {
                    UnidadMedida_E UnidadMedida = new UnidadMedida_E();
                    UnidadMedida.codunidad = (string)dr["codunidad"];
                    UnidadMedida.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    //categorias.codlocal = (string)dr["codlocal"];
                    UnidadMedida.estado = (string)dr["estado"];
                    UnidadMedida.xfecreg = (string)dr["xfecreg"];
                    UnidadMedida.xfecmod = (string)dr["xfecmod"];
                    UnidadMedida.codusuario = (string)dr["codusuario"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
                return Lista_UnidadMedida;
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
        public List<UnidadMedida_E> ListaEditarUnidadMedida(UnidadMedida_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codunidad, parametros.descripcionunidadmedida, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_UnidadMedida_editar", Args1);
                Lista_UnidadMedida = new List<UnidadMedida_E>();
                while (dr.Read())
                {
                    UnidadMedida_E UnidadMedida = new UnidadMedida_E();
                    UnidadMedida.codunidad = (string)dr["codunidad"];
                    UnidadMedida.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    UnidadMedida.codlocal = (string)dr["codlocal"];
                    UnidadMedida.estado = (string)dr["estado"];
                    UnidadMedida.codusuario = (string)dr["codusuario"];
                    UnidadMedida.xfecreg = (string)dr["xfecreg"];
                    UnidadMedida.xfecmod = (string)dr["xfecmod"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
                return Lista_UnidadMedida;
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
        //combo unidad medida
        public List<UnidadMedida_E> ListaComboActivos()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_UnidadMedida_combo_activos");
                Lista_UnidadMedida = new List<UnidadMedida_E>();
                while (dr.Read())
                {
                    UnidadMedida_E UnidadMedida = new UnidadMedida_E();
                    UnidadMedida.codunidad = (string)dr["codunidad"];
                    UnidadMedida.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    //UnidadMedida.codlocal = (string)dr["codlocal"];
                    //UnidadMedida.estado = (string)dr["estado"];
                    //UnidadMedida.codusuario = (string)dr["codusuario"];
                    //UnidadMedida.fecreg = (DateTime)dr["fecreg"];
                    //UnidadMedida.fecmod = (DateTime)dr["fecmod"];
                    Lista_UnidadMedida.Add(UnidadMedida);
                }
                return Lista_UnidadMedida;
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
 
