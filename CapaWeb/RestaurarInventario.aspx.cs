using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
using System.Text;

namespace CapaWeb
{
    public partial class RestaurarInventario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime fechacompra = DateTime.Now;
                txtfechaconsulta.Text = fechacompra.ToString("MM/dd/yyyy");

                CargarInventario();
            }

        }

        private void CargarInventario()
        {

            string fechaconsulta = txtfechaconsulta.Text.Trim();

            lblinv.Text ="Inventario al: "+ fechaconsulta.Substring(3, 2) +"/"+ fechaconsulta.Substring(0, 2) +"/"+ fechaconsulta.Substring(6, 4) ;

            lblinventx.Text = "Inventario al: " + fechaconsulta.Substring(3, 2) + "/" + fechaconsulta.Substring(0, 2) + "/" + fechaconsulta.Substring(6, 4);
            Inventario_E obj = new Inventario_E();
            List<Inventario_E> lista = new List<Inventario_E>();
            obj.codinventario = fechaconsulta.Substring(6, 4) + fechaconsulta.Substring(0, 2) + fechaconsulta.Substring(3, 2);
            lista = Inventario_R.ListaPorCodigo(obj);
            StringBuilder html = new StringBuilder();
            StringBuilder html2 = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + (i + 1).ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionproductos.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionmarca.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionunidadmedida.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].stock.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].entradas.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + lista[i].salidas.ToString() + "</td>");
                html.Append("<td style='text-align:center'>" + ((lista[i].stock + lista[i].entradas) - lista[i].salidas).ToString() + "</td>");
                html.Append("</tr>");
                //tabla en excel para descargar
                html2.Append("<tr>");
                html2.Append("<td>" + (i + 1).ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionproductos.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionmarca.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionunidadmedida.ToString() + "</td>");
                html2.Append("<td style='text-align:center'>" + lista[i].stock.ToString() + "</td>");
                html2.Append("<td style='text-align:center'>" + lista[i].entradas.ToString() + "</td>");
                html2.Append("<td style='text-align:center'>" + lista[i].salidas.ToString() + "</td>");
                html2.Append("<td style='text-align:center'>" + ((lista[i].stock + lista[i].entradas) - lista[i].salidas).ToString() + "</td>");
                html2.Append("</tr>");
            }
            PlaceHolderInventario.Controls.Add(new Literal { Text = html.ToString() });
            PlaceHolderInventario2.Controls.Add(new Literal { Text = html2.ToString() });
        }
        protected void lnkconsultarinventario_Click(object sender, EventArgs e)
        {
            CargarInventario();
        }
    }
}