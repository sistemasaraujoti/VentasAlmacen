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
 public partial class productos_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<productos_E> Lista_productos = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_productos = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<productos_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_productos_lista"); 
    Lista_productos = new List<productos_E>(); 
    while (dr.Read()) 
    { 
     productos_E productos = new productos_E(); 
     productos.codproducto =(string) dr["codproducto"];
     productos.descripcionproductos = (string)dr["descripcionproductos"];
     productos.descripcionmarca = (string)dr["descripcionmarca"];
     productos.descripcionunidadmedida = (string)dr["descripcionunidadmedida"];                    
     productos.estado = (string)dr["estado"];
     productos.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
     productos.concentracion =(string) dr["concentracion"];
     productos.stockminimo = (int)dr["stockminimo"];
     productos.stockmaximo = (int)dr["stockmaximo"];
     productos.preciocompra = (decimal)dr["preciocompra"];
     productos.precioventa = (decimal)dr["precioventa"];
     productos.codbarras = (string)dr["codbarras"];
     productos.codmarca = (string)dr["codmarca"];
     productos.codcategoria =(string) dr["codcategoria"];
     productos.codunidad = (string)dr["codunidad"];
     productos.codlocal = (string)dr["codlocal"];
     productos.xfecreg = (string)dr["xfecreg"];
     productos.xfecmod = (string)dr["xfecmod"];



     //productos.codusuario =(string) dr["codusuario"]; 
     //productos.fecreg =(DateTime) dr["fecreg"]; 
     //productos.fecmod =(DateTime) dr["fecmod"];
     Lista_productos.Add(productos);
                }
    return Lista_productos; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<productos_E> ListaPorCodigo(productos_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codproducto}; 
     dr = objDA.Ejecutar_Reader("usp_productos_lista_por_codigo",Args1); 
     Lista_productos = new List<productos_E>();
     while (dr.Read()) 
     { 
      productos_E productos = new productos_E(); 
      productos.codproducto =(string) dr["codproducto"]; 
      productos.codbarras =(string) dr["codbarras"]; 
      productos.descripcionproductos =(string) dr["descripcionproductos"]; 
      productos.concentracion =(string) dr["concentracion"]; 
      productos.codmarca =(string) dr["codmarca"]; 
      productos.codcategoria =(string) dr["codcategoria"]; 
      productos.codunidad =(string) dr["codunidad"]; 
      productos.unidadesXcodunidad =(int) dr["unidadesXcodunidad"]; 
      productos.estado =(string) dr["estado"]; 
      productos.stockminimo =(int) dr["stockminimo"]; 
      productos.stockmaximo =(int) dr["stockmaximo"]; 
      productos.preciocompra =(decimal) dr["preciocompra"]; 
      productos.precioventa =(decimal) dr["precioventa"]; 
      productos.codlocal =(string) dr["codlocal"]; 
      productos.codusuario =(string) dr["codusuario"]; 
      productos.fecreg =(DateTime) dr["fecreg"]; 
      productos.fecmod =(DateTime) dr["fecmod"]; 
      Lista_productos.Add(productos); 
     } 
     return Lista_productos; 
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
 
  public int Agregar(productos_E productos)
  {
    try  
   {  
    Args1 = new object[] {productos.codbarras,productos.descripcionproductos,productos.concentracion,productos.codmarca,productos.codcategoria,productos.codunidad,productos.unidadesXcodunidad,productos.estado,productos.stockminimo,productos.stockmaximo,productos.preciocompra,productos.precioventa,productos.codlocal,productos.codusuario,productos.fecreg,productos.fecmod};
    return objDA.Ejecutar_Comando("usp_productos_insertar", Args1);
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
 
  public int Editar(productos_E productos)
  {
    try  
   {  
    Args1 = new object[] {productos.codproducto,productos.codbarras,productos.descripcionproductos,productos.concentracion,productos.codmarca,productos.codcategoria,productos.codunidad,productos.unidadesXcodunidad,productos.estado,productos.stockminimo,productos.stockmaximo,productos.preciocompra,productos.precioventa,productos.codlocal,productos.codusuario,productos.fecreg,productos.fecmod};
    return objDA.Ejecutar_Comando("usp_productos_agregar", Args1);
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
 
  public int Eliminar(productos_E productos)
  {
    try  
   {  
    Args1 = new object[] { productos.codproducto}; 
    return objDA.Ejecutar_Comando("usp_productos_agregar", Args1);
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
        //lista productos editar
        public List<productos_E> ListaEditar(productos_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codproducto, parametros.codbarras, parametros.descripcionproductos, parametros.concentracion, parametros.codmarca, parametros.codcategoria, parametros.codunidad, parametros.unidadesXcodunidad, parametros.estado, parametros.stockminimo, parametros.stockmaximo, parametros.preciocompra, parametros.precioventa, parametros.codlocal, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_productos_editar", Args1);
                Lista_productos = new List<productos_E>();
                while (dr.Read())
                {
                    productos_E productos = new productos_E();
                    productos.codproducto = (string)dr["codproducto"];
                    productos.codbarras = (string)dr["codbarras"];
                    productos.descripcionproductos = (string)dr["descripcionproductos"];
                    productos.concentracion = (string)dr["concentracion"];
                    productos.codmarca = (string)dr["codmarca"];
                    productos.codcategoria = (string)dr["codcategoria"];
                    productos.codunidad = (string)dr["codunidad"];
                    productos.unidadesXcodunidad = (int)dr["unidadesXcodunidad"];
                    productos.estado = (string)dr["estado"];
                    productos.stockminimo = (int)dr["stockminimo"];
                    productos.stockmaximo = (int)dr["stockmaximo"];
                    productos.preciocompra = (decimal)dr["preciocompra"];
                    productos.precioventa = (decimal)dr["precioventa"];
                    productos.codlocal = (string)dr["codlocal"];
                    productos.codusuario = (string)dr["codusuario"];
                    productos.fecreg = (DateTime)dr["fecreg"];
                    productos.fecmod = (DateTime)dr["fecmod"];
                    Lista_productos.Add(productos);
                }
                return Lista_productos;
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
        //productos filtro compras
        public List<productos_E> ProductosFiltroCompra(productos_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.producto };
                dr = objDA.Ejecutar_Reader("usp_productos_filtro_compra", Args1);
                Lista_productos = new List<productos_E>();
                while (dr.Read())
                {
                    productos_E productos = new productos_E();
                    productos.codproducto = (string)dr["codproducto"];
                    productos.producto = (string)dr["producto"];
                   
                    Lista_productos.Add(productos);
                }
                return Lista_productos;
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
        //productos filtro ventas
        public List<productos_E> ProductosFiltroVenta(productos_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.producto };
                dr = objDA.Ejecutar_Reader("usp_productos_filtro_venta", Args1);
                Lista_productos = new List<productos_E>();
                while (dr.Read())
                {
                    productos_E productos = new productos_E();
                    productos.codproducto = (string)dr["codproducto"];
                    productos.producto = (string)dr["producto"];

                    Lista_productos.Add(productos);
                }
                return Lista_productos;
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

        //productos para añadir compra
        public List<productos_E> ListaPorCodigoCompra(productos_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codproducto };
                dr = objDA.Ejecutar_Reader("usp_productos_buscar_por_codigo_agregar_carrito", Args1);
                Lista_productos = new List<productos_E>();
                while (dr.Read())
                {
                    productos_E productos = new productos_E();
                    productos.codproducto = (string)dr["codproducto"];
                    productos.codbarras = (string)dr["codbarras"];
                    productos.producto= (string)dr["producto"];
                    productos.descripcionmarca=(string)dr["descripcionmarca"];
                    productos.preciocompra = (decimal)dr["preciocompra"];

                    productos.codmarca = (string)dr["codmarca"];
                    productos.codcategoria = (string)dr["codcategoria"];
                    productos.codunidad = (string)dr["codunidad"];
                   
                  
                    
                    //productos.codlocal = (string)dr["codlocal"];
                    //productos.codusuario = (string)dr["codusuario"];
                    //productos.fecreg = (DateTime)dr["fecreg"];
                    //productos.fecmod = (DateTime)dr["fecmod"];
                    Lista_productos.Add(productos);
                }
                return Lista_productos;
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
        //metodo para añadir a ventas
        public List<productos_E> ListaPorCodigoVenta(productos_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codproducto };
                dr = objDA.Ejecutar_Reader("usp_productos_buscar_por_codigo_agregar_carrito_Ventas", Args1);
                Lista_productos = new List<productos_E>();
                while (dr.Read())
                {
                    productos_E productos = new productos_E();
                    productos.codproducto = (string)dr["codproducto"];
                    productos.codbarras = (string)dr["codbarras"];
                    productos.producto = (string)dr["producto"];
                    productos.descripcionmarca = (string)dr["descripcionmarca"];
                    productos.precioventa = (decimal)dr["precioventa"];

                    productos.codmarca = (string)dr["codmarca"];
                    productos.codcategoria = (string)dr["codcategoria"];
                    productos.codunidad = (string)dr["codunidad"];



                    //productos.codlocal = (string)dr["codlocal"];
                    //productos.codusuario = (string)dr["codusuario"];
                    //productos.fecreg = (DateTime)dr["fecreg"];
                    //productos.fecmod = (DateTime)dr["fecmod"];
                    Lista_productos.Add(productos);
                }
                return Lista_productos;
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
 
