using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using CapaEntidades;
using CapaReglas;
using QRCoder;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Data;
using System.Web.Services;

namespace CapaWeb
{
    public partial class RptImprimirComprobante : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                btninforme.Focus();
            }
        }

       
        protected void btninforme_Click(object sender, EventArgs e)
        {
            string codocumento, numero_serie, numero_documento, codlocal;
            codocumento = txtcodocumento.Text.Trim();
            numero_serie = txtnumeroserie.Text.Trim();
            numero_documento = txtnumerocorrelativo.Text.Trim();
            codlocal = txtcodlocal.Text.Trim();
            //lista para cargar empresa
            List<empresa_E> listaempresa = new List<empresa_E>();
            listaempresa = empresa_R.Lista();
            //lista para cargar cabecera
            List<DocumentoVentaCabecera_E> listacabecera = new List<DocumentoVentaCabecera_E>();
            DocumentoVentaCabecera_E objDVC = new DocumentoVentaCabecera_E();
            objDVC.codocumento = codocumento;
            objDVC.numero_serie = numero_serie;
            objDVC.numero_documento = numero_documento;
            objDVC.codlocal = codlocal;
            listacabecera = DocumentoVentaCabecera_R.ListaDocumentoCabeceraVentaSeleccionar(objDVC);
            //lista para cargar detalle
            List<DocumentoVentaDetalle_E> listadetalle = new List<DocumentoVentaDetalle_E>();
            DocumentoVentaDetalle_E objDVD = new DocumentoVentaDetalle_E();
            objDVD.codocumento = codocumento;
            objDVD.numero_serie = numero_serie;
            objDVD.numero_documento = numero_documento;
            objDVD.codlocal = codlocal;
            listadetalle = DocumentoVentaDetalle_R.ListaDocumentoDetalleVentaSeleccionar(objDVD);

            //resetear reportviewer(unico)
            RptImpComprobante.Reset();

            //instancia cabecera
            ReportDataSource rdsCab = new ReportDataSource("usp_DocumentoVentaCabecera_seleccionar", listacabecera);
            //instancia empresa
            ReportDataSource rdsEmp = new ReportDataSource("usp_empresa_cabecera", listaempresa);
            //instancia cabecera
            ReportDataSource rdsDet = new ReportDataSource("usp_DocumentoVentaDetalle_seleccionar", listadetalle);

            string cadena = "";

            //cadena = cadena + listaempresa[0].direccion + "\r\n";
            cadena = cadena + "R.U.C Razon Social: " + listaempresa[0].ruc + "\r\n";
            //cadena = cadena + "EMAIL: " + listaempresa[0].correo + "\r\n";
            cadena = cadena + listacabecera[0].descripcionDocumento + " : " + listacabecera[0].numero_serie + "-" + listacabecera[0].numero_documento + "\r\n";
            cadena = cadena + "IGV: " + listacabecera[0].igv.ToString("N2") + "\r\n";
            cadena = cadena + "IMPORTE: " + listacabecera[0].importe.ToString("N2") + "\r\n";
            cadena = cadena + "FECHA EMISION: " + listacabecera[0].xfec_emision.ToString() + "\r\n";
            cadena = cadena + "DNI Cliente: " + listacabecera[0].ruc;
            //cadena = cadena + "TIPO DE PAGO: " + listacabecera[0].descripcionTipoPago + "\r\n";



            //agregar QR cabecera venta
            RptImpComprobante.LocalReport.EnableExternalImages = true;
            QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
            QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(cadena, QRCodeGenerator.ECCLevel.Q);
            QRCode qRCode = new QRCode(qRCodeData);
            Bitmap bmp = qRCode.GetGraphic(7);

            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Bmp);
                VentasAlmacenDataSet ventasAlmacenDataSet = new VentasAlmacenDataSet();
                VentasAlmacenDataSet.QRCodeRow qRCodeRow = ventasAlmacenDataSet.QRCode.NewQRCodeRow();
                qRCodeRow.Image = ms.ToArray();
                ventasAlmacenDataSet.QRCode.AddQRCodeRow(qRCodeRow);

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "QRreportData";
                reportDataSource.Value = ventasAlmacenDataSet.QRCode;
                RptImpComprobante.LocalReport.DataSources.Clear();
                RptImpComprobante.LocalReport.DataSources.Add(reportDataSource);
                RptImpComprobante.LocalReport.Refresh();
            }
            //fin agregar QR a cabecera

            //añade cabecera
            RptImpComprobante.LocalReport.DataSources.Add(rdsCab);
            //añade empresa
            RptImpComprobante.LocalReport.DataSources.Add(rdsEmp);
            //añade detalle
            RptImpComprobante.LocalReport.DataSources.Add(rdsDet);

            //asignar reporte (unico)
            RptImpComprobante.LocalReport.ReportPath = "RptImprimirComprobante.rdlc";

            ReportParameter[] parametros = new ReportParameter[] {
                    new ReportParameter("codocumento",codocumento),
                    new ReportParameter("numero_serie",numero_serie),
                    new ReportParameter("numero_documento",numero_documento),
                    new ReportParameter("codlocal",codlocal)
                };
            RptImpComprobante.LocalReport.SetParameters(parametros);
            RptImpComprobante.LocalReport.Refresh();
        }
    }
    
}