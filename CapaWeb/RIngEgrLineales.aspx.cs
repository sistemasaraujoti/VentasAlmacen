using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Data;
using System.Web.Services;
using Microsoft.Reporting.WebForms;

namespace CapaWeb
{
    public partial class RIngEgrLineales : System.Web.UI.Page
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
                } while (año > año2 - 10);
            }
        }

        protected void lnkconsultaringresosegresos_Click(object sender, EventArgs e)
        {
            DocumentoCompraCabecera_E obj = new DocumentoCompraCabecera_E();
            obj.año = ddlaño.SelectedItem.ToString();
            List<DocumentoCompraCabecera_E> lista = new List<DocumentoCompraCabecera_E>();
            lista = DocumentoCompraCabecera_R.ListaGraficoLineal(obj);

            RptImpInforme.Reset();

            //instancia cabecera
            ReportDataSource rdscomprasmensua = new ReportDataSource("usp_Reporte_Ingresos_Egresos_Graficos_Lineales", lista);
            //instancia empresa
            RptImpInforme.LocalReport.DataSources.Add(rdscomprasmensua);

            RptImpInforme.LocalReport.ReportPath = "RptInformeIngresosEgresosLineales.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("año",ddlaño.SelectedItem.ToString()),


                };
            RptImpInforme.LocalReport.SetParameters(parametros);
            RptImpInforme.LocalReport.Refresh();
        }
    }
}