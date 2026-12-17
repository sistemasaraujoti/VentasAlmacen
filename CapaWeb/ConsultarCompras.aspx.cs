using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
using System.Text;
using System.Web.Services;
using Newtonsoft.Json.Linq;


namespace CapaWeb
{
    public partial class ConsultarCompras : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtdesde.Text = fechacompra.ToString("MM/dd/yyyy");
                txthasta.Text = fechacompra.ToString("MM/dd/yyyy");
                CargarCompras();
            }
        }

        protected void lnkconsultarcompras_Click(object sender, EventArgs e)
        {
            CargarCompras();
        }
        private void CargarCompras()
        {

            string fechainicio = txtdesde.Text.Trim();
            string fechafin = txthasta.Text.Trim();

            lblcompras.Text = "Desde: " + fechainicio.Substring(3, 2) + "/" + fechainicio.Substring(0, 2) + "/" + fechainicio.Substring(6, 4)
                + " Hasta: " + fechafin.Substring(3, 2) + "/" + fechafin.Substring(0, 2) + "/" + fechafin.Substring(6, 4);

            lblcompra.Text= "COMPRAS EFECTUADAS DESDE: " + fechainicio.Substring(3, 2) + "/" + fechainicio.Substring(0, 2) + "/" + fechainicio.Substring(6, 4)
                + " HASTA: " + fechafin.Substring(3, 2) + "/" + fechafin.Substring(0, 2) + "/" + fechafin.Substring(6, 4);


            DocumentoCompraCabecera_E obj = new DocumentoCompraCabecera_E();
            obj.fechainicio= fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2);
            obj.fechafin= fechafin.Substring(6, 4) + fechafin.Substring(0, 2) + fechafin.Substring(3, 2);

            List<DocumentoCompraCabecera_E> lista = new List<DocumentoCompraCabecera_E>();
            lista = DocumentoCompraCabecera_R.ListaConsultaPorFechas(obj);
            StringBuilder html = new StringBuilder();
            StringBuilder html2 = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + (i + 1).ToString() + "</td>");
               
                html.Append("<td>" + lista[i].sfec_emision.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html.Append("<td > <a data-toggle='modal' href='#modalConsultarCompras' class='use-address'><span>" + lista[i].numero_documento.Substring(0,14) + "</span><span style='color: white'>"+ lista[i].numero_documento.Substring(17, 2) + "</span><span style='color: white'>"+ lista[i].ruc+ "</span></a></td>");
                html.Append("<td>" + lista[i].razonsocial.ToString() + "</td>");
                html.Append("<td>" + lista[i].ruc.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionTipoPago.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].importe.ToString("N2") + "</td>");
                html.Append("<td style='display:none'>" + lista[i].subtotal.ToString("N2") + "</td>");
                html.Append("<td style='display:none'>" + lista[i].igv.ToString("N2") + "</td>");
                html.Append("<td>" + lista[i].estado.ToString() + "</td>");
                html.Append("</tr>");
                //segunda tabla oculta

                html2.Append("<tr>");
                html2.Append("<td>" + (i + 1).ToString() + "</td>");
                html2.Append("<td>" + lista[i].sfec_emision.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html2.Append("<td>" + lista[i].numero_documento.Substring(0,14).ToString() + "</td>");
                html2.Append("<td>" + lista[i].razonsocial.ToString() + "</td>");
                html2.Append("<td>" + lista[i].ruc.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionTipoPago.ToString() + "</td>");
                html2.Append("<td style='text-align:center'>" + lista[i].importe.ToString("N2") + "</td>");
                html2.Append("<td>" + lista[i].estado.ToString() + "</td>");
                html2.Append("</tr>");

            }
            PlaceHoldercompras.Controls.Add(new Literal { Text = html.ToString() });
            PlaceHolderComprasDos.Controls.Add(new Literal { Text = html2.ToString() });
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaProveedorPorRuc(string ruc)
        {
            proveedores_E obj = new proveedores_E();
            obj.ruc = ruc.ToString();
            List<proveedores_E> listaproveedor = new List<proveedores_E>();
            listaproveedor = proveedores_R.ListaPorCodigo(obj);
            var record = (from u in listaproveedor select u).FirstOrDefault();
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
        public static string ListaCompraDetalle(DocumentoCompraDetalle_E obj)
        {
            List<DocumentoCompraDetalle_E> lista = new List<DocumentoCompraDetalle_E>();
            lista = DocumentoCompraDetalle_R.ListaDetallePorCodigo(obj);
            string strserialize = Newtonsoft.Json.JsonConvert.SerializeObject(lista);
            return strserialize.ToString();
        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaCompraCabecera(DocumentoCompraCabecera_E obj)
        {
            List<DocumentoCompraCabecera_E> lista = new List<DocumentoCompraCabecera_E>();
            lista = DocumentoCompraCabecera_R.ListaCompraCabecera(obj);
            string strserialize = Newtonsoft.Json.JsonConvert.SerializeObject(lista);
            return strserialize.ToString();
        }

    }
}