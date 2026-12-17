using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
namespace CapaWeb
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtusuario.Focus();

                List<sedes_E> listaS = new List<sedes_E>();
                listaS = sedes_R.ListaSedesCombo();
                ddllocal.DataSource = listaS;
                ddllocal.DataTextField = "sede";
                ddllocal.DataValueField = "codigo";
                ddllocal.DataBind();

                List<perfil_E> listaP = new List<perfil_E>();
                listaP = perfil_R.ListaPefilCombo();
                ddlperfil.DataSource = listaP;
                ddlperfil.DataTextField = "descripcionperfil";
                ddlperfil.DataValueField = "codperfil";
                ddlperfil.DataBind();
            }
        }

        protected void btnaceptar_Click(object sender, EventArgs e)
        {
            //usuario_E obj = new usuario_E();
            //obj.codusuario = txtusuario.Text.Trim();
            //obj.clave = txtpassword.Text.Trim();
            //obj.codlocal = ddllocal.SelectedValue.ToString();

            //List<usuario_E> lista = new List<usuario_E>();
            //lista = usuario_R.ListaUsuarioLogin(obj);

            //if (lista.Count > 0)
            //{
            //    Session["codusuario"] = txtusuario.Text.Trim();
            //    Session["codlocal"] = ddllocal.SelectedValue.ToString();
            //    HttpContext.Current.Response.Redirect("Inicio.aspx");
            //}
            usuarios_E obj = new usuarios_E();
            obj.codusuario = txtusuario.Text.Trim();
            obj.clave = txtpassword.Text.Trim();
            obj.codlocal = ddllocal.SelectedValue.ToString();
            obj.codperfil = ddlperfil.SelectedValue.ToString();
            List<usuarios_E> lista = new List<usuarios_E>();
            lista = usuarios_R.ListaUsiarioLogin(obj);
            if (lista.Count > 0)
            {
                Session["codusuario"] = txtusuario.Text.Trim();
                Session["codlocal"] = ddllocal.SelectedValue.ToString();
                Session["codperfil"] = ddlperfil.SelectedValue.ToString();

                Session["personal"] = lista[0].apellidos.ToString()+" "+lista[0].nombres.ToString();
                Session["perfil"] = lista[0].descripcionperfil.ToString();

                HttpContext.Current.Response.Redirect("Inicio.aspx");
            }
            else
            {
                HttpContext.Current.Response.Redirect("Login.aspx");
            }
            

        }
    }
}