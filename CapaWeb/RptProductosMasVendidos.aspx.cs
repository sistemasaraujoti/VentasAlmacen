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
    public partial class RptProductosMasVendidos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtdesde.Text = fechacompra.ToString("MM/dd/yyyy");
                txthasta.Text = fechacompra.ToString("MM/dd/yyyy");
                
            }
        }

        protected void lnkconsultarPRODUCTOS_Click(object sender, EventArgs e)
        {
            string fechainicio = txtdesde.Text.Trim();
            string fechafin = txthasta.Text.Trim();

            DocumentoVentaDetalle_E obj = new DocumentoVentaDetalle_E();
            obj.fechainicio = fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2);
            obj.fechafin = fechafin.Substring(6, 4) + fechafin.Substring(0, 2) + fechafin.Substring(3, 2);

            List<DocumentoVentaDetalle_E> lista = new List<DocumentoVentaDetalle_E>();
            lista = DocumentoVentaDetalle_R.ListaReporteProductosMasVendidos(obj);
            RptImpInforme.Reset();

            //instancia cabecera
            ReportDataSource rdsproductos = new ReportDataSource("usp_Reporte_producto_mas_vendido", lista);
            //instancia empresa
            RptImpInforme.LocalReport.DataSources.Add(rdsproductos);

            RptImpInforme.LocalReport.ReportPath = "RptInformeProductosMasVendidos.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("fechainicio",fechainicio.Substring(6, 4) + fechainicio.Substring(0, 2) + fechainicio.Substring(3, 2)),
                    new ReportParameter("fechafin",fechafin.Substring(6, 4) + fechafin.Substring(0, 2) + fechafin.Substring(3, 2)),
                   

                };
            RptImpInforme.LocalReport.SetParameters(parametros);
            RptImpInforme.LocalReport.Refresh();
        }
    }
}