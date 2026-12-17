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
    public partial class RVanual : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //String Year = DateTime.Now.Year.ToString();
                lblaño.Text = DateTime.Now.Year.ToString();
                txtnumeroaños.Text = "5";
                
            }
        }

        protected void lnkverinforme_Click(object sender, EventArgs e)
        {
            CargarInforme();
        }
        private void CargarInforme()
        {
            int año = int.Parse(lblaño.Text.Trim());
            int cantidad = int.Parse(txtnumeroaños.Text.Trim());
            DocumentoVentaCabecera_E obj = new DocumentoVentaCabecera_E();
            obj.xaño = año;
            obj.xaño2 = año;
            obj.cantidadAños = cantidad;
            List<DocumentoVentaCabecera_E> lista = new List<DocumentoVentaCabecera_E>();
            lista = DocumentoVentaCabecera_R.ListaVentasAnual(obj);
            RptImpInforme.Reset();

            //instancia cabecera
            ReportDataSource rdscomprasanual = new ReportDataSource("usp_Reporte_Anual_Ventas", lista);
            //instancia empresa
            RptImpInforme.LocalReport.DataSources.Add(rdscomprasanual);

            RptImpInforme.LocalReport.ReportPath = "RptInformeVentasAnual.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("xaño",lblaño.Text.Trim()),
                    new ReportParameter("xaño2",lblaño.Text.Trim()),
                    new ReportParameter("cantidadAños",txtnumeroaños.Text.Trim()),

                };
            RptImpInforme.LocalReport.SetParameters(parametros);
            RptImpInforme.LocalReport.Refresh();
        }
    }
}