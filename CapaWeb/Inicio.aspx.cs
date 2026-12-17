using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web.Services;
using CapaEntidades;
using CapaReglas;
using Newtonsoft.Json.Linq;
using System.Text;
using BarcodeLib;

namespace CapaWeb
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Inventario_E> lista = new List<Inventario_E>();
                lista = Inventario_R.GenerarInventarioDiario();
                //lblfecha.Text = DateTime.Today.ToShortDateString();

                string Num_Mes = DateTime.Now.Month.ToString();
                string xaño = DateTime.Now.Year.ToString();

                DocumentoCompraCabecera_E objx = new DocumentoCompraCabecera_E();
                objx.año = xaño;
                objx.mes= Convert.ToInt32(Num_Mes);
                List<DocumentoCompraCabecera_E> listadash = new List<DocumentoCompraCabecera_E>();
                listadash = DocumentoCompraCabecera_R.ListaComprbantesComprasVentas(objx);
                lblventasx.Text = listadash[0].totales.ToString();
                lblcomprasx.Text= listadash[1].totales.ToString();

                DocumentoCompraCabecera_E objCompras = new DocumentoCompraCabecera_E();
                objCompras.mes = Convert.ToInt32( Num_Mes);
                List<DocumentoCompraCabecera_E> listaDashbpardCompras = new List<DocumentoCompraCabecera_E>();
                listaDashbpardCompras = DocumentoCompraCabecera_R.DashboardCompras(objCompras);

                lblcompras.Text = listaDashbpardCompras[Convert.ToInt32(Num_Mes) - 1].monto.ToString("N2");
                
                //////////////////////////AQUI ABAJO DASHBOARD VENTAS////////////////////////////////////////////
                DocumentoVentaCabecera_E objVentas = new DocumentoVentaCabecera_E();
                objVentas.mes = Convert.ToInt32(Num_Mes);
                List<DocumentoVentaCabecera_E> listaDashboardVentas = new List<DocumentoVentaCabecera_E>();
                listaDashboardVentas = DocumentoVentaCabecera_R.DashboardVentas(objVentas);

                lblventas.Text= listaDashboardVentas[Convert.ToInt32(Num_Mes) - 1].monto.ToString("N2");
                //string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(8);
                DateTime año = DateTime.Now;
                string añox = año.Year.ToString();
                //html cabecera compra
                StringBuilder html = new StringBuilder();
                //html cabecera venta
                StringBuilder htmlV = new StringBuilder();
                //string Num_Mes = DateTime.Now.Month.ToString();
                double porcentaje=0;
                double porcentajeV = 0;
                decimal total=0;
                decimal totalV = 0;
                for (int i = 1; i <= Convert.ToInt32(Num_Mes); i++)
                {
                    ////////////////////COMPRAS DASHBOARD///////////////////
                    string NombreMes = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Convert.ToInt32(i));
                    html.Append("<tr>");
                    html.Append("<td>" + añox + "</td>");
                    html.Append("<td>" + NombreMes.ToUpper() + "</td>");

                    //html.Append("<td>S/." + Math.Round(listaDashbpardCompras[i - 1].monto,2).ToString() + "</td>");
                    html.Append("<td>S/." + String.Format("{0:#,###,###.##}", listaDashbpardCompras[i - 1].monto.ToString("N2")) + "</td>");
                    //String.Format("{0:#,###,###.##}",  Math.Round(listaDashbpardCompras[i - 1].monto,2)) 
                    html.Append("<td>" + listaDashbpardCompras[i - 1].porcentaje.ToString("N2") + "%</td>");
                    html.Append("<td>");
                    html.Append("<div class='progress progress-xs'>");
                    html.Append("<div class='progress-bar progress-bar-danger' style='width:"+ listaDashbpardCompras[i - 1].porcentaje.ToString("N0")+"% '></div>");
                    html.Append("</div>");
                    html.Append("</td>");
                    html.Append("</tr>");
                    porcentaje = porcentaje + listaDashbpardCompras[i - 1].porcentaje;
                    total = total + listaDashbpardCompras[i - 1].monto;
                    if (i == Convert.ToInt32(Num_Mes))
                    {
                        html.Append("<tr>");
                        html.Append("<td></td>");
                       
                        html.Append("<td><strong>TOTAL:</strong></td>");
                        //String.Format("{0:#,###,###.##}",  Math.Round(total,2)) 
                        html.Append("<td><strong>S/." + String.Format("{0:#,###,###.##}", total.ToString("N2") + "</strong></td>"));
                        
                        html.Append("<td><strong>" + porcentaje.ToString("N0") + "%</strong></td>");
                          
                        html.Append("<td>");
                        html.Append("<div class='progress progress-xs'>");
                        html.Append("<div class='progress-bar bg-success' style='width:100% '></div>");
                        html.Append("</div>");
                        html.Append("</td>");
                      
                        html.Append("</tr>");                       
                    }
                    ////////////////////FIN COMPRAS DASHBOARD///////////////////
                    htmlV.Append("<tr>");
                    htmlV.Append("<td>" + añox + "</td>");
                    htmlV.Append("<td>" + NombreMes.ToUpper() + "</td>");

                    htmlV.Append("<td>S/." + String.Format("{0:#,###,###.##}", listaDashboardVentas[i - 1].monto.ToString("N2")) + "</td>");
                    htmlV.Append("<td>" + listaDashboardVentas[i - 1].porcentaje.ToString("N2") + "%</td>");
                    htmlV.Append("<td>");
                    htmlV.Append("<div class='progress progress-xs'>");
                    htmlV.Append("<div class='progress-bar progress-bar-danger' style='width:" + listaDashboardVentas[i - 1].porcentaje.ToString("N0") + "% '></div>");
                    htmlV.Append("</div>");
                    htmlV.Append("</td>");
                    htmlV.Append("</tr>");
                    porcentajeV = porcentajeV + listaDashboardVentas[i - 1].porcentaje;
                    totalV = totalV + listaDashboardVentas[i - 1].monto;
                    if (i == Convert.ToInt32(Num_Mes))
                    {
                        htmlV.Append("<tr>");
                        htmlV.Append("<td></td>");

                        htmlV.Append("<td><strong>TOTAL:</strong></td>");

                        htmlV.Append("<td><strong>S/." + String.Format("{0:#,###,###.##}", totalV.ToString("N2")) + "</strong></td>");

                        htmlV.Append("<td><strong>" + porcentajeV.ToString("N0") + "%</strong></td>");

                        htmlV.Append("<td>");
                        htmlV.Append("<div class='progress progress-xs'>");
                        htmlV.Append("<div class='progress-bar bg-success' style='width:100% '></div>");
                        htmlV.Append("</div>");
                        htmlV.Append("</td>");

                        htmlV.Append("</tr>");
                    }
                }

                PlaceHolder1.Controls.Add(new Literal { Text = html.ToString() });
                PlaceHolder2.Controls.Add(new Literal { Text = htmlV.ToString() });
            }
        }
    }
}