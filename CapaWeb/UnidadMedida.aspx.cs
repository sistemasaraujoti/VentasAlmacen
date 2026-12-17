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
    public partial class UnidadMedida : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarUnidadMedida();
                ListaComboEstado();
            }
        }

        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoUnidadMedida()
        {
            List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
            lista = UnidadMedida_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }
        private void ListarUnidadMedida()
        {
            List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
            lista = UnidadMedida_R.ListaUnidadMedida();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codunidad.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionunidadmedida.ToString() + "</td>");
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
                //html.Append("<td  class='boton icon-editar' data-toggle='modal' data-target='#modal-editar'></td>");
                html.Append("</tr>");
            }
            PlaceHolderUnidadMedida.Controls.Add(new Literal { Text = html.ToString() });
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

        protected void btnaddunidadmedida_Click(object sender, EventArgs e)
        {
            if (txtnombreunidadmedida.Text != "" && ddlestado.SelectedIndex > 0)
            {
                UnidadMedida_E obj = new UnidadMedida_E();
                obj.codunidad = txtcodigounidadmedidanuevo.Text.Trim();
                obj.descripcionunidadmedida = txtnombreunidadmedida.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                UnidadMedida_R.Agregar(obj);
                ListarUnidadMedida();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombreunidadmedida.Text = "";
                ddlestado.SelectedIndex = 0;

                List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
                lista = UnidadMedida_R.ListaNuevo();
                lblcodigounidadmedidanuevo.Text = lista[0].codunidad.ToString();
                txtcodigounidadmedidanuevo.Text = lista[0].codunidad.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarUnidadMedida();
                txtnombreunidadmedida.Text = "";
                ddlestado.SelectedIndex = 0;

                List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
                lista = UnidadMedida_R.ListaNuevo();
                lblcodigounidadmedidanuevo.Text = lista[0].codunidad.ToString();
                txtcodigounidadmedidanuevo.Text = lista[0].codunidad.ToString();
                lblfecharegistrounidadmedida.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        protected void btneditunidadmedida_Click(object sender, EventArgs e)
        {
            if (txtnombreunidadmedidaeditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {
                UnidadMedida_E obj = new UnidadMedida_E();
                obj.codunidad = txtunidadmedidaeditar.Text.Trim();
                obj.descripcionunidadmedida = txtnombreunidadmedidaeditar.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = null;
                obj.fecmod = DateTime.Now;

                List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
                lista = UnidadMedida_R.ListaEditarUnidadMedida(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                lblcodunidadeditar.Text = lista[0].codunidad.ToString();
                txtunidadmedidaeditar.Text = lista[0].codunidad.ToString();
                txtnombreunidadmedidaeditar.Text = lista[0].descripcionunidadmedida.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarUnidadMedida();


            }
            else
            {
                string codunidad = txtunidadmedidaeditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                UnidadMedida_E obj = new UnidadMedida_E();
                obj.codunidad = codunidad;
                List<UnidadMedida_E> lista = new List<UnidadMedida_E>();
                lista = UnidadMedida_R.ListaPorCodigo(obj);
                lblcodunidadeditar.Text = lista[0].codunidad.ToString();
                txtunidadmedidaeditar.Text = lista[0].codunidad.ToString();
                txtnombreunidadmedidaeditar.Text = lista[0].descripcionunidadmedida.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarUnidadMedida();

            }
        }
    }
}