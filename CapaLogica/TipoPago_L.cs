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
 public partial class TipoPago_L 
 { 
  //variables publicas 
  private Helper objDA = new Helper(); 
 
  IDataReader dr = null; 
  List<TipoPago_E> Lista_TipoPago = null; 
  string[] Args = null; 
  object[] Args1 = null; 
 
  //metodo destructor 
  public void Destructor()  
  {  
    Lista_TipoPago = null; 
    dr = null; 
    Args1 = null; 
  }  
  public List<TipoPago_E> Lista() 
  {  
   try  
   {  
    dr = objDA.Ejecutar_Reader("usp_TipoPago_lista"); 
    Lista_TipoPago = new List<TipoPago_E>(); 
    while (dr.Read()) 
    { 
     TipoPago_E TipoPago = new TipoPago_E(); 
     TipoPago.codtipopago =(string) dr["codtipopago"]; 
     TipoPago.descripcionTipoPago =(string) dr["descripcionTipoPago"]; 
     TipoPago.estado =(string) dr["estado"]; 
     //TipoPago.codlocal =(string) dr["codlocal"]; 
     TipoPago.xfecreg =(string) dr["xfecreg"]; 
     TipoPago.xfecmod =(string) dr["xfecmod"]; 
     TipoPago.codusuario =(string) dr["codusuario"];
                    Lista_TipoPago.Add(TipoPago);
                }
    return Lista_TipoPago; 
   }
   catch (Exception ex)   {
     throw ex;
   }
   finally 
   {
     Destructor();
   }
  }
 
  public List<TipoPago_E> ListaPorCodigo(TipoPago_E parametros) 
  {
    try
    {
     Args1 = new object[] { parametros.codtipopago}; 
     dr = objDA.Ejecutar_Reader("usp_TipoPago_lista_por_codigo", Args1); 
     Lista_TipoPago = new List<TipoPago_E>();
     while (dr.Read()) 
     { 
      TipoPago_E TipoPago = new TipoPago_E(); 
      TipoPago.codtipopago =(string) dr["codtipopago"]; 
      TipoPago.descripcionTipoPago =(string) dr["descripcionTipoPago"]; 
      TipoPago.estado =(string) dr["estado"]; 
      TipoPago.codlocal =(string) dr["codlocal"]; 
      TipoPago.xfecreg =(string) dr["xfecreg"]; 
      TipoPago.xfecmod =(string) dr["xfecmod"]; 
      TipoPago.codusuario =(string) dr["codusuario"]; 
      Lista_TipoPago.Add(TipoPago); 
     } 
     return Lista_TipoPago; 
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
 
  public int Agregar(TipoPago_E TipoPago)
  {
            try
            {
                Args1 = new object[] { TipoPago.descripcionTipoPago, TipoPago.codlocal, TipoPago.estado, TipoPago.codusuario, TipoPago.fecreg, TipoPago.fecmod };
                return objDA.Ejecutar_Comando("usp_TipoPago_insertar", Args1);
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
 
  public int Editar(TipoPago_E TipoPago)
  {
    try  
   {  
    Args1 = new object[] {TipoPago.codtipopago,TipoPago.descripcionTipoPago,TipoPago.estado,TipoPago.codlocal,TipoPago.fecreg,TipoPago.fecmod,TipoPago.codusuario};
    return objDA.Ejecutar_Comando("usp_TipoPago_agregar", Args1);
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
 
  public int Eliminar(TipoPago_E TipoPago)
  {
    try  
   {  
    Args1 = new object[] { TipoPago.codtipopago}; 
    return objDA.Ejecutar_Comando("usp_TipoPago_agregar", Args1);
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
        public List<TipoPago_E> ListaNuevo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_TipoPago_codigo");
                Lista_TipoPago = new List<TipoPago_E>();
                while (dr.Read())
                {
                    TipoPago_E tipopago = new TipoPago_E();
                    tipopago.codtipopago= (string)dr["codtipopago"];
                    Lista_TipoPago.Add(tipopago);
                }
                return Lista_TipoPago;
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
        public List<TipoPago_E> ListaEditarTipoPago(TipoPago_E parametros)
        {
            try
            {
                Args1 = new object[] { parametros.codtipopago, parametros.descripcionTipoPago, parametros.codlocal, parametros.estado, parametros.codusuario, parametros.fecmod };
                dr = objDA.Ejecutar_Reader("usp_TipoPago_editar", Args1);
                Lista_TipoPago = new List<TipoPago_E>();
                while (dr.Read())
                {
                    TipoPago_E tipopago = new TipoPago_E();
                    tipopago.codtipopago = (string)dr["codtipopago"];
                    tipopago.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    tipopago.codlocal = (string)dr["codlocal"];
                    tipopago.estado = (string)dr["estado"];
                    tipopago.codusuario = (string)dr["codusuario"];
                    tipopago.xfecreg = (string)dr["xfecreg"];
                    tipopago.xfecmod = (string)dr["xfecmod"];
                    Lista_TipoPago.Add(tipopago);
                }
                return Lista_TipoPago;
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
        public List<TipoPago_E> ListaTipoPago()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_TipoPago_lista");
                Lista_TipoPago = new List<TipoPago_E>();
                while (dr.Read())
                {
                    TipoPago_E tipopago= new TipoPago_E();
                    tipopago.codtipopago = (string)dr["codtipopago"];
                    tipopago.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    //categorias.codlocal = (string)dr["codlocal"];
                    tipopago.estado = (string)dr["estado"];
                    tipopago.xfecreg = (string)dr["xfecreg"];
                    tipopago.xfecmod = (string)dr["xfecmod"];
                    tipopago.codusuario = (string)dr["codusuario"];
                    Lista_TipoPago.Add(tipopago);
                }
                return Lista_TipoPago;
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
        //lista combo
        public List<TipoPago_E> ListaCombo()
        {
            try
            {
                dr = objDA.Ejecutar_Reader("usp_tipopago_combo");
                Lista_TipoPago = new List<TipoPago_E>();
                while (dr.Read())
                {
                    TipoPago_E TipoPago = new TipoPago_E();
                    TipoPago.codtipopago = (string)dr["codtipopago"];
                    TipoPago.descripcionTipoPago = (string)dr["descripcionTipoPago"];
                    
                    Lista_TipoPago.Add(TipoPago);
                }
                return Lista_TipoPago;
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
 
