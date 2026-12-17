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
    public partial class RVmensual : System.Web.UI.Page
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

        protected void lnkconsultarventas_Click(object sender, EventArgs e)
        {
            DocumentoVentaCabecera_E obj = new DocumentoVentaCabecera_E();
            obj.año = ddlaño.SelectedItem.ToString();
            List<DocumentoVentaCabecera_E> lista = new List<DocumentoVentaCabecera_E>();
            lista = DocumentoVentaCabecera_R.ListaVentasMensual(obj);

            RptImpInforme.Reset();

            //instancia cabecera
            ReportDataSource rdsventasmensua = new ReportDataSource("usp_Reporte_Mensual_Ventas", lista);
            //instancia empresa
            RptImpInforme.LocalReport.DataSources.Add(rdsventasmensua);

            RptImpInforme.LocalReport.ReportPath = "RptInformeVentasMensual.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("año",ddlaño.SelectedItem.ToString()),


                };
            RptImpInforme.LocalReport.SetParameters(parametros);
            RptImpInforme.LocalReport.Refresh();
        }
    }
}