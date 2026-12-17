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
    public partial class RptIngresosEnLinea : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtdesde.Text = fechacompra.ToString("MM/dd/yyyy");


                consultar();
            }
        }

        protected void lnkconsultarIngresos_Click(object sender, EventArgs e)
        {
            consultar();
        }
        private void consultar()
        {
            string fechainicio = txtdesde.Text.Trim();

            DocumentoVentaDetalle_E obj = new DocumentoVentaDetalle_E();
            obj.fechainicio = fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2);

            List<DocumentoVentaDetalle_E> lista = new List<DocumentoVentaDetalle_E>();
            lista = DocumentoVentaDetalle_R.ListaReporteIngresosEnLinea(obj);
            RptImpInforme.Reset();

            //instancia cabecera
            ReportDataSource rdsproductos = new ReportDataSource("usp_Rpt_ingresos_En_Linea", lista);
            //instancia empresa
            RptImpInforme.LocalReport.DataSources.Add(rdsproductos);

            RptImpInforme.LocalReport.ReportPath = "RptInformeIngresosEnLinea.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("fechainicio",fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2)),

                };
            RptImpInforme.LocalReport.SetParameters(parametros);
            RptImpInforme.LocalReport.Refresh();
        }
    }
}