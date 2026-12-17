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
    public partial class Compras : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtfechacompra.Text = fechacompra.ToString("MM/dd/yyyy");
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
            }
        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaProductoPorCodigo(string codProducto)
        {
            productos_E obj = new productos_E();
            obj.codproducto = codProducto;
            List<productos_E> listaproducto = new List<productos_E>();
            listaproducto = productos_R.ListaPorCodigoCompra(obj);
            var record = (from u in listaproducto select u).FirstOrDefault();
            if(record == null)
            {
                return "";
            }
            else
            {
                var result = JObject.FromObject(record);
                return result.ToString();
            }

        }

        ///////////////////////////////////////////
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaTipoDocumentoIgv()
        {
            List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
            lista = TipoDocumento_R.ListaTipoDocumentoIgv();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();
        }

        //guardar detalle de compra
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static void GuardarDocumentoDetalle(DocumentoCompraDetalle_E obj)
        {
            DocumentoCompraDetalle_R.Agregar(obj);
        }
        //guardar cabecera de compra

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static void GuardarDocumentoCabecera(DocumentoCompraCabecera_E obj)
        {
            DocumentoCompraCabecera_R.Agregar(obj);
        }
    }
}