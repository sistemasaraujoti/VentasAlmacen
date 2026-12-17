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

namespace CapaWeb
{
    public partial class Marca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarMarcas();
                ListaComboEstado();
            }
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoMarca()
        {
            List<marcas_E> lista = new List<marcas_E>();
            lista = marcas_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }

        private void ListarMarcas()
        {
            List<marcas_E> lista = new List<marcas_E>();
            lista = marcas_R.ListaMarcas();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codmarca.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionmarca.ToString() + "</td>");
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
            PlaceHolderMarcas.Controls.Add(new Literal { Text = html.ToString() });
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

        protected void btnaddmarca_Click(object sender, EventArgs e)
        {
            if (txtnombremarca.Text != "" && ddlestado.SelectedIndex > 0)
            {
                marcas_E obj = new marcas_E();
                obj.codmarca = txtcodigomarcanuevo.Text.Trim();
                obj.descripcionmarca = txtnombremarca.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                marcas_R.Agregar(obj);
                ListarMarcas();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombremarca.Text = "";
                ddlestado.SelectedIndex = 0;

                List<marcas_E> lista = new List<marcas_E>();
                lista = marcas_R.ListaNuevo();
                lblcodigomarcanuevo.Text = lista[0].codmarca.ToString();
                txtcodigomarcanuevo.Text = lista[0].codmarca.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarMarcas();
                txtnombremarca.Text = "";
                ddlestado.SelectedIndex = 0;

                List<marcas_E> lista = new List<marcas_E>();
                lista = marcas_R.ListaNuevo();
                lblcodigomarcanuevo.Text = lista[0].codmarca.ToString();
                txtcodigomarcanuevo.Text = lista[0].codmarca.ToString();
                lblfecharegistromarca.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        protected void btneditmarca_Click(object sender, EventArgs e)
        {
            if (txtnombremarcaeditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {
                marcas_E obj = new marcas_E();
                obj.codmarca = txtmarcaeditar.Text.Trim();
                obj.descripcionmarca= txtnombremarcaeditar.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = null;
                obj.fecmod = DateTime.Now;

                List<marcas_E> lista = new List<marcas_E>();
                lista = marcas_R.ListaEditarMarca(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                lblcodmarcaeditar.Text = lista[0].codmarca.ToString();
                txtmarcaeditar.Text = lista[0].codmarca.ToString();
                txtnombremarcaeditar.Text = lista[0].descripcionmarca.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarMarcas();


            }
            else
            {
                string codmarca = txtmarcaeditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                marcas_E obj = new marcas_E();
                obj.codmarca = codmarca;
                List<marcas_E> lista = new List<marcas_E>();
                lista = marcas_R.ListaPorCodigo(obj);
                lblcodmarcaeditar.Text = lista[0].codmarca.ToString();
                txtmarcaeditar.Text = lista[0].codmarca.ToString();
                txtnombremarcaeditar.Text = lista[0].descripcionmarca.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarMarcas();

            }
        }
    }
}