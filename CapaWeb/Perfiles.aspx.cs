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
    public partial class Perfiles : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarPerfil();
                ListaComboEstado();
            }
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoPerfil()
        {
            List<perfil_E> lista = new List<perfil_E>();
            lista = perfil_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }

        private void ListarPerfil()
        {
            List<perfil_E> lista = new List<perfil_E>();
            lista = perfil_R.Lista();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codperfil.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionperfil.ToString() + "</td>");
                if (lista[i].estado == "A")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "I")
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
            PlaceHolderPerfil.Controls.Add(new Literal { Text = html.ToString() });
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

        protected void btnaddperfil_Click(object sender, EventArgs e)
        {
            if (txtnombreperfil.Text != "" && ddlestado.SelectedIndex > 0)
            {
                perfil_E obj = new perfil_E();
                obj.codperfil = txtcodigoperfilnuevo.Text.Trim();
                obj.descripcionperfil = txtnombreperfil.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                perfil_R.Agregar(obj);
                ListarPerfil();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombreperfil.Text = "";
                ddlestado.SelectedIndex = 0;

                List<perfil_E> lista = new List<perfil_E>();
                lista = perfil_R.ListaNuevo();
                lblcodigoperfilnuevo.Text = lista[0].codperfil.ToString();
                txtcodigoperfilnuevo.Text = lista[0].codperfil.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarPerfil();
                txtnombreperfil.Text = "";
                ddlestado.SelectedIndex = 0;

                List<perfil_E> lista = new List<perfil_E>();
                lista = perfil_R.ListaNuevo();
                lblcodigoperfilnuevo.Text = lista[0].codperfil.ToString();
                txtcodigoperfilnuevo.Text = lista[0].codperfil.ToString();
                lblfecharegistroperfil.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        protected void btneditperfil_Click(object sender, EventArgs e)
        {
            if (txtnombreperfileditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {
                perfil_E obj = new perfil_E();
                obj.codperfil = txtperfileditar.Text.Trim();
                obj.descripcionperfil = txtnombreperfileditar.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = null;
                obj.fecmod = DateTime.Now;

                List<perfil_E> lista = new List<perfil_E>();
                lista = perfil_R.ListaEditarPerfil(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                lblcodperfileditar.Text = lista[0].codperfil.ToString();
                txtperfileditar.Text = lista[0].codperfil.ToString();
                txtnombreperfileditar.Text = lista[0].descripcionperfil.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                ListarPerfil();


            }
            else
            {
                string codperfil = txtperfileditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                perfil_E obj = new perfil_E();
                obj.codperfil = codperfil;
                List<perfil_E> lista = new List<perfil_E>();
                lista = perfil_R.ListaPorCodigo(obj);
                lblcodperfileditar.Text = lista[0].codperfil.ToString();
                txtperfileditar.Text = lista[0].codperfil.ToString();
                txtnombreperfileditar.Text = lista[0].descripcionperfil.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarPerfil();

            }
        }
    }
}