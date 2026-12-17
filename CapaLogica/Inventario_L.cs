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
 public partial class Inventario_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<Inventario_E> Lista_Inventario = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_Inventario = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<Inventario_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_Inventario_lista"); 
    Lista_Inventario = new List<Inventario_E>(); 
    while (dr.Read()) 
    { 
     Inventario_E Inventario = new Inventario_E(); 
     Inventario.codinventario =(string) dr["codinventario"]; 
     Inventario.codproducto =(string) dr["codproducto"]; 
     Inventario.codcategoria =(string) dr["codcategoria"]; 
     Inventario.codmarca =(string) dr["codmarca"]; 
     Inventario.codunidad =(string) dr["codunidad"]; 
     Inventario.codlocal =(string) dr["codlocal"]; 
     Inventario.stock =(int) dr["stock"]; 
     Inventario.codusuario =(string) dr["codusuario"]; 
     Inventario.fecreg =(DateTime) dr["fecreg"]; 
     Inventario.fecmod =(DateTime) dr["fecmod"]; 
    }
    return Lista_Inventario; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<Inventario_E> ListaPorCodigo(Inventario_E parametros) 
  {
    try
    {
     Args1 = new object[] {parametros.codinventario}; 
     dr = objDA.Ejecutar_Reader("usp_inventario_seleccionar_por_Fecha", Args1); 
     Lista_Inventario = new List<Inventario_E>();
     while (dr.Read()) 
     { 
      Inventario_E Inventario = new Inventario_E(); 
      Inventario.codinventario =(string) dr["codinventario"]; 
      Inventario.codproducto =(string) dr["codproducto"];
      Inventario.descripcionproductos = (string)dr["descripcionproductos"];
      Inventario.descripcionmarca = (string)dr["descripcionmarca"];
      Inventario.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
      //Inventario.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
      Inventario.codcategoria =(string) dr["codcategoria"]; 
      Inventario.codmarca =(string) dr["codmarca"]; 
      Inventario.codunidad =(string) dr["codunidad"]; 
      Inventario.codlocal =(string) dr["codlocal"]; 
      Inventario.stock =(int) dr["stock"];
      Inventario.entradas = (int)dr["entradas"];
      Inventario.salidas = (int)dr["salidas"];
      Inventario.codusuario =(string) dr["codusuario"]; 
      Inventario.fecreg =(DateTime) dr["fecreg"]; 
      Inventario.fecmod =(DateTime) dr["fecmod"]; 
      Lista_Inventario.Add(Inventario); 
     } 
     return Lista_Inventario; 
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
 
  public int Agregar(Inventario_E Inventario)
  {
    try  
   {  
    Args1 = new object[] {Inventario.codinventario,Inventario.codproducto,Inventario.codcategoria,Inventario.codmarca,Inventario.codunidad,Inventario.codlocal,Inventario.stock,Inventario.codusuario,Inventario.fecreg,Inventario.fecmod};
    return objDA.Ejecutar_Comando("usp_Inventario_agregar", Args1);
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
 
  public int Editar(Inventario_E Inventario)
  {
    try  
   {  
    Args1 = new object[] {Inventario.codinventario,Inventario.codproducto,Inventario.codcategoria,Inventario.codmarca,Inventario.codunidad,Inventario.codlocal,Inventario.stock,Inventario.codusuario,Inventario.fecreg,Inventario.fecmod};
    return objDA.Ejecutar_Comando("usp_Inventario_agregar", Args1);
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
 
  public int Eliminar(Inventario_E Inventario)
  {
    try  
   {  
    Args1 = new object[] { Inventario.codcategoria, Inventario.codinventario, Inventario.codlocal, Inventario.codmarca, Inventario.codproducto, Inventario.codunidad}; 
    return objDA.Ejecutar_Comando("usp_Inventario_agregar", Args1);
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

        public List<Inventario_E> GenerarInventarioDiario()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_Inventario_diario_generar");
                
                return Lista_Inventario;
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
 
