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
    public partial class Categoria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarCategorias();
                ListaComboEstado();
            }
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoCategoria()
        {            
            List<categorias_E> lista = new List<categorias_E>();
            lista = categorias_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }

        private void ListarCategorias()
        {
            List<categorias_E> lista = new List<categorias_E>();
            lista = categorias_R.ListaCategorias();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>"+ lista[i].codcategoria.ToString()+ "</td>");
                html.Append("<td>" + lista[i].descripcioncategoria.ToString() + "</td>");
                if (lista[i].estado=="Activo")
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
            PlaceHolderCategorias.Controls.Add(new Literal { Text = html.ToString() });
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

        protected void btnaddcategoria_Click(object sender, EventArgs e)
        {
            if (txtnombrecategoria.Text != "" && ddlestado.SelectedIndex>0)
            {
                categorias_E obj = new categorias_E();
                obj.codcategoria = txtcodigocategorianuevo.Text.Trim();
                obj.descripcioncategoria = txtnombrecategoria.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                categorias_R.Agregar(obj);
                ListarCategorias();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombrecategoria.Text = "";
                ddlestado.SelectedIndex = 0;

                List<categorias_E> lista = new List<categorias_E>();
                lista = categorias_R.ListaNuevo();
                lblcodigocategorianuevo.Text = lista[0].codcategoria.ToString();
                txtcodigocategorianuevo.Text= lista[0].codcategoria.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarCategorias();
                txtnombrecategoria.Text = "";
                ddlestado.SelectedIndex = 0;

                List<categorias_E> lista = new List<categorias_E>();
                lista = categorias_R.ListaNuevo();
                lblcodigocategorianuevo.Text = lista[0].codcategoria.ToString();
                txtcodigocategorianuevo.Text = lista[0].codcategoria.ToString();
                lblfecharegistrocategoria.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }


        }

        protected void btneditcategoria_Click(object sender, EventArgs e)
        {
           
            if (txtnombrecategoriaeditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {
                categorias_E obj = new categorias_E();
                obj.codcategoria = txtcategoriaeditar.Text.Trim();
                obj.descripcioncategoria = txtnombrecategoriaeditar.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = null;
                obj.fecmod = DateTime.Now;

                List<categorias_E> lista = new List<categorias_E>();
                lista = categorias_R.ListaEditarCategoria(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                lblcodcategoriaeditar.Text = lista[0].codcategoria.ToString();
                txtcategoriaeditar.Text= lista[0].codcategoria.ToString();
                txtnombrecategoriaeditar.Text = lista[0].descripcioncategoria.ToString();
                ddlestadoeditar.SelectedValue= lista[0].estado.ToString();
                lblfecharegistroeditar.Text= lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text= lista[0].xfecmod.ToString();
                ListarCategorias();
                
               
            }
            else
            {
                string codcategoria = txtcategoriaeditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
               
                categorias_E obj = new categorias_E();
                obj.codcategoria = codcategoria;
                List<categorias_E> lista = new List<categorias_E>();
                lista = categorias_R.ListaPorCodigo(obj);
                lblcodcategoriaeditar.Text = lista[0].codcategoria.ToString();
                txtcategoriaeditar.Text = lista[0].codcategoria.ToString();
                txtnombrecategoriaeditar.Text = lista[0].descripcioncategoria.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarCategorias();

            }
                
        }
    }
}