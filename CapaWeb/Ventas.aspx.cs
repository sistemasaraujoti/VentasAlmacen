using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using CapaEntidades;
using CapaReglas;
using Newtonsoft.Json.Linq;

namespace CapaWeb
{
    public partial class Ventas1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtfechaventa.Text = fechacompra.ToString("MM/dd/yyyy");
                //lista tipo de documentos
                List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
                lista = TipoDocumento_R.COMBO();
                ddldocumento.DataSource = lista;
                ddldocumento.DataTextField = "descripciondocumento";
                ddldocumento.DataValueField = "codocumento";
                ddldocumento.DataBind();

                //listar tipopago
                List<TipoPago_E> lista2 = new List<TipoPago_E>();
                lista2 = TipoPago_R.ListaCombo();
                ddltipopago.DataSource = lista2;
                ddltipopago.DataTextField = "descripciontipopago";
                ddltipopago.DataValueField = "codtipopago";
                ddltipopago.DataBind();

                txtproductoventafiltro.Focus();
            }


        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string SeriePorCodigoDocumento(string codocumento)
        {
            SerieCorrelativo_E obj = new SerieCorrelativo_E();
            obj.codocumento = codocumento;
            List<SerieCorrelativo_E> lista = new List<SerieCorrelativo_E>();
            lista = SerieCorrelativo_R.SeriePorDocumento(obj);
            var record = (from u in lista select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }


        }

        //genera serie correlativo
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string GeneraSerieCorrelativo(string codocumento, string numero_serie,string codlocal)
        {
            SerieCorrelativo_E obj = new SerieCorrelativo_E();
            obj.codocumento = codocumento;
            obj.numero_serie = numero_serie;
            obj.codlocal = codlocal;
            List<SerieCorrelativo_E> lista = new List<SerieCorrelativo_E>();
            lista = SerieCorrelativo_R.GenereSerieCorrelativo(obj);
            var record = (from u in lista select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }


        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaProductoPorCodigoVentas(string codProducto)
        {
            productos_E obj = new productos_E();
            obj.codproducto = codProducto;
            List<productos_E> listaproducto = new List<productos_E>();
            listaproducto = productos_R.ListaPorCodigoVenta(obj);
            var record = (from u in listaproducto select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ConsultaStockDisponible(string codProducto)
        {
            AlmacenDetalle_E obj = new AlmacenDetalle_E();
            obj.codproducto = codProducto;
            List<AlmacenDetalle_E> listaproducto = new List<AlmacenDetalle_E>();
            listaproducto = AlmacenDetalle_R.ConsultaStockProducto(obj);
            var record = (from u in listaproducto select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }

        //guardar cabecera de venta

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static void GuardarDocumentoCabecera(DocumentoVentaCabecera_E obj)
        {
            DocumentoVentaCabecera_R.Agregar(obj);
        }
        //guardar detalle de compra
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static void GuardarDocumentoDetalle(DocumentoVentaDetalle_E obj)
        {
            DocumentoVentaDetalle_R.Agregar(obj);
        }
        //seleccion empresa impresion
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ConsultaEmpresa()
        {
           
            List<empresa_E> listaempresa = new List<empresa_E>();
            listaempresa = empresa_R.Lista();
            var record = (from u in listaempresa select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }
        //seleccion cabecera venta
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaDocumentoCabeceraVentaSeleccionar(string codocumento, string numero_serie, string numero_documento, string codlocal)
        {
            DocumentoVentaCabecera_E obj = new DocumentoVentaCabecera_E();
            obj.codocumento = codocumento;
            obj.numero_serie = numero_serie;
            obj.numero_documento = numero_documento;
            obj.codlocal = codlocal;
            List<DocumentoVentaCabecera_E> listadocumentocabecera = new List<DocumentoVentaCabecera_E>();
            listadocumentocabecera = DocumentoVentaCabecera_R.ListaDocumentoCabeceraVentaSeleccionar(obj);
            var record = (from u in listadocumentocabecera select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }

        //seleccionar detalle venta
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaDocumentoDetalleVentaSeleccionar(string numero_serie, string numero_documento, string codocumento, string codlocal)
        {
            DocumentoVentaDetalle_E obj = new DocumentoVentaDetalle_E();
            obj.codocumento = codocumento;
            obj.numero_serie = numero_serie;
            obj.numero_documento = numero_documento;
            obj.codlocal = codlocal;
            List<DocumentoVentaDetalle_E> listadocumentodetalle = new List<DocumentoVentaDetalle_E>();
            listadocumentodetalle = DocumentoVentaDetalle_R.ListaDocumentoDetalleVentaSeleccionar(obj);
            var record = (from u in listadocumentodetalle select u).FirstOrDefault();
            if (record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }

    }
}