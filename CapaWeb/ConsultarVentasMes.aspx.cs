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
    public partial class ConsultarVentasMes : System.Web.UI.Page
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
                    año = año - 1;
                } while (año > año2 - 5);

                DateTime fechaActual = DateTime.Now;
                string mes1 = fechaActual.ToString("MMMM").ToUpper();

                CultureInfo cult = new CultureInfo("es-ES", false);
                string format = "MMMM";
                int numeromes = DateTime.ParseExact(mes1, format, cult).Month;

                ddlmes.SelectedValue = numeromes.ToString();



                CargarVentas();
            }
        }

        protected void lnkconsultarventas_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }
        private void CargarVentas()
        {
            lblcompras.Text = "AÑO: " + ddlaño.SelectedItem.ToString() + " -  MES: " + ddlmes.SelectedItem.ToString();
            DocumentoVentaCabecera_E obj = new DocumentoVentaCabecera_E();
            obj.año = ddlaño.SelectedValue.ToString();
            obj.xmes = ddlmes.SelectedValue.ToString();

            List<DocumentoVentaCabecera_E> lista = new List<DocumentoVentaCabecera_E>();
            lista = DocumentoVentaCabecera_R.ListaConsultaPorAñoMes(obj);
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