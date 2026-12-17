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
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarUsuarios();
                ListaComboEstado();
                ListaPerfil();
            }
        }

        protected void btnaddusuario_Click(object sender, EventArgs e)
        {
            if(txtcodusuario.Text!=""&& txtnombreusuario.Text!="" && txtapellidosusuario.Text!="" && txtclaveusuario.Text!=""
                && ddlestado.SelectedIndex > 0 && ddlperfil.SelectedIndex>0 && ddlgenero.SelectedIndex!=0)
            {
                usuarios_E obj = new usuarios_E();
                obj.codusuario = txtcodusuario.Text.Trim();
                obj.nombres = txtnombreusuario.Text.Trim();
                obj.apellidos = txtapellidosusuario.Text.Trim();
                obj.clave = txtclaveusuario.Text.Trim();
                obj.codperfil = ddlperfil.SelectedValue.ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.genero = ddlgenero.SelectedValue.ToString();
                obj.codlocal= Session["codlocal"].ToString();
                obj.fereg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                usuarios_R.Agregar(obj);
                ListarUsuarios();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtcodusuario.Text = "";
                txtnombreusuario.Text = "";
                txtapellidosusuario.Text = "";
                txtclaveusuario.Text = "";
                ddlestado.SelectedIndex = 0;
                ddlperfil.SelectedIndex = 0;
                ddlgenero.SelectedIndex = 0;

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarUsuarios();
            }
        }
        private void ListarUsuarios()
        {
            List<usuarios_E> lista = new List<usuarios_E>();
            lista = usuarios_R.ListaUsuario();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codusuario.ToString() + "</td>");
                html.Append("<td>" + lista[i].apellidos.ToString() + "</td>");
                html.Append("<td>" + lista[i].nombres.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionperfil.ToString() + "</td>");
                if (lista[i].estado == "A")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "I")
                {
                    html.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html.Append("<td>" + lista[i].genero.ToString() + "</td>");

                html.Append("<td style='display: none'>" + lista[i].clave.ToString() + "</td>");
                html.Append("<td style='display: none'>" + lista[i].codperfil.ToString() + "</td>");
               
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");
                //html.Append("<td  class='boton icon-editar' data-toggle='modal' data-target='#modal-editar'></td>");
                html.Append("</tr>");
            }
            PlaceHolderUsuarios.Controls.Add(new Literal { Text = html.ToString() });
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
        private void ListaPerfil()
        {
            List<perfil_E> lista = new List<perfil_E>();
            lista = perfil_R.ListaPefilCombo();
            ddlperfil.DataSource = lista;
            ddlperfil.DataTextField = "descripcionperfil";
            ddlperfil.DataValueField = "codperfil";
            ddlperfil.DataBind();

            ddlperfileditar.DataSource = lista;
            ddlperfileditar.DataTextField = "descripcionperfil";
            ddlperfileditar.DataValueField = "codperfil";
            ddlperfileditar.DataBind();
        }

        protected void btnusuarioeditar_Click(object sender, EventArgs e)
        {
            if (txtcodusuarioeditar.Text != "" && txtnombreusuarioeditar.Text != "" && txtapellidosusuarioeditar.Text != "" && txtclaveusuarioeditar.Text != ""
               && ddlestadoeditar.SelectedIndex > 0 && ddlperfileditar.SelectedIndex > 0 && ddlgeneroeditar.SelectedIndex != 0)
            {
                usuarios_E obj = new usuarios_E();
                obj.codusuario = txtcodusuarioeditar.Text.Trim();
                obj.nombres = txtnombreusuarioeditar.Text.Trim();
                obj.apellidos = txtapellidosusuarioeditar.Text.Trim();
                obj.clave = txtclaveusuarioeditar.Text.Trim();
                obj.codperfil = ddlperfileditar.SelectedValue.ToString();
                obj.estado = ddlestadoeditar.SelectedValue.ToString();
                obj.genero = ddlgeneroeditar.SelectedValue.ToString();
                obj.codlocal = Session["codlocal"].ToString();
                obj.fereg = null;
                obj.fecmod = DateTime.Now;
                usuarios_R.Editar(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);
                ListarUsuarios();
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarUsuarios();
            }
        }
    }
}