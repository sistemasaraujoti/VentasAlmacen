using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using CapaEntidades;
using CapaReglas;
using Newtonsoft.Json.Linq;
using System.Text;
using BarcodeLib;

namespace CapaWeb
{
    public partial class Producto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListaCategoriasActivos();
                ListaMarcasActivos();
                ListaUnidadMedidaActivos();
                ListaComboEstado();
                ListaProductos();
            }
        }

        private void ListaProductos()
        {
            List<productos_E> lista = new List<productos_E>();
            lista = productos_R.Lista();
            StringBuilder html = new StringBuilder();
            StringBuilder html2 = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codproducto.ToString() + "</td>");
                
                html.Append("<td>" + lista[i].descripcionproductos.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionmarca.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionunidadmedida.ToString() + "</td>");
                if (lista[i].estado == "A")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "I")
                {
                    html.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html.Append("<td>" + lista[i].unidadesXcodunidad.ToString() + "</td>");
                html.Append("<td>" + lista[i].concentracion.ToString() + "</td>");
                html.Append("<td>" + lista[i].stockminimo.ToString() + "</td>");
                html.Append("<td>" + lista[i].stockmaximo.ToString() + "</td>");
                html.Append("<td> S/. " + lista[i].preciocompra.ToString("N2") + "</td>");
                html.Append("<td> S/. " + lista[i].precioventa.ToString("N2") + "</td>");

                html.Append("<td style='display: none;'>" + lista[i].codbarras.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codmarca.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codcategoria.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codunidad.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codlocal.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].xfecmod.ToString() + "</td>");

                html.Append("<td>" +
                   
                    "<button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i></button>" +
                    "</td>");
                html.Append("<td >" +

                    "<button type='button' class='use-address btn btn-block btn-outline-secondary btn-xs' data-toggle='modal' data-target='#modal-codbarras'><i class='icon-barcode'></i></button>" +
                    "</td>");
                html.Append("</tr>");
                //TABLA SIGUIENTE PARA DESCARGAR
                html2.Append("<tr>");
                html2.Append("<td>" + lista[i].codproducto.ToString() + "</td>");
                   
                html2.Append("<td>" + lista[i].descripcionproductos.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionmarca.ToString() + "</td>");
                html2.Append("<td>" + lista[i].descripcionunidadmedida.ToString() + "</td>");
                if (lista[i].estado == "A")
                {
                    html2.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "I")
                {
                    html2.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html2.Append("<td>" + lista[i].unidadesXcodunidad.ToString() + "</td>");
                html2.Append("<td>" + lista[i].concentracion.ToString() + "</td>");
                html2.Append("<td>" + lista[i].stockminimo.ToString() + "</td>");
                html2.Append("<td>" + lista[i].stockmaximo.ToString() + "</td>");
                html2.Append("<td> S/. " + lista[i].preciocompra.ToString("N2") + "</td>");
                html2.Append("<td> S/. " + lista[i].precioventa.ToString("N2") + "</td>");
                html.Append("</tr>");

            }
            PlaceHolderProductos.Controls.Add(new Literal { Text = html.ToString() });
            PlaceHolderProductos2.Controls.Add(new Literal { Text = html2.ToString() });
        }
        private void ListaComboEstado()
        {
            List<EstadoGeneral_E> lista = new List<EstadoGeneral_E>();
            lista = EstadoGeneral_R.ListaComboEstado();
            ddlestado.DataSource = lista;
            ddlestado.DataTextField = "nombrestado";
            ddlestado.DataValueField = "codestado";
            ddlestado.DataBind();

            ddlestadoEditar.DataSource = lista;
            ddlestadoEditar.DataTextField = "nombrestado";
            ddlestadoEditar.DataValueField = "codestado";
            ddlestadoEditar.DataBind();
        }
        private void ListaCategoriasActivos()
        {
            List<categorias_E> lista = new List<categorias_E>();
            lista = categorias_R.ListaComboActivos();
            ddlcategoria.DataSource = lista;
            ddlcategoria.DataTextField = "descripcioncategoria";
            ddlcategoria.DataValueField = "codcategoria";
            ddlcategoria.DataBind();

            ddlcategoriaEditar.DataSource = lista;
            ddlcategoriaEditar.DataTextField = "descripcioncategoria";
            ddlcategoriaEditar.DataValueField = "codcategoria";
            ddlcategoriaEditar.DataBind();
        }
        private void ListaMarcasActivos()
        {
            List<marcas_E> lista = new List<marcas_E>();
            lista = marcas_R.ListaComboActivos();
            ddlmarca.DataSource = lista;
            ddlmarca.DataTextField = "descripcionmarca";
            ddlmarca.DataValueField = "codmarca";
            ddlmarca.DataBind();

            ddlmarcaEditar.DataSource = lista;
            ddlmarcaEditar.DataTextField = "descripcionmarca";
            ddlmarcaEditar.DataValueField = "codmarca";
            ddlmarcaEditar.DataBind();
        }

        private void ListaUnidadMedidaActivos()
        {
            List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
            lista = UnidadMedida_R.ListaComboActivos();
            ddlunidadmedida.DataSource = lista;
            ddlunidadmedida.DataTextField = "descripcionunidadmedida";
            ddlunidadmedida.DataValueField = "codunidad";
            ddlunidadmedida.DataBind();

            ddlunidadmedidaEditar.DataSource = lista;
            ddlunidadmedidaEditar.DataTextField = "descripcionunidadmedida";
            ddlunidadmedidaEditar.DataValueField = "codunidad";
            ddlunidadmedidaEditar.DataBind();
        }

        protected void btnguardarproducto_Click(object sender, EventArgs e)
        {

            if (txtnombreproducto.Text == "" || txtconcentracionproducto.Text == "" || ddlestado.SelectedIndex == 0
                || ddlcategoria.SelectedIndex == 0 || ddlmarca.SelectedIndex == 0 || ddlunidadmedida.SelectedIndex == 0
                || txtunidadesproducto.Text == "" || txtpreciocompra.Text == "" || txtprecioventa.Text == ""
                || txtstockminimo.Text == "" || txtstockmaximo.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mWarning", "mWarning();", true);
            }
            else
            {
                productos_E obj = new productos_E();
                obj.codbarras = txtcodbarrasproducto.Text.Trim();
                obj.descripcionproductos = txtnombreproducto.Text.Trim();
                obj.concentracion = txtconcentracionproducto.Text.Trim();
                obj.codmarca = ddlmarca.SelectedValue.ToString();
                obj.codcategoria = ddlcategoria.SelectedValue.ToString();
                obj.codunidad = ddlunidadmedida.SelectedValue.ToString();
                obj.unidadesXcodunidad = Int32.Parse(txtunidadesproducto.Text.Trim());
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.stockminimo = Int32.Parse(txtstockminimo.Text.Trim());
                obj.stockmaximo = Int32.Parse(txtstockmaximo.Text.Trim());
                obj.preciocompra = decimal.Parse(txtpreciocompra.Text.Trim());
                obj.precioventa = decimal.Parse(txtprecioventa.Text.Trim());
                obj.codlocal = Session["codlocal"].ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                productos_R.Agregar(obj);
                txtcodbarrasproducto.Text = "";
                txtnombreproducto.Text = "";
                txtconcentracionproducto.Text = "";
                ddlmarca.SelectedIndex = 0;
                ddlcategoria.SelectedIndex = 0;
                ddlunidadmedida.SelectedIndex = 0;
                txtunidadesproducto.Text = "";
                ddlestado.SelectedIndex = 0;
                txtstockminimo.Text = "";
                txtstockmaximo.Text = "";
                txtpreciocompra.Text = "";
                txtprecioventa.Text = "";
                txtnombreproducto.Focus();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                //ListaProductos();


            }
            ListaProductos();
        }

        protected void btneditproducto_Click(object sender, EventArgs e)
        {
            if (txtnombreproductoEditar.Text == "" || txtconcentracionproductoEditar.Text == "" || ddlestadoEditar.SelectedIndex == 0
                || ddlcategoriaEditar.SelectedIndex == 0 || ddlmarcaEditar.SelectedIndex == 0 || ddlunidadmedidaEditar.SelectedIndex == 0
                || txtunidadesproductoEditar.Text == "" || txtpreciocompraEditar.Text == "" || txtprecioventaEditar.Text == ""
                || txtstockminimoEditar.Text == "" || txtstockmaximoEditar.Text == "" )
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListaProductos();
            }
            else
            {
                productos_E obj = new productos_E();
                obj.codproducto = txtcodproductoeditar.Text.Trim();
                obj.codbarras = txtcodbarraseditar.Text.Trim();
                obj.descripcionproductos = txtnombreproductoEditar.Text.Trim();
                obj.concentracion = txtconcentracionproductoEditar.Text.Trim();
                obj.codmarca = ddlmarcaEditar.SelectedValue.ToString();
                obj.codcategoria = ddlcategoriaEditar.SelectedValue.ToString();
                obj.codunidad = ddlunidadmedidaEditar.SelectedValue.ToString();
                obj.unidadesXcodunidad = Int32.Parse(txtunidadesproductoEditar.Text.Trim());
                obj.estado = ddlestadoEditar.SelectedValue.ToString();
                obj.stockminimo = Int32.Parse(txtstockminimoEditar.Text.Trim());
                obj.stockmaximo = Int32.Parse(txtstockmaximoEditar.Text.Trim());
                obj.preciocompra = decimal.Parse(txtpreciocompraEditar.Text.Trim());
                obj.precioventa = decimal.Parse(txtprecioventaEditar.Text.Trim());
                obj.codlocal = Session["codlocal"].ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                List<productos_E> lista = new List<productos_E>();
                lista = productos_R.ListaEditar(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);

                txtcodproductoeditar.Text = lista[0].codproducto.ToString();
                txtcodbarraseditar.Text = lista[0].codbarras.ToString();
                txtnombreproductoEditar.Text= lista[0].descripcionproductos.ToString();
                txtconcentracionproductoEditar.Text= lista[0].concentracion.ToString();
                ddlmarcaEditar.SelectedValue= lista[0].codmarca.ToString();
                ddlcategoriaEditar.SelectedValue= lista[0].codcategoria.ToString();
                ddlunidadmedidaEditar.SelectedValue= lista[0].codunidad.ToString();
                txtunidadesproductoEditar.Text= lista[0].unidadesXcodunidad.ToString();
                ddlestadoEditar.SelectedValue= lista[0].estado.ToString();
                txtstockminimoEditar.Text= lista[0].stockminimo.ToString();
                txtstockmaximoEditar.Text= lista[0].stockmaximo.ToString();
                txtpreciocompraEditar.Text= lista[0].preciocompra.ToString("N2");
                txtprecioventaEditar.Text= lista[0].precioventa.ToString("N2");

                ListaProductos();
            }
        }
    }
}