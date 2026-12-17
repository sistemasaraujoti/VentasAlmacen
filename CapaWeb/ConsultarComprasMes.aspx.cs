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
using System.Globalization;

namespace CapaWeb
{
    public partial class ConsultarComprasMes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string Year = DateTime.Now.Year.ToString();

                int año = int.Parse(Year);

                int año2 = int.Parse(Year);

                do
                {
                    ddlaño.Items.Add(año.ToString());
                    año=año-1;
                } while (año > año2 - 5);

                DateTime fechaActual = DateTime.Now;
                string mes1 = fechaActual.ToString("MMMM").ToUpper();

                CultureInfo cult = new CultureInfo("es-ES", false);
                string format = "MMMM";
                int numeromes = DateTime.ParseExact(mes1, format, cult).Month;

                ddlmes.SelectedValue = numeromes.ToString();

               

                CargarCompras();
            }
        }

        protected void lnkconsultarcompras_Click(object sender, EventArgs e)
        {
            CargarCompras();
        }
        private void CargarCompras()
        {
            lblcompras.Text = "AÑO: " + ddlaño.SelectedItem.ToString() + " -  MES: " + ddlmes.SelectedItem.ToString();

            lblcompra.Text = "COMPRAS EFECTUADAS PERIODO: "+ "AÑO: " + ddlaño.SelectedItem.ToString() + " -  MES: " + ddlmes.SelectedItem.ToString();

            DocumentoCompraCabecera_E obj = new DocumentoCompraCabecera_E();
            obj.año = ddlaño.SelectedValue.ToString();
            obj.xmes = ddlmes.SelectedValue.ToString();

            List<DocumentoCompraCabecera_E> lista = new List<DocumentoCompraCabecera_E>();
            lista = DocumentoCompraCabecera_R.ListaConsultaPorAñoMes(obj);
            StringBuilder html = new StringBuilder();
            StringBuilder html2 = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + (i + 1).ToString() + "</td>");

                html.Append("<td>" + lista[i].sfec_emision.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html.Append("<td > <a data-toggle='modal' href='#modalConsultarCompras' class='use-address'><span>" + lista[i].numero_documento.Substring(0, 14) + "</span><span style='color: white'>" + lista[i].numero_documento.Substring(17, 2) + "</span><span style='color: white'>" + lista[i].ruc + "</span></a></td>");
                html.Append("<td>" + lista[i].razonsocial.ToString() + "</td>");
                html.Append("<td>" + lista[i].ruc.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionTipoPago.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].importe.ToString("N2") + "</td>");
                html.Append("<td style='display:none'>" + lista[i].subtotal.ToString("N2") + "</td>");
                html.Append("<td style='display:none'>" + lista[i].igv.ToString("N2") + "</td>");
                html.Append("<td>" + lista[i].estado.ToString() + "</td>");


                html.Append("</tr>");
                //SEGUNDA TABLA OCULTA PARA LA DESCARGA
                html2.Append("<tr>");
                html2.Append("<td>" + (i + 1).ToString() + "</td>");

                html2.Append("<td>" + lista[i].sfec_emision.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html2.Append("<td > " + lista[i].numero_documento.Substring(0, 14) + "</td>");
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
    }
}