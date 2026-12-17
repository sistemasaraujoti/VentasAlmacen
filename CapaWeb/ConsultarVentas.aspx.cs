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
    public partial class ConsultarVentas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtdesde.Text = fechacompra.ToString("MM/dd/yyyy");
                txthasta.Text = fechacompra.ToString("MM/dd/yyyy");
                CargarVentas();
            }
        }

        protected void lnkconsultarventas_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }
        private void CargarVentas()
        {
            string fechainicio = txtdesde.Text.Trim();
            string fechafin = txthasta.Text.Trim();

            lblcompras.Text = "Desde: " + fechainicio.Substring(3, 2) + "/" + fechainicio.Substring(0, 2) + "/" + fechainicio.Substring(6, 4)
                + " Hasta: " + fechafin.Substring(3, 2) + "/" + fechafin.Substring(0, 2) + "/" + fechafin.Substring(6, 4);

            DocumentoVentaCabecera_E obj = new DocumentoVentaCabecera_E();
            obj.fechainicio = fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2);
            obj.fechafin = fechafin.Substring(6, 4) + fechafin.Substring(0, 2) + fechafin.Substring(3, 2);

            List<DocumentoVentaCabecera_E> lista = new List<DocumentoVentaCabecera_E>();
            lista = DocumentoVentaCabecera_R.ListaConsultaPorFechas(obj);
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + (i + 1).ToString() + "</td>");
                html.Append("<td>" + lista[i].sfec_emision.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html.Append("<td > <a href='RptImprimirComprobante.aspx' target='_blank' class='use-address'><span class='SerieDoc'>" + lista[i].numero_documento.Substring(0, 14) + "</span><span style='color: white' class='NumDoc'>" + lista[i].numero_documento.Substring(17, 2) + "</span><span style='color: white' class='CodLocal'>" + lista[i].numero_documento.Substring(22, 2) + "</span></a></td>");
                html.Append("<td>" + lista[i].razonsocial.ToString().ToUpper() + "</td>");
                html.Append("<td>" + lista[i].usuario.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionTipoPago.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].importe.ToString("N2") + "</td>");
                html.Append("<td>" + lista[i].estado.ToString() + "</td>");


                html.Append("</tr>");
            }
            PlaceHoldercompras.Controls.Add(new Literal { Text = html.ToString() });
        }
    }
}