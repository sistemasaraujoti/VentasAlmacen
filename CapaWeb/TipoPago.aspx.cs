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
    public partial class TipoPago : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarTipoPago();
                ListaComboEstado();
            }
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoTipoPago()
        {
            List<TipoPago_E> lista = new List<TipoPago_E>();
            lista = TipoPago_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }
        private void ListarTipoPago()
        {
            List<TipoPago_E> lista = new List<TipoPago_E>();
            lista = TipoPago_R.Lista();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codtipopago.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionTipoPago.ToString() + "</td>");
                if (lista[i].estado == "Activo")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "Inactivo")
                {
                    html.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html.Append("<td>" + lista[i].xfecreg.ToString() + "</td>");
                html.Append("<td>" + lista[i].xfecmod.ToString() + "</td>");
                html.Append("<td>" + lista[i].codusuario.ToString() + "</td>");
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");
                html.Append("</tr>");
            }
            PlaceHoldertipopago.Controls.Add(new Literal { Text = html.ToString() });
        }
        private void ListaComboEstado()
        {
            List<EstadoGeneral_E> lista = new List<EstadoGeneral_E>();
            lista = EstadoGeneral_R.ListaComboEstado();
            ddlestado.DataSource = lista;
            ddlestado.DataTextField = "nombrestado";
            ddlestado.DataValueField = "codestado";
            ddlestado.DataBind();

            ddlestadoeditar.DataSource = lista;
            ddlestadoeditar.DataTextField = "nombrestado";
            ddlestadoeditar.DataValueField = "codestado";
            ddlestadoeditar.DataBind();
        }

        protected void btnaddtipopago_Click(object sender, EventArgs e)
        {
            if (txtnombretipopago.Text != "" && ddlestado.SelectedIndex > 0)
            {
                //List<TipoPago_E> listalmacen = new List<TipoPago_E>();
                //listalmacen = TipoPago_R.Lista();

                TipoPago_E obj = new TipoPago_E();
                //obj.codtipopago = txtcodigotipopagonuevo.Text.Trim();
                obj.descripcionTipoPago = txtnombretipopago.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                TipoPago_R.Agregar(obj);
                ListarTipoPago();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombretipopago.Text = "";
                ddlestado.SelectedIndex = 0;

                List<almacen_E> lista = new List<almacen_E>();
                lista = almacen_R.ListaNuevo();
                lblcodigotipopagonuevo.Text = lista[0].codalmacen.ToString();
                txtcodigotipopagonuevo.Text = lista[0].codalmacen.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarTipoPago();
                txtnombretipopago.Text = "";
                ddlestado.SelectedIndex = 0;

                List<almacen_E> lista = new List<almacen_E>();
                lista = almacen_R.ListaNuevo();
                lblcodigotipopagonuevo.Text = lista[0].codalmacen.ToString();
                txtcodigotipopagonuevo.Text = lista[0].codalmacen.ToString();
                lblfecharegistrotipopago.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        protected void btneditTipoPago_Click(object sender, EventArgs e)
        {
            if (txtnombretipopagoeditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {
                TipoPago_E obj = new TipoPago_E();
                obj.codtipopago = txttipopagoeditar.Text.Trim();
                obj.descripcionTipoPago = txtnombretipopagoeditar.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = null;
                obj.fecmod = DateTime.Now;

                List<TipoPago_E> lista = new List<TipoPago_E>();
                lista = TipoPago_R.ListaEditarTipoPago(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                lblcodtipopagoeditar.Text = lista[0].codtipopago.ToString();
                txttipopagoeditar.Text = lista[0].codtipopago.ToString();
                txtnombretipopagoeditar.Text = lista[0].descripcionTipoPago.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarTipoPago();


            }
            else
            {
                string codtipopago = txttipopagoeditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                TipoPago_E obj = new TipoPago_E();
                obj.codtipopago = codtipopago;
                List<TipoPago_E> lista = new List<TipoPago_E>();
                lista = TipoPago_R.ListaPorCodigo(obj);
                lblcodtipopagoeditar.Text = lista[0].codtipopago.ToString();
                txttipopagoeditar.Text = lista[0].codtipopago.ToString();
                txtnombretipopagoeditar.Text = lista[0].descripcionTipoPago.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarTipoPago();

            }
        }
    }
}