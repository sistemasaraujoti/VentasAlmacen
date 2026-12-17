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
 public partial class AlmacenDetalle_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<AlmacenDetalle_E> Lista_AlmacenDetalle = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_AlmacenDetalle = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<AlmacenDetalle_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_AlmacenDetalle_lista"); 
    Lista_AlmacenDetalle = new List<AlmacenDetalle_E>(); 
    while (dr.Read()) 
    { 
     AlmacenDetalle_E AlmacenDetalle = new AlmacenDetalle_E(); 
     AlmacenDetalle.codalmacen =(string) dr["codalmacen"]; 
     AlmacenDetalle.codproducto =(string) dr["codproducto"]; 
     AlmacenDetalle.codcategoria =(string) dr["codcategoria"]; 
     AlmacenDetalle.codmarca =(string) dr["codmarca"]; 
     AlmacenDetalle.codunidad =(string) dr["codunidad"]; 
     AlmacenDetalle.codlocal =(string) dr["codlocal"]; 
     AlmacenDetalle.stock =(int) dr["stock"]; 
     AlmacenDetalle.preciocompra =(decimal) dr["preciocompra"]; 
     AlmacenDetalle.precioventa =(decimal) dr["precioventa"]; 
     AlmacenDetalle.codusuario =(string) dr["codusuario"]; 
     AlmacenDetalle.fecreg =(DateTime) dr["fecreg"]; 
     AlmacenDetalle.fecmod =(DateTime) dr["fecmod"];
                    Lista_AlmacenDetalle.Add(AlmacenDetalle);
                }
    return Lista_AlmacenDetalle; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<AlmacenDetalle_E> ListaPorCodigo(AlmacenDetalle_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codalmacen, parametros.codlocal, parametros.codproducto}; 
     dr = objDA.Ejecutar_Reader("usp_AlmacenDetalle_lista_por_codigo",Args1); 
     Lista_AlmacenDetalle = new List<AlmacenDetalle_E>();
     while (dr.Read()) 
     { 
      AlmacenDetalle_E AlmacenDetalle = new AlmacenDetalle_E(); 
      AlmacenDetalle.codalmacen =(string) dr["codalmacen"]; 
      AlmacenDetalle.codproducto =(string) dr["codproducto"]; 
      AlmacenDetalle.codcategoria =(string) dr["codcategoria"]; 
      AlmacenDetalle.codmarca =(string) dr["codmarca"]; 
      AlmacenDetalle.codunidad =(string) dr["codunidad"]; 
      AlmacenDetalle.codlocal =(string) dr["codlocal"]; 
      AlmacenDetalle.stock =(int) dr["stock"]; 
      AlmacenDetalle.preciocompra =(decimal) dr["preciocompra"]; 
      AlmacenDetalle.precioventa =(decimal) dr["precioventa"]; 
      AlmacenDetalle.codusuario =(string) dr["codusuario"]; 
      AlmacenDetalle.fecreg =(DateTime) dr["fecreg"]; 
      AlmacenDetalle.fecmod =(DateTime) dr["fecmod"]; 
      Lista_AlmacenDetalle.Add(AlmacenDetalle); 
     } 
     return Lista_AlmacenDetalle; 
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
 
  public int Agregar(AlmacenDetalle_E AlmacenDetalle)
  {
    try  
   {  
    Args1 = new object[] {AlmacenDetalle.codalmacen,AlmacenDetalle.codproducto,AlmacenDetalle.codcategoria,AlmacenDetalle.codmarca,AlmacenDetalle.codunidad,AlmacenDetalle.codlocal,AlmacenDetalle.stock,AlmacenDetalle.preciocompra,AlmacenDetalle.precioventa,AlmacenDetalle.codusuario,AlmacenDetalle.fecreg,AlmacenDetalle.fecmod};
    return objDA.Ejecutar_Comando("usp_AlmacenDetalle_agregar", Args1);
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
 
  public int Editar(AlmacenDetalle_E AlmacenDetalle)
  {
    try  
   {  
    Args1 = new object[] {AlmacenDetalle.codalmacen,AlmacenDetalle.codproducto,AlmacenDetalle.codcategoria,AlmacenDetalle.codmarca,AlmacenDetalle.codunidad,AlmacenDetalle.codlocal,AlmacenDetalle.stock,AlmacenDetalle.preciocompra,AlmacenDetalle.precioventa,AlmacenDetalle.codusuario,AlmacenDetalle.fecreg,AlmacenDetalle.fecmod};
    return objDA.Ejecutar_Comando("usp_AlmacenDetalle_agregar", Args1);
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
 
  public int Eliminar(AlmacenDetalle_E AlmacenDetalle)
  {
    try  
   {  
    Args1 = new object[] { AlmacenDetalle.codalmacen, AlmacenDetalle.codlocal, AlmacenDetalle.codproducto}; 
    return objDA.Ejecutar_Comando("usp_AlmacenDetalle_agregar", Args1);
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
        //almacen detalle lista x codigo
        public List<AlmacenDetalle_E> ListaPorCodigoAlmacenDetalle(AlmacenDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codalmacen };
                dr = objDA.Ejecutar_Reader("usp_AlmacenDetalle_lista_por_codigo", Args1);
                Lista_AlmacenDetalle = new List<AlmacenDetalle_E>();
                while (dr.Read())
                {
                    AlmacenDetalle_E AlmacenDetalle = new AlmacenDetalle_E();
                    AlmacenDetalle.codalmacen = (string)dr["codalmacen"];
                    AlmacenDetalle.codmarca = (string)dr["codmarca"];
                    AlmacenDetalle.codunidad = (string)dr["codunidad"];
                    AlmacenDetalle.codcategoria = (string)dr["codcategoria"];
                    AlmacenDetalle.codproducto = (string)dr["codproducto"];
                    AlmacenDetalle.descripcionproductos = (string)dr["descripcionproductos"];
                    AlmacenDetalle.descripcionmarca = (string)dr["descripcionmarca"];
                    AlmacenDetalle.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];
                    AlmacenDetalle.descripcioncategoria = (string)dr["descripcioncategoria"];
                    AlmacenDetalle.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
                    AlmacenDetalle.stock = (int)dr["stock"];
                    AlmacenDetalle.preciocompra = (decimal)dr["preciocompra"];
                    AlmacenDetalle.precioventa = (decimal)dr["precioventa"];

                  
                    Lista_AlmacenDetalle.Add(AlmacenDetalle);
                }
                return Lista_AlmacenDetalle;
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
        //consultar stock por codigo de barras y codigo de producto
        public List<AlmacenDetalle_E> ListaPorCodbarrasStock(AlmacenDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codalmacen };
                dr = objDA.Ejecutar_Reader("usp_AlmacenDetalle_consulta_Stock", Args1);
                Lista_AlmacenDetalle = new List<AlmacenDetalle_E>();
                while (dr.Read())
                {
                    AlmacenDetalle_E AlmacenDetalle = new AlmacenDetalle_E();
                    AlmacenDetalle.codalmacen = (string)dr["codalmacen"];
                    AlmacenDetalle.codproducto = (string)dr["codproducto"];
                    AlmacenDetalle.codcategoria = (string)dr["codcategoria"];
                    AlmacenDetalle.codmarca = (string)dr["codmarca"];
                    AlmacenDetalle.codunidad = (string)dr["codunidad"];
                    AlmacenDetalle.codlocal = (string)dr["codlocal"];
                    AlmacenDetalle.stock = (int)dr["stock"];
                    AlmacenDetalle.preciocompra = (decimal)dr["preciocompra"];
                    AlmacenDetalle.precioventa = (decimal)dr["precioventa"];
                    AlmacenDetalle.codusuario = (string)dr["codusuario"];
                    AlmacenDetalle.fecreg = (DateTime)dr["fecreg"];
                    AlmacenDetalle.fecmod = (DateTime)dr["fecmod"];
                    Lista_AlmacenDetalle.Add(AlmacenDetalle);
                }
                return Lista_AlmacenDetalle;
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
        //consulta stock por producto en almacen activo
        public List<AlmacenDetalle_E> ConsultaStockProducto(AlmacenDetalle_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codproducto };
                dr = objDA.Ejecutar_Reader("usp_productos_stock_carrito", Args1);
                Lista_AlmacenDetalle = new List<AlmacenDetalle_E>();
                while (dr.Read())
                {
                    AlmacenDetalle_E AlmacenDetalle = new AlmacenDetalle_E();
                    AlmacenDetalle.codalmacen = (string)dr["codalmacen"];
                    AlmacenDetalle.codproducto = (string)dr["codproducto"];
                    AlmacenDetalle.codcategoria = (string)dr["codcategoria"];
                    AlmacenDetalle.codmarca = (string)dr["codmarca"];
                    AlmacenDetalle.codunidad = (string)dr["codunidad"];
                    AlmacenDetalle.codlocal = (string)dr["codlocal"];
                    AlmacenDetalle.stock = (int)dr["stock"];
                    AlmacenDetalle.preciocompra = (decimal)dr["preciocompra"];
                    AlmacenDetalle.precioventa = (decimal)dr["precioventa"];
                    AlmacenDetalle.codusuario = (string)dr["codusuario"];
                    AlmacenDetalle.fecreg = (DateTime)dr["fecreg"];
                    AlmacenDetalle.fecmod = (DateTime)dr["fecmod"];
                    Lista_AlmacenDetalle.Add(AlmacenDetalle);
                }
                return Lista_AlmacenDetalle;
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
 
