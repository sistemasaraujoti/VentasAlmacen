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
    public partial class SerieCorrelativo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListaComboEstado();
                ListaComprobantes();
                Lista();
            }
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
        private void ListaComprobantes()
        {
            List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
            lista = TipoDocumento_R.COMBO();
            ddltipodocumento.DataSource = lista;
            ddltipodocumento.DataTextField = "descripciondocumento";
            ddltipodocumento.DataValueField = "codocumento";
            ddltipodocumento.DataBind();

            ddlcomprobanteditar.DataSource = lista;
            ddlcomprobanteditar.DataTextField = "descripciondocumento";
            ddlcomprobanteditar.DataValueField = "codocumento";
            ddlcomprobanteditar.DataBind();
        }
        private void Lista()
        {
            List<SerieCorrelativo_E> lista = new List<SerieCorrelativo_E>();
            lista = SerieCorrelativo_R.ListaSerieCorrelativo();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codocumento.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                html.Append("<td>" + lista[i].numero_serie.ToString() + "</td>");
                html.Append("<td>" + lista[i].numero_documento.ToString() + "</td>");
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
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");
                html.Append("</tr>");
            }
            PlaceHolderSerieCorrelativo.Controls.Add(new Literal { Text = html.ToString() });
        }
        protected void btnaddSerieCorrelativo_Click(object sender, EventArgs e)
        {

            if(ddltipodocumento.SelectedIndex!=0 && txtserienuevo.Text!="" && txtcorrelativo.Text!="" && ddlestado.SelectedIndex != 0)
            {
                SerieCorrelativo_E obj = new SerieCorrelativo_E();
                obj.codlocal = Session["codlocal"].ToString();
                obj.codocumento = ddltipodocumento.SelectedValue.ToString();
                //obj.numero_documento = txtcorrelativo.Text.Trim();
                string serie = "000" + txtserienuevo.Text.Trim();
                obj.numero_serie = serie.Substring(serie.Length - 3, 3);

                List<SerieCorrelativo_E> lista = new List<SerieCorrelativo_E>();
                lista = SerieCorrelativo_R.ListaPorCodigo(obj);

                if (lista.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mErrorKey", "mErrorKey();", true);
                    Lista();
                }
                else
                {
                    string correlativo= "00000000"+txtcorrelativo.Text.Trim();
                    obj.codusuario= Session["codusuario"].ToString();
                    obj.numero_documento = correlativo.Substring(correlativo.Length - 8, 8);
                    obj.estado = ddlestado.SelectedValue.ToString();
                    obj.fecreg = DateTime.Now;
                    obj.fecmod = DateTime.Now;
                    SerieCorrelativo_R.Agregar(obj);
                    Lista();
                    ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                Lista();
            }
            



        }

        protected void btneditar_Click(object sender, EventArgs e)
        {
            if (txtserieditar.Text!="" && txtcorrelativoeditar.Text!="" && ddlestadoeditar.SelectedIndex != 0)
            {
                SerieCorrelativo_E obj = new SerieCorrelativo_E();
                obj.codocumento = ddlcomprobanteditar.SelectedValue.ToString();
                string serie = "000" + txtserieditar.Text.Trim();
                obj.numero_serie = serie.Substring(serie.Length - 3, 3);
                obj.codlocal = Session["codlocal"].ToString();
                string seriex= "000" + txtserieditarX.Text.Trim();
                obj.numero_seriex= seriex.Substring(seriex.Length - 3, 3);
                obj.numero_documento = txtcorrelativoeditar.Text.Trim();
                obj.estado =ddlestadoeditar.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                SerieCorrelativo_R.Editar(obj);
                Lista();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                Lista();
            }
        }
    }
}